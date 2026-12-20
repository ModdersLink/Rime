using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Animation.Authoring;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;

namespace RimeLib.Animation.Frostbite2_0.Authoring;

/// <summary>
/// Builds a Frostbite 2 skeleton and AnimationSet bank from authored bones, clips and a state machine. The skeleton
/// starts with the engine's reference and trajectory joints.
/// </summary>
public class AnimationBuilder : IAnimationBuilder
{
    internal const int HelperCount = 2;
    internal const int ReferenceJoint = 0;
    internal const int TrajectoryJoint = 1;

    static readonly string[] s_Helpers = ["Reference", "AITrajectory"];

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public JointMap Joints(IReadOnlyList<Joint> p_Bones)
    {
        if (p_Bones is null || p_Bones.Count == 0)
            throw new InvalidDataException("A skeleton needs at least one bone.");
        if (p_Bones.Count + HelperCount > byte.MaxValue)
            throw new InvalidDataException($"A model skeleton needs {HelperCount} helper bones and at most {byte.MaxValue - HelperCount} user bones.");

        var s_Names = new List<string>(s_Helpers);
        var s_Native = new List<int>();
        for (var i = 0; i < p_Bones.Count; i++)
        {
            var s_Bone = p_Bones[i];
            var s_Name = s_Bone?.Name?.Replace('.', '_');
            if (string.IsNullOrEmpty(s_Name) || s_Name.Length > 252 || s_Name.Any(c => !char.IsAscii(c) || c == '\0') ||
                s_Names.Contains(s_Name, StringComparer.OrdinalIgnoreCase))
                throw new InvalidDataException($"Invalid or duplicate joint name '{s_Name}'.");
            if (s_Bone!.Parent < -1 || s_Bone.Parent >= i || s_Bone.Bind is not { Length: 16 } || s_Bone.Bind.Any(v => !float.IsFinite(v)))
                throw new InvalidDataException($"Invalid parent order or bind matrix for {s_Name}.");

            s_Native.Add(s_Names.Count);
            s_Names.Add(s_Name);
        }

        return new JointMap(s_Names, s_Native, ReferenceJoint, TrajectoryJoint);
    }

    public AnimationBuild Build(AnimationInput p_Input, JointMap p_Joints)
    {
        if (p_Input is null || string.IsNullOrWhiteSpace(p_Input.Name) || p_Input.Bones is null || p_Input.Clips is null)
            throw new InvalidDataException("Animation needs a name, bones and clips.");

        Validate(p_Input);

        var s_Skeleton = Skeleton(p_Input, p_Joints);
        var s_Writer = new AnimationBankWriter();
        var s_Bank = s_Writer.Write(p_Input, s_Skeleton, p_Joints.Names, out var s_Selectors);
        var s_Build = new AnimationBuild(s_Skeleton, s_Bank, p_Joints, s_Writer.Conditions, s_Selectors, Slots(p_Input, s_Selectors));
        Check(p_Input, s_Build, AnimationBankReader.Read(s_Bank));
        return s_Build;
    }

    /// <summary>The state machine, when there is one, takes the first slot. The clips follow in input order.</summary>
    static AnimationSlots Slots(AnimationInput p_Input, AnimationSelectors p_Selectors)
    {
        var s_First = p_Input.Graph is { States.Count: > 0 } ? 1 : 0;
        return new AnimationSlots(s_First == 1 ? 0 : null, Enumerable.Range(s_First, p_Selectors.Clips.Count - s_First).ToList());
    }

    static void Validate(AnimationInput p_Input)
    {
        var s_Users = p_Input.Bones.Count;
        var s_Ids = p_Input.Clips.Count == 0 ? new HashSet<string> { "rest" } : new HashSet<string>();
        foreach (var s_Clip in p_Input.Clips)
        {
            if (s_Clip is null || string.IsNullOrEmpty(s_Clip.Id) || !s_Ids.Add(s_Clip.Id))
                throw new InvalidDataException($"Clip {s_Clip?.Name} needs a unique id.");
            if (!float.IsFinite(s_Clip.Rate) || s_Clip.Rate <= 0 || s_Clip.Frames is < 1 or > 65536 ||
                s_Clip.Samples?.Length != s_Clip.Frames * s_Users * 8 || s_Clip.Samples.Any(v => !float.IsFinite(v)))
                throw new InvalidDataException($"Invalid frame count, rate or sample data in {s_Clip.Name}.");
        }

        if (p_Input.Graph is not { States.Count: > 0 } s_Graph)
            return;

        var s_States = new HashSet<string>();
        foreach (var s_State in s_Graph.States)
        {
            if (s_State is null || string.IsNullOrEmpty(s_State.Id) || !s_States.Add(s_State.Id))
                throw new InvalidDataException($"State {s_State?.Name} needs a unique id.");
            if (s_State.Clip is null || !s_Ids.Contains(s_State.Clip))
                throw new InvalidDataException($"State {s_State.Name} needs a clip from this skeleton.");
        }

        if (s_Graph.Initial is null || !s_States.Contains(s_Graph.Initial))
            throw new InvalidDataException("Choose the initial state for this animation graph.");

        foreach (var s_Rule in s_Graph.Transitions ?? [])
        {
            if (s_Rule is null || s_Rule.From is null || s_Rule.To is null || !s_States.Contains(s_Rule.From) ||
                !s_States.Contains(s_Rule.To) || string.IsNullOrEmpty(s_Rule.Input) || s_Rule.Op is not (">" or "<") ||
                !float.IsFinite(s_Rule.Value) || !float.IsFinite(s_Rule.Blend) || s_Rule.Blend < 0)
                throw new InvalidDataException($"Invalid transition from {s_Rule?.From} to {s_Rule?.To}.");
        }
    }

    /// <summary>The affine part of a matrix, as a skeleton stores it.</summary>
    static Matrix4x4 Affine(Matrix4x4 m) => new(m.M11, m.M12, m.M13, 0, m.M21, m.M22, m.M23, 0, m.M31, m.M32, m.M33, 0, m.M41, m.M42, m.M43, 1);

    static NativeSkeleton Skeleton(AnimationInput p_Input, JointMap p_Joints)
    {
        var s_Parents = new List<int> { -1, ReferenceJoint };
        var s_Model = new List<Matrix4x4> { Matrix4x4.Identity, Matrix4x4.Identity };
        var s_Local = new List<Matrix4x4> { Matrix4x4.Identity, Matrix4x4.Identity };
        var s_Inverse = new List<Matrix4x4> { Matrix4x4.Identity, Matrix4x4.Identity };
        for (var i = 0; i < p_Input.Bones.Count; i++)
        {
            var s_Name = p_Joints.Names[p_Joints.Native[i]];
            var s_Parent = p_Input.Bones[i].Parent < 0 ? TrajectoryJoint : p_Joints.Native[p_Input.Bones[i].Parent];

            // Blender stores columns. System.Numerics uses row vectors, so multiply in reverse order.
            var b = p_Input.Bones[i].Bind;
            var s_ModelBind = new Matrix4x4(b[0], b[1], b[2], b[3], b[4], b[5], b[6], b[7],
                b[8], b[9], b[10], b[11], b[12], b[13], b[14], b[15]);
            if (!Matrix4x4.Invert(s_ModelBind, out var s_InverseBind))
                throw new InvalidDataException($"Singular bind matrix for {s_Name}.");

            s_Parents.Add(s_Parent);
            s_Model.Add(Affine(s_ModelBind));
            s_Local.Add(Affine(s_ModelBind * s_Inverse[s_Parent]));
            s_Inverse.Add(s_InverseBind);
        }

        return new NativeSkeleton(p_Input.Name + "_Skeleton", s_Parents, s_Model, s_Local);
    }

    /// <summary>Compares the bank as read back with what the input asked for. Throws naming the first difference.</summary>
    static void Check(AnimationInput p_Input, AnimationBuild p_Build, AnimationReadback p_Read)
    {
        var s_Skeleton = p_Build.Skeleton;
        void Require(bool p_Ok, string p_What)
        {
            if (!p_Ok)
                throw new InvalidDataException($"The animation bank reads back with a different {p_What}.");
        }

        Require(p_Read.Joints.Select(p_J => p_J.Name).SequenceEqual(p_Build.Joints.Names) &&
                p_Read.Joints.Select(p_J => p_J.Parent).SequenceEqual(s_Skeleton.Parents), "joint hierarchy");

        var s_Rest = new List<float>();
        for (var i = 0; i < p_Read.Joints.Count; i++)
        {
            var (s, q, p) = AnimationBankWriter.LocalBind(s_Skeleton, p_Build.Joints.Names, i);
            var s_Joint = p_Read.Joints[i];
            Require(s_Joint.Rotation == q && s_Joint.Translation == p && s_Joint.Scale == s, $"bind pose of {s_Joint.Name}");
            if (i >= HelperCount)
                s_Rest.AddRange([q.X, q.Y, q.Z, q.W, p.X, p.Y, p.Z, s.X]);
        }

        var s_Clips = AnimationBankWriter.Clips(p_Input, s_Rest.ToArray());
        Require(p_Read.Clips.Count == s_Clips.Count, "clip count");
        var s_Graph = p_Input.Graph is { States.Count: > 0 } ? p_Input.Graph : null;
        var s_First = s_Graph == null ? 0 : 1;
        var s_Selectors = p_Build.Selectors;
        var s_Slots = p_Build.Slots;
        Require(s_Selectors.Clips.Count == s_Clips.Count + s_First && s_Selectors.Looping.Count == s_Clips.Count + s_First &&
                s_Slots.Clips.Count == s_Clips.Count, "selector count");
        Require(p_Read.Objects[s_Selectors.Actor] == "ActorAsset" && p_Read.Objects[s_Selectors.SceneOpMatrix] == "SceneOpMatrixAsset",
            "actor or scene selector");

        var s_Joints = p_Read.Joints.Count;
        var s_Users = s_Joints - HelperCount;
        for (var c = 0; c < s_Clips.Count; c++)
        {
            var s_Clip = s_Clips[c];
            var s_Back = p_Read.Clips[c];
            var s_Keys = System.Math.Max(2, s_Clip.Frames);
            var s_Ticks = (s_Keys - 1) * AnimationBankWriter.TicksPerSecond / s_Clip.Rate;
            Require(s_Back.Controller == s_Selectors.Clips[s_Slots.Clips[c]] && s_Back.Loop == s_Selectors.Looping[s_Slots.Clips[c]] &&
                    s_Back.Name == s_Clip.Name && s_Back.AnimId == RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Clip.Id) && s_Back.Keys == s_Keys &&
                    s_Back.Rate == s_Clip.Rate && s_Back.Ticks == s_Ticks && s_Back.LoopEnd == s_Ticks, $"timing of clip {s_Clip.Name}");

            for (var k = 0; k < s_Keys; k++)
            {
                var s_Source = System.Math.Min(k, s_Clip.Frames - 1) * s_Users * 8;
                for (var j = 0; j < s_Joints; j++)
                {
                    var s_At = (k * s_Joints + j) * 10;
                    ReadOnlySpan<float> s_Expected = j < HelperCount
                        ? [0, 0, 0, 1, 0, 0, 0, 1, 1, 1]
                        : SampleOf(s_Clip.Samples.AsSpan(s_Source + (j - HelperCount) * 8, 8));
                    Require(s_Back.Samples.AsSpan(s_At, 10).SequenceEqual(s_Expected), $"key {k} of {p_Read.Joints[j].Name} in clip {s_Clip.Name}");
                }
            }
        }

        if (s_Graph == null)
        {
            Require(p_Read.Graph == null && s_Slots.Graph == null && p_Build.Conditions.Count == 0, "state machine");
            return;
        }

        Require(s_Slots.Graph is { } s_GraphSlot && p_Read.Graph == s_Selectors.Clips[s_GraphSlot] && p_Read.Graph == s_Selectors.Looping[s_GraphSlot],
            "state machine selector");
        var s_StateIds = s_Graph.States.Select(p_S => p_S.Id).ToList();
        var s_ClipIds = s_Clips.Select(p_C => p_C.Id).ToList();
        Require(p_Read.Initial == s_StateIds.IndexOf(s_Graph.Initial), "initial state");
        Require(p_Read.States.Select(p_S => (p_S.Name, p_S.Clip))
            .SequenceEqual(s_Graph.States.Select(p_S => (p_S.Name, s_ClipIds.IndexOf(p_S.Clip)))), "state list");

        var s_Rules = s_Graph.Transitions ?? [];
        Require(p_Read.Transitions.Count == s_Rules.Count && p_Build.Conditions.Count == s_Rules.Count, "transition count");
        for (var i = 0; i < s_Rules.Count; i++)
        {
            var s_Rule = s_Rules[i];
            var s_Edge = p_Read.Transitions[i];
            var s_Condition = p_Build.Conditions[i];
            Require(s_Edge.From == s_StateIds.IndexOf(s_Rule.From) && s_Edge.To == s_StateIds.IndexOf(s_Rule.To) &&
                    s_Edge.BlendTicks == s_Rule.Blend * AnimationBankWriter.TicksPerSecond && s_Edge.RequiredTrue.Count == 1 &&
                    s_Edge.RequiredTrue[0] == s_Condition.Index, $"transition {s_Rule.From} to {s_Rule.To}");

            var s_Test = p_Read.Conditions.Single(p_C => p_C.Index == s_Condition.Index);
            Require(s_Condition == new AnimationCondition(s_Rule.Input, s_Rule.Op, s_Rule.Value, s_Test.Index) && s_Test.Input == s_Rule.Input &&
                    s_Test.Default == AnimationBankWriter.InitialValue(s_Rule.Op, s_Rule.Value), $"condition {s_Rule.Input} {s_Rule.Op} {s_Rule.Value}");
        }
    }

    static float[] SampleOf(ReadOnlySpan<float> p_Sample) =>
        [p_Sample[0], p_Sample[1], p_Sample[2], p_Sample[3], p_Sample[4], p_Sample[5], p_Sample[6], p_Sample[7], p_Sample[7], p_Sample[7]];
}
