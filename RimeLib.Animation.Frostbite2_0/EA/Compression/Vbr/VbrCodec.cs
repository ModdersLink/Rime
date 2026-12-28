using ant;
using System;
using System.Collections.Generic;

namespace RimeLib.Animation.Frostbite2_0.EA.Compression.Vbr
{
    [Flags]
    public enum VbrFlags : ushort
    {
        Cycle = 1,
        NoKeyTimes = 2,

        /// <summary>No component needs more than 128 bits in a block.</summary>
        FastBitDecoder = 4,

        /// <summary>The clip has no constant channels.</summary>
        NoChannelMap = 8,
        ConstantTrajectory = 128,
        FlatDeltaTrajectory = 256,
    }

    /// <summary>
    /// The sections of an Ant Vbr clip, its constant channels and the quantization that <see cref="VbrDecoder"/> and
    /// <see cref="VbrEncoder"/> share. The header gives the size of each section of <c>Data</c>:
    ///
    ///   KeyTimes[KeyTimeSize]
    ///   ConstIndices[ConstQuaternionCount*4 + ConstVector3Count*3 + ConstFloatCount]
    ///   ConstChanMap[ConstChanMapSize]
    ///   BitCounts[(QuaternionCount*4 + Vector3Count*3 + FloatCount) * 4]
    ///   VectorOffsets[VectorOffsetSize], FloatOffsets[FloatOffsetSize]
    ///   FrameBlocks[sum(FrameBlockSizes)]
    ///
    /// A constant component is a byte that indexes <c>ConstantPalette</c>. The palette holds normalized values, so the value
    /// is <c>min + palette[i] * (max - min)</c> with the window of the channel's kind.
    /// </summary>
    public class VbrCodec
    {
        public const int BlockKeys = 8;
        public const int BlockHeaderSize = 3;

        private static readonly float[,] c_Cosines = Cosines();

        /// <summary>Byte offsets of each section within <c>Data</c>.</summary>
        public sealed class Sections
        {
            public int KeyTimes { get; set; }
            public int ConstIndices { get; set; }
            public int ConstChanMap { get; set; }

            /// <summary>Four bytes for each animated component: the bit counts of its 8 coefficients.</summary>
            public int BitCounts { get; set; }
            public int VectorOffsets { get; set; }
            public int FloatOffsets { get; set; }
            public int Blocks { get; set; }

            /// <summary>Palette-index bytes: one per constant channel COMPONENT.</summary>
            public int ConstIndexCount { get; set; }

            /// <summary>Animated channel components; each owns four bytes of bit counts.</summary>
            public int AnimatedComponents { get; set; }

            /// <summary>The length the sections account for. Equal to Data.Count on every clip BF3
            /// ships; a clip where it is not is refused rather than half-parsed.</summary>
            public int Accounted { get; set; }
        }


        /// <summary>Where each section starts. Throws when the sections do not account for the
        /// payload exactly -- an in-place writer must never work from a guessed offset.</summary>
        public static Sections Split(VbrAnimationAsset p_Clip)
        {
            var s_ConstIndices = p_Clip.ConstQuaternionCount * 4 + p_Clip.ConstVector3Count * 3
                                 + p_Clip.ConstFloatCount;
            var s_Animated = p_Clip.QuaternionCount * 4 + p_Clip.Vector3Count * 3
                             + p_Clip.FloatCount;

            var s_Out = new Sections
            {
                KeyTimes = 0,
                ConstIndices = p_Clip.KeyTimeSize,
                ConstIndexCount = s_ConstIndices,
                AnimatedComponents = s_Animated,
            };

            s_Out.ConstChanMap = s_Out.ConstIndices + s_ConstIndices;
            s_Out.BitCounts = s_Out.ConstChanMap + p_Clip.ConstChanMapSize;
            s_Out.VectorOffsets = s_Out.BitCounts + s_Animated * 4;
            s_Out.FloatOffsets = s_Out.VectorOffsets + p_Clip.VectorOffsetSize;
            s_Out.Blocks = s_Out.FloatOffsets + p_Clip.FloatOffsetSize;

            var s_BlockBytes = 0;

            foreach (var s_Size in p_Clip.FrameBlockSizes)
                s_BlockBytes += s_Size;

            s_Out.Accounted = s_Out.Blocks + s_BlockBytes;

            if (s_Out.Accounted != p_Clip.Data.Count)
            {
                throw new InvalidOperationException(
                    $"VBR sections account for {s_Out.Accounted} byte(s), Data holds "
                    + $"{p_Clip.Data.Count}.");
            }

            return s_Out;
        }


        /// <summary>What kind of channel a constant component belongs to, in payload order.</summary>
        public enum ConstKind
        {
            Quaternion,
            Vector3,
            Float,
        }

        /// <inheritdoc cref="ConstKind"/>
        public static ConstKind KindOf(VbrAnimationAsset p_Clip, int p_Component)
        {
            if (p_Component < p_Clip.ConstQuaternionCount * 4)
                return ConstKind.Quaternion;

            return p_Component < p_Clip.ConstQuaternionCount * 4 + p_Clip.ConstVector3Count * 3
                ? ConstKind.Vector3
                : ConstKind.Float;
        }

        /// <summary>
        /// The clip's quantisation window for a component kind.
        ///
        /// TrajMin/TrajMax exist beside Vec3Min/Vec3Max and would be the obvious place for a
        /// trajectory channel to differ -- MEASURED, they are equal to the Vec3 pair on 2,225 of
        /// 2,225 clips, so which vector channel is the trajectory never has to be decided.
        /// </summary>
        public static void RangeOf(VbrAnimationAsset p_Clip, ConstKind p_Kind, out float p_Min,
                                   out float p_Max)
        {
            switch (p_Kind)
            {
                case ConstKind.Quaternion:
                    p_Min = p_Clip.QuatMin;
                    p_Max = p_Clip.QuatMax;
                    break;

                case ConstKind.Vector3:
                    p_Min = p_Clip.Vec3Min;
                    p_Max = p_Clip.Vec3Max;
                    break;

                default:
                    p_Min = p_Clip.FloatMin;
                    p_Max = p_Clip.FloatMax;
                    break;
            }
        }


        /// <summary>The window of an animated channel. Only the first vector uses the trajectory's window.</summary>
        public static (float Min, float Max) RangeOf(VbrAnimationAsset p_Clip, int p_Channel)
        {
            if (p_Channel < p_Clip.QuaternionCount)
                return (p_Clip.QuatMin, p_Clip.QuatMax);

            if (p_Channel >= p_Clip.QuaternionCount + p_Clip.Vector3Count)
                return (p_Clip.FloatMin, p_Clip.FloatMax);

            return p_Channel == p_Clip.QuaternionCount
                ? (p_Clip.TrajMin, p_Clip.TrajMax)
                : (p_Clip.Vec3Min, p_Clip.Vec3Max);
        }


        /// <summary>The floats of a key: four for each rotation and vector, then the floats, padded to four.</summary>
        public static int KeySize(VbrAnimationAsset p_Clip)
            => 4 * (p_Clip.QuaternionCount + p_Clip.Vector3Count) + ((p_Clip.FloatCount + 3) & ~3);


        /// <summary>Where an animated component sits in a key.</summary>
        public static int KeySlot(VbrAnimationAsset p_Clip, int p_Component)
        {
            var s_Vectors = 4 * p_Clip.QuaternionCount;

            if (p_Component < s_Vectors)
                return p_Component;

            return p_Component < s_Vectors + 3 * p_Clip.Vector3Count
                ? p_Component + (p_Component - s_Vectors) / 3
                : p_Component + p_Clip.Vector3Count;
        }


        /// <summary>
        /// Which byte of the block header scales a slot of the key: rotations, the trajectory, or everything else. The
        /// trajectory's byte also scales the slot behind the first vector.
        /// </summary>
        public static int ScaleIndex(VbrAnimationAsset p_Clip, int p_KeySlot)
        {
            var s_Slot = p_KeySlot - 4 * p_Clip.QuaternionCount;
            return s_Slot < 0 ? 0 : s_Slot <= 4 ? 1 : 2;
        }


        /// <summary>The value of one quantization step.</summary>
        public static float Step(float p_Dct, byte p_Scale, int p_Coefficient)
            => ((float)(RimeLib.Math.StableMath.Log2(p_Coefficient + 2) * 0.6931471805599453) * (p_Scale + 1) * 0.2f * p_Dct + 1) * p_Dct / 32768;


        /// <summary>The weight of a coefficient in a key of its block. p_Lane is the component's place in its group of four floats.</summary>
        public static float Cosine(int p_Key, int p_Coefficient, int p_Lane)
        {
            // The format has the wrong sign here for the last three of four components.
            return p_Key == 4 && p_Coefficient == 6 && p_Lane > 0
                ? -c_Cosines[p_Key, p_Coefficient]
                : c_Cosines[p_Key, p_Coefficient];
        }


        private static float[,] Cosines()
        {
            var s_Cosines = new float[BlockKeys, BlockKeys];

            for (var s_Key = 0; s_Key < BlockKeys; s_Key++)
            {
                for (var i = 0; i < BlockKeys; i++)
                    s_Cosines[s_Key, i] = i == 0 ? 0.125f : 0.25f * (float)RimeLib.Math.StableMath.Cos((2 * s_Key + 1) * i * MathF.PI / 16);
            }

            return s_Cosines;
        }


        /// <summary>
        /// Every constant channel component as a value, in payload order: the constant
        /// quaternions' xyzw, then the constant vectors' xyz, then the constant scalars.
        /// </summary>
        public static float[] DecodeConstants(VbrAnimationAsset p_Clip)
        {
            var s_Sections = Split(p_Clip);
            var s_Out = new float[s_Sections.ConstIndexCount];

            for (var i = 0; i < s_Out.Length; i++)
            {
                var s_Index = p_Clip.Data[s_Sections.ConstIndices + i];

                if (s_Index >= p_Clip.ConstantPalette.Count)
                {
                    throw new InvalidOperationException(
                        $"Constant component {i} indexes palette entry {s_Index} of "
                        + $"{p_Clip.ConstantPalette.Count}.");
                }

                RangeOf(p_Clip, KindOf(p_Clip, i), out var s_Min, out var s_Max);
                s_Out[i] = s_Min + p_Clip.ConstantPalette[s_Index] * (s_Max - s_Min);
            }

            return s_Out;
        }


        /// <summary>
        /// Values back into palette indices, and from there into a replacement <c>Data</c> of
        /// exactly the shipped length -- only the constant-index bytes move.
        ///
        /// A value the palette cannot express is NOT silently snapped: the nearest entry is used
        /// and <paramref name="p_Approximated"/> counts it, so the caller can see that an edit
        /// landed somewhere other than where it was aimed. Arbitrary values are reachable the
        /// other way round, by editing <c>ConstantPalette</c> itself, which is a float array of
        /// fixed length and patches in place like any other -- at the cost that a palette entry is
        /// SHARED by every component that references it.
        /// </summary>
        public static byte[] EncodeConstants(VbrAnimationAsset p_Clip, float[] p_Values,
                                             out int p_Approximated, out double p_MaxError)
        {
            var s_Sections = Split(p_Clip);

            if (p_Values.Length != s_Sections.ConstIndexCount)
            {
                throw new InvalidOperationException(
                    $"The clip holds {s_Sections.ConstIndexCount} constant component(s), the edit "
                    + $"supplies {p_Values.Length}.");
            }

            var s_Data = p_Clip.Data.ToArray();
            var s_Approximated = 0;
            var s_MaxError = 0.0;

            for (var i = 0; i < p_Values.Length; i++)
            {
                RangeOf(p_Clip, KindOf(p_Clip, i), out var s_Min, out var s_Max);

                // A zero-width window makes every palette entry decode to the same value, so the
                // index cannot be recovered from the value and the shipped one is kept. Real:
                // FloatMin == FloatMax == 0 on every clip with no scalar channels.
                var s_Span = s_Max - s_Min;

                if (s_Span == 0.0f)
                    continue;

                var s_Wanted = (p_Values[i] - s_Min) / s_Span;
                var s_Best = -1;
                var s_BestError = double.PositiveInfinity;

                for (var e = 0; e < p_Clip.ConstantPalette.Count; e++)
                {
                    var s_Entry = p_Clip.ConstantPalette[e];

                    // 242 palette entries across the game are NaN. Distance cannot order them, so
                    // NaN is matched to NaN by kind and never chosen for a finite value.
                    if (float.IsNaN(s_Entry) || float.IsNaN(s_Wanted))
                    {
                        if (float.IsNaN(s_Entry) && float.IsNaN(s_Wanted))
                        {
                            s_Best = e;
                            s_BestError = 0.0;
                            break;
                        }

                        continue;
                    }

                    var s_Error = System.Math.Abs((double)s_Entry - s_Wanted);

                    if (s_Error >= s_BestError)
                        continue;

                    s_BestError = s_Error;
                    s_Best = e;
                }

                if (s_Best < 0)
                {
                    throw new InvalidOperationException(
                        $"Constant component {i} wants {p_Values[i]}, which no palette entry can "
                        + "express.");
                }

                // Measured against the VALUE, not the normalised fraction, so the number means the
                // same thing as every other error in this pipeline.
                var s_ValueError = s_BestError * System.Math.Abs(s_Span);

                if (s_ValueError > 0.0)
                {
                    s_Approximated += 1;
                    s_MaxError = System.Math.Max(s_MaxError, s_ValueError);
                }

                s_Data[s_Sections.ConstIndices + i] = (byte)s_Best;
            }

            p_Approximated = s_Approximated;
            p_MaxError = s_MaxError;

            return s_Data;
        }
    }
}
