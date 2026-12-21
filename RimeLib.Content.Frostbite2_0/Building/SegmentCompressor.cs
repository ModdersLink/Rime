using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ICSharpCode.SharpZipLib.Zip.Compression;
using ICSharpCode.SharpZipLib.Zip.Compression.Streams;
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
        private const long c_ReadAhead = 256L << 20;

        // A deflater holds a few hundred KB of tables, and a segment is at most 64 KB.
        private static readonly ThreadLocal<Deflater> s_Deflater = new(() => new Deflater(Deflater.BEST_COMPRESSION));

        /// <summary>
        /// Reads each item in turn, deflates ahead, and hands the segments to <paramref name="p_Write"/> in the items' order.
        /// Reading and writing stay on the calling thread. An item read as null has nothing to compress.
        /// </summary>
        public static void Run<T>(IEnumerable<T> p_Items, Func<T, byte[]?> p_Read, Action<T, IReadOnlyList<Segment>?> p_Write)
        {
            var s_Pending = new Queue<(T Item, long Size, Task<Segment>[]? Segments)>();
            var s_Ahead = 0L;
            foreach (var s_Item in p_Items)
            {
                var s_Data = p_Read(s_Item);
                var s_Size = s_Data?.LongLength ?? 0;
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

        private static Task<Segment>[] Start(byte[] p_Data)
        {
            const int c_Size = (int)ZlibRimeReader.c_MaxSegmentSize;
            return Enumerable.Range(0, (int)((p_Data.LongLength + c_Size - 1) / c_Size)).Select(i =>
            {
                var s_Start = i * c_Size;
                var s_Length = System.Math.Min(c_Size, p_Data.Length - s_Start);
                return Task.Run(() => Compress(p_Data, s_Start, s_Length));
            }).ToArray();
        }

        private static Segment Compress(byte[] p_Data, int p_Start, int p_Length)
        {
            var s_Deflated = new MemoryStream();
            var s_Shared = s_Deflater.Value!;
            s_Shared.Reset();
            using (var s_Stream = new DeflaterOutputStream(s_Deflated, s_Shared, 4096))
            {
                s_Stream.Write(p_Data, p_Start, p_Length);
                s_Stream.Finish();
            }

            // A full block that deflating did not shrink is written verbatim, as the game's own
            // builder does. That is also the only shape read back as stored, so a deflated full
            // block of exactly that length would be misread.
            var s_Bytes = s_Deflated.ToArray();
            if (p_Length == ZlibRimeReader.c_MaxSegmentSize && s_Bytes.Length >= p_Length)
                s_Bytes = p_Data.AsSpan(p_Start, p_Length).ToArray();
            return new Segment(s_Bytes, (uint)p_Length);
        }

        /// <summary>One stored segment and the size it inflates to.</summary>
        public readonly record struct Segment(byte[] Data, uint OriginalSize);
    }
}
