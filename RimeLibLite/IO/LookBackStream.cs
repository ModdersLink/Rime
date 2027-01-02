using System;
using System.IO;

namespace RimeLib.IO
{
    /// <summary>
    /// Makes a stream that only reads forward, such as a compressed one, seekable a little way back: the last bytes read
    /// stay in memory, at least as many as <paramref name="p_LookBack"/>.
    /// </summary>
    public sealed class LookBackStream(Stream p_Source, long p_Length, int p_LookBack) : Stream
    {
        private readonly byte[] m_Buffer = new byte[p_LookBack * 2];
        private long m_Start;
        private int m_Filled;

        public override bool CanRead => true;
        public override bool CanSeek => true;
        public override bool CanWrite => false;
        public override long Length => p_Length;
        public override long Position { get; set; }

        public override int Read(byte[] p_Buffer, int p_Offset, int p_Count)
        {
            if (Position < m_Start)
                throw new InvalidOperationException($"Byte {Position} is further back than the {p_LookBack} bytes kept.");

            while (Position >= m_Start + m_Filled)
            {
                if (!Fill())
                    return 0;
            }

            var s_From = (int)(Position - m_Start);
            var s_Count = System.Math.Min(p_Count, m_Filled - s_From);
            Array.Copy(m_Buffer, s_From, p_Buffer, p_Offset, s_Count);
            Position += s_Count;
            return s_Count;
        }

        /// <summary>Reads on, letting go of the older half when the buffer is full; false at the end.</summary>
        private bool Fill()
        {
            if (m_Filled == m_Buffer.Length)
            {
                Array.Copy(m_Buffer, p_LookBack, m_Buffer, 0, p_LookBack);
                m_Start += p_LookBack;
                m_Filled = p_LookBack;
            }

            var s_Read = p_Source.Read(m_Buffer, m_Filled, m_Buffer.Length - m_Filled);
            m_Filled += s_Read;
            return s_Read > 0;
        }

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
