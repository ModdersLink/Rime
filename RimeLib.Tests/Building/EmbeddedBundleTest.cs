using System.IO;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Frostbite2013_2.Building;
using RimeLib.Content.Frostbite2013_2.Frostbite.Bundles;
using RimeLib.Content.Frostbite2013_2.Frostbite.Sb;
using RimeLib.Content.Frostbite2013_2.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using Xunit;

namespace RimeLib.Tests.Building;

/// <summary>A bundle that holds its own content, as the expansions' do, against one that names it in the catalog.</summary>
public class EmbeddedBundleTest
{
    private sealed class Mounter : EngineMounter
    {
        public void Mount(BundleManifest p_Bundle) => MountEmbeddedBundle(p_Bundle);
    }

    [Fact]
    public void ResourcesAreFoundByTheIdPartitionsNameThemBy()
    {
        const string c_Name = "levels/a/terrain.streamingtree_win32";
        var s_Tree = new MemoryResource(c_Name, [1, 2, 3, 4], ResourceType.TerrainStreamingTree, new byte[16]);
        var s_Bundle = BundleBuilder.Create("levels/a/a").WithResource(c_Name, s_Tree).Build();

        using var s_Stream = new MemoryStream();
        var s_Writer = new RimeWriter(s_Stream, Endianness.BigEndian);
        new BundleManifestBuilder(s_Bundle).Serialize(s_Writer);
        s_Stream.Position = 0;

        var s_Mounter = new Mounter();
        s_Mounter.Mount(new BundleManifest(new RimeReader(s_Stream, Endianness.BigEndian), new SuperbundleEntry("a", "a", null!), new BundleInfo { Id = "levels/a/a" }, false));

        Assert.True(s_Mounter.TryGetResource(s_Tree.GetId(), out var s_Found));
        Assert.Equal(c_Name, s_Found.OriginalName);
        Assert.False(s_Mounter.TryGetResource(new ResourceRef(0), out _));
    }
}
