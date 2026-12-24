using System.Globalization;
using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Toolkit.Building;

/// <summary>
/// Writes a superbundle as several, none of whose files is above a size. A Venice Unleashed client keeps each file of a mod in
/// memory in one piece while it downloads it, and its address space has little room for that: one that is too large sends it
/// back to the menu without a word.
/// </summary>
public static class SplitOutput
{
    /// <summary>The largest file a stock client has room for with a margin.</summary>
    public const long c_Limit = 200L << 20;

    // What the files hold around their entries.
    private const long c_Spare = 64 << 10;

    /// <param name="Superbundles">The names of the superbundles, the first of which is the one asked for.</param>
    /// <param name="Bytes">The size of all their files.</param>
    public sealed record Result(IReadOnlyList<string> Superbundles, long Bytes, IReadOnlyList<string> Warnings);

    /// <summary>
    /// Writes the bundles as <paramref name="p_Name"/> and, where one file is not enough, <c>NAME_2</c> and on. The chunks,
    /// with the large mips of the bundles' new textures, go into <paramref name="p_Chunks"/>, <c>CHUNKS_2</c> and on, or into
    /// the builder's payload store, and then the first superbundle lists them.
    /// </summary>
    /// <exception cref="BuildException">A file is above the limit all the same.</exception>
    public static Result Write(SuperbundleBuilder p_Builder, string p_Folder, string p_Name, string p_Chunks, IEngineMounter? p_Catalog = null, long p_Limit = c_Limit)
    {
        var s_Warnings = new List<string>();
        var s_Loose = new List<string>();
        var s_Listed = new List<(GUID, Sha1)>();
        if (EngineInterfaceRegistry.IsSupported<IStreamedChunks>(p_Builder.GetEngineType()))
        {
            EngineInterfaceRegistry.Create<IStreamedChunks>(p_Builder.GetEngineType()).Separate(p_Builder);
            var s_Chunks = TakeChunks(p_Builder);
            if (p_Builder.PayloadStore is { } s_Store)
            {
                s_Listed = s_Chunks.Select(p_C => (p_C.Item.Id, Keep(s_Store, p_C.Item.Chunk))).ToList();
                WithListed(p_Builder, s_Listed);
                s_Chunks = [];
            }

            var s_Parts = Parts(s_Chunks, p_Limit);
            for (var i = 0; i < s_Parts.Count; ++i)
                Add(s_Loose, WithChunks(SuperbundleBuilder.Create(p_Builder.GetEngineType(), Numbered(p_Chunks, i)), s_Parts[i]));
            Leave(p_Folder, p_Chunks, s_Parts.Count);
        }

        s_Warnings.AddRange(SuperbundleOutput.Write(p_Builder, p_Folder, p_Name, p_Catalog));
        var s_Written = new List<string> { p_Name };
        var s_Sizes = p_Builder.GetBundles().Keys.Zip(p_Builder.BundleSizes).ToList();
        if (Size(p_Folder, p_Name) > p_Limit && Parts(EarlyFirst(s_Sizes, p_Name), p_Limit) is { Count: > 1 } s_Bundles)
        {
            s_Written.Clear();
            for (var i = 0; i < s_Bundles.Count; ++i)
                Add(s_Written, WithListed(p_Builder.With(Numbered(p_Name, i), s_Bundles[i]), i == 0 ? s_Listed : []));
        }

        Leave(p_Folder, p_Name, s_Written.Count);
        return Finish(p_Folder, [..s_Written, ..s_Loose], p_Limit, s_Sizes, s_Warnings);

        void Add(List<string> p_To, SuperbundleBuilder p_Part)
        {
            s_Warnings.AddRange(SuperbundleOutput.Write(p_Part, p_Folder, p_Part.GetSbName(), p_Catalog));
            p_To.Add(p_Part.GetSbName());
        }
    }

    /// <summary>Writes a superbundle whose chunks are beside its bundles. Those that its file has no room for go into <c>NAME_2</c> and on.</summary>
    /// <exception cref="BuildException">A file is above the limit all the same.</exception>
    public static Result WriteTogether(SuperbundleBuilder p_Builder, string p_Folder, string p_Name, long p_Limit = c_Limit)
    {
        var s_Warnings = SuperbundleOutput.Write(p_Builder, p_Folder, p_Name).ToList();
        var s_Written = new List<string> { p_Name };
        var s_Sizes = p_Builder.GetBundles().Keys.Zip(p_Builder.BundleSizes).ToList();
        if (Size(p_Folder, p_Name) > p_Limit && EngineInterfaceRegistry.IsSupported<IStreamedChunks>(p_Builder.GetEngineType()))
        {
            var s_Parts = Parts(TakeChunks(p_Builder).Prepend((null!, s_Sizes.Sum(p_S => p_S.Second))), p_Limit);
            s_Warnings.Clear();
            for (var i = 0; i < s_Parts.Count; ++i)
            {
                var s_Part = i == 0 ? p_Builder : SuperbundleBuilder.Create(p_Builder.GetEngineType(), Numbered(p_Name, i));
                s_Warnings.AddRange(SuperbundleOutput.Write(WithChunks(s_Part, s_Parts[i].Skip(i == 0 ? 1 : 0)), p_Folder, Numbered(p_Name, i)));
                if (i > 0)
                    s_Written.Add(Numbered(p_Name, i));
            }
        }

        Leave(p_Folder, p_Name, s_Written.Count);
        return Finish(p_Folder, s_Written, p_Limit, s_Sizes, s_Warnings);
    }

    /// <summary>
    /// The bundles in the order to split them in. The game reads the ones named after the level, such as its loading screen
    /// <c>NAME_UiLoadingMp</c>, before a mod can mount another superbundle than the level's own, and waits for them forever.
    /// </summary>
    private static IEnumerable<(string Name, long Size)> EarlyFirst(IEnumerable<(string Name, long Size)> p_Bundles, string p_Name) =>
        p_Bundles.OrderBy(p_B => p_B.Name.StartsWith(p_Name + "_", StringComparison.OrdinalIgnoreCase) ? 0 : p_B.Name.Equals(p_Name, StringComparison.OrdinalIgnoreCase) ? 1 : 2);

    /// <summary>The superbundle's chunks as they are stored, so that they take the room they are said to; it is left without them.</summary>
    private static List<(StoredChunk Item, long Size)> TakeChunks(SuperbundleBuilder p_Builder)
    {
        var s_Stored = EngineInterfaceRegistry.Create<IStreamedChunks>(p_Builder.GetEngineType()).Store(p_Builder.GetChunks()).Select(p_C => (p_C, p_C.Size)).ToList();
        p_Builder.GetChunks().Clear();
        return s_Stored;
    }

    private static SuperbundleBuilder WithListed(SuperbundleBuilder p_Builder, IEnumerable<(GUID Id, Sha1 Hash)> p_Chunks)
    {
        foreach (var (s_Id, s_Hash) in p_Chunks)
            p_Builder.WithCasTocChunk(s_Id, s_Hash);
        return p_Builder;
    }

    private static Sha1 Keep(IPayloadStore p_Store, IChunkObject p_Chunk)
    {
        using var s_Reader = p_Chunk.GetReader();
        var s_Data = s_Reader.BaseStream is ZlibRimeReader s_Compressed ? s_Compressed.GetRawBytes() : s_Reader.ReadBytes((int)(s_Reader.Length - s_Reader.Position));
        var s_Hash = Sha1.FromData(s_Data);
        p_Store.Add(s_Hash, s_Data);
        return s_Hash;
    }

    private static SuperbundleBuilder WithChunks(SuperbundleBuilder p_Builder, IEnumerable<StoredChunk> p_Chunks)
    {
        foreach (var s_Chunk in p_Chunks)
            p_Builder.WithChunk(s_Chunk.Id, s_Chunk.Chunk);
        return p_Builder;
    }

    /// <summary>Deletes those that an earlier build needed more of.</summary>
    private static void Leave(string p_Folder, string p_Base, int p_Count)
    {
        for (var i = p_Count; File.Exists(Path.Join(p_Folder, Numbered(p_Base, i) + ".toc")); ++i)
        {
            File.Delete(Path.Join(p_Folder, Numbered(p_Base, i) + ".toc"));
            File.Delete(Path.Join(p_Folder, Numbered(p_Base, i) + ".sb"));
        }
    }

    private static Result Finish(string p_Folder, IReadOnlyList<string> p_Written, long p_Limit, IEnumerable<(string Name, long Size)> p_Bundles, IReadOnlyList<string> p_Warnings)
    {
        var s_Files = p_Written.SelectMany(p_S => new[] { (p_S + ".sb", Size(p_Folder, p_S)), (p_S + ".toc", Size(p_Folder, p_S, ".toc")) }).ToList();
        Check(s_Files, p_Limit, p_Bundles);
        return new Result(p_Written, s_Files.Sum(p_F => p_F.Item2), p_Warnings);
    }

    private static long Size(string p_Folder, string p_Name, string p_Kind = ".sb") => new FileInfo(Path.Join(p_Folder, p_Name + p_Kind)).Length;

    /// <summary>Refuses files that are above the limit, and names the largest entries.</summary>
    public static void Check(IEnumerable<(string Name, long Size)> p_Files, long p_Limit, IEnumerable<(string Name, long Size)>? p_Entries = null)
    {
        var s_Large = p_Files.Where(p_F => p_F.Size > p_Limit).ToList();
        if (s_Large.Count == 0)
            return;

        var s_Entries = (p_Entries ?? []).Where(p_E => p_E.Size > p_Limit / 2).OrderByDescending(p_E => p_E.Size).ToList();
        throw new BuildException(BuildError.TooLarge, $"A client cannot download {string.Join(", ", s_Large.Select(Said))}: the largest file may have {Megabytes(p_Limit)}." +
                                                     (s_Entries.Count == 0 ? "" : $" Its bundles cannot be split: {string.Join(", ", s_Entries.Select(Said))}."));

        static string Said((string Name, long Size) p_File) => $"{p_File.Name} with {Megabytes(p_File.Size)}";
        static string Megabytes(long p_Size) => string.Create(CultureInfo.InvariantCulture, $"{p_Size / 1048576.0:0.0} MB");
    }

    /// <summary>
    /// The items in as few parts as their order allows, none above the limit unless one item is. An item goes into the first
    /// part with room for it, so the first item is in the first part.
    /// </summary>
    public static IReadOnlyList<IReadOnlyList<T>> Parts<T>(IEnumerable<(T Item, long Size)> p_Items, long p_Limit)
    {
        var s_Parts = new List<(List<T> Items, long Size)>();
        foreach (var (s_Item, s_Size) in p_Items)
        {
            var i = s_Parts.FindIndex(p_P => p_P.Size + s_Size <= p_Limit - System.Math.Min(c_Spare, p_Limit / 16));
            if (i < 0)
            {
                s_Parts.Add(([s_Item], s_Size));
                continue;
            }

            s_Parts[i].Items.Add(s_Item);
            s_Parts[i] = (s_Parts[i].Items, s_Parts[i].Size + s_Size);
        }

        return s_Parts.Select(p_P => (IReadOnlyList<T>)p_P.Items).ToList();
    }

    private static string Numbered(string p_Base, int p_Index) => p_Index == 0 ? p_Base : $"{p_Base}_{p_Index + 1}";
}
