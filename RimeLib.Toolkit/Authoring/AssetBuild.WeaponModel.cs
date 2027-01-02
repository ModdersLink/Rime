using System.Numerics;
using RimeLib.Animation.Authoring;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Mesh.Authoring;

namespace RimeLib.Toolkit.Authoring;

public enum WeaponModelUse
{
    /// <summary>The weapon in a soldier's hands, moved by the joints of the weapon skeleton.</summary>
    Held,

    /// <summary>A rigid projectile.</summary>
    Projectile,

    /// <summary>A part that a weapon can carry. It is rigid with a place on the weapon, or skinned when a joint below Wep_Root moves it.</summary>
    Attachment,

    /// <summary>
    /// The picture in a sight. It is rigid and see-through and glows in the color of its material. The brightness of the
    /// material's texture is how solid it is.
    /// </summary>
    Reticle
}

/// <summary>
/// The model of a weapon to build from a document. Id names this build and its game paths. A level keeps the builds it
/// loaded, so every build needs an id of its own. Scope is for a reticle: the game's aiming model that it is for. The build
/// then also has that model without its own reticle.
/// </summary>
public sealed record WeaponModelRequest(string Id, WeaponModelUse Use, ScopeRequest? Scope = null);

/// <summary>
/// The aiming model in a partition, and the surfaces that draw its reticle. Marks shows nothing else, and Opacity has the names of
/// its parameters for how solid the marks are. Edge also shows the dark edge of the lens, from the vertex colors.
/// </summary>
public sealed record ScopeRequest(Guid Partition, string Marks, string[] Opacity, string Edge);

public static partial class AssetBuild
{
    /// <summary>
    /// Builds the mesh and the materials of an asset for the records of a weapon or a projectile, without a blueprint.
    /// The colliders, support connections and animation of the document are not used.
    /// </summary>
    public static BuildReport WeaponModel(AssetRequest p_Request, IEngineMounter p_Mounter, string p_Output)
    {
        RequireBuildId(p_Request.Model?.Id, "model", "model.id");

        var s_Model = p_Request.Model!;
        if (s_Model.Scope != null && s_Model.Use != WeaponModelUse.Reticle)
            throw new BuildException(BuildError.InvalidInput, "Only a reticle can have a scope.", Field: "model.scope");

        var s_Document = AssetDocument.Load(p_Request);
        s_Document.RejectUnsupported("", "build_weapon_model");
        var s_Engine = RequireAuthoring(p_Mounter);
        var s_Partitions = EngineInterfaceRegistry.Create<IAssetPartitions>(s_Engine);

        var s_IsAttachment = s_Model.Use == WeaponModelUse.Attachment;
        var s_Skeleton = s_IsAttachment || s_Model.Use == WeaponModelUse.Held ? s_Partitions.WeaponSkeleton(p_Mounter) : new WeaponSkeleton([], -1);
        var s_Place = s_IsAttachment ? PlaceOnRoot(s_Document, s_Skeleton) : null;
        var s_Held = s_Model.Use == WeaponModelUse.Held || s_IsAttachment && s_Place is null;
        var s_Asset = s_Document with
        {
            Id = "weapon/" + s_Model.Id,
            Name = $"weaponmodels/{s_Model.Id}/{s_Document.Name.Split('/')[^1]}",
            Parts = s_Held && s_Document.Bones.Length > 0
                ? Rebind(s_Document, s_Skeleton.Joints)
                : s_Document.Parts.Select(p_P => p_P with { Joints = null, Weights = null }).ToArray(),
            Bones = s_Held ? s_Skeleton.Joints.ToArray() : [],
            Clips = [],
            Animation = null,
            Colliders = [],
            Connections = [],
            IsReticle = s_Model.Use == WeaponModelUse.Reticle
        };

        var s_Names = s_Skeleton.Joints.Select(p_J => p_J.Name).ToArray();
        var s_Joints = s_Held ? new JointMap(s_Names, Enumerable.Range(0, s_Names.Length).ToArray(), s_Skeleton.Root, s_Skeleton.Root) : null;

        var s_Target = RequireMountedTarget(s_Asset, p_Mounter, s_Partitions);
        var s_Scope = s_Model.Scope != null ? s_Partitions.ScopeWithoutReticle(p_Mounter, s_Asset, s_Model.Scope) : null;
        var s_MeshTask = Task.Run(() => Mesh(MeshInput(s_Asset, s_Joints), s_Engine));
        var s_Materials = Materials(s_Asset, p_Mounter, s_Target, s_Partitions, s_MeshTask, p_Edge: s_Scope?.Edge);
        if (s_Scope != null)
            s_Materials = s_Materials with { Partitions = [..s_Materials.Partitions, ..s_Scope.Partitions], Kept = s_Scope.Dependencies };

        var s_Mesh = s_MeshTask.GetAwaiter().GetResult();
        var s_LodGroup = s_Partitions.LodGroup(p_Mounter, s_Target, s_Asset.LodGroup);
        var (s_Partition, s_Reference) = s_Partitions.Mesh(s_Asset, s_Mesh.Summary, s_Materials.Bindings, s_LodGroup);

        var s_Report = new BuildReport("build_weapon_model", s_Asset.Id, s_Asset.Name, s_Target)
        {
            WeaponModel = new WeaponModelSummary(AssetIds.Bundle(s_Asset), s_Reference, s_Held ? UsedJoints(s_Asset.Parts, s_Names, s_Skeleton.Root) : [], s_Place, s_Scope?.Mesh)
        };
        Write(s_Report, s_Asset, p_Mounter, s_Partitions, s_Mesh, s_Materials, s_LodGroup, [], [s_Partition], p_Output);
        return s_Report;
    }

    /// <summary>
    /// Moves the parts from the pose of the document's bones to the pose of the weapon skeleton. The joints are matched by
    /// name, and the parts then use the joints of the weapon skeleton.
    /// </summary>
    static MeshPart[] Rebind(AssetDocument p_Asset, IReadOnlyList<Joint> p_Skeleton)
    {
        var s_Joints = p_Skeleton.ToList();
        var s_Native = new int[p_Asset.Bones.Length];
        var s_Moves = new Matrix4x4[p_Asset.Bones.Length];
        for (var i = 0; i < p_Asset.Bones.Length; i++)
        {
            var s_Bone = p_Asset.Bones[i];
            s_Native[i] = s_Joints.FindIndex(p_J => string.Equals(p_J.Name, s_Bone.Name, StringComparison.OrdinalIgnoreCase));
            if (s_Native[i] < 0)
                continue;

            if (!Matrix4x4.Invert(Pose(s_Bone), out var s_Inverse))
                throw new BuildException(BuildError.InvalidInput, $"Bone {s_Bone.Name} has a rest pose without volume.", Field: $"bones/{i}/bind");

            s_Moves[i] = s_Inverse * Pose(s_Joints[s_Native[i]]);
        }

        return p_Asset.Parts.Select(p_Part => Rebind(p_Part, p_Asset.Bones, s_Native, s_Moves)).ToArray();
    }

    static MeshPart Rebind(MeshPart p_Part, IReadOnlyList<Joint> p_Bones, int[] p_Native, Matrix4x4[] p_Moves)
    {
        if (p_Part.Joints is null || p_Part.Weights is null)
            return p_Part;

        var s_Vertices = p_Part.Positions.Length / 3;
        if (p_Part.Joints.Length != s_Vertices * 4 || p_Part.Weights.Length != s_Vertices * 4 || p_Part.Normals.Length != s_Vertices * 3 ||
            p_Part.Joints.Any(p_J => p_J < 0 || p_J >= p_Bones.Count))
            throw new BuildException(BuildError.InvalidInput, $"Invalid skin data on {p_Part.Label}.", Field: "parts");

        var s_Positions = new float[p_Part.Positions.Length];
        var s_Normals = new float[p_Part.Normals.Length];
        var s_Joints = new int[p_Part.Joints.Length];
        for (var v = 0; v < s_Vertices; v++)
        {
            var s_Total = p_Part.Weights.AsSpan(v * 4, 4).ToArray().Sum();
            if (!(s_Total > 0))
                throw new BuildException(BuildError.InvalidInput, $"Vertex {v} of {p_Part.Label} has no weights.", Field: "parts");

            var s_Move = new Matrix4x4();
            for (var i = v * 4; i < v * 4 + 4; i++)
            {
                if (p_Part.Weights[i] <= 0)
                    continue;

                var s_Bone = p_Part.Joints[i];
                if (p_Native[s_Bone] < 0)
                    throw new BuildException(BuildError.InvalidInput,
                        $"{p_Part.Label} follows the bone {p_Bones[s_Bone].Name}, which the game's weapon skeleton does not have. Use Attach Selection to Joint, or remove these weights.", Field: "bones");

                s_Joints[i] = p_Native[s_Bone];
                s_Move += p_Moves[s_Bone] * (p_Part.Weights[i] / s_Total);
            }

            var s_Position = Vector3.Transform(new Vector3(p_Part.Positions.AsSpan(v * 3, 3)), s_Move);
            var s_Normal = Vector3.TransformNormal(new Vector3(p_Part.Normals.AsSpan(v * 3, 3)), s_Move);
            s_Position.CopyTo(s_Positions, v * 3);
            s_Normal.CopyTo(s_Normals, v * 3);
        }

        return p_Part with { Positions = s_Positions, Normals = s_Normals, Joints = s_Joints };
    }

    /// <summary>
    /// Where the origin of an attachment is, relative to the root joint of the weapon: left, up, forward and trans. Null when
    /// another joint moves a part of it.
    /// </summary>
    static float[]? PlaceOnRoot(AssetDocument p_Asset, WeaponSkeleton p_Skeleton)
    {
        var s_RootName = p_Skeleton.Joints[p_Skeleton.Root].Name;
        var s_Root = Array.FindIndex(p_Asset.Bones, p_Bone => string.Equals(p_Bone.Name, s_RootName, StringComparison.OrdinalIgnoreCase));
        if (s_Root < 0)
            throw new BuildException(BuildError.InvalidInput, $"An attachment needs the joint {s_RootName}.", Field: "bones");

        var s_Names = p_Asset.Bones.Select(p_Bone => p_Bone.Name).ToArray();
        if (UsedJoints(p_Asset.Parts, s_Names, s_Root).Any(p_Name => p_Name != s_Names[s_Root]))
            return null;

        if (!Matrix4x4.Invert(Pose(p_Asset.Bones[s_Root]), out var s_Place))
            throw new BuildException(BuildError.InvalidInput, $"Bone {s_RootName} has a rest pose without volume.", Field: $"bones/{s_Root}/bind");

        return
        [
            s_Place.M11, s_Place.M12, s_Place.M13, s_Place.M21, s_Place.M22, s_Place.M23,
            s_Place.M31, s_Place.M32, s_Place.M33, s_Place.M41, s_Place.M42, s_Place.M43
        ];
    }

    static string[] UsedJoints(MeshPart[] p_Parts, string[] p_Names, int p_Root)
    {
        var s_Used = p_Parts.SelectMany(p_Part => p_Part.Joints is null || p_Part.Weights is null
            ? [p_Root]
            : p_Part.Joints.Where((_, i) => p_Part.Weights[i] > 0)).ToHashSet();
        return p_Names.Where((_, i) => s_Used.Contains(i)).ToArray();
    }

    static Matrix4x4 Pose(Joint p_Joint) => p_Joint.Bind is { Length: 16 }
        ? p_Joint.BindMatrix()
        : throw new BuildException(BuildError.InvalidInput, $"Bone {p_Joint.Name} needs a rest pose of 16 values.", Field: "bones");
}
