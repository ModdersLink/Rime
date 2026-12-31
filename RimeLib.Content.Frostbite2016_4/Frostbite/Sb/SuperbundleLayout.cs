using System.Text;
using RimeLib.Content.Frostbite2016_4.Frostbite.Cas;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Fs;
using RimeLib.IO;
using RimeLib.IO.Conversion;

namespace RimeLib.Content.Frostbite2016_4.Frostbite.Sb;

/// <summary>The bundles and chunks of a superbundle.</summary>
public class SuperbundleLayout
{
    public IReadOnlyList<BundleInfo> Bundles { get; protected init; } = [];
    public IReadOnlyList<(GUID Id, CasLocation Location)> Chunks { get; protected init; } = [];
}

/// <summary>
/// A superbundle's toc: a big endian header, chunks and bundles. The engine looks chunks and bundles up through hash tables in
/// front of the lists, which aren't needed to read all of them.
/// </summary>
internal sealed class TocLayout : SuperbundleLayout
{
    [Flags]
    private enum TocFlags : uint
    {
        /// <summary>The bundles of the game's own toc that a patch doesn't list are still there.</summary>
        HasBaseBundles = 1,

        /// <summary>The chunks of the game's own toc that a patch doesn't list are still there.</summary>
        HasBaseChunks = 2,

        /// <summary>The bundles' names are Huffman coded, and there is no sb file: the bundles are in the toc.</summary>
        HasCompressedNames = 4,
    }

    private const uint c_ChunkIndexMask = 0x00FFFFFF;
    private const int c_ChunkOperationShift = 24;
    private const uint c_BundleSizeMask = 0x3FFFFFFF;

    private readonly TocFlags m_Flags;

    public TocLayout(string p_Path, CasStorage p_Storage)
    {
        using var s_File = new RimeReader(new MemoryStream(File.ReadAllBytes(p_Path), false));
        FileObfuscation.Deserialize(s_File, out var s_Content, out _, true);

        // Offsets count from behind the signature
        using var s_Reader = new LimitedRimeReader(s_Content, s_Content.Length - s_Content.Position, false) { Endianness = Endianness.BigEndian };

        var s_Header = ReadNumbers(s_Reader, 12);
        m_Flags = (TocFlags)s_Header[11];

        if ((m_Flags & ~(TocFlags.HasBaseBundles | TocFlags.HasBaseChunks | TocFlags.HasCompressedNames)) != 0)
            throw new InvalidDataException($"The toc '{p_Path}' has unknown flags ({s_Header[11]:X}).");

        var s_Names = s_Header[8];
        Func<uint, string> s_ReadName;

        if (m_Flags.HasFlag(TocFlags.HasCompressedNames))
        {
            var s_Counts = ReadNumbers(s_Reader, 3);
            s_ReadName = new NameTable(s_Reader, s_Names, s_Counts[0], s_Counts[2], s_Counts[1]).Read;
        }
        else
        {
            s_Reader.Seek(s_Names, SeekOrigin.Begin);
            var s_All = s_Reader.ReadBytes((int)(s_Reader.Length - s_Names));
            s_ReadName = p_Offset => ReadName(s_All, p_Offset);
        }

        Bundles = ReadBundles(s_Reader, s_Header[1], s_Header[2], s_ReadName, p_Path, p_Storage);
        Chunks = ReadChunks(s_Reader, s_Header[4], s_Header[5], s_Header[6], p_Storage);
    }

    /// <summary>A patch's toc with what is still there of the game's own.</summary>
    public TocLayout(TocLayout p_Base, TocLayout p_Patch)
    {
        var s_Bundles = p_Patch.Bundles.Select(p_Bundle => p_Bundle.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var s_Chunks = p_Patch.Chunks.Select(p_Chunk => p_Chunk.Id).ToHashSet();

        Bundles = p_Patch.m_Flags.HasFlag(TocFlags.HasBaseBundles)
            ? [.. p_Patch.Bundles, .. p_Base.Bundles.Where(p_Bundle => !s_Bundles.Contains(p_Bundle.Name))]
            : p_Patch.Bundles;
        Chunks = p_Patch.m_Flags.HasFlag(TocFlags.HasBaseChunks)
            ? [.. p_Patch.Chunks, .. p_Base.Chunks.Where(p_Chunk => !s_Chunks.Contains(p_Chunk.Id))]
            : p_Patch.Chunks;
    }

    private static uint[] ReadNumbers(RimeReader p_Reader, int p_Count)
    {
        var s_Numbers = new uint[p_Count];
        for (var i = 0; i < p_Count; ++i)
            s_Numbers[i] = p_Reader.ReadUInt32();
        return s_Numbers;
    }

    private static string ReadName(byte[] p_Names, uint p_Offset)
    {
        var s_Name = p_Names.AsSpan((int)p_Offset);
        return Encoding.UTF8.GetString(s_Name[..s_Name.IndexOf((byte)0)]);
    }

    private BundleInfo[] ReadBundles(RimeReader p_Reader, uint p_Offset, uint p_Count, Func<uint, string> p_ReadName, string p_Path, CasStorage p_Storage)
    {
        var s_Bundles = new BundleInfo[p_Count];
        var s_Records = new (uint Name, uint Size, long Offset)[p_Count];

        p_Reader.Seek(p_Offset, SeekOrigin.Begin);
        for (var i = 0; i < s_Records.Length; ++i)
            s_Records[i] = (p_Reader.ReadUInt32(), p_Reader.ReadUInt32(), p_Reader.ReadInt64());

        for (var i = 0; i < s_Records.Length; ++i)
        {
            var (s_Name, s_Size, s_Offset) = s_Records[i];

            if (m_Flags.HasFlag(TocFlags.HasCompressedNames))
            {
                var s_Content = PlacedBundle.Read(p_Reader, s_Offset, p_Storage);
                s_Bundles[i] = new PlacedBundle(p_ReadName(s_Name), () => s_Content);
            }
            else
            {
                s_Bundles[i] = new PlacedBundle(p_ReadName(s_Name), () =>
                {
                    using var s_File = new RimeReader(SharedFileStream.Open(Path.ChangeExtension(p_Path, ".sb")), Endianness.BigEndian);
                    s_File.Seek(s_Offset, SeekOrigin.Begin);
                    using var s_Bundle = new RimeReader(new MemoryStream(s_File.ReadBytes((int)(s_Size & c_BundleSizeMask)), false), Endianness.BigEndian);
                    return PlacedBundle.Read(s_Bundle, 0, p_Storage);
                });
            }
        }

        return s_Bundles;
    }

    private static (GUID, CasLocation)[] ReadChunks(RimeReader p_Reader, uint p_IdsOffset, uint p_Count, uint p_LocationsOffset, CasStorage p_Storage)
    {
        var s_Ids = new (GUID Id, uint Index)[p_Count];

        p_Reader.Seek(p_IdsOffset, SeekOrigin.Begin);
        for (var i = 0; i < s_Ids.Length; ++i)
        {
            // Stored back to front
            var s_Id = p_Reader.ReadBytes(16);
            Array.Reverse(s_Id);
            s_Ids[i] = (GUID.FromBytes(s_Id), p_Reader.ReadUInt32());
        }

        var s_Chunks = new (GUID, CasLocation)[p_Count];
        for (var i = 0; i < s_Chunks.Length; ++i)
        {
            // The index counts 32 bit values
            p_Reader.Seek(p_LocationsOffset + (s_Ids[i].Index & c_ChunkIndexMask) * 4L, SeekOrigin.Begin);
            var s_File = LoadPlan.ReadFile(p_Reader, (LoadOperation)(s_Ids[i].Index >> c_ChunkOperationShift))
                ?? throw new InvalidDataException($"The chunk {s_Ids[i].Id} names no cas file.");
            s_Chunks[i] = (s_Ids[i].Id, new CasLocation(p_Storage.GetFile(s_File), p_Reader.ReadUInt32(), p_Reader.ReadUInt32()));
        }

        return s_Chunks;
    }
}
