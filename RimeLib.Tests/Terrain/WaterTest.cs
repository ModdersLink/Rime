using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Cmd.Commands.BundleBuilding;
using RimeLib.Serialization;
using RimeLib.Havok.Frostbite2_0.Packfile;
using RimeLib.IO;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Terrain.Frostbite2_0;
using RimeLib.Terrain.Resources;
using RimeLib.Toolkit.Authoring;
using RimeLib.Toolkit.Building;
using Xunit;

namespace RimeLib.Tests.Terrain;

/// <summary>BF4's water as BF3's: drawn with the terrain, and a physics resource to swim in.</summary>
public class WaterTest
{
    private static readonly Vector3 s_Min = new(-100, 60.5f, 0), s_Max = new(200, 60.5f, 128);

    [Fact]
    public void IsReadFromTheTopOfItsBox()
    {
        var s_Water = new fb.WaterInteract.WaterInteractEntityData
        {
            InstanceId = new DataContainerId.Index(1), Enabled = true,
            Transform = new() { right = new() { x = 300 }, up = new() { y = 20 }, forward = new() { z = 128 }, trans = new() { x = 50, y = 50.5f, z = 64 } },
        };
        var s_Partition = new RimeLib.Serialization.Frostbite2013_2.Ebx.DatabasePartition { Name = "water" };
        s_Partition.InstanceMap.Add(s_Water.InstanceId, s_Water);

        var s_Read = Assert.Single(new RimeLib.Serialization.Frostbite2013_2.WaterSurfaces().Of(s_Partition));
        Assert.Equal((s_Min, s_Max), (s_Read.Min, s_Read.Max));
        Assert.Equal([(s_Min, s_Max)], AddTemplateVisualTerrainCommand.ReadWater(AddTemplateVisualTerrainCommand.WaterText([(s_Read.Min, s_Read.Max)])));
        s_Water.Enabled = false;
        Assert.Empty(new RimeLib.Serialization.Frostbite2013_2.WaterSurfaces().Of(s_Partition));
    }

    [Fact]
    public void IsDrawnInABlockForEachCell()
    {
        var s_Builder = new TerrainDecalsBuilder(new TerrainDecalsResource());
        s_Builder.AddWater("Water", s_Min, s_Max);
        var s_Stream = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Stream))
            new TerrainDecalsConverter().Write(s_Writer, s_Builder.Build());
        var s_Water = new TerrainDecalsConverter().Read(new RimeReader(new MemoryStream(s_Stream.ToArray()))).GeometryWater;

        Assert.Equal([(-100f, 0f), (0f, 128f), (128f, 200f)], s_Water.Blocks.Select(p_B => (p_B.BoundingBox[0], p_B.BoundingBox[3])));
        Assert.Equal([-128f, 60.5f, 0, 0, 60.5f, 128], s_Water.Blocks[0].BoundingBox2);
        Assert.All(s_Water.Blocks, p_B => Assert.Equal("Water", p_B.SurfaceShaderName));
        Assert.Equal((12, 18), (s_Water.WaterVertices!.Count, s_Water.Indices.Count));
        Assert.Equal([8u, 9u, 10u, 8u, 10u, 11u], s_Water.Indices.Skip(12));
        Assert.Equal((200f, 60.5f, 128f), ((float)System.BitConverter.UInt16BitsToHalf(s_Water.WaterVertices[10].Position[0]),
            (float)System.BitConverter.UInt16BitsToHalf(s_Water.WaterVertices[10].Position[1]), (float)System.BitConverter.UInt16BitsToHalf(s_Water.WaterVertices[10].Position[2])));
    }

    /// <summary>The game writes past the end of its draw list where a terrain has thousands of blocks.</summary>
    [Fact]
    public void HasLargerBlocksWhereItGoesOnAroundTheLevel()
    {
        var s_Builder = new TerrainDecalsBuilder(new TerrainDecalsResource());
        s_Builder.AddWater("Water", new(-23349, 68, -18395), new(24294, 68, 21097));
        var s_Blocks = s_Builder.Build().GeometryWater.Blocks;

        Assert.InRange(s_Blocks.Count, 1, 512);
        double Side(DecalBlock p_Block) => p_Block.BoundingBox2[3] - p_Block.BoundingBox2[0];
        Assert.All(s_Blocks, p_B => Assert.Equal(System.Math.Abs(p_B.BoundingBox2[0] + 1) < 4096 && System.Math.Abs(p_B.BoundingBox2[2] + 1) < 4096 ? 512 : 4096, Side(p_B)));
        // All of it is there, once.
        Assert.Equal((23349d + 24294) * (18395 + 21097), s_Blocks.Sum(p_B => (double)(p_B.BoundingBox[3] - p_B.BoundingBox[0]) * (p_B.BoundingBox[5] - p_B.BoundingBox[2])), 1d);
    }

    [Fact]
    public void HasThePhysicsOfATerrainsWater()
    {
        var s_Model = new HavokObjectModel();
        var s_Data = s_Model.WriteWater(s_Min, s_Max, 0x09003033);
        var s_Physics = new RimeLib.Havok.Frostbite2_0.Frostbite.HavokPhysicsData(new RimeReader(new MemoryStream(s_Data)));

        Assert.Equal((5, 0u, 0x09003033u), (s_Physics.ArraySlotCount, s_Physics.PartCount, s_Physics.MaterialFlagsAndIndices[0]));
        Assert.True(s_Physics.Serialize(out var s_Again));
        Assert.Equal(s_Data, s_Again);
        var s_Surface = Assert.Single(s_Model.Leaves(s_Data));
        Assert.Equal((s_Min, s_Max), (s_Surface.Vertices.Aggregate(Vector3.Min), s_Surface.Vertices.Aggregate(Vector3.Max)));
        // The engine looks for the surface between the top and the bottom of the bounds.
        foreach (var s_Packfile in new[] { s_Physics.HavokInstance32, s_Physics.HavokInstance64 })
        {
            var s_Mesh = (HkpCompressedMeshShape)((HkpMoppBvTreeShape)((HavokPhysicsContainer)HkPackfile.Read(s_Packfile).NamedVariants[0].Variant!).Shapes[0]!).Child!;
            Assert.InRange(s_Mesh.BoundsMax.Y - s_Min.Y, 0.04f, 0.06f);
            Assert.InRange(s_Min.Y - s_Mesh.BoundsMin.Y, 0.04f, 0.06f);
        }

        // Its triangles face up.
        Assert.True(Vector3.Cross(s_Surface.Vertices[s_Surface.Indices[1]] - s_Surface.Vertices[s_Surface.Indices[0]], s_Surface.Vertices[s_Surface.Indices[2]] - s_Surface.Vertices[s_Surface.Indices[0]]).Y > 0);
        Assert.Empty(s_Model.CheckMopps(s_Data, out _));
    }

    [Fact]
    public void IsPlacedInAWorldPart()
    {
        var (s_Id, s_Guid) = (PartitionConversion.Derived(default, "part"), PartitionConversion.Derived(default, "partition"));
        var s_Part = new fb.WorldPartData { InstanceId = new DataContainerId.Guid(s_Id) };
        var s_World = new RimeLib.Serialization.Frostbite2_0.Ebx.DatabasePartition { Name = "level/water", PartitionGuid = s_Guid, PrimaryInstanceGuid = s_Id };
        s_World.InstanceMap[s_Id] = s_Part;

        Assert.True(new DerivedFields().PlaceWater(s_World, "level/water_water_0"));
        var s_Water = Assert.Single(s_World.Instances.OfType<fb.WaterEntityData>());
        Assert.Equal(s_Water.InstanceId, Assert.Single(s_Part.Objects).InstanceId);
        var s_Asset = Assert.Single(s_World.Instances.OfType<fb.WaterAsset>());
        Assert.Equal(("level/water_water_0", s_Asset.InstanceId), (s_Asset.Name, s_Water.Asset.InstanceId));
    }

    [Fact]
    public void FillsAnOutlineInBothDirections()
    {
        // An L of 300 m² and a corner on a straight side.
        float[][] s_Outline = [[0, 0], [10, 0], [20, 0], [20, 10], [10, 10], [10, 20], [0, 20]];
        foreach (var s_Corners in new[] { s_Outline, s_Outline.Reverse().ToArray() })
        {
            var s_Triangles = WaterBuild.Triangles(new WaterArea("Water", 60.03f, s_Corners), "water");
            var s_Doubles = s_Triangles.Chunk(3).Select(p_T => Vector3.Cross(p_T[1] - p_T[0], p_T[2] - p_T[0]).Y).ToList();

            Assert.All(s_Doubles, p_D => Assert.True(p_D > 0));
            Assert.Equal(600, s_Doubles.Sum());
            Assert.All(s_Triangles, p_C => Assert.Equal(60.03125f, p_C.Y));
        }
    }

    [Fact]
    public void RefusesAnOutlineWhoseSidesCross()
    {
        var s_Error = Assert.Throws<BuildException>(() => WaterBuild.Triangles(new WaterArea("Water", 0, [[0, 0], [10, 10], [10, 0], [0, 5]]), "water.areas[0]"));
        Assert.Equal((BuildError.InvalidInput, "water.areas[0]"), (s_Error.Error.Code, s_Error.Error.Field));
    }
}
