using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Commands.Game;
using RimeLib.Cmd.Contexts;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    /// <summary>
    /// Builds a level's material grid from the game's grids: rows for the materials of the given
    /// grids (or of every grid), relations from every grid in the game. Every retail grid is a
    /// consistent piece of one global grid, so the rows and relations copied are the ones the game
    /// uses everywhere. Lists the partitions the relations reference, which have to ship too, and adds
    /// them where asked to.
    /// </summary>
    [CommandDescription("Builds a material grid partition from the mounted game's grids, for the materials of the given grids or of all of them.")]
    public class BuildMaterialGridCommand : Command
    {
        [CommandArgument(Description = "The grid partition to build, cased as its asset is named, e.g. Levels/MP_Subway/MP_Subway/MaterialGrid_Win32/Grid (BF3) or levels/mp/mp_siege/mp_siege/materialgrid_win32 (BF4).")]
        public string? Partition { get; set; }

        [CommandArgument(Description = "Whose materials the grid gets rows for: 'all', or comma-separated grid partition names and 'converted', the materials converted bundles map theirs to.")]
        public string? Materials { get; set; }

        [CommandArgument(Description = "The id of the mounted game.", Optional = true)]
        public int Id { get; set; } = 1;

        [CommandArgument(Description = "A level partition of this bundle to point at the grid, through its world's RuntimeMaterialGrid.", Optional = true)]
        public string? Level { get; set; }

        [CommandArgument(Description = "Add what the grid's relations reference (impact effects, decals, sounds) to the bundle, which no other bundle loads for a level.", Optional = true)]
        public bool Carry { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(Partition) || string.IsNullOrWhiteSpace(Materials))
            {
                p_Writer.WriteLine("usage: build_material_grid <name> <all|grid,grid,...> [id] [level] [carry]");
                return false;
            }

            var s_BundleContext = (BundleBuildingContext)p_Context;
            var s_SbContext = (SbBuildingContext)s_BundleContext.Parent!;
            var s_BaseContext = (BaseContext)s_SbContext.Parent!;
            if (!s_BaseContext.GetMounters().TryGetValue(Id, out var s_Mounter) || s_Mounter.GetEngineType() != s_SbContext.EngineType)
            {
                p_Writer.WriteLine($"Id ({Id}) is not a mounted game of this engine.");
                return false;
            }

            var s_Name = Partition!.ToLowerInvariant();
            var s_Rules = EngineInterfaceRegistry.Create<IMaterialGridRules>(s_SbContext.EngineType);
            var s_Converter = EngineInterfaceRegistry.Create<IPartitionConverter>(s_SbContext.EngineType);
            var s_Partitions = BundlePartitionVariant.All(s_BundleContext);

            DatabasePartitionBase? Parse(string p_Name)
            {
                try
                {
                    if (s_Partitions.TryGetValue(p_Name, out var s_Own))
                        return s_Converter.FromPartitionObject(p_Name, s_Own);
                    return s_Mounter.TryGetPartition(p_Name, out var s_Mounted) ? s_Converter.FromPartitionObject(p_Name, s_Mounted.FirstVariant) : null;
                }
                catch (Exception)
                {
                    return null;
                }
            }

            // Every grid in the game.
            var s_Grids = s_Mounter.GetPartitions().Keys.Select(p_N => p_N.ToLowerInvariant())
                .Where(p_N => p_N.Contains("materialgrid")).Distinct()
                .Select(p_N => (Name: p_N, Grid: Parse(p_N))).Where(p_G => p_G.Grid != null && s_Rules.GetMaterials(p_G.Grid!).Count > 0).ToList();
            if (s_Grids.Count == 0)
            {
                p_Writer.WriteLine("No material grids in the mounted game.");
                return false;
            }

            ISet<uint>? s_Materials = null;
            if (!string.Equals(Materials, "all", StringComparison.OrdinalIgnoreCase))
            {
                s_Materials = new HashSet<uint>();
                foreach (var s_Source in Materials!.Split(',').Select(p_S => p_S.Trim().ToLowerInvariant()))
                {
                    if (s_Source == "converted")
                    {
                        if (s_SbContext.ConvertedMaterials is not { } s_Mapping)
                        {
                            p_Writer.WriteLine("No converted bundle has mapped materials.");
                            return false;
                        }

                        s_Materials.Add(s_Mapping.DefaultMaterial);
                        s_Materials.UnionWith(s_Mapping.Materials.Values);
                        s_Materials.UnionWith(s_Mapping.PropertyMaterials);
                        foreach (var (s_From, s_To) in s_Mapping.Materials.OrderBy(p_M => p_M.Key))
                            p_Writer.WriteLine($"  material {s_From} -> {s_To} {s_Rules.GetMaterialName(s_To, Parse)}{(s_Mapping.Unnamed.Contains(s_From) ? " (unnamed, default)" : "")}");
                        continue;
                    }

                    if (Parse(s_Source) is not { } s_Grid)
                    {
                        p_Writer.WriteLine($"No grid named '{s_Source}'.");
                        return false;
                    }
                    s_Materials.UnionWith(s_Rules.GetMaterials(s_Grid));
                }
            }

            // The bundle's own grid, or the game's of that name, keeps its guids; otherwise another
            // grid serves as template under a new partition guid.
            var s_Target = Parse(s_Name);
            if (s_Target == null)
            {
                s_Target = Parse(s_Grids[0].Name)!;
                s_Target.PartitionGuid = PartitionConversion.Derived(s_Target.PartitionGuid, s_Name);
            }
            s_Target.Name = s_Name;

            // The game finds the grid by its asset's name, which a template's would leave the template's.
            if (s_Target.PrimaryInstance.GetType().GetProperty("Name") is { } s_AssetName && s_AssetName.PropertyType == typeof(string))
                s_AssetName.SetValue(s_Target.PrimaryInstance, Partition);

            var s_Unrelated = s_Rules.Merge(s_Target, s_Grids.Select(p_G => p_G.Grid!).ToList(), s_Materials);
            // Converted objects take damage by their source's own properties, which the game has no rows for.
            if (s_SbContext.ConvertedMaterials is { } s_Converted)
                p_Writer.WriteLine($"Carries the damage properties of converted materials: {s_Converted.CarryProperties(s_Target)} relations of the source's grid.");

            var s_Rows = s_Rules.GetMaterials(s_Target).Count;

            var s_Generator = EngineInterfaceRegistry.Create<IPartitionGenerator>(s_SbContext.EngineType);
            var s_Stream = new MemoryStream();
            using (var s_Writer = new RimeWriter(s_Stream))
                s_Generator.Generate(s_Target, s_Writer);
            var s_Bytes = s_Stream.ToArray();

            var s_Reread = s_Converter.FromPartitionObject(s_Name, new BundlePartitionVariant(new SbBuildingContext.MemoryReader(s_Bytes), s_BundleContext.BundleName));
            if (s_Rules.GetMaterials(s_Reread).Count != s_Rows)
            {
                p_Writer.WriteLine($"The built grid reads back with {s_Rules.GetMaterials(s_Reread).Count} materials instead of {s_Rows}; not added.");
                return false;
            }

            s_BundleContext.RemovePartition(s_Name);
            s_BundleContext.AddRawPartitionBytes(s_Name, s_Bytes);

            // What the relations reference outside the grid (effects, sounds, decals) has to ship.
            var s_External = s_Reread.Instances.Where(p_I => p_I != null)
                .SelectMany(p_I => AnalyzeRegistryCommand.References(p_I, p_I.GetType().Name, 0))
                .Select(p_R => p_R.Ref.PartitionGuid).Where(p_G => p_G != s_Reread.PartitionGuid).Distinct()
                .Select(p_G => s_Mounter.TryGetPartitionByGuid(p_G, out var s_N, out _) ? s_N.ToLowerInvariant() : p_G.ToString()).OrderBy(p_N => p_N).ToList();
            foreach (var s_Reference in s_External)
                p_Writer.WriteLine($"GRID-REF: {s_Reference}");

            // Against the game's grid of that name, when there is one.
            if (s_Mounter.TryGetPartition(s_Name, out var s_Retail))
            {
                var s_Shipped = s_Rules.Describe(s_Converter.FromPartitionObject(s_Name, s_Retail.FirstVariant));
                var s_Built = s_Rules.Describe(s_Reread);
                var s_Same = s_Shipped.Count(p_P => s_Built.TryGetValue(p_P.Key, out var s_Text) && s_Text == p_P.Value);
                p_Writer.WriteLine($"The game's '{s_Name}': {s_Shipped.Count} relations and properties, {s_Same} the same in the built grid, {s_Built.Count - s_Built.Keys.Count(s_Shipped.ContainsKey)} only in the built one.");
            }

            if (!string.IsNullOrWhiteSpace(Level) && !PointLevelAt(s_BundleContext, s_Converter, s_Generator, Level!.ToLowerInvariant(), s_Reread, p_Writer))
                return false;

            if (Carry)
            {
                if (PartitionClosure.Create(s_BundleContext, Id, [], p_Writer) is not { } s_Closure)
                    return false;

                var s_Added = s_External.Select(p_R => s_Closure.Add(p_R)).ToList();
                var s_Unresolved = s_Added.SelectMany(p_A => p_A.Unresolved).Distinct().ToList();
                p_Writer.WriteLine($"Carries what the relations reference: +{s_Added.Sum(p_A => p_A.Partitions)} partition(s), +{s_Added.Sum(p_A => p_A.Resources)} resource(s), +{s_Added.Sum(p_A => p_A.Chunks)} chunk(s).");
                foreach (var s_Line in s_Unresolved)
                    p_Writer.WriteLine($"  unresolved: {s_Line}");
                if (s_Unresolved.Count > 0)
                    return false;
            }

            p_Writer.WriteLine($"Built '{s_Name}' from {s_Grids.Count} grids: {s_Rows} materials, {s_Unrelated} material pairs no grid relates (given the default material's relation), {s_External.Count} partitions referenced, {s_Bytes.Length} bytes.");
            return true;
        }

        /// <summary>Points the bundle's level partition's world at the grid, which the game creates the level's material grid from.</summary>
        private static bool PointLevelAt(BundleBuildingContext p_Bundle, IPartitionConverter p_Converter, IPartitionGenerator p_Generator,
            string p_Level, DatabasePartitionBase p_Grid, TextWriter p_Writer)
        {
            if (!BundlePartitionVariant.All(p_Bundle).TryGetValue(p_Level, out var s_Variant))
            {
                p_Writer.WriteLine($"The bundle has no partition '{p_Level}'.");
                return false;
            }

            var s_Level = p_Converter.FromPartitionObject(p_Level, s_Variant);
            if (s_Level.PrimaryInstance.GetType().GetProperty("RuntimeMaterialGrid")?.GetValue(s_Level.PrimaryInstance) is not CtrRefBase s_Ref)
            {
                p_Writer.WriteLine($"'{p_Level}' has no world whose RuntimeMaterialGrid could point at the grid.");
                return false;
            }

            s_Ref.SetValue(p_Grid.PartitionGuid, p_Grid.PrimaryInstance.InstanceId);
            var s_Stream = new MemoryStream();
            using (var s_Writer = new RimeWriter(s_Stream))
                p_Generator.Generate(s_Level, s_Writer);
            p_Bundle.RemovePartition(p_Level);
            p_Bundle.AddRawPartitionBytes(p_Level, s_Stream.ToArray());
            p_Writer.WriteLine($"'{p_Level}' now creates its material grid from the built one.");
            return true;
        }
    }
}
