using System;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Building;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    [CommandDescription("Generates a new sound wave from WAV files and adds it to this bundle, with its sound in the superbundle.")]
    public class AddSoundWaveCommand : Command
    {
        [CommandArgument(Description = "The name of the wave. The name of a wave of the target game replaces that one.")]
        public string? AssetName { get; set; }

        [CommandArgument(Description = "Comma-separated paths of the WAV files. Of several, the game picks another one each time.")]
        public string? FilePaths { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Bundle = (BundleBuildingContext)p_Context;
            var s_Superbundle = (SbBuildingContext)s_Bundle.Parent!;
            if (s_Superbundle.Cas())
            {
                p_Writer.WriteLine("Cannot add a sound wave in Cas mode, because the superbundle has to hold its sound.");
                return false;
            }

            var s_Files = FilePaths!.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(p_Path => new FileInfo(p_Path)).ToList();
            if (s_Files.Find(p_File => !p_File.Exists) is { } s_Missing)
            {
                p_Writer.WriteLine($"The file {s_Missing.FullName} could not be found.");
                return false;
            }

            try
            {
                var s_Wave = SoundBuild.CreateWave(s_Superbundle.EngineType, s_Superbundle.Target?.Game, AssetName!, s_Files);

                // The engine fetches a recording by its chunk's id from the superbundle.
                s_Bundle.AddRawPartitionBytes(s_Wave.Partition.Name, s_Wave.Partition.Data);
                s_Superbundle.AddChunk(AssetIds.Reference(s_Wave.Chunk.Id), new MemoryChunk(s_Wave.Chunk.Data, null, s_Wave.Chunk.NameHash));
                p_Writer.WriteLine($"{(s_Wave.Replaces ? "Replaced the game's" : "Added the new")} {s_Wave.Wave.Name}: partition {s_Wave.Wave.Partition}, instance {s_Wave.Wave.Instance}, chunk {s_Wave.Chunk.Id} ({s_Wave.Chunk.Data.Length} bytes).");
                return true;
            }
            catch (BuildException s_Error)
            {
                p_Writer.WriteLine(s_Error.Message);
                return false;
            }
        }
    }
}
