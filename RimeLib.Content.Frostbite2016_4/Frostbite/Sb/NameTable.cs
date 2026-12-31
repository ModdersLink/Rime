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

    /// <summary>
    /// Codes names. The code is made as games have it: from the characters in their order, always joining the two rarest nodes
    /// and, of equally rare ones, the oldest.
    /// </summary>
    /// <returns>The coded names, the bit each of them starts at and the nodes of the code.</returns>
    public static (uint[] Bits, uint[] Offsets, int[] Nodes) Write(IReadOnlyList<string> p_Names)
    {
        if (p_Names.Count == 0)
            return ([], [], []);

        var s_Queue = new PriorityQueue<int, (long Count, int Age)>();
        var s_Age = 0;

        foreach (var (s_Character, s_Count) in p_Names.SelectMany(p_Name => p_Name.Append('\0')).CountBy(p_Character => p_Character).OrderBy(p_Pair => p_Pair.Key))
            s_Queue.Enqueue(~s_Character, (s_Count, s_Age++));

        // Without a second character there would be nothing to join
        if (s_Queue.Count == 1)
            s_Queue.Enqueue(~'\0', (0, s_Age++));

        var s_Nodes = new List<int>();
        while (s_Queue.TryDequeue(out var s_First, out var s_FirstRank) && s_Queue.TryDequeue(out var s_Second, out var s_SecondRank))
        {
            s_Nodes.AddRange([s_First, s_Second]);
            s_Queue.Enqueue(s_Nodes.Count / 2 - 1, (s_FirstRank.Count + s_SecondRank.Count, s_Age++));
        }

        var s_Codes = new Dictionary<char, bool[]>();
        void AddCodes(int p_Node, bool[] p_Code)
        {
            if (p_Node < 0)
            {
                s_Codes[(char)~p_Node] = p_Code;
                return;
            }

            AddCodes(s_Nodes[p_Node * 2], [.. p_Code, false]);
            AddCodes(s_Nodes[p_Node * 2 + 1], [.. p_Code, true]);
        }

        AddCodes(s_Nodes.Count / 2 - 1, []);

        var s_Bits = new List<uint>();
        var s_Offsets = new uint[p_Names.Count];
        var s_Bit = 0u;

        for (var i = 0; i < p_Names.Count; ++i)
        {
            s_Offsets[i] = s_Bit;

            foreach (var s_IsSet in p_Names[i].Append('\0').SelectMany(p_Character => s_Codes[p_Character]))
            {
                if ((s_Bit & 31) == 0)
                    s_Bits.Add(0);
                if (s_IsSet)
                    s_Bits[^1] |= 1u << (int)(s_Bit & 31);
                ++s_Bit;
            }
        }

        return ([.. s_Bits], s_Offsets, [.. s_Nodes]);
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
