using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using fb;
using RimeLib.Content.Frostbite;
using RimeLib.Enlighten.Frostbite2013_2.Frostbite;
using RimeLib.Enlighten.Frostbite2_0;
using RimeLib.Frostbite;
using RimeLib.IO;

namespace RimeLib.Enlighten.Frostbite2013_2;

/// <summary>Makes a Frostbite 2013.2 level's light probes a Frostbite 2 level's, lit by baked light alone.</summary>
public class EnlightenConverter : IEnlightenConverter
{
    /// <summary>What a probe holds: red, green and blue, each a direction and a base value, and the sky's visibility.</summary>
    private const int c_ProbeSize = 64;

    /// <summary>The size of a Frostbite 2 probe set before its arrays, and where its pointers to them are.</summary>
    private const int c_SetSize = 0xE0;
    private const uint c_IndirectionPointer = 0xC0;
    private const uint c_PositionsPointer = 0xC8;

    /// <summary>How far past its box, in metres, a grid lights what no grid holds.</summary>
    private const float c_Reach = 3.0f;

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public IReadOnlyList<ConvertedEnlightenResource>? Convert(ResourceType p_Type, byte[] p_Data, string p_Name, byte[] p_Light, EngineType p_Target)
    {
        if (p_Type is not (ResourceType.EnlightenDatabase or ResourceType.EnlightenStaticDatabase))
            return null;
        if (p_Target != EngineType.Frostbite2_0)
            throw new NotSupportedException($"light probes are not converted to {p_Target}");

        return p_Type == ResourceType.EnlightenDatabase ? Database(p_Data, p_Name, p_Light) : [Static(p_Name, p_Light)];
    }

    /// <summary>The database without its systems and lightmaps, and its probe sets, each a resource of its own in Frostbite 2.</summary>
    private static IReadOnlyList<ConvertedEnlightenResource> Database(byte[] p_Data, string p_Name, byte[] p_Light)
    {
        var s_Source = new EnlightenProbeSets(p_Data);
        var s_Count = s_Source.Sets.Sum(p_S => (long)p_S.ProbeCount);
        if (p_Light.Length != s_Count * c_ProbeSize)
            throw new InvalidDataException($"the light is of {p_Light.Length / c_ProbeSize} probe(s), '{p_Name}' has {s_Count}");

        var s_Database = new EnlightenDatabase
        {
            Enabled = true,
            OutputAtlasWidth = s_Source.OutputAtlasWidth,
            OutputAtlasHeight = s_Source.OutputAtlasHeight,
            ProbeCount = (uint)s_Count,
            // Frostbite 2's own end with a zero byte after the probe count.
            TrailingData = [0],
        };

        var s_Resources = new List<ConvertedEnlightenResource>();
        foreach (var s_Set in s_Source.Sets.Concat(Surrounds(s_Source.Sets)).ToList())
        {
            var s_SetName = $"{p_Name}probeset{s_Resources.Count}";
            s_Database.ProbeSetNames.Add(s_SetName);
            s_Resources.Add(ProbeSet(s_SetName, s_Set));
        }

        s_Database.Serialize(out var s_Written);
        s_Resources.Add(new ConvertedEnlightenResource(p_Name, ResourceType.EnlightenDatabase, s_Written!, null));
        return s_Resources;
    }

    /// <summary>
    /// For each grid a larger one over the same probes, below every other in priority. A grid is the room's inside,
    /// and the walls around it have their centre just past it: the source lit those with lightmaps, but without them
    /// the game gives what lies outside every grid the light of the open sky.
    /// </summary>
    private static List<EnlightenProbeSet> Surrounds(List<EnlightenProbeSet> p_Sets)
    {
        var s_Surrounds = new List<EnlightenProbeSet>();
        foreach (var s_Set in p_Sets.Where(p_S => p_S.StaticProbeSet == 0))
        {
            static float Reach(Vec3 p_Axis) => c_Reach / MathF.Sqrt(p_Axis.x * p_Axis.x + p_Axis.y * p_Axis.y + p_Axis.z * p_Axis.z);

            // The box is in the set's own space, which its transform may scale.
            var (s_X, s_Y, s_Z) = (Reach(s_Set.Transform.right), Reach(s_Set.Transform.up), Reach(s_Set.Transform.forward));
            var (s_Min, s_Max) = (s_Set.BoundingBox.min, s_Set.BoundingBox.max);
            s_Surrounds.Add(new EnlightenProbeSet
            {
                Transform = s_Set.Transform,
                InverseTransform = s_Set.InverseTransform,
                VectorLanes = s_Set.VectorLanes,
                BoundingBox = new AxisAlignedBox
                {
                    min = new Vec3 { x = s_Min.x - s_X, y = s_Min.y - s_Y, z = s_Min.z - s_Z },
                    max = new Vec3 { x = s_Max.x + s_X, y = s_Max.y + s_Y, z = s_Max.z + s_Z },
                },
                BlendDistance = s_Set.BlendDistance,
                Dim = [.. s_Set.Dim],
                Priority = 0,
                ProbeCount = s_Set.ProbeCount,
                GlobalOffset = s_Set.GlobalOffset,
                Indirection = [.. s_Set.Indirection!],
            });
        }

        foreach (var s_Set in p_Sets)
            ++s_Set.Priority;
        return s_Surrounds;
    }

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
        p_Set.Serialize(out var s_Data);

        var s_Cookie = new EnlightenProbeSetCookie { CellBlockSize = (uint)s_CellBlock, FixUpSize = (uint)(s_Pointers.Length * sizeof(uint)) };
        if (s_Cookie.PayloadSize != s_Data!.Length)
            throw new InvalidDataException($"'{p_Name}' is {s_Data.Length} bytes, not {s_Cookie.PayloadSize}");

        var s_Meta = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Meta))
            s_Cookie.Serialize(s_Writer);
        return new ConvertedEnlightenResource(p_Name, ResourceType.EnlightenProbeSet, s_Data, s_Meta.ToArray());
    }

    /// <summary>The static database of the light, which the source's own may not have: a level lit by live radiosity ships a disabled one.</summary>
    private static ConvertedEnlightenResource Static(string p_Name, byte[] p_Light)
    {
        // There is no atlas without lightmaps; the game only reads its size.
        var s_Static = new Frostbite2_0.StaticEnlightenDatabase { Enabled = true, OutputAtlasWidth = 1024, OutputAtlasHeight = 1024 };
        using (var s_Reader = new RimeReader(new MemoryStream(p_Light)))
        {
            for (var i = 0; i < p_Light.Length / c_ProbeSize; ++i)
                s_Static.Probes.Add(new StaticEnlightenProbe(s_Reader));
        }

        s_Static.Serialize(out var s_Data);
        return new ConvertedEnlightenResource(p_Name, ResourceType.StaticEnlightenDatabase, s_Data!, null);
    }
}
