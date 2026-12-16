using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using fb;
using RimeLib.Frostbite;
using RimeLib.IO;

namespace RimeLib.Enlighten.Frostbite2_0;

/// <summary>
/// A system of live radiosity: a piece of the level whose bounced light the game solves as it runs. Its blocks are
/// Enlighten's own, kept as they are stored.
/// </summary>
public class EnlightenSystem : IFbSerializable
{
    public const uint Magic = 0xAD105174;
    public const int MetaDataSize = 0x30;

    private const uint c_CoreVersion = 22, c_InputVersion = 8, c_AlbedoVersion = 4;

    private enum BlockType : uint
    {
        Radiosity = 1,
        InputWorkspace = 10,
        MaterialData = 11,
    }

    /// <summary>Enlighten's RadSystemMetaData: the system's GUID, the size of its part of the atlas and what its solver needs.</summary>
    public byte[] MetaData { get; set; } = [];

    /// <summary>Enlighten's RadiositySystem: how much of each point's light reaches each pixel.</summary>
    public byte[] Radiosity { get; set; } = [];

    /// <summary>Enlighten's InputWorkspace: the points that are lit.</summary>
    public byte[] InputWorkspace { get; set; } = [];

    /// <summary>Enlighten's PrecomputedVisibilityData: from where the sun reaches each point.</summary>
    public byte[] Visibility { get; set; } = [];

    /// <summary>Enlighten's ClusterAlbedoWorkspaceMaterialData: the materials of the points.</summary>
    public byte[] Materials { get; set; } = [];

    /// <summary>The shaders whose materials the points have, as the shader database names them.</summary>
    public List<ulong> Shaders { get; set; } = [];

    public AxisAlignedBox BoundingBox { get; set; } = new();

    public uint AtlasX { get; set; }
    public uint AtlasY { get; set; }

    /// <summary>The systems whose points light this one.</summary>
    public List<int> InputSystems { get; set; } = [];

    public bool Terrain { get; set; }

    public EnlightenSystem()
    {
    }

    public EnlightenSystem(RimeReader p_Reader)
    {
        Deserialize(p_Reader);
    }

    public bool Serialize(RimeWriter p_Writer)
    {
        if (MetaData.Length != MetaDataSize)
            throw new InvalidDataException($"a system's meta data is {MetaData.Length} bytes, not {MetaDataSize}");

        void Block(uint p_Version, BlockType p_Type, byte[] p_Data, byte[]? p_Before = null)
        {
            p_Writer.Write(Magic);
            p_Writer.Write(p_Version);
            p_Writer.Write(p_Before ?? []);
            p_Writer.Write((uint)p_Type);
            p_Writer.Write(p_Data.Length);
            p_Writer.Write(p_Data);
        }

        Block(c_CoreVersion, BlockType.Radiosity, Radiosity, MetaData);
        Block(c_InputVersion, BlockType.InputWorkspace, InputWorkspace);
        p_Writer.Write(Visibility.Length + sizeof(int));
        p_Writer.Write(Visibility.Length);
        p_Writer.Write(Visibility);
        Block(c_AlbedoVersion, BlockType.MaterialData, Materials);

        p_Writer.Write(Shaders.Count);
        foreach (var s_Shader in Shaders)
            p_Writer.Write(s_Shader);
        foreach (var s_Corner in new[] { BoundingBox.min, BoundingBox.max })
        {
            p_Writer.Write(s_Corner.x);
            p_Writer.Write(s_Corner.y);
            p_Writer.Write(s_Corner.z);
        }

        p_Writer.Write(AtlasX);
        p_Writer.Write(AtlasY);
        p_Writer.Write(InputSystems.Count);
        foreach (var s_System in InputSystems)
            p_Writer.Write(s_System);
        p_Writer.Write(Terrain);
        return true;
    }

    public bool Serialize([NotNullWhen(true)] out byte[]? p_Data)
    {
        var s_Stream = new MemoryStream();
        using var s_Writer = new RimeWriter(s_Stream);
        Serialize(s_Writer);
        p_Data = s_Stream.ToArray();
        return true;
    }

    public void Deserialize(RimeReader p_Reader)
    {
        void Header(uint p_Version)
        {
            var (s_Magic, s_Version) = (p_Reader.ReadUInt32(), p_Reader.ReadUInt32());
            if (s_Magic != Magic || s_Version != p_Version)
                throw new InvalidDataException($"a block of version {s_Version} ({s_Magic:X8}), not {p_Version}");
        }

        byte[] Block(BlockType p_Type)
        {
            var s_Type = (BlockType)p_Reader.ReadUInt32();
            if (s_Type != p_Type)
                throw new InvalidDataException($"a block of type {s_Type}, not {p_Type}");
            return p_Reader.ReadBytes(p_Reader.ReadInt32());
        }

        Header(c_CoreVersion);
        MetaData = p_Reader.ReadBytes(MetaDataSize);
        Radiosity = Block(BlockType.Radiosity);
        Header(c_InputVersion);
        InputWorkspace = Block(BlockType.InputWorkspace);
        var (s_OnDisk, s_Visibility) = (p_Reader.ReadInt32(), p_Reader.ReadInt32());
        if (s_OnDisk != s_Visibility + sizeof(int))
            throw new InvalidDataException($"visibility of {s_Visibility} bytes stored in {s_OnDisk}");
        Visibility = p_Reader.ReadBytes(s_Visibility);
        Header(c_AlbedoVersion);
        Materials = Block(BlockType.MaterialData);

        Shaders = [];
        for (var i = p_Reader.ReadInt32(); i > 0; --i)
            Shaders.Add(p_Reader.ReadUInt64());
        Vec3 Corner() => new() { x = p_Reader.ReadSingle(), y = p_Reader.ReadSingle(), z = p_Reader.ReadSingle() };
        BoundingBox = new AxisAlignedBox { min = Corner(), max = Corner() };
        AtlasX = p_Reader.ReadUInt32();
        AtlasY = p_Reader.ReadUInt32();
        InputSystems = [];
        for (var i = p_Reader.ReadInt32(); i > 0; --i)
            InputSystems.Add(p_Reader.ReadInt32());
        Terrain = p_Reader.ReadBool();
    }

    public void Deserialize(byte[] p_Data)
    {
        using var s_Reader = new RimeReader(new MemoryStream(p_Data));
        Deserialize(s_Reader);
    }
}
