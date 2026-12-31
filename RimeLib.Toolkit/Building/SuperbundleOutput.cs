using RimeLib.Content.Building;
using RimeLib.Content.Mounting;

namespace RimeLib.Toolkit.Building;

/// <summary>Writes a built superbundle as <c>&lt;folder&gt;/&lt;name&gt;.toc</c> and <c>.sb</c>.</summary>
public static class SuperbundleOutput
{
    /// <summary>
    /// Builds and writes the superbundle; returns the builder's warnings. A CAS build is given
    /// <paramref name="p_Catalog"/>'s membership probe and reader (when it has them), so a payload the game's own catalogs already
    /// hold ships as a reference instead of being embedded.
    /// </summary>
    public static IReadOnlyList<string> Write(SuperbundleBuilder p_Builder, string p_Folder, string p_Name, IEngineMounter? p_Catalog = null)
    {
        if (p_Builder.Cas() && p_Catalog is ICatalogProbe s_Probe)
            p_Builder.WithCatalogProbe(s_Probe.CatalogContainsEntry);
        if (p_Builder.Cas() && p_Catalog is ICatalogReader s_Reader)
            p_Builder.WithCatalogReader(s_Reader);

        var s_Path = Path.Join(p_Folder, p_Name);
        Directory.CreateDirectory(Path.GetDirectoryName(s_Path)!);
        using (var s_Toc = CreateNew(s_Path + ".toc"))
        using (var s_Sb = CreateNew(s_Path + ".sb"))
            p_Builder.Build(s_Sb, s_Toc);
        return p_Builder.Warnings;
    }

    // FileMode.Create truncates the file, new or not, and ext4 writes a truncated file to the disk before it closes it:
    // seconds for a level's.
    private static FileStream CreateNew(string p_Path)
    {
        File.Delete(p_Path);
        return File.Open(p_Path, FileMode.CreateNew, FileAccess.ReadWrite);
    }
}
