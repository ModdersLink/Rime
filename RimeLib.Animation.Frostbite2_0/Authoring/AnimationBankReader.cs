using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Animation.EA.GenericData;
using RimeLib.Animation.Frostbite;

namespace RimeLib.Animation.Frostbite2_0.Authoring;

/// <summary>A native joint as read back, with its bind pose relative to the parent.</summary>
internal sealed record JointReadback(string Name, int Parent, Quaternion Rotation, Vector3 Translation, Vector3 Scale);

/// <summary>
/// A clip as read back. Samples hold Keys times native joints times 10 floats: rotation xyzw, translation xyz and
/// scale xyz, in native joint order. Ticks are at 60 per second.
/// </summary>
internal sealed record ClipReadback(int Controller, int Loop, string Name, uint AnimId, int Keys, float Rate, float Ticks,
    float LoopEnd, float[] Samples);

/// <summary>Clip is the position in <see cref="AnimationReadback.Clips"/> of the clip the state loops.</summary>
internal sealed record StateReadback(int Node, string Name, int Clip);

/// <summary>From and To are positions in <see cref="AnimationReadback.States"/>. BlendTicks is at 60 per second.</summary>
internal sealed record TransitionReadback(int From, int To, IReadOnlyList<int> RequiredTrue, float BlendTicks, int CurveType,
    int BranchInPhase);

/// <summary>A boolean input of the graph and its value before any write.</summary>
internal sealed record ConditionReadback(int Index, string Input, bool Default);

/// <summary>
/// What a bank holds: the layout name of every object in bank order, the rig, the clips with their channels, and the
/// state machine when there is one.
/// </summary>
internal sealed record AnimationReadback(IReadOnlyList<string> Objects, IReadOnlyList<JointReadback> Joints,
    IReadOnlyList<ClipReadback> Clips, int? Graph, int? Initial, IReadOnlyList<StateReadback> States,
    IReadOnlyList<TransitionReadback> Transitions, IReadOnlyList<ConditionReadback> Conditions);

/// <summary>
/// Reads an AnimationSet bank of the kind <see cref="AnimationBankWriter"/> writes: local keys, one rig, raw clips
/// behind looping controllers and an optional state machine of looping states.
/// </summary>
internal sealed class AnimationBankReader
{
    readonly List<Instance> m_Objects;

    AnimationBankReader(List<Instance> p_Objects) => m_Objects = p_Objects;

    internal static AnimationReadback Read(byte[] p_Bank)
    {
        var s_Bank = new AnimationSetBank();
        s_Bank.Deserialize(p_Bank);
        if (s_Bank.PackagingType != AnimationBankWriter.PackagingType)
            throw new InvalidDataException($"The bank has packaging type {s_Bank.PackagingType}, not an AnimationSet.");

        var s_Reader = new AnimationBankReader(s_Bank.Archive.Objects);
        for (var i = 0; i < s_Reader.m_Objects.Count; i++)
        {
            if (s_Reader.m_Objects[i]["__guid"] is not Guid s_Key || s_Key != new Guid(i + 1, 0, 0, new byte[8]))
                throw new InvalidDataException($"Bank object {i} does not have local key {i + 1}.");
        }

        return s_Reader.Read();
    }

    AnimationReadback Read()
    {
        var s_Joints = Joints();
        var s_Clips = new List<ClipReadback>();
        foreach (var (s_Loop, s_Index) in m_Objects.Select((p_O, i) => (p_O, i)).Where(p_P => Type(p_P.p_O) == "LoopingControllerAsset"))
            s_Clips.Add(Clip(s_Index, s_Loop, s_Joints));

        var s_Machines = Indices("StateFlowControllerAsset").ToList();
        if (s_Machines.Count > 1)
            throw new InvalidDataException($"The bank has {s_Machines.Count} state machines.");

        var s_States = new List<StateReadback>();
        var s_Transitions = new List<TransitionReadback>();
        var s_Conditions = new List<ConditionReadback>();
        int? s_Graph = null;
        int? s_Initial = null;
        if (s_Machines.Count == 1)
        {
            s_Graph = s_Machines[0];
            var s_Machine = m_Objects[s_Machines[0]];
            var s_Nodes = Guids(s_Machine, "StateFlowNodeAssets").Select(p_G => Resolve(p_G, "StateFlowNodeControllerAsset")).ToList();
            foreach (var s_Node in s_Nodes)
            {
                var s_Loop = Resolve(Guid(m_Objects[s_Node], "SubjectController"), "LoopingControllerAsset");
                var s_Clip = s_Clips.FindIndex(p_C => p_C.Loop == s_Loop);
                s_States.Add(new StateReadback(s_Node, Name(m_Objects[s_Node]), s_Clip));
                Resolve(Guid(m_Objects[s_Node], "SubjectControllerInitParams"), "NullTag");

                var s_Outgoing = Guids(m_Objects[s_Node], "Transitions");
                if (Guids(m_Objects[s_Node], "TransitionLinks").Count != s_Outgoing.Count)
                    throw new InvalidDataException($"State {Name(m_Objects[s_Node])} needs one transition link per transition.");
            }

            s_Initial = s_Nodes.IndexOf(Resolve(Guid(s_Machine, "StartNode"), "StateFlowNodeControllerAsset"));
            foreach (var s_Key in Guids(s_Machine, "StateFlowTransitionAssets"))
            {
                var s_Edge = m_Objects[Resolve(s_Key, "StateFlowTransitionAsset")];
                var s_From = s_Nodes.IndexOf(Resolve(Guid(s_Edge, "From"), "StateFlowNodeControllerAsset"));
                var s_To = s_Nodes.IndexOf(Resolve(Guid(s_Edge, "To"), "StateFlowNodeControllerAsset"));
                if (s_From < 0 || s_To < 0 || !Guids(m_Objects[s_Nodes[s_From]], "Transitions").Contains(s_Key))
                    throw new InvalidDataException($"Transition {s_Key} does not connect two states of the machine.");

                var s_True = Guids(s_Edge, "ConditionsRequiredTrue").Select(p_G => Resolve(p_G, "BoolAsset")).ToList();
                foreach (var s_Test in s_True.Where(p_T => s_Conditions.All(p_C => p_C.Index != p_T)))
                {
                    s_Conditions.Add(new ConditionReadback(s_Test, Name(m_Objects[s_Test]),
                        Convert.ToByte(m_Objects[s_Test]["Default"]) != 0));
                }

                var s_Blend = m_Objects[Resolve(Guid(s_Edge, "OverrideBlend"), "BlendCurveAsset")];
                var s_BlendBase = (Instance)s_Blend["__base"]!;
                s_Transitions.Add(new TransitionReadback(s_From, s_To, s_True, Convert.ToSingle(s_BlendBase["BlendTime"]),
                    Convert.ToInt32(s_Blend["CurveType"]), Convert.ToInt32(s_Edge["BranchInPhase"])));
            }
        }

        return new AnimationReadback(m_Objects.Select(Type).ToList(), s_Joints, s_Clips, s_Graph, s_Initial, s_States,
            s_Transitions, s_Conditions);
    }

    static string Type(Instance p_Object) => p_Object.Layout.Name;
    static string Name(Instance p_Object) => (string?)p_Object["__name"] ?? "";
    static Guid Guid(Instance p_Object, string p_Field) => (Guid)p_Object[p_Field]!;
    static List<Guid> Guids(Instance p_Object, string p_Field) => ((List<object?>)p_Object[p_Field]!).Select(p_G => (Guid)p_G!).ToList();
    static List<Instance> Records(Instance p_Object, string p_Field) => ((List<object?>)p_Object[p_Field]!).Cast<Instance>().ToList();

    IEnumerable<int> Indices(string p_Type) => Enumerable.Range(0, m_Objects.Count).Where(i => Type(m_Objects[i]) == p_Type);

    /// <summary>The bank position of a local key, checked to hold the expected layout.</summary>
    int Resolve(Guid p_Key, string p_Type)
    {
        var s_Index = BitConverter.ToInt32(p_Key.ToByteArray(), 0) - 1;
        if (s_Index < 0 || s_Index >= m_Objects.Count || Type(m_Objects[s_Index]) != p_Type)
            throw new InvalidDataException($"Key {p_Key} does not resolve to a {p_Type}.");
        return s_Index;
    }

    List<JointReadback> Joints()
    {
        var s_Rigs = Indices("RigAsset").ToList();
        if (s_Rigs.Count != 1)
            throw new InvalidDataException($"The bank has {s_Rigs.Count} rigs.");

        var s_Rig = m_Objects[s_Rigs[0]];
        var s_Skeleton = m_Objects[Resolve(Guid(s_Rig, "Skeleton"), "SkeletonAsset")];
        var s_Vectors = Records(s_Rig, "DefaultVector3Values").Concat(Records(s_Rig, "DefaultVector4Values"))
            .ToDictionary(p_D => (string)p_D["DofName"]!, p_D => (Instance)p_D["Value"]!);

        Instance Default(string p_Name) => s_Vectors.TryGetValue(p_Name, out var s_Value)
            ? s_Value
            : throw new InvalidDataException($"The rig has no default for {p_Name}.");

        return Records(s_Skeleton, "Joints").Select(p_J =>
        {
            var s_Name = (string)p_J["JointName"]!;
            var q = Default("Quaternions." + s_Name + ".q");
            return new JointReadback(s_Name, Convert.ToInt32(p_J["ParentIndex"]),
                new Quaternion(F(q, "x"), F(q, "y"), F(q, "z"), F(q, "w")),
                Vector(Default("Translations." + s_Name + ".t")), Vector(Default("Scales." + s_Name + ".s")));
        }).ToList();
    }

    static float F(Instance p_Vector, string p_Field) => Convert.ToSingle(p_Vector[p_Field]);
    static Vector3 Vector(Instance p_Vector) => new(F(p_Vector, "x"), F(p_Vector, "y"), F(p_Vector, "z"));

    /// <summary>The slot names of a target layout hierarchy in degree of freedom order, null for trajectory slots.</summary>
    List<string?> Dofs(Instance p_Hierarchy)
    {
        var s_Dofs = new List<string?>();
        foreach (var s_Key in Guids(p_Hierarchy, "LayoutAssets"))
        {
            var s_Index = BitConverter.ToInt32(s_Key.ToByteArray(), 0) - 1;
            var s_Layout = s_Index >= 0 && s_Index < m_Objects.Count ? m_Objects[s_Index] : null;
            if (s_Layout != null && Type(s_Layout) == "DeltaTrajLayoutAsset")
                s_Dofs.AddRange(Enumerable.Repeat<string?>(null, AnimationBankWriter.DeltaTrajectorySlots));
            else
                s_Dofs.AddRange(Records(m_Objects[Resolve(s_Key, "LayoutAsset")], "Slots").Select(p_S => (string?)p_S["Name"]));
        }

        return s_Dofs;
    }

    ClipReadback Clip(int p_LoopIndex, Instance p_Loop, List<JointReadback> p_Joints)
    {
        var s_ControllerIndex = Resolve(Guid(p_Loop, "SubjectControllerAsset"), "ClipControllerAsset");
        Resolve(Guid(p_Loop, "SubjectInitParams"), "ClipInitParam");
        var s_Controller = m_Objects[s_ControllerIndex];
        var s_Raw = m_Objects[Resolve(Guid(s_Controller, "Anim"), "RawAnimationAsset")];
        var s_Base = (Instance)s_Raw["__base"]!;
        if (Convert.ToUInt32(s_Base["CodecType"]) != AnimationBankWriter.RawCodec)
            throw new InvalidDataException($"Clip {Name(s_Raw)} has codec 0x{Convert.ToUInt32(s_Base["CodecType"]):x8}, not raw.");

        var s_Dofs = Dofs(m_Objects[Resolve(Guid(s_Controller, "Target"), "LayoutHierarchyAsset")]);
        var s_Map = m_Objects[Resolve(Guid(s_Base, "ChannelToDofAsset"), "ChannelToDofAsset")];
        var s_Bytes = ((List<object?>)s_Map["IndexData"]!).Select(Convert.ToByte).ToList();
        var s_Wide = Convert.ToInt32(s_Map["StorageType"]) == 2;
        var s_Quats = Convert.ToInt32(s_Raw["QuatCount"]);
        var s_Vectors = Convert.ToInt32(s_Raw["Vec3Count"]);
        var s_Channels = s_Quats + s_Vectors;
        if (s_Bytes.Count != s_Channels * (s_Wide ? 2 : 1))
            throw new InvalidDataException($"Clip {Name(s_Raw)} maps {s_Bytes.Count} bytes for {s_Channels} channels.");

        // Each channel lands on a joint's rotation, translation or scale at a float offset within the joint's 10.
        var s_Joint = p_Joints.Select((p_J, i) => (p_J.Name, i)).ToDictionary(p_P => p_P.Name, p_P => p_P.i);
        var s_Targets = new (int Joint, int Offset, int Width)[s_Channels];
        for (var c = 0; c < s_Channels; c++)
        {
            var s_Dof = s_Wide ? s_Bytes[2 * c] << 8 | s_Bytes[2 * c + 1] : s_Bytes[c];
            var s_Name = s_Dof < s_Dofs.Count ? s_Dofs[s_Dof] : null;
            var s_Dot = s_Name?.LastIndexOf('.') ?? -1;
            if (s_Name == null || s_Dot < 0 || !s_Joint.TryGetValue(s_Name[..s_Dot], out var s_J))
                throw new InvalidDataException($"Clip {Name(s_Raw)} maps channel {c} to slot {s_Dof}, which is not a joint slot.");

            var s_Kind = s_Name[(s_Dot + 1)..];
            if ((s_Kind == "q") != (c < s_Quats) || s_Kind is not ("q" or "t" or "s"))
                throw new InvalidDataException($"Clip {Name(s_Raw)} maps channel {c} to {s_Name}, which has another type.");
            s_Targets[c] = (s_J, s_Kind switch { "q" => 0, "t" => 4, _ => 7 }, s_Kind == "q" ? 4 : 3);
        }

        var s_Keys = Convert.ToInt32(s_Raw["NumKeys"]);
        var s_Data = ((List<object?>)s_Raw["Data"]!).Select(Convert.ToSingle).ToList();
        if (s_Data.Count != s_Keys * s_Channels * 4 || ((List<object?>)s_Raw["KeyTimes"]!).Count != s_Keys)
            throw new InvalidDataException($"Clip {Name(s_Raw)} has {s_Data.Count} floats for {s_Keys} keys of {s_Channels} channels.");

        var s_Stride = p_Joints.Count * 10;
        var s_Samples = new float[s_Keys * s_Stride];
        for (var k = 0; k < s_Keys; k++)
        {
            for (var c = 0; c < s_Channels; c++)
            {
                var (s_J, s_Offset, s_Width) = s_Targets[c];
                for (var i = 0; i < s_Width; i++)
                    s_Samples[k * s_Stride + s_J * 10 + s_Offset + i] = s_Data[(k * s_Channels + c) * 4 + i];
            }
        }

        return new ClipReadback(s_ControllerIndex, p_LoopIndex, Name(s_Raw), Convert.ToUInt32(s_Base["AnimId"]), s_Keys,
            Convert.ToSingle(s_Controller["FPS"]), Convert.ToSingle(s_Controller["NumTicks"]), Convert.ToSingle(p_Loop["LoopEndTime"]),
            s_Samples);
    }
}
