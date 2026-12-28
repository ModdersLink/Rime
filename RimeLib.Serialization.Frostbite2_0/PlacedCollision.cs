using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using fb;
using RimeLib.Frostbite.Core;
using RimeLib.Math;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Serialization.Frostbite2_0;

/// <summary>Finds what the worlds and layers of a level place that is in a soldier's way, and where he spawns.</summary>
internal static class PlacedCollision
{
    /// <summary>Prefabs may hold prefabs, but not without end.</summary>
    private const int c_Depth = 14;

    public static LevelCollision Find(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<CtrRefBase, DataContainerBase?> p_Find)
    {
        var s_Placed = new List<(string, Matrix4x4)>();
        var s_Spawns = new List<Vector3>();

        void Model(PhysicsEntityData? p_Body, Matrix4x4 p_World)
        {
            // The asset itself rather than one of its copies at a scale, as it is placed with the scale.
            var s_Assets = p_Body?.ScaledAssets.Select(p_A => p_Find(p_A)).Append(p_Find(p_Body.Asset)).OfType<HavokAsset>().ToList();
            if (s_Assets is { Count: > 0 })
                s_Placed.Add((s_Assets.MinBy(p_A => MathF.Abs(p_A.Scale - 1))!.Name, p_World));
        }

        void Blueprint(DataContainerBase? p_Blueprint, Matrix4x4 p_World, int p_Depth)
        {
            if (p_Depth > c_Depth)
                return;
            IEnumerable<CtrRefBase> s_Objects = p_Blueprint switch
            {
                ObjectBlueprint s_Object => [s_Object.Object],
                PrefabBlueprint s_Prefab => s_Prefab.Objects,
                _ => [],
            };
            foreach (var s_Ref in s_Objects.Where(p_O => !p_O.IsNull()))
            {
                switch (p_Find(s_Ref))
                {
                    case StaticModelEntityData s_Model:
                        Model(p_Find(s_Model.PhysicsData) as PhysicsEntityData, StableMath.Multiply(LevelTransform.Matrix(s_Model.Transform), p_World));
                        break;
                    // A group's physics holds its members where they are.
                    case StaticModelGroupEntityData s_Group:
                        Model(p_Find(s_Group.PhysicsData) as PhysicsEntityData, p_World);
                        break;
                    case AlternateSpawnEntityData s_Spawn:
                        s_Spawns.Add(Vector3.Transform(LevelTransform.Vector(s_Spawn.Transform.trans), p_World));
                        break;
                    case CapturePointEntityData s_Point:
                        s_Spawns.Add(Vector3.Transform(LevelTransform.Vector(s_Point.Transform.trans), p_World));
                        break;
                    case CharacterSpawnReferenceObjectData s_Spawn:
                        s_Spawns.Add(Vector3.Transform(LevelTransform.Vector(s_Spawn.BlueprintTransform.trans), p_World));
                        break;
                    // Another bundle's world is walked with that bundle.
                    case ReferenceObjectData { Excluded: false } s_Reference when !s_Reference.Blueprint.IsNull() && p_Find(s_Reference.Blueprint) is not SubWorldData and { } s_Object:
                        Blueprint(s_Object, StableMath.Multiply(LevelTransform.Matrix(s_Reference.BlueprintTransform), p_World), p_Depth + 1);
                        break;
                }
            }
        }

        // A game mode's layers come without the world that has them.
        var s_Within = p_Partitions.Where(p_P => p_P.PrimaryInstance is SubWorldData).SelectMany(p_P => p_P.Instances).OfType<WorldPartReferenceObjectData>()
            .Select(p_R => p_R.Blueprint.PartitionGuid).ToHashSet();
        foreach (var s_World in p_Partitions.Where(p_P => p_P.PrimaryInstance is SubWorldData || p_P.PrimaryInstance is WorldPartData && !s_Within.Contains(p_P.PartitionGuid)))
            Blueprint(s_World.PrimaryInstance, Matrix4x4.Identity, 0);
        return new LevelCollision(s_Placed, s_Spawns);
    }
}
