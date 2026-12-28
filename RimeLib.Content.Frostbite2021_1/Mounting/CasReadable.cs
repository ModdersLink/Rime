using RimeLib.Content.Frostbite2021_1.Frostbite.Cas;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2021_1.Mounting;

/// <summary>Data in a cas file. Its size is only known up front where a bundle lists it.</summary>
internal sealed class CasReadable(CasStorage p_Storage, CasLocation p_Location, Sha1? p_Hash, uint? p_Size) : IReadableObject, IObjectWithHash
{
    public RimeReader GetReader()
    {
        if (p_Location.Size == 0)
            return new RimeReader(new MemoryStream([], false));

        var s_Reader = new CodecRimeReader(p_Storage.Open(p_Location));
        return new LimitedRimeReader(s_Reader, s_Reader.Length);
    }

    public long GetSize()
    {
        if (p_Size != null)
            return p_Size.Value;

        using var s_Reader = GetReader();
        return s_Reader.Length;
    }

    public Sha1? GetSha1() => p_Hash;
}
