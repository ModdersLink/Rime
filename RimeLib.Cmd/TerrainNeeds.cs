using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Cmd
{
    /// <summary>
    /// The ground a level cannot be without: the terrain its terrain objects name, and the height tree that terrain names
    /// by id. A level built without either loads and has nothing to stand on.
    /// </summary>
    internal static class TerrainNeeds
    {
        /// <summary>The height tree of each terrain among the partitions, by the terrain's name.</summary>
        public static IEnumerable<(string Terrain, ResourceRef Tree)> HeightTrees(IEnumerable<DatabasePartitionBase> p_Partitions) =>
            from s_Partition in p_Partitions
            from s_Instance in s_Partition.Instances
            where s_Instance.GetType().Name == "TerrainData"
            let s_Tree = s_Instance.GetType().GetProperty("TerrainStreamingTreeResource")?.GetValue(s_Instance) as ResourceRef
            where s_Tree != null && s_Tree.Id != 0
            select (s_Partition.Name, s_Tree);

        /// <summary>What of the partitions' ground is missing, in words; null when nothing is.</summary>
        /// <param name="p_HasTerrain">Whether there is the terrain partition, or it is left out on purpose.</param>
        /// <param name="p_HasTree">Whether there is the height tree.</param>
        public static string? Missing(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, Func<GUID, bool> p_HasTerrain, Func<ResourceRef, bool> p_HasTree)
        {
            foreach (var s_Partition in p_Partitions)
            foreach (var s_Instance in s_Partition.Instances.Where(p_I => p_I.GetType().Name == "TerrainEntityData"))
            {
                if (s_Instance.GetType().GetProperty("TerrainAsset")?.GetValue(s_Instance) is CtrRefBase s_Terrain && !s_Terrain.IsNull() && !p_HasTerrain(s_Terrain.PartitionGuid))
                    return $"{s_Partition.Name} names the terrain {s_Terrain.PartitionGuid}, which could not be read";
            }

            foreach (var (s_Terrain, s_Tree) in HeightTrees(p_Partitions))
            {
                if (!p_HasTree(s_Tree))
                    return $"the terrain {s_Terrain} names the height tree {s_Tree.Id:x16}, which is not mounted";
            }

            return null;
        }
    }
}
