using RimeLib.Editor.Sessions;

namespace RimeLib.Editor.AssetData;

/// <summary>
/// Reads one kind of asset from a game into its engine-neutral form. Implementations are chosen per
/// engine by <see cref="AssetDataReaders"/>; one registered for no engine in particular serves every
/// engine it <see cref="CanRead"/> for. Readers run off the UI thread and must be thread-safe.
/// </summary>
public interface IAssetDataReader<TData> where TData : AssetData
{
    /// <summary>Whether this reader handles the asset in this game (its engine has what it needs, the asset is of its kind).</summary>
    bool CanRead(GameSession p_Session, string p_Name);

    /// <summary>Reads a mounted asset. Throws when it isn't mounted or can't be read at all; leaves out and warns about what it can't decode.</summary>
    TData Read(GameSession p_Session, string p_Name, CancellationToken p_Cancel = default);
}

/// <summary>Reads MeshSet resources into <see cref="MeshData"/>.</summary>
public interface IMeshDataReader : IAssetDataReader<MeshData>;

/// <summary>Reads texture resources into <see cref="TextureData"/>.</summary>
public interface ITextureDataReader : IAssetDataReader<TextureData>;

/// <summary>Reads shaders into <see cref="ShaderData"/>. Placeholder: no engine has one yet.</summary>
public interface IShaderDataReader : IAssetDataReader<ShaderData>;

/// <summary>Reads animations into <see cref="AnimationData"/>. Placeholder: no engine has one yet.</summary>
public interface IAnimationDataReader : IAssetDataReader<AnimationData>;

/// <summary>Reads particle systems into <see cref="ParticleData"/>. Placeholder: no engine has one yet.</summary>
public interface IParticleDataReader : IAssetDataReader<ParticleData>;
