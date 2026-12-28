using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Animation.Frostbite2_0.EA.Compression.DCT;
using RimeLib.Animation.Frostbite2_0.EA.Compression.Vbr;

namespace Rimelib.Animation.Frostbite2_0.Frostbite
{
    /// <summary>Writes keys into an Ant clip in the clip's own format, the opposite of <see cref="ClipSampler.Keys"/>.</summary>
    public static class ClipWriter
    {
        /// <summary>
        /// Replaces the keys of a clip and sets its end frame to the last key. The values are [key][channel]: rotations, then
        /// vectors, then floats. The number of keys and channels can change.
        /// </summary>
        public static void Write(ant.AnimationAsset p_Clip, float[] p_KeyTimes, Vector4[][] p_Values, int p_Rotations, int p_Vectors)
        {
            if (p_KeyTimes.Length == 0 || p_KeyTimes.Length != p_Values.Length || p_Values.Any(p_Key => p_Key.Length != p_Values[0].Length))
                throw new InvalidDataException("A clip needs the same channels at every key, and a time for each key.");

            var s_Floats = p_Values[0].Length - p_Rotations - p_Vectors;

            switch (p_Clip)
            {
                case ant.FrameAnimationAsset s_Frame:
                    if (p_Values.Length != 1)
                        throw new InvalidDataException($"A Frame clip has one key, not {p_Values.Length}.");

                    (s_Frame.QuatCount, s_Frame.Vec3Count, s_Frame.FloatCount) = ((uint)p_Rotations, (uint)p_Vectors, (uint)s_Floats);
                    s_Frame.Data = Uncompressed(p_Values, p_Rotations + p_Vectors);
                    break;

                case ant.RawAnimationAsset s_Raw:
                    (s_Raw.QuatCount, s_Raw.Vec3Count, s_Raw.FloatCount) = ((uint)p_Rotations, (uint)p_Vectors, (uint)s_Floats);
                    s_Raw.NumKeys = (uint)p_Values.Length;
                    s_Raw.KeyTimes = p_KeyTimes.Select(p_Time => (short)p_Time).ToList();
                    s_Raw.Data = Uncompressed(p_Values, p_Rotations + p_Vectors);
                    break;

                case ant.DctAnimationAsset s_Dct:
                    (s_Dct.NumQuats, s_Dct.NumVec3, s_Dct.NumFloat) = ((ushort)p_Rotations, (ushort)p_Vectors, (ushort)s_Floats);
                    s_Dct.NumFloatVec = (ushort)((s_Floats + 3) / 4);
                    s_Dct.KeyTimes = p_KeyTimes.Select(p_Time => (ushort)p_Time).ToList();
                    new Compressor().Write(s_Dct, p_Values.Select(p_Key => FloatVectors(p_Key, p_Rotations + p_Vectors)).ToArray());
                    break;

                case ant.VbrAnimationAsset s_Vbr:
                    VbrEncoder.Write(s_Vbr, p_KeyTimes, p_Values, p_Rotations, p_Vectors);
                    break;

                default:
                    throw new InvalidDataException($"Rime cannot write new keys into a {p_Clip.GetType().Name}.");
            }

            p_Clip.EndFrame = (ushort)p_KeyTimes[^1];
        }

        /// <summary>Keys as the clips without compression store them. The first channels, p_Wide of them, have four floats.</summary>
        internal static List<float> Uncompressed(IEnumerable<Vector4[]> p_Values, int p_Wide)
            => p_Values.SelectMany(p_Key => FloatVectors(p_Key, p_Wide)).SelectMany(p_Value => new[] { p_Value.X, p_Value.Y, p_Value.Z, p_Value.W }).ToList();

        /// <summary>A key with its floats packed in groups of four.</summary>
        private static Vector4[] FloatVectors(Vector4[] p_Key, int p_Wide)
        {
            return p_Key.Take(p_Wide).Concat(p_Key.Skip(p_Wide).Chunk(4).Select(p_Floats =>
            {
                var s_Vector = Vector4.Zero;

                for (var i = 0; i < p_Floats.Length; i++)
                    s_Vector[i] = p_Floats[i].X;

                return s_Vector;
            })).ToArray();
        }
    }
}
