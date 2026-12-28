namespace TypeGenerator;

/// <summary>
/// Writes generated files into the Generated folder of the project they belong to.
/// </summary>
internal static class ProjectWriter
{
    public static async Task Write(string p_Directory, string p_Project, GeneratedFiles p_Files)
    {
        var s_Generated = Path.Combine(p_Directory, p_Project, "Generated");

        // Types the game jsons no longer have must not stay behind
        if (Directory.Exists(s_Generated))
            Directory.Delete(s_Generated, true);

        await p_Files.Write(s_Generated);
    }
}
