using System.Collections.Generic;
using System.Numerics;

namespace RimeLib.Animation;

public enum ClipChannelKind
{
    Rotation,
    Translation,
    Scale,
    Float,
}

/// <summary>What a channel of a clip drives: the rotation, translation or scale of a joint, or a float named by <see cref="Joint"/>.</summary>
public sealed record ClipChannel(string Joint, ClipChannelKind Kind);

/// <summary>
/// The stored values of a clip, before the rig defaults and an additive clip's base. <see cref="KeyTimes"/> is in frames
/// and <see cref="Values"/> is [key][channel]. A rotation is a quaternion xyzw, a translation or scale uses xyz and a float x.
/// </summary>
public sealed record ClipSamples(List<ClipChannel> Channels, float[] KeyTimes, Vector4[][] Values);
