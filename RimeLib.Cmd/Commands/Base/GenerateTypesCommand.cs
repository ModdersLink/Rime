using System;
using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.CodeGen.Emit;

namespace RimeLib.Cmd.Commands.Base
{
    /// <summary>
    /// Generates every game's types from the schemas in a folder into an output folder: the shared interfaces and
    /// enums (<c>RimeLib.Serialization.Types/Generated</c>), and per game the project
    /// <c>RimeLib.Serialization.&lt;Game&gt;</c> (csproj, <c>fb/</c>, <c>Game/</c>), one file per type in the style of
    /// the game's engine, implementing the interfaces. The interfaces are the union of all games, so every game is
    /// generated together. Nothing is built or added to the solution: the output is copied next to the solution by
    /// hand. Hand-written members are read from <c>&lt;schemas&gt;/members/&lt;Game&gt;/&lt;Type&gt;.cs</c>, overrides from
    /// <c>&lt;schemas&gt;/overrides.json</c>; <c>&lt;schemas&gt;/conflicts.md</c> is written. See PLAN_MULTIGAME.md.
    /// </summary>
    [CommandDescription("Generates the shared interfaces and every game's types project from a schemas folder into an output folder, to copy next to the solution by hand.")]
    public class GenerateTypesCommand : Command
    {
        [CommandArgument(Description = "The schemas folder, e.g. schemas (or one schema in it: all of the folder's are generated).")]
        public string? Schemas { get; set; }

        [CommandArgument(Description = "The folder to write into: RimeLib.Serialization.Types/Generated and RimeLib.Serialization.<Game>/ go under it.")]
        public DirectoryInfo? Output { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Folder = Schemas == null ? null
                : Directory.Exists(Schemas) ? new DirectoryInfo(Schemas)
                : File.Exists(Schemas) ? new FileInfo(Schemas).Directory
                : null;

            if (s_Folder == null || Output == null)
            {
                p_Writer.WriteLine("Usage: generate_types <schemas folder> <output folder>");
                return false;
            }

            try
            {
                TypesGeneration.Run(s_Folder.FullName, Output.FullName, p_Writer);
            }
            catch (Exception s_Exception) when (s_Exception is IOException or System.Text.Json.JsonException or InvalidDataException or NotSupportedException or InvalidOperationException)
            {
                p_Writer.WriteLine($"Could not generate the types: {s_Exception.Message}");
                return false;
            }

            return true;
        }
    }
}
