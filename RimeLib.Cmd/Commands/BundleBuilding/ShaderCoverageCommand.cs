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
        [CommandArgument(Description = "The shader database the content is loaded next to, e.g. levels/mp_007/mp_007/shaderdb.")]
        public string Database { get; set; } = "";

        [CommandArgument(Description = "The JSON file to write: {drawn, missing: [{shader, databases}]}.")]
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
            var s_Target = s_Index.Databases.FirstOrDefault(p_D => p_D.Name == s_Name);
            if (s_Target.Name == null)
            {
                p_Writer.WriteLine($"No mounted shader database '{Database}'.");
                return false;
            }

            var s_Drawn = DrawnShaders.Of(s_BundleContext, s_Mounter, s_BaseContext.PartitionsOf(s_Mounter).Reader, s_Index.IsShader);
            var s_Missing = s_Drawn
                .Where(p_S => !s_Target.Keys.Contains(s_Index.Builder.GetShaderKey(p_S)))
                .OrderBy(p_S => p_S, System.StringComparer.Ordinal)
                .Select(p_S =>
                {
                    var s_Key = s_Index.Builder.GetShaderKey(p_S);
                    return new
                    {
                        shader = p_S,
                        databases = s_Index.Databases.Where(p_D => p_D.Keys.Contains(s_Key)).Select(p_D => p_D.Name).ToList(),
                    };
                })
                .ToList();

            File.WriteAllText(Output, JsonSerializer.Serialize(new { drawn = s_Drawn.Count, missing = s_Missing },
                new JsonSerializerOptions { WriteIndented = true }));
            p_Writer.WriteLine($"{s_Drawn.Count} shader(s) drawn, {s_Missing.Count} not in {Database}.");
            return true;
        }
    }
}
