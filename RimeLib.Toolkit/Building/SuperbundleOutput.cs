using RimeLib.Content.Building;
using RimeLib.Content.Mounting;

namespace RimeLib.Toolkit.Building;

/// <summary>Writes a built superbundle as <c>&lt;folder&gt;/&lt;name&gt;.toc</c> and <c>.sb</c>.</summary>
public static class SuperbundleOutput
{
    /// <summary>
    /// Builds and writes the superbundle; returns the builder's warnings. A CAS build is given
    /// <paramref name="p_Catalog"/>'s membership probe (when it has one), so a payload the game's own catalogs already
    /// hold ships as a reference instead of being embedded.
    /// </summary>
    public static IReadOnlyList<string> Write(SuperbundleBuilder p_Builder, string p_Folder, string p_Name, IEngineMounter? p_Catalog = null)
    {
        if (p_Builder.Cas() && p_Catalog is ICatalogProbe s_Probe)
            p_Builder.WithCatalogProbe(s_Probe.CatalogContainsEntry);

        var s_Path = Path.Join(p_Folder, p_Name);
        Directory.CreateDirectory(Path.GetDirectoryName(s_Path)!);
        using (var s_Toc = File.Open(s_Path + ".toc", FileMode.Create, FileAccess.ReadWrite))
        using (var s_Sb = File.Open(s_Path + ".sb", FileMode.Create, FileAccess.ReadWrite))
            p_Builder.Build(s_Sb, s_Toc);
        return p_Builder.Warnings;
    }
}
