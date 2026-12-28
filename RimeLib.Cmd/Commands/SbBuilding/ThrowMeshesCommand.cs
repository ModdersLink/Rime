using System;
using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.SbBuilding
{
    /// <summary>
    /// Names the source's meshes that its effects throw, such as debris: the target draws them instanced, so converted
    /// closures give them the shaders and layouts for that. A bundle may hold such a mesh without the effect.
    /// </summary>
    [CommandDescription("Has converted closures draw the meshes given as the ones an effect throws.")]
    public class ThrowMeshesCommand : Command
    {
        [CommandArgument(Description = "Comma-separated partitions of the source's meshes.")]
        public string? Meshes { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Meshes = (Meshes ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (s_Meshes.Length == 0)
            {
                p_Writer.WriteLine("usage: throw_meshes <meshes>");
                return false;
            }

            ((SbBuildingContext)p_Context).ThrownMeshes.UnionWith(s_Meshes);
            p_Writer.WriteLine($"{s_Meshes.Length} mesh(es) are thrown by effects.");
            return true;
        }
    }
}
