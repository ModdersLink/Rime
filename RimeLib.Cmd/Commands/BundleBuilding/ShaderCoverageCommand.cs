using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    /// <summary>
    /// Reports the shaders this bundle's content draws with that a given shader database does not hold, and which
    /// mounted databases do. Content loaded next to a level whose database lacks one of its shaders is drawn with a
    /// shader the client cannot find; the client dies at the draw, with no log line.
    /// </summary>
    [CommandDescription("Lists the shaders this bundle draws with that a shader database lacks, and the databases that hold them.")]
    public class ShaderCoverageCommand : Command
    {
        [CommandArgument(Description = "The shader database the content is loaded next to, e.g. levels/mp_007/mp_007/shaderdb, or a regex over the database names (^levels/mp_) to check against every level it matches.")]
        public string Database { get; set; } = "";

        [CommandArgument(Description = "The JSON file to write: {drawn, checked, missing: [{shader, lackedBy, databases}], sizes}.")]
        public string Output { get; set; } = "";

        [CommandArgument(Description = "The id of the mounted game.", Optional = true)]
        public int Id { get; set; } = 1;

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_BundleContext = (BundleBuildingContext)p_Context;
            var s_SbContext = (SbBuildingContext)s_BundleContext.Parent!;
            var s_BaseContext = (BaseContext)s_SbContext.Parent!;
            if (!s_BaseContext.GetMounters().TryGetValue(Id, out var s_Mounter) || s_Mounter.GetEngineType() != s_SbContext.EngineType)
            {
                p_Writer.WriteLine($"Id ({Id}) is not a mounted game of this engine.");
                return false;
            }

            var s_Index = ShaderDatabaseIndex.Get(s_Mounter);
            var s_Name = Database.ToLowerInvariant();
            var s_Pattern = new System.Text.RegularExpressions.Regex(Database, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            var s_Targets = s_Index.Databases.Where(p_D => p_D.Name == s_Name).ToList();
            if (s_Targets.Count == 0)
                s_Targets = s_Index.Databases.Where(p_D => s_Pattern.IsMatch(p_D.Name)).ToList();
            if (s_Targets.Count == 0)
            {
                p_Writer.WriteLine($"No mounted shader database matches '{Database}'.");
                return false;
            }

            var s_Drawn = DrawnShaders.Of(s_BundleContext, s_Mounter, s_BaseContext.PartitionsOf(s_Mounter).Reader, s_Index.IsShader);
            // A mesh draws with what its mesh variation database entries bind, and those are the only way its shaders
            // are counted: a bundle with meshes and no database of its own reports none of them, which reads as
            // "nothing missing". Say so rather than answer for meshes it cannot see.
            var s_Names = s_BundleContext.GetPartitions().Keys.ToList();
            var s_Meshes = s_Names.Count(p_N => p_N.EndsWith("_mesh", StringComparison.OrdinalIgnoreCase));
            if (s_Meshes > 0 && !s_Names.Any(p_N => p_N.Contains("meshvariationdb", StringComparison.OrdinalIgnoreCase)))
                p_Writer.WriteLine($"WARNING: {s_Meshes} mesh partition(s) and no mesh variation database in this bundle: their shaders are " +
                    "not counted. Run build_mesh_variation_db before shader_coverage.");
            var s_Missing = s_Drawn
                .Select(p_S => (Shader: p_S, Key: s_Index.Builder.GetShaderKey(p_S)))
                .Select(p_S => (p_S.Shader, p_S.Key, LackedBy: s_Targets.Where(p_D => !p_D.Keys.Contains(p_S.Key)).Select(p_D => p_D.Name).ToList()))
                .Where(p_S => p_S.LackedBy.Count > 0)
                .OrderBy(p_S => p_S.Shader, System.StringComparer.Ordinal)
                .Select(p_S => new
                {
                    shader = p_S.Shader,
                    lackedBy = p_S.LackedBy,
                    databases = s_Index.Databases.Where(p_D => p_D.Keys.Contains(p_S.Key)).Select(p_D => p_D.Name).ToList(),
                })
                .ToList();
            // the size of every database that holds a missing shader: referencing one loads all of it
            var s_Sizes = s_Missing.SelectMany(p_M => p_M.databases).Distinct()
                .ToDictionary(p_N => p_N, p_N => (long)s_Index.Databases.First(p_D => p_D.Name == p_N).Load().Length);

            File.WriteAllText(Output, JsonSerializer.Serialize(new
            {
                drawn = s_Drawn.Count,
                @checked = s_Targets.Select(p_D => p_D.Name).ToList(),
                missing = s_Missing,
                sizes = s_Sizes,
            }, new JsonSerializerOptions { WriteIndented = true }));
            p_Writer.WriteLine($"{s_Drawn.Count} shader(s) drawn, {s_Missing.Count} missing from at least one of {s_Targets.Count} database(s).");
            return true;
        }
    }
}
