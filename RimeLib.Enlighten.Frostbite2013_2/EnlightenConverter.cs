using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Rime.Serialization.Types;
using RimeLib.Content.Frostbite;
using RimeLib.Enlighten.Frostbite2013_2.Frostbite;
using RimeLib.Enlighten.Frostbite2_0;
using RimeLib.Frostbite;
using RimeLib.IO;

namespace RimeLib.Enlighten.Frostbite2013_2;

/// <summary>Makes a Frostbite 2013.2 level's indirect light a Frostbite 2 level's, by baked light alone or solved live.</summary>
public class EnlightenConverter : IEnlightenConverter
{
    /// <summary>What a probe holds: red, green and blue, each a direction and a base value, and the sky's visibility.</summary>
    private const int c_ProbeSize = 64;

    /// <summary>The size of a Frostbite 2 probe set before its arrays, and where its pointers to them are.</summary>
    private const int c_SetSize = 0xE0;
    private const uint c_IndirectionPointer = 0xC0;
    private const uint c_PositionsPointer = 0xC8;
    private const uint c_ValidPointer = 0xD0;
    private const uint c_SolvePointer = 0xD8;

    /// <summary>Enlighten's type of a probe set's data, and the sizes of what points to it and of its meta data.</summary>
    private const uint c_ProbeSetData = 5;
    private const int c_RawDataSize = 24, c_ProbeMetaSize = 40;

    /// <summary>How far past its box, in metres, a grid lights what no grid holds.</summary>
    private const float c_Reach = 3.0f;

    /// <summary>The widest gap, in metres, to the grid across from it that a grid lights.</summary>
    private const float c_Gap = 14.0f;

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public IReadOnlyList<ConvertedEnlightenResource>? Convert(ResourceType p_Type, byte[] p_Data, string p_Name, byte[]? p_Light, EngineType p_Target, byte[]? p_Lightmaps = null, bool p_Live = false,
        IEnumerable<PlacedMesh>? p_Placed = null, TextWriter? p_Log = null)
    {
        if (p_Type is not (ResourceType.EnlightenDatabase or ResourceType.EnlightenStaticDatabase) && !(p_Live && p_Type == ResourceType.EnlightenShaderDatabase))
            return null;
        if (p_Target != EngineType.Frostbite2_0)
            throw new NotSupportedException($"light probes are not converted to {p_Target}");
        if (!p_Live && p_Light == null)
            throw new ArgumentNullException(nameof(p_Light), "baked light needs the light at the probes");

        return p_Type switch
        {
            ResourceType.EnlightenDatabase => Database(p_Data, p_Name, p_Light, p_Lightmaps, p_Live, p_Placed ?? [], p_Log),
            ResourceType.EnlightenShaderDatabase => [Shaders(p_Data, p_Name)],
            _ => [Static(p_Data, p_Name, p_Light, p_Live)],
        };
    }

    /// <summary>
    /// The database and its probe sets, each a resource of its own in Frostbite 2. Solved live it has its systems as well,
    /// otherwise the lightmaps given.
    /// </summary>
    private static IReadOnlyList<ConvertedEnlightenResource> Database(byte[] p_Data, string p_Name, byte[]? p_Light, byte[]? p_Lightmaps, bool p_Live, IEnumerable<PlacedMesh> p_Placed, TextWriter? p_Log)
    {
        var s_Source = new EnlightenProbeSets(p_Data);
        var s_Count = s_Source.Sets.Sum(p_S => (long)p_S.ProbeCount);
        if (!p_Live && p_Light!.Length != s_Count * c_ProbeSize)
            throw new InvalidDataException($"the light is of {p_Light.Length / c_ProbeSize} probe(s), '{p_Name}' has {s_Count}");

        var s_Radiosity = p_Live ? new EnlightenRadiosity(p_Data) : null;
        var s_Solved = s_Radiosity is { Baked: false };
        var s_Database = new EnlightenDatabase
        {
            Enabled = true,
            DynamicDataEnable = s_Solved,
            OutputAtlasWidth = s_Source.OutputAtlasWidth,
            OutputAtlasHeight = s_Source.OutputAtlasHeight,
            ProbeCount = (uint)s_Count,
            // Frostbite 2's own end with a zero byte after the probe count.
            TrailingData = [0],
        };

        // The grids Surrounded adds have the probes of one of the source's sets, which its offset tells.
        var s_Solves = !s_Solved ? [] : s_Source.Sets.Zip(s_Radiosity!.ProbeSets).Where(p_S => p_S.First.ProbeCount != 0)
            .ToDictionary(p_S => p_S.First.GlobalOffset, p_S => p_S.Second);
        var s_Resources = new List<ConvertedEnlightenResource>();
        foreach (var s_Set in Surrounded(s_Source.Sets))
        {
            var s_SetName = $"{p_Name}probeset{s_Resources.Count}";
            s_Database.ProbeSetNames.Add(s_SetName);
            s_Resources.Add(!s_Solved ? ProbeSet(s_SetName, s_Set) : LiveProbeSet(s_SetName, s_Set, s_Solves[s_Set.GlobalOffset]));
        }

        string? s_Note = null;
        if (s_Radiosity != null)
        {
            foreach (var s_System in s_Radiosity.Systems)
            {
                var s_SystemName = $"{p_Name}system{s_Database.SystemNames.Count}";
                s_Database.SystemNames.Add(s_SystemName);
                RadiosityConverter.System(s_System).Serialize(out var s_Data);
                s_Resources.Add(new ConvertedEnlightenResource(s_SystemName, ResourceType.EnlightenSystem, s_Data!, null));
            }

            var (s_Placed, s_Unlit) = AddPlacements(s_Database, s_Radiosity, p_Placed);
            s_Note = $"{s_Placed} of {s_Radiosity.Instances.Count} lightmap(s) placed";
            if (s_Unlit > 0)
                p_Log?.WriteLine($"NO LIGHTMAP {p_Name}: {s_Unlit} placed mesh(es) are lit by its light probes");

            foreach (var (s_Uv, s_Bounds) in s_Radiosity.TerrainLightmaps)
                s_Database.TerrainLightMaps.Add(TerrainLightmap(s_Uv, s_Bounds));
        }
        else if (p_Lightmaps != null)
            AddLightmaps(s_Database, p_Lightmaps);
        s_Database.Serialize(out var s_Written);
        s_Resources.Add(new ConvertedEnlightenResource(p_Name, ResourceType.EnlightenDatabase, s_Written!, null, s_Note));
        return s_Resources;
    }

    /// <summary>
    /// A part of the terrain in the atlas. The source places it by the position in the world, Frostbite 2 by the position
    /// within the part's box, from 0 to 1: u = x * T.x + z * T.y and v = x * T.z + z * T.w, and the translation, of both.
    /// </summary>
    public static EnlightenTerrainLightmap TerrainLightmap(float[] p_Transform, float[] p_Bounds)
    {
        var (s_MinX, s_MinZ, s_SizeX, s_SizeZ) = (p_Bounds[0], p_Bounds[1], p_Bounds[2] - p_Bounds[0], p_Bounds[3] - p_Bounds[1]);
        return new EnlightenTerrainLightmap
        {
            // The source has no heights, and Frostbite 2 reads none.
            WorldBoundingBox = new AxisAlignedBox
            {
                min = new Vec3 { x = p_Bounds[0], z = p_Bounds[1] },
                max = new Vec3 { x = p_Bounds[2], z = p_Bounds[3] },
            },
            UVTransform = new Vec4 { x = p_Transform[0] * s_SizeX, y = p_Transform[1] * s_SizeZ, z = p_Transform[2] * s_SizeX, w = p_Transform[3] * s_SizeZ },
            UVTranslation = new Vec2
            {
                x = p_Transform[4] + p_Transform[0] * s_MinX + p_Transform[1] * s_MinZ,
                y = p_Transform[5] + p_Transform[2] * s_MinX + p_Transform[3] * s_MinZ,
            },
        };
    }

    /// <summary>
    /// The instances of baked lightmaps. The source's own are for the textures its radiosity fills, and found by
    /// another hash than Frostbite 2's, which it computes of the GUID and transform as it loads them.
    /// </summary>
    private static void AddLightmaps(EnlightenDatabase p_Database, byte[] p_Lightmaps)
    {
        using var s_Reader = new RimeReader(new MemoryStream(p_Lightmaps));
        p_Database.OutputAtlasWidth = s_Reader.ReadUInt32();
        p_Database.OutputAtlasHeight = s_Reader.ReadUInt32();
        while (s_Reader.Position < s_Reader.Length)
            p_Database.LightMapInstances.Add(new LightMapInstance(s_Reader));
    }

    /// <summary>
    /// Where the meshes placed are in the atlas the systems fill. The source only has hashes of its placements, so a mesh
    /// is found by the hash of its own; one the source has none for stays lit by the probes.
    /// </summary>
    /// <returns>How many of the source's were found, and how many meshes it has none for.</returns>
    private static (int Placed, int Unlit) AddPlacements(EnlightenDatabase p_Database, EnlightenRadiosity p_Radiosity, IEnumerable<PlacedMesh> p_Placed)
    {
        var s_Taken = new HashSet<uint>();
        var s_Unlit = 0;
        foreach (var s_Mesh in p_Placed)
        {
            var s_Key = EnlightenInstanceKey.Candidates(s_Mesh.Mesh, s_Mesh.Transform).Where(p_Radiosity.Instances.ContainsKey).Select(p_K => (uint?)p_K).FirstOrDefault();
            if (s_Key is not { } s_Found || !s_Taken.Add(s_Found))
            {
                ++s_Unlit;
                continue;
            }

            var s_Uv = p_Radiosity.Instances[s_Found].Transform;
            foreach (var s_Transform in Spellings(s_Mesh.Transform))
            {
                using var s_Reader = new RimeReader(new MemoryStream([.. s_Mesh.Mesh, .. MemoryMarshal.AsBytes<float>(s_Transform), .. new byte[c_UvSize]]));
                p_Database.LightMapInstances.Add(new LightMapInstance(s_Reader)
                {
                    UVTransform = new Vec4 { x = s_Uv[0], y = s_Uv[1], z = s_Uv[2], w = s_Uv[3] },
                    UVTranslation = new Vec2 { x = s_Uv[4], y = s_Uv[5] },
                });
            }
        }

        return (s_Taken.Count, s_Unlit);
    }

    /// <summary>
    /// A placement, and the ones just across the steps it is at the edge of: Frostbite 2 finds a mesh by the hundredths of
    /// its position and of the diagonal of its axes, which it works out itself and may round to either side.
    /// </summary>
    private static List<float[]> Spellings(float[] p_Transform)
    {
        List<float[]> s_Spellings = [p_Transform];
        foreach (var (s_At, s_Edge) in s_Steps)
        {
            var s_Value = p_Transform[s_At] * 100.0 + c_Half;
            var s_Step = System.Math.Round(s_Value);
            if (System.Math.Abs(s_Value - s_Step) >= s_Edge || s_Step == 0)
                continue;

            var s_Across = (float)((s_Step - c_Half + (s_Value < s_Step ? s_Edge : -s_Edge)) / 100);
            s_Spellings.AddRange(s_Spellings.Select(p_S => { var s_Other = (float[])p_S.Clone(); s_Other[s_At] = s_Across; return s_Other; }).ToList());
        }

        return s_Spellings;
    }

    private const double c_Half = 0.4999;
    private const int c_UvSize = 24;

    /// <summary>The values of a placement that count for its hash, and how near the edge of a step rounding decides.</summary>
    private static readonly (int At, double Edge)[] s_Steps = [(9, 0.02), (10, 0.02), (11, 0.02), (0, 0.002), (4, 0.002), (8, 0.002)];

    /// <summary>
    /// The sets, and below them in priority larger grids over the same probes. A grid is the room's inside, and the
    /// walls around it have their centre just past it: the source lit those with lightmaps, but without them the game
    /// gives what lies outside every grid the light of the open sky. So each grid gets one that reaches a little past
    /// it, and, lowest, one over each wider gap to a grid across from it, as a floor of several rooms can have its
    /// centre between them.
    /// </summary>
    private static List<EnlightenProbeSet> Surrounded(List<EnlightenProbeSet> p_Sets)
    {
        var s_Grids = p_Sets.Where(p_S => p_S.StaticProbeSet == 0).ToList();
        var s_Surrounds = s_Grids.Select(p_S => Grown(p_S, 1)).ToList();
        var s_Bridges = new List<EnlightenProbeSet>();
        foreach (var s_Set in s_Grids)
        {
            var s_Up = Array.IndexOf(Rows(s_Set), Rows(s_Set).MaxBy(p_R => MathF.Abs(p_R.y) / Length(p_R)));
            for (var i = 0; i < 6; ++i)
            {
                var (s_Axis, s_Positive) = (i / 2, i % 2 == 0);
                if (s_Axis != s_Up && Across(s_Set, s_Grids, s_Axis, s_Positive) is { Gap: > 2 * c_Reach and <= c_Gap } s_Across)
                    s_Bridges.Add(WithBox(s_Set, 0, s_Across.Min, s_Across.Max));
            }
        }

        foreach (var s_Set in p_Sets)
            s_Set.Priority += 2;
        return [.. p_Sets, .. s_Surrounds, .. s_Bridges];
    }

    /// <summary>
    /// The metres from a side of the grid's box to the nearest other grid beyond it, and the box between the parts of
    /// both that face each other; null without one. Only one that faces at least a metre of the side both ways counts.
    /// </summary>
    private static (float Gap, float[] Min, float[] Max)? Across(EnlightenProbeSet p_Set, List<EnlightenProbeSet> p_Grids, int p_Axis, bool p_Positive)
    {
        var s_Scale = Rows(p_Set).Select(Length).ToArray();
        var (s_Min, s_Max) = (Values(p_Set.BoundingBox.min), Values(p_Set.BoundingBox.max));
        (float Gap, float[] Min, float[] Max)? s_Nearest = null;
        foreach (var s_Other in p_Grids.Where(p_S => p_S != p_Set))
        {
            // The other box's corners in this one's space.
            var (s_From, s_To) = (Values(s_Other.BoundingBox.min), Values(s_Other.BoundingBox.max));
            var s_Corners = Enumerable.Range(0, 8).Select(p_I => Transformed(p_Set.InverseTransform, Transformed(s_Other.Transform,
                [(p_I & 1) == 0 ? s_From[0] : s_To[0], (p_I & 2) == 0 ? s_From[1] : s_To[1], (p_I & 4) == 0 ? s_From[2] : s_To[2]]))).ToList();
            float Low(int p_K) => s_Corners.Min(p_C => p_C[p_K]);
            float High(int p_K) => s_Corners.Max(p_C => p_C[p_K]);

            if (Enumerable.Range(0, 3).Any(p_K => p_K != p_Axis && (MathF.Min(High(p_K), s_Max[p_K]) - MathF.Max(Low(p_K), s_Min[p_K])) * s_Scale[p_K] < 1.0f))
                continue;

            var s_Gap = (p_Positive ? Low(p_Axis) - s_Max[p_Axis] : s_Min[p_Axis] - High(p_Axis)) * s_Scale[p_Axis];
            // Grids that touch may overlap by a little.
            if (s_Gap <= -0.5f || s_Gap >= s_Nearest?.Gap)
                continue;

            var s_Low = Enumerable.Range(0, 3).Select(p_K => p_K == p_Axis ? p_Positive ? s_Max[p_K] : High(p_K) : MathF.Max(Low(p_K), s_Min[p_K])).ToArray();
            var s_High = Enumerable.Range(0, 3).Select(p_K => p_K == p_Axis ? p_Positive ? Low(p_K) : s_Min[p_K] : MathF.Min(High(p_K), s_Max[p_K])).ToArray();
            s_Nearest = (s_Gap, s_Low, s_High);
        }

        return s_Nearest;
    }

    /// <summary>A grid over the same probes whose box reaches a little past the set's.</summary>
    private static EnlightenProbeSet Grown(EnlightenProbeSet p_Set, uint p_Priority)
    {
        // The box is in the set's own space, which its transform may scale.
        var s_Reach = Rows(p_Set).Select(p_R => c_Reach / Length(p_R)).ToArray();
        return WithBox(p_Set, p_Priority, [.. Values(p_Set.BoundingBox.min).Select((p_V, i) => p_V - s_Reach[i])], [.. Values(p_Set.BoundingBox.max).Select((p_V, i) => p_V + s_Reach[i])]);
    }

    /// <summary>A grid over the same probes with another box, in the set's own space.</summary>
    private static EnlightenProbeSet WithBox(EnlightenProbeSet p_Set, uint p_Priority, float[] p_Min, float[] p_Max) => new()
    {
        Transform = p_Set.Transform,
        InverseTransform = p_Set.InverseTransform,
        VectorLanes = p_Set.VectorLanes,
        BoundingBox = new AxisAlignedBox
        {
            min = new Vec3 { x = p_Min[0], y = p_Min[1], z = p_Min[2] },
            max = new Vec3 { x = p_Max[0], y = p_Max[1], z = p_Max[2] },
        },
        BlendDistance = p_Set.BlendDistance,
        Dim = [.. p_Set.Dim],
        Priority = p_Priority,
        ProbeCount = p_Set.ProbeCount,
        GlobalOffset = p_Set.GlobalOffset,
        Indirection = [.. p_Set.Indirection!],
        Positions = p_Set.Positions,
        PositionLanes = p_Set.PositionLanes,
    };

    private static IVec3[] Rows(EnlightenProbeSet p_Set) => [p_Set.Transform.right, p_Set.Transform.up, p_Set.Transform.forward];

    private static float[] Values(IVec3 p_Vector) => [p_Vector.x, p_Vector.y, p_Vector.z];

    private static float Length(IVec3 p_Vector) => MathF.Sqrt(p_Vector.x * p_Vector.x + p_Vector.y * p_Vector.y + p_Vector.z * p_Vector.z);

    private static float[] Transformed(ILinearTransform p_Transform, float[] p_Point) =>
    [
        p_Point[0] * p_Transform.right.x + p_Point[1] * p_Transform.up.x + p_Point[2] * p_Transform.forward.x + p_Transform.trans.x,
        p_Point[0] * p_Transform.right.y + p_Point[1] * p_Transform.up.y + p_Point[2] * p_Transform.forward.y + p_Transform.trans.y,
        p_Point[0] * p_Transform.right.z + p_Point[1] * p_Transform.up.z + p_Point[2] * p_Transform.forward.z + p_Transform.trans.z,
    ];

    /// <summary>
    /// A probe set as Frostbite 2 lays one out. A grid's keeps its indirection, a static one its positions and an
    /// empty grid; the table after them lists the pointers the game has to make addresses.
    /// </summary>
    private static ConvertedEnlightenResource ProbeSet(string p_Name, EnlightenProbeSet p_Set)
    {
        var s_Static = p_Set.StaticProbeSet != 0;
        if (s_Static)
        {
            p_Set.Dim = [0, 0, 0];
            p_Set.Indirection = [];
            p_Set.PositionsOffset = c_SetSize;
            p_Set.IndirectionOffset = c_SetSize + 16L * p_Set.ProbeCount;
        }
        else
        {
            p_Set.Positions = null;
            p_Set.PositionsOffset = 0;
            p_Set.IndirectionOffset = c_SetSize;
        }

        p_Set.ValidIndices = null;
        p_Set.ValidIndicesOffset = 0;
        p_Set.EnlightenData = 0;
        p_Set.DynamicDataEnable = false;

        var s_End = s_Static ? p_Set.IndirectionOffset : c_SetSize + 4L * p_Set.Indirection!.Count;
        var s_CellBlock = (s_End + 15) & ~15L;
        var s_Pointers = s_Static ? new[] { c_IndirectionPointer, c_PositionsPointer } : [c_IndirectionPointer];
        p_Set.UnparsedData = [.. new byte[s_CellBlock - s_End], .. s_Pointers.SelectMany(BitConverter.GetBytes)];
        return Written(p_Name, p_Set, s_CellBlock, s_Pointers);
    }

    /// <summary>
    /// A probe set the game solves itself, with all its arrays and then Enlighten's data: what points to it, its meta
    /// data and how much light of each point of the systems reaches each probe.
    /// </summary>
    private static ConvertedEnlightenResource LiveProbeSet(string p_Name, EnlightenProbeSet p_Set, EnlightenRadiosity.ProbeSolve p_Solve)
    {
        static long Aligned(long p_Value) => (p_Value + 15) & ~15L;

        if (p_Set.StaticProbeSet != 0)
            (p_Set.Dim, p_Set.Indirection) = ([0, 0, 0], []);
        if (p_Set.Positions == null)
            throw new InvalidDataException($"'{p_Name}' is solved live and needs its probes' positions");

        p_Set.DynamicDataEnable = true;
        p_Set.ValidIndices = [.. p_Solve.ValidIndices];
        p_Set.PositionsOffset = c_SetSize;
        p_Set.ValidIndicesOffset = p_Set.PositionsOffset + 16L * p_Set.ProbeCount;
        p_Set.IndirectionOffset = p_Set.ValidIndicesOffset + 4L * p_Set.ProbeCount;

        var s_End = p_Set.IndirectionOffset + 4L * p_Set.Indirection!.Count;
        var s_Raw = Aligned(s_End);
        var s_Meta = Aligned(s_Raw + c_RawDataSize);
        var s_Solve = Aligned(s_Meta + c_ProbeMetaSize);
        var s_Data = RadiosityConverter.Probes(p_Solve.Precomputed);
        var s_CellBlock = Aligned(s_Solve + s_Data.Length);
        uint[] s_Pointers = [c_IndirectionPointer, c_PositionsPointer, c_ValidPointer, c_SolvePointer, (uint)s_Raw + 8, (uint)s_Raw + 16];
        p_Set.EnlightenData = (ulong)s_Raw;

        var s_Rest = new byte[s_CellBlock - s_End];
        void Put(long p_At, byte[] p_Bytes) => p_Bytes.CopyTo(s_Rest, p_At - s_End);
        Put(s_Raw, BitConverter.GetBytes(c_ProbeSetData));
        Put(s_Raw + 4, BitConverter.GetBytes(s_Data.Length));
        Put(s_Raw + 8, BitConverter.GetBytes(s_Meta));
        Put(s_Raw + 16, BitConverter.GetBytes(s_Solve));
        Put(s_Meta, p_Solve.MetaData);
        Put(s_Solve, s_Data);
        p_Set.UnparsedData = [.. s_Rest, .. s_Pointers.SelectMany(BitConverter.GetBytes)];
        return Written(p_Name, p_Set, s_CellBlock, s_Pointers);
    }

    /// <summary>A laid out probe set with the sizes of its block and of the table of its pointers.</summary>
    private static ConvertedEnlightenResource Written(string p_Name, EnlightenProbeSet p_Set, long p_CellBlock, uint[] p_Pointers)
    {
        p_Set.Serialize(out var s_Data);

        var s_Cookie = new EnlightenProbeSetCookie { CellBlockSize = (uint)p_CellBlock, FixUpSize = (uint)(p_Pointers.Length * sizeof(uint)) };
        if (s_Cookie.PayloadSize != s_Data!.Length)
            throw new InvalidDataException($"'{p_Name}' is {s_Data.Length} bytes, not {s_Cookie.PayloadSize}");

        var s_Meta = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Meta))
            s_Cookie.Serialize(s_Writer);
        return new ConvertedEnlightenResource(p_Name, ResourceType.EnlightenProbeSet, s_Data, s_Meta.ToArray());
    }

    /// <summary>The static database of the light, which the source's own may not have: a level lit by live radiosity ships a disabled one.</summary>
    /// <param name="p_Live">Whether it is the source's own, as the game prefers the light of an enabled one over solving it.</param>
    private static ConvertedEnlightenResource Static(byte[] p_Data, string p_Name, byte[]? p_Light, bool p_Live)
    {
        if (p_Live)
        {
            // A disabled one is a marker word alone, an enabled one ends with a table of one word.
            var s_Source = new Frostbite.StaticEnlightenDatabase();
            s_Source.Cookie.Enabled = p_Data.Length > sizeof(uint) ? 1u : 0u;
            s_Source.Cookie.DataSize = (uint)(p_Data.Length - sizeof(uint));
            s_Source.Cookie.RelocSize = sizeof(uint);
            s_Source.Deserialize(p_Data);
            new Frostbite2_0.StaticEnlightenDatabase
            {
                Enabled = s_Source.Enabled, OutputAtlasWidth = s_Source.OutputAtlasWidth, OutputAtlasHeight = s_Source.OutputAtlasHeight, Probes = s_Source.Probes,
            }.Serialize(out var s_Own);
            return new ConvertedEnlightenResource(p_Name, ResourceType.StaticEnlightenDatabase, s_Own!, null);
        }

        // There is no atlas without lightmaps; the game only reads its size.
        var s_Static = new Frostbite2_0.StaticEnlightenDatabase { Enabled = true, OutputAtlasWidth = 1024, OutputAtlasHeight = 1024 };
        using (var s_Reader = new RimeReader(new MemoryStream(p_Light!)))
        {
            for (var i = 0; i < p_Light!.Length / c_ProbeSize; ++i)
                s_Static.Probes.Add(new StaticEnlightenProbe(s_Reader));
        }

        s_Static.Serialize(out var s_Data);
        return new ConvertedEnlightenResource(p_Name, ResourceType.StaticEnlightenDatabase, s_Data!, null);
    }

    /// <summary>The colours light bounces off and shines with, by shader.</summary>
    private static ConvertedEnlightenResource Shaders(byte[] p_Data, string p_Name)
    {
        var s_Source = new Frostbite.EnlightenShaderDatabase();
        s_Source.Cookie.NumMaterials = (uint)(p_Data.Length / Frostbite.EnlightenMaterial.Size);
        s_Source.Cookie.DataSize = (uint)p_Data.Length;
        s_Source.Deserialize(p_Data);

        var s_Target = new Frostbite2_0.EnlightenShaderDatabase
        {
            Materials = [.. s_Source.Materials.Select(p_M => new Frostbite2_0.EnlightenMaterial
            {
                Color = new Vec3 { x = p_M.Color.X, y = p_M.Color.Y, z = p_M.Color.Z }, Guid = p_M.Guid, ShaderId = p_M.ShaderId, Emissive = p_M.Emissive,
            })],
        };
        s_Target.Serialize(out var s_Data);
        return new ConvertedEnlightenResource(p_Name, ResourceType.EnlightenShaderDatabase, s_Data!, null);
    }
}
