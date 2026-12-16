using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Modding;
using Xunit;

namespace RimeLib.Tests.Modding;

/// <summary>
/// Phase 8: the parts of <see cref="LevelGenerator"/> that need no game install. Generating a real level is checked
/// against the game (read-only) outside the tests.
/// </summary>
public sealed class LevelGeneratorTest
{
    private static RimePatch Patch(bool p_CopyOutside = false, int p_Version = 1)
    {
        var s_Patch = new RimePatch
        {
            Manifest = new RimePatchManifest
            {
                Id = "p", Name = "p", Version = p_Version, Engine = EngineType.Frostbite2_0, Groups = ["p"], CopyOutsideChanges = p_CopyOutside,
            },
        };
        foreach (var s_Name in new[] { "levels/a/inside", "weapons/outside" })
            s_Patch.Changes[s_Name] = new PartitionChanges { Name = s_Name, PartitionGuid = new GUID(Guid.NewGuid()), Entries = [] };
        s_Patch.Removed["levels/a/gone"] = new GUID(Guid.NewGuid());
        s_Patch.Removed["weapons/gone"] = new GUID(Guid.NewGuid());
        s_Patch.Added["levels/a/new"] = "{}";
        s_Patch.AddedBundles["levels/a/new"] = "levels/a/conquest";
        return s_Patch;
    }

    private static bool InLevel(string p_Name) => p_Name.StartsWith("levels/a/", StringComparison.OrdinalIgnoreCase);

    [Fact]
    public void ChangesOutsideTheLevel_AreRefusedByDefault()
    {
        var s_Problems = new List<string>();
        var s_Kept = LevelGenerator.WithoutOutsideChanges(Patch(), InLevel, s_Problems);

        Assert.Equal(["levels/a/inside"], s_Kept.Changes.Keys);
        Assert.Equal(["levels/a/gone"], s_Kept.Removed.Keys);
        Assert.Equal(["levels/a/new"], s_Kept.Added.Keys);
        Assert.Equal("levels/a/conquest", s_Kept.AddedBundles["levels/a/new"]);
        Assert.Equal(2, s_Problems.Count);
        Assert.Contains(s_Problems, p_P => p_P.Contains("weapons/outside"));
        Assert.Contains(s_Problems, p_P => p_P.Contains("weapons/gone"));
    }

    [Fact]
    public void ChangesOutsideTheLevel_AreKept_WhenThePatchAllowsCopying_ButRemovalsNever()
    {
        var s_Problems = new List<string>();
        var s_Kept = LevelGenerator.WithoutOutsideChanges(Patch(p_CopyOutside: true), InLevel, s_Problems);

        Assert.Equal(2, s_Kept.Changes.Count);
        Assert.Equal(["levels/a/gone"], s_Kept.Removed.Keys);
        Assert.Contains(s_Problems, p_P => p_P.Contains("weapons/gone"));
        Assert.Single(s_Problems);
    }

    [Fact]
    public void APatchWithNothingOutside_IsUsedAsIs()
    {
        var s_Patch = Patch();
        s_Patch.Changes.Remove("weapons/outside");
        s_Patch.Removed.Remove("weapons/gone");
        var s_Problems = new List<string>();

        Assert.Same(s_Patch, LevelGenerator.WithoutOutsideChanges(s_Patch, InLevel, s_Problems));
        Assert.Empty(s_Problems);
    }

    [Fact]
    public void TheTag_DependsOnlyOnTheInputs()
    {
        var s_Patch = Patch();
        var s_Request = new LevelGenerationRequest("win32/levels/a/a", [s_Patch], "out");

        Assert.Equal(LevelGenerator.TagOf(s_Request, "sha256:game"), LevelGenerator.TagOf(s_Request with { OutputFolder = "elsewhere" }, "sha256:game"));
        Assert.NotEqual(LevelGenerator.TagOf(s_Request, "sha256:game"), LevelGenerator.TagOf(s_Request, "sha256:russian"));
        Assert.NotEqual(LevelGenerator.TagOf(s_Request, "sha256:game"), LevelGenerator.TagOf(s_Request with { Patches = [Patch(p_Version: 2)] }, "sha256:game"));
        Assert.NotEqual(LevelGenerator.TagOf(s_Request, "sha256:game"), LevelGenerator.TagOf(s_Request with { Patches = [] }, "sha256:game"));
    }

    [Fact]
    public void TheMainBundle_IsNamedLikeTheSuperbundle()
    {
        string[] s_Bundles = ["win32/levels/mp_001/conquest", "win32/levels/mp_001/mp_001", "win32/levels/mp_001/rush"];

        Assert.Equal("win32/levels/mp_001/mp_001", LevelGenerator.MainBundleOf("win32/levels/mp_001/mp_001", s_Bundles));
        Assert.Equal("levels/x/x", LevelGenerator.MainBundleOf("win32/levels/x/x", ["levels/x/y", "levels/x/x"]));
        Assert.Throws<InvalidOperationException>(() => LevelGenerator.MainBundleOf("win32/levels/z/z", s_Bundles));
    }
}
