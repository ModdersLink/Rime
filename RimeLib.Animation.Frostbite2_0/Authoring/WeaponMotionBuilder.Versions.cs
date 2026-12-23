using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Animation.Authoring;
using RimeLib.Animation.EA.GenericData;
using RimeLib.Animation.EA.Types;
using Rimelib.Animation.Frostbite2_0.Frostbite;

namespace RimeLib.Animation.Frostbite2_0.Authoring;

public partial class WeaponMotionBuilder
{
    /// <summary>The key of Game.Weapon.NumberOfBulletsLeft, the loaded rounds of the weapon that the player holds.</summary>
    const uint c_LoadedRounds = 0x00083E55;

    /// <summary>
    /// The keys of the signals with which ToolRigOpListAsset_1P hides a joint. It sets the scale of these joints in every update,
    /// so a scale in the motion has no effect in first person. A signal keeps its value after the motion, so the poses that
    /// follow show the same parts.
    /// </summary>
    static readonly Dictionary<string, uint> s_HideSignals = new()
    {
        ["Wep_Belt1"] = 0x000885BB,
        ["Wep_Belt2"] = 0x0008A071,
        ["Wep_Belt3"] = 0x00080D4E,
        ["Wep_Belt4"] = 0x00080089,
        ["Wep_Belt5"] = 0x0008AC34,
        ["Wep_Mag"] = 0x0008CEF1,
        ["Wep_Mag_Ammo"] = 0x000822A3,
        ["Wep_Grenade1"] = 0x0008E765,
        ["Wep_Extra1"] = 0x0008BD15,
        ["Wep_Extra2"] = 0x0008331D,
        ["Wep_Physic1"] = 0x00086787,
        ["Wep_Physic2"] = 0x00088DAB,
        ["Wep_Physic3"] = 0x0008F5B0
    };

    static Guid SharedKey(uint p_Key)
    {
        var s_Key = new byte[16];
        BinaryPrimitives.WriteUInt32BigEndian(s_Key, p_Key);
        return SharedKey(new AntGuid { Value = s_Key });
    }

    /// <summary>A motion with its controller, its length and the sounds of its markers.</summary>
    sealed record Version(WeaponMotion Motion, Instance Controller, float Ticks, List<MotionSound> Sounds);

    /// <summary>
    /// Copies the sequences that play a clip, for motions that need more than a clip. The copy plays a sequence for each
    /// motion, whose tags hide its joints and send its sounds, and a chooser between them takes the one for the loaded rounds.
    /// </summary>
    List<AnimationSequence> Versions(List<Version> p_Versions, List<string> p_Hidden, LoadedController p_Source, float p_Ticks, Instance p_Replacements)
    {
        var s_Motions = p_Versions.Select(p_Version => p_Version.Motion).ToList();
        var s_Need = s_Motions.Count > 1 ? "follow the loaded rounds" : p_Hidden.Count > 0 ? "hide parts" : "play sounds";

        if (p_Source.Clip.Controller.NumTicks <= 1)
            throw new InvalidDataException($"The game holds '{p_Source.Label}' as a pose. It cannot {s_Need}." +
                (p_Hidden.Count > 0 ? " Hide parts in the motions before it." : ""));

        // The master of a blend array runs its tags alone, so it can hide parts and play sounds but it cannot choose a version.
        var s_Masters = p_Hidden.Count > 0 || p_Versions.Any(p_Version => p_Version.Sounds.Count > 0) ? p_Source.Masters : [];
        if (p_Source.Sequences.Count + (s_Motions.Count > 1 ? 0 : s_Masters.Count) == 0 || p_Source.Sequences.Concat(s_Masters).Any(p_Sequence => !p_Sequence.Plain))
            throw new InvalidDataException($"The game does more than play '{p_Source.Label}', so it cannot {s_Need}.");

        if (p_Hidden.FirstOrDefault(p_Joint => !s_HideSignals.ContainsKey(p_Joint)) is { } s_Shown)
            throw new InvalidDataException($"It hides {s_Shown}, which the game cannot hide. Use another joint for that part.");

        if (s_Motions.SelectMany(Set).GroupBy(p_Marker => p_Marker.Key, p_Marker => p_Marker.Value)
                .FirstOrDefault(p_Times => p_Times.Distinct().Count() > 1) is { } s_Marker)
            throw new InvalidDataException($"Its marker '{s_Marker.Key}' has another time in another version. Give it the same time in each.");

        var s_Timing = s_Motions[^1] with { Markers = s_Motions.SelectMany(p_Motion => p_Motion.Markers ?? []).ToList() };

        AnimationSequence Copy(LoadedSequence p_Sequence, float p_SourceTicks)
        {
            var s_Retiming = Retime(s_Timing, p_Sequence, p_Ticks, p_Ticks / p_SourceTicks, p_Source.CycleBlend);
            var s_Times = Times(p_Sequence.Times, s_Retiming);
            var s_Starts = s_Times.Enter.Select(p_Enter => Ticks(p_Enter.Seconds)).Append(0).Distinct().Order().ToList();
            var s_Played = p_Versions.Select(p_Version => Played(p_Sequence, p_Version, p_Hidden, s_Starts)).ToList();
            var s_Copy = Sequence(p_Sequence, s_Retiming, [.. HidingTags(p_Sequence, p_Hidden), .. FreeHands(p_Sequence, p_Source)]);
            Clip(s_Copy)["Asset"] = Key(s_Played.Count == 1 ? s_Played[0] : Chooser(s_Motions, s_Played));
            Replace(p_Replacements, SharedKey(Key(p_Sequence.Sequence)), s_Copy);
            return s_Times;
        }

        var s_MasterTimes = s_Masters.Select(p_Master => ReplaceMaster(s_Timing, p_Master, p_Replacements, () => Copy(p_Master, (float)p_Master.Sequence["Length"]!))).ToList();

        return p_Source.Sequences.Count == 0
            ? s_MasterTimes
            : p_Source.Sequences.Select(p_Sequence => Copy(p_Sequence, p_Source.Clip.Controller.NumTicks)).ToList();
    }

    static Instance Clip(Instance p_Sequence) => (Instance)Items((Instance)Items(p_Sequence, "Tracks")[0]!, "Anims")[0]!;

    static IEnumerable<string> HiddenJoints(WeaponMotion p_Motion) => p_Motion.Joints.Where((_, p_Joint) =>
        Enumerable.Range(0, p_Motion.Frames).Any(p_Frame => IsHidden(p_Motion, p_Joint, p_Frame)));

    static bool IsHidden(WeaponMotion p_Motion, int p_Joint, int p_Frame) => p_Motion.Samples[p_Motion.SampleAt(p_Joint, p_Frame) + 7] < 0.5f;

    /// <summary>The motion with each hidden joint where it was last seen, so that it does not move in the frame in which it hides.</summary>
    static WeaponMotion HoldHidden(WeaponMotion p_Motion)
    {
        const int c_BeforeScale = 7;
        var s_Samples = p_Motion.Samples.ToArray();

        foreach (var s_Joint in Enumerable.Range(0, p_Motion.Joints.Length))
        {
            var s_Shown = Enumerable.Range(0, p_Motion.Frames).Where(p_Frame => !IsHidden(p_Motion, s_Joint, p_Frame)).ToList();

            // A projectile can start at a joint that is hidden in the whole motion.
            if (s_Shown.Count == 0)
                continue;

            var s_Seen = s_Shown[0];

            for (var s_Frame = 0; s_Frame < p_Motion.Frames; s_Frame++)
            {
                if (IsHidden(p_Motion, s_Joint, s_Frame))
                    Array.Copy(p_Motion.Samples, p_Motion.SampleAt(s_Joint, s_Seen), s_Samples, p_Motion.SampleAt(s_Joint, s_Frame), c_BeforeScale);
                else
                    s_Seen = s_Frame;
            }
        }

        return p_Motion with { Samples = s_Samples };
    }

    /// <summary>
    /// The game shows some parts again in the first ten ticks after a weapon is taken out, whatever the motion hides, because its
    /// tags run after those of the motion. There the hidden joints stand far away.
    /// </summary>
    static WeaponMotion MoveHiddenAway(WeaponMotion p_Motion)
    {
        const float c_ShownSeconds = 10f / AnimationBankWriter.TicksPerSecond;
        const float c_FarAway = 100;
        const int c_Height = 5;
        var s_Samples = p_Motion.Samples.ToArray();

        for (var s_Frame = 0; s_Frame < p_Motion.Frames && s_Frame / p_Motion.Rate <= c_ShownSeconds; s_Frame++)
        {
            for (var s_Joint = 0; s_Joint < p_Motion.Joints.Length; s_Joint++)
            {
                if (IsHidden(p_Motion, s_Joint, s_Frame))
                    s_Samples[p_Motion.SampleAt(s_Joint, s_Frame) + c_Height] -= c_FarAway;
            }
        }

        return p_Motion with { Samples = s_Samples };
    }

    /// <summary>The game's own tags that hide some joints. The author hides them now.</summary>
    static List<Instance> HidingTags(LoadedSequence p_Source, List<string> p_Joints)
    {
        var s_Signals = p_Joints.Select(p_Joint => SharedKey(s_HideSignals[p_Joint])).ToHashSet();
        return p_Source.Tags.Where(p_Tag => p_Tag.Layout.Name == "FloatGameStateTag"
            && s_Signals.Contains(SharedKey((Guid)((Instance)p_Tag["__base"]!)["ValueAsset"]!))).ToList();
    }

    /// <summary>
    /// A sequence with one of the motions, tags that hide and show joints and tags that send its sounds. A joint that only other
    /// versions hide is shown, because its signal keeps the value of the motion before.
    /// </summary>
    Instance Played(LoadedSequence p_Source, Version p_Version, List<string> p_Hidden, List<int> p_Starts)
    {
        var s_Name = p_Version.Motion.Name;
        var s_Tags = p_Hidden.SelectMany(p_Joint => HideTags(p_Version.Motion, p_Joint, p_Version.Ticks, p_Starts)).Concat(p_Version.Sounds.Select(SoundTag)).ToList();

        var s_Sequence = Sequence(p_Source with { Tags = [] }, new Retiming(1, [], []));
        s_Sequence["__name"] = s_Name;
        s_Sequence["Length"] = p_Version.Ticks;
        ((Instance)s_Sequence["__base"]!)["TagCollectionSet"] = s_Tags.Count == 0 ? Guid.Empty : TagSet(s_Name, s_Tags);

        var s_Clip = Clip(s_Sequence);
        s_Clip["Asset"] = Key(p_Version.Controller);
        s_Clip["StartInTime"] = (short)0;
        s_Clip["EndInTime"] = (short)MathF.Round(p_Version.Ticks);
        return s_Sequence;
    }

    Guid TagSet(string p_Name, List<Guid> p_Tags)
    {
        var s_Collection = Add("DefaultTagCollectionAsset", p_Name);
        Items(s_Collection, "TagKeys").AddRange(p_Tags.Cast<object?>());
        Items(s_Collection, "MonitoredTagKeys").AddRange(p_Tags.Cast<object?>());

        var s_Set = Add("TagCollectionSetAsset", p_Name);
        Items(s_Set, "TagCollectionKeys").Add(Key(s_Collection));
        return Key(s_Set);
    }

    /// <summary>
    /// A tag for each part of a motion in which a joint stays hidden or shown. The game blends the pictures between two poses.
    /// When the motion starts, it can hide a part and show the same part on another joint, and both would be small in these
    /// pictures. So a joint hides only after the first pose from each time at which the game can start the motion.
    /// </summary>
    IEnumerable<Guid> HideTags(WeaponMotion p_Motion, string p_Joint, float p_Ticks, List<int> p_Starts)
    {
        // A pose lasts two ticks.
        const float c_FirstPose = 2.1f;
        var s_Joint = Array.IndexOf(p_Motion.Joints, p_Joint);
        var s_Frames = Enumerable.Range(0, p_Motion.Frames).Select(p_Frame => s_Joint >= 0 && IsHidden(p_Motion, s_Joint, p_Frame)).ToList();
        var s_Changes = Enumerable.Range(1, p_Motion.Frames - 1).Where(p_Frame => s_Frames[p_Frame] != s_Frames[p_Frame - 1]).Prepend(0).ToList();
        var s_Times = s_Changes.Select(p_Frame => BeforeEnd(Ticks(p_Frame / p_Motion.Rate), p_Ticks)).Append(p_Ticks).ToList();

        for (var i = 0; i < s_Changes.Count; i++)
        {
            var (s_Hides, s_From, s_Until) = (s_Frames[s_Changes[i]], s_Times[i], s_Times[i + 1]);

            foreach (var s_Start in p_Starts.Where(p_Start => s_Hides && p_Start >= s_From && p_Start < s_Until).ToList())
            {
                if (s_Start > s_From)
                    yield return HideTag(p_Joint, s_Hides, s_From, s_Start - s_From);

                s_From = s_Start + c_FirstPose;
            }

            if (s_Until > s_From)
                yield return HideTag(p_Joint, s_Hides, s_From, s_Until - s_From);
        }
    }

    Guid HideTag(string p_Joint, bool p_Hides, float p_Time, float p_Duration) =>
        FloatTag((p_Hides ? "Hide " : "Show ") + p_Joint, SharedKey(s_HideSignals[p_Joint]), p_Hides ? 1f : 0f, p_Time, p_Duration);

    /// <summary>A tag that sets a signal for a part of a motion. The signal keeps the value.</summary>
    Guid FloatTag(string p_Name, Guid p_Signal, float p_Value, float p_Time, float p_Duration)
    {
        const byte c_Set = 1;
        const byte c_SplineOfFloats = 16;

        var s_Monitored = Record("MonitoredTag");
        s_Monitored["Time"] = p_Time;
        s_Monitored["Duration"] = p_Duration;

        var s_Base = Record("GameStateTagAsset");
        s_Base["__base"] = s_Monitored;
        s_Base["ValueAsset"] = p_Signal;

        var s_Tag = Add("FloatGameStateTag", p_Name);
        s_Tag["__base"] = s_Base;
        s_Tag["Value"] = p_Value;
        s_Tag["Mode"] = c_Set;
        Items(s_Tag, "Spline").Add(1f);
        s_Tag["SplineStorageFlags"] = c_SplineOfFloats;
        return Key(s_Tag);
    }

    /// <summary>
    /// Plays the motion with the nearest number of loaded rounds. It chooses when the motion starts and keeps the choice, because
    /// a shot or a reload changes the number within its motion. The policy needs the entries in the order of their numbers.
    /// </summary>
    Instance Chooser(List<WeaponMotion> p_Motions, List<Instance> p_Played)
    {
        var s_Chooser = Add("ChooserControllerAsset", "Loaded rounds", "ControllerAsset");
        s_Chooser["PolicyAsset"] = Key(Add("LinearSignalChooserPolicyAsset", "Loaded rounds"));
        s_Chooser["ChooseOnReset"] = c_True;

        foreach (var (s_Motion, s_Played) in p_Motions.Zip(p_Played))
        {
            var s_Base = Record("ChooserEntryAsset");
            s_Base["ControllerAsset"] = Key(s_Played);

            var s_Entry = Add("LinearSignalChooserEntryAsset", $"{s_Motion.Rounds} loaded rounds");
            s_Entry["__base"] = s_Base;
            s_Entry["SignalAsset"] = SharedKey(c_LoadedRounds);
            s_Entry["Threshold"] = (float)s_Motion.Rounds!.Value;
            Items(s_Chooser, "EntryAssetList").Add(Key(s_Entry));
        }

        return s_Chooser;
    }
}
