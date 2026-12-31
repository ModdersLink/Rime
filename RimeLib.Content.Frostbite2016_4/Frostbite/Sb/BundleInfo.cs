using RimeLib.Content.Frostbite2016_4.Frostbite.Cas;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2016_4.Frostbite.Sb;

/// <summary>A bundle as a toc or the game's manifest lists it.</summary>
public abstract class BundleInfo(string p_Name)
{
    public string Name { get; } = p_Name;

    /// <summary>Whether the package with the bundle's manifest is installed; those of other languages often aren't.</summary>
    internal abstract bool IsInstalled { get; }

    /// <summary>Opens the bundle's manifest.</summary>
    internal abstract RimeReader OpenManifest();

    /// <summary>Where the entries of the bundle's manifest are stored, in its order.</summary>
    internal abstract CasLocation[] Locate(Sha1[] p_Hashes);
}
