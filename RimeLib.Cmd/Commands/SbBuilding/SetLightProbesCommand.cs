using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.SbBuilding
{
    /// <summary>
    /// Gives the converted closures the light at each of the source level's light probes, with which they convert its
    /// probes and the assets naming them. The source may ship none of its own: one lit by live radiosity computes it as
    /// it runs, with data another version of Enlighten does not read. Without this its lighting assets are left out.
    /// </summary>
    [CommandDescription("Has converted closures convert the level's light probes, lit by the values in the file.")]
    public class SetLightProbesCommand : Command
    {
        [CommandArgument(Description = "The light at each probe, in the source's order: 16 floats, four for red, green, blue and the sky's visibility each.")]
        public FileInfo? File { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (File is not { Exists: true } || File.Length == 0 || File.Length % 64 != 0)
            {
                p_Writer.WriteLine($"'{File}' is not a file of light probes, 64 bytes each.");
                return false;
            }

            ((SbBuildingContext)p_Context).LightProbes = System.IO.File.ReadAllBytes(File.FullName);
            p_Writer.WriteLine($"Light at {File.Length / 64} probes.");
            return true;
        }
    }
}
