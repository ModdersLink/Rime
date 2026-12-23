using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Animation;
using RimeLib.Animation.EA.GenericData;
using RimeLib.Animation.EA.Types;

namespace Rimelib.Animation.Frostbite2_0.Frostbite
{
    /// <summary>
    /// A sequence with its times and the records that hold them: its tag collection set, the collections and their tags.
    /// <see cref="Plain"/> is true when it does nothing but play one clip from its start at its own speed.
    /// </summary>
    internal sealed record LoadedSequence(AnimationSequence Times, Instance Sequence, List<Instance> Tags, bool Plain)
    {
        /// <summary>The value that a float signal has without a motion, by the tag that changes it.</summary>
        public Dictionary<Instance, float> Defaults { get; init; } = new();

        /// <summary>The tags that turn the aim of other players down, see AnimationInspector.Inspection.TurnsAimDown.</summary>
        public List<Instance> Aims { get; init; } = new();

        /// <summary>The tags that take a hand off the weapon, see AnimationInspector.Inspection.FreesHand.</summary>
        public List<Instance> FreeHands { get; init; } = new();
    }

    /// <summary>The curve with which a FloatGameStateTag changes a signal over its duration.</summary>
    internal static class SignalCurve
    {
        /// <summary>The first and the last value of a curve with its full effect, looked for up to a value.</summary>
        public static (int First, int Last) Effect(List<byte> p_Curve, int p_Known)
        {
            var s_Full = p_Curve.Take(p_Known + 1).MaxBy(p_Value => Math.Abs(p_Value - p_Curve[0]));
            var s_First = p_Curve.IndexOf(s_Full);
            return (s_First, p_Curve.FindIndex(s_First, p_Value => p_Value != s_Full) is > 0 and var s_Next ? s_Next - 1 : p_Curve.Count - 1);
        }

        /// <summary>The value of a signal at a time after the start of its tag. It stays after the end.</summary>
        public static float At(ant.FloatGameStateTag p_Tag, float p_Time)
        {
            if (p_Tag.SplineRaw.Count == 0)
                return p_Tag.Spline.Count == 0 ? p_Tag.Value : p_Tag.Value * p_Tag.Spline[^1];

            var s_At = p_Tag.Duration <= 0 ? p_Tag.SplineRaw.Count - 1 : Math.Clamp((p_Time - p_Tag.Time) / p_Tag.Duration, 0f, 1f) * (p_Tag.SplineRaw.Count - 1);
            return p_Tag.Value / byte.MaxValue * Between(p_Tag.SplineRaw, s_At);
        }

        /// <summary>The value of a curve at a place between two of its values.</summary>
        public static float Between(List<byte> p_Curve, float p_At)
        {
            var s_From = Math.Min((int)p_At, p_Curve.Count - 1);
            var s_To = Math.Min(s_From + 1, p_Curve.Count - 1);
            return p_Curve[s_From] + (p_Curve[s_To] - p_Curve[s_From]) * (p_At - s_From);
        }

        /// <summary>
        /// The part of a curve in which a signal that the motion turns down comes back, or null when the motion turns nothing down.
        /// The last values change the signal by less than one step.
        /// </summary>
        public static (int From, int To)? WayBack(List<byte> p_Curve)
        {
            if (p_Curve.Count == 0 || p_Curve.Min() == p_Curve[0] || p_Curve[^1] <= (p_Curve[0] + p_Curve.Min()) / 2)
                return null;

            return (Effect(p_Curve, p_Curve.Count - 1).Last, p_Curve.FindLastIndex(p_Value => Math.Abs(p_Value - p_Curve[^1]) > 1) + 1);
        }
    }

    public partial class AnimationInspector
    {
        private sealed partial class Inspection
        {
            /// <summary>The signal that says which hands the pose of the weapon moves in first person.</summary>
            private const string c_HandSignal = "1P.BlendHandsIK";

            private readonly Dictionary<Record, List<AnimationSequence>> m_Played = new();
            private readonly Dictionary<Record, List<AnimationSequence>> m_Masters = new();

            /// <summary>The ticks in which other players see the first weapon blend into its "cycle" clips. 0 without such clips.</summary>
            private float? m_CycleBlend;

            private static void Keep(Dictionary<Record, List<AnimationSequence>> p_Kept, Record p_Clip, IEnumerable<AnimationSequence> p_Sequences)
            {
                if (!p_Kept.TryGetValue(p_Clip, out var s_Sequences))
                    p_Kept[p_Clip] = s_Sequences = new List<AnimationSequence>();

                s_Sequences.AddRange(p_Sequences.Where(p_Sequence => s_Sequences.All(p_Known => p_Known.Id != p_Sequence.Id)));
            }

            /// <summary>The times of a master, in seconds of the clip that the master itself plays.</summary>
            private AnimationSequence? MasterTimes(Record p_Master, bool p_FirstPerson, Dictionary<Record, List<ant.StateFlowTransitionAsset>> p_Returns) =>
                ((ant.ActorControllerAsset)p_Master.Object).Tracks is [{ Anims: [{ } s_Animation] }] && Single(s_Animation.Asset) is { } s_Clip
                    ? SequenceOf(p_Master, false, p_FirstPerson, s_Clip, p_Returns) : null;

            private List<LoadedSequence> Sequences(Dictionary<Record, List<AnimationSequence>> p_Kept, Record p_Clip) =>
                (p_Kept.GetValueOrDefault(p_Clip) ?? new List<AnimationSequence>()).Select(p_Times =>
                {
                    var s_Record = RecordOf(p_Times.Id);
                    var s_Tags = new List<Record>();

                    if (((ant.ActorControllerAsset)s_Record.Object).TagCollectionSet is { IsNullRef: false } s_Reference)
                    {
                        var s_Set = Single(s_Reference) ?? throw new InvalidDataException($"The tags of {s_Record.Object.ObjectName} are in no loaded bank.");
                        var s_Collections = Named(s_Set);
                        s_Tags = s_Collections.Prepend(s_Set).Concat(s_Collections.SelectMany(Named)).Distinct().ToList();
                    }

                    return new LoadedSequence(p_Times, s_Record.Stored, s_Tags.Select(p_Tag => p_Tag.Stored).ToList(), Plain(s_Record))
                    {
                        Defaults = s_Tags.Where(p_Tag => p_Tag.Stored.Layout.Name == "FloatGameStateTag"
                                && Single(((ant.FloatGameStateTag)p_Tag.Object).ValueAsset)?.Object is ant.FloatAsset)
                            .ToDictionary(p_Tag => p_Tag.Stored, p_Tag => ((ant.FloatAsset)Single(((ant.FloatGameStateTag)p_Tag.Object).ValueAsset)!.Object).Default),
                        Aims = p_Times.AimFrom == null ? new List<Instance>() : s_Tags.Where(p_Tag => TurnsAimDown(p_Tag.Object)).Select(p_Tag => p_Tag.Stored).ToList(),
                        FreeHands = s_Tags.Where(p_Tag => FreesHand(p_Tag.Object)).Select(p_Tag => p_Tag.Stored).ToList()
                    };
                }).ToList();

            /// <summary>
            /// Whether a tag turns down a signal that is the weight of a layer, and brings it back. In third person these are the
            /// signals of the aim: AimTransp_SIG, and SupportedAiming_SIG on a bipod. A reload also turns down the signals of the
            /// lean, of "Fire" and of the pose of the weapon, but nothing in the game's banks reads them.
            /// </summary>
            private bool TurnsAimDown(AntObject? p_Tag) => p_Tag is ant.FloatGameStateTag s_Tag && SignalCurve.WayBack(s_Tag.SplineRaw) != null
                && Single(s_Tag.ValueAsset) is { } s_Signal && m_Users.GetValueOrDefault(s_Signal.Key)?.Any(p_User => p_User.User.Object is ant.LayersControllerAsset) == true;

            /// <summary>
            /// Whether a tag takes a hand off the weapon in first person. The pose of the weapon lies over the idle of the rifle, and
            /// this signal says for which hands. A crawl or a vault frees the left hand with it.
            /// </summary>
            private bool FreesHand(AntObject? p_Tag) => p_Tag is ant.FloatGameStateTag s_Tag && Single(s_Tag.ValueAsset)?.Object is ant.FloatAsset { ObjectName: c_HandSignal };

            private List<Record> Named(Record p_Record) => p_Record.Imports.Select(p_Import => Targets(p_Import) is [var s_Target] ? s_Target
                : throw new InvalidDataException($"{p_Import.Field} of {p_Record.Object.ObjectName} is in no loaded bank.")).ToList();

            /// <summary>
            /// Whether the engine plays a sequence as a TaggingController, which is what ActorControllerAsset::CreateController
            /// decides by the content flags, and nothing else on the way reads its length (SequenceContainer).
            /// </summary>
            private bool Plain(Record p_Sequence)
            {
                const uint c_SingleClip = 2;
                const uint c_NeedsActor = 0x161;

                var s_Sequence = (ant.ActorControllerAsset)p_Sequence.Object;
                var s_Flags = (uint)p_Sequence.Stored["ActorContentFlags"]!;

                return (s_Flags & c_SingleClip) != 0 && (s_Flags & c_NeedsActor) == 0
                    && s_Sequence.Tracks is [{ Anims: [{ StartTime: 0, Scale: 1f }] }]
                    && (m_Users.GetValueOrDefault(p_Sequence.Key) ?? new List<(Record, Import)>()).Select(p_User => p_User.User.Object)
                        .OfType<ant.SequenceContainerAsset>().All(p_Container => p_Container.ActorAssets.Count == 1 && p_Container.TagCollectionSet.IsNullRef);
            }

            /// <summary>
            /// The transitions between state flow nodes that play the same sequence for a weapon, by that sequence. The
            /// loop of a shell by shell reload is one.
            /// </summary>
            private Dictionary<Record, List<ant.StateFlowTransitionAsset>> Returns(Dictionary<Record, HashSet<Record>> p_Played, Dictionary<uint, int> p_Choices)
            {
                var s_Returns = new Dictionary<Record, List<ant.StateFlowTransitionAsset>>();

                foreach (var (s_Node, s_Sequences) in p_Played)
                {
                    foreach (var s_Reference in ((ant.StateFlowNodeControllerAsset)s_Node.Object).Transitions)
                    {
                        if (Single(s_Reference)?.Object is not ant.StateFlowTransitionAsset s_Transition || !Enterable(s_Transition, p_Choices)
                            || Single(s_Transition.To) is not { } s_To || !p_Played.TryGetValue(s_To, out var s_Next))
                            continue;

                        foreach (var s_Sequence in s_Sequences.Where(s_Next.Contains))
                        {
                            if (!s_Returns.TryGetValue(s_Sequence, out var s_Transitions))
                                s_Returns[s_Sequence] = s_Transitions = new List<ant.StateFlowTransitionAsset>();

                            s_Transitions.Add(s_Transition);
                        }
                    }
                }

                return s_Returns;
            }

            /// <summary>The longest time in ticks in which a state flow blends into one of the clips, or 0.</summary>
            private float BlendInto(Dictionary<Record, HashSet<Record>> p_Played, Dictionary<uint, int> p_Choices, IEnumerable<AnimationWeaponClip> p_Clips)
            {
                var s_Sequences = p_Clips.Select(p_Clip => RecordOf(p_Clip.Controller)).SelectMany(p_Clip => m_Played[p_Clip].Concat(m_Masters[p_Clip]))
                    .Select(p_Sequence => RecordOf(p_Sequence.Id)).ToHashSet();
                var s_Nodes = p_Played.Where(p_Node => p_Node.Value.Overlaps(s_Sequences)).Select(p_Node => p_Node.Key).ToHashSet();

                return p_Played.Keys.SelectMany(p_Node => ((ant.StateFlowNodeControllerAsset)p_Node.Object).Transitions)
                    .Select(p_Reference => Single(p_Reference)?.Object).OfType<ant.StateFlowTransitionAsset>()
                    .Where(p_Transition => Enterable(p_Transition, p_Choices) && Single(p_Transition.To) is { } s_To && s_Nodes.Contains(s_To))
                    .Select(p_Transition => Single(p_Transition.OverrideBlend)?.Object).OfType<ant.IBlendAsset>()
                    .Select(p_Blend => p_Blend.BlendTime).DefaultIfEmpty().Max();
            }

            /// <summary>The sequences that a state flow node plays for a weapon, without those of a state flow inside it.</summary>
            private HashSet<Record> PlayedSequences(Record p_Node, Dictionary<uint, int> p_Choices)
            {
                var s_Sequences = new HashSet<Record>();
                var s_Seen = new HashSet<Record>();
                var s_Stack = new Stack<Record>();

                if (Single(((ant.StateFlowNodeControllerAsset)p_Node.Object).SubjectController) is { } s_Subject)
                    s_Stack.Push(s_Subject);

                while (s_Stack.TryPop(out var s_Record))
                {
                    if (!s_Seen.Add(s_Record))
                        continue;

                    switch (s_Record.Object)
                    {
                        case ant.ActorControllerAsset:
                            s_Sequences.Add(s_Record);
                            continue;

                        case ant.SignalBlendArrayControllerAsset s_Blend when Single(s_Blend.MasterController) is { } s_Master:
                            s_Sequences.Add(s_Master);
                            continue;

                        case ant.StateFlowNodeControllerAsset:
                            continue;

                        case ant.IndexChooserControllerAsset s_Index when TryChoose(s_Index, p_Choices, out var s_Branch):
                            if (s_Branch != null)
                                s_Stack.Push(s_Branch);

                            continue;
                    }

                    foreach (var s_Import in s_Record.Imports)
                    {
                        if (Targets(s_Import) is [var s_Target] && s_Target.Object is not ant.AnimationAsset)
                            s_Stack.Push(s_Target);
                    }
                }

                return s_Sequences;
            }

            /// <summary>
            /// The times of a sequence in seconds of a clip, or null when the sequence does not time the clip. A sequence
            /// plays its own clips tick by tick. The clips of a blend array follow its master sequence by phase, whatever
            /// their length.
            /// </summary>
            private AnimationSequence? SequenceOf(Record p_Sequence, bool p_Master, bool p_FirstPerson, Record p_Clip,
                Dictionary<Record, List<ant.StateFlowTransitionAsset>> p_Returns)
            {
                var s_Sequence = (ant.ActorControllerAsset)p_Sequence.Object;
                var s_Start = 0f;
                var s_End = s_Sequence.Length;
                var s_Offset = 0f;
                float s_Scale;

                if (p_Master)
                {
                    if (s_Sequence.Length <= 0f)
                        return null;

                    s_Scale = ((ant.ClipControllerAsset)p_Clip.Object).NumTicks / s_Sequence.Length;
                }
                else
                {
                    var s_Animation = s_Sequence.Tracks.SelectMany(p_Track => p_Track?.Anims ?? new List<ant.SequenceAnimation?>())
                        .FirstOrDefault(p_Animation => p_Animation != null && Single(p_Animation.Asset) == p_Clip);

                    if (s_Animation == null)
                        return null;

                    s_Offset = s_Animation.StartTime;
                    s_Start = s_Animation.StartTime + s_Animation.StartInTime;
                    s_End = s_Animation.StartTime + s_Animation.EndInTime;
                    s_Scale = s_Animation.Scale;
                }

                float Seconds(float p_Ticks) => (p_Ticks - s_Offset) * s_Scale / c_TicksPerSecond;

                var s_Collections = Single(s_Sequence.TagCollectionSet)?.Object is ant.TagCollectionSetAsset s_Set
                    ? s_Set.TagCollectionKeys.Select(p_Key => Single(p_Key)?.Object).ToList() : new List<AntObject?>();
                var s_EnterTags = s_Collections.OfType<ant.BranchInTagCollectionAsset>().SelectMany(p_Tags => p_Tags.TagKeys)
                    .Select(p_Key => Single(p_Key)?.Object).OfType<ant.BranchInWindowTag>().ToList();
                var s_LeaveTags = s_Collections.OfType<ant.BranchOutTagCollectionAsset>().SelectMany(p_Tags => p_Tags.TagKeys)
                    .Select(p_Key => Single(p_Key)?.Object).OfType<ant.BranchOutPointTag>().ToList();

                float? Into(Record p_Branch)
                {
                    var s_Return = p_Returns.GetValueOrDefault(p_Sequence)?.FirstOrDefault(p_Transition => Single(p_Transition.BranchWindowTypeAsset) == p_Branch);

                    if (s_Return == null)
                        return null;

                    var s_Type = Single(s_Return.BranchInWindowTypeAsset);
                    var s_Tag = s_EnterTags.FirstOrDefault(p_Tag => s_Return.BranchInAny || s_Type != null && Single(p_Tag.BranchType) == s_Type);
                    return Seconds(s_Tag?.Time ?? 0f);
                }

                var s_Enter = new List<AnimationBranch>();
                var s_Leave = new List<AnimationBranch>();

                foreach (var s_Tag in s_EnterTags.OrderBy(p_Tag => p_Tag.Time))
                {
                    if (Single(s_Tag.BranchType) is { } s_Type)
                        s_Enter.Add(new AnimationBranch(s_Type.Object.ObjectName, Seconds(s_Tag.Time), 0f));
                }

                foreach (var s_Tag in s_LeaveTags.OrderBy(p_Tag => p_Tag.Time))
                {
                    if (Single(s_Tag.BranchTypeAsset) is { } s_Type)
                        s_Leave.Add(new AnimationBranch(s_Type.Object.ObjectName, Seconds(s_Tag.Time), s_Tag.Length * s_Scale / c_TicksPerSecond, Into(s_Type)));
                }

                var s_AimFrom = p_FirstPerson ? null : s_Collections.OfType<ant.DefaultTagCollectionAsset>().SelectMany(p_Tags => p_Tags.TagKeys)
                    .Select(p_Key => Single(p_Key)?.Object).Where(TurnsAimDown).Cast<ant.FloatGameStateTag>()
                    .Select(p_Tag => (float?)(p_Tag.Time + SignalCurve.WayBack(p_Tag.SplineRaw)!.Value.From * p_Tag.Duration / (p_Tag.SplineRaw.Count - 1))).Min();

                return new AnimationSequence(p_Sequence.Id, Seconds(s_Start), Seconds(s_End), s_Enter, s_Leave, s_AimFrom is { } s_Time ? Seconds(s_Time) : null,
                    p_Master ? null : AssetIdOf(p_Sequence));
            }
        }
    }
}
