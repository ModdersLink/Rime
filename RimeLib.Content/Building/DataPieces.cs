using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace RimeLib.Content.Building
{
    /// <summary>
    /// Data that is a list of pieces, each a copy of a part of the game's data or of own bytes. A mod stores only the list
    /// and its own bytes. The list is the same for the same data and bases.
    /// </summary>
    public static class DataPieces
    {
        // The base of own bytes.
        private const int c_Own = -1;

        private const int c_BlockSize = 32;

        // A shorter part is not worth its place in the list.
        private const int c_MinSize = 64;

        // Contents that repeat more often, such as zeros, are not looked for. The parts next to them find them.
        private const int c_MaxRepeats = 8;

        private const ulong c_Factor = 0x9E3779B97F4A7C15;

        /// <summary>A part of a base, by its place in the list of bases. Own bytes have their offset in the own bytes.</summary>
        private readonly record struct Piece(int Base, int Offset, int Size);

        private readonly record struct Match(int Start, int Offset, int Size);

        /// <summary>
        /// Finds the parts of the data that are in one of the bases, with as few bases as possible for each data. Returns the
        /// bases that have parts, and for each data the form that a bundle stores, or null when no base has a part of it. A
        /// piece names its base by the place in the returned list. <paramref name="p_ReadBase"/> is called from several
        /// threads, and more than once for a base.
        /// </summary>
        public static (int[] Bases, byte[]?[] Stored) Split(IReadOnlyList<byte[]> p_Data, int p_BaseCount, Func<int, byte[]> p_ReadBase)
        {
            var s_Splitters = p_Data.Select(p_One => new Splitter(p_One)).ToArray();

            for (var s_Left = s_Splitters; s_Left.Length > 0;)
            {
                var s_Blocks = s_Left.Select(p_Splitter => p_Splitter.IndexBlocks()).ToArray();
                var s_Found = new List<Match>[p_BaseCount][];
                // A large base takes tens of megabytes.
                Parallel.For(0, p_BaseCount, new ParallelOptions { MaxDegreeOfParallelism = 8 }, p_Base =>
                {
                    var s_Data = p_ReadBase(p_Base);
                    s_Found[p_Base] = s_Blocks.Select(p_Index => p_Index.FindIn(s_Data, 0)).ToArray();
                });
                s_Left = s_Left.Where((p_Splitter, p_Index) => p_Splitter.Take(s_Found.Select((p_Matches, p_Base) => (p_Base, p_Matches[p_Index])))).ToArray();
            }

            var s_Bases = s_Splitters.SelectMany(p_Splitter => p_Splitter.Bases).Distinct().Order().ToArray();
            return (s_Bases, s_Splitters.Select(p_Splitter => p_Splitter.Write(s_Bases)).ToArray());
        }

        private sealed class Splitter(byte[] p_Data)
        {
            private readonly bool[] m_IsCovered = new bool[p_Data.Length];

            private readonly List<(int Start, Piece Piece)> m_Pieces = new();

            public IEnumerable<int> Bases => m_Pieces.Select(p_Found => p_Found.Piece.Base);

            /// <summary>The parts of the data that no piece has yet.</summary>
            public BlockIndex IndexBlocks() => new(p_Data, m_IsCovered);

            /// <summary>Takes the pieces that make the rest smaller. Returns whether there are new ones.</summary>
            public bool Take(IEnumerable<(int Base, List<Match> Found)> p_Matches)
            {
                if (!Choose(p_Matches))
                    return false;

                // The search takes a part of a base only for its longest match. The data can have a piece of that part at
                // another place too. So the parts that were found are searched as well.
                BlockIndex s_Blocks;
                do
                    s_Blocks = IndexBlocks();
                while (Choose(m_Pieces.AsParallel().AsOrdered().WithDegreeOfParallelism(8)
                    .Select(p_Found => (p_Found.Piece.Base, s_Blocks.FindIn(p_Data.AsSpan(p_Found.Start, p_Found.Piece.Size), p_Found.Piece.Offset))).ToList()));
                return true;
            }

            private bool Choose(IEnumerable<(int Base, List<Match> Found)> p_Matches)
            {
                var s_Count = m_Pieces.Count;

                // Each base that is taken makes the gain of the others smaller or leaves it. So the first one whose gain is
                // still the same is the best.
                var s_Left = new PriorityQueue<List<Match>, (int Loss, int Base)>(p_Matches.GroupBy(p_Match => p_Match.Base, p_Match => p_Match.Found)
                    .Select(p_Base => (Found: p_Base.SelectMany(p_Found => p_Found).ToList(), p_Base.Key))
                    .Select(p_Base => (p_Base.Found, (-Gain(p_Base.Found), p_Base.Key))));
                while (s_Left.TryDequeue(out var s_Found, out var s_Order))
                {
                    var s_Gain = Gain(s_Found);
                    if (s_Gain < c_MinSize)
                        continue;

                    if (s_Gain != -s_Order.Loss)
                        s_Left.Enqueue(s_Found, (-s_Gain, s_Order.Base));
                    else
                        foreach (var s_Match in s_Found)
                            Cover(s_Order.Base, s_Match);
                }

                return m_Pieces.Count > s_Count;
            }

            private int Gain(List<Match> p_Found) => p_Found.Sum(p_Match => m_IsCovered.AsSpan(p_Match.Start, p_Match.Size).Count(false));

            // Another base can already have the first or the last bytes, or some between them.
            private void Cover(int p_Base, Match p_Match)
            {
                var s_End = p_Match.Start + p_Match.Size;
                for (var i = p_Match.Start; i < s_End;)
                {
                    var s_Free = m_IsCovered.AsSpan(i, s_End - i).IndexOf(false);
                    if (s_Free < 0)
                        return;

                    i += s_Free;
                    var s_Size = m_IsCovered.AsSpan(i, s_End - i).IndexOf(true);
                    if (s_Size < 0)
                        s_Size = s_End - i;

                    if (s_Size >= c_MinSize)
                    {
                        m_Pieces.Add((i, new Piece(p_Base, p_Match.Offset + i - p_Match.Start, s_Size)));
                        m_IsCovered.AsSpan(i, s_Size).Fill(true);
                    }

                    i += s_Size;
                }
            }

            /// <summary>The number of pieces, the pieces and the own bytes, or null when all bytes are own ones.</summary>
            public byte[]? Write(int[] p_Bases)
            {
                if (m_Pieces.Count == 0)
                    return null;

                var s_Pieces = new List<Piece>();
                var s_Own = new MemoryStream();
                var s_Position = 0;

                foreach (var (s_Start, s_Piece) in m_Pieces.OrderBy(p_Found => p_Found.Start))
                {
                    AddOwn(s_Start);
                    s_Pieces.Add(s_Piece with { Base = Array.IndexOf(p_Bases, s_Piece.Base) });
                    s_Position = s_Start + s_Piece.Size;
                }

                AddOwn(p_Data.Length);

                var s_Output = new MemoryStream();
                using var s_Writer = new BinaryWriter(s_Output);
                s_Writer.Write(s_Pieces.Count);
                foreach (var (s_Base, s_Offset, s_Size) in s_Pieces)
                {
                    s_Writer.Write(s_Base);
                    s_Writer.Write(s_Offset);
                    s_Writer.Write(s_Size);
                }

                s_Writer.Write(s_Own.ToArray());
                return s_Output.ToArray();

                void AddOwn(int p_End)
                {
                    if (p_End == s_Position)
                        return;

                    s_Pieces.Add(new Piece(c_Own, (int)s_Own.Length, p_End - s_Position));
                    s_Own.Write(p_Data, s_Position, p_End - s_Position);
                }
            }
        }

        /// <summary>
        /// Puts the data together again from the form that a bundle stores. <paramref name="p_ReadBase"/> is called from
        /// several threads.
        /// </summary>
        public static byte[] Join(byte[] p_Stored, Func<int, byte[]> p_ReadBase)
        {
            using var s_Reader = new BinaryReader(new MemoryStream(p_Stored));
            var s_Pieces = new (Piece Piece, int Start)[s_Reader.ReadInt32()];
            var s_Length = 0;
            for (var i = 0; i < s_Pieces.Length; i++)
            {
                s_Pieces[i] = (new Piece(s_Reader.ReadInt32(), s_Reader.ReadInt32(), s_Reader.ReadInt32()), s_Length);
                s_Length += s_Pieces[i].Piece.Size;
            }

            var s_OwnStart = (int)s_Reader.BaseStream.Position;
            var s_Data = new byte[s_Length];
            Parallel.ForEach(s_Pieces.GroupBy(p_Piece => p_Piece.Piece.Base), new ParallelOptions { MaxDegreeOfParallelism = 8 }, p_Base =>
            {
                var s_From = p_Base.Key == c_Own ? p_Stored.AsSpan(s_OwnStart) : p_ReadBase(p_Base.Key);
                foreach (var (s_Piece, s_Start) in p_Base)
                    s_From.Slice(s_Piece.Offset, s_Piece.Size).CopyTo(s_Data.AsSpan(s_Start));
            });
            return s_Data;
        }

        /// <summary>The blocks of the data by a hash that can roll over the bytes of a base.</summary>
        private sealed class BlockIndex
        {
            private static readonly ulong s_LastFactor = Enumerable.Range(0, c_BlockSize).Aggregate(1UL, (p_Product, _) => p_Product * c_Factor);

            private readonly byte[] m_Data;

            // The first block with a hash, and for each block the next one with the same hash.
            private readonly Dictionary<ulong, int> m_First = new();
            private readonly int[] m_Next;

            // Says for nearly every hash without a block that it has none.
            private readonly ulong[] m_IsKnown = new ulong[1 << (c_KnownBits - 6)];
            private const int c_KnownBits = 25;

            /// <summary>Takes the blocks that are not covered yet. Each part of <see cref="c_MinSize"/> has one of them.</summary>
            public BlockIndex(byte[] p_Data, bool[] p_IsCovered)
            {
                m_Data = p_Data;
                m_Next = new int[p_Data.Length / c_BlockSize];
                var s_Counts = new Dictionary<ulong, int>();

                for (var i = m_Next.Length - 1; i >= 0; i--)
                {
                    if (p_IsCovered.AsSpan(i * c_BlockSize, c_BlockSize).Contains(true))
                        continue;

                    var s_Hash = Hash(p_Data, i * c_BlockSize);
                    CollectionsMarshal.GetValueRefOrAddDefault(s_Counts, s_Hash, out _)++;
                    m_Next[i] = m_First.GetValueOrDefault(s_Hash, -1);
                    m_First[s_Hash] = i;
                }

                foreach (var (s_Hash, s_Count) in s_Counts)
                {
                    if (s_Count > c_MaxRepeats)
                        m_First.Remove(s_Hash);
                    else
                    {
                        var s_Slot = Slot(s_Hash);
                        m_IsKnown[s_Slot >> 6] |= 1UL << s_Slot;
                    }
                }
            }

            /// <summary>
            /// The parts of the data that a part of a base has too, in the order of the base.
            /// <paramref name="p_Offset"/> is the place of that part in the base.
            /// </summary>
            public List<Match> FindIn(ReadOnlySpan<byte> p_Part, int p_Offset)
            {
                var s_Matches = new List<Match>();

                for (var i = 0; i + c_BlockSize <= p_Part.Length;)
                {
                    // Goes on byte by byte until a block matches, and then behind the longest match.
                    var s_End = i;
                    for (var s_Hash = Hash(p_Part, i); ; i++)
                    {
                        if (MayHave(s_Hash) && m_First.TryGetValue(s_Hash, out var s_Block))
                            for (; s_Block >= 0; s_Block = m_Next[s_Block])
                                if (MatchAt(p_Part, i, s_Block * c_BlockSize) is var (s_Before, s_After))
                                {
                                    s_Matches.Add(new Match(s_Block * c_BlockSize - s_Before, p_Offset + i - s_Before, s_Before + s_After));
                                    s_End = System.Math.Max(s_End, i + s_After);
                                }

                        if (s_End > i || i + c_BlockSize == p_Part.Length)
                            break;

                        s_Hash = s_Hash * c_Factor + p_Part[i + c_BlockSize] - p_Part[i] * s_LastFactor;
                    }

                    i = System.Math.Max(s_End, i + 1);
                }

                return s_Matches;
            }

            /// <summary>How many bytes before and after both places are the same, or nothing when they are too few.</summary>
            private (int Before, int After)? MatchAt(ReadOnlySpan<byte> p_Part, int p_Offset, int p_Place)
            {
                var s_After = m_Data.AsSpan(p_Place).CommonPrefixLength(p_Part[p_Offset..]);
                if (s_After < c_BlockSize)
                    return null;

                var s_Before = 0;
                while (s_Before < p_Place && s_Before < p_Offset && m_Data[p_Place - s_Before - 1] == p_Part[p_Offset - s_Before - 1])
                    s_Before++;

                return s_Before + s_After < c_MinSize ? null : (s_Before, s_After);
            }

            private static ulong Hash(ReadOnlySpan<byte> p_Data, int p_Offset)
            {
                var s_Hash = 0UL;
                foreach (var s_Byte in p_Data.Slice(p_Offset, c_BlockSize))
                    s_Hash = s_Hash * c_Factor + s_Byte;
                return s_Hash;
            }

            private bool MayHave(ulong p_Hash)
            {
                var s_Slot = Slot(p_Hash);
                return (m_IsKnown[s_Slot >> 6] >> s_Slot & 1) != 0;
            }

            private static int Slot(ulong p_Hash) => (int)(BitOperations.RotateRight(p_Hash, 7) * c_Factor >> (64 - c_KnownBits));
        }
    }
}
