namespace RimeLib.Editor.Caches;

/// <summary>A cache's size: bytes when known (on disk), and how to show it ("12.4 MB", "312 of 512 partitions").</summary>
public readonly record struct CacheSize(long? Bytes, string Text)
{
    public static CacheSize OfBytes(long p_Bytes) => new(p_Bytes, FormatBytes(p_Bytes));

    public static string FormatBytes(long p_Bytes)
    {
        string[] s_Units = ["B", "KB", "MB", "GB", "TB"];
        double s_Value = p_Bytes;
        var s_Unit = 0;
        while (s_Value >= 1024 && s_Unit < s_Units.Length - 1)
        {
            s_Value /= 1024;
            ++s_Unit;
        }

        return s_Unit == 0 ? $"{p_Bytes:N0} B" : $"{s_Value:0.#} {s_Units[s_Unit]}";
    }
}

/// <summary>
/// Something a game keeps that can be thrown away and made again (the Options dialog's Cache page).
/// Caches register themselves with <see cref="GameCaches"/>, so new ones appear there without changing it.
/// </summary>
public interface IGameCache
{
    string Name { get; }

    /// <summary>What it holds and what clearing it costs.</summary>
    string Description { get; }

    /// <summary>Its folder on disk, or null when it's only in memory.</summary>
    string? Location { get; }

    /// <summary>Whether rebuilding does more than clearing (it fills the cache again rather than on demand).</summary>
    bool CanRebuild { get; }

    CacheSize MeasureSize();

    Task ClearAsync(CancellationToken p_Cancel = default);

    /// <summary>Clears, then fills it again. Reports what it's doing; can be cancelled.</summary>
    Task RebuildAsync(IProgress<string>? p_Progress = null, CancellationToken p_Cancel = default);
}
