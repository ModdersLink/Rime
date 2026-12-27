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

    private static HavokPhysicsData Read(byte[] p_Resource) => new(new RimeReader(new MemoryStream(p_Resource)));

    private static byte[] Bytes(HavokPhysicsData p_Physics) =>
        p_Physics.Serialize(out var s_Data) ? s_Data : throw new InvalidDataException("The physics resource could not be written.");

    public byte[] Rewrite(byte[] p_Resource)
    {
        var s_Physics = Read(p_Resource);
        s_Physics.HavokInstance32 = HkPackfile.Write(HkPackfile.Read(s_Physics.HavokInstance32), 4);
        s_Physics.HavokInstance64 = HkPackfile.Write(HkPackfile.Read(s_Physics.HavokInstance64), 8);

        return Bytes(s_Physics);
    }

    public byte[] Rewrite(byte[] p_Resource, IReadOnlyList<hkpCollisionShape> p_Shapes, hkpHinge? p_Hinge = null, bool p_PartList = false) =>
        HkPackfile.Rewrite(p_Resource, p_PartList
            ? HkPhysicsBuilder.BuildPartList(p_Shapes, (int)Read(p_Resource).PartCount)
            : HkPhysicsBuilder.Build(p_Shapes, p_Hinge));

    public byte[] WithoutParts(byte[] p_Resource, IReadOnlyList<(int First, int Count)> p_Parts)
    {
        var s_Physics = Read(p_Resource);
        s_Physics.RemoveParts(p_Parts);
        return Bytes(s_Physics);
    }

    public byte[] WithScale(byte[] p_Resource, float p_Scale)
    {
        var s_Physics = Read(p_Resource);
        s_Physics.Scale = p_Scale;
        return Bytes(s_Physics);
    }

    public byte[] Write(IReadOnlyList<hkpCollisionShape> p_Shapes, IReadOnlyList<(Vector3 Min, Vector3 Max)> p_Bounds, IReadOnlyList<uint> p_Materials)
    {
        var s_Physics = HavokPhysicsData.CreateStatic(HkPhysicsBuilder.Build(p_Shapes),
            p_Bounds.Select(p_B => new HavokAabb(new Vector4(p_B.Min, 0), new Vector4(p_B.Max, 0))).ToList(), p_Materials);
        return Bytes(s_Physics);
    }

    public byte[] WriteVehicle(byte[] p_Base, IReadOnlyList<hkpCollisionShape> p_Body, IReadOnlyList<hkpVehiclePart> p_Parts)
    {
        // The entity's rigid bodies take the two by their order, and BF3's vehicles have either first. Only the parts have triangles.
        var s_PartsFirst = Leaves(p_Base).Any(p_L => p_L is { Root: 0, Kind: "mesh" });
        var s_Physics = HavokPhysicsData.CreateParts(HkPhysicsBuilder.BuildVehicle(p_Body, p_Parts.Select(p_P => p_P.Shape).ToList(), s_PartsFirst),
            p_Parts.Select(p_P => new Vector4(p_P.Place, 0)).ToList(), p_Parts.Select(p_P => new HavokAabb(new Vector4(p_P.Min, 0), new Vector4(p_P.Max, 0))).ToList(),
            p_Parts.Select(p_P => p_P.Material), Read(p_Base));
        return Bytes(s_Physics);
    }

    public IReadOnlyList<Vector3> PartPlaces(byte[] p_Resource)
    {
        var s_Physics = Read(p_Resource);

        // A resource of one part can leave the array of places empty.
        return Enumerable.Range(0, (int)s_Physics.PartCount).Select(i => s_Physics.PartTranslations.ElementAtOrDefault(i))
            .Select(p_T => new Vector3(p_T.X, p_T.Y, p_T.Z)).ToList();
    }

    public byte[] Write(IReadOnlyList<hkpCollisionShape> p_Shapes, IReadOnlyList<(Vector3 Min, Vector3 Max, byte Material)> p_Parts, IReadOnlyList<uint> p_Materials)
    {
        if (p_Shapes.FirstOrDefault(p_S => p_S.UserData >= p_Parts.Count || p_S.Material >= p_Materials.Count) is { } s_Wrong)
            throw new InvalidDataException($"A shape of part {s_Wrong.UserData} with material {s_Wrong.Material}, of {p_Parts.Count} parts and {p_Materials.Count} materials.");

        var s_Parts = p_Parts.Select(p_P => (new HavokAabb(new Vector4(p_P.Min, 0), new Vector4(p_P.Max, 0)), p_P.Material)).ToList();
        if (!HavokPhysicsData.CreateParts(HkPhysicsBuilder.Build(p_Shapes), s_Parts, p_Materials).Serialize(out var s_Data))
            throw new InvalidDataException("The physics resource could not be written.");
        return s_Data;
    }

    /// <summary>How far the bounds of BF3's own water reach above and below its surface.</summary>
    private const float c_WaterReach = 0.05f;

    public byte[] WriteWater(Vector3 p_Min, Vector3 p_Max, uint p_Material)
    {
        var (s_Left, s_Right) = (p_Min with { Z = p_Max.Z }, p_Max with { Z = p_Min.Z });
        return WriteWater([p_Min, s_Left, s_Right, s_Right, s_Left, p_Max], p_Material);
    }

    public byte[] WriteWater(IReadOnlyList<Vector3> p_Corners, uint p_Material)
    {
        var s_Vertices = p_Corners.Distinct().ToList();
        var s_Numbers = Enumerable.Range(0, s_Vertices.Count).ToDictionary(i => s_Vertices[i]);
        var s_Surface = new hkpCollisionShape
        {
            Kind = "mesh",
            Vertices = s_Vertices,
            Indices = p_Corners.Select(p_C => s_Numbers[p_C]).ToList(),
        };
        var s_Root = HkPhysicsBuilder.Build([s_Surface]);
        // The engine finds how high the water is with a ray from the top of its bounds to their bottom: flat ones have none.
        var s_Reach = new Vector4(0, c_WaterReach, 0, 0);
        var s_Mesh = (HkpCompressedMeshShape)((HkpMoppBvTreeShape)((HavokPhysicsContainer)s_Root.NamedVariants[0].Variant!).Shapes[0]!).Child!;
        (s_Mesh.BoundsMin, s_Mesh.BoundsMax) = (s_Mesh.BoundsMin - s_Reach, s_Mesh.BoundsMax + s_Reach);
        return Bytes(HavokPhysicsData.CreateWater(s_Root, p_Material));
    }

    public IReadOnlyList<hkpCollisionShape> Leaves(byte[] p_Resource)
    {
        var s_Physics = Read(p_Resource);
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
        var s_Physics = Read(p_Resource);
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
