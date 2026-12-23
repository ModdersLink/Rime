using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using RimeLib.Animation;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.Game
{
    /// <summary>
    /// Writes edited animation clips back into an Ant bank blob.
    ///
    /// A payload that keeps its size is overwritten where it lies, and every other byte of the
    /// bank stays the same. That covers a DCT clip encoded again with its own bit counts, and
    /// the floats of a Raw or Frame clip.
    ///
    /// The <c>keys</c> form gives a clip new keys, in any number, and encodes them in the clip's
    /// own format (Raw, Frame, DCT or VBR). The bank is then written again as a whole.
    /// A static bank cannot change its size, so it takes the other forms only.
    ///
    /// The output goes into a bundle with the ordinary resource path, e.g.
    /// <c>add_resource animations/antanimations/ak74 AssetBank /tmp/ak74.bin 0</c>.
    ///
    /// Edits are JSON:
    /// <code>
    /// { "clips": [
    ///     { "index": 12, "frames": [ [ [x,y,z,w], ... ], ... ] },   // DCT: per frame, per DOF
    ///     { "index":  3, "data":   [ 1.0, 2.0, ... ] },             // Raw/Frame: the float keys
    ///     { "index":  7, "keys": { "times": [ 0, 1, ... ],          // any format but Curve
    ///                              "values": [ [ [x,y,z,w], ... ], ... ] } }
    /// ] }
    /// </code>
    /// <c>index</c> is the object's position in the bank, which is what
    /// <c>dump_animation_bank</c> reports and what an AntAnimationSetAsset addresses clips by.
    /// </summary>
    [CommandDescription("Writes edited clips back into an Ant bank blob and verifies the result decodes to what was asked for.")]
    public class PatchAnimationBankCommand : Command
    {
        [CommandArgument(Description = "The AntPackageAsset partition, e.g. animations/antanimations/ak74")]
        public string? Name { get; set; }

        [CommandArgument(Description = "The edits .json")]
        public FileInfo? Edits { get; set; }

        [CommandArgument(Description = "The output bank blob")]
        public FileInfo? Destination { get; set; }

        [CommandArgument(Description = "Also write a .json report next to the blob. Default true.", Optional = true)]
        public bool Report { get; set; } = true;

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(Name) || Edits is null || Destination is null)
            {
                p_Writer.WriteLine("Usage: patch_animation_bank <antpackage-partition> <edits.json> <out.bin>");
                return false;
            }

            var s_Mounter = ((GameContext)p_Context).GetMounter();
            var s_Codec = Require<IAnimationBankCodec>(s_Mounter.GetEngineType(), p_Writer);
            if (s_Codec == null)
                return false;

            if (!Edits.Exists)
            {
                p_Writer.WriteLine($"The edit file '{Edits.FullName}' does not exist.");
                return false;
            }

            var s_Result = s_Codec.Patch(s_Mounter, Name!, File.ReadAllText(Edits.FullName), p_Writer);

            if (s_Result.Bank == null)
            {
                p_Writer.WriteLine(s_Result.Message);
                return false;
            }

            File.WriteAllBytes(Destination.FullName, s_Result.Bank);

            if (Report && s_Result.Report != null)
                File.WriteAllText(Destination.FullName + ".json", JsonConvert.SerializeObject(s_Result.Report, Formatting.Indented));

            p_Writer.WriteLine($"{s_Result.Message} -> {Destination.FullName}");
            return s_Result.Succeeded;
        }
    }
}
