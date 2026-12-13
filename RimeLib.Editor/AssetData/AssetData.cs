using RimeLib.Frostbite;

namespace RimeLib.Editor.AssetData;

/// <summary>
/// An asset read into the editor's engine-neutral form: what a viewer shows, whichever engine it
/// came from. Each kind has its reader interface (<see cref="IMeshDataReader"/>, ...), chosen per
/// engine by <see cref="AssetDataReaders"/>.
/// </summary>
public abstract class AssetData
{
    /// <summary>The asset's name: the resource or partition path.</summary>
    public required string Name { get; init; }

    /// <summary>The engine it was read from.</summary>
    public required EngineType Engine { get; init; }

    /// <summary>What couldn't be read and was left out (a vertex format with no decoder, a missing chunk...).</summary>
    public IReadOnlyList<string> Warnings { get; init; } = [];
}

/// <summary>
/// Placeholder: a shader (a shader database entry or solution) in engine-neutral form. Planned:
/// the permutations, their vertex declarations, parameters, textures and bytecode. No reader yet.
/// </summary>
public sealed class ShaderData : AssetData
{
}

/// <summary>
/// Placeholder: an animation clip in engine-neutral form. Planned: the rig (bones, their parents and
/// bind poses) and, per bone, sampled rotation, translation and scale tracks with their frame rate.
/// No reader yet; RimeLib.Animation's bank codecs are the starting point.
/// </summary>
public sealed class AnimationData : AssetData
{
}

/// <summary>
/// Placeholder: a particle (emitter) system in engine-neutral form. Planned: emitters, their
/// processors and parameters, and the textures and meshes they use. No reader yet.
/// </summary>
public sealed class ParticleData : AssetData
{
}
