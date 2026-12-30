using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Rime.Serialization.Types;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Serialization.Frostbite2_0;

/// <summary>
/// Finds where a world places the meshes that static light falls on. What has edges laid along its breaks is left out:
/// the edges are drawn with the light of the whole object, and by shaders that take none from a lightmap.
/// </summary>
internal static class LitPlacements
{
    /// <summary>Prefabs may hold prefabs, but not without end.</summary>
    private const int c_Depth = 14;

    /// <param name="p_Physics">Where a physics asset places its instances, by their first part.</param>
    public static List<MeshPlacement> Find(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, DatabasePartitionBase?> p_Earlier,
        Func<CtrRefBase, DataContainerBase?> p_Find, Func<string, IReadOnlyDictionary<int, PartPlacement>?> p_Physics)
    {
        var s_ByGuid = p_Partitions.ToDictionary(p_P => p_P.PartitionGuid);
        var s_Edged = new Dictionary<GUID, bool>();
        var s_Placements = new Dictionary<string, IReadOnlyDictionary<int, PartPlacement>?>();
        var s_Found = new List<MeshPlacement>();

        bool Edged(GUID p_Object)
        {
            if (!s_Edged.TryGetValue(p_Object, out var s_Has))
                s_Edged[p_Object] = s_Has = (s_ByGuid.GetValueOrDefault(p_Object) ?? p_Earlier(p_Object))?.Instances.OfType<IEdgeModelComponentData>()
                    .Any(p_E => p_E.RigidMeshes.Any(p_M => !p_M.IsNull())) ?? false;
            return s_Has;
        }

        void Model(CtrRefBase p_Entity, IStaticModelEntityData p_Model, Matrix4x4 p_World)
        {
            if (!p_Model.Mesh.IsNull() && !Edged(p_Entity.PartitionGuid) && p_Find((CtrRefBase)p_Model.Mesh) is IMeshAsset { EnlightenType: EnlightenType.EnlightenType_Static })
                s_Found.Add(new MeshPlacement(p_Model.Mesh.PartitionGuid, p_Model.Mesh.InstanceId, p_World));
        }

        void IBlueprint(DataContainerBase? p_Blueprint, Matrix4x4 p_World, int p_Depth)
        {
            if (p_Depth > c_Depth)
                return;
            IEnumerable<CtrRefBase> s_Objects = p_Blueprint switch
            {
                IObjectBlueprint s_Object => [(CtrRefBase)s_Object.Object],
                IPrefabBlueprint s_Prefab => s_Prefab.Objects.Cast<CtrRefBase>(),
                _ => [],
            };
            foreach (var s_Ref in s_Objects.Where(p_O => !p_O.IsNull()))
            {
                switch (p_Find(s_Ref))
                {
                    case IStaticModelEntityData s_Model:
                        Model(s_Ref, s_Model, LevelTransform.Matrix(s_Model.Transform) * p_World);
                        break;
                    case IStaticModelGroupEntityData s_Group:
                        Group(s_Group, p_World);
                        break;
                    // Another bundle's world is walked with that bundle.
                    case IReferenceObjectData s_Reference when !s_Reference.Blueprint.IsNull() && p_Find((CtrRefBase)s_Reference.Blueprint) is not ISubWorldData and { } s_Placed:
                        IBlueprint(s_Placed, LevelTransform.Matrix(s_Reference.BlueprintTransform) * p_World, p_Depth + 1);
                        break;
                }
            }
        }

        void Group(IStaticModelGroupEntityData p_Group, Matrix4x4 p_World)
        {
            foreach (var s_Member in p_Group.MemberDatas)
            {
                if (p_Find((CtrRefBase)s_Member.MemberType) is not IStaticModelEntityData s_Model)
                    continue;

                for (var i = 0; i < s_Member.InstanceCount; ++i)
                {
                    if (i < s_Member.InstanceTransforms.Count)
                        Model((CtrRefBase)s_Member.MemberType, s_Model, LevelTransform.Matrix(s_Member.InstanceTransforms[i]) * p_World);
                    else if (s_Member.PhysicsPartCountPerInstance > 0 && Physics(p_Group)?.GetValueOrDefault((int)(s_Member.PhysicsPartRange.First + i * s_Member.PhysicsPartCountPerInstance)) is { } s_At)
                        // The scale as given: the physics has it rounded.
                        Model((CtrRefBase)s_Member.MemberType, s_Model, LevelTransform.Matrix(i < s_Member.InstanceScale.Count ? s_At with { Scale = s_Member.InstanceScale[i] } : s_At) * p_World);
                }
            }
        }

        IReadOnlyDictionary<int, PartPlacement>? Physics(IStaticModelGroupEntityData p_Group)
        {
            if (p_Find((CtrRefBase)p_Group.PhysicsData) is not IPhysicsEntityData s_Body || p_Find((CtrRefBase)s_Body.Asset) is not IHavokAsset s_Asset)
                return null;
            if (!s_Placements.TryGetValue(s_Asset.Name, out var s_Parts))
                s_Placements[s_Asset.Name] = s_Parts = p_Physics(s_Asset.Name);
            return s_Parts;
        }

        foreach (var s_World in p_Partitions.Select(p_P => p_P.PrimaryInstance).OfType<ISubWorldData>())
            IBlueprint((DataContainerBase)s_World, Matrix4x4.Identity, 0);
        return s_Found;
    }
}

/// <summary>Placements as matrices of row vectors.</summary>
public static class LevelTransform
{
    public static Vector3 Vector(IVec3 p_V) => new(p_V.x, p_V.y, p_V.z);
    public static Matrix4x4 Matrix(ILinearTransform p_T) => Matrix(Vector(p_T.right), Vector(p_T.up), Vector(p_T.forward), Vector(p_T.trans));
    public static Matrix4x4 Matrix(PartPlacement p_P) => Matrix(p_P.Right * p_P.Scale, p_P.Up * p_P.Scale, p_P.Forward * p_P.Scale, p_P.Translation);
    private static Matrix4x4 Matrix(Vector3 p_R, Vector3 p_U, Vector3 p_F, Vector3 p_T) => new(p_R.X, p_R.Y, p_R.Z, 0, p_U.X, p_U.Y, p_U.Z, 0, p_F.X, p_F.Y, p_F.Z, 0, p_T.X, p_T.Y, p_T.Z, 1);
}
