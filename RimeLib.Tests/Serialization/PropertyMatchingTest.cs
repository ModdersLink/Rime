using System.Collections.Generic;
using System.Linq;
using RimeLib.Serialization.Conversion;
using Xunit;

namespace RimeLib.Tests.Serialization;

/// <summary>Which properties of two games are the same, from the projectiles both have.</summary>
public class PropertyMatchingTest
{
    private static IReadOnlyDictionary<uint, uint> Match(params (uint Target, uint Source, int Votes)[] p_Votes) =>
        PropertyMatching.Match(p_Votes.ToDictionary(p_V => (p_V.Target, p_V.Source), p_V => p_V.Votes));

    [Fact]
    public void KeepsTheOrderOfTheLists()
    {
        // Most rifles got a property of their own, 232, but 83 is where the lists have the one they had.
        var s_Match = Match((77, 76, 15), (85, 232, 7), (85, 83, 2), (87, 85, 2), (116, 114, 1));

        Assert.Equal((76u, 83u, 85u, 114u), (s_Match[77], s_Match[85], s_Match[87], s_Match[116]));
    }

    [Fact]
    public void TakesWhatMostSayWhereNothingIsInOrder()
    {
        var s_Match = Match((109, 107, 2), (115, 234, 9), (115, 224, 2), (116, 114, 5), (123, 120, 5));

        Assert.Equal(234u, s_Match[115]);
        Assert.Equal((107u, 114u, 120u), (s_Match[109], s_Match[116], s_Match[123]));
    }

    [Fact]
    public void FillsBetweenTwoThatAreAsFarApartInBoth()
    {
        var s_Match = Match((109, 107, 2), (112, 110, 2), (116, 113, 2));

        Assert.Equal((108u, 109u), (s_Match[110], s_Match[111]));
        // One was added or taken out between these.
        Assert.False(s_Match.ContainsKey(114));
    }

    [Fact]
    public void FindsAPropertyThatIsNewInTheOtherDirection()
    {
        // From the source's side: 232 is no link of the chain, but only rifles of 85 have it.
        var s_Match = Match((76, 77, 15), (232, 85, 7), (83, 85, 2), (85, 87, 2), (114, 116, 1));

        Assert.Equal((85u, 85u, 87u), (s_Match[232], s_Match[83], s_Match[85]));
    }

    [Fact]
    public void MatchesNothingWithoutProjectiles() => Assert.Empty(Match());
}
