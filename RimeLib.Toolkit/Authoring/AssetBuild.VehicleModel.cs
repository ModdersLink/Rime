using System.Numerics;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Havok;
using RimeLib.Havok.Authoring;
using RimeLib.Mesh.Authoring;
using RimeLib.Mesh.Sets;

namespace RimeLib.Toolkit.Authoring;

public enum VehicleModelUse
{
    /// <summary>A vehicle or the wreck of one: a mesh with parts that move, and the physics.</summary>
    Vehicle,

    /// <summary>What the people inside see in first person in place of the vehicle. It has the same parts and no physics.</summary>
    Inside,

    /// <summary>One track that runs, for a track component of the vehicle.</summary>
    Track
}

/// <summary>
/// A part of a vehicle under the number that the records of the vehicle give it, and the parts of the document that it
/// draws. Origin is the point of the document that becomes the origin of the part. Place is the left, up, forward and trans
/// of the part in the vehicle, at Origin when null. IsTurned turns the part by a half around its up axis, for a wheel that
/// is also used on the other side. MaterialOf is the part of the base whose physical material a number has that the base
/// does not have. A kept part has no objects. It looks as the part MaterialOf of the base does, and needs a place.
/// </summary>
public sealed record VehiclePartRequest(int Number, string[] Objects, float[] Origin, float[]? Place = null, bool IsTurned = false, int MaterialOf = 0,
    bool IsKept = false);

/// <summary>
/// The model of a vehicle to build from a document. Id names this build, see <see cref="WeaponModelRequest"/>. Base is the
/// partition of the stock vehicle, or of its wreck, that the records come from. The model keeps its part numbers, and does
/// not draw a part that the request does not name. A burnt model has darker materials. HitOnly has the objects that a model
/// of their own draws, so that bullets still hit them. Track is only for the use Track.
/// </summary>
public sealed record VehicleModelRequest(string Id, string Base, VehiclePartRequest[] Parts, VehicleModelUse Use = VehicleModelUse.Vehicle, bool IsBurnt = false,
    string[]? HitOnly = null, VehicleTrack? Track = null);

public static partial class AssetBuild
{
    /// <summary>Half the size of the shape of a part that has no triangles, in metres.</summary>
    const float c_EmptyPart = 0.005f;

    /// <summary>How many parts the shaders of the game move. The largest stock vehicles have as many.</summary>
    const int c_DrawnParts = 60;

    /// <summary>How hot a material is that does not say it.</summary>
    const float c_Heat = 0.5f;

    const float c_BurntBrightness = 0.12f;

    /// <summary>
    /// Builds the mesh, the materials and the physics of a vehicle for its records, without a blueprint. The colliders of
    /// the objects are what the vehicle drives and collides with, and the triangles of its parts what bullets hit.
    /// </summary>
    public static BuildReport VehicleModel(AssetRequest p_Request, IEngineMounter p_Mounter, string p_Output)
    {
        RequireBuildId(p_Request.Vehicle?.Id, "vehicle", "vehicle.id");

        var s_Vehicle = p_Request.Vehicle!;
        if (s_Vehicle.Parts is not { Length: > 0 } || s_Vehicle.Parts.Any(p_P => p_P.Number < 0 || !p_P.IsKept && (p_P.Objects is not { Length: > 0 } ||
                p_P.Origin is not { Length: 3 }) || p_P.Place is not { Length: 12 } && (p_P.IsKept || p_P.Place != null)) || s_Vehicle.Parts.DistinctBy(p_P => p_P.Number).Count() != s_Vehicle.Parts.Length)
            throw new BuildException(BuildError.InvalidInput, "Give each part a number of its own, its objects, an origin of 3 values and a place of 12 values.", Field: "vehicle.parts");

        if (s_Vehicle.Parts.FirstOrDefault(p_P => p_P.Number >= c_DrawnParts) is { } s_TooMany)
            throw new BuildException(BuildError.Unsupported, $"The game cannot draw part {s_TooMany.Number} of this vehicle. It draws the parts 0 to {c_DrawnParts - 1}. " +
                "Remove parts that you do not need, or start from a vehicle with fewer parts.", Field: "vehicle.parts");

        var s_Document = AssetDocument.Load(p_Request);
        s_Document.RejectUnsupported("", "build_vehicle_model");
        var s_Engine = RequireAuthoring(p_Mounter);
        var s_Partitions = EngineInterfaceRegistry.Create<IAssetPartitions>(s_Engine);
        if (s_Vehicle.Use == VehicleModelUse.Track)
            return TrackModel(s_Document, s_Vehicle, p_Mounter, s_Partitions, p_Output);

        var s_KeptParts = s_Vehicle.Parts.Where(p_P => p_P.IsKept).ToList();
        s_Vehicle = s_Vehicle with { Parts = s_Vehicle.Parts.Where(p_P => !p_P.IsKept).ToArray() };
        var s_HitOnly = s_Vehicle.HitOnly ?? [];
        var s_Asset = VehicleAsset(s_Document with
        {
            Parts = s_Document.Parts.Select(p_P => s_HitOnly.Contains(p_P.Id) ? new MeshPart(p_P.Id, [], [], [], [], []) { Name = p_P.Name } : p_P).ToArray()
        }, s_Vehicle);
        if (s_KeptParts.Count == 0 && s_Asset.Parts.All(p_P => p_P.Indices.Length == 0))
            throw new BuildException(BuildError.InvalidInput, "The vehicle draws nothing. Leave an object out of hitOnly.", Field: "vehicle.hitOnly");

        var s_Target = RequireMountedTarget(s_Asset, p_Mounter, s_Partitions);
        var s_Base = s_Partitions.VehicleBase(p_Mounter, s_Target, s_Vehicle.Base);
        s_Asset = s_Asset with { Beside = Beside(s_Base.Bundles, s_Target) };
        var s_Slots = s_Asset.Materials.Select(p_M => p_M.Name).ToArray();
        if (!p_Mounter.TryGetResource(s_Base.Physics, out var s_BaseResource))
            throw new BuildException(BuildError.DependencyMissing, $"The physics {s_Base.Physics} is not in the mounted game.", Field: "vehicle.base");

        var s_Havok = EngineInterfaceRegistry.Create<IHavokObjectModel>(s_Engine);
        var s_BaseData = s_BaseResource.FirstVariant.ReadAll();
        var s_BasePlaces = s_Havok.PartPlaces(s_BaseData);
        var s_Parts = NumberedParts(s_Asset, s_Vehicle, s_KeptParts, s_BasePlaces);
        var s_HitParts = s_HitOnly.Length == 0 ? s_Parts : NumberedParts(VehicleAsset(s_Document, s_Vehicle), s_Vehicle, s_KeptParts, s_BasePlaces);
        var s_Kept = s_KeptParts.Count > 0
            ? s_Partitions.Keep(p_Mounter, s_Vehicle.Base, s_KeptParts.Select(p_P => (p_P.MaterialOf, p_P.Number)).ToList(), s_Slots.Length)
            : null;
        var s_Physics = s_Vehicle.Use == VehicleModelUse.Vehicle
            ? VehiclePhysicsOf(s_Document, s_Asset, s_Vehicle, s_Havok, s_BaseData,
                s_Kept == null ? s_HitParts : WithKept(s_HitParts, s_KeptParts, s_Kept.Subsets))
            : null;
        var s_Input = new MeshInput(s_Asset.MeshName, s_Parts.Meshes, s_Slots) { Kind = MeshKind.Composite, Places = s_Parts.Places, Kept = s_Kept?.Subsets };

        var s_MeshTask = Task.Run(() => Mesh(s_Input, s_Engine));
        var s_Materials = Materials(s_Asset, p_Mounter, s_Target, s_Partitions, s_MeshTask, s_Kept);
        var s_Mesh = s_MeshTask.GetAwaiter().GetResult();
        var (s_Partition, s_Reference) = s_Partitions.Mesh(s_Asset, s_Mesh.Summary, s_Materials.Bindings, s_Base.LodGroup, s_Kept);
        List<PartitionData> s_Outputs = [s_Partition];
        var (s_OtherPartition, s_Other) = s_Physics != null
            ? s_Partitions.Physics(s_Asset, s_Physics.Name)
            : s_Partitions.InsideView(s_Asset);
        s_Outputs.Add(s_OtherPartition);

        var s_Report = new BuildReport("build_vehicle_model", s_Asset.Id, s_Asset.Name, s_Target)
        {
            VehicleModel = new VehicleModelSummary(AssetIds.Bundle(s_Asset), s_Reference, s_Physics != null ? s_Other : null, s_Physics == null ? s_Other : null, s_Mesh.Summary.Parts)
        };
        Write(s_Report, s_Asset, p_Mounter, s_Partitions, s_Mesh, s_Materials, s_Base.LodGroup, s_Physics != null ? [s_Physics] : [], s_Outputs, p_Output);
        return s_Report;
    }

    /// <summary>The document with the parts of the request, for a mesh without a blueprint.</summary>
    static AssetDocument VehicleAsset(AssetDocument p_Document, VehicleModelRequest p_Vehicle) => UsedMaterials(p_Document with
    {
        Id = "vehicle/" + p_Vehicle.Id,
        Name = $"vehiclemodels/{p_Vehicle.Id}/{p_Document.Name.Split('/')[^1]}",
        Parts = p_Vehicle.Parts.Select(p_P => VehiclePart(p_Document, p_P)).ToArray(),
        Materials = p_Document.Materials.Select(p_M => p_M with { Heat = p_M.Heat ?? c_Heat }).ToArray(),
        Bones = [],
        Clips = [],
        Animation = null,
        Connections = [],
        Brightness = p_Vehicle.IsBurnt ? c_BurntBrightness : 1
    });

    /// <summary>The bundles of a level that have the stock vehicle, when only game modes have it.</summary>
    static IReadOnlyList<string> Beside(IReadOnlyList<string> p_Bundles, AssetTarget p_Target) =>
        p_Bundles.Contains(p_Target.Bundles[0], StringComparer.OrdinalIgnoreCase) ? [] : p_Bundles;

    /// <summary>The objects of a part as one part in its space.</summary>
    static MeshPart VehiclePart(AssetDocument p_Document, VehiclePartRequest p_Part)
    {
        var s_Move = IntoPart(p_Part);
        var s_Objects = p_Part.Objects.Select(p_Id => p_Document.Parts.FirstOrDefault(p_P => p_P.Id == p_Id) ??
            throw new BuildException(BuildError.InvalidInput, $"The document has no object {p_Id}.", Field: "vehicle.parts")).ToList();
        List<int> s_Indices = [];
        var s_Vertices = 0;
        foreach (var s_Object in s_Objects)
        {
            s_Indices.AddRange(s_Object.Indices.Select(p_I => p_I + s_Vertices));
            s_Vertices += s_Object.Positions.Length / 3;
        }

        return new MeshPart(s_Objects[0].Id,
            s_Objects.SelectMany(p_O => Moved(p_O.Positions, p_V => Vector3.Transform(p_V, s_Move))).ToArray(),
            s_Objects.SelectMany(p_O => Moved(p_O.Normals, p_V => Vector3.TransformNormal(p_V, s_Move))).ToArray(),
            s_Objects.SelectMany(p_O => p_O.Uv).ToArray(), s_Indices.ToArray(), s_Objects.SelectMany(p_O => p_O.Slots).ToArray()) { Name = s_Objects[0].Name };
    }

    static IEnumerable<float> Moved(float[] p_Values, Func<Vector3, Vector3> p_Move)
    {
        for (var i = 0; i < p_Values.Length; i += 3)
        {
            var s_Value = p_Move(new Vector3(p_Values.AsSpan(i, 3)));
            yield return s_Value.X;
            yield return s_Value.Y;
            yield return s_Value.Z;
        }
    }

    static Matrix4x4 PlaceOf(VehiclePartRequest p_Part) => p_Part.Place is { } s_Place
        ? new Matrix4x4(s_Place[0], s_Place[1], s_Place[2], 0, s_Place[3], s_Place[4], s_Place[5], 0, s_Place[6], s_Place[7], s_Place[8], 0, s_Place[9], s_Place[10], s_Place[11], 1)
        : Matrix4x4.CreateTranslation(new Vector3(p_Part.Origin));

    /// <summary>From the document into the space of a part. The author's objects are turned as the vehicle is, and a part can stand turned in it.</summary>
    static Matrix4x4 IntoPart(VehiclePartRequest p_Part)
    {
        if (!Matrix4x4.Invert(PlaceOf(p_Part) with { Translation = Vector3.Zero }, out var s_Turn))
            throw new BuildException(BuildError.InvalidInput, $"The place of part {p_Part.Number} has no volume.", Field: "vehicle.parts");

        return Matrix4x4.CreateTranslation(-new Vector3(p_Part.Origin)) * (p_Part.IsTurned ? Matrix4x4.CreateScale(-1, 1, -1) : Matrix4x4.Identity) * s_Turn;
    }

    /// <summary>The asset without the materials that none of its parts has.</summary>
    static AssetDocument UsedMaterials(AssetDocument p_Asset)
    {
        var s_Used = p_Asset.Parts.SelectMany(p_P => p_P.Slots).Distinct().Order().ToList();
        return p_Asset with
        {
            Materials = s_Used.Select(i => p_Asset.Materials[i]).ToArray(),
            Parts = p_Asset.Parts.Select(p_P => p_P with { Slots = p_P.Slots.Select(p_Slot => s_Used.IndexOf(p_Slot)).ToArray() }).ToArray()
        };
    }

    /// <summary>What the parts draw, where they stand, and the part of the base whose physical material each has.</summary>
    sealed record VehicleParts(IReadOnlyList<MeshPart> Meshes, IReadOnlyList<Matrix4x4> Places, IReadOnlyList<int> Materials);

    /// <summary>All parts of the vehicle in the order of their numbers. A number without objects is an empty part.</summary>
    static VehicleParts NumberedParts(AssetDocument p_Asset, VehicleModelRequest p_Vehicle, IReadOnlyList<VehiclePartRequest> p_Kept,
        IReadOnlyList<Vector3> p_BasePlaces)
    {
        var s_Requests = p_Vehicle.Parts.Concat(p_Kept).ToList();
        var s_Count = System.Math.Max(p_BasePlaces.Count, s_Requests.Max(p_P => p_P.Number) + 1);
        var s_Places = Enumerable.Range(0, s_Count).Select(i => Matrix4x4.CreateTranslation(p_BasePlaces.ElementAtOrDefault(i))).ToArray();
        var s_Meshes = Enumerable.Range(0, s_Count).Select(i => new MeshPart("empty/" + i, [], [], [], [], [])).ToArray();
        var s_Materials = Enumerable.Range(0, s_Count).Select(i => i < p_BasePlaces.Count ? i : 0).ToArray();
        for (var i = 0; i < p_Vehicle.Parts.Length; i++)
            s_Meshes[p_Vehicle.Parts[i].Number] = p_Asset.Parts[i];

        foreach (var s_Part in s_Requests)
        {
            s_Places[s_Part.Number] = PlaceOf(s_Part);
            if (s_Part.Number >= p_BasePlaces.Count)
                s_Materials[s_Part.Number] = s_Part.MaterialOf >= 0 && s_Part.MaterialOf < p_BasePlaces.Count
                    ? s_Part.MaterialOf
                    : throw new BuildException(BuildError.InvalidInput, $"Part {s_Part.Number} takes its physical material from part {s_Part.MaterialOf}, which {p_Vehicle.Base} does not have.", Field: "vehicle.parts");
        }

        return new VehicleParts(s_Meshes, s_Places, s_Materials);
    }

    /// <summary>The parts with the triangles of the kept ones, which bullets hit too.</summary>
    static VehicleParts WithKept(VehicleParts p_Parts, IReadOnlyList<VehiclePartRequest> p_Requests, IReadOnlyList<KeptSubset> p_Kept)
    {
        var s_Meshes = p_Parts.Meshes.ToArray();
        foreach (var s_Part in p_Requests)
        {
            var (s_Positions, s_Indices) = KeptSubset.Triangles(p_Kept, s_Part.Number);
            s_Meshes[s_Part.Number] = new MeshPart("kept/" + s_Part.Number, s_Positions, [], [], s_Indices, []);
        }

        return p_Parts with { Meshes = s_Meshes };
    }

    static ResourceData VehiclePhysicsOf(AssetDocument p_Document, AssetDocument p_Asset, VehicleModelRequest p_Vehicle, IHavokObjectModel p_Havok,
        byte[] p_Base, VehicleParts p_Parts)
    {
        List<hkpCollisionShape> s_Body = [];
        foreach (var s_Part in p_Vehicle.Parts)
        {
            var s_Move = IntoPart(s_Part) * p_Parts.Places[s_Part.Number];
            var s_Placement = new hkpPlacement(new Vector3(s_Move.M11, s_Move.M12, s_Move.M13), new Vector3(s_Move.M21, s_Move.M22, s_Move.M23),
                new Vector3(s_Move.M31, s_Move.M32, s_Move.M33), s_Move.Translation);
            foreach (var s_Collider in p_Document.Colliders.Where(p_C => p_C.Kind != "mesh" && s_Part.Objects.Contains(p_C.Part)))
            {
                var s_Shape = Shape(s_Collider);
                s_Shape.UserData = (uint)s_Part.Number;
                s_Shape.Placement = s_Placement.Compose(s_Shape.Placement);
                s_Body.Add(s_Shape);
            }
        }

        if (s_Body.Count == 0)
            throw new BuildException(BuildError.InvalidInput, "The vehicle has no collision that it can drive with. Add a box, a hull or another solid shape to its body.", Field: "colliders");

        var s_Hit = p_Parts.Meshes.Select((p_P, i) => VehicleHitPart(p_P, p_Parts.Places[i].Translation, i, p_Parts.Materials[i])).ToList();
        byte[] s_Data;
        try
        {
            s_Data = p_Havok.WriteVehicle(p_Base, s_Body, s_Hit);
        }
        catch (InvalidDataException s_Error)
        {
            throw new BuildException(BuildError.InvalidInput, s_Error.Message, Field: "colliders");
        }

        CheckCollision(p_Havok, s_Data, [..s_Body, ..s_Hit.Select(p_P => p_P.Shape)]);
        return new ResourceData(p_Havok.ResourceName(p_Asset.Name), ResourceType.HavokPhysicsData, s_Data, p_Havok.Meta(s_Data));
    }

    /// <summary>A part with its triangles as what bullets hit.</summary>
    static hkpVehiclePart VehicleHitPart(MeshPart p_Part, Vector3 p_Place, int p_Number, int p_Material)
    {
        if (p_Part.Indices.Length == 0)
            return new hkpVehiclePart(p_Place, Vector3.Zero, Vector3.Zero,
                new hkpCollisionShape { Kind = "box", HalfExtents = new Vector3(c_EmptyPart), UserData = (uint)p_Number }, p_Material);

        var s_Points = Enumerable.Range(0, p_Part.Positions.Length / 3).Select(i => new Vector3(p_Part.Positions.AsSpan(i * 3, 3))).ToList();
        var s_Min = s_Points.Aggregate(Vector3.Min);
        var s_Max = s_Points.Aggregate(Vector3.Max);
        var s_Triangles = Shape(new Collider(p_Part.Label, [s_Min.X, s_Min.Y, s_Min.Z], [s_Max.X, s_Max.Y, s_Max.Z], "mesh",
            Vertices: p_Part.Positions, Indices: p_Part.Indices));
        s_Triangles.UserData = (uint)p_Number;
        return new hkpVehiclePart(p_Place, s_Min, s_Max, s_Triangles, p_Material);
    }

    static hkpCollisionShape Shape(Collider p_Collider)
    {
        try
        {
            return Collider.Shape(p_Collider);
        }
        catch (InvalidDataException s_Error)
        {
            throw new BuildException(BuildError.InvalidInput, s_Error.Message, Field: "colliders");
        }
    }
}
