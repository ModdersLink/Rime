using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using RimeLib.Editor.Caches;
using Xunit;

namespace RimeLib.Tests.Editor;

public class GameCachesTest
{
    private sealed class Counting(bool p_CanRebuild) : IGameCache
    {
        public int Clears;
        public int Rebuilds;

        public string Name => "Counting";
        public string Description => "";
        public string? Location => null;
        public bool CanRebuild => p_CanRebuild;
        public CacheSize MeasureSize() => new(null, "");

        public Task ClearAsync(CancellationToken p_Cancel = default)
        {
            ++Clears;
            return Task.CompletedTask;
        }

        public Task RebuildAsync(IProgress<string>? p_Progress = null, CancellationToken p_Cancel = default)
        {
            ++Rebuilds;
            return Task.CompletedTask;
        }
    }

    [Fact]
    public void Register_AddsUntilDisposed_AndRaisesChanged()
    {
        var s_Caches = new GameCaches();
        var s_Changes = 0;
        s_Caches.Changed += (_, _) => ++s_Changes;

        var s_Registration = s_Caches.Register(new Counting(false));
        Assert.Single(s_Caches.Items);

        s_Registration.Dispose();
        s_Registration.Dispose();
        Assert.Empty(s_Caches.Items);
        Assert.Equal(2, s_Changes);
    }

    [Fact]
    public async Task ClearAll_And_RebuildAll_ReachEveryCache()
    {
        var s_Caches = new GameCaches();
        var s_A = new Counting(false);
        var s_B = new Counting(true);
        s_Caches.Register(s_A);
        s_Caches.Register(s_B);

        await s_Caches.ClearAllAsync();
        await s_Caches.RebuildAllAsync();

        Assert.Equal((1, 1), (s_A.Clears, s_A.Rebuilds));
        Assert.Equal((1, 1), (s_B.Clears, s_B.Rebuilds));
    }

    [Fact]
    public async Task RebuildAll_StopsWhenCancelled()
    {
        var s_Caches = new GameCaches();
        var s_A = new Counting(true);
        s_Caches.Register(s_A);
        using var s_Cancel = new CancellationTokenSource();
        s_Cancel.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => s_Caches.RebuildAllAsync(null, s_Cancel.Token));
        Assert.Equal(0, s_A.Rebuilds);
    }

    [Fact]
    public async Task FolderCache_MeasuresAndClearsContents_KeepingTheFolder()
    {
        var s_Folder = Path.Combine(Path.GetTempPath(), "rime-cache-test-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(Path.Combine(s_Folder, "types"));
            await File.WriteAllBytesAsync(Path.Combine(s_Folder, "a.bin"), new byte[100]);
            await File.WriteAllBytesAsync(Path.Combine(s_Folder, "types", "b.bin"), new byte[50]);
            var s_Cache = new FolderCache(s_Folder);

            Assert.Equal(150, s_Cache.MeasureSize().Bytes);

            await s_Cache.ClearAsync();

            Assert.True(Directory.Exists(s_Folder));
            Assert.Empty(Directory.EnumerateFileSystemEntries(s_Folder));
            Assert.Equal(0, s_Cache.MeasureSize().Bytes);
        }
        finally
        {
            if (Directory.Exists(s_Folder))
                Directory.Delete(s_Folder, true);
        }
    }

    [Fact]
    public async Task FolderCache_MissingFolder_IsEmpty()
    {
        var s_Cache = new FolderCache(Path.Combine(Path.GetTempPath(), "rime-missing-" + Guid.NewGuid().ToString("N")));
        Assert.Equal(0, s_Cache.MeasureSize().Bytes);
        await s_Cache.ClearAsync();
    }

    [Theory]
    [InlineData(0L, "0 B")]
    [InlineData(1023L, "1,023 B")]
    [InlineData(1536L, "1.5 KB")]
    [InlineData(5L * 1024 * 1024, "5 MB")]
    public void FormatBytes(long p_Bytes, string p_Expected) =>
        Assert.Equal(p_Expected, CacheSize.FormatBytes(p_Bytes).Replace(' ', ',').Replace(' ', ','));
}
