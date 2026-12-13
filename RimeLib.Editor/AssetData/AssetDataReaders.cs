using RimeLib.Editor.Sessions;
using RimeLib.Frostbite;

namespace RimeLib.Editor.AssetData;

/// <summary>
/// Which reader turns which engine's assets into engine-neutral data. A reader registered for an
/// engine is asked before one registered for every engine; among equals, the later registration is
/// asked first, so a specialised reader can be added over a default one.
/// </summary>
public sealed class AssetDataReaders
{
    private readonly object m_Lock = new();
    private readonly List<(Type Data, EngineType? Engine, object Reader)> m_Readers = new();

    /// <summary>
    /// The readers every session uses: meshes and textures through the engines' codecs, for any engine
    /// that has them. Shaders, animations and particles have none yet.
    /// </summary>
    public static AssetDataReaders Default { get; } = CreateDefault();

    public static AssetDataReaders CreateDefault()
    {
        var s_Readers = new AssetDataReaders();
        s_Readers.Register<MeshData>(new CodecMeshDataReader());
        s_Readers.Register<TextureData>(new CodecTextureDataReader());
        return s_Readers;
    }

    /// <param name="p_Engine">The engine it's for; none for every engine.</param>
    public void Register<TData>(IAssetDataReader<TData> p_Reader, EngineType? p_Engine = null) where TData : AssetData
    {
        lock (m_Lock)
            m_Readers.Add((typeof(TData), p_Engine, p_Reader));
    }

    /// <summary>The reader for the asset in this game; none when no reader handles it.</summary>
    public IAssetDataReader<TData>? Find<TData>(GameSession p_Session, string p_Name) where TData : AssetData
    {
        List<(Type Data, EngineType? Engine, object Reader)> s_Readers;
        lock (m_Lock)
            s_Readers = m_Readers.ToList();

        // Later registrations first, engine-specific ones before the rest.
        return Enumerable.Range(0, s_Readers.Count).Reverse()
            .Select(p_I => s_Readers[p_I])
            .Where(p_R => p_R.Data == typeof(TData) && (p_R.Engine is null || p_R.Engine == p_Session.Engine))
            .OrderBy(p_R => p_R.Engine is null ? 1 : 0)
            .Select(p_R => (IAssetDataReader<TData>)p_R.Reader)
            .FirstOrDefault(p_R => p_R.CanRead(p_Session, p_Name));
    }

    /// <summary>Whether some reader handles the asset in this game.</summary>
    public bool CanRead<TData>(GameSession p_Session, string p_Name) where TData : AssetData => Find<TData>(p_Session, p_Name) is not null;

    /// <summary>Reads the asset with its reader.</summary>
    /// <exception cref="NotSupportedException">No reader handles it yet.</exception>
    public TData Read<TData>(GameSession p_Session, string p_Name, CancellationToken p_Cancel = default) where TData : AssetData =>
        (Find<TData>(p_Session, p_Name) ?? throw new NotSupportedException($"Reading {typeof(TData).Name.Replace("Data", "")} assets from {p_Session.Engine} isn't supported yet ({p_Name})."))
        .Read(p_Session, p_Name, p_Cancel);
}
