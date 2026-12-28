using RimeLib.Content.Frostbite2021_1.Frostbite.Cas;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Fs;
using RimeLib.IO;
using RimeLib.IO.Conversion;

namespace RimeLib.Content.Frostbite2021_1.Frostbite.Sb;

/// <summary>A bundle as its toc lists it: where its manifest is, then where each entry the manifest names is.</summary>
public sealed record BundleInfo(string Name, CasLocation Manifest, CasLocation[] Entries);

/// <summary>
/// A superbundle's toc: a big endian header, chunks and bundles. The engine looks chunks and bundles up through hash tables in
/// front of the lists, which aren't needed to read all of them. There are no sb files; bundles are listed in the toc itself.
/// </summary>
public sealed class SuperbundleLayout
{
    private const uint c_ChunkIndexMask = 0x00FFFFFF;

    public IReadOnlyList<BundleInfo> Bundles { get; }
    public IReadOnlyList<(GUID Id, CasLocation Location)> Chunks { get; }

    public SuperbundleLayout(string p_Path)
    {
        using var s_File = new RimeReader(new MemoryStream(File.ReadAllBytes(p_Path), false));
        FileObfuscation.Deserialize(s_File, out var s_Content, out _, true);

        // Offsets count from behind the signature
        using var s_Reader = new LimitedRimeReader(s_Content, s_Content.Length - s_Content.Position, false) { Endianness = Endianness.BigEndian };

        var s_Header = new uint[15];
        for (var i = 0; i < s_Header.Length; ++i)
            s_Header[i] = s_Reader.ReadUInt32();

        Bundles = ReadBundles(s_Reader, s_Header[1], s_Header[2], new NameTable(s_Reader, s_Header[8], s_Header[12], s_Header[14], s_Header[13]));
        Chunks = ReadChunks(s_Reader, s_Header[4], s_Header[5], s_Header[6]);
    }

    private static BundleInfo[] ReadBundles(RimeReader p_Reader, uint p_Offset, uint p_Count, NameTable p_Names)
    {
        var s_Bundles = new BundleInfo[p_Count];
        var s_Records = new (uint Name, long Offset)[p_Count];

        p_Reader.Seek(p_Offset, SeekOrigin.Begin);
        for (var i = 0; i < s_Records.Length; ++i)
        {
            var s_Name = p_Reader.ReadUInt32();
            p_Reader.ReadUInt32(); // Size and flags
            s_Records[i] = (s_Name, p_Reader.ReadInt64());
        }

        for (var i = 0; i < s_Records.Length; ++i)
        {
            var s_Entries = ReadEntries(p_Reader, s_Records[i].Offset);
            s_Bundles[i] = new BundleInfo(p_Names.Read(s_Records[i].Name), s_Entries[0], s_Entries[1..]);
        }

        return s_Bundles;
    }

    private static CasLocation[] ReadEntries(RimeReader p_Reader, long p_Offset)
    {
        p_Reader.Seek(p_Offset + 8, SeekOrigin.Begin);
        var s_FlagsOffset = p_Reader.ReadUInt32();
        var s_Count = p_Reader.ReadInt32();
        var s_DataOffset = p_Reader.ReadUInt32();

        // A flag per entry: whether it names a new cas file or is in the one of the entry before
        p_Reader.Seek(p_Offset + s_FlagsOffset, SeekOrigin.Begin);
        var s_Flags = p_Reader.ReadBytes(s_Count);

        p_Reader.Seek(p_Offset + s_DataOffset, SeekOrigin.Begin);
        var s_Entries = new CasLocation[s_Count];
        var s_CasId = 0u;
        for (var i = 0; i < s_Count; ++i)
        {
            if (s_Flags[i] != 0)
                s_CasId = p_Reader.ReadUInt32();

            s_Entries[i] = new CasLocation(s_CasId, p_Reader.ReadUInt32(), p_Reader.ReadUInt32());
        }

        return s_Entries;
    }

    private static (GUID, CasLocation)[] ReadChunks(RimeReader p_Reader, uint p_IdsOffset, uint p_Count, uint p_LocationsOffset)
    {
        var s_Ids = new (GUID Id, uint Index)[p_Count];

        p_Reader.Seek(p_IdsOffset, SeekOrigin.Begin);
        for (var i = 0; i < s_Ids.Length; ++i)
        {
            // Stored back to front
            var s_Id = p_Reader.ReadBytes(16);
            Array.Reverse(s_Id);
            s_Ids[i] = (GUID.FromBytes(s_Id), p_Reader.ReadUInt32() & c_ChunkIndexMask);
        }

        var s_Chunks = new (GUID, CasLocation)[p_Count];
        for (var i = 0; i < s_Chunks.Length; ++i)
        {
            // The index counts 32 bit values
            p_Reader.Seek(p_LocationsOffset + s_Ids[i].Index * 4L, SeekOrigin.Begin);
            s_Chunks[i] = (s_Ids[i].Id, CasLocation.Read(p_Reader));
        }

        return s_Chunks;
    }
}
