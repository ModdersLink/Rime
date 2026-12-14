namespace RimeLib.Editor.Caches;

/// <summary>
/// A game's folder of rebuildable files, <c>.rime/cache/&lt;alias&gt;/</c> in the project (gitignored).
/// Clearing deletes its contents; the caches that write there fill it again on their own.
/// </summary>
public sealed class FolderCache(string p_Folder) : IGameCache
{
    public string Name => "Disk cache";

    public string Description => "Files kept between sessions to save work (e.g. partition types). Safe to delete.";

    public string? Location { get; } = p_Folder;

    public bool CanRebuild => false;

    public CacheSize MeasureSize()
    {
        if (!Directory.Exists(Location))
            return CacheSize.OfBytes(0);

        // Small folder: measured on the caller's thread.
        long s_Bytes = 0;
        foreach (var s_File in new DirectoryInfo(Location!).EnumerateFiles("*", SearchOption.AllDirectories))
            s_Bytes += s_File.Length;
        return CacheSize.OfBytes(s_Bytes);
    }

    public Task ClearAsync(CancellationToken p_Cancel = default) => Task.Run(() => Delete(p_Cancel), p_Cancel);

    private void Delete(CancellationToken p_Cancel)
    {
        if (!Directory.Exists(Location))
            return;

        var s_Folder = new DirectoryInfo(Location!);
        foreach (var s_File in s_Folder.EnumerateFiles())
        {
            p_Cancel.ThrowIfCancellationRequested();
            s_File.Delete();
        }
        foreach (var s_Child in s_Folder.EnumerateDirectories())
        {
            p_Cancel.ThrowIfCancellationRequested();
            s_Child.Delete(true);
        }
    }

    public Task RebuildAsync(IProgress<string>? p_Progress = null, CancellationToken p_Cancel = default) => ClearAsync(p_Cancel);
}

/// <summary>A session's parsed partitions (in memory). Cleared partitions are parsed again when next asked for.</summary>
public sealed class ParseCache(Sessions.PartitionCache p_Partitions) : IGameCache
{
    public string Name => "Parsed partitions";

    public string Description => "Partitions parsed this session, in memory. Open documents keep their own copy.";

    public string? Location => null;

    public bool CanRebuild => false;

    public CacheSize MeasureSize() => new(null, $"{p_Partitions.Count:N0} of {p_Partitions.Capacity:N0} partitions");

    public Task ClearAsync(CancellationToken p_Cancel = default)
    {
        p_Partitions.Clear();
        return Task.CompletedTask;
    }

    public Task RebuildAsync(IProgress<string>? p_Progress = null, CancellationToken p_Cancel = default) => ClearAsync(p_Cancel);
}
