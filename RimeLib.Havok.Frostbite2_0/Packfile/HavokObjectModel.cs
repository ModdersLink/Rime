using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Havok.Frostbite2_0.Mopp;
using RimeLib.Frostbite;
using RimeLib.Havok.Frostbite2_0.Frostbite;
using RimeLib.IO;

namespace RimeLib.Havok.Frostbite2_0.Packfile;

public class HavokObjectModel : IHavokObjectModel
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public byte[] Rewrite(byte[] p_Resource)
    {
        var s_Physics = new HavokPhysicsData(new RimeReader(new MemoryStream(p_Resource)));
        s_Physics.HavokInstance32 = HkPackfile.Write(HkPackfile.Read(s_Physics.HavokInstance32), 4);
        s_Physics.HavokInstance64 = HkPackfile.Write(HkPackfile.Read(s_Physics.HavokInstance64), 8);

        if (!s_Physics.Serialize(out var s_Data))
            throw new InvalidDataException("The physics resource could not be written.");
        return s_Data;
    }

    public byte[] Rewrite(byte[] p_Resource, IReadOnlyList<hkpCollisionShape> p_Shapes, hkpHinge? p_Hinge = null, bool p_PartList = false) =>
        HkPackfile.Rewrite(p_Resource, p_PartList
            ? HkPhysicsBuilder.BuildPartList(p_Shapes, (int)new HavokPhysicsData(new RimeReader(new MemoryStream(p_Resource))).PartCount)
            : HkPhysicsBuilder.Build(p_Shapes, p_Hinge));

    public byte[] WithShapes(byte[] p_Resource, IReadOnlyList<hkpCollisionShape> p_Boxes)
    {
        var s_Physics = new HavokPhysicsData(new RimeReader(new MemoryStream(p_Resource)));
        if (s_Physics.PartCount != 1 || s_Physics.LocalAabbs.Count != 1)
            throw new InvalidDataException($"A physics resource of {s_Physics.PartCount} parts, not one.");

        var (s_Min, s_Max) = (new Vector3(float.MaxValue), new Vector3(float.MinValue));
        foreach (var s_Box in p_Boxes)
        {
            if (s_Box.Kind != "box" || s_Box.UserData != 0)
                throw new System.NotSupportedException($"A {s_Box.Kind} of part {s_Box.UserData} among the boxes of one part.");

            var s_Half = s_Box.HalfExtents + new Vector3(s_Box.Radius);
            var s_Reach = Vector3.Abs(s_Box.Placement.Column0) * s_Half.X + Vector3.Abs(s_Box.Placement.Column1) * s_Half.Y + Vector3.Abs(s_Box.Placement.Column2) * s_Half.Z;
            s_Min = Vector3.Min(s_Min, s_Box.Placement.Translation - s_Reach);
            s_Max = Vector3.Max(s_Max, s_Box.Placement.Translation + s_Reach);
        }

        s_Physics.LocalAabbs[0] = new HavokAabb(new Vector4(s_Min, s_Physics.LocalAabbs[0].Min.W), new Vector4(s_Max, s_Physics.LocalAabbs[0].Max.W));
        var s_Root = HkPhysicsBuilder.Build(p_Boxes);
        s_Physics.HavokInstance32 = HkPackfile.Write(s_Root, 4);
        s_Physics.HavokInstance64 = HkPackfile.Write(s_Root, 8);
        if (!s_Physics.Serialize(out var s_Data))
            throw new InvalidDataException("The physics resource could not be written.");
        return s_Data;
    }

    public byte[] WithoutParts(byte[] p_Resource, IReadOnlyList<(int First, int Count)> p_Parts)
    {
        var s_Physics = new HavokPhysicsData(new RimeReader(new MemoryStream(p_Resource)));
        s_Physics.RemoveParts(p_Parts);
        if (!s_Physics.Serialize(out var s_Data))
            throw new InvalidDataException("The physics resource could not be written.");
        return s_Data;
    }

    public byte[] Write(IReadOnlyList<hkpCollisionShape> p_Shapes, Vector3 p_Min, Vector3 p_Max)
    {
        var s_Physics = HavokPhysicsData.CreateSinglePart(HkPhysicsBuilder.Build(p_Shapes), new HavokAabb(new Vector4(p_Min, 0), new Vector4(p_Max, 0)), 0);
        if (!s_Physics.Serialize(out var s_Data))
            throw new InvalidDataException("The physics resource could not be written.");
        return s_Data;
    }

    public IReadOnlyList<hkpCollisionShape> Leaves(byte[] p_Resource)
    {
        var s_Physics = new HavokPhysicsData(new RimeReader(new MemoryStream(p_Resource)));
        var s_Narrow = HkShapeLeaves.Leaves(HkPackfile.Read(s_Physics.HavokInstance32));
        var s_Wide = HkShapeLeaves.Leaves(HkPackfile.Read(s_Physics.HavokInstance64));
        if (!s_Narrow.Select(HkShapeLeaves.Describe).SequenceEqual(s_Wide.Select(HkShapeLeaves.Describe)))
            throw new InvalidDataException("The 32-bit and 64-bit collision packfiles read back differently.");
        return s_Narrow;
    }

    public string ResourceName(string p_Asset) => PhysicsName(p_Asset);

    /// <summary>BF3 names a physics resource after its asset, with the physics part index and the platform.</summary>
    internal static string PhysicsName(string p_Asset) => p_Asset + "_Physics_0_Win32";

    public byte[] Meta(byte[] p_Resource) => HavokResourceCookie.Of(p_Resource).ToArray();

    public IReadOnlyList<string> CheckMopps(byte[] p_Resource, out int p_Trees)
    {
        var s_Physics = new HavokPhysicsData(new RimeReader(new MemoryStream(p_Resource)));
        var s_Root = HkPackfile.Read(s_Physics.HavokInstance32);
        var s_Misses = new List<string>();
        p_Trees = 0;

        foreach (var s_Tree in Trees(s_Root))
        {
            if (s_Tree.Code is not { } s_Code || Primitives(s_Tree.Child) is not { } s_Primitives)
                continue;

            ++p_Trees;
            // BF3's are over closer bounds than these where a shape is rotated, so not up to each face of them.
            Check("BF3's", s_Code.Offset, s_Code.Instructions, s_Primitives, false, s_Misses);
            if (s_Primitives.Count > 0)
            {
                var (s_Offset, s_Built) = MoppBuilder.Build(s_Primitives);
                Check("Rime's", s_Offset, s_Built, s_Primitives, true, s_Misses);
            }
        }

        return s_Misses;
    }

    /// <summary>
    /// The keys and bounds a MOPP is over that can be bounded: a list's children, a compressed
    /// mesh's big triangles, whose keys are their indices, or an extended mesh's shape subparts' children.
    /// </summary>
    private static List<MoppPrimitive>? Primitives(HkpShape? p_Child)
    {
        switch (p_Child)
        {
            case HkpListShape s_List:
                return s_List.Children
                    .Select((p_Child, p_Index) => (p_Index, Bounds: p_Child.Shape is { } s_Shape ? HkShapeBounds.Of(s_Shape) : null))
                    .Where(p_C => p_C.Bounds != null)
                    .Select(p_C => new MoppPrimitive((uint)p_C.p_Index, p_C.Bounds!.Value.Min, p_C.Bounds.Value.Max))
                    .ToList();

            case HkpCompressedMeshShape s_Mesh:
                return HkShapeBounds.OfBigTriangles(s_Mesh);

            case HkpExtendedMeshShape s_Mesh:
                return HkShapeBounds.OfShapesSubparts(s_Mesh);

            default:
                return null;
        }
    }

    private static void Check(string p_Whose, Vector4 p_Offset, IReadOnlyList<MoppInstruction> p_Code, List<MoppPrimitive> p_Primitives, bool p_Faces, List<string> p_Misses)
    {
        var s_Query = new MoppQuery(p_Code);
        foreach (var s_Primitive in p_Primitives)
        {
            var s_Box = MoppBuilder.ToBox(s_Primitive, new Vector3(p_Offset.X, p_Offset.Y, p_Offset.Z), p_Offset.W);
            foreach (var s_Part in p_Faces ? Faces(s_Box).Prepend(s_Box) : [s_Box])
            {
                if (s_Query.Query(s_Part).Contains(s_Primitive.Key))
                    continue;

                p_Misses.Add($"{p_Whose} MOPP does not find key 0x{s_Primitive.Key:X} of {p_Primitives.Count}{(s_Part == s_Box ? "" : " from one of its faces")}");
                break;
            }
        }
    }

    /// <summary>The box's six faces, each as thin as the space goes: what something resting on a shape touches of it.</summary>
    private static IEnumerable<MoppBox> Faces(MoppBox p_Box) =>
    [
        p_Box with { MinX = p_Box.MaxX }, p_Box with { MinY = p_Box.MaxY }, p_Box with { MinZ = p_Box.MaxZ },
        p_Box with { MaxX = p_Box.MinX }, p_Box with { MaxY = p_Box.MinY }, p_Box with { MaxZ = p_Box.MinZ },
    ];

    /// <summary>Every MOPP tree the root's shapes reach.</summary>
    private static IEnumerable<HkpMoppBvTreeShape> Trees(HkObject p_Object, HashSet<HkObject>? p_Seen = null)
    {
        p_Seen ??= new HashSet<HkObject>(ReferenceEqualityComparer.Instance);
        if (!p_Seen.Add(p_Object))
            yield break;

        IEnumerable<HkObject?> s_Children = p_Object switch
        {
            HkRootLevelContainer s_Root => s_Root.NamedVariants.Select(p_V => p_V.Variant),
            HavokPhysicsContainer s_Container => s_Container.Shapes,
            HkpMoppBvTreeShape s_Tree => [s_Tree.Child],
            HkpListShape s_List => s_List.Children.Select(p_C => p_C.Shape),
            HkpConvexWrapperShape s_Wrapper => [s_Wrapper.Child],
            _ => [],
        };

        if (p_Object is HkpMoppBvTreeShape s_Found)
            yield return s_Found;

        foreach (var s_Child in s_Children)
            if (s_Child != null)
                foreach (var s_Tree in Trees(s_Child, p_Seen))
                    yield return s_Tree;
    }
}
