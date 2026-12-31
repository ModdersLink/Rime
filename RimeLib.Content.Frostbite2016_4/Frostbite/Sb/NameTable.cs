using System.Text;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2016_4.Frostbite.Sb;

/// <summary>The Huffman coded bundle names of a toc. A name is addressed by the bit it starts at.</summary>
internal sealed class NameTable
{
    private readonly uint[] m_Bits;
    private readonly int[] m_Nodes;

    public NameTable(RimeReader p_Reader, uint p_BitsOffset, uint p_BitsCount, uint p_NodesOffset, uint p_NodesCount)
    {
        p_Reader.Seek(p_BitsOffset, SeekOrigin.Begin);
        m_Bits = new uint[p_BitsCount];
        for (var i = 0; i < m_Bits.Length; ++i)
            m_Bits[i] = p_Reader.ReadUInt32();

        p_Reader.Seek(p_NodesOffset, SeekOrigin.Begin);
        m_Nodes = new int[p_NodesCount];
        for (var i = 0; i < m_Nodes.Length; ++i)
            m_Nodes[i] = p_Reader.ReadInt32();
    }

    public string Read(uint p_Bit)
    {
        var s_Name = new StringBuilder();

        while (true)
        {
            // The root is the last pair. A negative node is a character, stored inverted.
            var s_Node = m_Nodes.Length / 2 - 1;
            while (s_Node >= 0)
            {
                var s_Bit = m_Bits[p_Bit >> 5] >> (int)(p_Bit & 31) & 1;
                s_Node = m_Nodes[s_Node * 2 + (int)s_Bit];
                ++p_Bit;
            }

            if (s_Node == -1)
                return s_Name.ToString();

            s_Name.Append((char)~s_Node);
        }
    }
}
