using System.Collections.Generic;
using System.IO;
using Rime.Serialization.Types;
using RimeLib.Enlighten.Frostbite2_0;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Enlighten.Frostbite2013_2.Frostbite;

/// <summary>
/// The probe sets of a Frostbite 2013.2 EnlightenDatabase, which holds them itself. Each is Frostbite 2's
/// <see cref="EnlightenProbeSet"/> after sixteen bytes of its own; its pointers are offsets into the resource.
/// The systems and lightmaps before them are not read.
/// </summary>
public class EnlightenProbeSets
{
    private const int c_SetCount = 0x2C;
    private const int c_SetSize = 0xF0;

    /// <summary>Where the fields Frostbite 2 has start in a set.</summary>
    private const int c_SetFields = 0x10;

    public uint OutputAtlasWidth { get; }
    public uint OutputAtlasHeight { get; }

    public List<EnlightenProbeSet> Sets { get; } = new();

    public EnlightenProbeSets(byte[] p_Data)
    {
        using var s_Reader = new RimeReader(new MemoryStream(p_Data));
        OutputAtlasWidth = s_Reader.ReadUInt32();
        OutputAtlasHeight = s_Reader.ReadUInt32();

        s_Reader.Seek(c_SetCount, SeekOrigin.Begin);
        var s_Count = s_Reader.ReadUInt32();
        var s_Offset = s_Reader.ReadInt64();

        var s_Probes = 0u;
        for (var i = 0; i < s_Count; ++i)
        {
            s_Reader.Seek(s_Offset + (long)i * c_SetSize + c_SetFields, SeekOrigin.Begin);
            var s_Set = Read(s_Reader);
            if (s_Set.GlobalOffset != s_Probes || s_Set.StaticProbeSet == 0 && s_Set.Indirection!.Exists(p_I => p_I >= s_Set.ProbeCount))
                throw new InvalidDataException($"probe set {i} does not follow the one before it");

            s_Probes += s_Set.ProbeCount;
            Sets.Add(s_Set);
        }
    }

    private static EnlightenProbeSet Read(RimeReader p_Reader)
    {
        Vec3 Vector(out float p_Lane)
        {
            var s_Vector = new Vec3 { x = p_Reader.ReadSingle(), y = p_Reader.ReadSingle(), z = p_Reader.ReadSingle() };
            p_Lane = p_Reader.ReadSingle();
            return s_Vector;
        }

        var s_Set = new EnlightenProbeSet();
        var s_Lanes = s_Set.VectorLanes;
        s_Set.Transform = new LinearTransform { right = Vector(out s_Lanes[0]), up = Vector(out s_Lanes[1]), forward = Vector(out s_Lanes[2]), trans = Vector(out s_Lanes[3]) };
        s_Set.InverseTransform = new LinearTransform { right = Vector(out s_Lanes[4]), up = Vector(out s_Lanes[5]), forward = Vector(out s_Lanes[6]), trans = Vector(out s_Lanes[7]) };
        s_Set.BoundingBox = new AxisAlignedBox { min = Vector(out s_Lanes[8]), max = Vector(out s_Lanes[9]) };
        s_Set.BlendDistance = p_Reader.ReadSingle();
        s_Set.Dim = [p_Reader.ReadUInt32(), p_Reader.ReadUInt32(), p_Reader.ReadUInt32()];
        s_Set.Priority = p_Reader.ReadUInt32();
        s_Set.ProbeCount = p_Reader.ReadUInt32();
        s_Set.GlobalOffset = p_Reader.ReadUInt32();
        s_Set.StaticProbeSet = p_Reader.ReadUByte();
        s_Set.DynamicDataEnable = p_Reader.ReadBool();
        p_Reader.ReadUInt16();
        var s_Indirection = p_Reader.ReadInt64();
        var s_Positions = p_Reader.ReadInt64();

        p_Reader.Seek(s_Indirection, SeekOrigin.Begin);
        s_Set.Indirection = [];
        for (var i = 0L; i < (long)s_Set.Dim[0] * s_Set.Dim[1] * s_Set.Dim[2]; ++i)
            s_Set.Indirection.Add(p_Reader.ReadUInt32());

        p_Reader.Seek(s_Positions, SeekOrigin.Begin);
        s_Set.Positions = [];
        for (var i = 0; i < s_Set.ProbeCount; ++i)
        {
            s_Set.Positions.Add(Vector(out var s_Lane));
            s_Set.PositionLanes.Add(s_Lane);
        }

        return s_Set;
    }
}
