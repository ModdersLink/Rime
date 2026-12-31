using RimeLib.Content.Frostbite2016_4.Frostbite.Sb;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2016_4.Frostbite.Cas;

/// <summary>The cas file a toc names, in 32 bits or, where packages have hashes, in 64.</summary>
/// <param name="Layer">0 for the game's own data and 1 for the patch. There may be others, which no file at hand has.</param>
/// <param name="PackageHash">The hash of the package's name; only in 64 bits.</param>
/// <param name="Package">The number of the package; 0 if it has a hash.</param>
public readonly record struct CasFileId(ushort Layer, uint PackageHash, byte Package, byte Number)
{
    public string FileName => $"cas_{Number:D2}.cas";

    /// <summary>What a load plan or toc says to name this file.</summary>
    internal LoadOperation NamingOperation => PackageHash != 0 ? LoadOperation.DetailedFile : LoadOperation.File;

    /// <summary>The id in 64 bits.</summary>
    public ulong ToDetailed() => (ulong)Layer << 48 | (ulong)PackageHash << 16 | (ulong)Package << 8 | Number;

    public static CasFileId FromDetailed(ulong p_Id) => new((ushort)(p_Id >> 48), (uint)(p_Id >> 16), (byte)(p_Id >> 8), (byte)p_Id);

    public static CasFileId Read(RimeReader p_Reader, bool p_IsDetailed)
    {
        if (p_IsDetailed)
            return FromDetailed(p_Reader.ReadUInt64());

        var s_Id = p_Reader.ReadUInt32();
        return new CasFileId((ushort)(s_Id >> 16), 0, (byte)(s_Id >> 8), (byte)s_Id);
    }

    public void Serialize(RimeWriter p_Writer, bool p_IsDetailed)
    {
        if (p_IsDetailed)
            p_Writer.Write(ToDetailed());
        else if (PackageHash == 0)
            p_Writer.Write((uint)Layer << 16 | (uint)Package << 8 | Number);
        else
            throw new InvalidDataException("A package's hash doesn't fit into a cas file id of 32 bits.");
    }
}
