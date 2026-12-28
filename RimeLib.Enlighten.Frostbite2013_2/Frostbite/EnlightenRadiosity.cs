using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Rime.Serialization.Types;

namespace RimeLib.Enlighten.Frostbite2013_2.Frostbite;

/// <summary>
/// The live radiosity of a Frostbite 2013.2 EnlightenDatabase: its systems, the solve data of its probe sets and where
/// its meshes are in the atlas the systems fill. The blocks in them are Enlighten's own.
/// </summary>
public class EnlightenRadiosity
{
    private const int c_InstanceCount = 0x08, c_TerrainCount = 0x0C, c_InstancePointer = 0x10, c_TerrainPointer = 0x18, c_InstanceSize = 48;
    private const int c_SystemCount = 0x20, c_SystemPointer = 0x24, c_SystemSize = 112;
    private const int c_SetCount = 0x2C, c_SetPointer = 0x30, c_SetSize = 0xF0, c_ValidPointer = 0xE0, c_SolvePointer = 0xE8;
    private const int c_CoreBlock = 0x30, c_WorkspaceSize = 32, c_SolveBlock = 0x70;

    /// <param name="MetaData">RadSystemMetaData, as long as Frostbite 2's and of the same fields.</param>
    public sealed record System(AxisAlignedBox BoundingBox, uint AtlasX, uint AtlasY, List<int> InputSystems, List<ulong> Shaders,
        byte[] MetaData, byte[] Radiosity, byte[] InputWorkspace, byte[] Visibility, byte[] Materials);

    /// <param name="ValidIndices">Which of the solved probes each probe of the set is.</param>
    /// <param name="MetaData">The start of RadProbeSetMetaData, the fields Frostbite 2's has.</param>
    public sealed record ProbeSolve(List<int> ValidIndices, byte[] MetaData, byte[] Precomputed);

    /// <param name="Transform">Takes a lightmap UV to the atlas, as four floats and the two it adds.</param>
    public sealed record Placement(float[] Transform);

    /// <summary>The meshes in the atlas by <see cref="EnlightenInstanceKey"/>.</summary>
    public Dictionary<uint, Placement> Instances { get; } = [];

    /// <summary>Where the parts of the terrain are in the atlas, and the smallest and the largest x and z of each.</summary>
    public List<(float[] Transform, float[] Bounds)> TerrainLightmaps { get; } = [];

    public List<System> Systems { get; } = [];

    /// <summary>Whether the level has its light baked, in place of systems that solve it as it runs.</summary>
    public bool Baked => Systems.Count == 0;

    /// <summary>One per probe set, in their order.</summary>
    public List<ProbeSolve> ProbeSets { get; } = [];

    private readonly byte[] m_Data;

    public EnlightenRadiosity(byte[] p_Data)
    {
        m_Data = p_Data;
        if (Int(c_TerrainCount) != 0 && Int(c_SystemCount) != 0)
            throw new NotSupportedException($"{Int(c_TerrainCount)} terrain lightmap(s) solved live, which no level read so far has");

        // The placement in the atlas as an instance has it, then the smallest and the largest x and z of what it covers.
        for (var i = 0; i < Int(c_TerrainCount); ++i)
        {
            var s_Terrain = Pointer(c_TerrainPointer) + i * c_InstanceSize;
            TerrainLightmaps.Add((MemoryMarshal.Cast<byte, float>(Bytes(s_Terrain, 24)).ToArray(), MemoryMarshal.Cast<byte, float>(Bytes(s_Terrain + 32, 16)).ToArray()));
        }

        var s_Instance = Pointer(c_InstancePointer);
        for (var i = 0; i < Int(c_InstanceCount); ++i, s_Instance += c_InstanceSize)
            Instances.TryAdd((uint)Int(s_Instance + 32), new Placement(MemoryMarshal.Cast<byte, float>(Bytes(s_Instance, 24)).ToArray()));

        for (var i = 0; i < Int(c_SystemCount); ++i)
            Systems.Add(ReadSystem(Pointer(c_SystemPointer) + i * c_SystemSize, i));

        // Without systems the light is baked, and the sets have nothing to solve.
        for (var i = 0; i < Int(c_SetCount) && Baked == false; ++i)
        {
            var s_Set = Pointer(c_SetPointer) + i * c_SetSize;
            var s_Solve = Pointer(s_Set + c_SolvePointer);
            var s_Probes = Int(s_Set + 0xC4);
            ProbeSets.Add(new ProbeSolve([.. MemoryMarshal.Cast<byte, int>(Bytes(Pointer(s_Set + c_ValidPointer), 4 * s_Probes))],
                Bytes(s_Solve, 40).ToArray(), Block(s_Solve + c_SolveBlock)));
        }
    }

    private System ReadSystem(int p_At, int p_Index)
    {
        var (s_Inputs, s_Shaders) = (Int(p_At + 0x28), Int(p_At + 0x2C));
        var s_Core = Pointer(p_At + 0x40);
        if (Int(s_Core + 8) != p_Index)
            throw new InvalidDataException($"system {p_Index} has the id {Int(s_Core + 8)}");

        // The workspaces of all systems that light this one, of which it has to keep its own.
        byte[]? s_Workspace = null;
        for (int i = 0, s_Entry = Pointer(p_At + 0x50); i < s_Inputs; ++i, s_Entry += c_WorkspaceSize)
            if (Int(s_Entry + 8) == p_Index)
                s_Workspace = Block(s_Entry + 16);

        var s_Visibility = Pointer(p_At + 0x58);
        var s_Materials = Pointer(p_At + 0x60);
        return new System(
            new AxisAlignedBox { min = Vector(p_At), max = Vector(p_At + 16) }, (uint)Int(p_At + 0x20), (uint)Int(p_At + 0x24),
            [.. MemoryMarshal.Cast<byte, int>(Bytes(Pointer(p_At + 0x30), 4 * s_Inputs))],
            [.. MemoryMarshal.Cast<byte, ulong>(Bytes(Pointer(p_At + 0x38), 8 * s_Shaders))],
            Bytes(s_Core, c_CoreBlock).ToArray(), Block(s_Core + c_CoreBlock),
            s_Workspace ?? throw new InvalidDataException($"system {p_Index} is not among the systems that light it"),
            // The visibility's values are its last part; the material data starts with its size.
            Bytes(s_Visibility, Int(s_Visibility + 0x28) + Int(s_Visibility + 0x2C)).ToArray(),
            Bytes(s_Materials, Int(s_Materials)).ToArray());
    }

    /// <summary>A RadDataBlock: a pointer, then the length.</summary>
    private byte[] Block(int p_At) => Bytes(Pointer(p_At), Int(p_At + 8)).ToArray();

    private Span<byte> Bytes(int p_At, int p_Length) => m_Data.AsSpan(p_At, p_Length);

    private int Int(int p_At) => BitConverter.ToInt32(m_Data, p_At);

    private int Pointer(int p_At) => checked((int)BitConverter.ToInt64(m_Data, p_At));

    private Vec3 Vector(int p_At) => new()
    {
        x = BitConverter.ToSingle(m_Data, p_At),
        y = BitConverter.ToSingle(m_Data, p_At + 4),
        z = BitConverter.ToSingle(m_Data, p_At + 8),
    };
}
