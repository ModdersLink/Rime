namespace RimeLib.Editor.Caches;

/// <summary>A cache described by functions, for owners that keep the data themselves (e.g. an explorer's folder index).</summary>
public sealed class DelegateCache(
    string p_Name,
    string p_Description,
    Func<CacheSize> p_Measure,
    Func<CancellationToken, Task> p_Clear,
    Func<IProgress<string>?, CancellationToken, Task>? p_Rebuild = null) : IGameCache
{
    public string Name { get; } = p_Name;

    public string Description { get; } = p_Description;

    public string? Location => null;

    public bool CanRebuild => p_Rebuild is not null;

    public CacheSize MeasureSize() => p_Measure();

    public Task ClearAsync(CancellationToken p_Cancel = default) => p_Clear(p_Cancel);

    public Task RebuildAsync(IProgress<string>? p_Progress = null, CancellationToken p_Cancel = default) =>
        p_Rebuild is null ? p_Clear(p_Cancel) : p_Rebuild(p_Progress, p_Cancel);
}
