using System.Collections.Concurrent;
using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Frostbite2_0.Frostbite.Bundles
{
    /// <summary>The bundles of a game list the same content again and again: one object for each name and hash.</summary>
    internal static class Shared
    {
        private static readonly ConcurrentDictionary<string, string> s_Names = new();
        private static readonly ConcurrentDictionary<Sha1, Sha1> s_Hashes = new();

        public static string Name(string p_Name) => s_Names.GetOrAdd(p_Name, p_Name);

        public static Sha1 Hash(Sha1 p_Hash) => s_Hashes.GetOrAdd(p_Hash, p_Hash);
    }
}
