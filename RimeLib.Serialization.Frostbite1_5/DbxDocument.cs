using System.Buffers.Binary;
using System.Text;

namespace RimeLib.Serialization.Frostbite1_5;

public enum DbxValueKind : byte
{
    None = 0,
    Text = 2,
    Bytes = 6,
    Numbers = 7,
    Element = 10,
}

/// <summary>One node of a DBX tree: an element with children, a text, or numbers of one width as they are stored, big-endian.</summary>
public sealed class DbxNode
{
    public required string Tag { get; init; }
    public DbxValueKind Kind { get; init; }
    public Dictionary<string, string> Attributes { get; } = new(0);
    public string Text { get; internal set; } = "";

    /// <summary>The bytes of a number: 1, 2 or 4. The file does not say whether four bytes are a float or an integer.</summary>
    public int Width { get; internal set; }

    public ReadOnlyMemory<byte> Raw { get; internal set; }
    public List<DbxNode> Children { get; } = new(0);

    public string? this[string p_Attribute] => Attributes.GetValueOrDefault(p_Attribute);

    public string? Name => this["name"];
    public string? Reference => this["ref"] is { } s_Ref && s_Ref != "null" && s_Ref.Length > 0 ? s_Ref : null;

    public float[] Floats()
    {
        var s_Values = new float[Width == 4 ? Raw.Length / 4 : 0];
        for (var i = 0; i < s_Values.Length; i++)
            s_Values[i] = BinaryPrimitives.ReadSingleBigEndian(Raw.Span[(4 * i)..]);
        return s_Values;
    }

    public int[] Integers()
    {
        var s_Values = new int[Width == 0 ? 0 : Raw.Length / Width];
        for (var i = 0; i < s_Values.Length; i++)
            s_Values[i] = Width switch
            {
                4 => BinaryPrimitives.ReadInt32BigEndian(Raw.Span[(4 * i)..]),
                2 => BinaryPrimitives.ReadInt16BigEndian(Raw.Span[(2 * i)..]),
                _ => Raw.Span[i],
            };
        return s_Values;
    }
}

/// <summary>
/// Reads Frostbite 1.5's binary DBX, the XML form of a partition. The file has a string table and a tree whose names and
/// attributes are indices into it: a variable-length tag (0 closes the open element), a byte with the kind of the value in its
/// high and the count of attributes in its low four bits, the attributes, then the value.
/// </summary>
public static class DbxReader
{
    private static ReadOnlySpan<byte> Magic => "{binary}"u8;

    public static bool IsBinary(ReadOnlySpan<byte> p_Data) => p_Data.StartsWith(Magic);

    /// <summary>The root element of the file.</summary>
    public static DbxNode Read(byte[] p_Data)
    {
        if (p_Data.Length < 24 || !IsBinary(p_Data))
            throw new InvalidDataException("not a binary DBX");

        var s_Tree = BinaryPrimitives.ReadInt32BigEndian(p_Data.AsSpan(8));
        var s_Count = BinaryPrimitives.ReadInt32BigEndian(p_Data.AsSpan(20));
        var s_Base = 24 + 4 * s_Count;
        if (s_Count < 0 || s_Base > p_Data.Length || s_Tree < s_Base || s_Tree > p_Data.Length)
            throw new InvalidDataException("a DBX header that points outside the file");

        var s_Strings = new string[s_Count];
        for (var i = 0; i < s_Count; i++)
        {
            var s_Rest = p_Data.AsSpan(s_Base + BinaryPrimitives.ReadInt32BigEndian(p_Data.AsSpan(24 + 4 * i)));
            s_Strings[i] = Encoding.Latin1.GetString(s_Rest[..s_Rest.IndexOf((byte)0)]);
        }

        var s_Position = s_Tree;
        int Number()
        {
            int s_Value = 0, s_Shift = 0;
            while (true)
            {
                var s_Byte = p_Data[s_Position++];
                s_Value |= (s_Byte & 127) << s_Shift;
                if (s_Byte < 128)
                    return s_Value;
                s_Shift += 7;
            }
        }

        var s_Root = new DbxNode { Tag = "", Kind = DbxValueKind.Element };
        var s_Open = new Stack<DbxNode>([s_Root]);
        while (s_Position < p_Data.Length)
        {
            var s_Tag = Number();
            if (s_Tag == 0)
            {
                s_Open.Pop();
                if (s_Open.Count <= 1)
                    break;
                continue;
            }

            var s_Flags = p_Data[s_Position++];
            var s_Node = new DbxNode { Tag = s_Strings[s_Tag], Kind = (DbxValueKind)(s_Flags >> 4) };
            for (var i = 0; i < (s_Flags & 15); i++)
            {
                var s_Key = s_Strings[Number()];
                s_Node.Attributes[s_Key] = s_Strings[Number()];
            }

            s_Open.Peek().Children.Add(s_Node);
            switch (s_Node.Kind)
            {
                case DbxValueKind.Element:
                    s_Position++;
                    s_Open.Push(s_Node);
                    break;
                case DbxValueKind.Text:
                    s_Node.Text = s_Strings[Number()];
                    break;
                case DbxValueKind.Numbers or DbxValueKind.Bytes:
                    var s_Length = Number();
                    s_Node.Width = s_Node.Kind == DbxValueKind.Bytes ? 1 : Number();
                    s_Length *= s_Node.Width;
                    s_Node.Raw = p_Data.AsMemory(s_Position, s_Length);
                    s_Position += s_Length;
                    break;
                default:
                    throw new InvalidDataException($"a DBX value of the unknown kind {s_Flags >> 4} at {s_Position}");
            }
        }

        return s_Root.Children.Count > 0 ? s_Root.Children[0] : throw new InvalidDataException("an empty DBX");
    }
}
