namespace RimeLib.Modding;

/// <summary>
/// One game's saved changes in a project folder:
/// <list type="bullet">
/// <item><c>changes/&lt;alias&gt;/&lt;partition&gt;.changes.json</c>: a game partition's entries (<see cref="PartitionChanges"/>);</item>
/// <item><c>changes/&lt;alias&gt;/&lt;partition&gt;.removed.json</c>: a game partition the project removes. A file of its own
/// rather than a flag inside the changes file, so opening a project knows what is removed from the file names alone,
/// without reading every change file (they are read when their partition is first opened);</item>
/// <item><c>changes/&lt;alias&gt;/&lt;partition&gt;.added.json</c>: which change group an added partition belongs to (the
/// partition file itself is the engine's partition JSON, with no room for it);</item>
/// <item><c>assets/&lt;alias&gt;/&lt;partition&gt;.partition.json</c>: a partition the project adds, whole, in its engine's
/// partition JSON (an added asset has no game original to record entries against).</item>
/// </list>
/// One file per asset, so two people editing different assets never touch the same file, and a diff shows which
/// assets changed. Paths are the partition names in lower case (names compare without case in the game), with
/// their folders as folders.
/// </summary>
/// <remarks>
/// Writing is deterministic: the same changes always give the same text (keys in a fixed order, indented, "\n"
/// line ends, a final newline), and a file whose text wouldn't change isn't written, so saving without changes
/// leaves nothing for source control to see. Entries keep their order in the file rather than being sorted:
/// they apply in order, and sorting would change what they do.
/// </remarks>
public sealed class ChangeStore
{
    public const string ChangesFolderName = "changes";
    public const string AssetsFolderName = "assets";
    public const string ChangesExtension = ".changes.json";
    public const string PartitionExtension = ".partition.json";
    public const string RemovedExtension = ".removed.json";
    public const string AddedExtension = ".added.json";

    private readonly Dictionary<string, string> m_Changed = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> m_Removed = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> m_Added = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> m_AddedMarks = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Reads which assets have files (their contents are read when asked for).</summary>
    public ChangeStore(string p_ProjectFolder, string p_GameAlias)
    {
        ChangesFolder = Path.Combine(p_ProjectFolder, ChangesFolderName, p_GameAlias);
        AssetsFolder = Path.Combine(p_ProjectFolder, AssetsFolderName, p_GameAlias);
        Scan(ChangesFolder, ChangesExtension, m_Changed);
        Scan(ChangesFolder, RemovedExtension, m_Removed);
        Scan(AssetsFolder, PartitionExtension, m_Added);
        Scan(ChangesFolder, AddedExtension, m_AddedMarks);
    }

    public string ChangesFolder { get; }

    public string AssetsFolder { get; }

    /// <summary>Game partitions with a change file (entries or removed), by name as stored in the file name (lower case).</summary>
    public IReadOnlyCollection<string> ChangedPartitions => m_Changed.Keys;

    /// <summary>Game partitions the project removes.</summary>
    public IReadOnlyCollection<string> RemovedPartitions => m_Removed.Keys;

    public bool IsRemoved(string p_Partition) => m_Removed.ContainsKey(p_Partition);

    /// <summary>A removed partition's mark (its name and GUID), or none.</summary>
    public PartitionChanges? ReadRemoved(string p_Partition) =>
        m_Removed.TryGetValue(p_Partition, out var s_Path) ? PartitionChanges.FromText(File.ReadAllText(s_Path)) : null;

    public void WriteRemoved(string p_Partition, Frostbite.Core.GUID p_PartitionGuid, string? p_Group = null)
    {
        var s_Path = PathOf(ChangesFolder, p_Partition, RemovedExtension);
        WriteText(s_Path, new PartitionChanges { Name = p_Partition, PartitionGuid = p_PartitionGuid, Removed = true, Group = p_Group }.ToText());
        m_Removed[p_Partition] = s_Path;
    }

    public void DeleteRemoved(string p_Partition)
    {
        if (m_Removed.Remove(p_Partition, out var s_Path))
            Delete(s_Path, ChangesFolder);
    }

    /// <summary>Partitions the project adds.</summary>
    public IReadOnlyCollection<string> AddedPartitions => m_Added.Keys;

    public bool HasChanges(string p_Partition) => m_Changed.ContainsKey(p_Partition);

    public bool IsAdded(string p_Partition) => m_Added.ContainsKey(p_Partition);

    /// <summary>A game partition's saved changes, or none.</summary>
    public PartitionChanges? ReadChanges(string p_Partition) =>
        m_Changed.TryGetValue(p_Partition, out var s_Path) ? PartitionChanges.FromText(File.ReadAllText(s_Path)) : null;

    /// <summary>Writes a game partition's changes (only if the text differs from the file's).</summary>
    public void WriteChanges(PartitionChanges p_Changes)
    {
        var s_Path = PathOf(ChangesFolder, p_Changes.Name, ChangesExtension);
        WriteText(s_Path, p_Changes.ToText());
        m_Changed[p_Changes.Name] = s_Path;
    }

    /// <summary>Deletes a game partition's change file (it's back to the game's own).</summary>
    public void DeleteChanges(string p_Partition)
    {
        if (m_Changed.Remove(p_Partition, out var s_Path))
            Delete(s_Path, ChangesFolder);
    }

    /// <summary>An added partition's JSON (the engine's partition JSON), or none.</summary>
    public string? ReadAddedPartition(string p_Partition) =>
        m_Added.TryGetValue(p_Partition, out var s_Path) ? File.ReadAllText(s_Path) : null;

    /// <summary>The change group an added partition belongs to, or none (saved before groups were recorded for them).</summary>
    public string? AddedGroup(string p_Partition) =>
        m_AddedMarks.TryGetValue(p_Partition, out var s_Path) ? PartitionChanges.FromText(File.ReadAllText(s_Path)).Group : null;

    /// <summary>The bundle an added partition goes into, or none (the level's main bundle).</summary>
    public string? AddedBundle(string p_Partition) =>
        m_AddedMarks.TryGetValue(p_Partition, out var s_Path) ? PartitionChanges.FromText(File.ReadAllText(s_Path)).Bundle : null;

    /// <summary>An added partition's GUID as its mark records it, or none.</summary>
    public Frostbite.Core.GUID? AddedGuid(string p_Partition) =>
        m_AddedMarks.TryGetValue(p_Partition, out var s_Path) ? PartitionChanges.FromText(File.ReadAllText(s_Path)).PartitionGuid : null;

    /// <summary>Writes an added partition, whole, and the mark that says which group it belongs to.</summary>
    public void WriteAddedPartition(string p_Partition, string p_Json, Frostbite.Core.GUID p_PartitionGuid, string? p_Group = null, string? p_Bundle = null)
    {
        var s_Path = PathOf(AssetsFolder, p_Partition, PartitionExtension);
        WriteText(s_Path, p_Json);
        m_Added[p_Partition] = s_Path;

        var s_Mark = PathOf(ChangesFolder, p_Partition, AddedExtension);
        WriteText(s_Mark, new PartitionChanges { Name = p_Partition, PartitionGuid = p_PartitionGuid, Group = p_Group, Bundle = p_Bundle }.ToText());
        m_AddedMarks[p_Partition] = s_Mark;
    }

    public void DeleteAddedPartition(string p_Partition)
    {
        if (m_Added.Remove(p_Partition, out var s_Path))
            Delete(s_Path, AssetsFolder);
        if (m_AddedMarks.Remove(p_Partition, out var s_Mark))
            Delete(s_Mark, ChangesFolder);
    }

    /// <summary>
    /// The file of a partition: its name in lower case, folders as folders. Names are relative game paths; one
    /// that could leave the folder (rooted, or with "." or ".." parts) is refused.
    /// </summary>
    public static string PathOf(string p_Folder, string p_Partition, string p_Extension)
    {
        var s_Parts = p_Partition.ToLowerInvariant().Split('/', '\\');
        if (s_Parts.Length == 0 || s_Parts.Any(p_P => p_P.Length == 0 || p_P is "." or ".." || p_P.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0))
            throw new ArgumentException($"'{p_Partition}' can't be stored as a file name.", nameof(p_Partition));
        return Path.Combine([p_Folder, ..s_Parts[..^1], s_Parts[^1] + p_Extension]);
    }

    /// <summary>Writes text with "\n" line ends and a final newline, through a temporary file, and not at all if the file already holds it.</summary>
    public static void WriteText(string p_Path, string p_Text)
    {
        var s_Text = p_Text.ReplaceLineEndings("\n");
        if (!s_Text.EndsWith('\n'))
            s_Text += "\n";
        if (File.Exists(p_Path) && File.ReadAllText(p_Path) == s_Text)
            return;

        Directory.CreateDirectory(Path.GetDirectoryName(p_Path)!);
        var s_Temp = p_Path + ".tmp";
        File.WriteAllText(s_Temp, s_Text);
        File.Move(s_Temp, p_Path, overwrite: true);
    }

    private static void Scan(string p_Folder, string p_Extension, Dictionary<string, string> p_Into)
    {
        if (!Directory.Exists(p_Folder))
            return;
        foreach (var s_Path in Directory.EnumerateFiles(p_Folder, "*" + p_Extension, SearchOption.AllDirectories))
        {
            var s_Relative = Path.GetRelativePath(p_Folder, s_Path).Replace('\\', '/');
            p_Into[s_Relative[..^p_Extension.Length]] = s_Path;
        }
    }

    /// <summary>Deletes a file and the folders it leaves empty, up to (not including) <paramref name="p_Root"/>.</summary>
    private static void Delete(string p_Path, string p_Root)
    {
        if (File.Exists(p_Path))
            File.Delete(p_Path);
        var s_Root = Path.GetFullPath(p_Root);
        for (var s_Folder = Path.GetDirectoryName(Path.GetFullPath(p_Path));
             s_Folder is not null && s_Folder.Length > s_Root.Length && Directory.Exists(s_Folder) && !Directory.EnumerateFileSystemEntries(s_Folder).Any();
             s_Folder = Path.GetDirectoryName(s_Folder))
            Directory.Delete(s_Folder);
    }
}
