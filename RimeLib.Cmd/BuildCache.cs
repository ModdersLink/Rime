using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace RimeLib.Cmd
{
    /// <summary>
    /// A disk cache for build steps whose output depends only on what they are given (the bundle's
    /// partitions, a database name, options): a shader database, a mesh variation database. Keyed by a
    /// hash of those inputs; off unless <see cref="Dir"/> is set.
    /// </summary>
    public static class BuildCache
    {
        /// <summary>The cache directory; null turns caching off.</summary>
        public static string? Dir { get; set; }

        public static string? Key(string p_Kind, IEnumerable<string> p_Inputs)
        {
            if (Dir == null)
                return null;

            var s_Text = p_Kind + "\n" + string.Join("\n", p_Inputs);
            return p_Kind + "-" + Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(s_Text)))[..16].ToLowerInvariant();
        }

        private static string PathOf(string p_Key, string p_Part) => Path.Combine(Dir!, p_Key + "." + p_Part);

        public static bool Has(string? p_Key, params string[] p_Parts) =>
            p_Key != null && p_Parts.All(p_P => File.Exists(PathOf(p_Key, p_P)));

        public static byte[] ReadBytes(string p_Key, string p_Part) => File.ReadAllBytes(PathOf(p_Key, p_Part));

        public static string[] ReadLines(string p_Key, string p_Part) =>
            File.ReadAllLines(PathOf(p_Key, p_Part)).Where(p_L => p_L.Length > 0).ToArray();

        public static void Write(string? p_Key, string p_Part, byte[] p_Bytes)
        {
            if (p_Key == null)
                return;
            Directory.CreateDirectory(Dir!);
            File.WriteAllBytes(PathOf(p_Key, p_Part) + ".tmp", p_Bytes);
            File.Move(PathOf(p_Key, p_Part) + ".tmp", PathOf(p_Key, p_Part), true);
        }

        public static void Write(string? p_Key, string p_Part, IEnumerable<string> p_Lines) =>
            Write(p_Key, p_Part, Encoding.UTF8.GetBytes(string.Join("\n", p_Lines)));
    }
}
