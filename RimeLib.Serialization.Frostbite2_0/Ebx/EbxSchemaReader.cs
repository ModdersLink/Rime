using System.Collections.Generic;
using System.IO;
using System.Text;
using RimeLib.Frostbite;
using RimeLib.IO;
using RimeLib.IO.Conversion;

namespace RimeLib.Serialization.Frostbite2_0.Ebx;

/// <summary>
/// Frostbite 2 type and field descriptors, as types (see <see cref="EbxSchemaBuilder"/>): the 80-byte header,
/// the imports, the type string table, the field descriptors, then the type descriptors 16-byte aligned.
/// </summary>
public sealed class EbxSchemaReader : IEbxSchemaReader
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public IReadOnlyList<EbxTypeInfo>? ReadTypes(byte[] p_Partition)
    {
        if (p_Partition.Length < StreamingPartitionHeader.SizeOf)
            return null;

        Endianness s_Endianness;
        if (p_Partition[0] == 0xCE && p_Partition[1] == 0xD1 && p_Partition[2] == 0xB2 && p_Partition[3] == 0x0F)
            s_Endianness = Endianness.LittleEndian;
        else if (p_Partition[0] == 0x0F && p_Partition[1] == 0xB2 && p_Partition[2] == 0xD1 && p_Partition[3] == 0xCE)
            s_Endianness = Endianness.BigEndian;
        else
            return null;

        using var s_Reader = new RimeReader(new MemoryStream(p_Partition), s_Endianness, false);
        var s_Header = new StreamingPartitionHeader(s_Reader);
        s_Reader.Seek(s_Header.ImportCount * ImportEntry.SizeOf, SeekOrigin.Current);

        var s_Strings = new Dictionary<uint, string>();
        foreach (var s_String in Encoding.UTF8.GetString(s_Reader.ReadBytes((int)s_Header.TypeStringTableSize)).TrimEnd('\0').Split('\0'))
            s_Strings[Frostbite.Utils.HashQuick(s_String)] = s_String;

        var s_Fields = new List<RawFieldDescriptor>((int)s_Header.FieldDescriptorCount);
        for (var i = 0; i < s_Header.FieldDescriptorCount; ++i)
        {
            var s_Field = new FieldDescriptor(s_Reader, s_Strings);
            s_Fields.Add(new RawFieldDescriptor(s_Field.Name, s_Field.Flags.Type, s_Field.FieldType, s_Field.Offset,
                s_Field.Flags.Homogeneous, s_Field.Flags.LayoutImmutable, s_Field.Flags.Blittable));
        }

        s_Reader.Align(16);

        var s_Types = new List<RawTypeDescriptor>((int)s_Header.TypeDescriptorCount);
        for (var i = 0; i < s_Header.TypeDescriptorCount; ++i)
        {
            var s_Type = new TypeDescriptor(s_Reader, s_Strings);
            s_Types.Add(new RawTypeDescriptor(s_Type.Name, s_Type.Flags.Type, (int)s_Type.LayoutDescriptor, s_Type.FieldCount, s_Type.Alignment, s_Type.Size,
                s_Type.Flags.Homogeneous, s_Type.Flags.LayoutImmutable, s_Type.Flags.Blittable));
        }

        return EbxSchemaBuilder.Build(s_Types, s_Fields);
    }
}
