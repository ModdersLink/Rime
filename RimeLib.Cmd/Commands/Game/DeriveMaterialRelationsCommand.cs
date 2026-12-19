using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Attributes;

namespace RimeLib.Cmd.Commands.Game
{
    /// <summary>
    /// Writes a Lua table that lets a mod give a level's material grid the rows of materials it lacks, with the
    /// game's own relations. A level's grid has rows only for the materials the level uses, so content from
    /// elsewhere (another level's vehicle) whose material has no row resolves to the default row, which relates
    /// to nothing: no damage, no impact effects. Every retail grid is a consistent piece of one global grid, so
    /// a missing row and column can be assembled exactly from the grids that have them.
    ///
    /// The table holds, for each material the given partitions use that some grid lacks: its properties, its
    /// row (its relation to every material any grid has) and its column (every material's relation to it). Relation
    /// instances and pairs are listed once and referenced by number. A pair no grid relates (the two materials
    /// never share a level) takes the relation of the material's closest analog: the material whose relations
    /// agree most with its own. Those pairs are listed per material as approximated.
    /// </summary>
    [CommandDescription("Writes a Lua table of the global material-grid relations of the materials the given partitions use that some level's grid lacks, for a mod to add their rows to a level's grid at runtime.")]
    public class DeriveMaterialRelationsCommand : Command
    {
        [CommandArgument(Description = "The Lua file to write.")]
        public FileInfo? Destination { get; set; }

        [CommandArgument(Description = "The partitions whose materials to cover, separated by ';', or @file with one per line, e.g. vehicles/xp5/klr650/klr650.")]
        public string? Partitions { get; set; }

        [CommandArgument(Description = "'missing' (default): only the materials some grid lacks; 'all': every material they use.", Optional = true)]
        public string? Which { get; set; }

        [CommandArgument(Description = "A regex of the grid partitions whose gaps to cover, e.g. ^levels/(mp_|xp) for the multiplayer levels (default: every grid). Relations always come from every grid.", Optional = true)]
        public string? Grids { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (Destination == null || string.IsNullOrWhiteSpace(Partitions))
            {
                p_Writer.WriteLine("usage: derive_material_relations <destination.lua> <partition;partition;...|@file> [missing|all] [grid regex]");
                return false;
            }

            var s_Roots = (Partitions!.StartsWith("@") ? File.ReadAllLines(Partitions.Substring(1)) : Partitions.Split(';'))
                .Select(p_P => p_P.Trim().ToLowerInvariant()).Where(p_P => p_P.Length > 0).Distinct().ToList();

            var s_Mounter = ((GameContext)p_Context).GetMounter();
            var s_Rules = EngineInterfaceRegistry.Create<IMaterialGridRules>(s_Mounter.GetEngineType());
            var s_Collector = new MaterialCollector(s_Mounter);

            // The materials the partitions use.
            var s_Used = new SortedDictionary<uint, SortedSet<string>>();
            foreach (var s_Root in s_Roots)
            {
                if (!s_Mounter.TryGetPartition(s_Root, out _))
                {
                    p_Writer.WriteLine($"No partition named '{s_Root}'.");
                    return false;
                }

                var s_Result = s_Collector.Collect(s_Root);
                foreach (var s_Problem in s_Result.Problems)
                    p_Writer.WriteLine($"  problem ({s_Root}): {s_Problem}");
                foreach (var s_Material in s_Result.Materials.Keys)
                {
                    if (!s_Used.TryGetValue(s_Material, out var s_By))
                        s_Used[s_Material] = s_By = new SortedSet<string>(StringComparer.Ordinal);
                    s_By.Add(s_Root);
                }
            }

            // Every grid in the game, and the union of their relations.
            var s_Grids = s_Mounter.GetPartitions().Keys.Select(p_N => p_N.ToLowerInvariant())
                .Where(p_N => p_N.Contains("materialgrid")).Distinct().OrderBy(p_N => p_N, StringComparer.Ordinal)
                .Select(p_N => (Name: p_N, Grid: s_Collector.Parse(p_N))).Where(p_G => p_G.Grid != null && s_Rules.GetMaterials(p_G.Grid!).Count > 0).ToList();
            if (s_Grids.Count == 0)
            {
                p_Writer.WriteLine("No material grids in the mounted game.");
                return false;
            }

            var s_Instances = new Dictionary<string, int>(StringComparer.Ordinal);
            var s_InstanceList = new List<string>();
            var s_Relations = new Dictionary<(uint, uint), string>();
            var s_Rows = new Dictionary<string, HashSet<uint>>();
            uint s_Default = 0;
            var s_Conflicts = 0;
            var s_Unwritable = 0;
            foreach (var (s_Name, s_Grid) in s_Grids)
            {
                var s_Grid0 = s_Grid!;
                var s_Relation = s_Rules.GetRelations(s_Grid0);
                if (s_Relation == null)
                {
                    p_Writer.WriteLine("This engine's grids are not laid out as rows of relation pairs.");
                    return false;
                }

                s_Rows[s_Name] = s_Rules.GetMaterials(s_Grid0).ToHashSet();
                s_Default = (uint)(s_Grid0.PrimaryInstance.GetType().GetProperty("DefaultMaterialIndex")?.GetValue(s_Grid0.PrimaryInstance) is { } s_D ? Convert.ToUInt32(s_D) : 0);

                var s_Texts = new Dictionary<DataContainerBase, string>(ReferenceEqualityComparer.Instance);
                string Text(DataContainerBase p_Instance)
                {
                    if (!s_Texts.TryGetValue(p_Instance, out var s_Text))
                        s_Texts[p_Instance] = s_Text = LuaInstance(p_Instance, s_Grid0.PartitionGuid, ref s_Unwritable);
                    return s_Text;
                }

                foreach (var (s_Key, (s_Material, s_Property)) in s_Relation)
                {
                    var s_Pair = string.Join(",", s_Material.Select(Text).Select(Id)) + "|" + string.Join(",", s_Property.Select(Text).Select(Id));
                    if (s_Relations.TryGetValue(s_Key, out var s_Seen))
                    {
                        if (s_Seen != s_Pair)
                            ++s_Conflicts;
                        continue;
                    }
                    s_Relations[s_Key] = s_Pair;
                }
            }

            int Id(string p_Text)
            {
                if (!s_Instances.TryGetValue(p_Text, out var s_Id))
                {
                    s_InstanceList.Add(p_Text);
                    s_Instances[p_Text] = s_Id = s_InstanceList.Count;
                }
                return s_Id;
            }

            var s_Union = s_Rows.Values.SelectMany(p_R => p_R).ToHashSet().OrderBy(p_M => p_M).ToList();
            var s_GridFilter = string.IsNullOrWhiteSpace(Grids) || Grids == "-" ? null : new System.Text.RegularExpressions.Regex(Grids, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            bool Covers(string p_Grid) => s_GridFilter == null || s_GridFilter.IsMatch(p_Grid);
            var s_All = string.Equals(Which, "all", StringComparison.OrdinalIgnoreCase);
            var s_NoGrid = s_Used.Keys.Where(p_M => !s_Union.Contains(p_M)).ToList();
            var s_Covered = s_Used.Keys.Where(p_M => p_M != s_Default && s_Union.Contains(p_M) && (s_All || s_Rows.Any(p_R => Covers(p_R.Key) && !p_R.Value.Contains(p_M)))).ToList();

            string Name(uint p_Material) => s_Rules.GetMaterialName(p_Material, s_Collector.Parse) ?? "";

            p_Writer.WriteLine($"{s_Roots.Count} partition(s) use {s_Used.Count} material(s); {s_Grids.Count} grids relate {s_Union.Count} material(s); {s_Conflicts} pair(s) that grids relate differently.");
            foreach (var s_Material in s_NoGrid)
                p_Writer.WriteLine($"  NO GRID has {s_Material} {Name(s_Material)} (used by {string.Join(", ", s_Used[s_Material].Take(3))})");

            // Analogs: the materials whose relations agree most with a material's own, best first.
            bool Same((uint, uint) p_A, (uint, uint) p_B) =>
                s_Relations.TryGetValue(p_A, out var s_A) && s_Relations.TryGetValue(p_B, out var s_B) && s_A == s_B;
            List<uint> Analogs(uint p_Material) => s_Union.Where(p_A => p_A != p_Material)
                .Select(p_A => (A: p_A, Score: s_Union.Count(j => Same((p_Material, j), (p_A, j))) + s_Union.Count(j => Same((j, p_Material), (j, p_A)))))
                .OrderByDescending(p_S => p_S.Score).ThenBy(p_S => p_S.A).Select(p_S => p_S.A).ToList();

            string Fallback(params (uint, uint)[] p_Keys)
            {
                foreach (var s_Key in p_Keys)
                {
                    if (s_Relations.TryGetValue(s_Key, out var s_Pair))
                        return s_Pair;
                }
                return "|";
            }

            var s_PairIds = new Dictionary<string, int>(StringComparer.Ordinal);
            var s_PairList = new List<string>();
            int PairId(string p_Pair)
            {
                if (!s_PairIds.TryGetValue(p_Pair, out var s_Id))
                {
                    s_PairList.Add(p_Pair);
                    s_PairIds[p_Pair] = s_Id = s_PairList.Count;
                }
                return s_Id;
            }

            var s_Materials = new StringBuilder();
            var s_Approximated = 0;
            var s_Cells = 0;
            foreach (var g in s_Covered)
            {
                var s_Analogs = Analogs(g);
                var s_Row = new List<string>();
                var s_Column = new List<string>();
                var s_ApproxRow = new List<uint>();
                var s_ApproxColumn = new List<uint>();
                foreach (var j in s_Union)
                {
                    if (!s_Relations.TryGetValue((g, j), out var s_Out))
                    {
                        s_ApproxRow.Add(j);
                        s_Out = s_Analogs.Where(p_A => s_Relations.ContainsKey((p_A, j))).Select(p_A => s_Relations[(p_A, j)]).FirstOrDefault()
                            ?? Fallback((g, s_Default), (s_Default, j), (s_Default, s_Default));
                    }
                    if (!s_Relations.TryGetValue((j, g), out var s_In))
                    {
                        s_ApproxColumn.Add(j);
                        s_In = s_Analogs.Where(p_A => s_Relations.ContainsKey((j, p_A))).Select(p_A => s_Relations[(j, p_A)]).FirstOrDefault()
                            ?? Fallback((s_Default, g), (j, s_Default), (s_Default, s_Default));
                    }
                    s_Row.Add($"[{j}]={PairId(s_Out)}");
                    s_Column.Add($"[{j}]={PairId(s_In)}");
                    s_Cells += 2;
                }

                s_Approximated += s_ApproxRow.Count + s_ApproxColumn.Count;
                s_Materials.Append($"\t[{g}] = {{ name = {LuaString(Name(g))}, analog = {(s_Analogs.Count > 0 ? s_Analogs[0] : s_Default)}, properties = {PairId(Fallback((g, uint.MaxValue)))},\n");
                s_Materials.Append($"\t\trow = {{ {string.Join(", ", s_Row)} }},\n");
                s_Materials.Append($"\t\tcolumn = {{ {string.Join(", ", s_Column)} }},\n");
                s_Materials.Append($"\t\tapproximated = {{ row = {{ {string.Join(", ", s_ApproxRow)} }}, column = {{ {string.Join(", ", s_ApproxColumn)} }} }} }},\n");
                p_Writer.WriteLine($"  {g} {Name(g)}: missing from {s_Rows.Count(p_R => Covers(p_R.Key) && !p_R.Value.Contains(g))} of {s_Rows.Count(p_R => Covers(p_R.Key))} covered grids, {s_ApproxRow.Count + s_ApproxColumn.Count} of {2 * s_Union.Count} cells approximated (closest analog {(s_Analogs.Count > 0 ? $"{s_Analogs[0]} {Name(s_Analogs[0])}" : "none")})");
            }

            var s_Lua = new StringBuilder();
            s_Lua.Append("-- Generated by Rime derive_material_relations: do not edit.\n");
            s_Lua.Append("-- The game's material-grid relations of the materials these partitions use that some level's grid lacks.\n");
            s_Lua.Append("-- Material numbers are global material indices (a grid's materialIndexMap[index + 1] is its row, 0 = none).\n");
            s_Lua.Append("-- instances: { type, fields }; a reference is { ref = { partitionGuid, instanceGuid }, type = the field's declared type }, a struct { struct = type, fields = {...} }.\n");
            s_Lua.Append("-- pairs: { material-half instance numbers, property-half instance numbers } (a MaterialRelationPropertyPair).\n");
            s_Lua.Append("-- materials[m]: properties (a pair), row[j] (m's relation to j), column[j] (j's relation to m), all pair numbers;\n");
            s_Lua.Append("-- approximated lists the j no grid relates to m, which took the relation of m's analogs.\n");
            s_Lua.Append("return {\n");
            s_Lua.Append($"\tdefaultMaterial = {s_Default},\n");
            s_Lua.Append($"\tgridMaterials = {{ {string.Join(", ", s_Union)} }},\n");
            s_Lua.Append("\tinstances = {\n");
            // Renumber so only the instances the pairs use are written, in first-use order.
            var s_Renumber = new Dictionary<int, int>();
            foreach (var s_Pair in s_PairList)
                foreach (var s_Id in s_Pair.Split('|').SelectMany(p_H => p_H.Split(',', StringSplitOptions.RemoveEmptyEntries)).Select(int.Parse))
                    if (!s_Renumber.ContainsKey(s_Id))
                        s_Renumber[s_Id] = s_Renumber.Count + 1;
            foreach (var (s_Old, _) in s_Renumber.OrderBy(p_R => p_R.Value))
                s_Lua.Append('\t').Append(s_InstanceList[s_Old - 1]).Append(",\n");
            s_Lua.Append("\t},\n\tpairs = {\n");
            foreach (var s_Pair in s_PairList)
            {
                var s_Halves = s_Pair.Split('|');
                string Half(string p_H) => string.Join(", ", p_H.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(p_I => s_Renumber[int.Parse(p_I)]));
                s_Lua.Append($"\t{{ {{ {Half(s_Halves[0])} }}, {{ {Half(s_Halves[1])} }} }},\n");
            }
            s_Lua.Append("\t},\n\tmaterials = {\n").Append(s_Materials).Append("\t},\n}\n");

            File.WriteAllText(Destination.FullName, s_Lua.ToString().Replace("\r\n", "\n"));
            p_Writer.WriteLine($"Wrote {Destination.FullName}: {s_Covered.Count} material(s), {s_Renumber.Count} relation instance(s), {s_PairList.Count} pair(s), {s_Cells} cells, {s_Approximated} approximated{(s_Unwritable > 0 ? $", {s_Unwritable} field value(s) not representable (left out)" : "")}.");
            return true;
        }

        private static string LuaString(string p_Value) =>
            "\"" + p_Value.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n") + "\"";

        private static string LuaName(string p_Name) => p_Name.Length == 0 ? p_Name : char.ToLowerInvariant(p_Name[0]) + p_Name.Substring(1);

        private static bool IsEngineType(Type p_Type) => p_Type.Namespace == "fb" || p_Type.Namespace?.StartsWith("fb.") == true;

        /// <summary>An instance as a Lua table: its type and its fields, references to other partitions by guid.</summary>
        private static string LuaInstance(DataContainerBase p_Instance, GUID p_Partition, ref int p_Unwritable)
        {
            return "{ " + LuaString(p_Instance.GetType().Name) + ", " + LuaFields(p_Instance, p_Partition, ref p_Unwritable) + " }";
        }

        private static string LuaFields(object p_Value, GUID p_Partition, ref int p_Unwritable)
        {
            var s_Fields = new List<string>();
            foreach (var s_Property in p_Value.GetType().GetProperties().Where(p_P => p_P.DeclaringType != null && IsEngineType(p_P.DeclaringType) && p_P.GetIndexParameters().Length == 0 && Attribute.IsDefined(p_P, typeof(ContainerFieldAttribute))).OrderBy(p_P => p_P.Name, StringComparer.Ordinal))
            {
                var s_Text = LuaValue(s_Property.GetValue(p_Value), p_Partition, ref p_Unwritable);
                if (s_Text != null)
                    s_Fields.Add($"{LuaName(s_Property.Name)} = {s_Text}");
            }
            return "{ " + string.Join(", ", s_Fields) + " }";
        }

        /// <summary>A field value in Lua, or null to leave the field at its default (a null reference).</summary>
        private static string? LuaValue(object? p_Value, GUID p_Partition, ref int p_Unwritable)
        {
            switch (p_Value)
            {
                case null:
                    return null;
                case bool s_Bool:
                    return s_Bool ? "true" : "false";
                case float s_Float:
                    return float.IsFinite(s_Float) ? s_Float.ToString("R", CultureInfo.InvariantCulture) : (float.IsNaN(s_Float) ? "0/0" : (s_Float > 0 ? "math.huge" : "-math.huge"));
                case double s_Double:
                    return double.IsFinite(s_Double) ? s_Double.ToString("R", CultureInfo.InvariantCulture) : (double.IsNaN(s_Double) ? "0/0" : (s_Double > 0 ? "math.huge" : "-math.huge"));
                case string s_String:
                    return LuaString(s_String);
                case Enum s_Enum:
                    return Convert.ToInt64(s_Enum).ToString(CultureInfo.InvariantCulture);
                case CtrRefBase s_Ref:
                    if (s_Ref.IsNull())
                        return null;
                    if (s_Ref.PartitionGuid == p_Partition || s_Ref.InstanceId is not DataContainerId.Guid s_Guid)
                    {
                        ++p_Unwritable;   // an instance of the grid itself: relation data has none
                        return null;
                    }
                    var s_Declared = s_Ref.GetType().IsGenericType ? s_Ref.GetType().GetGenericArguments()[0].Name : "DataContainer";
                    return $"{{ ref = {{ \"{s_Ref.PartitionGuid}\", \"{s_Guid.Id}\" }}, type = {LuaString(s_Declared)} }}";
                case IEnumerable s_List:
                {
                    var s_Items = new List<string>();
                    foreach (var s_Item in s_List)
                    {
                        var s_Text = LuaValue(s_Item, p_Partition, ref p_Unwritable);
                        if (s_Text != null)
                            s_Items.Add(s_Text);
                    }
                    return "{ " + string.Join(", ", s_Items) + " }";
                }
            }

            var s_Type = p_Value.GetType();
            if (s_Type.IsPrimitive)
                return Convert.ToString(p_Value, CultureInfo.InvariantCulture);
            if (IsEngineType(s_Type) && p_Value is not DataContainerBase)
                return $"{{ struct = {LuaString(s_Type.Name)}, fields = {LuaFields(p_Value, p_Partition, ref p_Unwritable)} }}";

            ++p_Unwritable;
            return null;
        }
    }
}
