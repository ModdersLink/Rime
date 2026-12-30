using System;
using System.IO;
using System.Linq;
using RimeLib.Content.Building;
using Xunit;

namespace RimeLib.Tests.Content
{
    /// <summary>DataPieces keeps the own bytes only and gives the same data back.</summary>
    public class DataPiecesTest
    {
        private static byte[] Noise(int p_Seed, int p_Size)
        {
            var s_Data = new byte[p_Size];
            new Random(p_Seed).NextBytes(s_Data);
            return s_Data;
        }

        private static byte[] Concat(params byte[][] p_Parts) => p_Parts.SelectMany(p_Part => p_Part).ToArray();

        private static byte[] Join(byte[] p_Stored, int[] p_Used, byte[][] p_Bases) => DataPieces.Join(p_Stored, p_Index => p_Bases[p_Used[p_Index]]);

        /// <summary>The pieces, each with the place of its base in p_Bases or -1, and the own bytes.</summary>
        private static ((int Base, int Offset, int Size)[] Pieces, byte[] Own) SplitAndCheck(byte[] p_Data, params byte[][] p_Bases)
        {
            var (s_Used, s_AllStored) = DataPieces.Split([p_Data], p_Bases.Length, p_Index => p_Bases[p_Index]);
            Assert.Equal(s_AllStored, DataPieces.Split([p_Data], p_Bases.Length, p_Index => p_Bases[p_Index]).Stored);
            if (s_AllStored[0] is not { } s_Stored)
                return ([(-1, 0, p_Data.Length)], p_Data);

            Assert.Equal(p_Data, Join(s_Stored, s_Used, p_Bases));
            using var s_Reader = new BinaryReader(new MemoryStream(s_Stored));
            var s_Pieces = Enumerable.Range(0, s_Reader.ReadInt32())
                .Select(_ => (s_Reader.ReadInt32() is >= 0 and var s_Base ? s_Used[s_Base] : -1, s_Reader.ReadInt32(), s_Reader.ReadInt32())).ToArray();
            return (s_Pieces, s_Reader.ReadBytes(s_Stored.Length));
        }

        [Fact]
        public void KeepsOnlyOwnBytes()
        {
            byte[] s_First = Noise(1, 5000), s_Second = Noise(2, 5000), s_Own = Noise(3, 300);

            var s_Data = Concat(s_First[701..2201], s_Own, s_Second[..999], s_First[3003..4003]);
            var s_Result = SplitAndCheck(s_Data, s_First, s_Second);

            Assert.Equal(s_Own, s_Result.Own);
            Assert.Equal([(0, 701, 1500), (-1, 0, 300), (1, 0, 999), (0, 3003, 1000)], s_Result.Pieces);
        }

        /// <summary>Several data that share bases give the same as each one alone, and one without a part stays out.</summary>
        [Fact]
        public void SplitsSeveral()
        {
            byte[][] s_Bases = [Noise(1, 5000), Noise(2, 5000), Noise(3, 5000)];
            byte[][] s_Data = [s_Bases[2][100..900], Noise(4, 700), Concat(s_Bases[0][..500], Noise(5, 100), s_Bases[2][3000..])];

            var (s_Used, s_Stored) = DataPieces.Split(s_Data, 3, p_Index => s_Bases[p_Index]);

            Assert.Equal([0, 2], s_Used);
            Assert.Null(s_Stored[1]);
            Assert.Equal(s_Data[0], Join(s_Stored[0]!, s_Used, s_Bases));
            Assert.Equal(s_Data[2], Join(s_Stored[2]!, s_Used, s_Bases));
        }

        /// <summary>Two bases have the same part, and one of them has all of the data.</summary>
        [Fact]
        public void TakesFewBases()
        {
            var s_Data = Noise(1, 4000);
            var s_Result = SplitAndCheck(s_Data, s_Data[..3000], Concat(Noise(2, 77), s_Data), s_Data[2000..]);

            Assert.Equal([(1, 77, 4000)], s_Result.Pieces);
            Assert.Empty(s_Result.Own);
        }

        [Fact]
        public void FindsRepeatedParts()
        {
            var s_Part = Noise(1, 200);
            var s_Result = SplitAndCheck(Concat(s_Part, Noise(2, 100), s_Part), Concat(Noise(3, 50), s_Part));

            Assert.Equal(100, s_Result.Own.Length);
        }

        /// <summary>The data has a long part of a base, and a piece from its middle once more at another place.</summary>
        [Fact]
        public void FindsPieceOfLongPart()
        {
            var s_Part = Noise(1, 5000);
            var s_Result = SplitAndCheck(Concat(s_Part, Noise(2, 100), s_Part[2001..2301], Noise(3, 100)), s_Part);

            Assert.Equal(200, s_Result.Own.Length);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(31)]
        [InlineData(5000)]
        public void KeepsDataThatNoBaseHas(int p_Size)
        {
            var s_Data = Noise(1, p_Size);
            Assert.Equal(s_Data, SplitAndCheck(s_Data, Noise(2, 5000), [], new byte[10]).Own);
        }

        /// <summary>Zeros are at many places, and an own part next to them must not get lost.</summary>
        [Fact]
        public void KeepsZeros()
        {
            var s_Data = Concat(new byte[3000], Noise(1, 500), new byte[3000]);
            SplitAndCheck(s_Data, new byte[8000], Noise(1, 500));
        }
    }
}
