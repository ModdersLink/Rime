using System;
using System.Collections.Generic;
using System.Numerics;

namespace RimeLib.Animation;

/// <summary>A joint's transform relative to its parent joint.</summary>
public readonly record struct JointTransform(Quaternion Rotation, Vector3 Translation, Vector3 Scale)
{
    public const int SampleSize = 8;

    /// <summary>The transform as motions store it: rotation quaternion xyzw, translation xyz and uniform scale.</summary>
    public float[] ToSample() => [Rotation.X, Rotation.Y, Rotation.Z, Rotation.W, Translation.X, Translation.Y, Translation.Z, Scale.X];

    public static JointTransform FromSample(ReadOnlySpan<float> p_Sample) =>
        new(new Quaternion(p_Sample[0], p_Sample[1], p_Sample[2], p_Sample[3]), new Vector3(p_Sample[4], p_Sample[5], p_Sample[6]), new Vector3(p_Sample[7]));

    /// <summary>What an additive clip adds to a pose to get this one. It rotates after the pose and adds to its vectors.</summary>
    public JointTransform Over(JointTransform p_Pose) =>
        new(Quaternion.Conjugate(p_Pose.Rotation) * Rotation, Translation - p_Pose.Translation, Scale - p_Pose.Scale);

    /// <summary>This pose with a difference of <see cref="Over"/> added, of which <paramref name="p_Weight"/> says how much.</summary>
    public JointTransform Add(JointTransform p_Difference, float p_Weight = 1) =>
        new(Quaternion.Normalize(Rotation * Quaternion.Slerp(Quaternion.Identity, p_Difference.Rotation, p_Weight)),
            Translation + p_Difference.Translation * p_Weight, Scale + p_Difference.Scale * p_Weight);
}

/// <summary>A joint of an animation rig. Parents come before their children, and a root has the parent -1.</summary>
public sealed record AnimationJoint(string Name, int Parent, JointTransform Pose);

/// <summary>
/// The rig of a soldier's view in the pose of a soldier who stands still with a weapon at the hip, and the clips read on
/// it. <see cref="ClipJoints"/> lists the joints that an ordinary weapon clip of the view drives.
/// </summary>
public sealed record WeaponPose(List<AnimationJoint> Joints, List<string> ClipJoints, List<JointClip> Clips)
{
    /// <summary>The poses of the stances in third person, such as prone. Null in first person and when clips are read.</summary>
    public Dictionary<string, StancePose>? Stances { get; init; }

    /// <summary>
    /// The controllers of the clips that the game adds to the pose of their stance. They hold the weapon, and what they add is
    /// the difference to <see cref="StancePose.Below"/> of the soldier who stands.
    /// </summary>
    public HashSet<string> StanceClips { get; init; } = [];

    /// <summary>Where the camera of a soldier who aims is, in the space of the weapon's root joint. Null in third person and when clips are read.</summary>
    public JointTransform? AimedCamera { get; init; }
}

/// <summary>
/// The pose of a soldier in a stance, with a transform for each joint of the rig. <see cref="Below"/> is without the game's
/// clip that holds the weapon, and <see cref="Ready"/> is with it.
/// </summary>
public sealed record StancePose(JointTransform[] Below, JointTransform[] Ready);

/// <summary>
/// A clip on whole frames from its start to its end. <see cref="Joints"/> are the joints its target drives and
/// <see cref="Frames"/> is [frame][joint]. An additive clip is already applied to the pose of the soldier who stands
/// still, whose transforms of the same joints are in <see cref="Base"/>.
/// </summary>
public sealed record JointClip(string Controller, float Rate, List<string> Joints, JointTransform[][] Frames, JointTransform[]? Base);
