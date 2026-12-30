using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using RimeLib.Content.Mounting;
using RimeLib.Json;

namespace RimeLib.Cmd
{
    /// <summary>
    /// What a level in a store was converted from and with. It is beside the superbundle, so that the level is not converted
    /// again while nothing of that changes.
    /// </summary>
    /// <param name="SourceGame">The hash of the lists of files and data of the game that the level is from.</param>
    /// <param name="TargetGame">The same of the game that the level is for: the level refers to its data.</param>
    /// <param name="Result">The hash of the .toc, which has the hashes of the bundles and the chunks. Systems compress the same data differently, so it is only for this store.</param>
    internal sealed record StoredLevel(string Source, string Template, string Mode, string? Setup, string? Raise, int Converter, string SourceGame, string TargetGame, string Result = "")
    {
        /// <summary>To raise when a conversion gives another result than before.</summary>
        public const int c_ConverterVersion = 2;

        /// <param name="p_Superbundle">Its path without the ending.</param>
        public bool IsIn(string p_Superbundle) =>
            File.Exists(p_Superbundle + ".json") && File.Exists(p_Superbundle + ".toc") && File.Exists(p_Superbundle + ".sb")
            && File.ReadAllText(p_Superbundle + ".json") == Record(p_Superbundle);

        public void Write(string p_Superbundle) => File.WriteAllText(p_Superbundle + ".json", Record(p_Superbundle));

        private string Record(string p_Superbundle) =>
            JsonSerializer.Serialize(this with { Result = Convert.ToHexString(SHA1.HashData(File.ReadAllBytes(p_Superbundle + ".toc"))) }, CommandJson.Options);

        /// <summary>The hash of the .toc and .cat files of a game. An update of the game changes it.</summary>
        public static string Lists(IEngineMounter p_Game)
        {
            using var s_Hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
            var s_Files = Directory.EnumerateFiles(p_Game.GetGamePath(), "*", SearchOption.AllDirectories)
                .Where(p_File => Path.GetExtension(p_File).ToLowerInvariant() is ".toc" or ".cat")
                .Select(p_File => (Path: p_File, Name: Path.GetRelativePath(p_Game.GetGamePath(), p_File).Replace('\\', '/').ToLowerInvariant()))
                .OrderBy(p_File => p_File.Name, StringComparer.Ordinal);
            foreach (var (s_Path, s_Name) in s_Files)
            {
                s_Hash.AppendData(Encoding.UTF8.GetBytes(s_Name));
                s_Hash.AppendData(File.ReadAllBytes(s_Path));
            }

            return Convert.ToHexString(s_Hash.GetHashAndReset());
        }
    }
}
