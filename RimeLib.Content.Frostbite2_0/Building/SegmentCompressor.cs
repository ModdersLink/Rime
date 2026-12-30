using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2_0.Building
{
    /// <summary>
    /// Compresses payloads as the engine stores them: segments of at most 64 KB, each deflated on its own. The segments
    /// are deflated on every core, and come out the same whatever the number of cores.
    /// </summary>
    internal static class SegmentCompressor
    {
        /// <summary>How much may be read ahead of what is written, so a large bundle does not end up in memory whole.</summary>
        private const long c_ReadAhead = 64L << 20;

        private const int c_SegmentSize = (int)ZlibRimeReader.c_MaxSegmentSize;

        /// <summary>
        /// Reads each item in turn, deflates ahead, and hands the segments to <paramref name="p_Write"/> in the items' order.
        /// Reading and writing stay on the calling thread. An item read as null has nothing to compress.
        /// </summary>
        public static void Run<T>(IEnumerable<T> p_Items, Func<T, Stream?> p_Read, Action<T, IReadOnlyList<Segment>?> p_Write)
        {
            var s_Pending = new Queue<(T Item, long Size, Task<Segment>[]? Segments)>();
            var s_Ahead = 0L;
            foreach (var s_Item in p_Items)
            {
                using var s_Data = p_Read(s_Item);
                var s_Size = s_Data?.Length ?? 0;
                s_Pending.Enqueue((s_Item, s_Size, s_Data == null ? null : Start(s_Data)));
                s_Ahead += s_Size;
                while (s_Ahead > c_ReadAhead)
                    WriteNext();
            }
            while (s_Pending.Count > 0)
                WriteNext();

            void WriteNext()
            {
                var (s_Item, s_Size, s_Segments) = s_Pending.Dequeue();
                p_Write(s_Item, s_Segments?.Select(p_S => p_S.GetAwaiter().GetResult()).ToList());
                s_Ahead -= s_Size;
            }
        }

        /// <summary>The data in the form it is stored: each segment after its size before and after it is compressed.</summary>
        public static byte[] CompressAll(Stream p_Data)
        {
            using var s_Output = new MemoryStream();
            using var s_Writer = new RimeWriter(s_Output);
            Run([p_Data], p_Stream => p_Stream, (_, p_Segments) => BundleManifestBuilder.WriteCompressed(s_Writer, p_Segments!));
            return s_Output.ToArray();
        }

        private static Task<Segment>[] Start(Stream p_Data)
        {
            var s_Segments = new Task<Segment>[(p_Data.Length + c_SegmentSize - 1) / c_SegmentSize];
            for (var i = 0; i < s_Segments.Length; i++)
            {
                var s_Segment = new byte[System.Math.Min(c_SegmentSize, p_Data.Length - (long)i * c_SegmentSize)];
                p_Data.ReadExactly(s_Segment);
                s_Segments[i] = Task.Run(() => Compress(s_Segment));
            }

            return s_Segments;
        }

        private static Segment Compress(byte[] p_Data)
        {
            var s_Deflated = new MemoryStream();
            using (var s_Stream = new ZLibStream(s_Deflated, CompressionLevel.Optimal, true))
                s_Stream.Write(p_Data);

            // A full block that deflating did not shrink is written verbatim, as the game's own
            // builder does. That is also the only shape read back as stored, so a deflated full
            // block of exactly that length would be misread.
            var s_IsStored = p_Data.Length == c_SegmentSize && s_Deflated.Length >= p_Data.Length;
            return new Segment(s_IsStored ? p_Data : s_Deflated.ToArray(), (uint)p_Data.Length);
        }

        /// <summary>One stored segment and the size it inflates to.</summary>
        public readonly record struct Segment(byte[] Data, uint OriginalSize);
    }
}
