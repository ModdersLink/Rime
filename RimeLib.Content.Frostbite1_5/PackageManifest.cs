namespace RimeLib.Content.Frostbite1_5;

/// <summary>
/// The game's dist/win32/package.mft: for each archive the game asks for, the archives that make it up, in the order an entry
/// is looked up in them. A level's archive is its own one followed by those it shares with other levels.
/// </summary>
public static class PackageManifest
{
    public const string Location = "dist/win32/package.mft";

    private const string c_Extension = "-00.fbrb";

    /// <summary>The archives by the name of what they make up, such as win32/levels/mp_006cq/level.</summary>
    /// <returns>Paths in the game's folder, in lower case, some of which a game may not have installed.</returns>
    public static Dictionary<string, List<string>> Read(IEnumerable<string> p_Lines)
    {
        var s_Sources = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        List<string>? s_Targets = null;
        foreach (var s_Line in p_Lines)
        {
            if (s_Line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) is not [var s_Key, var s_Value] ||
                s_Value.Split(':', 2) is not [var s_Side, var s_Path])
                continue;

            s_Path = s_Path.ToLowerInvariant();
            if (s_Key == "BundleSource")
                s_Targets = s_Side == "game" && s_Path.EndsWith(c_Extension) ? s_Sources["win32/" + s_Path[..^c_Extension.Length]] = [] : null;
            else if (s_Key == "BundleTarget")
                s_Targets?.Add((s_Side == "package" ? "package/" : "dist/win32/") + s_Path);
        }

        return s_Sources;
    }

    /// <summary>The archives by their usual places, of which the first holds the patches of the second.</summary>
    public static List<string> Archives(string p_Superbundle)
    {
        var s_Path = p_Superbundle.ToLowerInvariant() + c_Extension;
        if (s_Path.StartsWith("win32/"))
            s_Path = s_Path["win32/".Length..];
        return ["package/" + s_Path, "dist/win32/" + s_Path];
    }

    /// <summary>The name of the bundle an archive is.</summary>
    public static string BundleName(string p_Archive) => p_Archive[..^c_Extension.Length];

    /// <summary>The file or folder of a path whose case need not be the disk's, null when there is none.</summary>
    public static string? Resolve(string p_Root, string p_Path)
    {
        var s_Current = p_Root;
        foreach (var s_Part in p_Path.Split('/'))
        {
            var s_Exact = Path.Combine(s_Current, s_Part);
            var s_Found = Path.Exists(s_Exact)
                ? s_Exact
                : Directory.Exists(s_Current)
                    ? Directory.EnumerateFileSystemEntries(s_Current).FirstOrDefault(p_Entry => Path.GetFileName(p_Entry).Equals(s_Part, StringComparison.OrdinalIgnoreCase))
                    : null;
            if (s_Found == null)
                return null;
            s_Current = s_Found;
        }

        return s_Current;
    }
}
