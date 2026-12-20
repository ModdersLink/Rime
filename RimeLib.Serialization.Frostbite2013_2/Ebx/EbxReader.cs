using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using RimeLib.Serialization.Attributes;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using RimeLib.Content.Mounting;

namespace RimeLib.Serialization.Frostbite2013_2.Ebx;

public class EbxReader : IDisposable
{
    private StreamingPartitionHeader m_Header = new();
    private RimeReader m_Reader = new(new MemoryStream());
    private List<ImportEntry> m_ImportEntries = new();
    private List<string> m_TypeStrings = new();
    private Dictionary<uint, string> m_HashedTypeStrings = new();
    private List<FieldDescriptor> m_FieldDescriptors = new();
    private List<TypeDescriptor> m_TypeDescriptors = new();
    private List<InstanceEntry> m_InstanceEntries = new();
    private List<ArrayEntry> m_ArrayEntries = new();
    
    private readonly List<DataContainerId> m_InstanceIds = new();
    private readonly List<long> m_InstanceOffsets = new();

    private DatabasePartition m_Partition = new();

    private readonly IContainerTypeResolver m_Types;

    /// <summary>A reader using <see cref="DataContainerTypeRegistry.Default"/>.</summary>
    public EbxReader() : this(DataContainerTypeRegistry.Default)
    {
    }

    /// <summary>A reader that finds types through one game's resolver.</summary>
    public EbxReader(IContainerTypeResolver p_Types)
    {
        m_Types = p_Types;
    }

    public DatabasePartition ParsePartition(string p_Name, IObjectVariant p_Variant)
    {
        // Parsing makes many small reads and seeks; through the variant's own reader (patch and
        // decompression layers) each one is expensive, so the partition is read whole first.
        var s_Bytes = new MemoryStream();
        using (var s_Source = p_Variant.GetReader())
            s_Source.CopyTo(s_Bytes);
        s_Bytes.Position = 0;
        using var s_Reader = new RimeReader(s_Bytes);

        m_Partition = new DatabasePartition
        {
            Name = p_Name,
            AssociatedVariant = p_Variant,
        };

        var s_Magic = s_Reader.ReadBytes(4);
        s_Reader.Seek(-4, SeekOrigin.Current);

        if (IsLittleEndian(s_Magic))
            m_Reader = new RimeReader(s_Reader, Endianness.LittleEndian, false);
        else if (IsBigEndian(s_Magic))
            m_Reader = new RimeReader(s_Reader, Endianness.BigEndian, false);
        else
            throw new Exception("The supplied file has an invalid magic header.");

        ProcessHeader();

        return m_Partition;
    }

    /// <summary>
    /// The partition's GUID and the distinct GUIDs of the partitions it imports, read from the header
    /// and the import table only.
    /// </summary>
    public static (GUID Partition, IReadOnlyCollection<GUID> Imports) ReadPartitionImports(IObjectVariant p_Variant)
    {
        using var s_Source = p_Variant.GetReader();

        var s_Magic = s_Source.ReadBytes(4);
        s_Source.Seek(-4, SeekOrigin.Current);

        RimeReader s_Reader;

        if (IsLittleEndian(s_Magic))
            s_Reader = new RimeReader(s_Source, Endianness.LittleEndian, false);
        else if (IsBigEndian(s_Magic))
            s_Reader = new RimeReader(s_Source, Endianness.BigEndian, false);
        else
            throw new Exception("The supplied file has an invalid magic header.");

        var s_Header = new StreamingPartitionHeader(s_Reader);

        // The import table starts at the next 16 byte boundary after the header.
        while (s_Reader.Position % 16 != 0)
            s_Reader.Seek(1, SeekOrigin.Current);

        var s_Imports = new HashSet<GUID>();
        for (var i = 0; i < s_Header.ImportCount; ++i)
            s_Imports.Add(new ImportEntry(s_Reader).PartitionGuid);

        return (s_Header.PartitionGuid, s_Imports);
    }

    /// <summary>
    /// The type name of the partition's primary instance, from the metadata alone: the primary
    /// instance is the first of the first instance range.
    /// </summary>
    public static string? ReadPrimaryTypeName(IObjectVariant p_Variant)
    {
        using var s_Source = p_Variant.GetReader();

        var s_Magic = s_Source.ReadBytes(4);
        s_Source.Seek(-4, SeekOrigin.Current);

        RimeReader s_Reader;
        if (IsLittleEndian(s_Magic))
            s_Reader = new RimeReader(s_Source, Endianness.LittleEndian, false);
        else if (IsBigEndian(s_Magic))
            s_Reader = new RimeReader(s_Source, Endianness.BigEndian, false);
        else
            throw new Exception("The supplied file has an invalid magic header.");

        var s_Header = new StreamingPartitionHeader(s_Reader);
        if (s_Header.RangeCount == 0)
            return null;

        s_Reader.Align(16);
        s_Reader.Seek(s_Header.ImportCount * ImportEntry.SizeOf, SeekOrigin.Current);
        var s_Strings = TypeStrings(s_Reader, s_Header.TypeStringTableSize);

        for (var i = 0; i < s_Header.FieldDescriptorCount; ++i)
            _ = new FieldDescriptor(s_Reader, s_Strings);
        var s_Types = new List<TypeDescriptor>(s_Header.TypeDescriptorCount);
        for (var i = 0; i < s_Header.TypeDescriptorCount; ++i)
            s_Types.Add(new TypeDescriptor(s_Reader, s_Strings));

        return s_Types[(int)new InstanceEntry(s_Reader).TypeDescriptorIndex].Name;
    }

    /// <summary>
    /// The type names of every instance range of an EBX partition (the classes the game instantiates when it loads
    /// it), from the metadata alone.
    /// </summary>
    public static IEnumerable<string?> ReadInstanceTypeNames(byte[] p_Ebx)
    {
        using var s_Source = new RimeReader(new MemoryStream(p_Ebx));
        var s_Magic = s_Source.ReadBytes(4);
        s_Source.Seek(-4, SeekOrigin.Current);

        RimeReader s_Reader;
        if (IsLittleEndian(s_Magic))
            s_Reader = new RimeReader(s_Source, Endianness.LittleEndian, false);
        else if (IsBigEndian(s_Magic))
            s_Reader = new RimeReader(s_Source, Endianness.BigEndian, false);
        else
            throw new Exception("The supplied file has an invalid magic header.");

        var s_Header = new StreamingPartitionHeader(s_Reader);
        s_Reader.Align(16);
        s_Reader.Seek(s_Header.ImportCount * ImportEntry.SizeOf, SeekOrigin.Current);
        var s_Strings = TypeStrings(s_Reader, s_Header.TypeStringTableSize);

        for (var i = 0; i < s_Header.FieldDescriptorCount; ++i)
            _ = new FieldDescriptor(s_Reader, s_Strings);
        var s_Types = new List<TypeDescriptor>(s_Header.TypeDescriptorCount);
        for (var i = 0; i < s_Header.TypeDescriptorCount; ++i)
            s_Types.Add(new TypeDescriptor(s_Reader, s_Strings));

        var s_Names = new List<string?>(s_Header.RangeCount);
        for (var i = 0; i < s_Header.RangeCount; ++i)
            s_Names.Add(s_Types[new InstanceEntry(s_Reader).TypeDescriptorIndex].Name);
        return s_Names;
    }

    private static Dictionary<uint, string> TypeStrings(RimeReader p_Reader, int p_Size)
    {
        var s_Strings = new Dictionary<uint, string>();
        foreach (var s_String in Encoding.UTF8.GetString(p_Reader.ReadBytes(p_Size)).TrimEnd('\0').Split('\0'))
            s_Strings[Frostbite.Utils.HashQuick(s_String)] = s_String;
        return s_Strings;
    }

    public static GUID GetPartitionGuid(IObjectVariant p_Variant)
    {
        // The endian wrapper below does not dispose the source, so without this using every call
        // leaks the source's file handle; the GUID index calls this once per mounted partition.
        using var s_Source = p_Variant.GetReader();
        return GetPartitionGuid(s_Source);
    }

    /// <summary>
    /// Reads the partition GUID from the header of the partition <paramref name="p_Source"/> is positioned at.
    /// Leaves the source open.
    /// </summary>
    public static GUID GetPartitionGuid(RimeReader p_Source)
    {
        var s_Source = p_Source;

        var s_Magic = s_Source.ReadBytes(4);
        s_Source.Seek(-4, SeekOrigin.Current);

        RimeReader s_Reader;

        if (IsLittleEndian(s_Magic))
            s_Reader = new RimeReader(s_Source, Endianness.LittleEndian, false);
        else if (IsBigEndian(s_Magic))
            s_Reader = new RimeReader(s_Source, Endianness.BigEndian, false);
        else
            throw new Exception("The supplied file has an invalid magic header.");

        var s_Header = new StreamingPartitionHeader(s_Reader);
        return s_Header.PartitionGuid;
    }

    private void ProcessPadding()
    {
        while (m_Reader.Position % 16 != 0)
            m_Reader.Seek(1, SeekOrigin.Current);
    }
        
    private void ProcessHeader()
    {
        m_Header = new StreamingPartitionHeader(m_Reader);

        m_Partition.PartitionGuid = m_Header.PartitionGuid;
        
        ProcessPadding();

        // Advance state
        ProcessMetadata();
    }
        
    private void ProcessMetadata()
    {
        // Parse imports.
        m_ImportEntries = new List<ImportEntry>((int)m_Header.ImportCount);
        for (var i = 0; i < m_Header.ImportCount; ++i)
            m_ImportEntries.Add(new ImportEntry(m_Reader));

        // Parse type strings.
        m_TypeStrings = new List<string>(Encoding.UTF8.GetString(m_Reader.ReadBytes((int)m_Header.TypeStringTableSize)).TrimEnd('\0').Split('\0'));

        m_HashedTypeStrings = new Dictionary<uint, string>();

        foreach (var s_TypeString in m_TypeStrings)
            m_HashedTypeStrings[Frostbite.Utils.HashQuick(s_TypeString)] = s_TypeString;

        // Parse field descriptors.
        m_FieldDescriptors = new List<FieldDescriptor>((int)m_Header.FieldDescriptorCount);
        for (var i = 0; i < m_Header.FieldDescriptorCount; ++i)
            m_FieldDescriptors.Add(new FieldDescriptor(m_Reader, m_HashedTypeStrings));

        // ProcessPadding();

        // Parse type descriptors.
        m_TypeDescriptors = new List<TypeDescriptor>((int)m_Header.TypeDescriptorCount);
        for (var i = 0; i < m_Header.TypeDescriptorCount; ++i)
            m_TypeDescriptors.Add(new TypeDescriptor(m_Reader, m_HashedTypeStrings));

        // The layouts, so partitions of these types can be written later.
        EbxLayoutLibrary.Register(m_TypeDescriptors, m_FieldDescriptors);

        // Parse instances.
        m_InstanceEntries = new List<InstanceEntry>((int)m_Header.RangeCount);
        for (var i = 0; i < m_Header.RangeCount; ++i)
            m_InstanceEntries.Add(new InstanceEntry(m_Reader));

        ProcessPadding();

        // Parse array entries.
        m_ArrayEntries = new List<ArrayEntry>((int)m_Header.ArrayCount);
        for (var i = 0; i < m_Header.ArrayCount; ++i)
            m_ArrayEntries.Add(new ArrayEntry(m_Reader));

        // ProcessPadding();
        ProcessPayloads();
    }

    // private void ProcessInstanceGuids()
    // {
    //     m_InternalInstanceGuids = new List<GUID>();
    //
    //     m_Reader.Seek((int)(m_Header.MetaSize + m_Header.StringTableSize), SeekOrigin.Begin);
    //
    //     // Here we go and read only the instance guids, since we will need those for internal instance references (CtrRef).
    //     foreach (var s_Entry in m_InstanceEntries)
    //     {
    //         if (s_Entry.InternalCount > 0)
    //             throw new Exception("Unhandled Internal Data for Instance Entry.");
    //
    //         var s_Descriptor = m_TypeDescriptors[(int)s_Entry.TypeDescriptorIndex];
    //
    //         for (var i = 0; i < s_Entry.ExportCount; ++i)
    //         {
    //             var s_Guid = new GUID(m_Reader);
    //             m_InternalInstanceGuids.Add(s_Guid);
    //             m_Reader.Seek(s_Descriptor.Size, SeekOrigin.Current);
    //
    //         }
    //     }
    //
    //     ProcessPayloads();
    // }
        
    private void ProcessPayloads()
    {
        m_Reader.Seek((int)(m_Header.MetaSize + m_Header.StringTableSize), SeekOrigin.Begin);

        for (var s_ContainerIdx = 0; s_ContainerIdx < m_InstanceEntries.Count; s_ContainerIdx++)
        {
            var s_Entry = m_InstanceEntries[s_ContainerIdx];
            var s_Descriptor = m_TypeDescriptors[(int)s_Entry.TypeDescriptorIndex];
            m_Reader.Align(s_Descriptor.Alignment);

            var s_ContainerType = m_Types.GetType(s_Descriptor.Name);
            if (s_ContainerType == null)
                throw new Exception($"Could not find container of type {s_Descriptor.Name}.");
            
            for (var i = 0; i < s_Entry.ExportCount; ++i)
            {
                
                DataContainerId s_InstanceId = new DataContainerId.Index(m_InstanceIds.Count);
                if (s_ContainerIdx < m_Header.ExportedRangeCount) 
                    s_InstanceId = new DataContainerId.Guid(new GUID(m_Reader));
                    

                m_InstanceIds.Add(s_InstanceId);
                // set primary instance
                if (s_ContainerIdx == 0)
                {
                    m_Partition.PrimaryInstanceGuid = s_InstanceId switch
                    {
                        DataContainerId.Guid s_Guid => s_Guid.Id,
                        _ => throw new InvalidDataException($"Primary instance needs to be a proper guid"),
                    };
                }

                var s_Instance = (DataContainerBase) Activator.CreateInstance(s_ContainerType)!;
                s_Instance.InstanceId = s_InstanceId;
                s_Instance.Partition = m_Partition;

                var s_ObfuscationShift = (s_Descriptor.Alignment == 4) ? 8 : 0;
                m_InstanceOffsets.Add(m_Reader.Position - s_ObfuscationShift);
                m_Reader.Seek(s_Descriptor.Size - s_ObfuscationShift, SeekOrigin.Current); // TODO: sth in here is broken
                m_Partition.InstanceMap.Add(s_InstanceId, s_Instance);
            }
        }
        
        // avoid having to resolve CtrRefs later, just do double loop
        // Each instance entry is a run of ExportCount instances of one type; parse every one of them.
        var s_CurrentInstanceEntry = 0;
        for (var s_ContainerIdx = 0; s_ContainerIdx < m_InstanceEntries.Count; s_ContainerIdx++)
        {
            var s_Entry = m_InstanceEntries[s_ContainerIdx];
            var s_Descriptor = m_TypeDescriptors[(int)s_Entry.TypeDescriptorIndex];

            for (var i = 0; i < s_Entry.ExportCount; ++i, ++s_CurrentInstanceEntry)
            {
                var s_InstanceId = m_InstanceIds[s_CurrentInstanceEntry];
                var s_Instance = m_Partition.InstanceMap[s_InstanceId];

                m_Reader.Seek(m_InstanceOffsets[s_CurrentInstanceEntry], SeekOrigin.Begin);
                using var s_LimitedReader = new LimitedRimeReader(m_Reader, s_Descriptor.Size, false);
                ParseTypeInstance(s_LimitedReader, s_Descriptor, s_Instance, s_Instance.GetType());
            }
        }
    }
        
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<(Type, string), byte> m_ReportedMissingFields = new();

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

    private void ParseTypeInstance(RimeReader p_Reader, TypeDescriptor p_Descriptor, object p_Instance, Type p_InstanceType)
    {
        var s_StartPosition = p_Reader.Position;

        for (var i = p_Descriptor.LayoutDescriptor; i < (p_Descriptor.LayoutDescriptor + p_Descriptor.FieldCount); ++i)
        {
            if (i > m_FieldDescriptors.Count)
                throw new InvalidDataException();
            var s_FieldDescriptor = m_FieldDescriptors[(int) i];
                
            if (s_FieldDescriptor.Name == "$")
                p_Reader.Seek(s_FieldDescriptor.Offset-8, SeekOrigin.Begin);
            else
                p_Reader.Seek(s_FieldDescriptor.Offset, SeekOrigin.Begin);

            if (s_FieldDescriptor.Flags.Type == FieldType.Void)
            {
                ParseTypeInstance(p_Reader, m_TypeDescriptors[s_FieldDescriptor.FieldType], p_Instance, p_InstanceType);
                continue;
            }

            // See if this field exists in the type binding.
            // TODO: This will not work for types with duplicate property names.
            var (s_PropertyType, s_IsField) = ContainerFields.Named(p_InstanceType, s_FieldDescriptor.Name);

            if (s_PropertyType == null)
            {
                // Once per type and field: a patched type repeats in thousands of partitions.
                if (m_ReportedMissingFields.TryAdd((p_InstanceType, s_FieldDescriptor.Name), 0))
                    Console.WriteLine($"Type {p_InstanceType.Name} has field {s_FieldDescriptor.Name} in data that no longer exists.");
                continue;
            }

            if (!s_IsField)
            {
                Console.WriteLine($"Field {s_FieldDescriptor.Name} of type {p_InstanceType.Name} has no ContainerField attribute. Is this intentional?");
                continue;
            }
                
            switch (s_FieldDescriptor.Flags.Type)
            {
                case FieldType.ValueType:
                    var s_StructDescriptor = m_TypeDescriptors[s_FieldDescriptor.FieldType];
                    var s_StructType = m_Types.GetType(s_StructDescriptor.Name); //Type.GetType($"fb.{s_StructDescriptor.Name}");

                    if (s_StructType == null)
                        throw new Exception($"Could not find container of type {s_StructDescriptor.Name}.");

                    var s_Struct = Activator.CreateInstance(s_StructType)!;

                    using (var s_Reader = new LimitedRimeReader(p_Reader, s_StructDescriptor.Size, false))
                        ParseTypeInstance(s_Reader, s_StructDescriptor, s_Struct, s_StructType);

                    s_PropertyType.SetValue(p_Instance, s_Struct);
                    break;
                case FieldType.Class:
                    var s_ImportIndex = p_Reader.ReadUInt32();
                    var s_CtrRef = s_PropertyType.GetValue(p_Instance) as CtrRefBase;
                    s_CtrRef!.SetValue(GetImportAtIndex(s_ImportIndex));
                    break;
                case FieldType.Array:
                    var s_ArrayIndex = p_Reader.ReadUInt32();
                    ParseArray((int) s_ArrayIndex, s_PropertyType, p_Instance);
                    break;
                case FieldType.Enum:
                    var s_EnumValue = GetEnumForValue(p_Reader.ReadInt32(), m_TypeDescriptors[s_FieldDescriptor.FieldType], s_PropertyType.PropertyType, false);
                    s_PropertyType.SetValue(p_Instance, s_EnumValue);
                    break;
                default:
                    var s_Value = ParseSimpleType(p_Reader, s_FieldDescriptor.Flags.Type);
                    s_PropertyType.SetValue(p_Instance, PlatformScalableFromScalar(s_Value, s_PropertyType.PropertyType));
                    break;
            }
        }

        var s_BytesLeftToRead = p_Descriptor.Size - (p_Reader.Position - s_StartPosition);
        p_Reader.Seek(s_BytesLeftToRead, SeekOrigin.Current);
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
                var s_ArrayStructType = m_Types.GetType(s_ArrayElementDescriptor.Name);
                if (s_ArrayStructType == null)
                    throw new Exception($"Could not find container of type {s_ArrayElementDescriptor.Name}.");

                for (var j = 0; j < s_ArrayEntry.ElementCount; ++j)
                {
                    var s_ArrayStruct = Activator.CreateInstance(s_ArrayStructType);

                    using (var s_ArrayStructReader = new LimitedRimeReader(m_Reader, s_ArrayElementDescriptor.Size, false))
                    {
                        ParseTypeInstance(
                            s_ArrayStructReader,
                            s_ArrayElementDescriptor,
                            s_ArrayStruct!,
                            s_ArrayStructType
                        );
                    }

                    s_List!.Add(s_ArrayStruct);
                }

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
        
    private static bool IsLittleEndian(byte[] p_Data)
    {
        return p_Data[0] == 0xCE &&
               p_Data[1] == 0xD1 &&
               p_Data[2] == 0xB2 &&
               p_Data[3] == 0x0F;
    }
        
    private static bool IsBigEndian(byte[] p_Data)
    {
        return p_Data[3] == 0xCE &&
               p_Data[2] == 0xD1 &&
               p_Data[1] == 0xB2 &&
               p_Data[0] == 0x0F;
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

        return new CtrRefBase(m_Header.PartitionGuid, m_InstanceIds[(int) s_ActualIndex]);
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
            // Byte for byte: some strings are not UTF-8 text, and the writer has to give back the same bytes.
            s_String = Encoding.Latin1.GetString(((MemoryStream) s_TempStream.BaseStream).ToArray());
                
            m_Reader.Seek(s_CurrentOffset, SeekOrigin.Begin);
        }

        return s_String;
    }

    public void Dispose()
    {
        m_Reader?.Dispose();
    }
}