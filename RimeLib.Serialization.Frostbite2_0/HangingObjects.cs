using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Rime.Serialization.Types;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using static RimeLib.Serialization.Frostbite2_0.LevelTransform;

namespace RimeLib.Serialization.Frostbite2_0;

/// <summary>
/// Finds the objects that hang on walls that break, such as a board: each one placed has the whole of itself in front of
/// the part of such a wall that goes, off the floor. One the partitions also place somewhere else is not one, as what holds up
/// a ceiling and runs past a wall is, and would go wherever something breaks near it.
/// </summary>
internal static class HangingObjects
{
    /// <summary>How far from a wall's face something on it can be, and how high above its foot something standing on the floor.</summary>
    private const float c_Gap = 0.1f;
    private const float c_Floor = 0.3f;

    private sealed record Wall(Matrix4x4 ToLocal, IDestructionVolumeData Volume);

    /// <param name="p_Placements">Where a physics asset places its instances, by their first part.</param>
    /// <param name="p_Bounds">The bounds of a mesh asset, by name.</param>
    public static List<DatabasePartitionBase> Find(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<CtrRefBase, DataContainerBase?> p_Find,
        Func<string, IReadOnlyDictionary<int, PartPlacement>?> p_Placements, Func<string, (Vector3 Min, Vector3 Max)?> p_Bounds)
    {
        var s_ByGuid = p_Partitions.ToDictionary(p_P => p_P.PartitionGuid);
        var s_Volumes = p_Partitions.Where(p_P => p_P.Instances.OfType<IBreakablePartComponentData>().Any(p_B => p_B.DestroyNearbyStaticEntities))
            .Select(p_P => (p_P.PartitionGuid, Volume: p_P.Instances.OfType<IDestructionVolumeData>().FirstOrDefault(p_V => p_V.Impacts.Count > 0)))
            .Where(p_V => p_V.Volume != null).ToDictionary(p_V => p_V.PartitionGuid, p_V => p_V.Volume!);
        if (s_Volumes.Count == 0)
            return [];

        // Only what has no state to go to: the rest breaks by itself.
        var s_Whole = p_Partitions.Where(p_P => p_P.Instances.OfType<IStaticModelEntityData>().Count() == 1 && !s_Volumes.ContainsKey(p_P.PartitionGuid)
                && p_P.Instances.OfType<IPartComponentData>().ToList() is { Count: > 0 } s_Parts && s_Parts.TrueForAll(p_C => p_C.HealthStates.Count == 1))
            .Select(p_P => p_P.PartitionGuid).ToHashSet();

        var s_Walls = new List<Wall>();
        var s_At = new Dictionary<GUID, List<Matrix4x4>>();
        var s_Elsewhere = new HashSet<GUID>();
        void Place(GUID p_Object, Matrix4x4? p_Transform)
        {
            if (p_Transform is not { } s_Transform)
                s_Elsewhere.Add(p_Object);
            else if (s_Volumes.TryGetValue(p_Object, out var s_Volume) && Matrix4x4.Invert(s_Transform, out var s_Inverse))
                s_Walls.Add(new Wall(s_Inverse, s_Volume));
            else if (s_Whole.Contains(p_Object))
            {
                if (!s_At.TryGetValue(p_Object, out var s_List))
                    s_At[p_Object] = s_List = [];
                s_List.Add(s_Transform);
            }
        }

        foreach (var s_Partition in p_Partitions)
        {
            // An object of a prefab is wherever the prefab is.
            var s_World = s_Partition.PrimaryInstance is IWorldPartData or ISubWorldData;
            foreach (var s_Reference in s_Partition.Instances.OfType<IReferenceObjectData>().Where(p_R => !p_R.Blueprint.IsNull()))
                Place(s_Reference.Blueprint.PartitionGuid, s_World ? Matrix(s_Reference.BlueprintTransform) : null);

            foreach (var s_Group in s_Partition.Instances.OfType<IStaticModelGroupEntityData>())
            {
                IReadOnlyDictionary<int, PartPlacement>? s_Physics = null;
                foreach (var s_Member in s_Group.MemberDatas.Where(p_M => s_Volumes.ContainsKey(p_M.MemberType.PartitionGuid) || s_Whole.Contains(p_M.MemberType.PartitionGuid)))
                {
                    s_Physics ??= p_Find((CtrRefBase)s_Group.PhysicsData) is IPhysicsEntityData s_Body && p_Find((CtrRefBase)s_Body.Asset) is IHavokAsset s_Asset ? p_Placements(s_Asset.Name) : null;
                    for (var i = 0; i < s_Member.InstanceCount; ++i)
                        Place(s_Member.MemberType.PartitionGuid, i < s_Member.InstanceTransforms.Count ? Matrix(s_Member.InstanceTransforms[i])
                            : s_Member.PhysicsPartCountPerInstance > 0 && s_Physics?.GetValueOrDefault((int)(s_Member.PhysicsPartRange.First + i * s_Member.PhysicsPartCountPerInstance)) is { } s_Placed ? Matrix(s_Placed)
                            : null);
                }
            }
        }

        var s_Found = new List<DatabasePartitionBase>();
        foreach (var (s_Object, s_Copies) in s_At.Where(p_O => !s_Elsewhere.Contains(p_O.Key)))
        {
            var s_Partition = s_ByGuid[s_Object];
            if (p_Find((CtrRefBase)s_Partition.Instances.OfType<IStaticModelEntityData>().Single().Mesh) is IMeshAsset s_Mesh && p_Bounds(s_Mesh.Name) is var (s_Min, s_Max)
                && s_Copies.TrueForAll(p_C => s_Walls.Exists(p_W => Hangs(Box(s_Min, s_Max, p_C * p_W.ToLocal), p_W.Volume))))
                s_Found.Add(s_Partition);
        }

        return s_Found.OrderBy(p_P => p_P.Name, StringComparer.Ordinal).ToList();
    }

    /// <summary>Whether a box in a wall's own space is on its face, off the floor and within what one hit takes out of it.</summary>
    private static bool Hangs((Vector3 Min, Vector3 Max) p_Box, IDestructionVolumeData p_Wall)
    {
        var (s_Min, s_Max) = (Vector(p_Wall.BoundingBox.min), Vector(p_Wall.BoundingBox.max));
        // Seen from the front, across and up; the wall is as deep as it is thin.
        var s_Deep = s_Max.Z - s_Min.Z < s_Max.X - s_Min.X;
        (float Across, float Deep) Seen(Vector3 p_V) => s_Deep ? (p_V.X, p_V.Z) : (p_V.Z, p_V.X);
        var (s_Low, s_High) = (Seen(p_Box.Min), Seen(p_Box.Max));
        if (s_Low.Deep > Seen(s_Max).Deep + c_Gap || s_High.Deep < Seen(s_Min).Deep - c_Gap || p_Box.Min.Y < s_Min.Y + c_Floor)
            return false;

        return p_Wall.Impacts.Any(p_I =>
        {
            var (s_Across, _) = Seen(new Vector3(p_I.x, p_I.y, p_I.z));
            var s_X = MathF.Max(MathF.Abs(s_Low.Across - s_Across), MathF.Abs(s_High.Across - s_Across));
            var s_Y = MathF.Max(MathF.Abs(p_Box.Min.Y - p_I.y), MathF.Abs(p_Box.Max.Y - p_I.y));
            return s_X * s_X + s_Y * s_Y <= p_I.w * p_I.w;
        });
    }

    private static (Vector3 Min, Vector3 Max) Box(Vector3 p_Min, Vector3 p_Max, Matrix4x4 p_Transform)
    {
        var (s_Min, s_Max) = (new Vector3(float.MaxValue), new Vector3(float.MinValue));
        for (var i = 0; i < 8; ++i)
        {
            var s_Corner = Vector3.Transform(new Vector3((i & 1) == 0 ? p_Min.X : p_Max.X, (i & 2) == 0 ? p_Min.Y : p_Max.Y, (i & 4) == 0 ? p_Min.Z : p_Max.Z), p_Transform);
            (s_Min, s_Max) = (Vector3.Min(s_Min, s_Corner), Vector3.Max(s_Max, s_Corner));
        }
        return (s_Min, s_Max);
    }
}
