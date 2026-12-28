using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Animation;
using RimeLib.Animation.Frostbite2_0.Authoring;
using RimeLib.Animation.Frostbite2_0.EA.Compression.Curve;
using RimeLib.Animation.Frostbite2_0.EA.Compression.DCT;
using RimeLib.Animation.Frostbite2_0.EA.Compression.Vbr;

namespace Rimelib.Animation.Frostbite2_0.Frostbite
{
    /// <summary>
    /// Reads the keys of an Ant clip by joint. A payload lists its rotations, then its vectors, then its floats, and the
    /// clip's ChannelToDofAsset gives the slot of each one, counted through the layouts of the controller's target
    /// (ChannelDofMap::InternalCreate).
    /// </summary>
    public static class ClipSampler
    {
        /// <summary>Throws an InvalidDataException when the clip's codec or its channel map cannot be read.</summary>
        public static ClipSamples Read(ant.AnimationAsset p_Clip, ant.ChannelToDofAsset p_Map, List<string> p_Slots)
        {
            var (s_KeyTimes, s_Values, s_Rotations, s_Vectors) = Keys(p_Clip);
            var s_Channels = new List<ClipChannel>();

            for (var i = 0; i < s_Values[0].Length; ++i)
            {
                var s_Slot = Slot(p_Map, i);

                if (s_Slot >= p_Slots.Count)
                    throw new InvalidDataException($"Channel {i} drives slot {s_Slot} of a target with {p_Slots.Count} slots.");

                var s_Channel = Channel(p_Slots[s_Slot]);
                var s_IsRotation = s_Channel.Kind == ClipChannelKind.Rotation;

                if (s_IsRotation != i < s_Rotations || (s_Channel.Kind == ClipChannelKind.Float) != i >= s_Rotations + s_Vectors)
                    throw new InvalidDataException($"Channel {i} drives '{p_Slots[s_Slot]}', which holds another kind of value.");

                s_Channels.Add(s_Channel);
            }

            return new ClipSamples(s_Channels, s_KeyTimes, s_Values);
        }

        /// <summary>The slot names of a target, in the order ChannelToDofAsset counts them.</summary>
        public static List<string> Slots(IEnumerable<ant.LayoutAsset> p_Layouts)
        {
            var s_Slots = new List<string>();

            foreach (var s_Layout in p_Layouts)
            {
                // DeltaTrajLayoutAsset stores no slots.
                if (s_Layout is ant.DeltaTrajLayoutAsset)
                    s_Slots.AddRange(Enumerable.Range(0, AnimationBankWriter.DeltaTrajectorySlots).Select(i => $"DeltaTrajectory{i}"));
                else
                    s_Slots.AddRange(s_Layout.Slots.Select(p_Slot => p_Slot.Name));
            }

            return s_Slots;
        }

        public static ClipChannel Channel(string p_Slot) => Path.GetExtension(p_Slot) switch
        {
            ".q" => new ClipChannel(Path.GetFileNameWithoutExtension(p_Slot), ClipChannelKind.Rotation),
            ".t" => new ClipChannel(Path.GetFileNameWithoutExtension(p_Slot), ClipChannelKind.Translation),
            ".s" => new ClipChannel(Path.GetFileNameWithoutExtension(p_Slot), ClipChannelKind.Scale),
            _ => new ClipChannel(p_Slot, ClipChannelKind.Float),
        };

        /// <summary>The value of every channel at a frame, between the keys around it.</summary>
        public static Vector4[] At(ClipSamples p_Samples, float p_Frame)
        {
            var s_Times = p_Samples.KeyTimes;
            var s_Next = Array.FindIndex(s_Times, p_Time => p_Time >= p_Frame);

            if (s_Next == 0 || s_Next < 0)
                return p_Samples.Values[s_Next < 0 ? ^1 : 0];

            var s_Before = p_Samples.Values[s_Next - 1];
            var s_After = p_Samples.Values[s_Next];
            var s_Amount = (p_Frame - s_Times[s_Next - 1]) / (s_Times[s_Next] - s_Times[s_Next - 1]);

            return p_Samples.Channels.Select((p_Channel, i) => p_Channel.Kind == ClipChannelKind.Rotation
                ? Quaternion.Lerp(s_Before[i].AsQuaternion(), s_After[i].AsQuaternion(), s_Amount).AsVector4()
                : Vector4.Lerp(s_Before[i], s_After[i], s_Amount)).ToArray();
        }

        private static int Slot(ant.ChannelToDofAsset p_Map, int p_Channel) => p_Map.StorageType switch
        {
            1 => p_Map.IndexData[p_Channel],
            2 => (p_Map.IndexData[p_Channel * 2] << 8) | p_Map.IndexData[p_Channel * 2 + 1],
            _ => throw new InvalidDataException($"channel map storage type {p_Map.StorageType}"),
        };

        /// <summary>
        /// The keys of a clip without its channel map, as [key][channel]: rotations, then vectors, then floats. Throws an
        /// InvalidDataException when the codec is not known.
        /// </summary>
        public static (float[] KeyTimes, Vector4[][] Values, int Rotations, int Vectors) Keys(ant.AnimationAsset p_Clip)
        {
            switch (p_Clip)
            {
                case ant.FrameAnimationAsset s_Frame:
                    return ([0], Uncompressed(s_Frame.Data, 1, (int)s_Frame.QuatCount, (int)s_Frame.Vec3Count, (int)s_Frame.FloatCount),
                        (int)s_Frame.QuatCount, (int)s_Frame.Vec3Count);

                case ant.RawAnimationAsset s_Raw:
                    return (s_Raw.KeyTimes.Select(p_Time => (float)p_Time).ToArray(),
                        Uncompressed(s_Raw.Data, (int)s_Raw.NumKeys, (int)s_Raw.QuatCount, (int)s_Raw.Vec3Count, (int)s_Raw.FloatCount),
                        (int)s_Raw.QuatCount, (int)s_Raw.Vec3Count);

                case ant.DctAnimationAsset s_Dct:
                    return (s_Dct.KeyTimes.Select(p_Time => (float)p_Time).ToArray(), Dct(s_Dct), s_Dct.NumQuats, s_Dct.NumVec3);

                case ant.CurveAnimationAsset s_Curve:
                    return Curve(s_Curve);

                case ant.VbrAnimationAsset s_Vbr:
                    return (VbrDecoder.KeyTimes(s_Vbr), Vbr(s_Vbr), s_Vbr.QuaternionCount + s_Vbr.ConstQuaternionCount,
                        s_Vbr.Vector3Count + s_Vbr.ConstVector3Count);

                default:
                    throw new InvalidDataException($"Rime cannot decode the keys of a {p_Clip.GetType().Name}.");
            }
        }

        /// <summary>Vectors are padded to four floats. The end of each frame is padded to four floats as well.</summary>
        private static Vector4[][] Uncompressed(List<float> p_Data, int p_Keys, int p_Rotations, int p_Vectors, int p_Floats)
        {
            var s_Wide = p_Rotations + p_Vectors;
            var s_Stride = (s_Wide * 4 + p_Floats + 3) & ~3;
            var s_Unpadded = s_Wide * 4 + p_Floats;

            if (p_Data.Count != s_Stride * p_Keys)
            {
                if (p_Data.Count != s_Unpadded * p_Keys)
                    throw new InvalidDataException($"{p_Data.Count} floats for {p_Keys} keys of {s_Unpadded}.");

                s_Stride = s_Unpadded;
            }

            return Enumerable.Range(0, p_Keys).Select(p_Key =>
            {
                var s_Start = p_Key * s_Stride;

                Vector4 Wide(int p_Index)
                {
                    var s_At = s_Start + p_Index * 4;
                    return new Vector4(p_Data[s_At], p_Data[s_At + 1], p_Data[s_At + 2], p_Data[s_At + 3]);
                }

                return Enumerable.Range(0, s_Wide).Select(Wide)
                    .Concat(Enumerable.Range(0, p_Floats).Select(i => new Vector4(p_Data[s_Start + s_Wide * 4 + i], 0, 0, 0)))
                    .ToArray();
            }).ToArray();
        }

        /// <summary>The codec stores four floats per channel once the rotations and vectors are done.</summary>
        private static Vector4[][] Dct(ant.DctAnimationAsset p_Clip)
        {
            var s_Wide = p_Clip.NumQuats + p_Clip.NumVec3;

            return new Decompressor().Decode(p_Clip).Select(p_Row => p_Row.Take(s_Wide)
                .Concat(Enumerable.Range(0, p_Clip.NumFloat).Select(i => new Vector4(p_Row[s_Wide + i / 4][i % 4], 0, 0, 0)))
                .ToArray()).ToArray();
        }

        private static Vector4[][] Vbr(ant.VbrAnimationAsset p_Clip)
        {
            var s_Keys = VbrDecoder.Decode(p_Clip);

            foreach (var s_Key in s_Keys)
            {
                for (var i = 0; i < p_Clip.QuaternionCount + p_Clip.ConstQuaternionCount; ++i)
                    s_Key[i] = Vector4.Normalize(s_Key[i]);
            }

            return s_Keys;
        }

        /// <summary>
        /// A Curve clip keeps a separate list of key times per channel group and interpolates with a spline, so it is
        /// evaluated on every whole frame (CurveClipNode, EvaluateToSrtBuffer).
        /// </summary>
        private static (float[] KeyTimes, Vector4[][] Values, int Rotations, int Vectors) Curve(ant.CurveAnimationAsset p_Clip)
        {
            var s_Decoded = CurveCodec.Decode(p_Clip);

            var s_Wide = p_Clip.NumRotations + p_Clip.NumVectors;
            var s_Buffer = new float[s_Wide * 4 + p_Clip.NumFloats];

            var s_KeyTimes = Enumerable.Range(0, p_Clip.EndFrame + 1).Select(p_Frame => (float)p_Frame).ToArray();
            var s_Values = new Vector4[s_KeyTimes.Length][];

            for (var s_Frame = 0; s_Frame < s_KeyTimes.Length; ++s_Frame)
            {
                foreach (var s_Group in s_Decoded.Groups)
                    Evaluate(s_Group, s_Frame, s_Buffer);

                // A slot can have a constant and a curve. The game uses the constant.
                for (var i = 0; i < s_Decoded.Consts.Length; ++i)
                    s_Buffer[s_Decoded.ConstSlots[i]] = s_Decoded.Consts[i];

                var s_Row = s_Values[s_Frame] = new Vector4[s_Wide + p_Clip.NumFloats];

                for (var i = 0; i < s_Wide; ++i)
                {
                    var s_Value = new Vector3(s_Buffer[i * 4], s_Buffer[i * 4 + 1], s_Buffer[i * 4 + 2]);
                    s_Row[i] = i < p_Clip.NumRotations ? FromEuler(s_Value) : new Vector4(s_Value, 0);
                }

                for (var i = 0; i < p_Clip.NumFloats; ++i)
                    s_Row[s_Wide + i] = new Vector4(s_Buffer[s_Wide * 4 + i], 0, 0, 0);
            }

            return (s_KeyTimes, s_Values, p_Clip.NumRotations, p_Clip.NumVectors);
        }

        /// <summary>
        /// A key that repeats the time of its neighbour marks a corner, so the spline does not look past it. Between two
        /// corners the value stays that of the first one.
        /// </summary>
        private static void Evaluate(CurveCodec.Group p_Group, int p_Frame, float[] p_Buffer)
        {
            var s_Times = p_Group.KeyTimes;
            var s_Last = s_Times.Length - 1;
            var s_Time = Math.Min(p_Frame, (int)s_Times[s_Last]);
            var s_Key = Math.Max(0, Array.FindLastIndex(s_Times, p_Time => p_Time <= s_Time));
            var s_IsBetweenCorners = s_Key > 0 && s_Key + 1 < s_Last && s_Times[s_Key - 1] == s_Times[s_Key] && s_Times[s_Key + 2] == s_Times[s_Key + 1];

            for (var i = 0; i < p_Group.ChannelSlots.Length; ++i)
            {
                float s_Value;

                if (s_Key == s_Last || s_IsBetweenCorners)
                {
                    s_Value = p_Group.Values[s_Key][i];
                }
                else
                {
                    var s_From = p_Group.Values[s_Key][i];
                    var s_To = p_Group.Values[s_Key + 1][i];
                    var s_HasPrevious = s_Key > 0 && s_Times[s_Key - 1] != s_Times[s_Key];
                    var s_HasNext = s_Key + 1 < s_Last && s_Times[s_Key + 2] != s_Times[s_Key + 1];
                    var s_Before = s_HasPrevious ? p_Group.Values[s_Key - 1][i] : 2 * s_From - s_To;
                    var s_After = s_HasNext ? p_Group.Values[s_Key + 2][i] : 2 * s_To - s_From;
                    var t = (s_Time - s_Times[s_Key]) / (float)(s_Times[s_Key + 1] - s_Times[s_Key]);

                    s_Value = 0.5f * (2 * s_From + (s_To - s_Before) * t
                        + (2 * s_Before - 5 * s_From + 4 * s_To - s_After) * t * t
                        + (3 * s_From - s_Before - 3 * s_To + s_After) * t * t * t);
                }

                p_Buffer[p_Group.ChannelSlots[i]] = s_Value;
            }
        }

        /// <summary>rw::math::vpu::QuaternionFromEulerXYZ.</summary>
        private static Vector4 FromEuler(Vector3 p_Angles)
        {
            var (s_SinX, s_CosX) = MathF.SinCos(p_Angles.X * 0.5f);
            var (s_SinY, s_CosY) = MathF.SinCos(p_Angles.Y * 0.5f);
            var (s_SinZ, s_CosZ) = MathF.SinCos(p_Angles.Z * 0.5f);

            return new Vector4(
                s_CosZ * s_SinX * s_CosY - s_SinZ * s_CosX * s_SinY,
                s_SinZ * s_SinX * s_CosY + s_CosZ * s_CosX * s_SinY,
                s_SinZ * s_CosX * s_CosY - s_CosZ * s_SinX * s_SinY,
                s_SinZ * s_SinX * s_SinY + s_CosZ * s_CosX * s_CosY);
        }
    }
}
