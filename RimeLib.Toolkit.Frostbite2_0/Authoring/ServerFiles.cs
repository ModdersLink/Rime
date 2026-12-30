using System.Security.Cryptography;
using RimeLib.Frostbite;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

public sealed class ServerFiles : IServerFiles
{
    private const int c_SignatureOffset = 8;
    private const int c_SignatureSize = 64;

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public void Write(string p_Game, string p_Directory, string? p_Signatures, TextWriter p_Writer)
    {
        if (File.Exists(Path.Combine(p_Game, "Update", "Patch", "Data", "cas.cat")))
            throw new InvalidDataException("server_files requires the current game with all content under Data. This installation uses Update/Patch.");

        if (Directory.Exists(p_Directory) && Directory.EnumerateFileSystemEntries(p_Directory).Any())
            throw new IOException("The server output directory must be empty.");

        var s_Scan = new ServerBundleScan(p_Game);
        s_Scan.Read();
        new ServerArchive(p_Directory, s_Scan).Write(p_Writer);
        if (p_Signatures != null)
            ApplySignatures(p_Directory, p_Signatures);
    }

    private static void ApplySignatures(string p_Directory, string p_Signatures)
    {
        var s_Paths = Directory.EnumerateFiles(p_Directory, "*", SearchOption.AllDirectories)
            .Where(p_File => p_File.EndsWith(".toc", StringComparison.OrdinalIgnoreCase) || Path.GetFileName(p_File) == "cas.cat")
            .Select(p_File => Path.GetRelativePath(p_Directory, p_File).Replace('\\', '/'))
            .ToHashSet(StringComparer.Ordinal);

        var s_Signatures = new List<(string Path, byte[] Signature)>();
        foreach (var s_Line in File.ReadLines(p_Signatures))
        {
            var s_Fields = s_Line.Split('\t');
            var s_Name = s_Fields[0];
            if (s_Fields.Length != 3)
                throw new InvalidDataException($"Invalid signature row for {s_Name}.");

            if (!s_Paths.Remove(s_Name))
                throw new InvalidDataException($"Unexpected or duplicate signature for {s_Name}.");

            var s_Path = Path.Combine(p_Directory, s_Name);
            using var s_Input = File.OpenRead(s_Path);
            var s_Hash = Convert.ToHexStringLower(SHA256.HashData(s_Input));
            if (s_Hash != s_Fields[1])
                throw new InvalidDataException($"Unsigned file differs for {s_Name}. Check the game and Rime versions.");

            var s_Signature = new byte[c_SignatureSize];
            if (!Convert.TryFromBase64String(s_Fields[2], s_Signature, out var s_Length) || s_Length != s_Signature.Length)
                throw new InvalidDataException($"Invalid signature for {s_Name}.");

            s_Signatures.Add((s_Path, s_Signature));
        }

        if (s_Paths.Count > 0)
            throw new InvalidDataException($"Missing signature for {s_Paths.Min(StringComparer.Ordinal)}.");

        foreach (var (s_Path, s_Signature) in s_Signatures)
        {
            using var s_File = File.OpenWrite(s_Path);
            s_File.Position = c_SignatureOffset;
            s_File.Write(s_Signature);
        }
    }
}
