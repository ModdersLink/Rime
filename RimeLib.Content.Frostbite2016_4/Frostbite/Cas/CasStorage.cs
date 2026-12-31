using System.Collections.Concurrent;
using RimeLib.Content.Frostbite2016_4.Frostbite.Sb;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2016_4.Frostbite.Cas;

/// <summary>The cas files of the game's install packages, which tocs and manifests name by number.</summary>
internal sealed class CasStorage
{
    private readonly string m_GamePath;
    private readonly Dictionary<uint, string> m_Folders = new();
    private readonly ConcurrentDictionary<CasFileId, string> m_Files = new();

    public CasStorage(string p_GamePath, IEnumerable<ContentManifest.InstallChunk> p_Chunks)
    {
        m_GamePath = p_GamePath;

        // A package's number is its place in the list, until they have numbers of their own.
        foreach (var (s_Index, s_Chunk) in p_Chunks.Index().Where(p_Chunk => !string.IsNullOrEmpty(p_Chunk.Item.InstallBundle)))
            m_Folders.Add((uint)(s_Chunk.PersistentIndex ?? s_Index), s_Chunk.InstallBundle!);
    }

    /// <summary>The file a manifest names, where files count from zero.</summary>
    public string GetManifestFile(uint p_Id) => GetFile(new CasFileId((ushort)(p_Id >> 8 & 0xF), 0, checked((byte)(p_Id >> 12)), checked((byte)((p_Id & 0xFF) + 1))));

    public string GetFile(CasFileId p_File) => m_Files.GetOrAdd(p_File, p_Key =>
    {
        var s_Root = p_Key.Layer switch
        {
            0 => "Data",
            1 => "Patch",
            _ => throw new NotSupportedException($"Cas files of layer {p_Key.Layer} are not supported."),
        };

        return m_Folders.TryGetValue(p_Key.PackageHash != 0 ? p_Key.PackageHash : p_Key.Package, out var s_Folder)
            ? Path.Join(m_GamePath, s_Root, s_Folder, p_Key.FileName)
            : throw new InvalidDataException($"The game has no install package {(p_Key.PackageHash != 0 ? p_Key.PackageHash : p_Key.Package):X}.");
    });

    /// <summary>The package whose cas files are in a folder, as an id without a file's number.</summary>
    public CasFileId GetPackage(string p_Folder)
    {
        foreach (var (s_Package, s_Folder) in m_Folders)
        {
            if (string.Equals(s_Folder, p_Folder, StringComparison.OrdinalIgnoreCase))
                return s_Package <= byte.MaxValue ? new CasFileId(0, 0, (byte)s_Package, 0) : new CasFileId(0, s_Package, 0, 0);
        }

        throw new ArgumentException($"The game has no install package '{p_Folder}'.", nameof(p_Folder));
    }

    /// <summary>What tocs name a cas file by. Files of other games have no id.</summary>
    public bool TryGetId(string p_Path, out CasFileId p_File)
    {
        p_File = default;
        foreach (var (s_Layer, s_Root) in new[] { "Data", "Patch" }.Index())
        {
            var s_Path = Path.GetRelativePath(Path.Join(m_GamePath, s_Root), p_Path);
            var s_Name = Path.GetFileNameWithoutExtension(s_Path);
            if (Path.IsPathRooted(s_Path) || s_Path.StartsWith("..", StringComparison.Ordinal) || !s_Name.StartsWith("cas_", StringComparison.Ordinal))
                continue;

            var s_Folder = Path.GetDirectoryName(s_Path)!.Replace(Path.DirectorySeparatorChar, '/');
            p_File = GetPackage(s_Folder) with { Layer = (ushort)s_Layer, Number = byte.Parse(s_Name["cas_".Length..]) };
            return true;
        }

        return false;
    }

    /// <summary>A reader for the data as it is stored, which for everything but a bundle's manifest means in codec blocks.</summary>
    public static RimeReader Open(CasLocation p_Location)
    {
        var s_Reader = new RimeReader(SharedFileStream.Open(p_Location.Path));
        s_Reader.Seek(p_Location.Offset, SeekOrigin.Begin);
        return new LimitedRimeReader(s_Reader, p_Location.Size);
    }
}
