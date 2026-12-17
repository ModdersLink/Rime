using System.IO.Compression;
using System.Text;
using Newtonsoft.Json.Linq;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;

namespace RimeLib.Modding;

/// <summary>A patch this one needs applied before it: <c>id &gt;= version</c>.</summary>
public sealed record PatchRequirement(string Id, int MinVersion)
{
    public override string ToString() => $"{Id} >= {MinVersion}";
}

/// <summary>What a <c>.rimepatch</c> is, and what it is for.</summary>
public sealed class RimePatchManifest
{
    public const int CurrentFormat = 1;

    public int Format { get; init; } = CurrentFormat;

    /// <summary>
    /// Identifies the patch across versions (<see cref="PatchRequirement"/> names it): the name it was exported under,
    /// by default its change group's.
    /// </summary>
    public required string Id { get; init; }

    public required string Name { get; init; }

    public int Version { get; init; } = 1;

    public string Author { get; init; } = "";

    public required EngineType Engine { get; init; }

    /// <summary>
    /// The game's internal name (Venice, Warsaw, Havana): the game whose types the changes are made with
    /// (PLAN_MULTIGAME.md, phase 5). Null in patches made before projects named their game.
    /// </summary>
    public string? Game { get; init; }

    /// <summary>The game build the changes were made on (<see cref="GameFingerprint"/>); a different one is a warning.</summary>
    public string? Fingerprint { get; init; }

    /// <summary>The project's change groups this patch was exported from.</summary>
    public List<string> Groups { get; init; } = new();

    public List<PatchRequirement> Requires { get; init; } = new();

    /// <summary>
    /// The patch's changes to partitions the level's superbundle doesn't ship are copied into the level's main bundle
    /// when the level is generated; otherwise they are refused (phase 8). Written only when set.
    /// </summary>
    public bool CopyOutsideChanges { get; init; }

    public JObject ToJson()
    {
        var s_Json = new JObject
        {
        ["format"] = Format,
        ["id"] = Id,
        ["name"] = Name,
        ["version"] = Version,
        ["author"] = Author,
        ["engine"] = Engine.ToString(),
        ["game"] = Game,
        ["fingerprint"] = Fingerprint,
        ["groups"] = new JArray(Groups),
        ["requires"] = new JArray(Requires.Select(p_R => new JObject { ["id"] = p_R.Id, ["version"] = p_R.MinVersion })),
        };
        if (CopyOutsideChanges)
            s_Json["copyOutsideChanges"] = true;
        return s_Json;
    }

    public static RimePatchManifest FromJson(JObject p_Json)
    {
        var s_Format = (int?)p_Json["format"] ?? 0;
        if (s_Format is < 1 or > CurrentFormat)
            throw new InvalidDataException($"This patch has format {s_Format}; this Rime reads up to {CurrentFormat}.");
        return new RimePatchManifest
        {
            Format = s_Format,
            Id = (string?)p_Json["id"] ?? throw new InvalidDataException("The patch manifest has no id."),
            Name = (string?)p_Json["name"] ?? "",
            Version = (int?)p_Json["version"] ?? 1,
            Author = (string?)p_Json["author"] ?? "",
            Engine = Enum.Parse<EngineType>((string?)p_Json["engine"] ?? throw new InvalidDataException("The patch manifest has no engine.")),
            Game = (string?)p_Json["game"],
            Fingerprint = (string?)p_Json["fingerprint"],
            Groups = p_Json["groups"]?.Select(p_G => (string)p_G!).ToList() ?? new(),
            Requires = p_Json["requires"]?.Select(p_R => new PatchRequirement((string)p_R["id"]!, (int)p_R["version"]!)).ToList() ?? new(),
            CopyOutsideChanges = (bool?)p_Json["copyOutsideChanges"] ?? false,
        };
    }
}

/// <summary>
/// A <c>.rimepatch</c>: Rime's instructions for what to apply and create in a game (phase 6, decided 2026-12-14).
/// It holds change entries and added partitions, never game bytes, and stacks with others. Patches are distributed
/// through Venice Unleashed; each player's Rime applies them to vanilla game files (<see cref="PatchApplier"/>) and
/// generates the level from the result (phase 8). Rime also opens them for editing.
/// </summary>
/// <remarks>
/// A zip, laid out like a project's game folder (phase 5), so the same files and code read both:
/// <code>
/// manifest.json
/// changes/&lt;partition&gt;.changes.json    entries for a game partition
/// changes/&lt;partition&gt;.removed.json    a game partition removed
/// assets/&lt;partition&gt;.partition.json   an added partition, whole
/// </code>
/// Written deterministically (files sorted by path, a fixed time stamp, "\n" line ends), so exporting the same
/// changes twice gives the same bytes. Reading refuses a file it doesn't know rather than skipping it: a patch from
/// a newer Rime might otherwise apply only in part.
/// </remarks>
public sealed class RimePatch
{
    public const string Extension = ".rimepatch";
    private const string c_Manifest = "manifest.json";
    private const string c_Bundles = "bundles.json";

    // Zip time stamps can't go before 1980: a fixed one keeps exports byte-identical.
    private static readonly DateTimeOffset s_Stamp = new(1980, 1, 1, 0, 0, 0, TimeSpan.Zero);

    public required RimePatchManifest Manifest { get; init; }

    /// <summary>Entries for game partitions, by partition name.</summary>
    public Dictionary<string, PartitionChanges> Changes { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Game partitions removed, by name.</summary>
    public Dictionary<string, GUID> Removed { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Added partitions, by name: the partition JSON (as a project stores it).</summary>
    public Dictionary<string, string> Added { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// The bundle of the level an added partition goes into, by partition name (<c>bundles.json</c>); one not listed
    /// goes into the level's main bundle.
    /// </summary>
    public Dictionary<string, string> AddedBundles { get; } = new(StringComparer.OrdinalIgnoreCase);

    public bool IsEmpty => Changes.Count == 0 && Removed.Count == 0 && Added.Count == 0;

    public void Write(string p_Path)
    {
        using var s_File = new FileStream(p_Path, FileMode.Create, FileAccess.Write);
        Write(s_File);
    }

    public void Write(Stream p_Stream)
    {
        var s_Files = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            [c_Manifest] = Text(Manifest.ToJson()),
        };
        foreach (var (s_Name, s_Changes) in Changes)
            s_Files[EntryPath(ChangeStore.ChangesFolderName, s_Name, ChangeStore.ChangesExtension)] = Text(s_Changes.ToJson());
        foreach (var (s_Name, s_Guid) in Removed)
            s_Files[EntryPath(ChangeStore.ChangesFolderName, s_Name, ChangeStore.RemovedExtension)] =
                Text(new PartitionChanges { Name = s_Name, PartitionGuid = s_Guid, Removed = true }.ToJson());
        foreach (var (s_Name, s_Json) in Added)
            s_Files[EntryPath(ChangeStore.AssetsFolderName, s_Name, ChangeStore.PartitionExtension)] = Normalize(s_Json);
        if (AddedBundles.Count > 0)
        {
            var s_Bundles = new JObject();
            foreach (var (s_Name, s_Bundle) in AddedBundles.OrderBy(p_B => p_B.Key.ToLowerInvariant(), StringComparer.Ordinal))
                s_Bundles[s_Name.ToLowerInvariant()] = s_Bundle;
            s_Files[c_Bundles] = Text(s_Bundles);
        }

        using var s_Zip = new ZipArchive(p_Stream, ZipArchiveMode.Create, true);
        foreach (var (s_Path, s_Text) in s_Files)
        {
            var s_Entry = s_Zip.CreateEntry(s_Path, CompressionLevel.Optimal);
            s_Entry.LastWriteTime = s_Stamp;
            using var s_Out = s_Entry.Open();
            s_Out.Write(new UTF8Encoding(false).GetBytes(s_Text));
        }
    }

    public static RimePatch Read(string p_Path)
    {
        using var s_File = File.OpenRead(p_Path);
        return Read(s_File);
    }

    public static RimePatch Read(Stream p_Stream)
    {
        using var s_Zip = new ZipArchive(p_Stream, ZipArchiveMode.Read, true);
        var s_ManifestEntry = s_Zip.GetEntry(c_Manifest) ?? throw new InvalidDataException("This isn't a .rimepatch: it has no manifest.json.");
        var s_Patch = new RimePatch { Manifest = RimePatchManifest.FromJson((JObject)ChangeValues.Parse(ReadText(s_ManifestEntry))) };

        foreach (var s_Entry in s_Zip.Entries)
        {
            var s_Path = s_Entry.FullName.Replace('\\', '/');
            if (s_Path.EndsWith('/') || s_Path == c_Manifest)
                continue;
            if (s_Path == c_Bundles)
            {
                foreach (var (s_Name, s_Bundle) in (JObject)ChangeValues.Parse(ReadText(s_Entry)))
                    s_Patch.AddedBundles[s_Name] = (string?)s_Bundle ?? throw new InvalidDataException($"bundles.json has no bundle for {s_Name}.");
                continue;
            }

            if (s_Path.EndsWith(ChangeStore.ChangesExtension, StringComparison.OrdinalIgnoreCase))
            {
                var s_Changes = PartitionChanges.FromText(ReadText(s_Entry));
                s_Patch.Changes[s_Changes.Name] = s_Changes;
            }
            else if (s_Path.EndsWith(ChangeStore.RemovedExtension, StringComparison.OrdinalIgnoreCase))
            {
                var s_Removed = PartitionChanges.FromText(ReadText(s_Entry));
                s_Patch.Removed[s_Removed.Name] = s_Removed.PartitionGuid;
            }
            else if (s_Path.EndsWith(ChangeStore.PartitionExtension, StringComparison.OrdinalIgnoreCase))
            {
                // Added partitions are named by their path (the JSON's own name may be stale after a rename).
                var s_Name = s_Path[(ChangeStore.AssetsFolderName.Length + 1)..^ChangeStore.PartitionExtension.Length];
                s_Patch.Added[s_Name] = ReadText(s_Entry);
            }
            else
                throw new InvalidDataException($"This .rimepatch has a file this Rime doesn't know: {s_Path}.");
        }

        return s_Patch;
    }

    private static string EntryPath(string p_Folder, string p_Partition, string p_Extension) =>
        $"{p_Folder}/{p_Partition.ToLowerInvariant()}{p_Extension}";

    private static string Text(JObject p_Json) => Normalize(p_Json.ToString(Newtonsoft.Json.Formatting.Indented));

    private static string Normalize(string p_Text)
    {
        var s_Text = p_Text.Replace("\r\n", "\n");
        return s_Text.EndsWith('\n') ? s_Text : s_Text + "\n";
    }

    private static string ReadText(ZipArchiveEntry p_Entry)
    {
        using var s_Reader = new StreamReader(p_Entry.Open(), Encoding.UTF8);
        return s_Reader.ReadToEnd();
    }
}
