using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    /// <summary>
    /// Keeps terrains out of every closure this bundle adds afterwards. A terrain is an asset X with a
    /// streaming tree (X.streamingtree); X, X.streamingtree, X.visual and X.decals are left out, as
    /// partitions and as resources, and each one a closure met is listed with what referenced it.
    ///
    /// remove_terrain takes a terrain out after the fact and leaves whatever only it referenced. A
    /// closure that never walks into the terrain does not add those in the first place.
    /// </summary>
    [CommandDescription("Closures added to this bundle from now on leave every terrain out (X with X.streamingtree, X.visual, X.decals).")]
    internal class ExcludeTerrainCommand : Command
    {
        [CommandArgument(Description = "false turns it back off.", Optional = true)]
        public bool Enabled { get; set; } = true;

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            ((BundleBuildingContext)p_Context).ClosureExcludesTerrain = Enabled;
            return true;
        }
    }
}
