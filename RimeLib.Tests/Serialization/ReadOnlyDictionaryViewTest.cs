using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RimeLib.Content.Mounting;
using Xunit;

namespace RimeLib.Tests.Serialization;

public class ReadOnlyDictionaryViewTest
{
    private interface IThing { int Value { get; } }
    private sealed record Thing(int Value) : IThing;

    [Fact]
    public void View_IsLive_NotACopy()
    {
        var s_Source = new ConcurrentDictionary<string, Thing>();
        IReadOnlyDictionary<string, IThing> s_View = new ReadOnlyDictionaryView<string, Thing, IThing>(s_Source);

        s_Source["a"] = new Thing(1);

        Assert.True(s_View.TryGetValue("a", out var s_A));
        Assert.Equal(1, s_A!.Value);
        Assert.Single(s_View);
        Assert.False(s_View.ContainsKey("b"));
    }

    [Fact]
    public void Enumerating_WhileWriting_DoesNotThrow()
    {
        var s_Source = new ConcurrentDictionary<int, Thing>();
        var s_View = new ReadOnlyDictionaryView<int, Thing, IThing>(s_Source);

        var s_Writer = Task.Run(() =>
        {
            for (var i = 0; i < 200_000; i++)
                s_Source[i] = new Thing(i);
        });

        var s_Reads = 0L;
        while (!s_Writer.IsCompleted)
            s_Reads += s_View.Sum(p_Pair => (long)p_Pair.Value.Value % 2);

        s_Writer.Wait();
        Assert.Equal(200_000, s_View.Count);
    }
}
