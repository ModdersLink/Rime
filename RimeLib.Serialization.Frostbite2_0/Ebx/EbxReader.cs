using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Serialization.Attributes;
using RimeLib.Serialization.Ebx;
using RimeLib.Serialization.Shared;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using RimeLib.Content.Mounting;

namespace RimeLib.Serialization.Frostbite2_0.Ebx;

public class EbxReader : IDisposable
{
    private StreamingPartitionHeader m_Header = new();
    private RimeReader m_Reader = new(new MemoryStream());
    private ReadOnlyMemory<byte> m_Bytes;
    private List<ImportEntry> m_ImportEntries = new();
    private List<FieldDescriptor> m_FieldDescriptors = new();
    private List<TypeDescriptor> m_TypeDescriptors = new();
    private List<InstanceRange> m_Ranges = new();
    private List<ArrayEntry> m_ArrayEntries = new();
    private List<BoxedValueEntry> m_BoxedValues = new();
    private readonly List<DataContainerId> m_InstanceIds = new();

    private DatabasePartition m_Partition = new();

    private readonly IContainerTypeResolver m_Types;

    /// <summary>A reader that finds types through one game's resolver.</summary>
    public EbxReader(IContainerTypeResolver p_Types)
    {
        m_Types = p_Types;
    }
    
    /// <summary>
    /// The type and field layout this EBX file declares, as JSON.
    ///
    /// The reader looks a class's properties up by name and leaves out fields it doesn't have; the names,
    /// offsets and types here are the file's own.
    /// </summary>
    public string DumpLayout()
    {
        var s_Types = new List<object>();

        foreach (var s_Type in m_TypeDescriptors)
        {
            var s_Fields = new List<object>();
            var s_First = (int)s_Type.LayoutDescriptor;

            for (var i = 0; i < s_Type.FieldCount; ++i)
            {
                var s_Index = s_First + i;

                if (s_Index < 0 || s_Index >= m_FieldDescriptors.Count)
                    continue;

                var s_Field = m_FieldDescriptors[s_Index];
                s_Fields.Add(new
                {
                    name = s_Field.Name,
                    offset = s_Field.Offset,
                    type = s_Field.Flags.Type.ToString(),
                    fieldType = s_Field.FieldType,
                    secondaryOffset = s_Field.SecondaryOffset,
                });
            }

            s_Types.Add(new
            {
                name = s_Type.Name,
                size = s_Type.Size,
                alignment = s_Type.Alignment,
                fieldCount = (int)s_Type.FieldCount,
                fields = s_Fields,
            });
        }

        return Newtonsoft.Json.JsonConvert.SerializeObject(new { types = s_Types }, Newtonsoft.Json.Formatting.Indented);
    }

    public DatabasePartition ParsePartition(string p_Name, IObjectVariant p_Variant)
    {
        // Parsing makes many small reads and seeks, each expensive through the variant's own reader, so the file is read whole first.
        var s_Bytes = p_Variant.ReadAll();
        m_Bytes = s_Bytes;
        using var s_Reader = new RimeReader(new MemoryStream(s_Bytes));
        m_Reader = EbxFile.Open(s_Reader);
        m_Header = new StreamingPartitionHeader(m_Reader);
        m_Reader.Align(16);

        m_Partition = new DatabasePartition
        {
            Name = p_Name,
            AssociatedVariant = p_Variant,
            PartitionGuid = m_Header.PartitionGuid,
            PrimaryInstanceGuid = m_Header.PrimaryInstanceGuid,
        };

        ReadMetadata();
        ReadInstances();

        return m_Partition;
    }

    /// <summary>
    /// How far before its data an instance starts: from Frostbite 2013.2 on, the first 8 bytes of a type aligned to 4,
    /// which only hold runtime data, are left out.
    /// </summary>
    internal static int DataShift(EbxFormat p_Format, int p_Alignment) => p_Format != EbxFormat.Frostbite2_0 && p_Alignment == 4 ? 8 : 0;

    /// <summary>Later files have strings that aren't UTF-8 text: those are kept byte for byte.</summary>
    internal static Encoding StringEncoding(EbxFormat p_Format) => p_Format == EbxFormat.Frostbite2_0 ? Encoding.UTF8 : Encoding.Latin1;

    private void ReadMetadata()
    {
        m_ImportEntries = new List<ImportEntry>((int)m_Header.ImportCount);
        for (var i = 0; i < m_Header.ImportCount; ++i)
            m_ImportEntries.Add(new ImportEntry(m_Reader));

        (m_TypeDescriptors, m_FieldDescriptors) = EbxFile.ReadDescriptors(m_Reader, m_Header);
        m_Partition.FileFormat = m_Header.Format;

        m_Ranges = EbxFile.ReadRanges(m_Reader, m_Header);

        // The layouts, so partitions of these types are written the way the game has them.
        if (m_Ranges.Count > 0)
        {
            var s_Game = m_Types.GetType(m_TypeDescriptors[m_Ranges[0].TypeDescriptorIndex].Name).Assembly;
            m_Partition.OwnLayouts = EbxLayoutLibrary.For(s_Game, m_Header.Format).Register(m_TypeDescriptors, m_FieldDescriptors);
        }

        m_Reader.Align(16);

        m_ArrayEntries = new List<ArrayEntry>((int)m_Header.ArrayCount);
        for (var i = 0; i < m_Header.ArrayCount; ++i)
            m_ArrayEntries.Add(new ArrayEntry(m_Reader));

        m_Reader.Align(16);

        m_BoxedValues = new List<BoxedValueEntry>((int)m_Header.BoxedValueCount);
        for (var i = 0; i < m_Header.BoxedValueCount; ++i)
            m_BoxedValues.Add(new BoxedValueEntry(m_Reader));
    }

    private void ReadInstances()
    {
        m_Reader.Seek(m_Header.MetaSize + m_Header.StringTableSize, SeekOrigin.Begin);

        // First every instance's id and place, which the references between them need.
        var s_Instances = new List<(DataContainerBase Instance, TypeDescriptor Type, long Offset)>();
        for (var i = 0; i < m_Ranges.Count; ++i)
        {
            var s_Type = m_TypeDescriptors[m_Ranges[i].TypeDescriptorIndex];
            var s_ContainerType = m_Types.GetType(s_Type.Name);
            var s_Shift = DataShift(m_Header.Format, s_Type.Alignment);

            if (m_Header.Format != EbxFormat.Frostbite2_0)
                m_Reader.Align(s_Type.Alignment);

            for (var j = 0; j < m_Ranges[i].Count; ++j)
            {
                DataContainerId s_Id = i < m_Header.ExportedRangeCount
                    ? new DataContainerId.Guid(new GUID(m_Reader))
                    : new DataContainerId.Index(m_InstanceIds.Count);

                var s_Instance = (DataContainerBase)Activator.CreateInstance(s_ContainerType)!;
                s_Instance.InstanceId = s_Id;
                s_Instance.Partition = m_Partition;

                m_InstanceIds.Add(s_Id);
                m_Partition.InstanceMap.Add(s_Id, s_Instance);
                s_Instances.Add((s_Instance, s_Type, m_Reader.Position - s_Shift));
                m_Reader.Seek(s_Type.Size - s_Shift, SeekOrigin.Current);
            }
        }

        if (m_Header.Format != EbxFormat.Frostbite2_0)
            m_Partition.PrimaryInstanceGuid = (m_InstanceIds[0] as DataContainerId.Guid)?.Id ?? throw new InvalidDataException("The primary instance has no GUID.");

        foreach (var (s_Instance, s_Type, s_Offset) in s_Instances)
        {
            m_Reader.Seek(s_Offset, SeekOrigin.Begin);
            ReadObject(s_Type, s_Instance);
        }
    }

    private static readonly ConcurrentDictionary<(Type, string), byte> s_ReportedFields = new();

    /// <summary>Says once per type and field, which repeat in thousands of partitions, that a field is left out.</summary>
    private static void ReportField(Type p_Type, string p_Field, string p_Problem)
    {
        if (s_ReportedFields.TryAdd((p_Type, p_Field), 0))
            Console.WriteLine($"Type {p_Type.Name} has field {p_Field} in data {p_Problem}.");
    }

    /// <summary>Reads the object that starts at the reader's position and leaves the reader at the end of it.</summary>
    private void ReadObject(TypeDescriptor p_Type, object p_Object)
    {
        var s_Start = m_Reader.Position;
        ReadFields(s_Start, p_Type, p_Object);
        m_Reader.Seek(s_Start + p_Type.Size, SeekOrigin.Begin);
    }

    private object ReadStruct(TypeDescriptor p_Type)
    {
        var s_Struct = Activator.CreateInstance(m_Types.GetType(p_Type.Name))!;
        ReadObject(p_Type, s_Struct);
        return s_Struct;
    }

    /// <summary>
    /// A field written as a plain value by an older type layout, read into a field that is now a PlatformScalable*
    /// struct (BF4's SP level descriptions: WaterLevelDescriptionComponent.Enabled as a bool). The value becomes the
    /// struct's Default, the other platforms keep their zero value - as the game's own in-memory data shows it.
    /// Any other value is returned as it is.
    /// </summary>
    private static object? PlatformScalableFromScalar(object? p_Value, Type p_PropertyType)
    {
        if (p_Value == null || p_PropertyType.IsInstanceOfType(p_Value) || !p_PropertyType.Name.StartsWith("PlatformScalable", StringComparison.Ordinal))
            return p_Value;
        var s_Default = p_PropertyType.GetProperty("Default");
        if (s_Default == null)
            return p_Value;
        var s_Struct = Activator.CreateInstance(p_PropertyType)!;
        foreach (var s_Platform in p_PropertyType.GetProperties())
            if (s_Platform.CanWrite && s_Platform.PropertyType == s_Default.PropertyType)
                s_Platform.SetValue(s_Struct, Activator.CreateInstance(s_Default.PropertyType));
        s_Default.SetValue(s_Struct, Convert.ChangeType(p_Value, s_Default.PropertyType));
        return s_Struct;
    }

    /// <summary>
    /// A number written by an older type layout, read into a field that has a sign now or no longer has one (BF1's
    /// operation9_russiancivilwar): the same bits. Any other value is returned as it is.
    /// </summary>
    private static object? WithSignOf(object? p_Value, Type p_PropertyType) => p_Value switch
    {
        uint s_Value when p_PropertyType == typeof(int) => unchecked((int)s_Value),
        int s_Value when p_PropertyType == typeof(uint) => unchecked((uint)s_Value),
        _ => p_Value,
    };

    private void ReadFields(long p_Start, TypeDescriptor p_Type, object p_Object)
    {
        for (var i = p_Type.LayoutDescriptor; i < p_Type.LayoutDescriptor + p_Type.FieldCount; ++i)
        {
            var s_Field = m_FieldDescriptors[(int)i];

            // The base type's fields, whose offsets count from the start of the object too.
            if (s_Field.Flags.Type == FieldType.Void)
            {
                ReadFields(p_Start, m_TypeDescriptors[s_Field.FieldType], p_Object);
                continue;
            }

            var (s_Property, s_IsField) = ContainerFields.Declared(p_Object.GetType(), p_Type.Name, s_Field.Name);
            if (s_Property == null || !s_IsField)
            {
                ReportField(p_Object.GetType(), s_Field.Name, s_Property == null ? "that the class doesn't have" : "whose property has no ContainerField attribute");
                continue;
            }

            m_Reader.Seek(p_Start + s_Field.Offset, SeekOrigin.Begin);

            switch (s_Field.Flags.Type)
            {
                case FieldType.ValueType:
                    s_Property.SetValue(p_Object, ReadStruct(m_TypeDescriptors[s_Field.FieldType]));
                    break;
                case FieldType.Class:
                    ((CtrRefBase)s_Property.GetValue(p_Object)!).SetValue(GetImportAtIndex(m_Reader.ReadUInt32()));
                    break;
                case FieldType.Array:
                    ParseArray((int)m_Reader.ReadUInt32(), s_Property, p_Object);
                    break;
                case FieldType.Enum:
                    s_Property.SetValue(p_Object, GetEnumForValue(m_Reader.ReadInt32(), m_TypeDescriptors[s_Field.FieldType], s_Property.PropertyType, false));
                    break;
                default:
                    var s_Value = ParseSimpleType(m_Reader, s_Field.Flags.Type, p_Object, s_Property.Name);
                    s_Property.SetValue(p_Object, WithSignOf(PlatformScalableFromScalar(s_Value, s_Property.PropertyType), s_Property.PropertyType));
                    break;
            }
        }
    }

    private void ParseArray(int p_ArrayIndex, PropertyInfo p_PropertyType, object p_Instance)
    {
        var s_ArrayEntry = m_ArrayEntries[p_ArrayIndex];

        // All empty arrays share one entry, whatever their elements are.
        if (s_ArrayEntry.ElementCount == 0)
            return;

        var s_ArrayDescriptor = m_TypeDescriptors[(int)s_ArrayEntry.TypeDescriptorIndex];
        var s_ArrayElementFieldDescriptor = m_FieldDescriptors[(int)s_ArrayDescriptor.LayoutDescriptor];
        var s_ArrayElementDescriptor = m_TypeDescriptors[s_ArrayElementFieldDescriptor.FieldType];
        var s_CurrentOffset = m_Reader.Position;

        m_Reader.Seek((int)(m_Header.MetaSize + m_Header.StringTableSize + m_Header.ArrayOffset + s_ArrayEntry.Offset), SeekOrigin.Begin);

        switch (s_ArrayElementFieldDescriptor.Flags.Type)
        {
            case FieldType.Class:
            {
                var s_List = (IRefArray)p_PropertyType.GetValue(p_Instance)!;

                for (var j = 0; j < s_ArrayEntry.ElementCount; ++j)
                    s_List.AddRef(GetImportAtIndex(m_Reader.ReadUInt32()));

                break;
            }
            case FieldType.ValueType:
            {
                var s_List = p_PropertyType.GetValue(p_Instance) as IList;

                for (var j = 0; j < s_ArrayEntry.ElementCount; ++j)
                    s_List!.Add(ReadStruct(s_ArrayElementDescriptor));

                break;
            }
            case FieldType.Enum:
            {
                var s_List = p_PropertyType.GetValue(p_Instance) as IList;

                for (var j = 0; j < s_ArrayEntry.ElementCount; ++j)
                {
                    var s_Value = GetEnumForValue(
                        m_Reader.ReadInt32(),
                        s_ArrayElementDescriptor,
                        p_PropertyType.PropertyType.GetGenericArguments()[0],
                        true
                    );
                     
                    s_List!.Add(s_Value);
                }

                break;
            }
            case FieldType.Array:
            {
                throw new Exception("Found an array nested in another array. This is currently unsupported.");
            }
            default:
            {
                var s_List = p_PropertyType.GetValue(p_Instance) as IList;

                for (var j = 0; j < s_ArrayEntry.ElementCount; ++j)
                {
                    s_List!.Add(ParseSimpleType(m_Reader, s_ArrayElementFieldDescriptor.Flags.Type, s_List, j.ToString()));
                }

                break;
            }
        }

        m_Reader.Seek(s_CurrentOffset, SeekOrigin.Begin);
    }

    private object ParseSimpleType(RimeReader p_Reader, FieldType p_Type, object p_Owner, string p_Field)
    {
        switch (p_Type)
        {
            case FieldType.CString:
            case FieldType.FileRef:
                var s_Offset = p_Reader.ReadUInt32();
                var s_String = GetStringAtOffset(s_Offset);
                if (m_Header.Format != EbxFormat.Frostbite2_0 && s_String.Length == 0 && s_Offset != 0xFFFFFFFF)
                    m_Partition.AddEmptyString(p_Owner, p_Field);
                return s_String;
            case FieldType.Sha1:
                return new Sha1(p_Reader);
            case FieldType.ResourceRef:
                return new ResourceRef(p_Reader);
            case FieldType.TypeRef:
                return new TypeRef { TypeName = p_Reader.ReadUInt32() is var s_Name && s_Name != 0xFFFFFFFF ? GetStringAtOffset(s_Name) : null };
            case FieldType.BoxedValueRef:
                return ReadBoxedValue(p_Reader.ReadUInt32());
            default:
                return EbxPrimitive.Read(p_Reader, p_Type);
        }
    }
        
    /// <summary>A boxed value, which has no type if there is none (0xFFFFFFFF).</summary>
    private BoxedValueRef ReadBoxedValue(uint p_Index)
    {
        if (p_Index >= m_BoxedValues.Count)
            return new BoxedValueRef();

        var s_Entry = m_BoxedValues[(int)p_Index];
        var s_Type = m_TypeDescriptors[s_Entry.TypeDescriptorIndex];
        var s_Result = new BoxedValueRef { Type = new TypeRef { BasicType = s_Entry.Kind } };
        var s_Position = m_Reader.Position;
        m_Reader.Seek(m_Header.MetaSize + m_Header.StringTableSize + m_Header.BoxedValueOffset + s_Entry.Offset, SeekOrigin.Begin);

        switch (s_Entry.Kind)
        {
            case FieldType.ValueType:
                s_Result.Type.TypeName = s_Type.Name;
                s_Result.Value = ReadStruct(s_Type);
                break;
            case FieldType.Enum:
                s_Result.Type.TypeName = s_Type.Name;
                s_Result.Value = GetEnumForValue(m_Reader.ReadInt32(), s_Type, m_Types.GetType(s_Type.Name), false);
                break;
            case FieldType.Class:
                s_Result.Value = GetImportAtIndex(m_Reader.ReadUInt32());
                break;
            case FieldType.Array:
                throw new NotSupportedException("Found a boxed array. This is currently unsupported.");
            default:
                s_Result.Value = ParseSimpleType(m_Reader, s_Entry.Kind, s_Result, nameof(BoxedValueRef.Value));
                break;
        }

        m_Reader.Seek(s_Position, SeekOrigin.Begin);
        return s_Result;
    }

    public object GetEnumForValue(int p_Value, TypeDescriptor p_Descriptor, Type p_EnumType, bool p_InArray)
    {
        // Later games have enums that don't tell their values, which are hashes of the names.
        if (p_InArray || Enum.GetNames(p_EnumType).Length == 0)
            return Enum.ToObject(p_EnumType, p_Value);

        string? s_EnumValueName = null;

        for (var i = p_Descriptor.LayoutDescriptor; i < (p_Descriptor.LayoutDescriptor + p_Descriptor.FieldCount); ++i)
        {
            if (p_Value == m_FieldDescriptors[(int) i].Offset)
            {
                s_EnumValueName = m_FieldDescriptors[(int) i].Name;
                break;
            }
        }
               
        if (s_EnumValueName == null)
            throw new Exception($"Could not find value '{p_Value}' in enum '{p_Descriptor.Name}'. This probably means the EBX was corrupted.");

        if (!Enum.IsDefined(p_EnumType, s_EnumValueName))
            throw new Exception($"Value '{s_EnumValueName}' no longer exists in enum '{p_Descriptor.Name}'.");

        return Enum.Parse(p_EnumType, s_EnumValueName);
    }

    public CtrRefBase GetImportAtIndex(uint p_Index)
    {
        // External reference.
        if ((p_Index & 0x80000000) != 0)
        {
            p_Index &= 0x7FFFFFFF;
            var s_Import = m_ImportEntries[(int)p_Index];
            return new CtrRefBase(s_Import.PartitionGuid, new DataContainerId.Guid(s_Import.InstanceGuid));
        }

        // Null reference.
        if (p_Index == 0)
            return new CtrRefBase();

        var s_ActualIndex = p_Index - 1;
            
        if (s_ActualIndex >= m_InstanceIds.Count)
        {
            throw new Exception(
                $"Found an internal instance reference for instance at index {s_ActualIndex} but this partition only has {m_InstanceIds.Count} instances."
            );
        }

        return new CtrRefBase(m_Header.PartitionGuid, m_InstanceIds[(int)s_ActualIndex]);
    }

    public string GetStringAtOffset(uint p_Offset)
    {
        if (p_Offset == 0xFFFFFFFF)
            return "";

        var s_Rest = m_Bytes.Span[(int)(m_Header.MetaSize + p_Offset)..];
        return StringEncoding(m_Header.Format).GetString(s_Rest[..s_Rest.IndexOf((byte)0)]);
    }

    public void Dispose()
    {
        m_Reader?.Dispose();
    }
}