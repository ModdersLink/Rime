using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Serialization.Attributes;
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
    private List<ImportEntry> m_ImportEntries = new();
    private List<FieldDescriptor> m_FieldDescriptors = new();
    private List<TypeDescriptor> m_TypeDescriptors = new();
    private List<InstanceRange> m_Ranges = new();
    private List<ArrayEntry> m_ArrayEntries = new();
    private readonly List<DataContainerId> m_InstanceIds = new();

    private DatabasePartition m_Partition = new();

    private readonly IContainerTypeResolver m_Types;

    /// <summary>A reader using <see cref="ContainerTypeResolverFactory.Default"/>.</summary>
    public EbxReader() : this(ContainerTypeResolverFactory.Default)
    {
    }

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
        using var s_Reader = EbxFile.Load(p_Variant);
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
            ReadObject(m_Reader, s_Type, s_Instance);
        }
    }

    private static readonly ConcurrentDictionary<(Type, string), byte> s_ReportedFields = new();

    /// <summary>Says once per type and field, which repeat in thousands of partitions, that a field is left out.</summary>
    private static void ReportField(Type p_Type, string p_Field, string p_Problem)
    {
        if (s_ReportedFields.TryAdd((p_Type, p_Field), 0))
            Console.WriteLine($"Type {p_Type.Name} has field {p_Field} in data {p_Problem}.");
    }

    /// <summary>Reads an object's fields and leaves the reader at the end of the object.</summary>
    private void ReadObject(RimeReader p_Reader, TypeDescriptor p_Type, object p_Object)
    {
        var s_End = p_Reader.Position + p_Type.Size;

        using (var s_Reader = new LimitedRimeReader(p_Reader, p_Type.Size, false))
            ReadFields(s_Reader, p_Type, p_Object);

        p_Reader.Seek(s_End, SeekOrigin.Begin);
    }

    private object ReadStruct(RimeReader p_Reader, TypeDescriptor p_Type)
    {
        var s_Struct = Activator.CreateInstance(m_Types.GetType(p_Type.Name))!;
        ReadObject(p_Reader, p_Type, s_Struct);
        return s_Struct;
    }

    private void ReadFields(RimeReader p_Reader, TypeDescriptor p_Type, object p_Object)
    {
        for (var i = p_Type.LayoutDescriptor; i < p_Type.LayoutDescriptor + p_Type.FieldCount; ++i)
        {
            var s_Field = m_FieldDescriptors[(int)i];

            // The base type's fields, whose offsets count from the start of the object too.
            if (s_Field.Flags.Type == FieldType.Void)
            {
                ReadFields(p_Reader, m_TypeDescriptors[s_Field.FieldType], p_Object);
                continue;
            }

            var (s_Property, s_IsField) = ContainerFields.Declared(p_Object.GetType(), p_Type.Name, s_Field.Name);
            if (s_Property == null || !s_IsField)
            {
                ReportField(p_Object.GetType(), s_Field.Name, s_Property == null ? "that the class doesn't have" : "whose property has no ContainerField attribute");
                continue;
            }

            p_Reader.Seek(s_Field.Offset, SeekOrigin.Begin);

            switch (s_Field.Flags.Type)
            {
                case FieldType.ValueType:
                    s_Property.SetValue(p_Object, ReadStruct(p_Reader, m_TypeDescriptors[s_Field.FieldType]));
                    break;
                case FieldType.Class:
                    ((CtrRefBase)s_Property.GetValue(p_Object)!).SetValue(GetImportAtIndex(p_Reader.ReadUInt32()));
                    break;
                case FieldType.Array:
                    ParseArray((int)p_Reader.ReadUInt32(), s_Property, p_Object);
                    break;
                case FieldType.Enum:
                    s_Property.SetValue(p_Object, GetEnumForValue(p_Reader.ReadInt32(), m_TypeDescriptors[s_Field.FieldType], s_Property.PropertyType, false));
                    break;
                default:
                    s_Property.SetValue(p_Object, ParseSimpleType(p_Reader, s_Field.Flags.Type));
                    break;
            }
        }
    }

    private void ParseArray(int p_ArrayIndex, PropertyInfo p_PropertyType, object p_Instance)
    {
        var s_ArrayEntry = m_ArrayEntries[p_ArrayIndex];
        var s_ArrayDescriptor = m_TypeDescriptors[(int)s_ArrayEntry.TypeDescriptorIndex];
        var s_ArrayElementFieldDescriptor = m_FieldDescriptors[(int)s_ArrayDescriptor.LayoutDescriptor];
        var s_ArrayElementDescriptor = m_TypeDescriptors[s_ArrayElementFieldDescriptor.FieldType];
        var s_CurrentOffset = m_Reader.Position;

        m_Reader.Seek((int)(m_Header.MetaSize + m_Header.StringTableSize + m_Header.ArrayOffset + s_ArrayEntry.Offset), SeekOrigin.Begin);

        switch (s_ArrayElementFieldDescriptor.Flags.Type)
        {
            case FieldType.Class:
            {
                var s_List = p_PropertyType.GetValue(p_Instance);
                var s_AddRef = s_List!.GetType().GetMethod("AddRef")!;

                for (var j = 0; j < s_ArrayEntry.ElementCount; ++j)
                {
                    var s_Ref = GetImportAtIndex(m_Reader.ReadUInt32());
                    s_AddRef.Invoke(s_List, new[] { s_Ref });
                }

                break;
            }
            case FieldType.ValueType:
            {
                var s_List = p_PropertyType.GetValue(p_Instance) as IList;

                for (var j = 0; j < s_ArrayEntry.ElementCount; ++j)
                    s_List!.Add(ReadStruct(m_Reader, s_ArrayElementDescriptor));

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
                    s_List!.Add(ParseSimpleType(m_Reader, s_ArrayElementFieldDescriptor.Flags.Type));
                }

                break;
            }
        }

        m_Reader.Seek(s_CurrentOffset, SeekOrigin.Begin);
    }

    private object ParseSimpleType(RimeReader p_Reader, FieldType p_Type)
    {
        switch (p_Type)
        {
            case FieldType.CString:
            case FieldType.FileRef:
                return GetStringAtOffset(p_Reader.ReadUInt32());
            case FieldType.Boolean:
                return p_Reader.ReadBool();
            case FieldType.Int8:
                return p_Reader.ReadSByte();
            case FieldType.UInt8:
                return p_Reader.ReadUByte();
            case FieldType.Int16:
                return p_Reader.ReadInt16();
            case FieldType.UInt16:
                return p_Reader.ReadUInt16();
            case FieldType.Int32:
                return p_Reader.ReadInt32();
            case FieldType.UInt32:
                return p_Reader.ReadUInt32();
            case FieldType.Int64:
                return p_Reader.ReadInt64();
            case FieldType.UInt64:
                return p_Reader.ReadUInt64();
            case FieldType.Float32:
                return p_Reader.ReadSingle();
            case FieldType.Float64:
                return p_Reader.ReadDouble();
            case FieldType.Guid:
                return new GUID(p_Reader);
            case FieldType.Sha1:
                return new Sha1(p_Reader);
            case FieldType.ResourceRef:
                return new ResourceRef(p_Reader);
            default:
                throw new Exception($"Unsupported field type {p_Type}.");
        }
    }
        
    public object GetEnumForValue(int p_Value, TypeDescriptor p_Descriptor, Type p_EnumType, bool p_InArray)
    {
        if (p_InArray)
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
        var s_String = "";

        if (p_Offset != 0xFFFFFFFF)
        {
            var s_CurrentOffset = m_Reader.Position;

            m_Reader.Seek((int) (m_Header.MetaSize + p_Offset), SeekOrigin.Begin);

            using var s_TempStream = new RimeWriter(new MemoryStream());

            while (true)
            {
                var s_Byte = m_Reader.ReadUByte();

                if (s_Byte == 0x00)
                    break;

                s_TempStream.Write(s_Byte);
            }

            s_TempStream.Flush();
            s_String = StringEncoding(m_Header.Format).GetString(((MemoryStream) s_TempStream.BaseStream).ToArray());
                
            m_Reader.Seek(s_CurrentOffset, SeekOrigin.Begin);
        }

        return s_String;
    }

    public void Dispose()
    {
        m_Reader?.Dispose();
    }
}