using System;
using System.IO;
using System.Reflection;
using RimeLib.Cmd.Attributes;
using RimeLib.CodeGen.Extraction;
using RimeLib.CodeGen.Schema;
using RimeLib.Frostbite;

namespace RimeLib.Cmd.Commands.Base
{
    /// <summary>
    /// Writes the schema of the <c>fb.*</c> types compiled into an assembly: how the schemas of the games whose
    /// types already exist (Venice in RimeLib.Serialization.Frostbite2_0, Warsaw in
    /// RimeLib.Serialization.Frostbite2013_2) were seeded. See PLAN_MULTIGAME.md, phase 1.
    /// </summary>
    [CommandDescription("Writes the schema of the fb types compiled into an assembly.")]
    public class ExtractTypesCommand : Command
    {
        [CommandArgument(Description = "The assembly holding the fb types, e.g. bin/Debug/RimeLib.Serialization.Frostbite2013_2.dll.")]
        public FileInfo? Assembly { get; set; }

        [CommandArgument(Description = "The game's internal name, e.g. Warsaw.")]
        public string? Game { get; set; }

        [CommandArgument(Description = "The engine type of the game.")]
        public EngineType Engine { get; set; }

        [CommandArgument(Description = "The schema file to write, e.g. schemas/Warsaw.json.")]
        public FileInfo? Destination { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (Assembly is not { Exists: true } || string.IsNullOrWhiteSpace(Game) || Destination == null)
            {
                p_Writer.WriteLine("Usage: extract_types <assembly.dll> <game> <engine> <schema.json>");
                return false;
            }

            try
            {
                var s_Assembly = System.Reflection.Assembly.LoadFrom(Assembly.FullName);

                // Frostbite 2.0's generated types carry no defaults: their initializers are construction only.
                var s_Schema = ReflectionSchemaExtractor.Extract(s_Assembly, Game!, Engine.ToString(), p_RecordDefaults: Engine != EngineType.Frostbite2_0);
                SchemaStore.Save(s_Schema, Destination.FullName);

                p_Writer.WriteLine($"Wrote {s_Schema.Types.Count} types to {Destination.FullName}.");
                return true;
            }
            catch (Exception s_Exception) when (s_Exception is IOException or BadImageFormatException or ReflectionTypeLoadException or NotSupportedException or InvalidDataException)
            {
                p_Writer.WriteLine($"Could not extract the types: {s_Exception.Message}");
                return false;
            }
        }
    }
}
