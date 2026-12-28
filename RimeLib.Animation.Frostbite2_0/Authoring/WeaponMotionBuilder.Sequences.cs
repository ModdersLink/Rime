using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Animation.Authoring;
using RimeLib.Animation.EA.GenericData;
using RimeLib.Animation.EA.Reflection;
using RimeLib.Animation.EA.Types;
using Rimelib.Animation.Frostbite2_0.Frostbite;

namespace RimeLib.Animation.Frostbite2_0.Authoring;

public partial class WeaponMotionBuilder
{
    static readonly string[] s_TimeMarkers = [MotionMarker.RoundsLeft, MotionMarker.RepeatFrom, MotionMarker.RepeatTo, MotionMarker.AimFrom];

    readonly List<string> m_Warnings = [];

    /// <summary>The first motion that replaced each master of a blend array, with the times that it gave the master.</summary>
    readonly Dictionary<string, (string Motion, float? AimFrom, AnimationSequence Times)> m_Masters = [];

    /// <summary>
    /// The times of a sequence for a motion of another length, in ticks. They scale with the length. A time that a marker
    /// sets is found by its old value.
    /// </summary>
    sealed record Retiming(float Factor, Dictionary<int, int> Enter, Dictionary<int, int> Leave)
    {
        public int At(float p_Ticks) => (int)MathF.Round(p_Ticks * Factor);
        public int EnterAt(float p_Ticks) => Enter.TryGetValue((int)MathF.Round(p_Ticks), out var s_Ticks) ? s_Ticks : At(p_Ticks);
        /// <summary>The old time at which the game leaves the motion of a single shot. A tag at that time moves with it.</summary>
        public int? End { get; init; }

        /// <summary>The part that the game repeats, when a marker of the motion sets it, and its old end.</summary>
        public (int From, int To, int OldTo)? Repeat { get; init; }

        /// <summary>The time from which the soldier aims again, when a marker of the motion sets it.</summary>
        public int? AimFrom { get; init; }

        public int TagAt(float p_Ticks) => (int)MathF.Round(p_Ticks) == End ? LeaveAt(p_Ticks) : At(p_Ticks);
        public int LeaveAt(float p_Ticks) => Leave.TryGetValue((int)MathF.Round(p_Ticks), out var s_Ticks) ? s_Ticks : At(p_Ticks);

        /// <summary>A length that starts at a time. A window stays a window and a point stays a point.</summary>
        public int Length(float p_Start, float p_Length) => p_Length <= 0 ? 0 : System.Math.Max(1, At(p_Start + p_Length) - At(p_Start));
    }

    /// <summary>
    /// Copies the sequences that play a clip, with the times of the motion, when the motion needs other times than the game's
    /// clip. The copy plays the shared clip controller, which the engine replaces like any other.
    /// </summary>
    List<AnimationSequence> Sequences(WeaponMotion p_Motion, LoadedController p_Source, float p_Ticks, Instance p_Replacements)
    {
        var s_Sequences = new List<AnimationSequence>();

        foreach (var s_Source in p_Source.Sequences)
        {
            var s_Retiming = Retime(p_Motion, s_Source, p_Ticks, p_Ticks / p_Source.Clip.Controller.NumTicks, p_Source.CycleBlend);
            var s_SameLength = MathF.Abs(p_Ticks - p_Source.Clip.Controller.NumTicks) < 0.5f;
            var s_FreeHands = FreeHands(s_Source, p_Source);

            if (s_SameLength && s_FreeHands.Count == 0 && s_Retiming.Enter.Count == 0 && s_Retiming.Leave.Count == 0 && s_Retiming.AimFrom == null)
            {
                s_Sequences.Add(s_Source.Times);
                continue;
            }

            if (!s_Source.Plain)
                throw new InvalidDataException($"It cannot have its own times, because the game does more than play '{p_Source.Label}'. " +
                    $"Use a clip with the length of the original, {p_Source.Clip.Controller.NumTicks / AnimationBankWriter.TicksPerSecond:0.00} seconds, and remove its markers.");

            Replace(p_Replacements, SharedKey(Key(s_Source.Sequence)), Sequence(s_Source, s_Retiming, s_FreeHands));
            s_Sequences.Add(Times(s_Source.Times, s_Retiming));
        }

        if (p_Source.Sequences.Count > 0)
            return s_Sequences;

        // Most motions of other players have no sequence. The master of their blend array gives them their times.
        var s_Markers = Set(p_Motion);
        var s_IsRepeated = p_Source.Masters.Any(p_Master => p_Master.Plain && Repeats(p_Master.Times).Any());
        var s_IsTimed = s_Markers.ContainsKey(MotionMarker.AimFrom) || (s_IsRepeated && s_Markers.Count > 0);

        foreach (var s_Master in p_Source.Masters)
        {
            var s_Factor = p_Ticks / (float)s_Master.Sequence["Length"]!;

            s_Sequences.Add(s_IsTimed
                ? ReplaceMaster(p_Motion, s_Master, p_Replacements, () =>
                {
                    var s_Retiming = Retime(p_Motion, s_Master, p_Ticks, s_Factor);
                    Replace(p_Replacements, SharedKey(Key(s_Master.Sequence)), Sequence(s_Master, s_Retiming));
                    return Times(s_Master.Times, s_Retiming);
                })
                : ReplacedMaster(s_Master, p_Replacements) ?? Times(s_Master.Times, new Retiming(s_Factor, [], [])));
        }

        if (!s_IsRepeated)
        {
            foreach (var s_Name in s_Markers.Keys.Where(p_Name => p_Name != MotionMarker.AimFrom))
                WarnUnusedMarker(p_Motion, s_Name, "repeat a part of this motion");
        }

        return s_Sequences;
    }

    /// <summary>The game's tags that take a hand off the weapon. The author's movement moves both hands itself, over the "Hold" of the weapon.</summary>
    static List<Instance> FreeHands(LoadedSequence p_Sequence, LoadedController p_Source) =>
        p_Source is { FirstPerson: true, Below: not null } ? p_Sequence.FreeHands : [];

    /// <summary>The new times of the master of a blend array, when another motion replaced it.</summary>
    AnimationSequence? ReplacedMaster(LoadedSequence p_Master, Instance p_Replacements) =>
        Items(p_Replacements, "Sources").Contains(SharedKey(Key(p_Master.Sequence))) ? m_Masters[p_Master.Times.Id].Times : null;

    /// <summary>
    /// Replaces the master of a blend array and returns its new times. The clips of the array share it, so the first motion that
    /// needs its own replaces it for all of them.
    /// </summary>
    AnimationSequence ReplaceMaster(WeaponMotion p_Motion, LoadedSequence p_Master, Instance p_Replacements, Func<AnimationSequence> p_Replace)
    {
        float? s_AimFrom = Set(p_Motion).TryGetValue(MotionMarker.AimFrom, out var s_Time) ? s_Time : null;

        if (ReplacedMaster(p_Master, p_Replacements) == null)
        {
            var s_New = p_Replace();
            m_Masters[p_Master.Times.Id] = (p_Motion.Name, s_AimFrom, s_New);
            return s_New;
        }

        var (s_First, s_Used, s_Times) = m_Masters[p_Master.Times.Id];
        if (s_AimFrom != null && s_AimFrom != s_Used)
            m_Warnings.Add($"The marker '{MotionMarker.AimFrom}' in {p_Motion.Name} is not used. This motion shares its times with {s_First}. Give both the same marker.");

        return s_Times;
    }

    static IEnumerable<AnimationBranch> Repeats(AnimationSequence p_Times) => p_Times.Leave.Where(p_Leave => p_Leave.Into < p_Leave.Seconds);

    void WarnUnusedMarker(WeaponMotion p_Motion, string p_Name, string p_Missing) =>
        m_Warnings.Add($"{p_Motion.Name} has the marker '{p_Name}', but the game does not {p_Missing}.");

    /// <summary>The markers of a motion that set a time, by their names.</summary>
    static Dictionary<string, float> Set(WeaponMotion p_Motion) => (p_Motion.Markers ?? [])
        .SelectMany(p_Marker => s_TimeMarkers.Where(p_Marker.Is).Select(p_Name => (Name: p_Name, p_Marker.Time)))
        .DistinctBy(p_Marker => p_Marker.Name)
        .ToDictionary(p_Marker => p_Marker.Name, p_Marker => p_Marker.Time);

    /// <summary>
    /// The motion without its <see cref="MotionMarker.AimFrom"/> when the game does not turn the aim down there. In first person
    /// no signal does.
    /// </summary>
    WeaponMotion CheckAim(WeaponMotion p_Motion, LoadedController p_Source)
    {
        if (!Set(p_Motion).ContainsKey(MotionMarker.AimFrom) || p_Source.Sequences.Concat(p_Source.Masters).Any(p_Sequence => p_Sequence is { Plain: true, Aims.Count: > 0 }))
            return p_Motion;

        WarnUnusedMarker(p_Motion, MotionMarker.AimFrom, "turn the aim down in this motion" + (p_Source.FirstPerson ? ". Only motions for other players have that" : ""));
        return p_Motion with
        {
            Markers = p_Motion.Markers!.Where(p_Marker => !p_Marker.Is(MotionMarker.AimFrom)).ToList()
        };
    }

    /// <summary>Tells the author when the motion after <see cref="MotionMarker.AimFrom"/> is too short for the game's own way back.</summary>
    void CheckWayBack(WeaponMotion p_Motion, LoadedSequence p_Source, int p_Marker, Retiming p_Retiming)
    {
        if (p_Retiming.Repeat is { } s_Repeat && p_Marker < s_Repeat.To)
            throw new InvalidDataException($"Its marker '{MotionMarker.AimFrom}' must not be before '{MotionMarker.RepeatTo}'. Else the body would move in each repeat.");

        if (p_Source.Aims.MinBy(p_Tag => (float)SignalCurve.WayBack(Curve(p_Tag))!.Value.From / Curve(p_Tag).Count) is not { } s_Tag)
            return;

        var s_Way = SignalCurve.WayBack(Curve(s_Tag))!.Value;
        var (s_Start, s_Duration) = Window(s_Tag);
        var s_Length = (int)MathF.Round((s_Way.To - s_Way.From) * s_Duration / (Curve(s_Tag).Count - 1));
        var s_End = p_Retiming.TagAt(s_Start) + p_Retiming.Length(s_Start, s_Duration);

        if (p_Marker + s_Length > s_End)
        {
            static string Seconds(int p_Ticks) => FormattableString.Invariant($"{p_Ticks / (float)AnimationBankWriter.TicksPerSecond:0.00}");

            m_Warnings.Add($"In {p_Motion.Name}, the soldier needs {Seconds(s_Length)} seconds to aim again after '{MotionMarker.AimFrom}', " +
                (p_Marker < s_End ? $"but only {Seconds(s_End - p_Marker)} are left. He turns faster." : "but the game has left the motion by then. He turns after it.") +
                $" For the speed of the game, set the marker to {Seconds(System.Math.Max(0, s_End - s_Length))} seconds or earlier.");
        }
    }

    Retiming Retime(WeaponMotion p_Motion, LoadedSequence p_Source, float p_Ticks, float p_Factor, float? p_CycleBlend = null)
    {
        var s_Times = p_Source.Times;

        if (p_CycleBlend is { } s_Blend)
            return RetimeShot(p_Motion, s_Times, p_Ticks, p_Factor, s_Blend);

        var s_Retiming = new Retiming(p_Factor, [], []);
        var s_Repeats = Repeats(s_Times).ToList();
        int? s_AimFrom = null;

        foreach (var (s_Name, s_Time) in Set(p_Motion))
        {
            var s_Marker = Ticks(s_Time);
            if (s_Marker < 0 || s_Marker >= p_Ticks)
                throw new InvalidDataException($"Its marker '{s_Name}' is outside the motion. Move the marker.");

            if (s_Name == MotionMarker.AimFrom)
            {
                s_AimFrom = s_Marker;
                continue;
            }

            var s_From = s_Name == MotionMarker.RepeatFrom;
            var s_To = s_Name == MotionMarker.RepeatTo;
            var s_Old = s_To ? s_Repeats.Select(p_Leave => p_Leave.Seconds)
                : s_Times.Enter.Select(p_Enter => p_Enter.Seconds).Where(p_Enter => s_From ? s_Repeats.Any(p_Leave => p_Leave.Into == p_Enter)
                    : s_Repeats.Count > 0 && s_Times.Leave.All(p_Leave => p_Leave.Into != p_Enter));
            var s_Moved = s_Old.Select(Ticks).ToHashSet();

            if (s_Moved.Count == 0)
                WarnUnusedMarker(p_Motion, s_Name, s_Repeats.Count > 0 ? "start this motion at another time" : "repeat a part of this motion");

            foreach (var s_Ticks in s_Moved)
                (s_To ? s_Retiming.Leave : s_Retiming.Enter)[s_Ticks] = s_Marker;
        }

        void LeaveBefore(AnimationBranch p_Leave, float p_Enter)
        {
            var s_Enter = s_Retiming.EnterAt(Ticks(p_Enter));
            if (s_Retiming.LeaveAt(Ticks(p_Leave.Seconds)) > s_Enter)
                s_Retiming.Leave[Ticks(p_Leave.Seconds)] = s_Enter;
        }

        // A motion that skips forward to a moved time never plays past it first.
        foreach (var s_Skip in s_Times.Leave.Where(p_Leave => p_Leave.Into > p_Leave.Seconds))
            LeaveBefore(s_Skip, s_Skip.Into!.Value);

        // What can leave the motion before the repeated part, such as a shot, still can during all of it.
        foreach (var s_Repeat in s_Repeats)
        {
            foreach (var s_Leave in s_Times.Leave.Where(p_Leave => p_Leave.Seconds <= s_Repeat.Into))
                LeaveBefore(s_Leave, s_Repeat.Into!.Value);
        }

        if (s_Repeats.Any(p_Leave => s_Retiming.EnterAt(Ticks(p_Leave.Into!.Value)) >= s_Retiming.LeaveAt(Ticks(p_Leave.Seconds))))
            throw new InvalidDataException(p_Motion.Frames <= 2 ? "It is a still pose, but the game repeats a part of this motion."
                : $"Its marker '{MotionMarker.RepeatFrom}' must be before '{MotionMarker.RepeatTo}'. " +
                "Without a marker, that time moves with the length of the motion.");

        if (s_Repeats.Count > 0 && Set(p_Motion).Keys.Any(p_Name => p_Name != MotionMarker.RoundsLeft))
        {
            var s_OldTo = s_Repeats.Max(p_Leave => Ticks(p_Leave.Seconds));
            s_Retiming = s_Retiming with { Repeat = (s_Repeats.Min(p_Leave => s_Retiming.EnterAt(Ticks(p_Leave.Into!.Value))), s_Retiming.LeaveAt(s_OldTo), s_OldTo) };
        }

        if (s_AimFrom is not { } s_Aim)
            return s_Retiming;

        CheckWayBack(p_Motion, p_Source, s_Aim, s_Retiming);
        return s_Retiming with { AimFrom = s_Aim };
    }

    static int Ticks(float p_Seconds) => (int)MathF.Round(p_Seconds * AnimationBankWriter.TicksPerSecond);

    static AnimationSequence Times(AnimationSequence p_Times, Retiming p_Retiming)
    {
        static float Seconds(int p_Ticks) => p_Ticks / (float)AnimationBankWriter.TicksPerSecond;

        return new AnimationSequence(p_Times.Id, Seconds(p_Retiming.At(Ticks(p_Times.Start))), Seconds(p_Retiming.At(Ticks(p_Times.End))),
            p_Times.Enter.Select(p_Enter => p_Enter with { Seconds = Seconds(p_Retiming.EnterAt(Ticks(p_Enter.Seconds))) }).ToList(),
            p_Times.Leave.Select(p_Leave => p_Leave with
            {
                Seconds = Seconds(p_Retiming.LeaveAt(Ticks(p_Leave.Seconds))),
                Length = Seconds(p_Retiming.Length(Ticks(p_Leave.Seconds), Ticks(p_Leave.Length))),
                Into = p_Leave.Into is { } s_Into ? Seconds(p_Retiming.EnterAt(Ticks(s_Into))) : null
            }).ToList(),
            p_Times.AimFrom is { } s_AimFrom ? Seconds(p_Retiming.AimFrom ?? System.Math.Max(p_Retiming.At(Ticks(s_AimFrom)), p_Retiming.Repeat?.To ?? 0)) : null);
    }

    /// <summary>Adds a copy of a sequence and its tags with new times, without the tags in p_Left.</summary>
    Instance Sequence(LoadedSequence p_Source, Retiming p_Retiming, List<Instance>? p_Left = null)
    {
        if (p_Retiming.At((float)p_Source.Sequence["Length"]!) > short.MaxValue)
            throw new InvalidDataException("It is too long.");

        var s_Records = p_Source.Tags.Except(p_Left ?? []).Prepend(p_Source.Sequence).ToList();
        var s_First = m_Objects.Count + 1;
        var s_Keys = s_Records.Select((p_Record, p_Index) => (Old: Key(p_Record), New: LocalKey(s_First + p_Index)))
            .ToDictionary(p_Key => p_Key.Old, p_Key => p_Key.New);

        foreach (var s_Record in s_Records)
        {
            var s_Copy = Copy(s_Record, s_Keys);
            s_Copy["__guid"] = s_Keys[Key(s_Record)];
            m_Objects.Add(s_Copy);

            if (s_Record == p_Source.Sequence)
                ScaleSequence(s_Copy, p_Retiming);
            else
                ScaleTag(s_Copy, p_Retiming);

            if (s_Copy.Layout.Name == "FloatGameStateTag" && (p_Retiming.Repeat != null || p_Retiming.AimFrom != null))
                HoldCurve(s_Copy, s_Record, p_Retiming);
        }

        var s_Collections = m_Objects.Skip(s_First - 1).Where(p_Object => p_Object.Layout.Name == "DefaultTagCollectionAsset").ToList();
        var s_Left = (p_Left ?? []).Select(p_Tag => (object?)SharedKey(Key(p_Tag))).ToHashSet();

        foreach (var s_Collection in s_Collections)
        {
            Items(s_Collection, "TagKeys").RemoveAll(s_Left.Contains);
            Items(s_Collection, "MonitoredTagKeys").RemoveAll(s_Left.Contains);
        }

        foreach (var s_Tag in s_Records.Where(p_Record => p_Source.Defaults.ContainsKey(p_Record)))
            SetDefaultBefore(m_Objects[s_First - 1 + s_Records.IndexOf(s_Tag)], p_Source.Defaults[s_Tag], s_Collections, p_Source.Times, p_Retiming);

        return m_Objects[s_First - 1];
    }

    /// <summary>
    /// Adds a tag that sets a signal to its default, in front of a tag that runs when the game repeats the motion. At its start
    /// a tag with ResetOnLeave keeps the value of the signal, and at its end it writes that value back. When the game goes back in
    /// the middle of an update, the new tag starts before the old one ends (StateFlowController::UpdateSubController). It would
    /// keep the value that the old one set, and the signal would have that value after the motion.
    /// </summary>
    void SetDefaultBefore(Instance p_Tag, float p_Default, List<Instance> p_Collections, AnimationSequence p_Times, Retiming p_Retiming)
    {
        var s_Base = (Instance)p_Tag["__base"]!;
        var (s_Start, s_Duration) = Window(p_Tag);

        bool Runs(int p_Ticks) => p_Ticks >= s_Start && p_Ticks <= s_Start + s_Duration;

        if ((byte)s_Base["ResetOnLeave"]! == 0 || !Repeats(p_Times).Any(p_Leave =>
                Runs(p_Retiming.EnterAt(Ticks(p_Leave.Into!.Value))) && Runs(p_Retiming.LeaveAt(Ticks(p_Leave.Seconds)))))
            return;

        var s_Default = FloatTag("Default", (Guid)s_Base["ValueAsset"]!, p_Default, s_Start, s_Duration);

        foreach (var s_Keys in p_Collections.SelectMany(p_Collection => new[] { Items(p_Collection, "TagKeys"), Items(p_Collection, "MonitoredTagKeys") }))
        {
            if (s_Keys.IndexOf(Key(p_Tag)) is >= 0 and var s_At)
                s_Keys.Insert(s_At, s_Default);
        }
    }

    static (float Start, float Duration) Window(Instance p_FloatTag)
    {
        var s_Monitored = (Instance)((Instance)p_FloatTag["__base"]!)["__base"]!;
        return ((float)s_Monitored["Time"]!, (float)s_Monitored["Duration"]!);
    }

    /// <summary>The values of the curve of a tag, or none.</summary>
    static List<byte> Curve(Instance p_Tag) => p_Tag.Layout.Name == "FloatGameStateTag" ? Items(p_Tag, "SplineRaw").Select(p_Value => (byte)p_Value!).ToList() : [];

    /// <summary>
    /// Gives a curve that turns something down or up for a motion, such as the aim, its full effect in all of the repeated part.
    /// Otherwise the effect would be weaker at the start of each repeat, and the body would move. With
    /// <see cref="Retiming.AimFrom"/>, what the motion turns down stays down until then, and it comes back as fast as in the game.
    /// The other parts keep their shape. The curve has one value for each tick.
    /// </summary>
    static void HoldCurve(Instance p_Tag, Instance p_Old, Retiming p_Retiming)
    {
        var s_Values = Curve(p_Old);
        var (s_OldStart, s_OldDuration) = Window(p_Old);
        var (s_Start, s_Duration) = Window(p_Tag);
        var s_Last = s_Values.Count - 1;
        var s_WayBack = p_Retiming.AimFrom != null ? SignalCurve.WayBack(s_Values) : null;
        var s_Known = p_Retiming.Repeat is { } s_Old ? (int)((s_Old.OldTo - s_OldStart) / s_OldDuration * s_Last) : s_Last;
        var s_IsRepeated = p_Retiming.Repeat is { } s_Part && s_Known >= 0 && s_Part.From >= s_Start && s_Part.From <= s_Start + s_Duration;

        if (s_Last < 1 || (!s_IsRepeated && s_WayBack == null))
            return;

        var (s_First, s_Until) = SignalCurve.Effect(s_Values, s_IsRepeated ? s_Known : s_Last);
        var s_From = s_First * s_Duration / s_Last;
        var s_To = s_Until * s_Duration / s_Last;

        if (s_IsRepeated)
        {
            s_From = MathF.Min(p_Retiming.Repeat!.Value.From - s_Start, s_From);
            s_To = MathF.Min(MathF.Max(p_Retiming.Repeat.Value.To - s_Start, s_To), s_Duration);
        }

        var s_Back = s_Duration - s_To;
        var s_Settled = s_Last;

        if (s_WayBack is { } s_Way)
        {
            s_To = System.Math.Clamp(p_Retiming.AimFrom!.Value - s_Start, 0, s_Duration);
            s_From = MathF.Min(s_From, s_To);
            s_Until = s_Way.From;
            s_Settled = s_Way.To;
            s_Back = MathF.Min((s_Settled - s_Until) * s_OldDuration / s_Last, s_Duration - s_To);
        }

        float At(float p_Ticks) => p_Ticks < s_From ? p_Ticks / s_From * s_First
            : p_Ticks <= s_To ? s_First
            : p_Ticks < s_To + s_Back ? s_Until + (p_Ticks - s_To) / s_Back * (s_Settled - s_Until)
            : s_Last;

        var s_New = Items(p_Tag, "SplineRaw");
        s_New.Clear();

        for (var s_Ticks = 0; s_Ticks <= s_Duration; s_Ticks++)
            s_New.Add((byte)MathF.Round(SignalCurve.Between(s_Values, At(s_Ticks))));
    }

    static void ScaleSequence(Instance p_Sequence, Retiming p_Retiming)
    {
        p_Sequence["Length"] = (float)p_Retiming.At((float)p_Sequence["Length"]!);

        foreach (var s_Animation in Items(p_Sequence, "Tracks").Cast<Instance>().SelectMany(p_Track => Items(p_Track, "Anims")).Cast<Instance>())
        {
            foreach (var s_Field in new[] { "StartInTime", "EndInTime" })
                s_Animation[s_Field] = (short)p_Retiming.At((short)s_Animation[s_Field]!);
        }
    }

    static void ScaleTag(Instance p_Tag, Retiming p_Retiming)
    {
        if (p_Tag.Layout.Name == "BranchInWindowTag")
        {
            p_Tag["Time"] = (float)p_Retiming.EnterAt((float)p_Tag["Time"]!);
            p_Tag["TuningOffset"] = (float)p_Retiming.At((float)p_Tag["TuningOffset"]!);
        }
        else if (p_Tag.Layout.Name == "BranchOutPointTag")
        {
            var s_Time = (float)p_Tag["Time"]!;
            var s_Trigger = (float)p_Tag["Trigger"]!;
            p_Tag["Time"] = (float)p_Retiming.LeaveAt(s_Time);
            p_Tag["Length"] = (float)p_Retiming.Length(s_Time, (float)p_Tag["Length"]!);
            p_Tag["Trigger"] = (float)(s_Trigger == s_Time ? p_Retiming.LeaveAt(s_Time) : p_Retiming.At(s_Trigger));

            foreach (var s_Field in new[] { "StartTuningOffset", "EndTuningOffset", "BufferStartTime", "BufferTuningOffset", "BufferLength", "BufferTuningOffsetLength", "BranchInBufferDelay" })
                p_Tag[s_Field] = (float)p_Retiming.At((float)p_Tag[s_Field]!);
        }
        else
        {
            // The time of the other tags is in the tag or in one of its bases. Their curves run over the tag's duration.
            for (var s_Part = p_Tag; s_Part != null; s_Part = s_Part.Has("__base") ? s_Part["__base"] as Instance : null)
            {
                if (!s_Part.Has("Time") || !s_Part.Has("Duration"))
                    continue;

                var s_Time = (float)s_Part["Time"]!;
                s_Part["Time"] = (float)p_Retiming.TagAt(s_Time);
                s_Part["Duration"] = (float)p_Retiming.Length(s_Time, (float)s_Part["Duration"]!);
            }
        }
    }

    /// <summary>A copy of a record of the shared banks. It names the copied records by their new keys.</summary>
    Instance Copy(Instance p_Source, Dictionary<Guid, Guid> p_Keys)
    {
        var s_Layout = Adopt(p_Source.Layout);

        if (p_Source.Header != null)
            m_Used.Add(s_Layout);

        var s_Copy = new Instance(s_Layout, p_Source.Header != null ? new Data { LayoutHash = s_Layout.Hash } : null);

        for (var i = 0; i < s_Layout.Fields.Length; i++)
            s_Copy.Values[i] = s_Layout.Fields[i].Name == "__guid" ? Guid.Empty : Value(p_Source.Values[i]);

        return s_Copy;

        object? Value(object? p_Value) => p_Value switch
        {
            Guid s_Key => p_Keys.TryGetValue(s_Key, out var s_New) ? s_New : SharedKey(s_Key),
            Instance s_Instance => Copy(s_Instance, p_Keys),
            List<object?> s_List => s_List.Select(Value).ToList(),
            _ => p_Value
        };
    }

    /// <summary>A layout of the shared banks in this bank, which keeps one of each name.</summary>
    LayoutHeader Adopt(LayoutHeader p_Layout)
    {
        if (m_Layouts.TryGetValue(p_Layout.Name, out var s_Known))
            return s_Known.Hash == p_Layout.Hash && s_Known.Fields.Length == p_Layout.Fields.Length ? s_Known
                : throw new InvalidDataException($"The game's banks hold another {p_Layout.Name}.");

        var s_Layout = m_Layouts[p_Layout.Name] = new LayoutHeader
        {
            Name = p_Layout.Name, Hash = p_Layout.Hash, DataSize = p_Layout.DataSize, Alignment = p_Layout.Alignment,
            Recorded = p_Layout.Recorded, Native = p_Layout.Native, MinSlot = p_Layout.MinSlot, MaxSlot = p_Layout.MaxSlot
        };
        s_Layout.Fields = p_Layout.Fields.Select(p_Field => new EntryHeader
        {
            Id = p_Field.Id, Name = p_Field.Name, NameOffset = p_Field.NameOffset, LayoutHash = p_Field.LayoutHash,
            Layout = p_Field.Layout == null ? null : Adopt(p_Field.Layout), ElementSize = p_Field.ElementSize, Offset = p_Field.Offset,
            Count = p_Field.Count, Flags = p_Field.Flags, ElementAlign = p_Field.ElementAlign, RLE = p_Field.RLE
        }).ToArray();
        return s_Layout;
    }

    static Guid SharedKey(Guid p_Key) => SharedKey(new AntGuid { Value = p_Key.ToByteArray() });
}
