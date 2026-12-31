using RimeLib.Content.Frostbite2016_4.Frostbite.Cas;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2016_4.Frostbite.Sb;

/// <summary>A bundle that says itself where each of its entries is stored.</summary>
internal sealed class PlacedBundle(string p_Name, Func<PlacedBundle.Content> p_Read) : BundleInfo(p_Name)
{
    private const byte c_HasPackageHash = 0x80;

    /// <summary>A bundle's manifest, which is in a cas file or between the lists, and the places of its entries.</summary>
    internal sealed record Content(byte[]? Manifest, CasLocation? ManifestLocation, CasLocation[] Entries);

    private readonly Lazy<Content> m_Content = new(p_Read);

    internal override bool IsInstalled => m_Content.Value.ManifestLocation is not { } s_Location || File.Exists(s_Location.Path);

    internal override RimeReader OpenManifest() => m_Content.Value is { Manifest: { } s_Manifest }
        ? new RimeReader(new MemoryStream(s_Manifest, false))
        : CasStorage.Open(m_Content.Value.ManifestLocation!.Value);

    internal override CasLocation[] Locate(Sha1[] p_Hashes) => m_Content.Value.Entries;

    /// <summary>Reads a bundle from its place in an sb file or, since 2021.1, in the toc.</summary>
    /// <param name="p_Reader">A big endian reader.</param>
    internal static Content Read(RimeReader p_Reader, long p_Offset, CasStorage p_Storage)
    {
        p_Reader.Seek(p_Offset, SeekOrigin.Begin);
        var s_ManifestOffset = p_Reader.ReadUInt32();
        var s_ManifestSize = p_Reader.ReadInt32();
        var s_FlagsOffset = p_Reader.ReadUInt32();
        var s_Count = p_Reader.ReadInt32();
        var s_LocationsOffset = p_Reader.ReadUInt32();

        // A flag per entry: whether it names a new cas file, and how, or is in the one of the entry before
        p_Reader.Seek(p_Offset + s_FlagsOffset, SeekOrigin.Begin);
        var s_Flags = p_Reader.ReadBytes(s_Count);

        p_Reader.Seek(p_Offset + s_LocationsOffset, SeekOrigin.Begin);
        var s_Entries = new CasLocation[s_Count];
        var s_File = "";
        for (var i = 0; i < s_Count; ++i)
        {
            if (s_Flags[i] != 0)
                s_File = p_Storage.ReadFile(p_Reader, (s_Flags[i] & c_HasPackageHash) != 0);

            s_Entries[i] = new CasLocation(s_File, p_Reader.ReadUInt32(), p_Reader.ReadUInt32());
        }

        // Without a manifest of its own here, the first entry is it.
        if (s_ManifestSize == 0)
            return new Content(null, s_Entries[0], s_Entries[1..]);

        p_Reader.Seek(p_Offset + s_ManifestOffset, SeekOrigin.Begin);
        return new Content(p_Reader.ReadBytes(s_ManifestSize), null, s_Entries);
    }
}
