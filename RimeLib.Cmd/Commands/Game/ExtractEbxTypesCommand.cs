using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.CodeGen.Extraction;
using RimeLib.CodeGen.Schema;
using RimeLib.Serialization;

namespace RimeLib.Cmd.Commands.Game
{
    /// <summary>
    /// Writes the schema of the types the mounted game's partitions describe, read from their type descriptors
    /// only: no fb types are needed. Modules come from the other schemas in the destination's folder. An
    /// existing schema is merged into (<see cref="SchemaMerge"/>), not replaced. See
    /// PLAN_MULTIGAME.md, phase 2.
    /// </summary>
    [CommandDescription("Writes the schema of the types in the selected game's EBX, named as mount_game named the game, without needing its types.")]
    public class ExtractEbxTypesCommand : Command
    {
        [CommandArgument(Description = "The schema file to write, e.g. schemas/Havana.json.")]
        public FileInfo? Destination { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (Destination == null)
            {
                p_Writer.WriteLine("Usage: extract_ebx_types <schema.json>");
                return false;
            }

            // The selected game, by the internal name mount_game gave it.
            var s_Mounter = ((GameContext)p_Context).GetMounter();
            if (MountedGames.NameOf(s_Mounter) is not { } s_Game)
            {
                p_Writer.WriteLine("The selected game was mounted without an internal name: mount it again with one (mount_game <path> <engine> <auto_mount> <game>).");
                return false;
            }

            var s_Reader = Require<IEbxSchemaReader>(s_Mounter.GetEngineType(), p_Writer);
            if (s_Reader == null)
                return false;

            var s_Sources = new List<GameSchema>();
            if (Destination.Directory is { Exists: true } s_Folder)
            {
                foreach (var s_File in s_Folder.GetFiles("*.json").OrderBy(p_F => p_F.Name, StringComparer.Ordinal))
                {
                    if (s_File.FullName == Destination.FullName)
                        continue;
                    try { s_Sources.Add(SchemaStore.Load(s_File.FullName)); }
                    catch (Exception s_Exception) when (s_Exception is IOException or InvalidDataException or System.Text.Json.JsonException) { }
                }
            }

            var s_Result = EbxSchemaExtractor.Extract(s_Mounter, s_Reader, s_Game, s_Sources, p_Count =>
            {
                p_Writer.WriteLine($"  {p_Count} partitions...");
                p_Writer.Flush();
            });

            Directory.CreateDirectory(Destination.DirectoryName!);

            var s_Schema = s_Result.Schema;
            if (Destination.Exists)
            {
                MergeResult s_Merge;
                try
                {
                    s_Merge = SchemaMerge.Merge(SchemaStore.Load(Destination.FullName), s_Schema);
                }
                catch (Exception s_Exception) when (s_Exception is IOException or InvalidDataException or InvalidOperationException or System.Text.Json.JsonException)
                {
                    p_Writer.WriteLine($"Could not merge into {Destination.FullName}: {s_Exception.Message}");
                    return false;
                }

                s_Schema = s_Merge.Schema;
                p_Writer.WriteLine($"Merged into the existing schema: {s_Merge.Added.Count} types added, {s_Merge.Updated.Count} updated, " +
                                   $"{s_Merge.ToFileLayout.Count} moved from a runtime to the file layout.");
                p_Writer.WriteLine($"  {s_Merge.RuntimeOnly.Count} types are in no partition and keep their runtime layout.");
                p_Writer.WriteLine($"  {s_Merge.DroppedDefaults.Count} defaults or overrides dropped (field gone or changed type)" +
                                   $"{(s_Merge.DroppedDefaults.Count > 0 ? ": " + string.Join(", ", s_Merge.DroppedDefaults.Take(20)) : "")}");
            }

            SchemaStore.Save(s_Schema, Destination.FullName);

            var s_Unsorted = s_Result.Schema.Types.Count(p_T => p_T.Module == EbxSchemaExtractor.FallbackModule);
            p_Writer.WriteLine($"Read {s_Result.Partitions} partitions ({s_Result.Unreadable} unreadable), wrote {s_Schema.Types.Count} types to {Destination.FullName}.");
            p_Writer.WriteLine($"  {s_Unsorted} types had no module in another schema (module {EbxSchemaExtractor.FallbackModule}).");
            p_Writer.WriteLine($"  {s_Result.Inconsistent.Count} types differ between partitions{(s_Result.Inconsistent.Count > 0 ? ": " + string.Join(", ", s_Result.Inconsistent.Take(20)) : "")}");
            p_Writer.WriteLine($"  {s_Result.Unnamed.Count} enum or struct fields name no type, here or in another schema{(s_Result.Unnamed.Count > 0 ? ": " + string.Join(", ", s_Result.Unnamed.Take(20)) : "")}");
            p_Writer.WriteLine($"  {s_Result.Unsupported.Count} fields of unsupported kinds{(s_Result.Unsupported.Count > 0 ? ": " + string.Join(", ", s_Result.Unsupported.Take(20)) : "")}");
            return true;
        }
    }
}
