using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.MemoryMappedFiles;
using fb;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.IO;
using RimeLib.IO.Conversion;

namespace RimeLib.Shader.Frostbite2_0.Frostbite;

/// <summary>A shaderdb resource: a count, then per render path its key, its size and its database.</summary>
public class ShaderDatabaseContainer : IFbSerializable
{
    /// <summary>In file order.</summary>
    public Dictionary<ShaderRenderPath, ShaderDatabase> Databases { get; set; } = new();

    public ShaderDatabaseContainer()
    {
    }

    public ShaderDatabaseContainer(RimeReader p_Reader)
    {
        Deserialize(p_Reader);
    }

    public ShaderDatabaseContainer(RimeReader p_Reader, IEngineMounter p_Mounter) : this(p_Reader)
    {
        foreach (var s_Database in Databases.Values)
            s_Database.ResolveNames(p_Mounter);
    }

    protected virtual ShaderDatabase CreateDatabase() => new();

    public void Deserialize(RimeReader p_Reader)
    {
        var s_PrevEndianness = p_Reader.Endianness;
        p_Reader.Endianness = Endianness.LittleEndian;

        Databases.Clear();
        var s_Count = p_Reader.ReadUInt32();
        for (var i = 0; i < s_Count; i++)
        {
            var s_Path = (ShaderRenderPath)p_Reader.ReadUInt32();
            var s_Size = p_Reader.ReadUInt32();
            var s_Start = p_Reader.Position;
            var s_Database = CreateDatabase();
            s_Database.Deserialize(p_Reader);
            if (p_Reader.Position != s_Start + s_Size)
                throw new InvalidDataException($"The shader database of {s_Path} has {s_Size} bytes, but {p_Reader.Position - s_Start} were read.");
            Databases.Add(s_Path, s_Database);
        }

        p_Reader.Endianness = s_PrevEndianness;
    }

    public bool Serialize(RimeWriter p_Writer)
    {
        p_Writer.Write((uint)Databases.Count);
        foreach (var (s_Path, s_Database) in Databases)
        {
            p_Writer.Write((uint)s_Path);
            var s_Start = p_Writer.Position;
            p_Writer.Write(0u);
            s_Database.Serialize(p_Writer);
            var s_End = p_Writer.Position;
            p_Writer.Seek(s_Start, SeekOrigin.Begin);
            p_Writer.Write((uint)(s_End - s_Start - sizeof(uint)));
            p_Writer.Seek(s_End, SeekOrigin.Begin);
        }

        return true;
    }

    public bool Serialize([NotNullWhen(true)] out byte[]? p_Data)
    {
        var s_Stream = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Stream))
            Serialize(s_Writer);

        p_Data = s_Stream.ToArray();
        return true;
    }

    /// <summary>Reads a database without an array of the whole, which takes up to a hundred megabytes.</summary>
    public void Deserialize(IReadableObject p_Data)
    {
        // Its records are read back and forth, for which a compressed object begins anew each time. A level reads some
        // hundreds of databases, too much to write to a temporary file: this is memory of the system's, free again at once.
        var s_Size = p_Data.GetSize();
        using var s_Memory = MemoryMappedFile.CreateNew(null, s_Size);
        using var s_View = s_Memory.CreateViewStream(0, s_Size);
        using (var s_Data = p_Data.GetReader())
            s_Data.CopyTo(s_View);
        s_View.Position = 0;
        using var s_Reader = new RimeReader(new BufferedStream(s_View, 64 << 10));
        Deserialize(s_Reader);
    }

    public void Deserialize(byte[] p_Data)
    {
        using var s_Reader = new RimeReader(new MemoryStream(p_Data, false));
        Deserialize(s_Reader);
    }
}
