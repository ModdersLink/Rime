using System.Text;
using RimeLib.Content.Frostbite2016_4.Frostbite.Cas;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.IO.Conversion;

namespace RimeLib.Content.Frostbite2016_4.Frostbite.Sb;

[Flags]
public enum TocFlags : uint
{
    None = 0,

    /// <summary>The bundles of the game's own toc that a patch doesn't list are still there.</summary>
    HasBaseBundles = 1,

    /// <summary>The chunks of the game's own toc that a patch doesn't list are still there.</summary>
    HasBaseChunks = 2,

    /// <summary>The bundles' names are Huffman coded, and there is no sb file: the bundles are in the toc.</summary>
    HasCompressedNames = 4,
}

/// <summary>A bundle in a toc.</summary>
/// <param name="Plan">What it is loaded by. Of a toc with an sb file it has to be read from there.</param>
/// <param name="Offset">
/// Where the plan is stored, in the toc or the sb file. Written plans get a new place, but keep the order of these; those of new
/// bundles go to the end.
/// </param>
public sealed record TocBundle(string Name, LoadPlan? Plan = null, long Offset = long.MaxValue, int Size = 0)
{
    /// <param name="p_Reader">A big endian reader of the sb file.</param>
    public LoadPlan ReadPlan(RimeReader p_Reader)
    {
        p_Reader.Seek(Offset, SeekOrigin.Begin);
        using var s_Reader = new RimeReader(new MemoryStream(p_Reader.ReadBytes(Size), false), Endianness.BigEndian);
        return new LoadPlan(s_Reader);
    }
}

/// <summary>A chunk that a superbundle lists itself.</summary>
/// <param name="Operation">Always names the cas file.</param>
public readonly record struct TocChunk(GUID Id, LoadOperation Operation, CasFileId File, uint Offset, uint Size);

/// <summary>How the plans in a toc are placed, which it doesn't say itself.</summary>
/// <param name="Alignment">Skate's plans start at multiples of 4.</param>
/// <param name="PageSize">
/// A plan doesn't cross the end of a page unless it starts one. Pages have 4096 bytes in most games, but 1 MiB in Veilguard, and
/// PGA Tour has none, which is 0.
/// </param>
public readonly record struct TocPacking(int Alignment, int PageSize)
{
    public static readonly TocPacking Default = new(1, 0x1000);

    private static readonly TocPacking[] s_Known = [Default, new(4, 0x1000), new(1, 0), new(1, 0x100000)];

    /// <summary>The way the plans of a game's toc are placed, or none if it isn't a known one. The more there are, the surer it is.</summary>
    public static TocPacking? Detect(Toc p_Toc)
    {
        var s_Bundles = p_Toc.Bundles.OrderBy(p_Bundle => p_Bundle.Offset).ToArray();
        return s_Known.Cast<TocPacking?>().FirstOrDefault(p_Packing => s_Bundles.Zip(s_Bundles.Skip(1))
            .All(p_Pair => p_Packing!.Value.Place(p_Pair.First.Offset + p_Pair.First.Size, p_Pair.Second.Size) == p_Pair.Second.Offset));
    }

    /// <summary>Where the next plan goes.</summary>
    internal long Place(long p_End, int p_Size)
    {
        // Skate checks for the page before it aligns, so a plan can still cross its end by up to 3 bytes
        var s_Alignment = PageSize != 0 && p_End % PageSize + p_Size > PageSize ? PageSize : Alignment;
        return (p_End + s_Alignment - 1) / s_Alignment * s_Alignment;
    }
}

/// <summary>
/// A superbundle's toc, in big endian: a header, bundles and chunks, each behind the table to look them up, the places of the
/// chunks and the names. Then, if they are compressed, the bundles' load plans follow. Otherwise those are in the sb file.
/// </summary>
public sealed class Toc
{
    private const int c_HeaderCount = 12;
    private const int c_CompressedHeaderCount = 15;
    private const int c_BundleSize = 16;
    private const int c_ChunkSize = 20;
    private const int c_SbAlignment = 4;

    private const uint c_ChunkIndexMask = 0x00FFFFFF;
    private const int c_ChunkOperationShift = 24;
    private const uint c_BundleSizeMask = 0x3FFFFFFF;

    /// <summary>What a bundle's size has set if its plan is in the toc.</summary>
    private const uint c_InToc = 0x40000000;

    public TocFlags Flags { get; init; }
    public TocBundle[] Bundles { get; init; } = [];
    public TocChunk[] Chunks { get; init; } = [];

    public Toc()
    {
    }

    /// <param name="p_Reader">A big endian reader of the toc without its signature.</param>
    public Toc(RimeReader p_Reader)
    {
        var s_Header = ReadNumbers(p_Reader, c_HeaderCount);
        Flags = (TocFlags)s_Header[11];

        if ((Flags & ~(TocFlags.HasBaseBundles | TocFlags.HasBaseChunks | TocFlags.HasCompressedNames)) != 0)
            throw new InvalidDataException($"It has unknown flags ({s_Header[11]:X}).");

        var s_Names = s_Header[8];
        Func<uint, string> s_ReadName;

        if (Flags.HasFlag(TocFlags.HasCompressedNames))
        {
            var s_Counts = ReadNumbers(p_Reader, c_CompressedHeaderCount - c_HeaderCount);
            s_ReadName = new NameTable(p_Reader, s_Names, s_Counts[0], s_Counts[2], s_Counts[1]).Read;
        }
        else
        {
            p_Reader.Seek(s_Names, SeekOrigin.Begin);
            var s_All = p_Reader.ReadBytes((int)(p_Reader.Length - s_Names));
            s_ReadName = p_Offset => ReadName(s_All, p_Offset);
        }

        Bundles = ReadBundles(p_Reader, s_Header[1], s_Header[2], s_ReadName, Flags.HasFlag(TocFlags.HasCompressedNames));
        Chunks = ReadChunks(p_Reader, s_Header[4], s_Header[5], s_Header[6]);
    }

    /// <summary>
    /// Writes the toc without a signature. Bundles and chunks are put in an order their tables allow, which is the one they have
    /// if it does.
    /// </summary>
    /// <param name="p_Writer">A big endian writer at its start, which all offsets count from.</param>
    /// <param name="p_Sb">
    /// A big endian writer at the start of the sb file, for a toc without compressed names. Bundles without a plan are left out
    /// of it and listed with the place they have.
    /// </param>
    public void Serialize(RimeWriter p_Writer, TocPacking p_Packing, RimeWriter? p_Sb = null)
    {
        var s_IsCompressed = Flags.HasFlag(TocFlags.HasCompressedNames);

        var (s_BundleTable, s_BundleOrder) = LookupTable.Create(Array.ConvertAll(Bundles, p_Bundle => LookupTable.GetKey(p_Bundle.Name)));
        var (s_ChunkTable, s_ChunkOrder) = LookupTable.Create(Array.ConvertAll(Chunks, p_Chunk => LookupTable.GetKey(p_Chunk.Id)));

        // Names and plans have the same order, which isn't that of the list
        var s_Stored = Enumerable.Range(0, Bundles.Length).OrderBy(p_Index => Bundles[p_Index].Offset).ToArray();
        var s_Names = Array.ConvertAll(s_Stored, p_Index => Bundles[p_Index].Name);
        var (s_Bits, s_NameOffsets, s_Nodes) = s_IsCompressed ? NameTable.Write(s_Names) : ([], WriteNames(s_Names, out _), []);

        var (s_ChunkIndices, s_ChunkPlaces) = WriteChunkPlaces();

        var s_BundleTableOffset = (s_IsCompressed ? c_CompressedHeaderCount : c_HeaderCount) * sizeof(uint);
        var s_BundlesOffset = Align(s_BundleTableOffset + Bundles.Length * sizeof(int), 8);
        var s_ChunkTableOffset = s_BundlesOffset + Bundles.Length * c_BundleSize;
        var s_ChunksOffset = s_ChunkTableOffset + Chunks.Length * sizeof(int);
        var s_ChunkPlacesOffset = s_ChunksOffset + Chunks.Length * c_ChunkSize;
        var s_NamesOffset = s_ChunkPlacesOffset + s_ChunkPlaces.Length;
        var s_NodesOffset = s_NamesOffset + s_Bits.Length * sizeof(uint);

        var s_Plans = new MemoryStream();
        var s_PlacesOfPlans = s_IsCompressed
            ? WritePlans(s_Stored, s_Plans, s_NodesOffset + s_Nodes.Length * sizeof(int), p_Packing)
            : WriteSb(s_Stored, p_Sb);

        // The second offsets are of the places of encrypted chunks, which there are none of
        foreach (var s_Value in new[] { s_BundleTableOffset, s_BundlesOffset, Bundles.Length, s_ChunkTableOffset, s_ChunksOffset, Chunks.Length,
                     s_ChunkPlacesOffset, s_ChunkPlacesOffset, s_NamesOffset, s_ChunkPlacesOffset, s_ChunkPlaces.Length / sizeof(uint), (int)Flags })
            p_Writer.Write(s_Value);

        if (s_IsCompressed)
        {
            p_Writer.Write(s_Bits.Length);
            p_Writer.Write(s_Nodes.Length);
            p_Writer.Write(s_NodesOffset);
        }

        foreach (var s_Value in s_BundleTable)
            p_Writer.Write(s_Value);
        p_Writer.Align(8);

        foreach (var s_Index in s_BundleOrder)
        {
            var (s_NameIndex, s_Offset, s_Size) = s_PlacesOfPlans[s_Index];
            p_Writer.Write(s_NameOffsets[s_NameIndex]);
            p_Writer.Write((uint)s_Size | (s_IsCompressed ? c_InToc : 0));
            p_Writer.Write(s_Offset);
        }

        foreach (var s_Value in s_ChunkTable)
            p_Writer.Write(s_Value);

        foreach (var s_Index in s_ChunkOrder)
        {
            // Stored back to front
            var s_Id = Chunks[s_Index].Id.Id;
            Array.Reverse(s_Id);
            p_Writer.Write(s_Id);
            p_Writer.Write(s_ChunkIndices[s_Index]);
        }

        p_Writer.Write(s_ChunkPlaces);

        if (s_IsCompressed)
        {
            foreach (var s_Value in s_Bits)
                p_Writer.Write(s_Value);
            foreach (var s_Node in s_Nodes)
                p_Writer.Write(s_Node);
            p_Writer.Write(s_Plans.ToArray());
        }
        else
        {
            WriteNames(s_Names, out var s_All);
            p_Writer.Write(s_All);
        }
    }

    /// <summary>Writes where the chunks are stored, sorted by the bytes of their ids, and says where in there each of them is.</summary>
    private (uint[] Indices, byte[] Places) WriteChunkPlaces()
    {
        var s_Indices = new uint[Chunks.Length];
        var s_Places = new MemoryStream();

        using (var s_Writer = new RimeWriter(s_Places, Endianness.BigEndian))
        {
            foreach (var (s_Index, s_Chunk) in Chunks.Index().OrderBy(p_Chunk => p_Chunk.Item.Id.Id, Comparer<byte[]>.Create((p_A, p_B) => p_A.AsSpan().SequenceCompareTo(p_B))))
            {
                if (!LoadPlan.NamesFile(s_Chunk.Operation))
                    throw new InvalidDataException($"The chunk {s_Chunk.Id} names no cas file.");

                // The index counts 32 bit values
                var s_Place = (uint)(s_Writer.Position / sizeof(uint));
                if (s_Place > c_ChunkIndexMask)
                    throw new InvalidDataException("A toc can't have this many chunks.");

                s_Indices[s_Index] = (uint)s_Chunk.Operation << c_ChunkOperationShift | s_Place;
                s_Chunk.File.Serialize(s_Writer, s_Chunk.Operation.HasFlag(LoadOperation.DetailedFile));
                s_Writer.Write(s_Chunk.Offset);
                s_Writer.Write(s_Chunk.Size);
            }
        }

        return (s_Indices, s_Places.ToArray());
    }

    private (int NameIndex, long Offset, int Size)[] WritePlans(int[] p_Stored, MemoryStream p_Stream, int p_Start, TocPacking p_Packing)
    {
        var s_Places = new (int, long, int)[Bundles.Length];

        foreach (var (s_NameIndex, s_Index) in p_Stored.Index())
        {
            var s_Data = WritePlan(Bundles[s_Index]) ?? throw new InvalidDataException($"The bundle '{Bundles[s_Index].Name}' has no load plan.");
            var s_Offset = p_Packing.Place(p_Start + p_Stream.Position, s_Data.Length);

            p_Stream.Write(new byte[s_Offset - p_Start - p_Stream.Position]);
            p_Stream.Write(s_Data);
            s_Places[s_Index] = (s_NameIndex, s_Offset, s_Data.Length);
        }

        return s_Places;
    }

    private (int NameIndex, long Offset, int Size)[] WriteSb(int[] p_Stored, RimeWriter? p_Sb)
    {
        var s_Places = new (int, long, int)[Bundles.Length];

        foreach (var (s_NameIndex, s_Index) in p_Stored.Index())
        {
            var s_Bundle = Bundles[s_Index];
            if (WritePlan(s_Bundle) is not { } s_Data)
            {
                s_Places[s_Index] = (s_NameIndex, s_Bundle.Offset, s_Bundle.Size);
                continue;
            }

            if (p_Sb == null)
                throw new ArgumentException($"The load plan of bundle '{s_Bundle.Name}' needs an sb file.", nameof(p_Sb));

            p_Sb.Align(c_SbAlignment);
            s_Places[s_Index] = (s_NameIndex, p_Sb.Position, s_Data.Length);
            p_Sb.Write(s_Data);
        }

        return s_Places;
    }

    private static byte[]? WritePlan(TocBundle p_Bundle)
    {
        if (p_Bundle.Plan == null)
            return null;

        var s_Stream = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Stream, Endianness.BigEndian))
            p_Bundle.Plan.Serialize(s_Writer);
        return s_Stream.ToArray();
    }

    private static uint[] WriteNames(string[] p_Names, out byte[] p_All)
    {
        var s_All = new MemoryStream();
        var s_Offsets = Array.ConvertAll(p_Names, p_Name =>
        {
            var s_Offset = (uint)s_All.Position;
            s_All.Write([.. Encoding.UTF8.GetBytes(p_Name), 0]);
            return s_Offset;
        });

        p_All = s_All.ToArray();
        return s_Offsets;
    }

    private static int Align(int p_Offset, int p_Alignment) => (p_Offset + p_Alignment - 1) / p_Alignment * p_Alignment;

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

    private static TocBundle[] ReadBundles(RimeReader p_Reader, uint p_Offset, uint p_Count, Func<uint, string> p_ReadName, bool p_HasPlans)
    {
        var s_Records = new (uint Name, uint Size, long Offset)[p_Count];

        p_Reader.Seek(p_Offset, SeekOrigin.Begin);
        for (var i = 0; i < s_Records.Length; ++i)
            s_Records[i] = (p_Reader.ReadUInt32(), p_Reader.ReadUInt32(), p_Reader.ReadInt64());

        return Array.ConvertAll(s_Records, p_Record =>
        {
            LoadPlan? s_Plan = null;

            if (p_HasPlans)
            {
                p_Reader.Seek(p_Record.Offset, SeekOrigin.Begin);
                s_Plan = new LoadPlan(p_Reader);
            }

            return new TocBundle(p_ReadName(p_Record.Name), s_Plan, p_Record.Offset, (int)(p_Record.Size & c_BundleSizeMask));
        });
    }

    private static TocChunk[] ReadChunks(RimeReader p_Reader, uint p_IdsOffset, uint p_Count, uint p_PlacesOffset)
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

        return Array.ConvertAll(s_Ids, p_Chunk =>
        {
            // The index counts 32 bit values
            p_Reader.Seek(p_PlacesOffset + (p_Chunk.Index & c_ChunkIndexMask) * (long)sizeof(uint), SeekOrigin.Begin);
            var s_Operation = (LoadOperation)(p_Chunk.Index >> c_ChunkOperationShift);
            var s_File = LoadPlan.ReadFile(p_Reader, s_Operation) ?? throw new InvalidDataException($"The chunk {p_Chunk.Id} names no cas file.");
            return new TocChunk(p_Chunk.Id, s_Operation, s_File, p_Reader.ReadUInt32(), p_Reader.ReadUInt32());
        });
    }
}
