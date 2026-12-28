using System;
using System.Collections.Generic;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;

namespace RimeLib.Animation.Authoring;

/// <summary>
/// A new motion for a weapon. It plays in place of the clip controller node <see cref="Controller"/> of an inspection.
/// <see cref="Samples"/> holds <see cref="Frames"/> times joints times 8 floats: rotation quaternion xyzw, translation
/// xyz and uniform scale, relative to the parent joint. <see cref="Base"/> holds one such frame, the pose the samples were
/// made over. An additive source needs it, except the clips that correct the arms, those of a single shot in third person and
/// the soldier's movement in first person, whose pose Rime knows. In the last two, a joint that keeps its value of
/// <see cref="Base"/> keeps the pose of the weapon.
/// A marker with a name of <see cref="MotionMarker"/> sets a time of the sequence that plays the motion. A joint is hidden
/// while its scale is below 0.5. Motions with one controller are versions of it, each for a number of loaded
/// <see cref="Rounds"/>. A marker "Sound: name" sends an event when the motion reaches it.
/// </summary>
public sealed record WeaponMotion(string Id, string Name, string Controller, int Frames, float Rate, string[] Joints, float[] Samples, float[]? Base = null,
    IReadOnlyList<MotionMarker>? Markers = null, int? Rounds = null)
{
    /// <summary>Where the values of a joint in a frame start in <see cref="Samples"/>.</summary>
    public int SampleAt(int p_Joint, int p_Frame) => (p_Frame * Joints.Length + p_Joint) * JointTransform.SampleSize;
}

/// <summary>A named time of a motion, in seconds from its start. The names are those of the guides in the Blender add-on.</summary>
public sealed record MotionMarker(string Name, float Time)
{
    /// <summary>Whether the marker has one of the names below. Authors type them, so case and spaces around them do not count.</summary>
    public bool Is(string p_Name) => p_Name.Equals(Name?.Trim(), StringComparison.OrdinalIgnoreCase);

    public const string RoundsLeft = "Starts here with rounds left";
    public const string RepeatFrom = "Repeat from here";
    public const string RepeatTo = "Repeat to here";

    /// <summary>
    /// The time from which the soldier aims again, in a motion of other players in which the game turns the aim down, such as a
    /// reload. Until then the body has the pose of the motion.
    /// </summary>
    public const string AimFrom = "Aim from here";
    public const string Sound = "Sound:";

    /// <summary>
    /// The time at which the follow-through is over, in the motion of a single shot in third person. Other players see the round
    /// leave when the motion starts. See WeaponMotionBuilder.
    /// </summary>
    public const string Release = "Release";
}

/// <summary>A "Sound:" marker of a motion, with the id of the animation event that it sends and its time in seconds.</summary>
public sealed record MotionSound(string Name, int Event, float Time);

/// <summary>
/// A motion in the bank: the controller it replaces, how long it plays, the sequences that play it with their new times, as an
/// inspection lists them for a clip, and the sounds of its markers.
/// </summary>
public sealed record WeaponMotionSummary(string Id, string Name, string Controller, float Seconds, bool Additive, IReadOnlyList<AnimationSequence> Sequences,
    IReadOnlyList<MotionSound> Sounds);

/// <summary>A motion that is not in the bank, the controller it was for, and what the author can do about it.</summary>
public sealed record RefusedMotion(string Id, string Controller, string Reason);

public sealed record WeaponMotionBank(byte[] Bank, IReadOnlyList<WeaponMotionSummary> Motions, IReadOnlyList<RefusedMotion> Refused,
    IReadOnlyList<string> Warnings);

/// <summary>Builds the animation bank with the motions of one weapon.</summary>
public interface IWeaponMotionBuilder : IEngineInterface
{
    /// <summary>
    /// The number of this builder. It rises with every change after which the same motions give a better bank. A project keeps
    /// the banks that it built, so the editor builds those with another number again.
    /// </summary>
    const int Version = 3;

    /// <summary>
    /// Builds the bank. The weapon's inspection request gives the loaded banks that hold the replaced controllers. A motion
    /// that cannot play in place of its controller is refused. Throws an InvalidDataException when that is every motion.
    /// The events of the sounds are made from their names and the unlock of the weapon, so each weapon has its own.
    /// The unused joints are those that nothing of the weapon follows in the game. The motions that the game adds to the pose of
    /// the weapon do not move them.
    /// </summary>
    WeaponMotionBank Build(IEngineMounter p_Mounter, AnimationInspectionRequest p_Weapon, string? p_Unlock, IReadOnlyList<WeaponMotion> p_Motions,
        IReadOnlySet<string> p_UnusedJoints);
}
