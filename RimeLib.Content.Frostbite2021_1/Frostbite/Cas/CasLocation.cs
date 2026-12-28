using RimeLib.IO;

namespace RimeLib.Content.Frostbite2021_1.Frostbite.Cas;

/// <summary>Where data is stored: an install chunk's cas file and the range in it.</summary>
public readonly record struct CasLocation(uint CasId, uint Offset, uint Size)
{
    public int InstallChunk => (int)(CasId >> 8);
    public int FileNumber => (int)(CasId & 0xFF);

    internal static CasLocation Read(RimeReader p_Reader) => new(p_Reader.ReadUInt32(), p_Reader.ReadUInt32(), p_Reader.ReadUInt32());
}
