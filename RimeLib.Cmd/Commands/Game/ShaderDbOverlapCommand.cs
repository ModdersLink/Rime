using System;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.Game
{
    /// <summary>
    /// The shader keys two mounted shader databases both hold, with the shader partition name where one is mounted.
    ///
    /// Shader databases stack: the one registered last answers a lookup. A bundle that brings in another level's
    /// database therefore replaces the current level's solutions for every shader the two share, which is what to
    /// look at when content from one level misbehaves on another.
    /// </summary>
    [CommandDescription("Lists the shader keys two mounted shader databases share (shader names where known).")]
    public class ShaderDbOverlapCommand : Command
    {
        [CommandArgument(Description = "The first shader database resource, e.g. levels/mp_013/mp_013/shaderdb")]
        public string? First { get; set; }

        [CommandArgument(Description = "The second shader database resource")]
        public string? Second { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(First) || string.IsNullOrWhiteSpace(Second))
            {
                p_Writer.WriteLine("Usage: shader_db_overlap <shaderdb resource> <shaderdb resource>");
                return false;
            }

            var s_Index = ShaderDatabaseIndex.Get(((GameContext)p_Context).GetMounter());
            var s_A = s_Index.Databases.FirstOrDefault(p_D => p_D.Name == First.ToLowerInvariant());
            var s_B = s_Index.Databases.FirstOrDefault(p_D => p_D.Name == Second.ToLowerInvariant());

            if (s_A.Keys is null || s_B.Keys is null)
            {
                p_Writer.WriteLine($"shader_db_overlap: not a mounted shader database: {(s_A.Keys is null ? First : Second)}");
                return false;
            }

            var s_Shared = s_A.Keys.Intersect(s_B.Keys).ToList();
            var s_Lines = s_Shared
                .Select(p_K => s_Index.Names.TryGetValue(p_K, out var s_N) ? s_N : $"0x{p_K:x8}")
                .OrderBy(p_N => p_N, StringComparer.Ordinal);

            foreach (var s_Line in s_Lines)
                p_Writer.WriteLine($"shader_db_overlap: {s_Line}");

            p_Writer.WriteLine($"shader_db_overlap: {s_A.Keys.Count} and {s_B.Keys.Count} shaders, {s_Shared.Count} in both");
            return true;
        }
    }
}
