using System.IO;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.Game
{
    /// <summary>
    /// A command on a level's terrain: <c>&lt;request.json&gt; &lt;output-dir&gt;</c>, the request naming the level or
    /// its streaming tree and what the command needs of the project's terrain. The files it names are in the project's
    /// terrain folder.
    /// </summary>
    public abstract class TerrainCommand : JsonCommand<TerrainRequest>
    {
        protected override string GetReportPath(string p_Output) => Path.Combine(p_Output, "inspection.json");
    }
}
