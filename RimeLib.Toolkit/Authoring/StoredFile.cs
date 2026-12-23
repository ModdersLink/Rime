namespace RimeLib.Toolkit.Authoring;

static class StoredFile
{
    /// <summary>
    /// The path of a file that the server stored for a request. The request gives the name, which must not lead out of
    /// the folder.
    /// </summary>
    public static string Find(string? p_Folder, string? p_Name, string p_Field, string p_Unnamed, string p_Missing)
    {
        if (string.IsNullOrWhiteSpace(p_Folder) || string.IsNullOrWhiteSpace(p_Name) || Path.GetFileName(p_Name) != p_Name)
            throw new BuildException(BuildError.InvalidInput, p_Unnamed, Field: p_Field);

        var s_Path = Path.Join(p_Folder, p_Name);
        return File.Exists(s_Path) ? s_Path : throw new BuildException(BuildError.NotFound, p_Missing, Field: p_Field);
    }
}
