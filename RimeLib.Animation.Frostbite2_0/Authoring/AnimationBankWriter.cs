using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using RimeLib.Animation.Authoring;
using RimeLib.Animation.EA.GenericData;
using RimeLib.Animation.EA.Reflection;
using RimeLib.Animation.Frostbite;

namespace RimeLib.Animation.Frostbite2_0.Authoring;

/// <summary>
/// Writes the AnimationSet bank of an authored skeleton: the rig, its actor and scene, one raw clip with a looping
/// controller per clip, and the optional state machine. Objects refer to each other by local keys.
/// </summary>
internal sealed class AnimationBankWriter
{
    /// <summary>The engine's AntPackagingType for an AnimationSet bank.</summary>
    internal const uint PackagingType = 3;

    /// <summary>The codec tag of an uncompressed clip, "RAW ".</summary>
    internal const uint RawCodec = 0x52415720;

    /// <summary>The layout entry types of scale, quaternion and translation slots.</summary>
    internal const uint ScaleType = 0x7a2e53c6;
    internal const uint QuaternionType = 14;
    internal const uint TranslationType = 0x7a2e5497;

    /// <summary>The runtime slots the engine's DeltaTrajLayoutAsset constructor adds after the scales.</summary>
    internal const int DeltaTrajectorySlots = 8;

    internal const float TicksPerSecond = 60;

    readonly Dictionary<string, LayoutHeader> m_Layouts = AntLayouts.Create();
    readonly HashSet<LayoutHeader> m_Used = [];
    readonly List<Instance> m_Objects = [];

    internal List<AnimationCondition> Conditions { get; } = [];

    Instance Record(string p_Type)
    {
        var s_Layout = m_Layouts[p_Type];
        m_Used.Add(s_Layout);
        var s_Record = Instance.Create(s_Layout, s_Layout.MinSlot < 0);
        if (s_Record.Has("__name"))
            s_Record["__name"] = "";
        return s_Record;
    }

    Instance Add(string p_Type, string p_Name = "", string? p_Base = null)
    {
        var s_Asset = Record(p_Type);
        m_Objects.Add(s_Asset);

        // Local keys start at one. EBX selectors use the zero-based object position.
        s_Asset["__guid"] = new Guid(m_Objects.Count, 0, 0, new byte[8]);
        s_Asset["__name"] = p_Name;
        if (p_Base != null)
            s_Asset["__base"] = Record(p_Base);
        return s_Asset;
    }

    static Guid Key(Instance p_Asset) => (Guid)p_Asset["__guid"]!;
    static List<object?> Keys(params Instance[] p_Assets) => p_Assets.Select(a => (object?)Key(a)).ToList();
    static List<object?> Items(Instance p_Asset, string p_Field) => (List<object?>)p_Asset[p_Field]!;

    /// <summary>Writes the bank of a skeleton with these joint names and gives the bank positions the animation set selects.</summary>
    internal byte[] Write(AnimationInput p_Input, NativeSkeleton p_Skeleton, IReadOnlyList<string> p_Names, out AnimationSelectors p_Selectors)
    {
        var s_Target = Rig(p_Skeleton, p_Names, out var s_Rest, out var s_Actor, out var s_Scene);
        var s_Joints = p_Names.Count;
        var s_ClipIndices = new List<int>();
        var s_LoopingIndices = new List<int>();
        var s_Map = ChannelMap(s_Joints);
        var s_Start = Add("ClipInitParam");
        var s_Loops = new Dictionary<string, Instance>();
        foreach (var s_Clip in Clips(p_Input, s_Rest))
        {
            var s_Controller = Controller(s_Clip, s_Joints, s_Target, s_Map);
            var s_Loop = Add("LoopingControllerAsset", s_Clip.Name + " Loop", "ControllerAsset");
            s_Loop["SubjectControllerAsset"] = Key(s_Controller);
            s_Loop["SubjectInitParams"] = Key(s_Start);
            s_Loop["LoopEndTime"] = s_Controller["NumTicks"];
            s_Loops.Add(s_Clip.Id, s_Loop);
            s_ClipIndices.Add(m_Objects.IndexOf(s_Controller));
            s_LoopingIndices.Add(m_Objects.IndexOf(s_Loop));
        }

        if (p_Input.Graph is { States.Count: > 0 } s_Graph)
        {
            var s_Index = m_Objects.IndexOf(StateMachine(s_Graph, s_Loops));
            s_ClipIndices.Insert(0, s_Index);
            s_LoopingIndices.Insert(0, s_Index);
        }

        p_Selectors = new AnimationSelectors(s_Actor, s_Scene, s_ClipIndices, s_LoopingIndices);

        var s_Bank = new AnimationSetBank
        {
            PackagingType = PackagingType,
            Archive = new Archive { Objects = m_Objects, Reflection = Reflection.Gather(m_Used) }
        };
        if (!s_Bank.Serialize(out var s_Data))
            throw new InvalidDataException("Animation bank serialization failed.");
        return s_Data;
    }

    /// <summary>The clips the bank holds: the input clips, or one clip of the bind pose for a rig without clips.</summary>
    internal static IReadOnlyList<Clip> Clips(AnimationInput p_Input, float[] p_Rest) =>
        p_Input.Clips.Count > 0 ? p_Input.Clips : [new("rest", "Rest", 1, 30, p_Rest)];

    static void SetVector(Instance p_Vector, float p_X, float p_Y, float p_Z, float p_W = 0)
    {
        p_Vector["x"] = p_X;
        p_Vector["y"] = p_Y;
        p_Vector["z"] = p_Z;
        if (p_Vector.Has("w"))
            p_Vector["w"] = p_W;
    }

    Instance Layout(string p_Name, Instance p_Parent, string p_Suffix, uint p_Type, IReadOnlyList<string> p_Bones, Instance? p_Delta = null)
    {
        var s_Layout = Add("LayoutAsset", p_Name);
        s_Layout["MinAlignment"] = 1;
        foreach (var s_Bone in p_Bones)
        {
            var s_Slot = Record("LayoutEntry");
            s_Slot["Name"] = s_Bone + p_Suffix;
            s_Slot["Type"] = p_Type;
            Items(s_Layout, "Slots").Add(s_Slot);
        }

        var s_Child = Add("LayoutHierarchyAsset", p_Name);
        s_Child["LayoutAssets"] = p_Delta == null ? Keys(s_Layout) : Keys(s_Layout, p_Delta);
        Items(p_Parent, "Children").Add(Key(s_Child));
        return s_Layout;
    }

    /// <summary>The bind pose of a joint relative to its parent, as the rig's defaults store it.</summary>
    internal static (Vector3 Scale, Quaternion Rotation, Vector3 Translation) LocalBind(NativeSkeleton p_Skeleton, IReadOnlyList<string> p_Names,
        int p_Joint)
    {
        if (!Matrix4x4.Decompose(p_Skeleton.LocalPose[p_Joint], out var s, out var q, out var p) ||
            s.X <= 0 || System.Math.Abs(s.X - s.Y) > 1e-4 || System.Math.Abs(s.X - s.Z) > 1e-4)
            throw new InvalidDataException($"Bone {p_Names[p_Joint]} needs positive uniform bind scale.");
        return (s, q, p);
    }

    Instance Rig(NativeSkeleton p_Skeleton, IReadOnlyList<string> p_Names, out float[] p_Rest, out int p_Actor, out int p_Scene)
    {
        var s_Rig = Add("RigAsset", "AntRig");
        var s_Skeleton = Add("SkeletonAsset", p_Skeleton.Name);
        s_Skeleton["TrajJointIndex"] = AnimationBuilder.TrajectoryJoint;
        var s_Target = Add("LayoutHierarchyAsset", "AntRig");
        var s_Delta = Add("DeltaTrajLayoutAsset", "DeltaTrajectory");
        var s_Scales = Layout("Scales", s_Target, ".s", ScaleType, p_Names, s_Delta);
        var s_Rotations = Layout("Quaternions", s_Target, ".q", QuaternionType, p_Names);
        var s_Positions = Layout("Translations", s_Target, ".t", TranslationType, p_Names);
        s_Target["LayoutAssets"] = Keys(s_Scales, s_Delta, s_Rotations, s_Positions);
        s_Rig["FeatureCollection"] = Key(Add("FeatureCollectionAsset", "RigFeatures"));
        s_Rig["Skeleton"] = Key(s_Skeleton);
        s_Rig["DofSetLists"] = Keys(s_Target);
        s_Rig["DeltaTrajDofSet"] = Key(s_Delta);

        var s_Rest = new List<float>();
        for (var i = 0; i < p_Names.Count; i++)
        {
            var s_Name = p_Names[i];
            var s_Joint = Record("JointInfo");
            s_Joint["JointName"] = s_Name;
            s_Joint["ParentIndex"] = p_Skeleton.Parents[i];
            s_Joint["JointType"] = i == 0 ? 1 : 0;
            Items(s_Skeleton, "Joints").Add(s_Joint);

            var (s, q, p) = LocalBind(p_Skeleton, p_Names, i);
            if (i >= AnimationBuilder.HelperCount)
                s_Rest.AddRange([q.X, q.Y, q.Z, q.W, p.X, p.Y, p.Z, s.X]);

            var s_Scale = Record("DefaultDofVector3");
            s_Scale["DofName"] = "Scales." + s_Name + ".s";
            SetVector((Instance)s_Scale["Value"]!, s.X, s.Y, s.Z);
            var s_Position = Record("DefaultDofVector3");
            s_Position["DofName"] = "Translations." + s_Name + ".t";
            SetVector((Instance)s_Position["Value"]!, p.X, p.Y, p.Z);
            var s_Rotation = Record("DefaultDofVector4");
            s_Rotation["DofName"] = "Quaternions." + s_Name + ".q";
            SetVector((Instance)s_Rotation["Value"]!, q.X, q.Y, q.Z, q.W);
            Items(s_Rig, "DefaultVector3Values").AddRange([s_Scale, s_Position]);
            Items(s_Rig, "DefaultVector4Values").Add(s_Rotation);
        }

        p_Rest = s_Rest.ToArray();
        (p_Actor, p_Scene) = Actor(s_Rig);
        return s_Target;
    }

    /// <summary>Adds the actor and the scene and returns their bank positions.</summary>
    (int Actor, int Scene) Actor(Instance p_Rig)
    {
        var s_Primary = Add("PrimaryRigFeatureAsset");
        s_Primary["Rig"] = Key(p_Rig);
        var s_Model = Add("ModelFeatureAsset");
        s_Model["Model"] = "";
        var s_Features = Add("FeatureCollectionAsset");
        s_Features["FeatureAssets"] = Keys(s_Primary, Add("ControllerFeatureAsset"), s_Model);
        var s_Animatable = Add("AnimatableAsset");
        s_Animatable["FeatureCollection"] = Key(s_Features);
        var s_Config = Add("AnimatableConfigAsset");
        SetVector((Instance)s_Config["StartRotation"]!, 0, 0, 0, 1);
        s_Config["PlayerScale"] = 1;
        s_Config["FeatureCollection"] = Key(Add("FeatureCollectionAsset"));
        var s_Actor = Add("ActorAsset", "Actor", "ActorGroupAsset");
        s_Actor["AnimatableAsset"] = Key(s_Animatable);
        s_Actor["ConfigAsset"] = Key(s_Config);

        var s_Ticks = Add("FloatAsset", "deltaTicks");
        var s_Update = Add("ControllerUpdate");
        s_Update["InitParams"] = Key(Add("ControllerUpdateInitParamsAsset"));
        var s_Trajectory = Add("DeltaTrajectory");
        s_Trajectory["DeltaTicks"] = Key(s_Ticks);
        var s_Param = Record("RigOpListBindingParam");
        s_Param["DataDSKey"] = p_Rig["DeltaTrajDofSet"];
        s_Param["DataName"] = "";
        s_Param["DataParameterName"] = "DeltaTrajectory";
        var s_Binding = Record("RigOpListBinding");
        s_Binding["DataRigOpType"] = "DeltaTrajectory";
        s_Binding["DataRigOpKey"] = Key(s_Trajectory);
        Items(s_Binding, "DataParam").Add(s_Param);
        var s_Ops = Add("RigOpListAsset");
        Items(s_Ops, "DataRigOps").Add(s_Binding);
        var s_Run = Add("RigOpListUpdate");
        s_Run["RigOpListKey"] = Key(s_Ops);
        s_Run["RunOnSpuKey"] = 255;
        var s_Scene = Add("SceneOpMatrixAsset");
        s_Scene["SceneOpAssets"] = Keys(s_Update, s_Run);
        s_Scene["AnimatableAssets"] = Keys(s_Animatable);
        Items(s_Scene, "CellInfo").AddRange([255, 255]);
        s_Scene["DeltaTicks"] = Key(s_Ticks);
        return (m_Objects.IndexOf(s_Actor), m_Objects.IndexOf(s_Scene));
    }

    Instance ChannelMap(int p_Count)
    {
        // Raw streams hold quaternions, then scales, then translations. The target orders its slots scales,
        // trajectory, quaternions, translations.
        var s_Map = Add("ChannelToDofAsset");
        var s_Indices = Items(s_Map, "IndexData");
        var s_Wide = 3 * p_Count + DeltaTrajectorySlots > 256;
        s_Map["StorageType"] = s_Wide ? 2 : 1;
        foreach (var s_First in new[] { p_Count + DeltaTrajectorySlots, 0, 2 * p_Count + DeltaTrajectorySlots })
        {
            for (var i = 0; i < p_Count; i++)
            {
                var s_Index = s_First + i;
                if (s_Wide)
                    s_Indices.Add((byte)(s_Index >> 8));
                s_Indices.Add((byte)s_Index);
            }
        }

        return s_Map;
    }

    Instance Controller(Clip p_Clip, int p_Count, Instance p_Target, Instance p_Map)
    {
        var s_UserCount = p_Count - AnimationBuilder.HelperCount;
        var s_Frames = System.Math.Max(2, p_Clip.Frames);
        var s_Base = Record("AnimationAsset");
        s_Base["CodecType"] = RawCodec;
        s_Base["AnimId"] = RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Clip.Id);
        s_Base["EndFrame"] = s_Frames - 1;
        s_Base["ChannelToDofAsset"] = Key(p_Map);
        var s_Raw = Add("RawAnimationAsset", p_Clip.Name);
        s_Raw["__base"] = s_Base;
        s_Raw["NumKeys"] = s_Frames;
        s_Raw["QuatCount"] = p_Count;
        s_Raw["Vec3Count"] = 2 * p_Count;
        var s_Times = Items(s_Raw, "KeyTimes");
        var s_Data = Items(s_Raw, "Data");
        s_Data.Capacity = s_Frames * p_Count * 12;
        var s_Samples = p_Clip.Samples;
        for (var i = 0; i < s_Frames; i++)
        {
            s_Times.Add(unchecked((short)i));
            var s_Start = System.Math.Min(i, p_Clip.Frames - 1) * s_UserCount * 8;
            var s_End = s_Start + s_UserCount * 8;
            for (var j = 0; j < AnimationBuilder.HelperCount; j++)
                s_Data.AddRange([0f, 0f, 0f, 1f]);
            for (var j = s_Start; j < s_End; j += 8)
                s_Data.AddRange([s_Samples[j], s_Samples[j + 1], s_Samples[j + 2], s_Samples[j + 3]]);
            for (var j = 0; j < AnimationBuilder.HelperCount; j++)
                s_Data.AddRange([1f, 1f, 1f, 0f]);
            for (var j = s_Start; j < s_End; j += 8)
            {
                var s_Scale = s_Samples[j + 7];
                s_Data.AddRange([s_Scale, s_Scale, s_Scale, 0f]);
            }
            for (var j = 0; j < AnimationBuilder.HelperCount; j++)
                s_Data.AddRange([0f, 0f, 0f, 0f]);
            for (var j = s_Start; j < s_End; j += 8)
                s_Data.AddRange([s_Samples[j + 4], s_Samples[j + 5], s_Samples[j + 6], 0f]);
        }

        var s_Controller = Add("ClipControllerAsset", p_Clip.Name, "ControllerAsset");
        s_Controller["Anim"] = Key(s_Raw);
        s_Controller["Target"] = Key(p_Target);
        s_Controller["NumTicks"] = (s_Frames - 1) * TicksPerSecond / p_Clip.Rate;
        s_Controller["FPS"] = p_Clip.Rate;
        s_Controller["FPSScale"] = p_Clip.Rate / TicksPerSecond;
        return s_Controller;
    }

    /// <summary>The value a comparison has before the game writes its input, which starts at zero.</summary>
    internal static bool InitialValue(string p_Op, float p_Value) => p_Op == ">" ? 0 > p_Value : 0 < p_Value;

    Instance StateMachine(AnimationGraph p_Graph, Dictionary<string, Instance> p_Loops)
    {
        var s_Tag = Add("NullTag");
        var s_States = new Dictionary<string, Instance>();
        var s_Machine = Add("StateFlowControllerAsset", "State Machine", "ControllerAsset");
        s_Machine["MaxActiveNodes"] = 5;
        s_Machine["Identifier"] = 1;
        foreach (var s_State in p_Graph.States)
        {
            var s_Node = Add("StateFlowNodeControllerAsset", s_State.Name, "ControllerAsset");
            s_Node["SubjectController"] = Key(p_Loops[s_State.Clip]);
            s_Node["SubjectControllerInitParams"] = Key(s_Tag);
            s_States.Add(s_State.Id, s_Node);
            Items(s_Machine, "StateFlowNodeAssets").Add(Key(s_Node));
        }

        s_Machine["StartNode"] = Key(s_States[p_Graph.Initial]);
        foreach (var s_Rule in p_Graph.Transitions)
        {
            var s_From = s_States[s_Rule.From];
            var s_Test = Add("BoolAsset", s_Rule.Input);
            s_Test["Default"] = InitialValue(s_Rule.Op, s_Rule.Value) ? 255 : 0;
            Conditions.Add(new(s_Rule.Input, s_Rule.Op, s_Rule.Value, m_Objects.IndexOf(s_Test)));
            var s_Blend = Add("BlendCurveAsset", "", "IBlendAsset");
            s_Blend["CurveType"] = 3;
            ((Instance)s_Blend["__base"]!)["BlendTime"] = s_Rule.Blend * TicksPerSecond;
            var s_Edge = Add("StateFlowTransitionAsset");
            s_Edge["OverrideBlend"] = Key(s_Blend);
            s_Edge["From"] = Key(s_From);
            s_Edge["To"] = Key(s_States[s_Rule.To]);
            s_Edge["ConditionsRequiredTrue"] = Keys(s_Test);
            s_Edge["BranchInPhase"] = 2;
            Items(s_From, "Transitions").Add(Key(s_Edge));
            Items(s_From, "TransitionLinks").Add(Guid.Empty);
            Items(s_Machine, "StateFlowTransitionAssets").Add(Key(s_Edge));
        }

        return s_Machine;
    }
}
