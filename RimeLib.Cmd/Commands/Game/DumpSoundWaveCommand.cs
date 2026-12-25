using System;
using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Writes the recordings of a sound wave as WAV files, one for each variation.")]
    public class DumpSoundWaveCommand : Command
    {
        [CommandArgument(Description = "The partition of the wave.")]
        public string? Name { get; set; }

        [CommandArgument(Description = "The folder for the WAV files.")]
        public DirectoryInfo? Destination { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            try
            {
                var s_Recordings = SoundBuild.Recordings(((GameContext)p_Context).GetMounter(), Name!);

                Destination!.Create();
                for (var i = 0; i < s_Recordings.Count; i++)
                {
                    var s_Path = Path.Join(Destination.FullName, $"{Name!.ToLowerInvariant().Replace('/', '_')}_{i}.wav");
                    using var s_File = File.Create(s_Path);
                    s_Recordings[i].ToWave(s_File);
                    p_Writer.WriteLine($"{s_Path}: {s_Recordings[i].Seconds:0.00} s, {s_Recordings[i].Channels} channels, {s_Recordings[i].SampleRate} Hz");
                }

                return true;
            }
            catch (Exception s_Exception)
            {
                p_Writer.WriteLine($"Could not write the wave {Name}: {s_Exception.Message}");
                return false;
            }
        }
    }
}
