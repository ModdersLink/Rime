using System.Collections.Concurrent;
using RimeLib.Content.Frostbite2016_4.Frostbite.Sb;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2016_4.Frostbite.Cas;

/// <summary>The cas files of the game's install packages, which tocs and manifests name by number.</summary>
internal sealed class CasStorage
{
    private readonly string m_GamePath;
    private readonly Dictionary<uint, string> m_Folders = new();
    private readonly ConcurrentDictionary<(bool, uint, int), string> m_Files = new();

    public CasStorage(string p_GamePath, IEnumerable<ContentManifest.InstallChunk> p_Chunks)
    {
        m_GamePath = p_GamePath;

        // A package's number is its place in the list, until they have numbers of their own.
        foreach (var (s_Index, s_Chunk) in p_Chunks.Index().Where(p_Chunk => !string.IsNullOrEmpty(p_Chunk.Item.InstallBundle)))
            m_Folders.Add((uint)(s_Chunk.PersistentIndex ?? s_Index), s_Chunk.InstallBundle!);
    }

    /// <summary>
    /// Reads which file a toc names: whether it belongs to the patch, the package and the number of the file. Those are a byte
    /// each, or 16, 32 and 16 bits where packages have hashes.
    /// </summary>
    public string ReadFile(RimeReader p_Reader, bool p_HasHash)
    {
        if (p_HasHash)
            return GetFile(p_Reader.ReadUInt16() != 0, p_Reader.ReadUInt32(), p_Reader.ReadUInt16());

        var s_Id = p_Reader.ReadUInt32();
        return GetFile((s_Id >> 16 & 0xFF) != 0, s_Id >> 8 & 0xFF, (int)(s_Id & 0xFF));
    }

    /// <summary>The file a manifest names, where files count from zero.</summary>
    public string GetManifestFile(uint p_Id) => GetFile((p_Id & 0x100) != 0, p_Id >> 12, (int)(p_Id & 0xFF) + 1);

    private string GetFile(bool p_Patch, uint p_Package, int p_Number) => m_Files.GetOrAdd((p_Patch, p_Package, p_Number), p_Key =>
        m_Folders.TryGetValue(p_Package, out var s_Folder)
            ? Path.Join(m_GamePath, p_Patch ? "Patch" : "Data", s_Folder, $"cas_{p_Number:D2}.cas")
            : throw new InvalidDataException($"The game has no install package {p_Package}."));

    /// <summary>A reader for the data as it is stored, which for everything but a bundle's manifest means in codec blocks.</summary>
    public static RimeReader Open(CasLocation p_Location)
    {
        var s_Reader = new RimeReader(SharedFileStream.Open(p_Location.Path));
        s_Reader.Seek(p_Location.Offset, SeekOrigin.Begin);
        return new LimitedRimeReader(s_Reader, p_Location.Size);
    }
}
