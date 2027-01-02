using RimeLib.Content.Frostbite2016_4.Frostbite.Bundles;
using RimeLib.Content.Frostbite2016_4.Frostbite.Cas;
using RimeLib.Content.Frostbite2016_4.Frostbite.Sb;
using RimeLib.Content.Frostbite.Bundles;
using RimeLib.Frostbite.Fs;
using RimeLib.IO;
using RimeLib.IO.Conversion;

namespace RimeLib.Content.Frostbite2016_4.Building;

/// <summary>
/// How a game writes its superbundles. That differs even between games of one engine version, so it is taken from a bundle the
/// game has.
/// </summary>
/// <param name="HasLongHashes">Whether chunks name their asset by a hash of 64 bits; unknown if no bundle with chunks is installed.</param>
internal sealed record GameFormat(
    bool HasSb,
    TocPacking Packing,
    LoadPlanHeader PlanHeader,
    bool HasInlineManifests,
    LoadOperation ManifestOperation,
    ManifestType ManifestType,
    Endianness ManifestEndianness,
    bool? HasLongHashes)
{
    private const int c_BundleCountOffset = 2 * sizeof(uint);

    public static GameFormat Detect(string p_GamePath, CasStorage p_Storage)
    {
        // The largest tocs say the most about how plans are placed
        var s_Tocs = new[] { "Patch", "Data" }.Select(p_Folder => Path.Join(p_GamePath, p_Folder)).Where(Directory.Exists)
            .SelectMany(p_Folder => new DirectoryInfo(p_Folder).EnumerateFiles("*.toc", SearchOption.AllDirectories))
            .Where(p_File => p_File.Name != "layout.toc").OrderByDescending(p_File => p_File.Length).ThenBy(p_File => p_File.FullName, StringComparer.Ordinal);

        GameFormat? s_Format = null;

        foreach (var s_File in s_Tocs)
        {
            using var s_Reader = Open(s_File.FullName);
            s_Reader.Seek(c_BundleCountOffset, SeekOrigin.Begin);
            if (s_Reader.ReadUInt32() == 0)
                continue;

            s_Reader.Seek(0, SeekOrigin.Begin);
            var s_Found = Detect(new Toc(s_Reader), s_File.FullName, p_Storage);
            s_Format = s_Format == null ? s_Found : s_Format with { HasLongHashes = s_Found?.HasLongHashes };

            if (s_Format?.HasLongHashes != null)
                break;
        }

        return s_Format ?? throw new InvalidDataException($"No bundle of the game in '{p_GamePath}' is installed, so there is nothing to tell how it writes them.");
    }

    private static GameFormat? Detect(Toc p_Toc, string p_Path, CasStorage p_Storage)
    {
        var s_HasSb = !p_Toc.Flags.HasFlag(TocFlags.HasCompressedNames);
        using var s_Sb = s_HasSb ? new RimeReader(SharedFileStream.Open(Path.ChangeExtension(p_Path, ".sb")), Endianness.BigEndian) : null;

        GameFormat? s_Format = null;
        var s_Packing = s_HasSb ? TocPacking.Default : TocPacking.Detect(p_Toc)
            ?? throw new NotSupportedException($"The load plans in '{p_Path}' are placed in a way that isn't known, so it isn't clear how to place new ones.");

        foreach (var s_Bundle in p_Toc.Bundles)
        {
            var s_Plan = s_Bundle.Plan ?? s_Bundle.ReadPlan(s_Sb!);
            var s_Info = new PlacedBundle(s_Bundle.Name, () => PlacedBundle.Place(s_Plan, p_Storage));
            if (!s_Info.IsInstalled)
                continue;

            var s_Manifest = new BundleManifest(s_Info, "");
            s_Format = new GameFormat(s_HasSb, s_Packing, s_Plan.Header, s_Plan.Manifest != null,
                s_Plan.Manifest == null ? s_Plan.Entries[0].Operation & LoadOperation.Delta : LoadOperation.None,
                s_Manifest.Header.Type, s_Manifest.Header.Endianness, s_Manifest.Chunks.Length > 0 ? s_Manifest.Chunks[0].Meta.Hash is long : null);

            // Only one with chunks says how their assets are named
            if (s_Manifest.Chunks.Length > 0)
                break;
        }

        return s_Format;
    }

    private static RimeReader Open(string p_Path)
    {
        var s_File = new RimeReader(SharedFileStream.Open(p_Path));
        FileObfuscation.Deserialize(s_File, out var s_Content, out _, true);
        return new LimitedRimeReader(s_Content, s_Content.Length - s_Content.Position, false) { Endianness = Endianness.BigEndian };
    }
}
