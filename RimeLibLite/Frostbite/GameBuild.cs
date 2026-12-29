using System;
using System.Buffers.Binary;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.RegularExpressions;

namespace RimeLib.Frostbite;

/// <summary>Which build of a game it is: its version, e.g. 1.8.2.48785, and the day its executable was linked. Either can be unknown.</summary>
public sealed partial record GameBuild(string? Version, string? Date)
{
    /// <summary>The build a game's generated types were made from.</summary>
    public static GameBuild Of(Assembly p_Types)
    {
        var s_Metadata = p_Types.GetCustomAttributes<AssemblyMetadataAttribute>().ToLookup(p_A => p_A.Key, p_A => p_A.Value);
        return new GameBuild(s_Metadata["GameVersion"].FirstOrDefault(), s_Metadata["BuildDate"].FirstOrDefault());
    }

    /// <summary>The build in a folder, or none without one of the game's executables. FBSDKGenerator reads it the same way for its dumps.</summary>
    public static GameBuild? Of(string p_Folder, KnownGame p_Game)
    {
        if (!Directory.Exists(p_Folder))
            return null;

        var s_Files = Directory.EnumerateFiles(p_Folder).ToList();
        var s_Path = p_Game.Executables.Select(p_Name => s_Files.Find(p_F => Path.GetFileName(p_F).Equals(p_Name, StringComparison.OrdinalIgnoreCase))).FirstOrDefault(p_F => p_F != null);
        if (s_Path == null)
            return null;

        try
        {
            using var s_Stream = File.OpenRead(s_Path);
            using var s_Reader = new PEReader(s_Stream);
            return new GameBuild(InstallerVersion(p_Folder) ?? ExecutableVersion(s_Reader), LinkDate(s_Reader));
        }
        catch (Exception s_Error) when (s_Error is BadImageFormatException or IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// <summary>
    /// Whether both can be the same build. The same version or the same day is enough, as some games were linked again
    /// without a new version, and without EA's installer data only the executable's version is known, which can be another one.
    /// </summary>
    public bool Matches(GameBuild p_Other) =>
        Version != null && Version == p_Other.Version
        || Date != null && Date == p_Other.Date
        || (Version == null || p_Other.Version == null) && (Date == null || p_Other.Date == null);

    public override string ToString() => (Version, Date) switch
    {
        (null, null) => "an unknown build",
        (null, _) => $"the build of {Date}",
        (_, null) => Version,
        _ => $"{Version} of {Date}",
    };

    /// <summary>The number in the version resource. Many games leave it at 1.0.0.0, which says nothing.</summary>
    private static string? ExecutableVersion(PEReader p_Reader)
    {
        if (p_Reader.PEHeaders.PEHeader is not { ResourceTableDirectory: { Size: > 0 } s_Directory })
            return null;

        var s_Block = p_Reader.GetSectionData(s_Directory.RelativeVirtualAddress);
        var s_Resources = s_Block.GetContent(0, System.Math.Min(s_Block.Length, s_Directory.Size)).AsSpan();
        // VS_FIXEDFILEINFO: its signature and its own version, then the file's
        var s_Info = s_Resources.IndexOf((ReadOnlySpan<byte>)[0xBD, 0x04, 0xEF, 0xFE, 0, 0, 1, 0]);
        if (s_Info < 0 || s_Info + 16 > s_Resources.Length)
            return null;

        var s_High = BinaryPrimitives.ReadUInt32LittleEndian(s_Resources[(s_Info + 8)..]);
        var s_Low = BinaryPrimitives.ReadUInt32LittleEndian(s_Resources[(s_Info + 12)..]);
        return (s_High & 0xFFFF) == 0 && s_Low == 0 ? null : $"{s_High >> 16}.{s_High & 0xFFFF}.{s_Low >> 16}.{s_Low & 0xFFFF}";
    }

    /// <summary>EA's version, from the installer data next to the executable. It is the one that players see.</summary>
    private static string? InstallerVersion(string p_Folder)
    {
        var s_Path = Path.Combine(p_Folder, "__Installer", "installerdata.xml");
        // Some are UTF-16, all of it is ASCII though
        return File.Exists(s_Path) && InstallerVersionPattern().Match(Encoding.Latin1.GetString(File.ReadAllBytes(s_Path)).Replace("\0", "")) is { Success: true } s_Match
            ? s_Match.Groups[1].Value : null;
    }

    // The second one is the format of older games
    [GeneratedRegex("<(?:gameVersion version|game gameVersion)=\"([0-9.]+)\"")]
    private static partial Regex InstallerVersionPattern();

    private static string? LinkDate(PEReader p_Reader)
    {
        // A reproducible build has a hash there
        var s_Date = DateTimeOffset.FromUnixTimeSeconds((uint)p_Reader.PEHeaders.CoffHeader.TimeDateStamp);
        return s_Date.Year < 2008 || s_Date > DateTimeOffset.UtcNow.AddDays(1) ? null : s_Date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
    }
}
