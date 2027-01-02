using RimeLib.Content.Building;
using RimeLib.Content.Mounting;

namespace RimeLib.Toolkit.Building;

/// <summary>Writes a built superbundle as <c>&lt;folder&gt;/&lt;name&gt;.toc</c> and <c>.sb</c>.</summary>
public static class SuperbundleOutput
{
    /// <summary>
    /// Builds and writes the superbundle and returns the builder's warnings. With <paramref name="p_Game"/>, it is a cas
    /// superbundle that refers to the data that the game has, if Rime can write references for this engine. With
    /// <paramref name="p_Store"/>, the rest of the data goes there.
    /// </summary>
    public static IReadOnlyList<string> Write(SuperbundleBuilder p_Builder, string p_Folder, string p_Name, IEngineMounter? p_Game, IContentStore? p_Store = null)
    {
        if (p_Game is ICatalogProbe s_Probe)
            p_Builder.WithCatalogProbe(s_Probe);

        var s_Path = Path.Join(p_Folder, p_Name);
        Directory.CreateDirectory(Path.GetDirectoryName(s_Path)!);
        if (p_Store != null)
        {
            WriteWithStore(p_Builder, s_Path, p_Store);
            return p_Builder.Warnings;
        }

        using (var s_Toc = CreateNew(s_Path + ".toc"))
        using (var s_Sb = CreateNew(s_Path + ".sb"))
            p_Builder.Build(s_Sb, s_Toc);
        return p_Builder.Warnings;
    }

    /// <summary>
    /// A stop leaves the superbundle as it was, or without a .toc: it is complete before it takes its name, and its data is in
    /// the store before that.
    /// </summary>
    private static void WriteWithStore(SuperbundleBuilder p_Builder, string p_Path, IContentStore p_Store)
    {
        const string c_New = ".new";
        p_Builder.WithStore(p_Store);
        using (var s_Toc = CreateNew(p_Path + ".toc" + c_New))
        using (var s_Sb = CreateNew(p_Path + ".sb" + c_New))
        {
            p_Builder.Build(s_Sb, s_Toc);
            s_Sb.Flush(true);
            s_Toc.Flush(true);
        }

        p_Store.Commit();
        File.Delete(p_Path + ".toc");
        File.Move(p_Path + ".sb" + c_New, p_Path + ".sb", true);
        File.Move(p_Path + ".toc" + c_New, p_Path + ".toc");
    }

    // FileMode.Create truncates the file, new or not, and ext4 writes a truncated file to the disk before it closes it:
    // seconds for a level's.
    private static FileStream CreateNew(string p_Path)
    {
        File.Delete(p_Path);
        return File.Open(p_Path, FileMode.CreateNew, FileAccess.ReadWrite);
    }
}
