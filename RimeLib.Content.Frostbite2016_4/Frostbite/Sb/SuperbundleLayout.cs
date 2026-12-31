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

/// <summary>What a superbundle's toc lists, with the files it is stored in.</summary>
internal sealed class TocLayout : SuperbundleLayout
{
    private readonly TocFlags m_Flags;

    public TocLayout(string p_Path, CasStorage p_Storage)
    {
        using var s_File = new RimeReader(new MemoryStream(File.ReadAllBytes(p_Path), false));
        FileObfuscation.Deserialize(s_File, out var s_Content, out _, true);

        // Offsets count from behind the signature
        using var s_Reader = new LimitedRimeReader(s_Content, s_Content.Length - s_Content.Position, false) { Endianness = Endianness.BigEndian };

        Toc s_Toc;
        try
        {
            s_Toc = new Toc(s_Reader);
        }
        catch (InvalidDataException s_Error)
        {
            throw new InvalidDataException($"The toc '{p_Path}' can't be read: {s_Error.Message}", s_Error);
        }

        m_Flags = s_Toc.Flags;
        Bundles = Array.ConvertAll(s_Toc.Bundles, p_Bundle => Place(p_Bundle, p_Path, p_Storage));
        Chunks = Array.ConvertAll(s_Toc.Chunks, p_Chunk => (p_Chunk.Id, new CasLocation(p_Storage.GetFile(p_Chunk.File), p_Chunk.Offset, p_Chunk.Size)));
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

    private static BundleInfo Place(TocBundle p_Bundle, string p_Path, CasStorage p_Storage)
    {
        if (p_Bundle.Plan != null)
        {
            var s_Content = PlacedBundle.Place(p_Bundle.Plan, p_Storage);
            return new PlacedBundle(p_Bundle.Name, () => s_Content);
        }

        return new PlacedBundle(p_Bundle.Name, () =>
        {
            using var s_File = new RimeReader(SharedFileStream.Open(Path.ChangeExtension(p_Path, ".sb")), Endianness.BigEndian);
            return PlacedBundle.Place(p_Bundle.ReadPlan(s_File), p_Storage);
        });
    }
}
