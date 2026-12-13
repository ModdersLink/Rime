using System.Threading.Tasks;
using RimeLib.Editor.Assets;
using Xunit;

namespace RimeLib.Tests.Editor;

public sealed class AssetOpenerRegistryTest
{
    private static Task None(AssetRef p_Asset) => Task.CompletedTask;

    // The registry never looks at the game, so none is needed.
    private static AssetRef Asset(AssetKinds p_Kind, string? p_Type = null) => new(null!, p_Kind, "a/b", p_Type);

    [Fact]
    public void Find_ByKind()
    {
        var s_Registry = new AssetOpenerRegistry();
        var s_Partitions = s_Registry.Register("Property Grid", AssetKinds.Partition, null, None);

        Assert.Same(s_Partitions, s_Registry.Find(Asset(AssetKinds.Partition)));
        Assert.Null(s_Registry.Find(Asset(AssetKinds.Resource, "MeshSet")));
        Assert.Null(s_Registry.Find(Asset(AssetKinds.Chunk)));
    }

    [Fact]
    public void Find_TypeSpecificWinsOverWholeKind_RegardlessOfOrder()
    {
        var s_Registry = new AssetOpenerRegistry();
        var s_Hex = s_Registry.Register("Hex", AssetKinds.Resource | AssetKinds.Chunk, null, None);
        var s_Mesh = s_Registry.Register("Mesh Viewer", AssetKinds.Resource, ["MeshSet"], None);

        Assert.Same(s_Mesh, s_Registry.Find(Asset(AssetKinds.Resource, "meshset")));
        Assert.Equal([s_Mesh, s_Hex], s_Registry.FindAll(Asset(AssetKinds.Resource, "MeshSet")));
        Assert.Same(s_Hex, s_Registry.Find(Asset(AssetKinds.Resource, "Texture")));
        Assert.Same(s_Hex, s_Registry.Find(Asset(AssetKinds.Chunk)));
    }

    [Fact]
    public void TypedOpener_NeedsAKnownType()
    {
        var s_Registry = new AssetOpenerRegistry();
        s_Registry.Register("Mesh Viewer", AssetKinds.Resource, ["MeshSet"], None);

        Assert.Null(s_Registry.Find(Asset(AssetKinds.Resource)));
    }

    [Fact]
    public void EquallySpecific_FirstRegisteredIsTheDefault()
    {
        var s_Registry = new AssetOpenerRegistry();
        var s_First = s_Registry.Register("First", AssetKinds.Partition, null, None);
        s_Registry.Register("Second", AssetKinds.Partition, null, None);

        Assert.Same(s_First, s_Registry.Find(Asset(AssetKinds.Partition)));
        Assert.Equal(2, s_Registry.FindAll(Asset(AssetKinds.Partition)).Count);
    }
}
