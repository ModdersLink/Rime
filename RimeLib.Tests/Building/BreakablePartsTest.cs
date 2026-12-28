using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using fb;
using RimeLib.Frostbite.Core;
using RimeLib.Havok;
using RimeLib.Havok.Frostbite2_0.Frostbite;
using RimeLib.Havok.Frostbite2_0.Packfile;
using RimeLib.IO;
using RimeLib.Mesh.Authoring;
using RimeLib.Mesh.Frostbite2_0;
using RimeLib.Mesh.Sets;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Toolkit.Authoring;
using RimeLib.Toolkit.Frostbite2_0.Authoring;
using Xunit;

namespace RimeLib.Tests.Building;

public class BreakablePartsTest
{
    private const int c_Ruin = 0, c_Wall = 1, c_Window = 2, c_Chimney = 3, c_Hole = 4;

    private static readonly ImportedPiece[] s_Pieces =
        [new("ruin", SurfaceKind.Concrete), new("wall", SurfaceKind.Brick), new("window", SurfaceKind.Glass), new("chimney", SurfaceKind.Brick), new("wall_hole", SurfaceKind.Brick)];

    private static readonly (Vector3, Vector3)[] s_Bounds =
    [
        (Vector3.Zero, new Vector3(10, 1, 10)), (new Vector3(0, 1, 0), new Vector3(10, 4, 0.5f)), (new Vector3(4, 2, 0.2f), new Vector3(5, 3, 0.3f)),
        (new Vector3(8, 4, 8), new Vector3(9, 6, 9)), (new Vector3(0, 1, 0), new Vector3(10, 4, 0.5f)),
    ];

    private static ImportedPart Part(int p_Piece, bool p_IsSupported = false) => new(s_Pieces[p_Piece].Name,
        [new ImportedPartState(100, p_Piece, []), new ImportedPartState(0, null, [s_Pieces[p_Piece].Surface])], p_IsSupported, false);

    /// <summary>A house of a ruin that stays, a wall in three states that stands on it, a window and a chimney.</summary>
    private static ImportedModel House() => new("house", [], [[]], [], s_Pieces, new ImportedDestruction(
        [
            new ImportedPart("ruin", [new ImportedPartState(100, c_Ruin, [])], true, false),
            new ImportedPart("wall", [new ImportedPartState(100, c_Wall, []), new ImportedPartState(50, c_Hole, []), new ImportedPartState(0, null, [SurfaceKind.Dust])], false, false),
            Part(c_Window), Part(c_Chimney),
        ],
        [(c_Ruin, c_Wall)]));

    [Fact]
    public void HangsAWindowInItsWallAndHoldsUpWhatNothingIsLinkedTo()
    {
        var (s_Parts, s_Links) = BreakableParts.Support(House(), s_Bounds);

        Assert.Equal([(c_Ruin, c_Wall), (c_Wall, c_Window)], s_Links);
        Assert.Equal([true, false, false, true], s_Parts.Select(p_P => p_P.IsSupported));
        Assert.True(s_Parts[c_Window].IsFragile);
    }

    [Fact]
    public void NumbersEveryStateThatEndsAndPointsEachPieceAtItsState()
    {
        var s_Asset = new AssetDocument("house", "house", [], [], null, [], [], [], null);
        var s_Entity = new StaticModelEntityData();
        var s_Partition = new DatabasePartition { Name = "house", PartitionGuid = AssetIds.For("house", "model") };
        s_Partition.InstanceMap.Add((GUID)AssetIds.For("house", "entity"), s_Entity);
        s_Partition.InstanceMap.Add((GUID)AssetIds.For("house", "component"), new PartComponentData());

        BreakableParts.Apply(s_Partition, s_Asset, House(), s_Bounds, _ => ((GUID)AssetIds.For("fx", "partition"), (GUID)AssetIds.For("fx", "instance")));

        Assert.Equal(4u, s_Entity.NetworkInfo.NetworkIdCount);
        Assert.Equal([(uint.MaxValue, uint.MaxValue), (0u, 1u), (2u, 2u), (3u, 3u)], s_Entity.NetworkInfo.PartNetworkIdRanges.Select(p_R => (p_R.First, p_R.Last)));
        Assert.Equal([(0u, 0u), (1u, 0u), (2u, 0u), (3u, 0u), (1u, 1u)], s_Entity.PhysicsPartInfos.Select(p_I => (p_I.PartComponentIndex, p_I.HealthStateIndex)));
        Assert.Equal(4, s_Entity.Components.Count);
        Assert.Equal(4, s_Partition.InstanceMap.Values.OfType<PartComponentData>().Count());
        Assert.Equal(8, s_Partition.InstanceMap.Values.OfType<HealthStateData>().Count());
        Assert.Equal(3, s_Partition.InstanceMap.Values.OfType<ReferenceObjectData>().Count());
        Assert.Equal(3, s_Partition.InstanceMap.Values.OfType<HealthStateData>().Count(p_S => p_S.PartIndex == uint.MaxValue));
    }

    [Fact]
    public void WritesTheBoxAndTheMaterialOfEachPartOfTheCollision()
    {
        hkpCollisionShape Box(uint p_Part, uint p_Material) => new()
        {
            Kind = "box", Radius = 0.01f, HalfExtents = Vector3.One, Placement = hkpPlacement.FromTranslation(new Vector3(3 * p_Part, 0, 0)), UserData = p_Part, Material = p_Material,
        };

        var s_Data = new HavokObjectModel().Write([Box(0, 0), Box(1, 1), Box(2, 0)], [(-Vector3.One, Vector3.One, 0), (Vector3.One, 2 * Vector3.One, 1), (Vector3.Zero, Vector3.One, 0)], [0x48C, 0xA001603]);

        var s_Physics = new HavokPhysicsData(new RimeReader(new MemoryStream(s_Data)));
        Assert.Equal(3u, s_Physics.PartCount);
        Assert.Equal(new byte[] { 0, 1, 0 }, s_Physics.MaterialIndices);
        Assert.Equal([0x48Cu, 0xA001603u, 0xA000000u], s_Physics.MaterialFlagsAndIndices);
        Assert.Equal((2, 1), (s_Physics.MaterialCountUsed, s_Physics.HighestMaterialIndex));
        Assert.Equal((2f, 2f, 2f), (s_Physics.LocalAabbs[1].Max.X, s_Physics.LocalAabbs[1].Max.Y, s_Physics.LocalAabbs[1].Max.Z));
        Assert.Equal([0u, 1u, 2u], new HavokObjectModel().Leaves(s_Data).Select(p_L => p_L.UserData).Order());
    }

    [Fact]
    public void DrawsGlassOverWhatIsSolidAndLetsALodLackAPart()
    {
        MeshPart Triangle(string p_Name, int p_Slot) => new(p_Name, [0, 0, 0, 1, 0, 0, 0, 1, 0], [0, 0, 1, 0, 0, 1, 0, 0, 1], [0, 0, 1, 0, 0, 1], [0, 1, 2], [p_Slot]);

        var s_Set = MeshBuilder.Build(new MeshInput("a/b", [Triangle("wall", 0), new MeshPart("gone", [], [], [], [], []), Triangle("window", 1)], ["brick", "glass"], MeshKind.Composite,
            TransparentSlots: new HashSet<int> { 1 }), new MeshSetCodec());

        Assert.Equal([[0], [1], [], [0]], s_Set.Lods[0].CategorySubsetIndices);
        Assert.Equal(6, s_Set.Lods[0].PartBoundingBoxes.Length);
        Assert.All(s_Set.Lods[0].PartBoundingBoxes, p_Corner => Assert.InRange(p_Corner.Length(), 0, 2));
    }
}
