using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;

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
        var s_RefsOnly = p_Builder.GameContent() != GameContentMode.Embed;
        if (s_RefsOnly)
        {
            // Refs-only is only meaningful for a cas superbundle, and only against the game's OWN
            // catalogs: a ref into a probe catalog (mount_external_cat) resolves from bytes the mod ships.
            if (!p_Builder.Cas())
                throw new InvalidOperationException("refs-only needs a cas superbundle (build_sb ... true refsonly).");
            if (p_Catalog is not ICatalogProbe s_GameProbe)
                throw new InvalidOperationException("refs-only needs a mounted game whose catalogs can be probed (mount_game first).");
            p_Builder.WithCatalogProbe(s_GameProbe.GameCatalogContainsEntry);
        }
        else if (p_Builder.Cas() && p_Catalog is ICatalogProbe s_Probe)
            p_Builder.WithCatalogProbe(s_Probe.CatalogContainsEntry);

        var s_Path = Path.Join(p_Folder, p_Name);
        Directory.CreateDirectory(Path.GetDirectoryName(s_Path)!);

        // Build beside the output and move into place only once the whole build succeeded, so a build
        // that refuses (refs-only) or throws leaves neither a truncated file nor a half-written pair.
        var s_TmpToc = s_Path + ".toc.tmp";
        var s_TmpSb = s_Path + ".sb.tmp";
        try
        {
            using (var s_Toc = File.Open(s_TmpToc, FileMode.Create, FileAccess.ReadWrite))
            using (var s_Sb = File.Open(s_TmpSb, FileMode.Create, FileAccess.ReadWrite))
                p_Builder.Build(s_Sb, s_Toc);
            File.Move(s_TmpToc, s_Path + ".toc", true);
            File.Move(s_TmpSb, s_Path + ".sb", true);
        }
        finally
        {
            File.Delete(s_TmpToc);
            File.Delete(s_TmpSb);
        }
        return p_Builder.Warnings;
    }

    /// <summary>The first mounter of <paramref name="p_Engine"/> among <paramref name="p_Mounters"/>, to probe the catalogs of.</summary>
    public static IEngineMounter? CatalogOf(IEnumerable<IEngineMounter> p_Mounters, EngineType p_Engine) =>
        p_Mounters.FirstOrDefault(p_M => p_M is ICatalogProbe && p_M.GetEngineType() == p_Engine);
}
