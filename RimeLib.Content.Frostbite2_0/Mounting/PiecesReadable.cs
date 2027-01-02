using System;
using System.IO;
using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2_0.Mounting;

/// <summary>A resource of a mod that has parts of resources of the game. It is put together at the first read.</summary>
internal class PiecesReadable(byte[] p_Pieces, Sha1 p_Hash, Func<int, byte[]> p_ReadBase) : IReadableObjectWithHash
{
    private readonly Lazy<byte[]> m_Data = new(() =>
    {
        var s_Data = DataPieces.Join(new InlineReadable(p_Pieces, p_Hash, true).ReadAll(), p_ReadBase);
        if (!Sha1.FromData(s_Data).Equals(p_Hash))
            throw new InvalidDataException("The parts of a resource do not have the hash of its entry.");

        return s_Data;
    });

    public RimeReader GetReader() => new(new MemoryStream(m_Data.Value));

    public long GetSize() => m_Data.Value.Length;

    public long GetCompressedSize() => m_Data.Value.Length;

    public Sha1? GetCompressedHash() => p_Hash;

    public Sha1? GetSha1() => p_Hash;
}
