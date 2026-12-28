using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using RimeLib.Animation.EA.GenericData;
using RimeLib.Animation.Frostbite2_0;
using RimeLib.Animation.Frostbite2_0.EA.Compression.Curve;
using RimeLib.Animation.Frostbite2_0.EA.Compression.Vbr;
using Rimelib.Animation.Frostbite2_0.Frostbite;
using Xunit;

namespace RimeLib.Tests.Animation
{
    /// <summary>
    /// The CURV and VBR codecs on synthetic clips. The real proof is <c>check_animation_codec *</c>
    /// over BF3's 322 banks, but that needs a game mount; this runs anywhere and pins the two
    /// things these codecs get wrong SILENTLY, because neither failure changes an array's length:
    ///
    ///   CURV  the group/key/channel walk. Values is key-major and the groups concatenate, so a
    ///         layout read the other way round still produces the right number of floats and puts
    ///         every one of them in the wrong column.
    ///   VBR   the section offsets. The payload is one byte array with six sections in it named
    ///         only by SIZE, and a constant read from the wrong offset is still a valid byte.
    /// </summary>
    public class CurveVbrCodecTest
    {
        /// <summary>Two groups with different key and channel counts, so a walk that assumed one
        /// group -- or assumed both groups share a key count -- cannot pass.</summary>
        private static ant.CurveAnimationAsset MakeCurve()
        {
            var s_Clip = new ant.CurveAnimationAsset
            {
                FPS = 30.0f,
                NumRotations = 2,
                NumVectors = 1,
                NumFloats = 2,
            };

            s_Clip.KeysBlocks.Add(new ant.CurveAnimationAsset__KeysBlock
            {
                NumChannelGroups = 2,
                KeysCount = 7,
            });

            s_Clip.ChannelGroups.Add(new ant.CurveAnimationAsset__ChannelGroup
            {
                NumKeys = 4,
                NumChannels = 3,
            });

            s_Clip.ChannelGroups.Add(new ant.CurveAnimationAsset__ChannelGroup
            {
                NumKeys = 3,
                NumChannels = 2,
            });

            foreach (var s_Time in new ushort[] { 0, 4, 9, 15, 0, 8, 15 })
                s_Clip.Keys.Add(s_Time);

            // Slots 0..13 are 2 rotations and 1 vector (4 each, the last one unused) and 2 scalars;
            // the five animated ones below and the six constants together are all the used ones.
            foreach (var s_Slot in new ushort[] { 0, 5, 9, 2, 12 })
                s_Clip.ChannelOffsets.Add(s_Slot);

            foreach (var s_Slot in new ushort[] { 1, 4, 6, 8, 10, 13 })
                s_Clip.ConstOffsets.Add(s_Slot);

            for (var i = 0; i < 6; i++)
                s_Clip.Consts.Add(i * 0.5f - 1.0f);

            // 4*3 + 3*2 == 18, key-major within each group.
            for (var i = 0; i < 18; i++)
                s_Clip.Values.Add(i * 1.25f);

            return s_Clip;
        }


        [Fact]
        public void CurveGroupsSplitAndRebuildExactly()
        {
            var s_Clip = MakeCurve();
            var s_Decoded = CurveCodec.Decode(s_Clip);

            Assert.Equal(2, s_Decoded.Groups.Count);
            Assert.Equal(14, s_Decoded.SlotCount);

            // The walk, spelled out: group 1 starts at value 12 and key 4, and its channels are
            // the LAST two of ChannelOffsets. An off-by-one group cursor passes every length
            // check and fails exactly here.
            Assert.Equal(new ushort[] { 0, 8, 15 }, s_Decoded.Groups[1].KeyTimes);
            Assert.Equal(new[] { 2, 12 }, s_Decoded.Groups[1].ChannelSlots);
            Assert.Equal(12 * 1.25f, s_Decoded.Groups[1].Values[0][0]);
            Assert.Equal(13 * 1.25f, s_Decoded.Groups[1].Values[0][1]);
            Assert.Equal(17 * 1.25f, s_Decoded.Groups[1].Values[2][1]);

            var s_Values = CurveCodec.EncodeValues(s_Clip, s_Decoded);
            var s_Consts = CurveCodec.EncodeConsts(s_Clip, s_Decoded);

            Assert.Equal(s_Clip.Values.Count, s_Values.Length);
            Assert.Equal(s_Clip.Values, s_Values);
            Assert.Equal(s_Clip.Consts, s_Consts);
        }


        [Fact]
        public void CurveKeysBlockStartsAtAMultipleOfEight()
        {
            var s_Clip = MakeCurve();

            s_Clip.KeysBlocks.Clear();
            s_Clip.KeysBlocks.Add(new ant.CurveAnimationAsset__KeysBlock { NumChannelGroups = 1, KeysCount = 4 });
            s_Clip.KeysBlocks.Add(new ant.CurveAnimationAsset__KeysBlock { NumChannelGroups = 1, KeysCount = 3 });
            s_Clip.Keys = new List<ushort> { 0, 4, 9, 15, 0, 0, 0, 0, 0, 8, 15 };

            var s_Decoded = CurveCodec.Decode(s_Clip);

            Assert.Equal(new ushort[] { 0, 4, 9, 15 }, s_Decoded.Groups[0].KeyTimes);
            Assert.Equal(new ushort[] { 0, 8, 15 }, s_Decoded.Groups[1].KeyTimes);
        }


        [Fact]
        public void CurveIsASplineAndAConstantWinsOverIt()
        {
            var s_Clip = new ant.CurveAnimationAsset { EndFrame = 20, NumVectors = 1 };

            s_Clip.KeysBlocks.Add(new ant.CurveAnimationAsset__KeysBlock { NumChannelGroups = 1, KeysCount = 3 });
            s_Clip.ChannelGroups.Add(new ant.CurveAnimationAsset__ChannelGroup { NumKeys = 3, NumChannels = 2 });
            s_Clip.Keys = new List<ushort> { 0, 10, 20 };
            s_Clip.ChannelOffsets = new List<ushort> { 0, 1 };
            s_Clip.Values = new List<float> { 0, 7, 1, 8, 0, 9 };
            s_Clip.ConstOffsets = new List<ushort> { 1, 2 };
            s_Clip.Consts = new List<float> { 2, 3 };

            var (s_Times, s_Values, _, _) = ClipSampler.Keys(s_Clip);

            Assert.Equal(21, s_Times.Length);
            Assert.Equal(new Vector4(0.625f, 2, 3, 0), s_Values[5][0]);
            Assert.Equal(new Vector4(1, 2, 3, 0), s_Values[10][0]);
        }


        [Fact]
        public void ACurveEditLandsOnExactlyOneValue()
        {
            var s_Clip = MakeCurve();
            var s_Decoded = CurveCodec.Decode(s_Clip);

            s_Decoded.Groups[1].Values[2][1] += 0.25f;

            var s_Values = CurveCodec.EncodeValues(s_Clip, s_Decoded);
            var s_Moved = 0;

            for (var i = 0; i < s_Values.Length; i++)
            {
                if (s_Values[i] != s_Clip.Values[i])
                    s_Moved += 1;
            }

            // One value in, one value out. Byte equality alone cannot tell a writer from a copier;
            // this is the half that can.
            Assert.Equal(1, s_Moved);
            Assert.Equal(17 * 1.25f + 0.25f, s_Values[17]);
        }


        [Fact]
        public void CurveRefusesAShapeTheClipCannotHold()
        {
            var s_Clip = MakeCurve();
            var s_Decoded = CurveCodec.Decode(s_Clip);

            s_Decoded.Groups[0].Values = new[] { new[] { 1.0f, 2.0f, 3.0f } };

            Assert.Throws<InvalidOperationException>(
                () => CurveCodec.EncodeValues(s_Clip, s_Decoded));
        }


        /// <summary>A clip with every section non-empty, so a decoder that forgot one lands in the
        /// wrong place instead of coincidentally landing at zero.</summary>
        private static ant.VbrAnimationAsset MakeVbr()
        {
            var s_Clip = new ant.VbrAnimationAsset
            {
                QuatMin = -1.0f,
                QuatMax = 1.0f,
                TrajMin = -2.0f,
                TrajMax = 2.0f,
                Vec3Min = -2.0f,
                Vec3Max = 2.0f,
                FloatMin = 0.0f,
                FloatMax = 10.0f,
                QuaternionCount = 1,
                Vector3Count = 1,
                FloatCount = 1,
                ConstQuaternionCount = 1,
                ConstVector3Count = 1,
                ConstFloatCount = 2,
                KeyTimeSize = 3,
                NumKeys = 8,
                ConstChanMapSize = 5,
                VectorOffsetSize = 2,
                FloatOffsetSize = 1,
                ConstPaletteSize = 4,
            };

            foreach (var s_Entry in new[] { 0.0f, 0.5f, 1.0f, 0.25f })
                s_Clip.ConstantPalette.Add(s_Entry);

            s_Clip.FrameBlockSizes.Add(6);

            // 3 key-time + 9 constant index + 5 chan map + (4+3+1)*4 bit counts + 2 + 1 + 6 block.
            var s_Length = 3 + 9 + 5 + 8 * 4 + 2 + 1 + 6;

            for (var i = 0; i < s_Length; i++)
                s_Clip.Data.Add((byte)(200 + i));

            // The constant indices, at their own offset: quat xyzw, vec3 xyz, then two scalars.
            var s_Indices = new byte[] { 1, 0, 0, 2, 1, 3, 1, 0, 2 };

            for (var i = 0; i < s_Indices.Length; i++)
                s_Clip.Data[3 + i] = s_Indices[i];

            return s_Clip;
        }


        [Fact]
        public void VbrSectionsAccountForThePayload()
        {
            var s_Clip = MakeVbr();
            var s_Sections = VbrCodec.Split(s_Clip);

            Assert.Equal(s_Clip.Data.Count, s_Sections.Accounted);
            Assert.Equal(3, s_Sections.ConstIndices);
            Assert.Equal(9, s_Sections.ConstIndexCount);
            Assert.Equal(8, s_Sections.AnimatedComponents);
            Assert.Equal(3 + 9 + 5, s_Sections.BitCounts);
            Assert.Equal(3 + 9 + 5 + 32, s_Sections.VectorOffsets);
            Assert.Equal(3 + 9 + 5 + 32 + 2 + 1, s_Sections.Blocks);
        }


        [Fact]
        public void VbrRefusesAPayloadTheHeaderDoesNotAccountFor()
        {
            var s_Clip = MakeVbr();
            s_Clip.Data.Add(0);

            Assert.Throws<InvalidOperationException>(() => VbrCodec.Split(s_Clip));
        }


        [Fact]
        public void VbrConstantsDecodeThroughTheClipsOwnRange()
        {
            var s_Values = VbrCodec.DecodeConstants(MakeVbr());

            // Indices 1,0,0,2 through the quaternion window [-1,1]: 0.5 -> 0, 0 -> -1, 1 -> 1.
            Assert.Equal(new[] { 0.0f, -1.0f, -1.0f, 1.0f }, new[]
            {
                s_Values[0], s_Values[1], s_Values[2], s_Values[3],
            });

            // Indices 1,3,1 through the vector window [-2,2].
            Assert.Equal(new[] { 0.0f, -1.0f, 0.0f }, new[]
            {
                s_Values[4], s_Values[5], s_Values[6],
            });

            // Indices 0,2 through the scalar window [0,10].
            Assert.Equal(new[] { 0.0f, 10.0f }, new[] { s_Values[7], s_Values[8] });
        }


        [Fact]
        public void VbrConstantsReEncodeToTheSameBytes()
        {
            var s_Clip = MakeVbr();
            var s_Values = VbrCodec.DecodeConstants(s_Clip);
            var s_Data = VbrCodec.EncodeConstants(s_Clip, s_Values, out var s_Approx, out var s_Err);

            Assert.Equal(0, s_Approx);
            Assert.Equal(0.0, s_Err);
            Assert.Equal(s_Clip.Data, new List<byte>(s_Data));
        }


        [Fact]
        public void AVbrConstantEditMovesExactlyOneByte()
        {
            var s_Clip = MakeVbr();
            var s_Values = VbrCodec.DecodeConstants(s_Clip);

            // A value the palette already carries, so the write is an index change and not a snap.
            s_Values[5] = 2.0f;

            var s_Data = VbrCodec.EncodeConstants(s_Clip, s_Values, out var s_Approx, out _);
            var s_Moved = 0;

            for (var i = 0; i < s_Data.Length; i++)
            {
                if (s_Data[i] != s_Clip.Data[i])
                    s_Moved += 1;
            }

            Assert.Equal(0, s_Approx);
            Assert.Equal(1, s_Moved);
            Assert.Equal(2, s_Data[3 + 5]);

            // And the frame blocks came through untouched.
            var s_Sections = VbrCodec.Split(s_Clip);

            for (var i = s_Sections.Blocks; i < s_Data.Length; i++)
                Assert.Equal(s_Clip.Data[i], s_Data[i]);
        }


        /// <summary>A constant rotation and a float with two coefficients, packed by hand.</summary>
        [Fact]
        public void VbrBlockDecodesFromItsBits()
        {
            var s_Clip = new ant.VbrAnimationAsset
            {
                EndFrame = 7,
                QuatMin = -1,
                QuatMax = 1,
                FloatMax = 10,
                Dct = 4,
                FloatCount = 1,
                ConstQuaternionCount = 1,
                NumKeys = 8,
                ConstChanMapSize = 3,
                ConstPaletteSize = 2,
                Flags = (ushort)(VbrFlags.NoKeyTimes | VbrFlags.FastBitDecoder),
                ConstantPalette = new List<float> { 0.5f, 1 },
                FrameBlockSizes = new List<ushort> { 5 },
                Data = new List<byte> { 0, 0, 0, 1, 0, 1, 1, 0x34, 0, 0, 0, 0xFF, 0xFF, 0xFF, 0x05, 0xC7 },
            };

            var (_, s_Values, s_Rotations, _) = ClipSampler.Keys(s_Clip);

            Assert.Equal(1, s_Rotations);

            // The coefficients are 12 and -5.
            var s_First = 12 * (256 * 0.2f * 4 * MathF.Log(2) + 1) * 4 / 32768;
            var s_Second = -5 * (256 * 0.2f * 4 * MathF.Log(3) + 1) * 4 / 32768;

            for (var i = 0; i < 8; i++)
            {
                var s_Value = 0.5f + s_First * 0.125f + s_Second * 0.25f * MathF.Cos((i + 0.5f) * MathF.PI / 8);

                Assert.Equal(new Vector4(0, 0, 0, 1), s_Values[i][0]);
                Assert.Equal(10 * s_Value, s_Values[i][1].X, 4);
            }
        }


        [Theory]
        [InlineData(3, false)]
        [InlineData(8, false)]
        [InlineData(300, true)]
        public void VbrKeysSurviveTheWriter(int p_Keys, bool p_HasGaps)
        {
            var s_Times = Enumerable.Range(0, p_Keys).Select(i => (float)(p_HasGaps && i > 270 ? i + 400 : i)).ToArray();
            var s_Values = s_Times.Select(p_Time => new[]
            {
                Quaternion.CreateFromYawPitchRoll(p_Time * 0.05f, 0.3f, 0).AsVector4(),
                new Vector4(1, 2, 3, 0),
                new Vector4(MathF.Sin(p_Time * 0.2f), p_Time * 0.01f, -2, 0),
                new Vector4(MathF.Cos(p_Time * 0.1f) * 40, 0, 0, 0),
            }).ToArray();

            var s_Clip = new ant.VbrAnimationAsset();
            ClipWriter.Write(s_Clip, s_Times, s_Values, 1, 2);

            var (s_Read, s_Back, s_Rotations, s_Vectors) = ClipSampler.Keys(s_Clip);

            Assert.Equal((s_Times.Last(), 1, 2), (s_Clip.EndFrame, s_Rotations, s_Vectors));
            Assert.Equal(s_Times, s_Read);

            for (var i = 0; i < p_Keys; i++)
            {
                Assert.True(Vector4.Distance(s_Values[i][0], s_Back[i][0]) < 0.003f, $"rotation of key {i}");
                Assert.True(Vector4.Distance(s_Values[i][1], s_Back[i][1]) < 1e-5f, $"constant vector of key {i}");
                Assert.True(Vector4.Distance(s_Values[i][2], s_Back[i][2]) < 0.01f, $"vector of key {i}");
                Assert.True(Vector4.Distance(s_Values[i][3], s_Back[i][3]) < 0.05f, $"float of key {i}");
            }
        }


        [Fact]
        public void AClipKeepsItsFieldsThroughItsRecord()
        {
            var s_Layouts = AntLayouts.Create();
            var s_Record = Instance.Create(s_Layouts["VbrAnimationAsset"]);
            s_Record["__base"] = Instance.Create(s_Layouts["AnimationAsset"]);

            var s_Clip = MakeVbr();
            s_Clip.EndFrame = 7;
            s_Clip.Additive = true;
            ClipRecord.Write(s_Clip, s_Record);

            var s_Back = ClipRecord.Read(s_Record) as ant.VbrAnimationAsset;

            Assert.NotNull(s_Back);
            Assert.True(s_Back.Additive);
            Assert.Equal((s_Clip.EndFrame, s_Clip.QuatMin, s_Clip.NumKeys), (s_Back.EndFrame, s_Back.QuatMin, s_Back.NumKeys));
            Assert.Equal(s_Clip.Data, s_Back.Data);
            Assert.Equal(s_Clip.FrameBlockSizes, s_Back.FrameBlockSizes);
        }
    }
}
