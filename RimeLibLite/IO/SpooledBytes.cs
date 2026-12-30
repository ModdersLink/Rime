using System;
using System.IO;
using Microsoft.Win32.SafeHandles;

namespace RimeLib.IO
{
    /// <summary>
    /// Bytes kept for later in a temporary file rather than on the heap: the system keeps them in its file cache while there
    /// is memory to spare, and only on disk when there is not. A level build holds gigabytes this way until it is written.
    /// The file goes away with the last of its bytes, or with the process.
    /// </summary>
    public sealed class SpooledBytes
    {
        // Smaller ones are kept as they are.
        private const long c_Smallest = 32 << 10;
        private const long c_ReadWhole = 1 << 20;
        private const long c_FileSize = 256L << 20;
        // Larger ones get a file of their own, so their room is back as soon as they are let go.
        private const long c_LargestShared = 8 << 20;

        public const string c_Extension = ".tmp";

        /// <summary>Where the temporary files are.</summary>
        public static string Folder { get; set; } = Path.Combine(Path.GetTempPath(), "Rime");

        private static readonly object s_Lock = new();
        private static SpoolFile? s_Current;
        private static long s_Used;

        private readonly byte[]? m_Memory;
        private readonly SpoolFile? m_File;
        private readonly long m_Offset;

        public long Length { get; }

        public SpooledBytes(byte[] p_Data)
        {
            Length = p_Data.Length;
            (m_File, m_Offset) = Room(Length);
            if (m_File == null)
            {
                m_Memory = p_Data;
                return;
            }

            RandomAccess.Write(m_File.Handle, p_Data, m_Offset);
        }

        /// <summary>The next <paramref name="p_Length"/> bytes of a stream.</summary>
        public SpooledBytes(Stream p_Stream, long p_Length)
        {
            Length = p_Length;
            (m_File, m_Offset) = Room(Length);
            if (m_File == null)
            {
                m_Memory = new byte[p_Length];
                p_Stream.ReadExactly(m_Memory);
                return;
            }

            var s_Buffer = new byte[80 << 10];
            var s_Target = m_Offset;
            for (var s_Left = p_Length; s_Left > 0;)
            {
                var s_Read = p_Stream.Read(s_Buffer, 0, (int)System.Math.Min(s_Left, s_Buffer.Length));
                if (s_Read <= 0)
                    throw new EndOfStreamException();
                RandomAccess.Write(m_File.Handle, s_Buffer.AsSpan(0, s_Read), s_Target);
                s_Target += s_Read;
                s_Left -= s_Read;
            }
        }

        public Stream Open() => Open(0, Length);

        /// <summary>A stream over a part of the bytes, for reading.</summary>
        public Stream Open(long p_Offset, long p_Length)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(p_Offset);
            ArgumentOutOfRangeException.ThrowIfNegative(p_Length);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(p_Offset + p_Length, Length);
            if (m_File == null)
                return new MemoryStream(m_Memory!, (int)p_Offset, (int)p_Length, false);

            // Readers ask for a few bytes at a time.
            var s_Part = new Part(m_File, m_Offset + p_Offset, p_Length);
            if (p_Length > c_ReadWhole)
                return new BufferedStream(s_Part, 64 << 10);

            var s_Data = new byte[p_Length];
            s_Part.ReadExactly(s_Data);
            return new MemoryStream(s_Data, false);
        }

        public byte[] ToArray()
        {
            if (m_File == null)
                return (byte[])m_Memory!.Clone();

            var s_Data = new byte[Length];
            new Part(m_File, m_Offset, Length).ReadExactly(s_Data);
            return s_Data;
        }

        /// <summary>A place for that many bytes; none for a few, or where there is no room for a temporary file.</summary>
        private static (SpoolFile? File, long Offset) Room(long p_Length)
        {
            if (p_Length < c_Smallest)
                return (null, 0);

            try
            {
                if (p_Length > c_LargestShared)
                    return (new SpoolFile(), 0);

                lock (s_Lock)
                {
                    if (s_Current == null || s_Used + p_Length > c_FileSize)
                        (s_Current, s_Used) = (new SpoolFile(), 0);
                    var s_Offset = s_Used;
                    s_Used += (p_Length + 15) & ~15L;
                    return (s_Current, s_Offset);
                }
            }
            catch (Exception s_Exception) when (s_Exception is IOException or UnauthorizedAccessException)
            {
                return (null, 0);
            }
        }

        /// <summary>A temporary file, which goes away with its handle.</summary>
        private sealed class SpoolFile
        {
            public SafeFileHandle Handle { get; }

            public SpoolFile()
            {
                Directory.CreateDirectory(Folder);
                var s_Path = Path.Combine(Folder, $"{Guid.NewGuid():N}{c_Extension}");
                Handle = File.OpenHandle(s_Path, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.Delete, FileOptions.DeleteOnClose);

                // Elsewhere .NET deletes the file itself, which a process that is killed does not do. An open file works without its name.
                if (!OperatingSystem.IsWindows())
                    File.Delete(s_Path);
            }
        }

        /// <summary>A part of a file, for reading, which holds the file.</summary>
        private sealed class Part(SpoolFile p_File, long p_Start, long p_Length) : Stream
        {
            public override bool CanRead => true;
            public override bool CanSeek => true;
            public override bool CanWrite => false;
            public override long Length => p_Length;
            public override long Position { get; set; }

            public override int Read(Span<byte> p_Buffer)
            {
                var s_Count = (int)System.Math.Min(p_Buffer.Length, System.Math.Max(0, p_Length - Position));
                var s_Read = s_Count == 0 ? 0 : RandomAccess.Read(p_File.Handle, p_Buffer[..s_Count], p_Start + Position);
                Position += s_Read;
                return s_Read;
            }

            public override int Read(byte[] p_Buffer, int p_Offset, int p_Count) => Read(p_Buffer.AsSpan(p_Offset, p_Count));

            public override long Seek(long p_Offset, SeekOrigin p_Origin) => Position = p_Offset + p_Origin switch
            {
                SeekOrigin.Begin => 0,
                SeekOrigin.Current => Position,
                _ => p_Length,
            };

            public override void Flush()
            {
            }

            public override void SetLength(long p_Value) => throw new NotSupportedException();
            public override void Write(byte[] p_Buffer, int p_Offset, int p_Count) => throw new NotSupportedException();
        }
    }
}
