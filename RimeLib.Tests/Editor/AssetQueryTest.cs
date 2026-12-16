using RimeLib.Editor.Assets;
using Xunit;

namespace RimeLib.Tests.Editor;

public sealed class AssetQueryTest
{
    [Fact]
    public void Empty_MatchesEverything()
    {
        var s_Query = AssetQuery.Parse("  ");

        Assert.True(s_Query.IsEmpty);
        Assert.Equal(AssetKinds.All, s_Query.Kinds);
        Assert.True(s_Query.Matches(AssetKinds.Chunk, "0a1b", null));
        Assert.True(s_Query.MatchesGame("Battlefield 3", "bf3"));
    }

    [Fact]
    public void Words_AllMustAppearInTheFullName_IgnoringCase()
    {
        var s_Query = AssetQuery.Parse("subway WALL");

        Assert.True(s_Query.Matches(AssetKinds.Partition, "levels/mp_subway/walls/wall_01", null));
        Assert.False(s_Query.Matches(AssetKinds.Partition, "levels/mp_subway/floor", null));
    }

    [Fact]
    public void Filters_CombineWithAnd_SameKeyWithOr()
    {
        var s_Query = AssetQuery.Parse("wall type:meshset type:texture path:/levels/ game:bf4");

        Assert.Equal(["meshset", "texture"], s_Query.Types);
        Assert.Equal(["levels/"], s_Query.Paths);
        Assert.True(s_Query.HasGameFilter);

        Assert.True(s_Query.Matches(AssetKinds.Resource, "levels/a/wall", "MeshSet"));
        Assert.True(s_Query.Matches(AssetKinds.Resource, "levels/a/wall", "Texture"));
        Assert.False(s_Query.Matches(AssetKinds.Resource, "levels/a/wall", "ShaderProgramDb"));
        Assert.False(s_Query.Matches(AssetKinds.Resource, "props/wall", "MeshSet"));
        // No type known (a partition before D5) never passes a type: filter.
        Assert.False(s_Query.Matches(AssetKinds.Partition, "levels/a/wall", null));

        Assert.True(s_Query.MatchesGame("Battlefield 4", "bf4"));
        Assert.False(s_Query.MatchesGame("Battlefield 3", "bf3"));
    }

    [Fact]
    public void Kinds_AndAliases()
    {
        Assert.Equal(AssetKinds.Partition | AssetKinds.Chunk, AssetQuery.Parse("kind:ebx kind:c").Kinds);
        Assert.Equal(AssetKinds.Resource, AssetQuery.Parse("kind:res").Kinds);
        Assert.Equal(AssetKinds.Partition | AssetKinds.Resource, AssetQuery.Parse("-kind:chunk").Kinds);

        var s_Bad = AssetQuery.Parse("kind:mesh");
        Assert.Equal(AssetKinds.All, s_Bad.Kinds);
        Assert.Single(s_Bad.Problems);
    }

    [Fact]
    public void Negation_ExcludesWordsAndFilters()
    {
        var s_Query = AssetQuery.Parse("wall -broken -type:texture");

        Assert.True(s_Query.Matches(AssetKinds.Resource, "a/wall", "MeshSet"));
        Assert.False(s_Query.Matches(AssetKinds.Resource, "a/wall_broken", "MeshSet"));
        Assert.False(s_Query.Matches(AssetKinds.Resource, "a/wall", "Texture"));
        Assert.True(s_Query.Matches(AssetKinds.Partition, "a/wall", null));
    }

    [Fact]
    public void Quotes_KeepSpaces()
    {
        var s_Query = AssetQuery.Parse("game:\"Battlefield 3\" \"two words\"");

        Assert.Equal(["Battlefield 3"], s_Query.Games);
        Assert.Equal(["two words"], s_Query.Words);
    }

    [Fact]
    public void UnknownKeys_AreReported_NotMatched()
    {
        var s_Query = AssetQuery.Parse("size:10 wall");

        Assert.Single(s_Query.Problems);
        Assert.Equal(["wall"], s_Query.Words);
    }

    [Fact]
    public void IncompleteFilter_IsIgnored()
    {
        var s_Query = AssetQuery.Parse("wall type:");

        Assert.Empty(s_Query.Types);
        Assert.Empty(s_Query.Problems);
    }

    [Fact]
    public void Bundles_AnyIncluded_NoneExcluded()
    {
        var s_Query = AssetQuery.Parse("bundle:mp_subway -bundle:sp_");

        Assert.True(s_Query.NeedsBundles);
        Assert.True(s_Query.MatchesBundles(["win32/levels/mp_subway/mp_subway"]));
        Assert.False(s_Query.MatchesBundles(["win32/levels/mp_subway/mp_subway", "win32/levels/sp_paris"]));
        Assert.False(s_Query.MatchesBundles(["win32/ui"]));
    }

    [Fact]
    public void WithKinds_ReplacesOnlyKindFilters()
    {
        Assert.Equal("wall type:mesh kind:partition kind:chunk",
            AssetQuery.WithKinds("wall kind:resource type:mesh", AssetKinds.Partition | AssetKinds.Chunk));
        Assert.Equal("wall game:\"Battlefield 3\"", AssetQuery.WithKinds("wall -kind:chunk game:\"Battlefield 3\"", AssetKinds.All));
        Assert.Equal(AssetKinds.None, AssetQuery.Parse(AssetQuery.WithKinds("", AssetKinds.None)).Kinds);
    }
}
