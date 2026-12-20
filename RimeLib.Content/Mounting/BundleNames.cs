using System;

namespace RimeLib.Content.Mounting
{
    public static class BundleNames
    {
        /// <summary>A bundle name as the mounter lists it: lowercase, with forward slashes, under <c>win32/</c>.</summary>
        public static string Engine(string p_Name)
        {
            var s_Name = p_Name.Replace('\\', '/').ToLowerInvariant();
            return s_Name.StartsWith("win32/", StringComparison.Ordinal) ? s_Name : "win32/" + s_Name;
        }
    }
}
