using RimeLib.Content.Frostbite2016_4.Frostbite.Cas;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2016_4.Frostbite.Sb;

/// <summary>A bundle that says itself where each of its entries is stored.</summary>
internal sealed class PlacedBundle(string p_Name, Func<PlacedBundle.Content> p_Read) : BundleInfo(p_Name)
{
    /// <summary>A bundle's manifest, which is in a cas file or between the lists, and the places of its entries.</summary>
    internal sealed record Content(byte[]? Manifest, CasLocation? ManifestLocation, CasLocation[] Entries);

    private readonly Lazy<Content> m_Content = new(p_Read);

    internal override bool IsInstalled => m_Content.Value.ManifestLocation is not { } s_Location || File.Exists(s_Location.Path);

    internal override RimeReader OpenManifest() => m_Content.Value is { Manifest: { } s_Manifest }
        ? new RimeReader(new MemoryStream(s_Manifest, false))
        : CasStorage.Open(m_Content.Value.ManifestLocation!.Value);

    internal override CasLocation[] Locate(Sha1[] p_Hashes) => m_Content.Value.Entries;

    internal static Content Place(LoadPlan p_Plan, CasStorage p_Storage)
    {
        var s_Entries = Array.ConvertAll(p_Plan.Entries, p_Entry => new CasLocation(p_Storage.GetFile(p_Entry.File), p_Entry.Offset, p_Entry.Size));

        return p_Plan.Manifest != null ? new Content(p_Plan.Manifest, null, s_Entries) : new Content(null, s_Entries[0], s_Entries[1..]);
    }
}
