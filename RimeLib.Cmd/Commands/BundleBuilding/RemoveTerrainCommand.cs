using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    /// <summary>
    /// Takes every terrain out of a bundle, typically one cloned from another level. A terrain is the asset that has
    /// a streaming tree (X.streamingtree): X, X.streamingtree, X.visual and X.decals go, as partitions and as
    /// resources. Everything else stays, including the shaders, textures and water meshes under the terrain folder,
    /// which other content may reference.
    ///
    /// Then every partition whose imports ALL point at removed partitions goes too, repeatedly, so nothing is left
    /// placing a terrain that is gone. On most levels the terrain's TerrainEntityData sits in the main layer with
    /// everything else and stays; only a layer that holds nothing but it (MP_013's layer0_default) goes.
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

            // Every partition's imports, read before anything is removed (the terrains' own GUIDs are needed).
            var s_Engine = ((SbBuildingContext) s_Context.Parent!).EngineType;
            var s_Reader = EngineInterfaceRegistry.Create<IPartitionImportReader>(s_Engine);
            var s_Imports = new Dictionary<string, (GUID Guid, IReadOnlyCollection<GUID> Imports)>();

            foreach (var (s_Name, s_Object) in s_Context.GetPartitions())
            {
                if (s_Object is IObjectVariant s_Variant)
                {
                    try
                    {
                        var (s_Guid, s_List) = s_Reader.ReadImports(s_Variant);
                        s_Imports[s_Name.ToLowerInvariant()] = (s_Guid, s_List);
                    }
                    catch (Exception)
                    {
                        // unreadable header: never removed by this rule
                    }
                }
            }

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

            // Partitions that only place what is gone (a level's terrain layer, layer0_default).
            var s_Removed = s_Terrains.SelectMany(p_T => c_Parts.Select(p_S => p_T + p_S)).Where(s_Partitions.Contains).ToHashSet();
            var s_RemovedGuids = s_Removed.Where(s_Imports.ContainsKey).Select(p_N => s_Imports[p_N].Guid).ToHashSet();
            bool s_Changed;

            do
            {
                s_Changed = false;

                foreach (var (s_Name, (s_Guid, s_List)) in s_Imports)
                {
                    if (s_Removed.Contains(s_Name) || s_List.Count == 0 || !s_List.All(s_RemovedGuids.Contains))
                        continue;

                    s_Context.RemovePartition(s_Name);
                    s_Removed.Add(s_Name);
                    s_RemovedGuids.Add(s_Guid);
                    s_RemovedPartitions++;
                    s_Changed = true;
                    p_Writer.WriteLine($"remove_terrain: {s_Name} (only references removed terrain)");
                }
            } while (s_Changed);

            p_Writer.WriteLine($"remove_terrain: {s_Terrains.Count} terrain(s); {s_RemovedPartitions} partition(s) and {s_RemovedResources} resource(s) removed");
            return true;
        }
    }
}
