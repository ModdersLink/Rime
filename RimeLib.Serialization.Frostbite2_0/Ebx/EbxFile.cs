using System.Collections.Generic;
using System.IO;
using System.Text;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using RimeLib.Serialization.Ebx;

namespace RimeLib.Serialization.Frostbite2_0.Ebx;

/// <summary>The parts of an EBX file before its instances, read on their own.</summary>
public static class EbxFile
{
    public const uint Magic = 0x0FB2D1CE;

    /// <summary>A reader in the file's byte order, or none if it is no EBX file. Disposing it leaves the source open.</summary>
    public static RimeReader? TryOpen(RimeReader p_Source)
    {
        var s_Magic = p_Source.ReadBytes(4);
        p_Source.Seek(-4, SeekOrigin.Current);

        return s_Magic switch
        {
            [0xCE, 0xD1, 0xB2, 0x0F] => new RimeReader(p_Source, Endianness.LittleEndian, false),
            [0x0F, 0xB2, 0xD1, 0xCE] => new RimeReader(p_Source, Endianness.BigEndian, false),
            _ => null,
        };
    }

    public static RimeReader Open(RimeReader p_Source) =>
        TryOpen(p_Source) ?? throw new InvalidDataException("The supplied file has an invalid magic header.");

    public static Dictionary<uint, string> ReadTypeStrings(RimeReader p_Reader, StreamingPartitionHeader p_Header)
    {
        var s_Strings = new Dictionary<uint, string>();
        foreach (var s_String in Encoding.UTF8.GetString(p_Reader.ReadBytes((int)p_Header.TypeStringTableSize)).TrimEnd('\0').Split('\0'))
            s_Strings[Frostbite.Utils.HashQuick(s_String)] = s_String;
        return s_Strings;
    }

    /// <summary>Reads the type strings and the field and type descriptors, from the end of the imports.</summary>
    public static (List<TypeDescriptor> Types, List<FieldDescriptor> Fields) ReadDescriptors(RimeReader p_Reader, StreamingPartitionHeader p_Header)
    {
        var s_Strings = ReadTypeStrings(p_Reader, p_Header);

        var s_Fields = new List<FieldDescriptor>((int)p_Header.FieldDescriptorCount);
        for (var i = 0; i < p_Header.FieldDescriptorCount; ++i)
            s_Fields.Add(new FieldDescriptor(p_Reader, s_Strings));

        if (p_Header.Format == EbxFormat.Frostbite2_0)
            p_Reader.Align(16);

        var s_Types = new List<TypeDescriptor>((int)p_Header.TypeDescriptorCount);
        for (var i = 0; i < p_Header.TypeDescriptorCount; ++i)
            s_Types.Add(new TypeDescriptor(p_Reader, s_Strings));

        return (s_Types, s_Fields);
    }

    public static List<InstanceRange> ReadRanges(RimeReader p_Reader, StreamingPartitionHeader p_Header)
    {
        var s_Ranges = new List<InstanceRange>((int)p_Header.RangeCount);
        for (var i = 0; i < p_Header.RangeCount; ++i)
            s_Ranges.Add(new InstanceRange(p_Reader, p_Header.Format));
        return s_Ranges;
    }

    /// <summary>
    /// The partition's GUID and the distinct GUIDs of the partitions it imports, read from the header
    /// and the import table only.
    /// </summary>
    public static (GUID Partition, IReadOnlyCollection<GUID> Imports) ReadPartitionImports(IObjectVariant p_Variant)
    {
        using var s_Source = p_Variant.GetReader();
        var s_Reader = Open(s_Source);
        var s_Header = new StreamingPartitionHeader(s_Reader);
        return (s_Header.PartitionGuid, ReadImportedPartitions(s_Reader, s_Header));
    }

    private static HashSet<GUID> ReadImportedPartitions(RimeReader p_Reader, StreamingPartitionHeader p_Header)
    {
        p_Reader.Align(16);

        var s_Imports = new HashSet<GUID>();
        for (var i = 0; i < p_Header.ImportCount; ++i)
            s_Imports.Add(new ImportEntry(p_Reader).PartitionGuid);

        return s_Imports;
    }

    public static GUID ReadPartitionGuid(IObjectVariant p_Variant)
    {
        // Mounting calls this once per partition: the source's file handle must not outlive the call.
        using var s_Source = p_Variant.GetReader();
        return ReadPartitionGuid(s_Source);
    }

    /// <summary>The GUID of the partition the reader is at, which stays open.</summary>
    public static GUID ReadPartitionGuid(RimeReader p_Source) => new StreamingPartitionHeader(Open(p_Source)).PartitionGuid;

    public static string? ReadPrimaryTypeName(IObjectVariant p_Variant) => ReadIdentity(p_Variant).PrimaryType;

    /// <summary>
    /// The partition's GUID, the type name of its primary instance and the distinct GUIDs of the partitions it imports,
    /// without parsing any instance.
    /// </summary>
    public static (GUID Partition, string? PrimaryType, IReadOnlyCollection<GUID> Imports) ReadIdentity(IObjectVariant p_Variant)
    {
        using var s_Source = p_Variant.GetReader();
        var s_Reader = Open(s_Source);
        var s_Header = new StreamingPartitionHeader(s_Reader);
        var s_Imports = ReadImportedPartitions(s_Reader, s_Header);
        if (s_Header.RangeCount == 0)
            return (s_Header.PartitionGuid, null, s_Imports);

        var (s_Types, _) = ReadDescriptors(s_Reader, s_Header);
        var s_Ranges = ReadRanges(s_Reader, s_Header);

        if (s_Header.Format != EbxFormat.Frostbite2_0)
            return (s_Header.PartitionGuid, s_Types[s_Ranges[0].TypeDescriptorIndex].Name, s_Imports);

        // The instance GUIDs, until the header's primary one.
        s_Reader.Seek(s_Header.MetaSize + s_Header.StringTableSize, SeekOrigin.Begin);
        foreach (var s_Range in s_Ranges)
        {
            var s_Type = s_Types[s_Range.TypeDescriptorIndex];
            for (var i = 0; i < s_Range.Count; ++i)
            {
                if (new GUID(s_Reader).Equals(s_Header.PrimaryInstanceGuid))
                    return (s_Header.PartitionGuid, s_Type.Name, s_Imports);
                s_Reader.Seek(s_Type.Size, SeekOrigin.Current);
            }
        }

        return (s_Header.PartitionGuid, null, s_Imports);
    }

    /// <summary>The type names of the instance ranges, the classes the game makes when it loads the file, from the metadata alone.</summary>
    public static IEnumerable<string?> ReadInstanceTypeNames(byte[] p_Ebx)
    {
        using var s_Source = new RimeReader(new MemoryStream(p_Ebx));
        var s_Reader = Open(s_Source);
        var s_Header = new StreamingPartitionHeader(s_Reader);
        s_Reader.Align(16);
        s_Reader.Seek(s_Header.ImportCount * ImportEntry.SizeOf, SeekOrigin.Current);
        var (s_Types, _) = ReadDescriptors(s_Reader, s_Header);
        return ReadRanges(s_Reader, s_Header).ConvertAll(p_Range => s_Types[p_Range.TypeDescriptorIndex].Name);
    }
}
