using System.Numerics;
using RimeLib.Content.Frostbite;
using RimeLib.Frostbite;
using RimeLib.Havok.Authoring;
using RimeLib.Havok.Frostbite2_0.Frostbite;
using RimeLib.Havok.Frostbite2_0.Mopp;
using RimeLib.Havok.Frostbite2_0.Packfile;
using RimeLib.IO;
using Bounds = RimeLib.Havok.Authoring.Collider.Bounds;

namespace RimeLib.Havok.Frostbite2_0;

/// <summary>
/// A connected breakable model for a stationary building: one Main body with a building controller, a compound with one
/// simple child per part, the support connections and the key map, in both packfile widths. The recipe is that of
/// docs/formats/destruction.md. Shapes are fitted as for ordinary collision.
/// </summary>
public class BreakableBuilder : IBreakableBuilder
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    /// <summary>GameEntityData.RuntimeComponentCount counts the parts and the controller and is a signed byte.</summary>
    public const int MaxParts = sbyte.MaxValue - 1;

    private const int c_FlagSet = unchecked((int)0xF0001013);
    private const int c_ConnectionList = unchecked((int)0xF0001010);
    private const int c_Fracture = unchecked((int)0xF0001012);
    private const int c_KeyMap = unchecked((int)0xF0001015);
    private const int c_Graphics = unchecked((int)0xF0010000);
    private const uint c_BodyType = 0xF0010006;
    private const uint c_ShapeType = 0xF0010001;
    private const uint c_FirstKey = 0xF023DFE4;
    private const uint c_KeyCount = 0xF023DFE5;
    private const byte c_FixedQuality = 1;

    public BreakableBuild Build(BreakableModel p_Model)
    {
        Validate(p_Model);

        var s_Children = p_Model.Parts
            .Select(p_Part => ((IReadOnlyList<hkpCollisionShape>)p_Part.Colliders.Select(Collider.Shape).ToList(), hkpPlacement.Identity))
            .ToList();
        var s_Bounds = p_Model.Parts.Select(p_Part => p_Part.Bounds).ToList();

        var (s_Whole, s_Shapes, s_Keys) = HkPhysicsBuilder.BuildBreakable(s_Children);
        var s_Container = new HavokPhysicsContainer { Shapes = [s_Whole] };
        var s_Main = Building(p_Model, s_Bounds, s_Whole, s_Shapes, s_Keys);
        var s_Bodies = new HkMemoryResourceContainer
        {
            ResourceHandles = [new HkMemoryResourceHandle { Name = "Breakable Body 0", Variant = s_Main }],
        };

        var s_Root = new HkRootLevelContainer
        {
            NamedVariants =
            [
                new("PhysicsContainer", s_Container.ClassName, s_Container),
                new("Breakable Bodies", s_Bodies.ClassName, s_Bodies),
            ],
        };

        var s_Physics = HavokPhysicsData.CreateBreakable(s_Root,
            s_Bounds.Select(p_B => new HavokAabb(new Vector4(p_B.Min, 0), new Vector4(p_B.Max, 0))).ToList(),
            p_Model.Parts.Select(p_P => p_P.Material).ToList());
        if (!s_Physics.Serialize(out var s_Data))
            throw new InvalidDataException("Cannot serialize breakable collision.");

        var s_Readback = Read(s_Data);
        Check(p_Model, s_Children, s_Readback);

        return new BreakableBuild(HavokObjectModel.PhysicsName(p_Model.Name), ResourceType.HavokDestructionPhysicsData, s_Data,
            HavokResourceCookie.Of(s_Data).ToArray(), p_Model.Parts.Select(p_P => p_P.Id).ToList(),
            p_Model.Parts.Select(p_P => p_P.Fixed).ToList(), s_Readback);
    }

    private static void Validate(BreakableModel p_Model)
    {
        if (p_Model.Parts.Count > MaxParts)
            throw new InvalidDataException($"Split this breakable asset into groups of at most {MaxParts} parts. It has {p_Model.Parts.Count}.");

        foreach (var s_Collider in p_Model.Parts.SelectMany(p_Part => p_Part.Colliders))
        {
            if (s_Collider.Kind == "mesh")
                throw new InvalidDataException($"Use a convex hull or a primitive for breakable part {s_Collider.Part}.");
        }
    }

    private static HkdProperty Flags(params (uint Key, uint Value)[] p_Flags) =>
        new(c_FlagSet, new HkdPropertyFlagSet
        {
            Properties = p_Flags.Select(p_F => new HkdPropertyFlagSet.Property(p_F.Key, 0, p_F.Value, 0)).ToList(),
        });

    /// <summary>hkHalf8 holds the upper bits of rounded float values.</summary>
    private static ushort Packed(float p_Value) =>
        (ushort)(BitConverter.SingleToUInt32Bits(p_Value * 1.00390625f) >> 16);

    /// <summary>The mass properties of a solid box at 1000 kg/m³, which stands in for the shape's inertia.</summary>
    private static void SetMass(HkdBreakableShape p_Shape, Bounds p_Bounds)
    {
        var s_Size = p_Bounds.Size;
        var s_Volume = s_Size.X * s_Size.Y * s_Size.Z;
        var s_Mass = s_Volume * 1000;
        var s_Second = s_Size * s_Size * (s_Mass / 12);
        p_Shape.ComAndMass = new Vector4(p_Bounds.Center, s_Mass);
        p_Shape.InertiaAndValues =
        [
            Packed(s_Second.Y + s_Second.Z), Packed(s_Second.X + s_Second.Z), Packed(s_Second.X + s_Second.Y),
            Packed(s_Volume), 0, 0, Packed(0.1f), Packed(p_Shape is HkdCompoundBreakableShape ? 0.7f : 1),
        ];
        p_Shape.MajorAxisSpace = 0xf4808080; // Packed identity quaternion.
    }

    private static HkdBreakableBody Building(BreakableModel p_Model, List<Bounds> p_Bounds, HkpMoppBvTreeShape p_Whole,
        List<HkpShape> p_Shapes, List<List<uint>> p_Keys)
    {
        var s_Links = new HkdBreakableShapeConnectionList();
        var s_Map = new HkdBreakableBodyShapeKeyToChildMap();
        var s_Compound = new HkdCompoundBreakableShape
        {
            TypeAndFlags = 2,
            ConnectivityType = 2,
            UseChildrenBreakableThreshold = true,
            PhysicsShape = p_Whole,
            ObjectProperties = [new(c_ConnectionList, s_Links)],
        };

        // The building controller runs ContactRegion on every detached body. A no-template
        // fracture removes the piece without asking for an external debris cluster.
        var s_Fracture = new HkdDebrisFracture
        {
            RootToLeafRatio = 1_000_000,
            MaxDistanceForConnection = 0.1f,
            RefitPhysicsShapes = 1,
            InsertType = 2,
            Density = 1,
            MaxNumPieces = 0xFFFF001E,
        };

        for (var i = 0; i < p_Model.Parts.Count; ++i)
        {
            var s_Part = p_Model.Parts[i];
            var s_Keys = p_Keys[i];
            var s_Graphics = new HavokGraphicsShape { NumChildTransforms = 1, DisplayParts = [new((ushort)i, 1)] };
            var s_Child = new HkdBreakableShape
            {
                TypeAndFlags = 1,
                ConnectivityType = 2,
                QualityType = s_Part.Fixed ? c_FixedQuality : (byte)0,
                PhysicsShape = p_Shapes[i],
                UserData = (uint)i,
                ObjectProperties =
                [
                    Flags((c_ShapeType, 1), (c_FirstKey, s_Keys[0] & 0x7fffffff), (c_KeyCount, (uint)s_Keys.Count)),
                    new(c_Graphics, s_Graphics),
                ],
            };

            if (!s_Part.Fixed)
                s_Child.ObjectProperties.Add(new(c_Fracture, s_Fracture));

            SetMass(s_Child, p_Bounds[i]);
            s_Compound.Children.Add(new(Vector4.UnitW, Vector4.Zero, s_Child, 0, 0, ushort.MaxValue, 0, 0, 0));
            s_Map.ShapeKeyToChildren.Add(new(s_Keys, s_Child));
            if (s_Part.Fixed)
            {
                s_Compound.TypeAndFlags |= 16;
                s_Compound.QualityType = c_FixedQuality;
            }
        }

        // Each connection has area 1, a pivot halfway between the part boxes and a normal from B towards A.
        foreach (var (a, b) in p_Model.Connections)
        {
            var s_Direction = p_Bounds[a].Center - p_Bounds[b].Center;
            var s_Normal = s_Direction == Vector3.Zero ? Vector3.UnitY : Vector3.Normalize(s_Direction);
            var s_Pivot = new Vector4((p_Bounds[a].Center + p_Bounds[b].Center) / 2, 0);
            s_Links.Connections.Add(new(s_Pivot, s_Pivot, new Vector4(s_Normal, 0), 1,
                s_Compound.Children[a].Shape, s_Compound.Children[b].Shape));
        }

        var s_Total = p_Bounds.Aggregate((p_A, p_B) => p_A.Union(p_B));
        SetMass(s_Compound, s_Total);
        var s_Rigid = HkpRigidBody.ForBreakableBody(p_Whole, s_Total.Size.Length() / 2, 5);

        // The MOPP exposes the subpart directly. A translated convex leaf adds one level.
        var s_Mesh = (HkpExtendedMeshShape)p_Whole.Child!;
        var s_Wrapped = s_Mesh.ShapesSubparts[0].ChildShapes.Any(p_S => p_S is HkpConvexWrapperShape);
        s_Rigid.NumShapeKeysInContactPointProperties = s_Wrapped ? (byte)2 : (byte)1;

        return new HkdBreakableBody
        {
            BodyTypeAndFlags = 1,
            PhysicsBody = s_Rigid,
            BreakableShape = s_Compound,
            Controller = new HkdBuildingController { Type = 7 },
            ObjectProperties = [Flags((c_BodyType, 1)), new(c_KeyMap, s_Map)],
        };
    }

    /// <summary>The written parts, keys, flags and connections must read back as the input asked.</summary>
    private static void Check(BreakableModel p_Model, List<(IReadOnlyList<hkpCollisionShape> Leaves, hkpPlacement)> p_Children,
        BreakableReadback p_Readback)
    {
        void Require(bool p_Ok, string p_What)
        {
            if (!p_Ok)
                throw new InvalidDataException($"The breakable collision of {p_Model.Name} read back with {p_What}.");
        }

        var s_Parts = p_Model.Parts.Count;
        Require(p_Readback.PartCount == s_Parts + 1 && p_Readback.PartBounds.Count == s_Parts + 1, $"header part count {p_Readback.PartCount}");
        Require(p_Readback.MaterialIndices.Select(p_M => p_Readback.MaterialWords[p_M]).SequenceEqual(p_Model.Parts.Select(p_P => p_P.Material)),
            "other physical materials");
        Require(p_Readback.Children.Count == s_Parts, $"{p_Readback.Children.Count} children");

        var s_Next = 0x80000000u;
        for (var i = 0; i < s_Parts; ++i)
        {
            var s_Child = p_Readback.Children[i];
            var s_Fixed = p_Model.Parts[i].Fixed;
            var s_Count = (uint)p_Children[i].Leaves.Count;
            Require(s_Child.UserData == i, $"child {i} numbered {s_Child.UserData}");
            Require(s_Child.Fixed == s_Fixed && s_Child.Fracture == !s_Fixed, $"part {p_Model.Parts[i].Id} fixed {s_Child.Fixed}");
            Require(s_Child.Displays.SequenceEqual([(ushort)i]), $"part {i} displaying [{string.Join(",", s_Child.Displays)}]");
            Require(s_Child.Keys.SequenceEqual(Enumerable.Range(0, (int)s_Count).Select(p_K => s_Next + (uint)p_K)) &&
                s_Child.FirstKey == (s_Next & 0x7fffffff) && s_Child.KeyCount == s_Count, $"other keys on part {i}");
            Require(s_Child.Leaves.Count == s_Count, $"{s_Child.Leaves.Count} shapes on part {i}");
            s_Next += s_Count;
        }

        var s_AllKeys = p_Readback.Children.SelectMany(p_C => p_C.Keys).Order();
        Require(p_Readback.TreeKeys.SequenceEqual(s_AllKeys), "a query tree over other keys than the key map");

        Require(p_Readback.Connections.Select(p_C => (p_C.A, p_C.B)).SequenceEqual(p_Model.Connections), "other connections");
    }

    /// <summary>Throws NotSupportedException naming what the readback does not cover.</summary>
    static BreakableReadback Read(byte[] p_Resource)
    {
        var s_Physics = new HavokPhysicsData(new RimeReader(new MemoryStream(p_Resource)));
        if (s_Physics.ArraySlotCount != 4)
            throw new NotSupportedException($"A physics header with {s_Physics.ArraySlotCount} arrays is not a breakable model.");

        var s_Narrow = Body(HkPackfile.Read(s_Physics.HavokInstance32));
        var s_Wide = Body(HkPackfile.Read(s_Physics.HavokInstance64));
        if (Describe(s_Narrow) != Describe(s_Wide))
            throw new InvalidDataException("The 32-bit and 64-bit breakable packfiles read back differently.");

        return new BreakableReadback(
            (int)s_Physics.PartCount,
            s_Physics.LocalAabbs.Select(p_B => (new Vector3(p_B.Min.X, p_B.Min.Y, p_B.Min.Z), new Vector3(p_B.Max.X, p_B.Max.Y, p_B.Max.Z))).ToList(),
            s_Physics.MaterialIndices.ToList(),
            s_Physics.MaterialFlagsAndIndices.ToList(),
            s_Narrow.Children,
            s_Narrow.Connections,
            s_Narrow.TreeKeys,
            s_Narrow.ShapeKeyDepth);
    }

    private sealed record BodyReadback(List<BreakableChildReadback> Children, List<BreakableConnectionReadback> Connections,
        List<uint> TreeKeys, int ShapeKeyDepth);

    private static string Describe(BodyReadback p_Body) => string.Join("\n",
        p_Body.Children.Select(p_C => string.Join(" ", p_C.UserData, p_C.Fixed, p_C.FirstKey, p_C.KeyCount, string.Join(",", p_C.Keys),
            string.Join(",", p_C.Displays), p_C.Fracture, string.Join(";", p_C.Leaves.Select(HkShapeLeaves.Describe)))).Concat(
        p_Body.Connections.Select(p_C => $"{p_C}")).Append(string.Join(",", p_Body.TreeKeys)).Append($"{p_Body.ShapeKeyDepth}"));

    /// <summary>The one Main body of the writer's layout: its children, connections and the keys of the shared whole shape.</summary>
    private static BodyReadback Body(HkRootLevelContainer p_Root)
    {
        if (p_Root.NamedVariants.Count != 2 ||
            p_Root.NamedVariants[0] is not { Name: "PhysicsContainer", Variant: HavokPhysicsContainer s_Container } ||
            p_Root.NamedVariants[1] is not { Name: "Breakable Bodies", Variant: HkMemoryResourceContainer s_Bodies })
            throw new NotSupportedException(
                $"A packfile with variants {string.Join(", ", p_Root.NamedVariants.Select(p_V => p_V.Name))} is not a single Main body breakable model.");

        if (s_Bodies.ResourceHandles is not [{ Variant: HkdBreakableBody s_Body }] ||
            s_Body.BreakableShape is not HkdCompoundBreakableShape s_Compound ||
            s_Body.PhysicsBody?.Shape is not HkpMoppBvTreeShape { Child: HkpExtendedMeshShape { ShapesSubparts: [var s_Subpart] } s_Mesh } s_Whole)
            throw new NotSupportedException("Breakable readback covers one body with a compound shape over one extended mesh shapes subpart.");

        if (s_Container.Shapes is not [var s_Shape] || s_Shape != s_Whole || s_Compound.PhysicsShape != s_Whole)
            throw new InvalidDataException("The physics container, the compound and the rigid body do not share one whole shape.");

        var s_Map = Property<HkdBreakableBodyShapeKeyToChildMap>(s_Body.ObjectProperties, c_KeyMap)
            ?? throw new InvalidDataException("The Main body has no shape key map.");
        var s_Links = Property<HkdBreakableShapeConnectionList>(s_Compound.ObjectProperties, c_ConnectionList);

        var s_Ordinal = uint.MaxValue >> s_Mesh.NumBitsForSubpartIndex;
        var s_Shapes = s_Compound.Children.Select(p_C => p_C.Shape ?? throw new InvalidDataException("A compound child without a shape.")).ToList();
        var s_Children = new List<BreakableChildReadback>();
        foreach (var s_Child in s_Shapes)
        {
            var s_Rows = s_Map.ShapeKeyToChildren.Where(p_R => p_R.Child == s_Child).ToList();
            if (s_Rows.Count != 1)
                throw new InvalidDataException($"Compound child {s_Child.UserData} has {s_Rows.Count} key map rows.");

            var s_Keys = s_Rows[0].Keys;
            foreach (var s_Key in s_Keys)
            {
                var s_Piece = (s_Key & s_Ordinal) < s_Subpart.ChildShapes.Count ? s_Subpart.ChildShapes[(int)(s_Key & s_Ordinal)] : null;
                if (s_Piece == null || s_Piece.UserData != s_Child.UserData)
                    throw new InvalidDataException($"Key 0x{s_Key:x8} of compound child {s_Child.UserData} selects another part's shape.");
            }

            var s_Flags = Property<HkdPropertyFlagSet>(s_Child.ObjectProperties, c_FlagSet)?.Properties ?? [];
            uint Flag(uint p_Key) => s_Flags.FirstOrDefault(p_F => p_F.Key == p_Key)?.ValueLow ?? uint.MaxValue;

            var s_Leaves = new List<hkpCollisionShape>();
            HkShapeLeaves.Visit(s_Child.PhysicsShape ?? throw new InvalidDataException($"Compound child {s_Child.UserData} has no physics."),
                hkpPlacement.Identity, 0, 0, s_Leaves);

            s_Children.Add(new BreakableChildReadback(
                (uint)s_Child.UserData,
                s_Child.QualityType == c_FixedQuality,
                Flag(c_FirstKey),
                Flag(c_KeyCount),
                s_Keys,
                Property<HavokGraphicsShape>(s_Child.ObjectProperties, c_Graphics)?.DisplayParts.Select(p_D => p_D.Index).ToList() ?? [],
                s_Child.ObjectProperties.Any(p_P => p_P.Key == c_Fracture),
                s_Leaves));
        }

        var s_Connections = (s_Links?.Connections ?? []).Select(p_C => new BreakableConnectionReadback(
            s_Shapes.IndexOf(p_C.A!), s_Shapes.IndexOf(p_C.B!),
            new Vector3(p_C.PivotA.X, p_C.PivotA.Y, p_C.PivotA.Z),
            new Vector3(p_C.SeparatingNormal.X, p_C.SeparatingNormal.Y, p_C.SeparatingNormal.Z),
            p_C.ContactArea)).ToList();
        if (s_Connections.Any(p_C => p_C.A < 0 || p_C.B < 0))
            throw new InvalidDataException("A support connection refers to a shape outside the compound.");

        var s_Tree = new MoppQuery(s_Whole.Code!.Instructions).Query(new MoppBox(0, 0, 0, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF)).Order().ToList();
        return new BodyReadback(s_Children, s_Connections, s_Tree, s_Body.PhysicsBody.NumShapeKeysInContactPointProperties);
    }

    private static T? Property<T>(IEnumerable<HkdProperty> p_Properties, int p_Key) where T : HkObject =>
        p_Properties.FirstOrDefault(p_P => p_P.Key == p_Key)?.Object as T;
}
