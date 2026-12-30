using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using Newtonsoft.Json.Linq;
using Rime.Serialization.Types;
using RimeLib.Animation.EA.GenericData;
using RimeLib.Animation.Frostbite;
using RimeLib.IO.Conversion;
using AntPackagingType = Rime.Serialization.Frostbite2_0.AntPackagingType;

namespace Rimelib.Animation.Frostbite2_0.Frostbite
{
    /// <summary>
    /// Writes a bank again with other clips, which can have another size. <see cref="AntBankPatcher"/> keeps the bank's layout
    /// instead, but can only change values that fit into the old clip.
    /// </summary>
    public static class AntBankRewriter
    {
        /// <summary>
        /// The bank with the keys of an edit file: for each clip its index in the bank, the "times" of the keys and their
        /// "values" as [key][channel][4]. The loaded bank gets them too. A static bank is refused, because its header holds the
        /// memory that its objects need.
        /// </summary>
        public static byte[] Write(byte[] p_Bank, AssetBank p_Loaded, IEnumerable<JToken> p_Edits)
        {
            foreach (var s_Edit in p_Edits)
            {
                var s_Index = (int?)s_Edit["index"] ?? -1;

                if (p_Loaded.Objects.ElementAtOrDefault(s_Index) is not ant.AnimationAsset s_Clip)
                    throw new InvalidDataException($"Object {s_Index} of this bank is not a clip.");

                var s_Times = s_Edit["keys"]!["times"]!.ToObject<float[]>()!;
                var s_Values = s_Edit["keys"]!["values"]!.ToObject<float[][][]>()!
                    .Select(p_Key => p_Key.Select(p_Value => new Vector4(p_Value)).ToArray()).ToArray();
                var (_, s_Old, s_Rotations, s_Vectors) = ClipSampler.Keys(s_Clip);

                if (s_Values.Any(p_Key => p_Key.Length != s_Old[0].Length) || s_Times.LastOrDefault() != s_Clip.EndFrame)
                    throw new InvalidDataException($"Clip {s_Index} has {s_Old[0].Length} channels and ends at frame {s_Clip.EndFrame}. Other objects depend on both.");

                ClipWriter.Write(s_Clip, s_Times, s_Values, s_Rotations, s_Vectors);
                ClipRecord.Write(s_Clip, p_Loaded.Archive.Objects[s_Index]);
            }

            var s_Start = ArchiveStart(p_Bank);

            if (!p_Loaded.Archive.Serialize(out var s_Data))
                throw new InvalidDataException("the bank writer refused");

            return [.. p_Bank[..s_Start], .. s_Data];
        }

        /// <summary>The archive follows the packaging type, or the package meta of every kind of bank but an animation set.</summary>
        private static int ArchiveStart(byte[] p_Bank)
        {
            var s_Type = (AntPackagingType)AnimationSetBank.ReadPackagingType(p_Bank);

            return s_Type switch
            {
                AntPackagingType.AntPackagingType_AnimationSet => sizeof(uint),
                AntPackagingType.AntPackagingType_Static => throw new NotSupportedException("A static bank cannot be written again."),
                _ => sizeof(uint) + (int)EndianBitConverter.Big.ToUInt32(p_Bank, sizeof(uint)),
            };
        }
    }
}
