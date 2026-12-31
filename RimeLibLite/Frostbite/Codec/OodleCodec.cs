using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OodleDotNet;

namespace RimeLib.Frostbite.Codec
{
    /// <summary>
    /// Oodle decompression with the library a game ships, as Rime can't bring its own. Its data says which of
    /// Oodle's algorithms it needs, so one library does for all of them, and for games with older versions of it.
    /// </summary>
    public static class OodleCodec
    {
        private const string c_LibraryPattern = "oo2core_*_win64.dll";

        private static readonly object s_Lock = new();
        private static string? s_Path;
        private static Oodle? s_Library;

        /// <summary>
        /// Uses the library in the game's folder unless the one of another game is newer. It is loaded once
        /// something has to be decompressed, so a game can be browsed where its library doesn't run.
        /// </summary>
        public static void UseLibraryOf(string p_GamePath)
        {
            var s_Found = Directory.EnumerateFiles(p_GamePath, c_LibraryPattern).MaxBy(Version);

            lock (s_Lock)
            {
                if (s_Found == null || (s_Path != null && Version(s_Path) >= Version(s_Found)))
                    return;

                // The previous library stays loaded, as other threads can be using it
                s_Path = s_Found;
                s_Library = null;
            }
        }

        public static byte[] Decompress(byte[] p_Data, int p_UnpackedSize)
        {
            var s_Unpacked = new byte[p_UnpackedSize];
            var s_Size = GetLibrary().Decompress(p_Data, s_Unpacked);

            if (s_Size != p_UnpackedSize)
                throw new InvalidDataException($"Oodle unpacked {s_Size} of {p_UnpackedSize} bytes.");

            return s_Unpacked;
        }

        private static Oodle GetLibrary()
        {
            lock (s_Lock)
            {
                if (s_Library != null)
                    return s_Library;

                if (s_Path == null)
                    throw new InvalidOperationException($"The data is compressed with Oodle, but no mounted game has its library ({c_LibraryPattern}).");

                if (!OperatingSystem.IsWindows())
                    throw new PlatformNotSupportedException($"The data is compressed with Oodle, and the game's library ({Path.GetFileName(s_Path)}) only runs on Windows.");

                return s_Library = new Oodle(s_Path);
            }
        }

        private static int Version(string p_Path) => int.TryParse(Path.GetFileName(p_Path).Split('_')[1], out var s_Version) ? s_Version : 0;
    }
}
