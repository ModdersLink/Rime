using System;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    /// <summary>
    /// Takes every terrain out of a bundle, typically one cloned from another level. A terrain is the asset that has
    /// a streaming tree (X.streamingtree): X, X.streamingtree, X.visual and X.decals go, as partitions and as
    /// resources. Everything else stays, including the shaders, textures and water meshes under the terrain folder,
    /// which other content may reference.
    ///
    /// Why: a mod that needs another level's objects (vehicles, buildings, props) and loads that level's bundle also
    /// loads its terrain. The engine then streams two terrains, and VU hands a cancelled terrain load a placeholder that
    /// its terrain editing later walks. A references-only clone without the terrain carries the objects and nothing
    /// else, and costs no game bytes.
    /// </summary>
    [CommandDescription("Removes every terrain from the bundle (each X.streamingtree with X, X.visual and X.decals, as partitions and resources); shaders and textures stay.")]
    public class RemoveTerrainCommand : Command
    {
        private static readonly string[] c_Parts = ["", ".streamingtree", ".visual", ".decals"];

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Context = (BundleBuildingContext) p_Context;
            var s_Resources = s_Context.GetResources().Keys.Select(p_Name => p_Name.ToLowerInvariant()).ToHashSet();
            var s_Partitions = s_Context.GetPartitions().Keys.Select(p_Name => p_Name.ToLowerInvariant()).ToHashSet();

            var s_Terrains = s_Resources.Concat(s_Partitions)
                .Where(p_Name => p_Name.EndsWith(".streamingtree", StringComparison.Ordinal))
                .Select(p_Name => p_Name[..^".streamingtree".Length])
                .Distinct()
                .OrderBy(p_Name => p_Name, StringComparer.Ordinal)
                .ToList();

            int s_RemovedResources = 0, s_RemovedPartitions = 0;

            foreach (var s_Terrain in s_Terrains)
            {
                foreach (var s_Suffix in c_Parts)
                {
                    var s_Name = s_Terrain + s_Suffix;

                    if (s_Resources.Contains(s_Name))
                    {
                        s_Context.RemoveResource(s_Name);
                        s_RemovedResources++;
                    }

                    if (s_Partitions.Contains(s_Name))
                    {
                        s_Context.RemovePartition(s_Name);
                        s_RemovedPartitions++;
                    }
                }

                p_Writer.WriteLine($"remove_terrain: {s_Terrain}");
            }

            p_Writer.WriteLine($"remove_terrain: {s_Terrains.Count} terrain(s); {s_RemovedPartitions} partition(s) and {s_RemovedResources} resource(s) removed");
            return true;
        }
    }
}
