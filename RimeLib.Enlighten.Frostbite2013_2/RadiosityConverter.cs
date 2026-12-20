using System;
using System.IO;
using System.Linq;
using RimeLib.Enlighten.Frostbite2013_2.Frostbite;
using RimeLib.IO;

namespace RimeLib.Enlighten.Frostbite2013_2;

/// <summary>
/// Makes the data Enlighten solves live radiosity from, as Frostbite 2013.2 has it, what the older Enlighten in
/// Frostbite 2 reads. Both solve the same way; what differs is how it is packed.
/// </summary>
public static class RadiosityConverter
{
    private const uint c_RadiosityMagic = 0x47534547, c_RadiosityVersion = 30;
    private const uint c_WorkspaceMagic = 0x57494547;
    private const uint c_TreeMagic = 0x47444547;
    private const uint c_ProbesMagic = 0x48534547, c_ProbesVersion = 16, c_OldProbesVersion = 10;
    private const int c_VisibilityVersion = 4;

    private const int c_BucketSize = 16, c_ProbeSize = 16, c_GuidSize = 16;

    /// <summary>Frostbite 2's header of an input workspace has the system's GUID and its own size, which the newer one lacks.</summary>
    private const int c_WorkspaceHeader = 0x80, c_OldWorkspaceHeader = 0x90;

    private const ushort c_Culled = 0xFFFF;

    /// <summary>
    /// What a probe sees of the sky is a share of the sphere in the newer Enlighten, with its first moment, and the
    /// coefficients of spherical harmonics in the older: the whole sphere's integral of each function over its value.
    /// </summary>
    private const float c_Base = 3.5449077f, c_Direction = 6.1399603f;

    /// <summary>The system as a Frostbite 2 resource.</summary>
    public static Frostbite2_0.EnlightenSystem System(EnlightenRadiosity.System p_System)
    {
        Check(p_System.Visibility, 0x53564547, c_VisibilityVersion, "visibility");
        var s_Radiosity = Radiosity(p_System.Radiosity, out var s_Budget);
        // The newer one has the size of its solver's memory where the older has the budget; after the number of pixels
        // it has the resolution of the environment, then whether the light has directions.
        var (s_Environment, s_Directional) = (Int(p_System.MetaData, 0x24), Int(p_System.MetaData, 0x28));

        return new Frostbite2_0.EnlightenSystem
        {
            MetaData = Frostbite2_0.EnlightenSystem.MetaDataOf(p_System.MetaData, s_Budget, s_Environment, s_Directional),
            Radiosity = s_Radiosity,
            InputWorkspace = InputWorkspace(p_System.InputWorkspace, p_System.MetaData.AsSpan(0, c_GuidSize)),
            Visibility = p_System.Visibility,
            Materials = p_System.Materials,
            Shaders = p_System.Shaders,
            BoundingBox = p_System.BoundingBox,
            AtlasX = p_System.AtlasX,
            AtlasY = p_System.AtlasY,
            InputSystems = p_System.InputSystems,
        };
    }

    /// <summary>
    /// How much of each point's light reaches each pixel. The newer Enlighten keeps the square root of it in four bits,
    /// the older keeps it in eight and all pixels of a bucket take a multiple of sixteen points.
    /// </summary>
    public static byte[] Radiosity(byte[] p_Data, out int p_MaxBudget)
    {
        Check(p_Data, c_RadiosityMagic, c_RadiosityVersion, "radiosity");
        var (s_Buckets, s_Systems) = (Int(p_Data, 8), Int(p_Data, 12));
        var (s_Width, s_Height) = (Short(p_Data, 16), Short(p_Data, 18));

        var s_Guids = 32 + s_Buckets * c_BucketSize;
        // Which of its eight neighbours each two by two pixels are smoothed with, after a number per system the older
        // has none of. One smoothed with pixels that do not exist has next to no directionality, which the light is
        // divided by: it glows.
        var s_Neighbours = s_Guids + s_Systems * c_GuidSize + Aligned(s_Systems * sizeof(int));
        var s_System = new Frostbite2_0.RadiositySystem(s_Systems, s_Width, s_Height, Int(p_Data, 24), Int(p_Data, 28),
            p_Data.AsSpan(s_Guids, s_Systems * c_GuidSize).ToArray(), p_Data.AsSpan(s_Neighbours, s_Width / 2 * (s_Height / 2)).ToArray(),
            [.. Enumerable.Range(0, s_Buckets).Select(i => Bucket(p_Data, 32 + i * c_BucketSize, s_Systems))]);

        p_MaxBudget = s_System.Buckets.Select(p_B => p_B.Budget).DefaultIfEmpty().Max();
        return s_System.Serialize();
    }

    /// <summary>A bucket of pixels, its points made a multiple of the older solver's lanes by points that weigh nothing.</summary>
    private static Frostbite2_0.RadiositySystem.Bucket Bucket(byte[] p_Data, int p_At, int p_Systems)
    {
        var (s_Pixels, s_Quads, s_Budget) = (Short(p_Data, p_At), Short(p_Data, p_At + 2), Short(p_Data, p_At + 4));
        var (s_Small, s_BucketSystems, s_Cached) = (p_Data[p_At + 6] != 0, Short(p_Data, p_At + 8), Short(p_Data, p_At + 10));
        if (s_BucketSystems != p_Systems || s_Cached != 0)
            throw new NotSupportedException($"a bucket of {s_BucketSystems} systems in a system of {p_Systems}, {s_Cached} cached");

        var s_Data = p_At + Int(p_Data, p_At + 12);
        var s_Points = s_Data + 2 * s_Budget;
        var s_Counts = s_Data + 4 * s_Budget;
        var s_Directions = Aligned(s_Data + 4 * s_Budget + 2 * p_Systems);
        var s_Factors = s_Directions + s_Budget * s_Quads;
        var s_Atlas = (s_Factors + (s_Pixels * s_Budget >> (s_Small ? 1 : 0)) + 3) & ~3;

        const int c_Lanes = Frostbite2_0.RadiositySystem.Lanes;
        const byte c_Zero = Frostbite2_0.RadiositySystem.Zero;
        var s_OldBudget = (s_Budget + c_Lanes - 1) / c_Lanes * c_Lanes;
        var s_Added = s_OldBudget - s_Budget;

        var s_Weights = new byte[s_Pixels * s_OldBudget];
        Array.Fill(s_Weights, c_Zero);
        for (var s_Pixel = 0; s_Pixel < s_Pixels; ++s_Pixel)
        {
            for (var s_Point = 0; s_Point < s_Budget; ++s_Point)
            {
                var s_Index = s_Pixel * s_Budget + s_Point;
                float s_Factor;
                if (s_Small)
                {
                    var s_Root = (p_Data[s_Factors + s_Index / 2] >> (s_Index % 2 * 4) & 15) / 15.0f;
                    s_Factor = s_Root * s_Root;
                }
                else
                    s_Factor = p_Data[s_Factors + s_Index] / 255.0f;

                s_Weights[s_Pixel * s_OldBudget + s_Point] = (byte)(c_Zero + (int)MathF.Round(s_Factor * c_Zero));
            }
        }

        var s_QuadDirections = new byte[s_Quads * s_OldBudget];
        for (var s_Quad = 0; s_Quad < s_Quads; ++s_Quad)
            p_Data.AsSpan(s_Directions + s_Quad * s_Budget, s_Budget).CopyTo(s_QuadDirections.AsSpan(s_Quad * s_OldBudget));

        var s_PointCounts = p_Data.AsSpan(s_Counts, 2 * p_Systems).ToArray();
        // The points added weigh nothing. They have to be counted to a system for the solver to clear what it has of them.
        if (s_Added != 0)
            BitConverter.TryWriteBytes(s_PointCounts.AsSpan(2 * p_Systems - 2), (ushort)(Short(s_PointCounts, 2 * p_Systems - 2) + s_Added));

        return new Frostbite2_0.RadiositySystem.Bucket(s_Pixels, s_Quads, s_OldBudget, s_Weights, s_QuadDirections,
            Padded(p_Data.AsSpan(s_Data, 2 * s_Budget), 2 * s_OldBudget), Padded(p_Data.AsSpan(s_Points, 2 * s_Budget), 2 * s_OldBudget),
            p_Data.AsSpan(s_Atlas + 4 * s_Pixels, 4 * s_Quads).ToArray(), p_Data.AsSpan(s_Atlas, 4 * s_Pixels).ToArray(), s_PointCounts);
    }

    private static byte[] Padded(ReadOnlySpan<byte> p_Bytes, int p_Length)
    {
        var s_Padded = new byte[p_Length];
        p_Bytes.CopyTo(s_Padded);
        return s_Padded;
    }

    /// <summary>The points that are lit: the same arrays after a longer header.</summary>
    public static byte[] InputWorkspace(byte[] p_Data, ReadOnlySpan<byte> p_System)
    {
        if (UInt(p_Data, 0x20) != c_WorkspaceMagic)
            throw new InvalidDataException($"an input workspace of {UInt(p_Data, 0x20):X8}");

        const int c_Longer = c_OldWorkspaceHeader - c_WorkspaceHeader;
        var s_Data = new byte[p_Data.Length + c_Longer];
        p_Data.AsSpan(0, 0x20).CopyTo(s_Data);
        p_System.CopyTo(s_Data.AsSpan(0x20));
        BitConverter.TryWriteBytes(s_Data.AsSpan(0x30), c_WorkspaceMagic);
        BitConverter.TryWriteBytes(s_Data.AsSpan(0x34), s_Data.Length);

        // The numbers of samples, of clusters and of clusters with the tree's, then seven offsets, then the most quads of a group.
        for (var i = 0; i < 11; ++i)
            BitConverter.TryWriteBytes(s_Data.AsSpan(0x38 + 4 * i), Int(p_Data, 0x24 + 4 * i) + (i is >= 3 and <= 9 ? c_Longer : 0));
        // No cache of bounced light, as in all of Frostbite 2's; then the number, the offset and the size of the tree's ranges.
        BitConverter.TryWriteBytes(s_Data.AsSpan(0x80), Int(p_Data, 0x6C));
        BitConverter.TryWriteBytes(s_Data.AsSpan(0x84), Int(p_Data, 0x70) + c_Longer);
        BitConverter.TryWriteBytes(s_Data.AsSpan(0x88), Int(p_Data, 0x74));
        p_Data.AsSpan(c_WorkspaceHeader).CopyTo(s_Data.AsSpan(c_OldWorkspaceHeader));

        var s_Tree = Int(s_Data, 0x38 + 4 * 9);
        if (UInt(s_Data, s_Tree) != c_TreeMagic)
            throw new InvalidDataException($"an input tree of {UInt(s_Data, s_Tree):X8}");
        BitConverter.TryWriteBytes(s_Data.AsSpan(s_Tree + 4), 1);
        return s_Data;
    }

    /// <summary>How much of each point's light reaches each probe: the same numbers in another order, and what it sees of the sky.</summary>
    public static byte[] Probes(byte[] p_Data)
    {
        Check(p_Data, c_ProbesMagic, c_ProbesVersion, "probe set");
        var (s_Probes, s_Systems, s_Order, s_SkyOrder) = (Int(p_Data, 8), Short(p_Data, 12), p_Data[14], p_Data[15]);
        if (s_Order != 4 || s_SkyOrder != 4)
            throw new NotSupportedException($"probes of {s_Order} and {s_SkyOrder} coefficients");

        var s_Stream = new MemoryStream();
        using var s_Writer = new RimeWriter(s_Stream);
        foreach (var s_Value in new[] { (int)c_ProbesMagic, (int)c_OldProbesVersion, s_Probes, s_Systems })
            s_Writer.Write(s_Value);
        Pad(s_Writer, s_Probes * c_ProbeSize);
        Copy(s_Writer, p_Data.AsSpan(16 + s_Probes * c_ProbeSize, s_Systems * c_GuidSize));
        // The solver keeps its pointers to the systems' light here.
        Pad(s_Writer, Aligned(s_Systems * sizeof(int)));

        for (var i = 0; i < s_Probes; ++i)
        {
            var s_At = 16 + i * c_ProbeSize;
            var (s_Budget, s_Culled) = (Short(p_Data, s_At), Short(p_Data, s_At + 6) == c_Culled);
            if (!s_Culled && Short(p_Data, s_At + 4) != s_Systems)
                throw new NotSupportedException($"a probe of {Short(p_Data, s_At + 4)} systems in a set of {s_Systems}");

            Pad(s_Writer, Aligned((int)s_Writer.Position) - (int)s_Writer.Position);
            var s_Start = (int)s_Writer.Position;
            if (s_Culled)
                // One inside a wall, which no set solves: the newer has nothing for it, the older that it does not see the sky.
                Pad(s_Writer, sizeof(float) * s_SkyOrder + 2 * s_Systems);
            else
            {
                var s_Data = s_At + Int(p_Data, s_At + 12);
                var s_Sky = s_Data + Aligned(4 * s_Budget) + 2 * s_Order;
                var s_Points = s_Sky + sizeof(float) * s_SkyOrder;
                Copy(s_Writer, p_Data.AsSpan(s_Data, s_Sky - s_Data));
                Copy(s_Writer, p_Data.AsSpan(s_Points, 2 * s_Budget));
                for (var s_Term = 0; s_Term < s_SkyOrder; ++s_Term)
                    s_Writer.Write(BitConverter.ToSingle(p_Data, s_Sky + sizeof(float) * s_Term) * (s_Term == 0 ? c_Base : c_Direction));
                Copy(s_Writer, p_Data.AsSpan(s_Points + 2 * s_Budget, 2 * s_Systems));
            }

            var s_End = s_Writer.Position;
            s_Writer.Seek(s_At, SeekOrigin.Begin);
            s_Writer.Write(s_Budget);
            s_Writer.Write(BitConverter.ToSingle(p_Data, s_At + 8));
            s_Writer.Write(s_Culled ? (int)c_Culled : 0);
            s_Writer.Write(s_Start - s_At);
            s_Writer.Seek(s_End, SeekOrigin.Begin);
        }

        Pad(s_Writer, Aligned((int)s_Writer.Position) - (int)s_Writer.Position);
        s_Writer.Flush();
        return s_Stream.ToArray();
    }

    private static void Check(byte[] p_Data, uint p_Magic, int p_Version, string p_What) => Check(p_Data, p_Magic, (uint)p_Version, p_What);

    private static void Check(byte[] p_Data, uint p_Magic, uint p_Version, string p_What)
    {
        if (UInt(p_Data, 0) != p_Magic || UInt(p_Data, 4) != p_Version)
            throw new NotSupportedException($"{p_What} data of version {UInt(p_Data, 4)} ({UInt(p_Data, 0):X8}), not {p_Version}");
    }

    private static void Copy(RimeWriter p_Writer, ReadOnlySpan<byte> p_Bytes) => p_Writer.Write(p_Bytes.ToArray());

    private static void Pad(RimeWriter p_Writer, int p_Count) => p_Writer.WriteNullBytes((uint)p_Count);

    private static int Aligned(int p_Value) => (p_Value + 15) & ~15;

    private static int Int(byte[] p_Data, int p_At) => BitConverter.ToInt32(p_Data, p_At);

    private static uint UInt(byte[] p_Data, int p_At) => BitConverter.ToUInt32(p_Data, p_At);

    private static int Short(byte[] p_Data, int p_At) => BitConverter.ToUInt16(p_Data, p_At);
}
