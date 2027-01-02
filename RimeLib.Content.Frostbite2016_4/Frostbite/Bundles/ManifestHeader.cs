using System.Buffers.Binary;
using RimeLib.Content.Frostbite.Bundles;
using RimeLib.IO;
using RimeLib.IO.Conversion;

namespace RimeLib.Content.Frostbite2016_4.Frostbite.Bundles;

/// <summary>The start of a bundle's manifest, which its offsets count from. In front of it is only its size, always in big endian.</summary>
/// <param name="Endianness">The byte order of all but the chunk metas: big as in 2013.2, or little since 2021.1.</param>
public sealed record ManifestHeader(ManifestType Type, Endianness Endianness, uint PartitionCount, uint ResourceCount, uint ChunkCount,
    uint NamesOffset, uint ChunkMetaOffset, int ChunkMetaSize)
{
    internal const int Size = 8 * sizeof(uint);

    public uint EntryCount => PartitionCount + ResourceCount + ChunkCount;

    /// <summary>Whether the partitions are stored as dbx rather than ebx.</summary>
    public bool IsDbx => Type is ManifestType.PecmDbx or ManifestType.PecnDbx or ManifestType.ArieDbx;

    /// <summary>Reads the header and leaves the reader in the manifest's byte order.</summary>
    public static ManifestHeader Read(RimeReader p_Reader)
    {
        p_Reader.Endianness = Endianness.BigEndian;
        var s_Type = (ManifestType)p_Reader.ReadUInt32();

        if (!IsSupported(s_Type))
        {
            p_Reader.Endianness = Endianness.LittleEndian;
            var s_Swapped = (ManifestType)BinaryPrimitives.ReverseEndianness((uint)s_Type);
            s_Type = IsSupported(s_Swapped) ? s_Swapped : throw new InvalidDataException($"A bundle's manifest has an unknown type ({(uint)s_Type:X8}).");
        }

        var s_Count = p_Reader.ReadUInt32();
        var s_Header = new ManifestHeader(s_Type, p_Reader.Endianness, p_Reader.ReadUInt32(), p_Reader.ReadUInt32(), p_Reader.ReadUInt32(),
            p_Reader.ReadUInt32(), p_Reader.ReadUInt32(), p_Reader.ReadInt32());

        return s_Header.EntryCount == s_Count ? s_Header
            : throw new InvalidDataException($"A bundle's manifest has {s_Count} entries, but {s_Header.PartitionCount} partitions, {s_Header.ResourceCount} resources and {s_Header.ChunkCount} chunks.");
    }

    /// <summary>Writes the header and leaves the writer in the manifest's byte order.</summary>
    public void Serialize(RimeWriter p_Writer)
    {
        p_Writer.Endianness = Endianness;
        p_Writer.Write((uint)Type);
        p_Writer.Write(EntryCount);
        p_Writer.Write(PartitionCount);
        p_Writer.Write(ResourceCount);
        p_Writer.Write(ChunkCount);
        p_Writer.Write(NamesOffset);
        p_Writer.Write(ChunkMetaOffset);
        p_Writer.Write(ChunkMetaSize);
    }

    private static bool IsSupported(ManifestType p_Type) => p_Type is ManifestType.PecmEbx or ManifestType.PecmDbx
        or ManifestType.PecnEbx or ManifestType.PecnDbx or ManifestType.ArieEbx or ManifestType.ArieDbx;
}
