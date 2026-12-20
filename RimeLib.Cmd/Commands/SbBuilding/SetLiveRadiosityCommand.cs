using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.SbBuilding
{
    /// <summary>
    /// Has converted levels keep the radiosity their own game solves as it runs, for the target's game to solve: lamps
    /// that are shot or switched then take their bounced light with them. The meshes set_lightmaps names are looked up
    /// in the source's own atlas, and the level's partition has to keep its shader database, whose colours the light
    /// bounces off. The level must not point its static light at baked textures, which the game would show instead.
    /// </summary>
    [CommandDescription("Has converted closures keep their level's live radiosity in place of baked light. Needs set_light_probes and set_lightmaps.")]
    public class SetLiveRadiosityCommand : Command
    {
        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            ((SbBuildingContext)p_Context).LiveRadiosity = true;
            p_Writer.WriteLine("Converted levels keep their live radiosity.");
            return true;
        }
    }
}
