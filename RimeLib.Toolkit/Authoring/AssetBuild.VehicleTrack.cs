using System.Numerics;
using RimeLib.Animation.Authoring;
using RimeLib.Content.Mounting;
using RimeLib.Mesh.Authoring;
using RimeLib.Mesh.Sets;
using RimeLib.Shader.Authoring;

namespace RimeLib.Toolkit.Authoring;

/// <summary>
/// A wheel that presses a track down. Joint is its joint in the skeleton of the track, Place where it rests in the space of
/// the track, and Rest the height of the joint. The game moves the joint by how far the wheel is above Rest.
/// </summary>
public sealed record VehicleTrackWheel(int Joint, float[] Place, float Rest);

/// <summary>The skeleton of a track of the stock vehicle: how many joints it has, and the wheels that move some of them.</summary>
public sealed record VehicleTrack(int Joints, VehicleTrackWheel[] Wheels);

public static partial class AssetBuild
{
    /// <summary>
    /// Builds the mesh and the materials of one track. The game moves the links with the wheels, and tells the material how
    /// far the track has run.
    /// </summary>
    static BuildReport TrackModel(AssetDocument p_Document, VehicleModelRequest p_Vehicle, IEngineMounter p_Mounter, IAssetPartitions p_Partitions, string p_Output)
    {
        if (p_Vehicle.Parts is not [{ IsKept: false }] || p_Vehicle.Track is not { Wheels: { Length: > 0 } s_Wheels } s_Track ||
            s_Wheels.Any(p_W => p_W.Place is not { Length: 3 } || p_W.Joint < 0 || p_W.Joint >= s_Track.Joints))
            throw new BuildException(BuildError.InvalidInput, "Give a track one part, and its wheels with a place of 3 values and a joint of the skeleton.", Field: "vehicle.track");

        var s_Hull = Enumerable.Range(0, s_Track.Joints).FirstOrDefault(i => s_Wheels.All(p_W => p_W.Joint != i), -1);
        if (s_Hull < 0)
            throw new BuildException(BuildError.Unsupported, "A wheel moves every joint of this track, so nothing holds its upper side.", Field: "vehicle.track");

        // One object can have the tracks of both sides, for example with a Mirror modifier.
        var s_Side = MathF.Sign(p_Vehicle.Parts[0].Origin[0]);
        var s_Asset = VehicleAsset(p_Document with { Parts = p_Document.Parts.Select(p_P => OnSide(p_P, s_Side)).ToArray() }, p_Vehicle);
        if (s_Asset.Parts[0].Indices.Length == 0)
            throw new BuildException(BuildError.InvalidInput, "The objects of this track have nothing on its side of the vehicle.", Field: "vehicle.parts");

        var (s_Axis, s_Turns) = RunOf(s_Asset);
        s_Asset = s_Asset with { Parts = [OnWheels(s_Asset.Parts[0], s_Wheels, s_Hull)], RunningAxis = s_Axis };

        var s_Target = RequireMountedTarget(s_Asset, p_Mounter, p_Partitions);
        var s_Base = p_Partitions.VehicleBase(p_Mounter, s_Target, p_Vehicle.Base);
        s_Asset = s_Asset with { Beside = Beside(s_Base.Bundles, s_Target) };

        var s_Joints = Enumerable.Range(0, s_Track.Joints).ToArray();
        var s_Input = new MeshInput(s_Asset.MeshName, s_Asset.Parts, s_Asset.Materials.Select(p_M => p_M.Name).ToArray(), MeshKind.Skinned,
            new JointMap(s_Joints.Select(i => $"joint{i}").ToArray(), s_Joints, s_Hull, s_Hull));
        var s_MeshTask = Task.Run(() => Mesh(s_Input, p_Mounter.GetEngineType()));
        var s_Materials = Materials(s_Asset, p_Mounter, s_Target, p_Partitions, s_MeshTask);
        var s_Mesh = s_MeshTask.GetAwaiter().GetResult();
        var (s_Partition, s_Reference) = p_Partitions.Mesh(s_Asset, s_Mesh.Summary, s_Materials.Bindings, s_Base.LodGroup);

        var s_Report = new BuildReport("build_vehicle_model", s_Asset.Id, s_Asset.Name, s_Target)
        {
            VehicleModel = new VehicleModelSummary(AssetIds.Bundle(s_Asset), s_Reference, null, null, s_Mesh.Summary.Parts, s_Turns)
        };
        Write(s_Report, s_Asset, p_Mounter, p_Partitions, s_Mesh, s_Materials, s_Base.LodGroup, [], [s_Partition], p_Output);
        return s_Report;
    }

    /// <summary>The triangles of an object that are on the side of a track, below zero for the right one.</summary>
    static MeshPart OnSide(MeshPart p_Part, int p_Side)
    {
        int[] Corners(int p_Triangle) => p_Part.Indices[(p_Triangle * 3)..(p_Triangle * 3 + 3)];

        var s_Triangles = Enumerable.Range(0, p_Part.Slots.Length).Where(i => Corners(i).Sum(p_V => p_Part.Positions[p_V * 3]) * p_Side >= 0).ToArray();
        if (s_Triangles.Length == p_Part.Slots.Length)
            return p_Part;

        var s_Used = s_Triangles.SelectMany(Corners).Distinct().ToArray();
        var s_New = s_Used.Index().ToDictionary(p_U => p_U.Item, p_U => p_U.Index);
        float[] Kept(float[] p_Values, int p_Size) => s_Used.SelectMany(i => p_Values[(i * p_Size)..((i + 1) * p_Size)]).ToArray();

        return new MeshPart(p_Part.Id, Kept(p_Part.Positions, 3), Kept(p_Part.Normals, 3), Kept(p_Part.Uv, 2),
            s_Triangles.SelectMany(Corners).Select(i => s_New[i]).ToArray(),
            s_Triangles.Select(i => p_Part.Slots[i]).ToArray()) { Name = p_Part.Name };
    }

    /// <summary>
    /// The part with the weights of its wheels. What is below the middle of the wheels follows the two wheels beside it, and
    /// the rest stays on the hull.
    /// </summary>
    static MeshPart OnWheels(MeshPart p_Part, VehicleTrackWheel[] p_Wheels, int p_Hull)
    {
        var s_Wheels = p_Wheels.OrderBy(p_W => p_W.Place[2]).ToArray();
        var s_Positions = p_Part.Positions.ToArray();
        var s_Joints = new int[s_Positions.Length / 3 * 4];
        var s_Weights = new float[s_Joints.Length];
        var s_Ground = Enumerable.Range(0, s_Positions.Length / 3).Min(i => s_Positions[i * 3 + 1]);

        for (var i = 0; i < s_Positions.Length / 3; i++)
        {
            var (s_Y, s_Z) = (p_Part.Positions[i * 3 + 1], p_Part.Positions[i * 3 + 2]);
            var s_Next = Array.FindIndex(s_Wheels, p_W => p_W.Place[2] >= s_Z);
            var (s_Front, s_Back) = s_Next < 0 ? (s_Wheels[^1], s_Wheels[^1]) : (s_Wheels[s_Next], s_Wheels[System.Math.Max(s_Next - 1, 0)]);
            var s_Gap = s_Front.Place[2] - s_Back.Place[2];
            var s_Share = s_Gap > 0 ? (s_Z - s_Back.Place[2]) / s_Gap : 1;
            var s_Middle = float.Lerp(s_Back.Place[1], s_Front.Place[1], s_Share);

            // From the middle of the wheel down to half of its height above the ground the weight goes from none to all.
            var s_Low = float.Clamp(2 * (s_Middle - s_Y) / System.Math.Max(s_Middle - s_Ground, 0.01f), 0, 1);
            (s_Joints[i * 4], s_Weights[i * 4]) = (p_Hull, 1 - s_Low);
            (s_Joints[i * 4 + 1], s_Weights[i * 4 + 1]) = (s_Back.Joint, s_Low * (1 - s_Share));
            (s_Joints[i * 4 + 2], s_Weights[i * 4 + 2]) = (s_Front.Joint, s_Low * s_Share);

            // The game moves a joint also when the wheel only rests at another height than the joint.
            s_Positions[i * 3 + 1] -= s_Low * ((1 - s_Share) * (s_Back.Place[1] - s_Back.Rest) + s_Share * (s_Front.Place[1] - s_Front.Rest));
        }

        return p_Part with { Positions = s_Positions, Joints = s_Joints, Weights = s_Weights };
    }

    /// <summary>
    /// The axis of the texture that goes along a track, and how many times its picture passes for each metre that the vehicle
    /// drives forward. It is below zero when the coordinates run against the links.
    /// </summary>
    static (TextureAxis Axis, float Turns) RunOf(AssetDocument p_Asset)
    {
        var s_Part = p_Asset.Parts[0];
        Vector3 Position(int p_Vertex) => new(s_Part.Positions.AsSpan(p_Vertex * 3, 3));
        Vector2 Coordinate(int p_Vertex) => new(s_Part.Uv.AsSpan(p_Vertex * 2, 2));

        var s_Points = Enumerable.Range(0, s_Part.Positions.Length / 3).Select(Position).ToList();
        var (s_Min, s_Max) = (s_Points.Aggregate(Vector3.Min), s_Points.Aggregate(Vector3.Max));
        var s_Center = (s_Min + s_Max) / 2;
        // Parts of one color often have coordinates that mean nothing.
        bool HasTexture(int p_Slot) => p_Asset.Materials[p_Slot].Texture != null;
        var s_HasTexture = s_Part.Slots.Distinct().Any(HasTexture);
        var s_Along = Vector2.Zero;
        var s_Length = 0f;
        for (var i = 0; i < s_Part.Slots.Length; i++)
        {
            if (s_HasTexture && !HasTexture(s_Part.Slots[i]))
                continue;

            var (s_A, s_B, s_C) = (s_Part.Indices[i * 3], s_Part.Indices[i * 3 + 1], s_Part.Indices[i * 3 + 2]);
            var (s_ToB, s_ToC) = (Position(s_B) - Position(s_A), Position(s_C) - Position(s_A));
            var s_Normal = Vector3.Cross(s_ToB, s_ToC);
            var s_Area = s_Normal.LengthSquared();

            // The links go forward above the middle, down at the front and back at the bottom.
            var s_From = (Position(s_A) + Position(s_B) + Position(s_C)) / 3 - s_Center;
            var s_Way = new Vector3(0, -s_From.Z, s_From.Y);
            if (s_Area < 1e-12f || s_Way.LengthSquared() < 1e-6f)
                continue;

            s_Way = Vector3.Normalize(s_Way);
            var s_Flat = s_Way - s_Normal * (Vector3.Dot(s_Way, s_Normal) / s_Area);
            var s_Weight = s_Flat.Length() * MathF.Sqrt(s_Area);
            if (s_Weight < 1e-6f)
                continue;

            s_Way = Vector3.Normalize(s_Flat);
            s_Along += s_Weight * (Vector3.Dot(Vector3.Cross(s_ToC, s_Normal), s_Way) * (Coordinate(s_B) - Coordinate(s_A)) +
                Vector3.Dot(Vector3.Cross(s_Normal, s_ToB), s_Way) * (Coordinate(s_C) - Coordinate(s_A))) / s_Area;
            s_Length += s_Weight;
        }

        if (s_Length > 0)
            s_Along /= -s_Length;
        var s_Run = MathF.Abs(s_Along.X) > MathF.Abs(s_Along.Y) ? (Axis: TextureAxis.U, Turns: s_Along.X) : (Axis: TextureAxis.V, Turns: s_Along.Y);

        // A picture that would go around less than half a time comes from coordinates that mean nothing, so it does not run.
        var s_Around = 2 * (s_Max.Z - s_Min.Z + s_Max.Y - s_Min.Y);
        return MathF.Abs(s_Run.Turns) * s_Around < 0.5f ? (s_Run.Axis, 0) : s_Run;
    }
}
