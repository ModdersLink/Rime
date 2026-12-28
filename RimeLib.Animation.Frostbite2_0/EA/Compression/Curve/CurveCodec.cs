using ant;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RimeLib.Animation.Frostbite2_0.EA.Compression.Curve
{
    /// <summary>
    /// The Ant Curve codec. The payload is plain floats, so an edit keeps every array at its size:
    ///
    ///   channel slots      four per rotation (three Euler angles, the last one unused), four per vector (xyz, the last one
    ///                      unused), then one per float
    ///   ChannelGroups      one {NumKeys, NumChannels} per group. The groups take NumChannels entries of ChannelOffsets and
    ///                      NumKeys * NumChannels entries of Values in turn.
    ///   KeysBlocks         the key times of NumChannelGroups groups, one after the other. The key times of a block start at
    ///                      a multiple of 8 in Keys.
    ///   Values             per group, NumKeys x NumChannels floats, all channels of a key together
    ///   Consts/ConstOffsets  the slots that never move, value and slot index
    /// </summary>
    public class CurveCodec
    {
        /// <summary>One group of channels sampled at its own set of key times.</summary>
        public sealed class Group
        {
            /// <summary>Frame number of each key, from the clip's Keys array.</summary>
            public ushort[] KeyTimes { get; set; } = Array.Empty<ushort>();

            /// <summary>Channel slot each column drives, from the clip's ChannelOffsets.</summary>
            public int[] ChannelSlots { get; set; } = Array.Empty<int>();

            /// <summary>[key][channel], key-major exactly as the blob stores it.</summary>
            public float[][] Values { get; set; } = Array.Empty<float[]>();
        }

        /// <summary>A whole decoded clip: the moving groups plus the slots that never move.</summary>
        public sealed class Clip
        {
            public List<Group> Groups { get; } = new();

            public int[] ConstSlots { get; set; } = Array.Empty<int>();
            public float[] Consts { get; set; } = Array.Empty<float>();

            /// <summary>Total channel slots, NumRotations*4 + NumVectors*4 + NumFloats.</summary>
            public int SlotCount { get; set; }
        }


        /// <summary>
        /// Splits a clip's flat arrays into groups, keys and channels.
        ///
        /// Throws when the header does not account for the arrays, because the alternative -- a
        /// decode that silently shortens a group -- would produce an encode of the wrong length
        /// and an in-place patch is exactly the thing that must not guess.
        /// </summary>
        public static Clip Decode(CurveAnimationAsset p_Clip)
        {
            var s_Rot = p_Clip.NumRotations * 4;
            var s_Vec = p_Clip.NumVectors * 4;

            var s_Out = new Clip
            {
                SlotCount = s_Rot + s_Vec + p_Clip.NumFloats,
            };

            var s_Channels = 0;
            var s_Values = 0;

            foreach (var s_Group in p_Clip.ChannelGroups)
            {
                s_Channels += s_Group.NumChannels;
                s_Values += s_Group.NumKeys * s_Group.NumChannels;
            }

            if (s_Channels != p_Clip.ChannelOffsets.Count)
            {
                throw new InvalidOperationException(
                    $"ChannelGroups claim {s_Channels} channel(s), ChannelOffsets holds "
                    + $"{p_Clip.ChannelOffsets.Count}.");
            }

            if (s_Values != p_Clip.Values.Count)
            {
                throw new InvalidOperationException(
                    $"ChannelGroups claim {s_Values} value(s), Values holds {p_Clip.Values.Count}.");
            }

            if (p_Clip.Consts.Count != p_Clip.ConstOffsets.Count)
            {
                throw new InvalidOperationException(
                    $"Consts holds {p_Clip.Consts.Count} value(s) against {p_Clip.ConstOffsets.Count}"
                    + " offset(s).");
            }

            var s_KeyStarts = KeyStarts(p_Clip);
            var s_ChannelAt = 0;
            var s_ValueAt = 0;

            foreach (var s_Group in p_Clip.ChannelGroups)
            {
                var s_Slots = new int[s_Group.NumChannels];

                for (var i = 0; i < s_Group.NumChannels; i++)
                    s_Slots[i] = p_Clip.ChannelOffsets[s_ChannelAt + i];

                var s_Times = p_Clip.Keys.GetRange(s_KeyStarts[s_Out.Groups.Count], s_Group.NumKeys).ToArray();

                var s_Rows = new float[s_Group.NumKeys][];

                for (var k = 0; k < s_Group.NumKeys; k++)
                {
                    var s_Row = new float[s_Group.NumChannels];

                    for (var ch = 0; ch < s_Group.NumChannels; ch++)
                        s_Row[ch] = p_Clip.Values[s_ValueAt + k * s_Group.NumChannels + ch];

                    s_Rows[k] = s_Row;
                }

                s_Out.Groups.Add(new Group
                {
                    KeyTimes = s_Times,
                    ChannelSlots = s_Slots,
                    Values = s_Rows,
                });

                s_ChannelAt += s_Group.NumChannels;
                s_ValueAt += s_Group.NumKeys * s_Group.NumChannels;
            }

            s_Out.ConstSlots = new int[p_Clip.ConstOffsets.Count];
            s_Out.Consts = new float[p_Clip.Consts.Count];

            for (var i = 0; i < p_Clip.ConstOffsets.Count; i++)
            {
                s_Out.ConstSlots[i] = p_Clip.ConstOffsets[i];
                s_Out.Consts[i] = p_Clip.Consts[i];
            }

            return s_Out;
        }


        /// <summary>Where the key times of each group start in Keys.</summary>
        private static List<int> KeyStarts(CurveAnimationAsset p_Clip)
        {
            var s_Starts = new List<int>();
            var s_BlockStart = 0;

            foreach (var s_Block in p_Clip.KeysBlocks)
            {
                var s_At = s_BlockStart;

                foreach (var s_Group in p_Clip.ChannelGroups.Skip(s_Starts.Count).Take(s_Block.NumChannelGroups).ToList())
                {
                    s_Starts.Add(s_At);
                    s_At += s_Group.NumKeys;
                }

                if (s_At != s_BlockStart + s_Block.KeysCount || s_At > p_Clip.Keys.Count)
                {
                    throw new InvalidOperationException(
                        $"The groups of a keys block claim {s_At - s_BlockStart} key(s), the block claims "
                        + $"{s_Block.KeysCount} and Keys holds {p_Clip.Keys.Count}.");
                }

                s_BlockStart = (s_At + 7) & ~7;
            }

            if (s_Starts.Count != p_Clip.ChannelGroups.Count)
            {
                throw new InvalidOperationException(
                    $"KeysBlocks claim {s_Starts.Count} group(s), the clip has {p_Clip.ChannelGroups.Count}.");
            }

            return s_Starts;
        }


        /// <summary>
        /// Groups, keys and channels back into the flat Values array, in the clip's own order.
        ///
        /// The shape is checked against the clip rather than against the decoded object, so an
        /// edit that added a key or a channel is refused here instead of producing an array of the
        /// wrong length that an in-place patch would then reject further downstream with a less
        /// useful message.
        /// </summary>
        public static float[] EncodeValues(CurveAnimationAsset p_Clip, Clip p_Decoded)
        {
            if (p_Decoded.Groups.Count != p_Clip.ChannelGroups.Count)
            {
                throw new InvalidOperationException(
                    $"The clip has {p_Clip.ChannelGroups.Count} group(s), the edit has "
                    + $"{p_Decoded.Groups.Count}. Re-encoding against the clip's own header cannot "
                    + "change its grouping.");
            }

            var s_Out = new float[p_Clip.Values.Count];
            var s_At = 0;

            for (var g = 0; g < p_Clip.ChannelGroups.Count; g++)
            {
                var s_Group = p_Clip.ChannelGroups[g];
                var s_Edit = p_Decoded.Groups[g];

                if (s_Edit.Values.Length != s_Group.NumKeys)
                {
                    throw new InvalidOperationException(
                        $"Group {g} has {s_Group.NumKeys} key(s), the edit supplies "
                        + $"{s_Edit.Values.Length}.");
                }

                for (var k = 0; k < s_Group.NumKeys; k++)
                {
                    if (s_Edit.Values[k].Length != s_Group.NumChannels)
                    {
                        throw new InvalidOperationException(
                            $"Group {g} key {k} has {s_Group.NumChannels} channel(s), the edit "
                            + $"supplies {s_Edit.Values[k].Length}.");
                    }

                    for (var ch = 0; ch < s_Group.NumChannels; ch++)
                        s_Out[s_At + k * s_Group.NumChannels + ch] = s_Edit.Values[k][ch];
                }

                s_At += s_Group.NumKeys * s_Group.NumChannels;
            }

            return s_Out;
        }


        /// <summary>The constant slots back as a flat array, same length as the clip's own.</summary>
        public static float[] EncodeConsts(CurveAnimationAsset p_Clip, Clip p_Decoded)
        {
            if (p_Decoded.Consts.Length != p_Clip.Consts.Count)
            {
                throw new InvalidOperationException(
                    $"The clip holds {p_Clip.Consts.Count} constant(s), the edit supplies "
                    + $"{p_Decoded.Consts.Length}.");
            }

            return (float[])p_Decoded.Consts.Clone();
        }
    }
}
