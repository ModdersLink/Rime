using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using RimeLib.Havok;
using RimeLib.Terrain.Frostbite2_0;
using RimeLib.Terrain.Resources;
using Xunit;

namespace RimeLib.Tests.Terrain;

public class GroundRoomsTest
{
    private const int c_Side = 129;
    private const float c_Scale = 1024f / 65535;

    /// <summary>Ground at 50 metres, from -64 to 64.</summary>
    private static TerrainHeightmap Ground(params (int X, int Z)[] p_Holes)
    {
        var s_Ground = new TerrainHeightmap
        {
            Width = c_Side, Height = c_Side, MinX = -64, MinZ = -64, Spacing = 1, HeightScale = c_Scale,
            Samples = Enumerable.Repeat((ushort)(50 / c_Scale), c_Side * c_Side).ToArray(),
        };
        foreach (var (x, z) in p_Holes)
            s_Ground.Samples[(z + 64) * c_Side + x + 64] = 0;
        return s_Ground;
    }

    private static IEnumerable<(Vector3, Vector3, Vector3)> Box(Vector3 p_Centre, Vector3 p_Half) => new hkpCollisionShape
    {
        Kind = "box", HalfExtents = p_Half, Placement = new hkpPlacement(Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ, p_Centre),
    }.Surface();

    /// <summary>A floor at 40 metres from -20 to 20 with a wall across it at x = 0, that has a door from z = 0 to 2 if asked for.</summary>
    private static List<(Vector3, Vector3, Vector3)> Rooms(bool p_Door) =>
    [
        .. Box(new Vector3(0, 39.5f, 0), new Vector3(20, 0.5f, 20)),
        .. Box(new Vector3(0, 42, p_Door ? -10 : 0), new Vector3(0.2f, 2.5f, p_Door ? 10 : 20)),
        .. p_Door ? Box(new Vector3(0, 42, 11), new Vector3(0.2f, 2.5f, 9)) : [],
    ];

    [Fact]
    public void LeavesGroundWithoutRoomsAlone()
    {
        Assert.Empty(new GroundRooms(Ground(), Rooms(true), []).Lowered);
        // Nobody gets to it, and who spawns on the ground is not in it.
        Assert.Empty(new GroundRooms(Ground(), Rooms(true), [new Vector3(10, 50, 0)]).Lowered);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GoesOnThroughTheDoor(bool p_Door)
    {
        var s_Rooms = new GroundRooms(Ground(), Rooms(p_Door), [new Vector3(-10, 40.2f, 5)]);
        Assert.True(s_Rooms.IsReached(new Vector3(-15, 40, -15)));
        Assert.Equal(p_Door, s_Rooms.IsReached(new Vector3(15, 40, -15)));
        Assert.Equal(1, s_Rooms.Count);

        Assert.Equal(39, s_Rooms.HeightAt(-10, 5, 1)!.Value, 0.1f);
        Assert.Null(s_Rooms.HeightAt(-30, 5, 1));
        // A coarser sample stands for all of the ground it covers.
        Assert.Equal(39, s_Rooms.HeightAt(-24, 0, 8)!.Value, 0.1f);
    }

    [Fact]
    public void GetsInThroughAHoleInTheGround() =>
        Assert.True(new GroundRooms(Ground((-10, 5)), Rooms(true), []).IsReached(new Vector3(15, 40, -15)));

    /// <summary>The surface over the rooms stays where it was, faces up and is open where the hole is.</summary>
    [Fact]
    public void KeepsTheSurfaceAbove()
    {
        var s_Rooms = new GroundRooms(Ground((-10, 5)), Rooms(true), []);
        var s_Surface = s_Rooms.Surface().ToList();
        Assert.All(s_Surface, p_T =>
        {
            Assert.True(Vector3.Cross(p_T.B - p_T.A, p_T.C - p_T.A).Y > 0);
            Assert.All(new[] { p_T.A, p_T.B, p_T.C }, p_C => Assert.Equal(50, p_C.Y, 0.05f));
        });
        var s_Squares = s_Surface.Select(p_T => p_T.Sample).ToHashSet();
        var s_Hole = (5 + 64) * c_Side - 10 + 64;
        int[] s_Open = [s_Hole, s_Hole - 1, s_Hole - c_Side, s_Hole - c_Side - 1];
        Assert.DoesNotContain(s_Open, s_Squares.Contains);
        Assert.All(s_Rooms.Lowered.Keys, p_S => Assert.True(s_Squares.Contains(p_S) || s_Open.Contains(p_S)));
    }

    [Theory]
    [InlineData("cylinder")]
    [InlineData("capsule")]
    [InlineData("sphere")]
    public void ARoundShapeHasASurfaceFromOutside(string p_Kind)
    {
        var s_Shape = new hkpCollisionShape { Kind = p_Kind, VertexA = -Vector3.UnitY, VertexB = p_Kind == "sphere" ? -Vector3.UnitY : Vector3.UnitY, Radius = 0.5f, CylinderRadius = 0.5f };
        var s_Middle = (s_Shape.VertexA + s_Shape.VertexB) / 2;
        var s_Surface = s_Shape.Surface().ToList();
        Assert.NotEmpty(s_Surface);
        Assert.All(s_Surface, p_T => Assert.True(Vector3.Dot(Vector3.Cross(p_T.B - p_T.A, p_T.C - p_T.A), (p_T.A + p_T.B + p_T.C) / 3 - s_Middle) >= -1e-4f));
    }

    /// <summary>A block whose planes are out by its radius, as some of the game's are, has all of its six faces.</summary>
    [Fact]
    public void AConvexShapeHasAllItsFaces()
    {
        var s_Shape = new hkpCollisionShape
        {
            Kind = "convex", Radius = 0.01f,
            Vertices = Enumerable.Range(0, 8).Select(i => new Vector3((i & 1) * 4, (i & 2) / 2, (i & 4) / 4 * 6)).ToList(),
            Planes = [new(1, 0, 0, -4.01f), new(-1, 0, 0, -0.01f), new(0, 1, 0, -1.01f), new(0, -1, 0, -0.01f), new(0, 0, 1, -6.01f), new(0, 0, -1, -0.01f)],
        };
        Assert.Equal(2 * (4 + 6 + 24), s_Shape.Surface().Sum(p_T => Vector3.Cross(p_T.B - p_T.A, p_T.C - p_T.A).Length() / 2), 0.01f);
    }

    /// <summary>What the ground collides by goes down where asked, and nothing else.</summary>
    [Fact]
    public void WritesATreeOnlyForThePhysics()
    {
        var s_Layers = new TerrainLayers
        {
            Height = Ground(),
            Settings = new TerrainSettings
            {
                UnblurredSamplesPerNodeSidePot = 128, NodeSamplesPerSide = 133, NodeBorderWidth = 2, WorldSizeY = 1024,
                ResourceAtlasSampleCountX = 2048, ResourceAtlasSampleCountY = 2048, PhysicsMetersPerSample = -1,
            },
        };
        var (s_Bytes, _) = new TerrainWriter().Encode(s_Layers, "levels/x/terrain.streamingtree");
        var s_Physics = new TerrainPhysics();
        var s_Written = s_Physics.Tree([.. s_Bytes, 1, 2, 3], (x, z, _) => x == 10 && z == -5 ? 30 : null);
        Assert.Equal(new byte[] { 1, 2, 3 }, s_Written[^3..]);

        var s_Heights = new TerrainCodec().Decode(s_Written, _ => null).Height!;
        Assert.Equal(30, s_Heights.Samples[(64 - 5) * c_Side + 64 + 10] * c_Scale, 0.05f);
        Assert.Equal(50, s_Heights.Samples[(64 - 5) * c_Side + 64 + 11] * c_Scale, 0.05f);
        Assert.Equal(1, s_Heights.Samples.Count(p_S => p_S * c_Scale < 49));
        Assert.Equal("levels/x/terrain", s_Physics.TreeOf(s_Physics.Terrain("levels/x/terrain")));
    }
}
