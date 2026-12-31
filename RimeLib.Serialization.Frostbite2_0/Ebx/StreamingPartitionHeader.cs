using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace RimeLib.Serialization.Frostbite2_0.Ebx;

public class StreamingPartitionHeader : IFbSerializable
{
    public static int SizeOf(EbxFormat p_Format) => p_Format switch
    {
        EbxFormat.Frostbite2_0 => 80,
        EbxFormat.Frostbite2013_2 => 56,
        _ => 64,
    };

    /// <summary>Which layout the file has. That of Frostbite 2018.2 only shows in the descriptors: until those are read it is taken for 2016.4's.</summary>
    public EbxFormat Format { get; set; }

    public uint Magic { get; set; }
    public uint MetaSize { get; set; }
    public uint PayloadSize { get; set; }
    public uint ImportCount { get; set; }

    /// <summary>The instance ranges, those of exported instances first.</summary>
    public uint RangeCount { get; set; }
    public uint ExportedRangeCount { get; set; }

    /// <summary>The distinct types of the instances; Frostbite 2 has one range for each.</summary>
    public uint TypeCount { get; set; }
    public uint TypeDescriptorCount { get; set; }
    public uint FieldDescriptorCount { get; set; }
    public uint TypeStringTableSize { get; set; }
    public uint StringTableSize { get; set; }
    public uint ArrayCount { get; set; }
    public uint ArrayOffset { get; set; }
    public GUID PartitionGuid { get; set; } = GUID.Empty;

    /// <summary>In Frostbite 2 only; later the first instance is the primary one.</summary>
    public GUID PrimaryInstanceGuid { get; set; } = GUID.Empty;

    /// <summary>From Frostbite 2016.4 on.</summary>
    public uint BoxedValueCount { get; set; }
    public uint BoxedValueOffset { get; set; }

    public StreamingPartitionHeader()
    {

    }

    public StreamingPartitionHeader(RimeReader p_Reader)
    {
        Deserialize(p_Reader);
    }

    public bool Serialize(RimeWriter p_Writer)
    {
        p_Writer.Write(Magic);
        p_Writer.Write(MetaSize);
        p_Writer.Write(PayloadSize);
        p_Writer.Write(ImportCount);
        if (Format == EbxFormat.Frostbite2_0)
        {
            p_Writer.Write(0u);
            p_Writer.Write(TypeCount);
            p_Writer.Write(TypeDescriptorCount);
            p_Writer.Write(FieldDescriptorCount);
            p_Writer.Write(TypeStringTableSize);
        }
        else
        {
            p_Writer.Write(checked((ushort)RangeCount));
            p_Writer.Write(checked((ushort)ExportedRangeCount));
            p_Writer.Write(checked((ushort)TypeCount));
            p_Writer.Write(checked((ushort)TypeDescriptorCount));
            p_Writer.Write(checked((ushort)FieldDescriptorCount));
            p_Writer.Write(checked((ushort)TypeStringTableSize));
        }

        p_Writer.Write(StringTableSize);
        p_Writer.Write(ArrayCount);
        p_Writer.Write(ArrayOffset);
        PartitionGuid.Serialize(p_Writer);
        if (Format == EbxFormat.Frostbite2_0)
            PrimaryInstanceGuid.Serialize(p_Writer);

        if (Format >= EbxFormat.Frostbite2016_4)
        {
            p_Writer.Write(BoxedValueCount);
            p_Writer.Write(BoxedValueOffset);
        }

        return true;
    }

    public bool Serialize([NotNullWhen(true)] out byte[]? p_Data)
    {
        var s_Stream = new MemoryStream();
        using var s_Writer = new RimeWriter(s_Stream);

        if (Serialize(s_Writer))
        {
            p_Data = s_Stream.ToArray();
            return true;
        }

        p_Data = null;
        return false;
    }

    public void Deserialize(RimeReader p_Reader)
    {
        Magic = p_Reader.ReadUInt32();
        MetaSize = p_Reader.ReadUInt32();
        PayloadSize = p_Reader.ReadUInt32();
        ImportCount = p_Reader.ReadUInt32();

        // Frostbite 2 has a 0 where later files have their two range counts, and every file has an instance.
        RangeCount = p_Reader.ReadUInt16();
        ExportedRangeCount = p_Reader.ReadUInt16();
        Format = Magic == EbxFile.BoxedValuesMagic ? EbxFormat.Frostbite2016_4
            : RangeCount == 0 && ExportedRangeCount == 0 ? EbxFormat.Frostbite2_0 : EbxFormat.Frostbite2013_2;

        if (Format == EbxFormat.Frostbite2_0)
        {
            RangeCount = ExportedRangeCount = TypeCount = p_Reader.ReadUInt32();
            TypeDescriptorCount = p_Reader.ReadUInt32();
            FieldDescriptorCount = p_Reader.ReadUInt32();
            TypeStringTableSize = p_Reader.ReadUInt32();
        }
        else
        {
            TypeCount = p_Reader.ReadUInt16();
            TypeDescriptorCount = p_Reader.ReadUInt16();
            FieldDescriptorCount = p_Reader.ReadUInt16();
            TypeStringTableSize = p_Reader.ReadUInt16();
        }

        StringTableSize = p_Reader.ReadUInt32();
        ArrayCount = p_Reader.ReadUInt32();
        ArrayOffset = p_Reader.ReadUInt32();
        PartitionGuid = new GUID(p_Reader);
        if (Format == EbxFormat.Frostbite2_0)
            PrimaryInstanceGuid = new GUID(p_Reader);

        if (Format >= EbxFormat.Frostbite2016_4)
        {
            BoxedValueCount = p_Reader.ReadUInt32();
            BoxedValueOffset = p_Reader.ReadUInt32();
        }
    }

    public void Deserialize(byte[] p_Data)
    {
        using var s_Reader = new RimeReader(new MemoryStream(p_Data));

        Deserialize(s_Reader);
    }
}