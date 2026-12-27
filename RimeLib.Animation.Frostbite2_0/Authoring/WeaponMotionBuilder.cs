using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using RimeLib.Animation.Authoring;
using RimeLib.Animation.EA.GenericData;
using RimeLib.Animation.EA.Types;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using Rimelib.Animation.Frostbite2_0.Frostbite;

namespace RimeLib.Animation.Frostbite2_0.Authoring;

/// <summary>
/// Writes the AnimationSet bank with the motions of one weapon: for each motion a clip controller over an uncompressed
/// clip and the sequences that play it with the motion's own times, and the ControllerReplacementsAsset that names the
/// shared controller each one plays in place of. The bank's own
/// objects have local keys. An object of the game's shared banks is named by <see cref="SharedKey"/>.
/// The game also adds shared motions to the pose of the weapon, such as a walk. Some move joints that the weapon's model does
/// not use, by more than a meter. A new model can use these joints, so the weapon gets its own copy of such a motion, in which
/// they stand still.
/// </summary>
public partial class WeaponMotionBuilder : AnimationSetWriter, IWeaponMotionBuilder
{
    const byte c_True = 0xFF;

    readonly List<(string Motion, string Movement)> m_LostMovements = [];

    /// <summary>The work that fills the clips with their keys, which takes the most time of a motion.</summary>
    readonly List<Task> m_Data = [];

    IReadOnlySet<string> m_UnusedJoints = new HashSet<string>();

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public WeaponMotionBank Build(IEngineMounter p_Mounter, AnimationInspectionRequest p_Weapon, string? p_Unlock, IReadOnlyList<WeaponMotion> p_Motions,
        IReadOnlySet<string> p_UnusedJoints)
    {
        if (p_Motions.Count == 0)
            throw new InvalidDataException("There is no motion to build.");

        m_UnusedJoints = p_UnusedJoints;
        var s_Replacements = Add("ControllerReplacementsAsset", "Replacements");
        var s_Summaries = new List<WeaponMotionSummary>();
        var s_Refused = new List<RefusedMotion>();
        var (s_Read, s_Additive) = AnimationInspector.ControllerReader(p_Mounter, p_Weapon, p_Motions);

        foreach (var s_Group in p_Motions.GroupBy(p_M => p_M.Controller))
        {
            var (s_Objects, s_Pairs, s_Warnings, s_LostMovements) = (m_Objects.Count, Items(s_Replacements, "Sources").Count, m_Warnings.Count, m_LostMovements.Count);

            try
            {
                s_Summaries.AddRange(Motions(s_Group, s_Read(s_Group.Key), p_Unlock, s_Replacements));
            }
            catch (InvalidDataException s_Problem)
            {
                Truncate(m_Objects, s_Objects);
                Truncate(Items(s_Replacements, "Sources"), s_Pairs);
                Truncate(Items(s_Replacements, "Replacements"), s_Pairs);
                Truncate(m_Warnings, s_Warnings);
                Truncate(m_LostMovements, s_LostMovements);
                var s_Reason = $"{Names(s_Group.Select(p_M => p_M.Name).ToList(), "motions")} cannot be used. {s_Problem.Message}";
                s_Refused.AddRange(s_Group.Select(p_M => new RefusedMotion(p_M.Id, p_M.Controller, s_Reason)));
            }
        }

        if (s_Summaries.Count == 0)
            throw new InvalidDataException(string.Join('\n', s_Refused.Select(p_M => p_M.Reason).Distinct()));

        foreach (var s_Clip in s_Additive.Where(MovesUnusedJoints))
            CopyStill(s_Clip, s_Replacements);

        Task.WhenAll(m_Data).GetAwaiter().GetResult();

        foreach (var s_Motions in m_LostMovements.GroupBy(p_L => p_L.Movement, p_L => p_L.Motion))
            m_Warnings.Add($"In the game, {Names(s_Motions.Distinct().ToList(), "motions")} cannot {s_Motions.Key}. That movement is not used.");

        return new WeaponMotionBank(Serialize(), s_Summaries, s_Refused, m_Warnings.Distinct().ToList());
    }

    /// <summary>Replaces a controller with one motion, or with several that are its versions by loaded rounds.</summary>
    IEnumerable<WeaponMotionSummary> Motions(IEnumerable<WeaponMotion> p_Motions, LoadedController p_Source, string? p_Unlock, Instance p_Replacements)
    {
        var s_Motions = p_Motions.Select(p_Motion => Prepare(CheckAim(p_Motion, p_Source), p_Source)).OrderBy(p_Motion => p_Motion.Rounds).ToList();

        if (s_Motions.Count > 1 && s_Motions.DistinctBy(p_Motion => p_Motion.Rounds).Count(p_Motion => p_Motion.Rounds != null) < s_Motions.Count)
            throw new InvalidDataException("Give each of the motions of this action another number of loaded rounds.");

        var s_Versions = s_Motions.Select(p_Motion =>
        {
            var s_Controller = Controller(p_Motion, p_Source.Clip);
            return new Version(p_Motion, s_Controller, (float)s_Controller["NumTicks"]!, Sounds(p_Motion, (float)s_Controller["NumTicks"]!, p_Unlock));
        }).ToList();

        // The versions share one sequence. A shorter one holds its last frame.
        var s_Ticks = s_Versions.Max(p_Version => p_Version.Ticks);
        Replace(p_Replacements, SharedKey(p_Source.Clip.Controller.InstanceId), s_Versions[^1].Controller);

        var s_Hidden = s_Motions.SelectMany(HiddenJoints).Distinct().ToList();
        if (s_Hidden.Count > 0 && !p_Source.FirstPerson)
        {
            m_Warnings.Add($"{s_Motions[0].Name} hides {Names(s_Hidden)}, but the game hides parts only in first person. Other players always see them.");
            s_Hidden = [];
        }

        var s_Sequences = s_Motions.Count > 1 || s_Hidden.Count > 0 || s_Versions[0].Sounds.Count > 0
            ? Versions(s_Versions, s_Hidden, p_Source, s_Ticks, p_Replacements)
            : Sequences(s_Motions[0], p_Source, s_Ticks, p_Replacements);

        return s_Versions.Select(p_Version => new WeaponMotionSummary(p_Version.Motion.Id, p_Version.Motion.Name, p_Version.Motion.Controller,
            s_Ticks / AnimationBankWriter.TicksPerSecond, p_Source.Clip.Animation.Additive, s_Sequences, p_Version.Sounds));
    }

    bool MovesUnusedJoints(LoadedClip p_Source)
    {
        // A millimeter, or a tenth of a degree.
        const float c_Still = 1e-3f;

        var s_Samples = p_Source.Samples;
        return Enumerable.Range(0, s_Samples.Channels.Count).Any(i => IsStill(s_Samples.Channels[i], p_Source)
            && s_Samples.Values.Any(p_Key => Distance(p_Key[i], Rest(s_Samples.Channels[i].Kind), s_Samples.Channels[i].Kind) > c_Still));
    }

    /// <summary>How far two values of a channel are apart. The negative of a quaternion is the same rotation.</summary>
    static float Distance(Vector4 p_Value, Vector4 p_Other, ClipChannelKind p_Kind) => p_Kind == ClipChannelKind.Rotation
        ? MathF.Min(Vector4.Distance(p_Value, p_Other), Vector4.Distance(p_Value, -p_Other))
        : Vector4.Distance(p_Value, p_Other);

    bool IsStill(ClipChannel p_Channel, LoadedClip p_Source) =>
        p_Source.Animation.Additive && p_Channel.Kind != ClipChannelKind.Float && m_UnusedJoints.Contains(p_Channel.Joint);

    /// <summary>What an additive clip stores for a joint that it does not move.</summary>
    static Vector4 Rest(ClipChannelKind p_Kind) => p_Kind == ClipChannelKind.Rotation ? Vector4.UnitW : Vector4.Zero;

    /// <summary>Replaces a controller with its own motion, unless a motion of the author already does.</summary>
    void CopyStill(LoadedClip p_Source, Instance p_Replacements)
    {
        var s_Key = SharedKey(p_Source.Controller.InstanceId);
        if (Items(p_Replacements, "Sources").Contains(s_Key))
            return;

        // The copy keeps the length. It has a key for each frame of the clip, and all its values come from the clip.
        var s_Name = p_Source.Controller.ObjectName;
        var s_Keys = System.Math.Max(2, (int)MathF.Ceiling(p_Source.EndFrame) + 1);
        var s_Rate = (s_Keys - 1) * AnimationBankWriter.TicksPerSecond / p_Source.Controller.NumTicks;
        Replace(p_Replacements, s_Key, Controller(new WeaponMotion(s_Name, s_Name, s_Name, s_Keys, s_Rate, [], []), p_Source));
    }

    static void Replace(Instance p_Replacements, Guid p_Source, Instance p_Replacement)
    {
        Items(p_Replacements, "Sources").Add(p_Source);
        Items(p_Replacements, "Replacements").Add(Key(p_Replacement));
    }

    WeaponMotion Prepare(WeaponMotion p_Motion, LoadedController p_Source)
    {
        Check(p_Motion, p_Source);

        var s_Motion = HoldHidden(Fit(p_Motion, p_Source));
        if (p_Source is { FirstPerson: true, Action: "equip" })
            s_Motion = MoveHiddenAway(s_Motion);
        if (!p_Source.Played)
            m_Warnings.Add($"{p_Motion.Name} replaces a motion of the game that this weapon never plays. It has no effect there.");
        if (p_Source.Below is { } s_Below)
        {
            var s_Base = s_Motion.Joints.SelectMany(p_Joint => s_Below[p_Joint].ToSample()).ToArray();
            if (p_Source.CycleBlend != null || p_Source.FirstPerson)
                s_Motion = KeepPose(s_Motion, s_Base);
            s_Motion = p_Source.CycleBlend is { } s_Blend ? Shot(s_Motion, s_Base, s_Blend) : s_Motion with { Base = s_Base };
        }
        return s_Motion;
    }

    /// <summary>The motion with the weapon's own pose for each joint that the author left in the pose of the reference.</summary>
    static WeaponMotion KeepPose(WeaponMotion p_Motion, float[] p_Pose)
    {
        var s_Samples = (float[])p_Motion.Samples.Clone();

        for (var s_Joint = 0; s_Joint < p_Motion.Joints.Length; s_Joint++)
        {
            if (Moves(p_Motion, s_Joint))
                continue;

            for (var s_Frame = 0; s_Frame < p_Motion.Frames; s_Frame++)
                Array.Copy(p_Pose, s_Joint * JointTransform.SampleSize, s_Samples, p_Motion.SampleAt(s_Joint, s_Frame), JointTransform.SampleSize);
        }

        return p_Motion with { Samples = s_Samples };
    }

    static void Truncate<T>(List<T> p_List, int p_Count) => p_List.RemoveRange(p_Count, p_List.Count - p_Count);

    /// <summary>
    /// The key of an object of the shared banks, for SimpleAssetResolver::InternalRegisterImport: the first word of its own
    /// key, then "GAME". Only the static bank stays loaded, so only its objects can be named.
    /// </summary>
    static Guid SharedKey(AntGuid p_Key)
    {
        if (p_Key == AntGuid.c_NullGuid)
            return Guid.Empty;

        if (!p_Key.IsStaticReference)
            throw new InvalidDataException($"The object {Convert.ToHexString(p_Key.Value)} is not in the static animation bank.");

        return new Guid([..p_Key.Value.AsSpan(0, 4), .."GAME"u8, ..new byte[8]]);
    }

    Instance Controller(WeaponMotion p_Motion, LoadedClip p_Source)
    {
        // A clip needs two keys to have a length.
        var s_Keys = System.Math.Max(2, p_Motion.Frames);
        var s_Channels = Channels(p_Motion, p_Source);

        var s_Map = Add("ChannelToDofAsset", p_Motion.Name);
        SetSlots(s_Map, s_Channels.Select(p_C => p_C.Slot), p_Source.Slots.Count);

        var s_Base = Record("AnimationAsset");
        s_Base["CodecType"] = AnimationBankWriter.RawCodec;
        s_Base["AnimId"] = RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Motion.Id);
        s_Base["EndFrame"] = (ushort)(s_Keys - 1);
        s_Base["Additive"] = p_Source.Animation.Additive ? c_True : (byte)0;
        s_Base["ChannelToDofAsset"] = Key(s_Map);

        var s_Clip = Add("RawAnimationAsset", p_Motion.Name);
        s_Clip["__base"] = s_Base;
        s_Clip["NumKeys"] = s_Keys;
        s_Clip["QuatCount"] = s_Channels.Count(p_C => p_C.Channel.Kind == ClipChannelKind.Rotation);
        s_Clip["Vec3Count"] = s_Channels.Count(p_C => p_C.Channel.Kind is ClipChannelKind.Translation or ClipChannelKind.Scale);
        s_Clip["FloatCount"] = s_Channels.Count(p_C => p_C.Channel.Kind == ClipChannelKind.Float);
        Items(s_Clip, "KeyTimes").AddRange(Enumerable.Range(0, s_Keys).Select(p_Key => (object?)(short)p_Key));
        m_Data.Add(Task.Run(() =>
        {
            var s_Frames = Frames(p_Motion, p_Source, s_Channels, s_Keys);
            s_Clip["Data"] = ClipWriter.Uncompressed(s_Frames, s_Channels.Count(p_C => p_C.Channel.Kind != ClipChannelKind.Float)).Cast<object?>().ToList();
        }));

        var s_ControllerBase = Record("ControllerAsset");
        s_ControllerBase["TagCollectionSet"] = SharedKey(p_Source.Controller.TagCollectionSet.ReferenceId);

        var s_Controller = Add("ClipControllerAsset", p_Motion.Name);
        s_Controller["__base"] = s_ControllerBase;
        s_Controller["Target"] = SharedKey(p_Source.Controller.Target.ReferenceId);
        s_Controller["Anim"] = Key(s_Clip);
        s_Controller["NumTicks"] = (s_Keys - 1) * AnimationBankWriter.TicksPerSecond / p_Motion.Rate;
        s_Controller["FPS"] = p_Motion.Rate;
        s_Controller["FPSScale"] = p_Motion.Rate / AnimationBankWriter.TicksPerSecond;
        s_Controller["DeltaTrajectory"] = p_Source.Controller.DeltaTrajectory;
        s_Controller["Distance"] = p_Source.Controller.Distance;
        return s_Controller;
    }

    internal static void CheckSamples(WeaponMotion p_Motion)
    {
        var s_Size = p_Motion.Joints.Length * JointTransform.SampleSize;

        if (!(p_Motion.Rate > 0) || !float.IsFinite(p_Motion.Rate) || p_Motion.Frames is < 1 or > short.MaxValue || s_Size == 0 ||
            p_Motion.Samples.Length != p_Motion.Frames * s_Size || p_Motion.Samples.Any(p_V => !float.IsFinite(p_V)))
            throw new InvalidDataException("Its frames, rate or samples are not valid. Send it from Blender again.");

        if (p_Motion.Joints.Distinct().Count() != p_Motion.Joints.Length)
            throw new InvalidDataException("It names a joint twice. Send it from Blender again.");
    }

    static void Check(WeaponMotion p_Motion, LoadedController p_Source)
    {
        CheckSamples(p_Motion);

        if (p_Motion.Base is { } s_Base && (s_Base.Length != p_Motion.Joints.Length * JointTransform.SampleSize || s_Base.Any(p_V => !float.IsFinite(p_V))))
            throw new InvalidDataException("The pose it was made over is not valid. Send it from Blender again.");

        if (p_Source.Clip.Animation.Additive && p_Motion.Base == null && p_Source.Below == null)
            throw new InvalidDataException($"The game adds '{p_Source.Label}' to the pose of the weapon, and this motion does not say which pose it was made over. " +
                "In Blender, start a new motion or Copy the game's motion, and send that.");
    }

    /// <summary>
    /// The motion without the joints that the replaced controller cannot move. A joint that keeps its value of
    /// <see cref="WeaponMotion.Base"/> is left out without a warning, because the author did not animate it.
    /// </summary>
    WeaponMotion Fit(WeaponMotion p_Motion, LoadedController p_Source)
    {
        var s_Channels = p_Source.Clip.Slots.Select(ClipSampler.Channel).ToHashSet();
        var s_Known = s_Channels.Select(p_C => p_C.Joint).ToHashSet();
        var s_Kept = Enumerable.Range(0, p_Motion.Joints.Length).Where(p_J => s_Known.Contains(p_Motion.Joints[p_J])).ToArray();
        var s_Hidden = HiddenJoints(p_Motion).ToHashSet();

        // The rig only turns some joints, such as the fingers.
        AddLost(s_Kept.Where(p_J => IsLost(p_J, ClipChannelKind.Rotation)), "change the rotation of ");
        AddLost(s_Kept.Where(p_J => IsLost(p_J, ClipChannelKind.Translation)), "change the place of ");
        AddLost(s_Kept.Where(p_J => IsLost(p_J, ClipChannelKind.Scale) && !s_Hidden.Contains(p_Motion.Joints[p_J])), "change the size of ");

        if (s_Kept.Length == p_Motion.Joints.Length)
            return p_Motion;

        if (s_Kept.Length == 0)
            throw new InvalidDataException($"The game's motion '{p_Source.Label}' moves none of its joints. Use it for another action.");

        AddLost(Enumerable.Range(0, p_Motion.Joints.Length).Except(s_Kept).Where(p_J => Moves(p_Motion, p_J)));

        void AddLost(IEnumerable<int> p_Joints, string p_What = "move ")
        {
            var s_Names = p_Joints.Select(p_J => p_Motion.Joints[p_J]).ToList();
            if (s_Names.Count > 0 && p_Source.Played)
                m_LostMovements.Add((p_Motion.Name, p_What + Names(s_Names)));
        }

        bool IsLost(int p_Joint, ClipChannelKind p_Kind) =>
            !s_Channels.Contains(new ClipChannel(p_Motion.Joints[p_Joint], p_Kind)) && Changes(p_Motion, p_Joint, p_Kind);

        float[] Pick(float[] p_Samples, int p_Frames) => Enumerable.Range(0, p_Frames)
            .SelectMany(p_Frame => s_Kept.SelectMany(p_J => p_Samples.Skip(p_Motion.SampleAt(p_J, p_Frame)).Take(JointTransform.SampleSize))).ToArray();

        return p_Motion with
        {
            Joints = s_Kept.Select(p_J => p_Motion.Joints[p_J]).ToArray(),
            Samples = Pick(p_Motion.Samples, p_Motion.Frames),
            Base = p_Motion.Base == null ? null : Pick(p_Motion.Base, 1)
        };
    }

    internal static string Names(List<string> p_Names, string p_Kind = "joints")
    {
        const int c_Shown = 4;

        if (p_Names.Count == 1)
            return p_Names[0];
        return p_Names.Count <= c_Shown
            ? string.Join(", ", p_Names.SkipLast(1)) + " and " + p_Names[^1]
            : string.Join(", ", p_Names.Take(c_Shown)) + $" and {p_Names.Count - c_Shown} more {p_Kind}";
    }

    static bool Moves(WeaponMotion p_Motion, int p_Joint) => p_Motion.Base == null
        || new[] { ClipChannelKind.Rotation, ClipChannelKind.Translation, ClipChannelKind.Scale }.Any(p_Kind => Changes(p_Motion, p_Joint, p_Kind));

    /// <summary>If a joint leaves its value of <see cref="WeaponMotion.Base"/>, or without a base the value of its first frame.</summary>
    static bool Changes(WeaponMotion p_Motion, int p_Joint, ClipChannelKind p_Kind)
    {
        // The arm solver of the Blender rig misses the pose by up to a third of this.
        const float c_Same = 3e-3f;

        var s_Base = Sample(p_Motion.Base ?? p_Motion.Samples, p_Joint * JointTransform.SampleSize, p_Kind);

        return Enumerable.Range(0, p_Motion.Frames)
            .Any(p_Frame => Distance(Sample(p_Motion.Samples, p_Motion.SampleAt(p_Joint, p_Frame), p_Kind), s_Base, p_Kind) > c_Same);
    }

    /// <summary>
    /// A channel of the new clip. <see cref="Slot"/> is its place in the target. It takes its values from the motion's joint
    /// <see cref="Joint"/>, or else from the channel <see cref="Source"/> of the replaced clip.
    /// </summary>
    sealed record MotionChannel(ClipChannel Channel, int Slot, int Joint, int Source);

    /// <summary>
    /// The motion's joints, then what the replaced clip moves besides them, such as hand contact weights. A clip stores
    /// rotations, then vectors, then floats.
    /// </summary>
    static List<MotionChannel> Channels(WeaponMotion p_Motion, LoadedClip p_Source)
    {
        var s_Channels = new List<MotionChannel>();

        for (var s_Slot = 0; s_Slot < p_Source.Slots.Count; s_Slot++)
        {
            var s_Channel = ClipSampler.Channel(p_Source.Slots[s_Slot]);
            var s_Joint = Array.IndexOf(p_Motion.Joints, s_Channel.Joint);
            var s_Source = p_Source.Samples.Channels.IndexOf(s_Channel);

            if (s_Source < 0 && (s_Joint < 0 || s_Channel.Kind == ClipChannelKind.Float || s_Channel.Kind == ClipChannelKind.Scale && !Scales(p_Motion, s_Joint)))
                continue;

            if (s_Channel.Kind == ClipChannelKind.Float)
                s_Joint = -1;

            s_Channels.Add(new MotionChannel(s_Channel, s_Slot, s_Joint, s_Source));
        }

        return s_Channels.OrderBy(p_C => p_C.Channel.Kind switch
        {
            ClipChannelKind.Rotation => 0,
            ClipChannelKind.Float => 2,
            _ => 1
        }).ToList();
    }

    static bool Scales(WeaponMotion p_Motion, int p_Joint)
    {
        for (var i = p_Joint * JointTransform.SampleSize + 7; i < p_Motion.Samples.Length; i += p_Motion.Joints.Length * JointTransform.SampleSize)
        {
            if (MathF.Abs(p_Motion.Samples[i] - 1) > 1e-4f)
                return true;
        }

        return false;
    }

    List<Vector4[]> Frames(WeaponMotion p_Motion, LoadedClip p_Source, List<MotionChannel> p_Channels, int p_Keys)
    {
        var s_Frames = new List<Vector4[]>();

        for (var s_Key = 0; s_Key < p_Keys; s_Key++)
        {
            var s_Frame = System.Math.Min(s_Key, p_Motion.Frames - 1);
            var s_SourceFrame = s_Key * p_Source.Controller.NumTicks * p_Source.Controller.FPSScale / (p_Keys - 1);
            var s_Kept = ClipSampler.At(p_Source.Samples, s_SourceFrame + p_Source.Animation.TrimOffset);

            var s_Values = p_Channels.Select(p_C => p_C.Joint < 0
                ? IsStill(p_C.Channel, p_Source) ? Rest(p_C.Channel.Kind) : s_Kept[p_C.Source]
                : Value(p_Motion, p_C, s_Frame, p_Source.Animation.Additive)).ToArray();

            // The engine blends the four numbers of two keys, so both keys need the same sign.
            for (var i = 0; i < s_Values.Length && s_Key > 0; i++)
                s_Values[i] = Near(s_Values[i], s_Frames[^1][i], p_Channels[i].Channel.Kind);

            s_Frames.Add(s_Values);
        }

        return s_Frames;
    }

    /// <summary>The value, or for a rotation its negative when that is closer to the other one.</summary>
    internal static Vector4 Near(Vector4 p_Value, Vector4 p_Other, ClipChannelKind p_Kind) =>
        p_Kind == ClipChannelKind.Rotation && Vector4.Dot(p_Value, p_Other) < 0 ? -p_Value : p_Value;

    /// <summary>The stored value of a joint. An additive clip rotates after the pose below it and adds to its vectors.</summary>
    static Vector4 Value(WeaponMotion p_Motion, MotionChannel p_Channel, int p_Frame, bool p_Additive)
    {
        var s_Value = Sample(p_Motion.Samples, p_Motion.SampleAt(p_Channel.Joint, p_Frame), p_Channel.Channel.Kind);
        if (!p_Additive)
            return s_Value;

        var s_Base = Sample(p_Motion.Base!, p_Channel.Joint * JointTransform.SampleSize, p_Channel.Channel.Kind);
        return p_Channel.Channel.Kind == ClipChannelKind.Rotation
            ? (Quaternion.Conjugate(s_Base.AsQuaternion()) * s_Value.AsQuaternion()).AsVector4()
            : s_Value - s_Base;
    }

    internal static Vector4 Sample(float[] p_Samples, int p_At, ClipChannelKind p_Kind) => p_Kind switch
    {
        ClipChannelKind.Rotation => Vector4.Normalize(new Vector4(p_Samples.AsSpan(p_At, 4))),
        ClipChannelKind.Translation => new Vector4(p_Samples[p_At + 4], p_Samples[p_At + 5], p_Samples[p_At + 6], 0),
        _ => new Vector4(p_Samples[p_At + 7], p_Samples[p_At + 7], p_Samples[p_At + 7], 0)
    };
}
