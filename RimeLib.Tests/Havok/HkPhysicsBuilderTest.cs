using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Havok;
using RimeLib.Havok.Frostbite2_0.Frostbite;
using RimeLib.Havok.Frostbite2_0.Mopp;
using RimeLib.Havok.Frostbite2_0.Packfile;
using Xunit;

namespace RimeLib.Tests.Havok;

public class HkPhysicsBuilderTest
{
    private static readonly hkpPlacement s_Turned = hkpPlacement.FromQsTransform(
        new Vector3(1, 2, 3), Quaternion.CreateFromAxisAngle(Vector3.UnitZ, MathF.PI / 2), new Vector3(2, 1, 1));

    private static HkpShape Only(IReadOnlyList<hkpCollisionShape> p_Shapes) =>
        Assert.Single(((HavokPhysicsContainer)HkPhysicsBuilder.Build(p_Shapes).NamedVariants[0].Variant!).Shapes);

    private static hkpCollisionShape Box(hkpPlacement p_Placement, int p_Root = 0) => new()
    {
        Kind = "box", Radius = 0.01f, HalfExtents = new Vector3(1, 2, 3), Placement = p_Placement, Root = p_Root,
    };

    [Fact]
    public void GivesEachListChildAPartOfItsResourceAndNoListChildIsAList()
    {
        // More boxes than a list holds, of two parts, and a mesh of each part beside them.
        var s_Leaves = Enumerable.Range(0, 600).Select(p_I =>
        {
            var s_Box = Box(hkpPlacement.FromTranslation(new Vector3(p_I, 0, 0)));
            s_Box.UserData = (uint)(p_I % 2);
            return s_Box;
        }).ToList();
        s_Leaves.AddRange(Enumerable.Range(0, 2).Select(p_Part => new hkpCollisionShape
        {
            Kind = "mesh", Vertices = [Vector3.Zero, Vector3.UnitX, Vector3.UnitZ], Indices = [0, 1, 2],
            Placement = hkpPlacement.FromTranslation(Vector3.Zero), UserData = (uint)p_Part,
        }));

        var s_Children = new List<HkpShape>();
        void Collect(HkpShape? p_Shape)
        {
            if (p_Shape is HkpMoppBvTreeShape s_Tree)
                Collect(s_Tree.Child);
            else if (p_Shape is HkpListShape s_List)
                foreach (var s_Child in s_List.Children)
                {
                    s_Children.Add(s_Child.Shape!);
                    Collect(s_Child.Shape);
                }
        }

        Collect(Only(s_Leaves));
        Assert.Equal(600, s_Children.Count(p_C => p_C is HkpConvexShape));
        Assert.Equal(2, s_Children.Count(p_C => p_C is HkpMoppBvTreeShape { Child: HkpCompressedMeshShape }));
        // A hit list child that is a list is read again at the outer key, so none is; the convex ones keep their part.
        Assert.DoesNotContain(s_Children, p_C => p_C is HkpListShape);
        Assert.All(s_Children, p_C => Assert.True(p_C.UserData < 2));
    }

    [Fact]
    public void PlacesARotatedBoxWithItsScaleInItsHalfExtents()
    {
        var s_Transform = Assert.IsType<HkpConvexTransformShape>(Only([Box(s_Turned)]));
        var s_Box = Assert.IsType<HkpBoxShape>(s_Transform.Child);

        Assert.Equal(new Vector4(2, 2, 3, 2), s_Box.HalfExtents);
        Assert.Equal(new Vector4(1, 2, 3, 0), s_Transform.Translation);
        Assert.True(Vector4.Distance(new Vector4(0, 1, 0, 0), s_Transform.Column0) < 1e-6f);
    }

    [Fact]
    public void PlacesAnUnrotatedBoxByTranslation()
    {
        var s_Translate = Assert.IsType<HkpConvexTranslateShape>(Only([Box(hkpPlacement.FromTranslation(new Vector3(4, 5, 6)))]));
        Assert.IsType<HkpBoxShape>(s_Translate.Child);
        Assert.Equal(new Vector4(4, 5, 6, 0), s_Translate.Translation);
    }

    [Fact]
    public void BakesAPlacementIntoAHullsVerticesAndPlanes()
    {
        // A unit cube: six planes n.p + w = 0 with outward normals.
        var s_Corners = Enumerable.Range(0, 8).Select(p_I => new Vector3(p_I & 1, (p_I >> 1) & 1, (p_I >> 2) & 1)).ToList();
        var s_Planes = new List<Vector4>
        {
            new(1, 0, 0, -1), new(-1, 0, 0, 0), new(0, 1, 0, -1), new(0, -1, 0, 0), new(0, 0, 1, -1), new(0, 0, -1, 0),
        };
        var s_Hull = Assert.IsType<HkpConvexVerticesShape>(Only([new hkpCollisionShape
        {
            Kind = "convex", Vertices = s_Corners, Planes = s_Planes, Placement = s_Turned,
        }]));

        Assert.Equal(8, s_Hull.VertexCount);
        var s_Placed = s_Corners.Select(s_Turned.Apply).ToList();
        foreach (var s_Plane in s_Hull.PlaneEquations)
        {
            var s_Distances = s_Placed.Select(p_P => Vector3.Dot(new Vector3(s_Plane.X, s_Plane.Y, s_Plane.Z), p_P) + s_Plane.W).ToList();
            Assert.All(s_Distances, p_D => Assert.True(p_D < 1e-5f));
            Assert.Equal(4, s_Distances.Count(p_D => p_D > -1e-5f));
        }
    }

    [Fact]
    public void FindsEachTriangleOfAMeshThroughItsMopp()
    {
        var s_Vertices = new List<Vector3>();
        var s_Indices = new List<int>();
        for (var x = 0; x < 20; ++x)
            for (var z = 0; z < 20; ++z)
            {
                s_Indices.AddRange([s_Vertices.Count, s_Vertices.Count + 1, s_Vertices.Count + 2]);
                s_Vertices.AddRange([new Vector3(x, MathF.Sin(x + z), z), new Vector3(x + 1, 0, z), new Vector3(x, 0, z + 1)]);
            }

        var s_Tree = Assert.IsType<HkpMoppBvTreeShape>(Only([new hkpCollisionShape { Kind = "mesh", Vertices = s_Vertices, Indices = s_Indices, Placement = s_Turned }]));
        var s_Mesh = Assert.IsType<HkpCompressedMeshShape>(s_Tree.Child);
        Assert.Equal(400, s_Mesh.BigTriangles.Count);

        var s_Offset = s_Tree.Code!.Offset;
        foreach (var s_Triangle in HkShapeBounds.OfBigTriangles(s_Mesh))
        {
            var s_Box = MoppBuilder.ToBox(s_Triangle, new Vector3(s_Offset.X, s_Offset.Y, s_Offset.Z), s_Offset.W);
            Assert.Contains(s_Triangle.Key, new MoppQuery(s_Tree.Code.Instructions).Query(s_Box));
        }
    }

    private static hkpCollisionShape TwoPartMesh() => new()
    {
        Kind = "mesh",
        Vertices = [Vector3.Zero, Vector3.UnitX, Vector3.UnitZ, new Vector3(5, 0, 0), new Vector3(6, 0, 0), new Vector3(5, 0, 1)],
        Indices = [0, 1, 2, 3, 4, 5],
        Triangles = [(3, 1), (7, 2)],
    };

    [Fact]
    public void KeepsThePartAndMaterialOfEachTriangle()
    {
        var s_Mesh = Assert.IsType<HkpCompressedMeshShape>(Assert.IsType<HkpMoppBvTreeShape>(Only([TwoPartMesh()])).Child);

        Assert.Equal([(3ul, 1u), (7ul, 2u)], s_Mesh.BigTriangles.Select(p_T => (p_T.UserData, p_T.Material)));
        Assert.Equal(3ul, s_Mesh.UserData);
    }

    [Fact]
    public void SplitsAMeshByPartBesideConvexShapes()
    {
        var s_List = Assert.IsType<HkpListShape>(Only([TwoPartMesh(), Box(hkpPlacement.Identity)]));
        var s_Parts = s_List.Children.Select(p_C => p_C.Shape).OfType<HkpMoppBvTreeShape>().ToList();

        Assert.Equal([3ul, 7ul], s_Parts.Select(p_P => p_P.UserData));
        Assert.Equal([3ul, 7ul], s_Parts.Select(p_P => Assert.Single(Assert.IsType<HkpCompressedMeshShape>(p_P.Child).BigTriangles).UserData));
        Assert.Equal([3ul, 7ul], s_Parts.Select(p_P => p_P.Child!.UserData));
    }

    [Fact]
    public void GivesEachPartItsMaterialAndTheLastValueTheFlagsOfAll()
    {
        HavokAabb s_Box = new(Vector4.Zero, Vector4.One);
        var s_Physics = HavokPhysicsData.CreateBreakable(HkPhysicsBuilder.Build([Box(hkpPlacement.Identity)]), [s_Box, s_Box, s_Box],
            [0x200014DE, 0x0900302B, 0x200014DE]);

        Assert.Equal([0, 1, 0], s_Physics.MaterialIndices.Select(p_I => (int)p_I));
        Assert.Equal([0x200014DEu, 0x0900302Bu, 0x29000000u], s_Physics.MaterialFlagsAndIndices);
        Assert.Equal((2, 1), (s_Physics.MaterialCountUsed, s_Physics.HighestMaterialIndex));
        Assert.Equal(4u, s_Physics.PartCount);
    }

    [Fact]
    public void NestsMoreChildrenThanAListHolds()
    {
        var s_Boxes = Enumerable.Range(0, 600).Select(p_I => Box(hkpPlacement.FromTranslation(new Vector3(p_I * 10, 0, 0)))).ToList();
        var s_Top = Only(s_Boxes);

        static int Leaves(HkpShape p_Shape) => p_Shape switch
        {
            HkpMoppBvTreeShape s_Mopp => Leaves(s_Mopp.Child!),
            HkpListShape s_List => s_List.Children.Count <= 256 ? s_List.Children.Sum(p_C => Leaves(p_C.Shape!)) : int.MinValue,
            _ => 1,
        };
        Assert.Equal(600, Leaves(s_Top));
    }

    [Fact]
    public void BuildsAContainerShapePerRootAndWritesThem()
    {
        var s_Root = HkPhysicsBuilder.Build([Box(hkpPlacement.Identity), Box(s_Turned, 1), Box(hkpPlacement.Identity, 1)]);
        var s_Container = (HavokPhysicsContainer)s_Root.NamedVariants[0].Variant!;

        Assert.IsType<HkpBoxShape>(s_Container.Shapes[0]);
        Assert.IsType<HkpListShape>(s_Container.Shapes[1]);
        foreach (byte s_PointerSize in new byte[] { 4, 8 })
        {
            var s_Read = HkPackfile.Read(HkPackfile.Write(s_Root, s_PointerSize));
            Assert.Equal(2, ((HavokPhysicsContainer)s_Read.NamedVariants[0].Variant!).Shapes.Count);
        }
    }

    [Fact]
    public void TakesInstancesOutOfAGroupsPhysics()
    {
        // Instances of two parts each; the middle two of four go, and the last one's parts with their materials move up.
        var s_Leaves = Enumerable.Range(0, 4).Select(p_I => new hkpShapeInstance { Index = p_I, FirstPart = p_I * 2, PartCount = 2, Placement = hkpPlacement.FromTranslation(new Vector3(p_I * 20, 0, 0)) })
            .SelectMany(p_M => new[] { 0u, 1u }.Select(p_Part => new hkpCollisionShape { Kind = "box", HalfExtents = Vector3.One, Offset = 64 + p_Part, UserData = p_Part, Instance = p_M })).ToList();
        (int, int)[] s_Out = [(2, 4)];
        var s_Resource = Resource(HkPhysicsBuilder.Build(s_Leaves), [.. Enumerable.Range(0, 24).Select(p_I => (byte)(p_I + 10))], [7, 8, 9]);
        var s_Model = new HavokObjectModel();

        var s_Left = hkpShapeInstance.Without(s_Leaves, s_Out);
        Assert.Equal([(0, 0f), (2, 60f)], s_Left.Select(p_L => (p_L.Instance!.FirstPart, p_L.Instance.Placement.Translation.X)).Distinct());
        Assert.Equal(4, s_Left.Count);

        var s_Physics = new HavokPhysicsData(new RimeLib.IO.RimeReader(new MemoryStream(s_Model.Rewrite(s_Model.WithoutParts(s_Resource, s_Out), s_Left))));
        Assert.Equal(20u, s_Physics.PartCount);
        Assert.Equal([10, 11, 16, 17, 18], s_Physics.MaterialIndices.Take(5).Select(p_M => (int)p_M));
        Assert.Equal(20, s_Physics.MaterialIndices.Count);
        Assert.Equal([7u, 8u, 9u], s_Physics.MaterialFlagsAndIndices);
        var s_Shape = ((HavokPhysicsContainer)HkPackfile.Read(s_Physics.HavokInstance32).NamedVariants[0].Variant!).Shapes[0];
        Assert.Equal([0ul, 2ul], ((HkpExtendedMeshShape)((HkpMoppBvTreeShape)s_Shape).Child!).ShapesSubparts.Select(p_S => p_S.UserData));

        Assert.Equal(s_Resource, s_Model.WithoutParts(s_Resource, []));
        Assert.Throws<InvalidDataException>(() => hkpShapeInstance.Without(s_Left, [(1, 2)]));
        Assert.Throws<InvalidDataException>(() => s_Model.WithoutParts(s_Resource, [(20, 8)]));
    }

    /// <summary>A static model group's physics resource: a material for each part and no other array of the parts.</summary>
    private static byte[] Resource(HkRootLevelContainer p_Root, byte[] p_Indices, uint[] p_Materials)
    {
        var s_Stream = new MemoryStream();
        var s_Writer = new RimeLib.IO.RimeWriter(s_Stream);
        var s_AfterIndices = 0x40L + (p_Indices.Length + 15 & ~15);
        s_Writer.Write((uint)p_Indices.Length);
        foreach (var (s_Count, s_Offset) in new[] { (0, 0x40L), (0, 0x40L), (p_Indices.Length, 0x40L), (p_Materials.Length, s_AfterIndices) })
        {
            s_Writer.Write(s_Count);
            s_Writer.Write(s_Offset);
        }
        s_Writer.Align(16);
        s_Writer.Write(p_Indices);
        s_Writer.Align(16);
        foreach (var s_Material in p_Materials)
            s_Writer.Write(s_Material);
        s_Writer.Align(16);
        var s_Packfiles = new byte[] { 4, 8 }.Select(p_Size => HkPackfile.Write(p_Root, p_Size)).ToList();
        foreach (var s_Packfile in s_Packfiles)
        {
            Assert.True(s_Packfile.Serialize(out var s_Data));
            s_Writer.Write(s_Data);
            s_Writer.Align(16);
        }
        foreach (var s_Packfile in s_Packfiles)
            s_Writer.Write(s_Packfile.FixupData.Length);
        foreach (var s_Packfile in s_Packfiles)
            s_Writer.Write(s_Packfile.FixupData);
        foreach (var s_Relocation in new[] { 8, 0x14, 0x20, 0x2C })
            s_Writer.Write(s_Relocation);
        return s_Stream.ToArray();
    }

    [Fact]
    public void InstancesWhoseScalesDifferOnlyByRoundingShareTheirShapes()
    {
        var s_Leaves = new[] { 0.90466f, 0.90466005f, 0.9999998f, 1f, 0.91f }.Select((p_Scale, i) => new hkpCollisionShape
        {
            Kind = "box", HalfExtents = Vector3.One, Offset = 64,
            Instance = new hkpShapeInstance { Index = i, FirstPart = i, PartCount = 1, Placement = hkpPlacement.FromQsTransform(new Vector3(i * 20, 0, 0), Quaternion.Identity, new Vector3(p_Scale)) },
        }).ToList();

        var s_Children = ((HkpExtendedMeshShape)((HkpMoppBvTreeShape)Only(s_Leaves)).Child!).ShapesSubparts.Select(p_S => p_S.ChildShapes[0]).ToList();
        Assert.Same(s_Children[0], s_Children[1]);
        Assert.Same(s_Children[2], s_Children[3]);
        Assert.Equal(3, s_Children.Distinct().Count());
    }

    [Fact]
    public void SharesTheChildShapesOfInstancesInAnExtendedMesh()
    {
        var s_Members = Enumerable.Range(0, 3).Select(p_I => new hkpShapeInstance
        {
            Index = p_I,
            Placement = hkpPlacement.FromQsTransform(new Vector3(p_I * 20, 0, 0), Quaternion.CreateFromAxisAngle(Vector3.UnitY, p_I), new Vector3(p_I == 2 ? 2 : 1)),
            FirstPart = p_I * 2,
            PartCount = 2,
        }).ToList();
        var s_Local = hkpPlacement.FromTranslation(new Vector3(0, 1, 0));
        var s_Leaves = s_Members.SelectMany(p_M => new[] { 0, 1 }.Select(p_Part => new hkpCollisionShape
        {
            Kind = "box", HalfExtents = Vector3.One, Offset = 64 + p_Part, UserData = (uint)p_Part, Instance = p_M,
            LocalPlacement = s_Local, Placement = p_M.Placement.Compose(s_Local),
        })).ToList();

        var s_Tree = Assert.IsType<HkpMoppBvTreeShape>(Only(s_Leaves));
        var s_Mesh = Assert.IsType<HkpExtendedMeshShape>(s_Tree.Child);

        Assert.Equal([0ul, 2ul, 4ul], s_Mesh.ShapesSubparts.Select(p_S => p_S.UserData));
        Assert.Same(s_Mesh.ShapesSubparts[0].ChildShapes[1], s_Mesh.ShapesSubparts[1].ChildShapes[1]);
        Assert.NotSame(s_Mesh.ShapesSubparts[0].ChildShapes[1], s_Mesh.ShapesSubparts[2].ChildShapes[1]);
        Assert.Equal(new Vector4(2, 2, 2, 2), ((HkpBoxShape)((HkpConvexTranslateShape)s_Mesh.ShapesSubparts[2].ChildShapes[0]).Child!).HalfExtents);

        var s_Offset = s_Tree.Code!.Offset;
        foreach (var s_Child in HkShapeBounds.OfShapesSubparts(s_Mesh))
        {
            var s_Box = MoppBuilder.ToBox(s_Child, new Vector3(s_Offset.X, s_Offset.Y, s_Offset.Z), s_Offset.W);
            Assert.Contains(s_Child.Key, new MoppQuery(s_Tree.Code.Instructions).Query(s_Box));
        }

        var s_Read = HkPackfile.Read(HkPackfile.Write(HkPhysicsBuilder.Build(s_Leaves), 8));
        var s_ReadMesh = (HkpExtendedMeshShape)((HkpMoppBvTreeShape)((HavokPhysicsContainer)s_Read.NamedVariants[0].Variant!).Shapes[0]).Child!;
        Assert.Same(s_ReadMesh.ShapesSubparts[0].ChildShapes[0], s_ReadMesh.ShapesSubparts[1].ChildShapes[0]);
    }

    /// <summary>The axis leads the frame, right-handed, and both bodies have the same one, as in BF3's own hung objects.</summary>
    [Theory]
    [InlineData(4)]
    [InlineData(8)]
    public void HangsABodyOnTheWorld(byte p_PointerSize)
    {
        HkpConstraintInstance Written(hkpHinge p_Hinge)
        {
            var s_Read = HkPackfile.Read(HkPackfile.Write(HkPhysicsBuilder.Build([Box(hkpPlacement.Identity)], p_Hinge), p_PointerSize));
            return Assert.IsType<HkpConstraintInstance>(Assert.Single(((HavokPhysicsContainer)s_Read.NamedVariants[0].Variant!).Constraints));
        }

        var s_Limited = Written(new hkpHinge(new Vector3(0, 1.28f, 0), Vector3.UnitX, Vector3.UnitY, (-0.5f, 0.25f), 0.75f));
        Assert.IsType<HkpBoxShape>(s_Limited.EntityA!.Shape);
        Assert.Null(s_Limited.EntityB);
        var s_Data = Assert.IsType<HkpLimitedHingeConstraintData>(s_Limited.Data);
        Assert.Equal([Vector4.UnitX, Vector4.UnitY, Vector4.UnitZ, new Vector4(0, 1.28f, 0, 0)], s_Data.Transforms.TransformA);
        Assert.Equal(s_Data.Transforms.TransformA, s_Data.Transforms.TransformB);
        Assert.Equal((-0.5f, 0.25f, 0.75f), (s_Data.MinAngle, s_Data.MaxAngle, s_Data.MaxFrictionTorque));

        Assert.IsType<HkpHingeConstraintData>(Written(new hkpHinge(Vector3.Zero, Vector3.UnitY, Vector3.UnitZ, null, 0)).Data);
        Assert.Empty(((HavokPhysicsContainer)HkPhysicsBuilder.Build([Box(hkpPlacement.Identity)]).NamedVariants[0].Variant!).Constraints);
    }

    /// <summary>The game takes part i of a debris cluster out of child i of the list, however many parts there are and shapes a part has.</summary>
    [Fact]
    public void ListsADebrisClustersPartsAtTheirIndices()
    {
        hkpCollisionShape Piece(int p_Part)
        {
            var s_Box = Box(hkpPlacement.FromTranslation(new Vector3(p_Part * 10, 0, 0)));
            s_Box.UserData = (uint)p_Part;
            return s_Box;
        }

        HkpListShape List(int p_PartCount, params int[] p_Parts) => Assert.IsType<HkpListShape>(Assert.Single(
            ((HavokPhysicsContainer)HkPhysicsBuilder.BuildPartList(p_Parts.Select(Piece).ToList(), p_PartCount).NamedVariants[0].Variant!).Shapes));

        Assert.IsType<HkpBoxShape>(Assert.Single(List(1, 0).Children).Shape);

        // Out of order, with two shapes for part 1 and more parts than another object's list has without a MOPP.
        var s_Children = List(7, 6, 1, 0, 2, 3, 1, 4, 5).Children.Select(p_C => p_C.Shape!).ToList();
        Assert.Equal(Enumerable.Range(0, 7).Select(p_I => (ulong)p_I), s_Children.Select(p_C => p_C.UserData));
        Assert.Equal(2, Assert.IsType<HkpListShape>(s_Children[1]).Children.Count);
        Assert.Equal(new Vector4(60, 0, 0, 0), Assert.IsType<HkpConvexTranslateShape>(s_Children[6]).Translation);

        Assert.Throws<InvalidDataException>(() => List(3, 0, 2));
        Assert.Throws<InvalidDataException>(() => List(2, 0, 1, 2));
    }

    /// <summary>A breakable cluster's body and container share the list of parts, and each part is its breakable child's shape.</summary>
    [Fact]
    public void SharesABreakableClustersPartsBetweenItsLists()
    {
        IReadOnlyList<(IReadOnlyList<hkpCollisionShape>, hkpPlacement)> Children(hkpPlacement p_Placement) =>
            [([Box(hkpPlacement.Identity)], hkpPlacement.Identity), ([Box(hkpPlacement.Identity), Box(hkpPlacement.Identity)], p_Placement)];

        var (s_Whole, s_Compound) = HkPhysicsBuilder.BuildBreakableParts(Children(hkpPlacement.Identity), 2);
        Assert.Equal((0xFFFFFFFFul, 0ul), (s_Whole.UserData, s_Compound.UserData));
        Assert.Equal([0ul, 1ul], s_Whole.Children.Select(p_C => p_C.Shape!.UserData));
        Assert.Same(s_Whole.Children[1].Shape, s_Compound.Children[1].Shape);

        Assert.Throws<InvalidDataException>(() => HkPhysicsBuilder.BuildBreakableParts(Children(hkpPlacement.Identity), 3));
        Assert.Throws<NotSupportedException>(() => HkPhysicsBuilder.BuildBreakableParts(Children(s_Turned), 2));
    }

    /// <summary>A breakable child of more pieces than a list holds has them in lists of a list, each with the child's index.</summary>
    [Fact]
    public void ListsABreakableChildsManyPiecesInLists()
    {
        var s_Many = Enumerable.Range(0, 290).Select(p_I => Box(hkpPlacement.FromTranslation(new Vector3(p_I * 3, 0, 0)))).ToList();
        var (s_Whole, s_Children, s_Keys) = HkPhysicsBuilder.BuildBreakable(
            [([Box(hkpPlacement.Identity)], hkpPlacement.Identity), (s_Many, hkpPlacement.Identity)]);

        Assert.Equal(291, Assert.Single(Assert.IsType<HkpExtendedMeshShape>(s_Whole.Child).ShapesSubparts).ChildShapes.Count);
        Assert.Equal([1, 290], s_Keys.Select(p_K => p_K.Count));

        var s_Outer = Assert.IsType<HkpListShape>(s_Children[1]);
        var s_Lists = s_Outer.Children.Select(p_C => Assert.IsType<HkpListShape>(p_C.Shape)).ToList();
        Assert.Equal([256, 34], s_Lists.Select(p_L => p_L.Children.Count));
        Assert.All(s_Lists.SelectMany(p_L => p_L.Children.Select(p_C => p_C.Shape!)).Append(s_Outer).Concat(s_Lists), p_S => Assert.Equal(1ul, p_S.UserData));
    }

    /// <summary>What an object placed at a scale runs into: each shape and where it is, about the object's origin, alone or in an instance.</summary>
    [Fact]
    public void ScalesAnObjectsShapesAboutItsOrigin()
    {
        var s_Box = Box(hkpPlacement.FromTranslation(new Vector3(4, 5, 6)));
        var s_Scaled = hkpCollisionShape.Scaled([s_Box], 0.5f);

        var s_Placed = Assert.IsType<HkpConvexTranslateShape>(Only(s_Scaled));
        Assert.Equal(new Vector4(2, 2.5f, 3, 0), s_Placed.Translation);
        Assert.Equal(new Vector4(0.5f, 1, 1.5f, 0.5f), Assert.IsType<HkpBoxShape>(s_Placed.Child).HalfExtents);
        Assert.Equal(new Vector3(4, 5, 6), s_Box.Placement.Translation);

        var s_Instance = new hkpShapeInstance { FirstPart = 3, PartCount = 1, Placement = hkpPlacement.FromTranslation(new Vector3(8, 0, 0)) };
        var s_Two = hkpCollisionShape.Scaled(Enumerable.Range(0, 2).Select(_ => new hkpCollisionShape
        {
            Kind = "box", HalfExtents = Vector3.One, Instance = s_Instance, Placement = s_Instance.Placement,
        }), 0.5f);
        Assert.Same(s_Two[0].Instance, s_Two[1].Instance);
        Assert.Equal((3, new Vector3(4, 0, 0), new Vector3(0.5f)), (s_Two[0].Instance!.FirstPart, s_Two[0].Instance!.Placement.Translation, s_Two[0].Instance!.Placement.Scale));
        Assert.Equal(new Vector3(8, 0, 0), s_Instance.Placement.Translation);
    }
}
