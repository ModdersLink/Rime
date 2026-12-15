using System.Security.Cryptography;

namespace RimeLib.Modding;

/// <summary>
/// Identifies one build of a game install (R6, settled 2026-12-14): a SHA-256 over every <c>layout.toc</c> under the
/// game folder (relative path in lower case, then the file's bytes, in path order).
/// </summary>
/// <remarks>
/// Change entries name instances by their index in the game's own files (R3) and check old values, so they are only
/// meaningful against the build they were made on. The layout files are what a game update rewrites: they list the
/// superbundles and, in Frostbite 2 games, the patch folders (<c>Update/…/layout.toc</c>), and the same files exist in
/// Frostbite 2013 games (<c>Data/layout.toc</c>, <c>Patch/layout.toc</c>). They are a few kilobytes, so the hash is cheap
/// on every open, unlike the data files themselves (gigabytes). A different fingerprint is a warning, not a refusal: the
/// entries still apply, and every one whose old value no longer matches is reported as a conflict.
/// </remarks>
public static class GameFingerprint
{
    public const string LayoutFileName = "layout.toc";

    /// <summary>"sha256:&lt;hex&gt;", or null when the folder has no layout file (not a game install).</summary>
    public static string? Compute(string p_GameFolder)
    {
        if (!Directory.Exists(p_GameFolder))
            return null;

        var s_Files = Directory.EnumerateFiles(p_GameFolder, "*", SearchOption.AllDirectories)
            .Where(p_F => string.Equals(Path.GetFileName(p_F), LayoutFileName, StringComparison.OrdinalIgnoreCase))
            .Select(p_F => (Relative: Path.GetRelativePath(p_GameFolder, p_F).Replace('\\', '/').ToLowerInvariant(), Path: p_F))
            .OrderBy(p_F => p_F.Relative, StringComparer.Ordinal)
            .ToList();
        if (s_Files.Count == 0)
            return null;

        using var s_Hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var (s_Relative, s_Path) in s_Files)
        {
            s_Hash.AppendData(System.Text.Encoding.UTF8.GetBytes(s_Relative + "\n"));
            s_Hash.AppendData(File.ReadAllBytes(s_Path));
        }

        return "sha256:" + Convert.ToHexStringLower(s_Hash.GetHashAndReset());
    }
}
