using System;

namespace RimeLib.Cmd
{
    /// <summary>
    /// Superbundle and bundle names as the engine resolves them: under a platform folder ("Win32/levels/mp_001/mp_001").
    /// A name without one builds, writes and reports success, and the game then cannot find it: the superbundle lands
    /// outside the folder the game reads, and a bundle's toc id never resolves, which hangs a level load with nothing
    /// in any log. So build_sb and build_bundle refuse such a name and say what to type instead.
    /// </summary>
    public static class PlatformNames
    {
        private static readonly string[] c_Platforms = { "Win32", "PS3", "Xenon", "Gen4a", "Gen4b", "PS4", "XboxOne" };

        public static bool HasPlatform(string? p_Name)
        {
            if (string.IsNullOrWhiteSpace(p_Name))
                return false;

            var s_Name = p_Name.Replace('\\', '/');
            foreach (var s_Platform in c_Platforms)
                if (s_Name.StartsWith(s_Platform + "/", StringComparison.OrdinalIgnoreCase) && s_Name.Length > s_Platform.Length + 1)
                    return true;

            return false;
        }

        public static string Problem(string p_Kind, string? p_Name) =>
            $"The {p_Kind} name '{p_Name}' has no platform folder. The engine resolves {p_Kind} names like " +
            $"'Win32/levels/mp_001/mp_001': without the folder the build succeeds and the game cannot find the {p_Kind} " +
            $"(a level load hangs with nothing in any log). Use 'Win32/{p_Name?.TrimStart('/')}'.";
    }
}
