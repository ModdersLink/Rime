using RimeLib.Content.Frostbite2021_1.Frostbite.Sb;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2021_1.Frostbite.Cas;

/// <summary>Opens data in the cas files of the game's install chunks.</summary>
internal sealed class CasStorage
{
    private readonly Dictionary<int, string> m_Folders = new();

    public CasStorage(string p_DataPath, IEnumerable<ContentManifest.InstallChunk> p_Chunks)
    {
        foreach (var s_Chunk in p_Chunks)
        {
            if (!string.IsNullOrEmpty(s_Chunk.InstallBundle))
                m_Folders.Add(s_Chunk.PersistentIndex, Path.Join(p_DataPath, s_Chunk.InstallBundle));
        }
    }

    /// <summary>A reader for the data as it is stored, which for everything but a bundle's manifest means in codec blocks.</summary>
    public RimeReader Open(CasLocation p_Location)
    {
        if (!m_Folders.TryGetValue(p_Location.InstallChunk, out var s_Folder))
            throw new InvalidDataException($"The game has no install chunk {p_Location.InstallChunk}.");

        var s_Reader = new RimeReader(SharedFileStream.Open(Path.Join(s_Folder, $"cas_{p_Location.FileNumber:D2}.cas")));
        s_Reader.Seek(p_Location.Offset, SeekOrigin.Begin);
        return new LimitedRimeReader(s_Reader, p_Location.Size);
    }
}
