using RimeLib.Content.Frostbite2013_2.Frostbite.Bundles;
using RimeLib.Content.Frostbite2013_2.Mounting;
using RimeLib.Content.Frostbite2014_4.Frostbite.Cas;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Frostbite2014_4.Mounting;

/// <summary>
/// Content of Frostbite 2014.4: bundles as in 2013.2, with a catalog per install package, which also says what is
/// patched, and the patch in its own folder beside Data.
/// </summary>
public class EngineMounter : Frostbite2013_2.Mounting.EngineMounter
{
    protected override string? GetPatchPath()
    {
        var s_Path = Path.Join(m_GamePath, "Patch");
        return File.Exists(Path.Join(s_Path, "layout.toc")) ? s_Path : base.GetPatchPath();
    }

    protected override void ParseCatalogs()
    {
        // The patch first: of a payload in both, its copy is the one to read.
        var s_Folders = new[] { GetPatchPath() }.Concat(m_Packages.Select(GetPackagePath)).Append(GetMainPackagePath());

        m_Catalog = new InstallCatalog(s_Folders.Where(Directory.Exists)
            .SelectMany(p_Folder => Directory.EnumerateFiles(p_Folder!, "cas.cat", SearchOption.AllDirectories).Order(StringComparer.Ordinal)));
    }

    private protected override IReadableObjectWithHash Readable(byte[]? p_InlineData, Sha1 p_Hash, bool p_Compressed, IPatchableEntry p_Entry)
    {
        if (p_InlineData == null && m_Catalog is InstallCatalog s_Catalog && s_Catalog.TryGetPatch(p_Hash, out var s_Patch))
            return new CatalogReadable(s_Catalog, p_Hash, true, s_Patch);

        return base.Readable(p_InlineData, p_Hash, p_Compressed, p_Entry);
    }

    public override EngineType[] GetSupportedEngines()
    {
        return [EngineType.Frostbite2014_4, EngineType.Frostbite2015_4];
    }
}
