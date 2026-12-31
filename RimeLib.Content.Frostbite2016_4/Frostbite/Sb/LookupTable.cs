using System.Text;
using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Frostbite2016_4.Frostbite.Sb;

/// <summary>
/// The perfect hash tables through which the engine finds a bundle or a chunk in a toc. A key's hash leads to a value of the
/// table: a negative one is the key's place, inverted, and any other one the seed whose hash is the place. So the entries have
/// to be stored in the order that fits their table.
/// </summary>
public static class LookupTable
{
    private const uint c_Prime = 0x01000193;
    private const uint c_FirstSeed = 0x811C9DC5;
    private const int c_Unused = -1;

    /// <summary>Which seeds to try before entries count as out of order. Most in games are below 100, but one of Battlefield 2042 is 96328.</summary>
    private const int c_MaxKeptSeed = 1 << 20;

    public static byte[] GetKey(GUID p_Id) => p_Id.Id;
    public static byte[] GetKey(string p_Name) => Encoding.UTF8.GetBytes(p_Name.ToLowerInvariant());

    /// <summary>Where a key's entry is. For a key that has none it is that of another one.</summary>
    public static int Find(ReadOnlySpan<int> p_Table, ReadOnlySpan<byte> p_Key) => p_Table[GetPlace(p_Key, c_FirstSeed, p_Table.Length)] switch
    {
        < 0 and var s_Place => ~s_Place,
        var s_Seed => GetPlace(p_Key, (uint)s_Seed, p_Table.Length),
    };

    /// <summary>Makes the table for keys and says where to put their entries. Those already in an order that fits keep it.</summary>
    /// <returns>The table and the index of the key at each place.</returns>
    public static (int[] Table, int[] Order) Create(IReadOnlyList<byte[]> p_Keys)
    {
        var s_Groups = Enumerable.Range(0, p_Keys.Count).ToLookup(p_Index => GetPlace(p_Keys[p_Index], c_FirstSeed, p_Keys.Count));

        return TryKeep(p_Keys, s_Groups) is { } s_Table ? (s_Table, Enumerable.Range(0, p_Keys.Count).ToArray()) : Place(p_Keys, s_Groups);
    }

    private static int[]? TryKeep(IReadOnlyList<byte[]> p_Keys, ILookup<int, int> p_Groups)
    {
        var s_Table = new int[p_Keys.Count];
        Array.Fill(s_Table, c_Unused);

        foreach (var s_Group in p_Groups)
        {
            var s_Indices = s_Group.ToArray();
            if (s_Indices.Length == 1)
            {
                s_Table[s_Group.Key] = ~s_Indices[0];
                continue;
            }

            var s_Seed = 1;
            while (!s_Indices.All(p_Index => GetPlace(p_Keys[p_Index], (uint)s_Seed, p_Keys.Count) == p_Index))
            {
                if (++s_Seed > c_MaxKeptSeed)
                    return null;
            }

            s_Table[s_Group.Key] = s_Seed;
        }

        return s_Table;
    }

    private static (int[] Table, int[] Order) Place(IReadOnlyList<byte[]> p_Keys, ILookup<int, int> p_Groups)
    {
        var s_Table = new int[p_Keys.Count];
        var s_Order = new int[p_Keys.Count];
        Array.Fill(s_Table, c_Unused);
        Array.Fill(s_Order, c_Unused);
        var s_Free = 0;

        // The largest groups first, while there is the most room for them
        foreach (var s_Group in p_Groups.OrderByDescending(p_Group => p_Group.Count()).ThenBy(p_Group => p_Group.Key))
        {
            var s_Indices = s_Group.ToArray();
            if (s_Indices.Length == 1)
            {
                while (s_Order[s_Free] != c_Unused)
                    ++s_Free;

                s_Order[s_Free] = s_Indices[0];
                s_Table[s_Group.Key] = ~s_Free;
                continue;
            }

            if (s_Indices.DistinctBy(p_Index => Convert.ToHexString(p_Keys[p_Index])).Count() != s_Indices.Length)
                throw new InvalidDataException("A toc can't have two entries with the same key.");

            var s_Places = new int[s_Indices.Length];
            for (var s_Seed = 1; ; ++s_Seed)
            {
                for (var i = 0; i < s_Places.Length; ++i)
                    s_Places[i] = GetPlace(p_Keys[s_Indices[i]], (uint)s_Seed, p_Keys.Count);

                if (!s_Places.All(p_Place => s_Order[p_Place] == c_Unused) || s_Places.Distinct().Count() != s_Places.Length)
                    continue;

                for (var i = 0; i < s_Places.Length; ++i)
                    s_Order[s_Places[i]] = s_Indices[i];

                s_Table[s_Group.Key] = s_Seed;
                break;
            }
        }

        return (s_Table, s_Order);
    }

    private static int GetPlace(ReadOnlySpan<byte> p_Key, uint p_Seed, int p_Count)
    {
        var s_Hash = p_Seed;
        foreach (var s_Byte in p_Key)
            s_Hash = unchecked(s_Hash * c_Prime ^ (uint)(sbyte)s_Byte);
        return (int)(s_Hash % c_Prime % (uint)p_Count);
    }
}
