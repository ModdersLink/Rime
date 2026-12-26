using System.Numerics;

namespace RimeLib.Toolkit.Authoring;

public enum EffectKind
{
    Dust,

    /// <summary>Thin mist over a wide area.</summary>
    Mist,

    /// <summary>White clouds of snow that the wind drives.</summary>
    Snow,
    Litter,
    Leaves,
    Embers,
    Fire,

    /// <summary>A fire without smoke.</summary>
    Flames,
    Smoke,

    /// <summary>Smoke that rises high and is seen from afar.</summary>
    SmokeColumn,

    /// <summary>Thin smoke that drifts over the ground in a wide area.</summary>
    GroundSmoke,
}

/// <summary>What a place sounds like when nothing happens.</summary>
public enum SoundscapeKind
{
    Field,
    Shore,
    Harbour,
    Industry,
    Town,
    Forest,
    River,
    Mountain,
}

/// <summary>An effect that always plays.</summary>
/// <param name="Name">What the source calls it.</param>
/// <param name="Kind">None for one that is not known.</param>
/// <param name="Size">From 0 for small to 4 for extra extra large.</param>
/// <param name="Turn">Radians around the up axis.</param>
/// <param name="Reach">The largest size of a puff in metres times its seconds, and for flames only the size, as they do not drift. None when the source does not tell.</param>
public sealed record ImportedEffect(string Id, string Name, EffectKind? Kind, int Size, Vector3 At, float Turn, float? Reach = null);

/// <summary>The part of a level that sounds like one kind of place.</summary>
/// <param name="Name">What the source calls the sound.</param>
/// <param name="Kind">None for one that is not known.</param>
/// <param name="Corners">The outline of the area, at its lowest height.</param>
/// <param name="Height">Metres of the area above that.</param>
/// <param name="Fade">Metres in which the sound fades out.</param>
public sealed record ImportedSoundscape(string Id, string Name, SoundscapeKind? Kind, IReadOnlyList<Vector3> Corners, float Height, float Fade);

/// <param name="Effects">Where effects always play.</param>
public sealed record ImportedAmbience(IReadOnlyList<ImportedEffect> Effects, IReadOnlyList<ImportedSoundscape> Soundscapes);
