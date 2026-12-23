using System.Collections.Generic;
using System.Numerics;

namespace RimeLib.Animation.Authoring;

/// <summary>
/// One joint as the Blender export contract writes it (the asset document's "bones"). Bind is the model-space bind
/// matrix, 16 floats in Blender's order. Parent is an earlier joint, or -1 for a root.
/// </summary>
public sealed record Joint(string Name, int Parent, float[] Bind)
{
    /// <summary>Bind for row vectors. Blender stores columns, so its order is that of the transposed matrix.</summary>
    public Matrix4x4 BindMatrix() => new(
        Bind[0], Bind[1], Bind[2], Bind[3], Bind[4], Bind[5], Bind[6], Bind[7],
        Bind[8], Bind[9], Bind[10], Bind[11], Bind[12], Bind[13], Bind[14], Bind[15]);
}

/// <summary>
/// One sampled action. Samples hold Frames times bones times 8 floats per bone: rotation quaternion xyzw,
/// translation xyz and uniform scale, relative to the parent.
/// </summary>
public sealed record Clip(string Id, string Name, int Frames, float Rate, float[] Samples);

/// <summary>A state that loops the clip with this clip id.</summary>
public sealed record GraphState(string Id, string Name, string Clip);

/// <summary>A transition taken when Input compares to Value with Op, "&gt;" or "&lt;". Blend is a linear blend in seconds.</summary>
public sealed record GraphTransition(string From, string To, string Input, string Op, float Value, float Blend);

/// <summary>The effective state machine of the editor. Node layout stays with the editor.</summary>
public sealed record AnimationGraph(string Initial, IReadOnlyList<GraphState> States, IReadOnlyList<GraphTransition> Transitions);

/// <summary>Name is the asset name. Without clips the bank gets one clip that holds the bind pose.</summary>
public sealed record AnimationInput(string Name, IReadOnlyList<Joint> Bones, IReadOnlyList<Clip> Clips, AnimationGraph? Graph);

/// <summary>
/// The native joints of a skeleton. Names lists every native joint in native order, the engine's helper joints
/// included. Native[i] is the native index of input bone i. Reference is the joint unweighted geometry follows and
/// Trajectory the joint the engine moves the entity with.
/// </summary>
public sealed record JointMap(IReadOnlyList<string> Names, IReadOnlyList<int> Native, int Reference, int Trajectory);

/// <summary>Index is the bank position of the boolean the transition tests.</summary>
public sealed record AnimationCondition(string Input, string Op, float Value, int Index);

/// <summary>
/// The bank positions the animation set selects. Clips and Looping start with the state machine when there is one,
/// then hold one entry per clip in input order.
/// </summary>
public sealed record AnimationSelectors(int Actor, int SceneOpMatrix, IReadOnlyList<int> Clips, IReadOnlyList<int> Looping);

/// <summary>
/// The positions in <see cref="AnimationSelectors.Clips"/> and <see cref="AnimationSelectors.Looping"/> the runtime
/// selects: the state machine's, null without one, and one per bank clip in input order. A bank without input clips
/// holds one clip of the bind pose.
/// </summary>
public sealed record AnimationSlots(int? Graph, IReadOnlyList<int> Clips);

/// <summary>
/// The native skeleton of an animation build. Joint i is <see cref="JointMap.Names"/>[i]. Parents holds each joint's
/// parent, -1 for the root. ModelPose and LocalPose are each joint's bind pose in model space and relative to its parent,
/// affine with the last column 0, 0, 0, 1.
/// </summary>
public sealed record NativeSkeleton(string Name, IReadOnlyList<int> Parents, IReadOnlyList<Matrix4x4> ModelPose,
    IReadOnlyList<Matrix4x4> LocalPose);

/// <summary>
/// An animation build: the native skeleton, the AnimationSet bank, the joint map, the compiled index of each transition
/// rule, the bank positions the animation set selects and the slots the runtime selects. The bank was read back and
/// checked against the input.
/// </summary>
public sealed record AnimationBuild(NativeSkeleton Skeleton, byte[] Bank, JointMap Joints, IReadOnlyList<AnimationCondition> Conditions,
    AnimationSelectors Selectors, AnimationSlots Slots);

public interface IAnimationBuilder : IEngineInterface
{
    /// <summary>The native joints of a skeleton. Throws InvalidDataException naming the bone for an invalid skeleton.</summary>
    JointMap Joints(IReadOnlyList<Joint> p_Bones);

    /// <summary>
    /// Builds the native skeleton and the bank over the joints <see cref="Joints"/> gave for the input's bones, then
    /// reads the bank back and checks it against the input. Throws InvalidDataException naming the bone, clip, state
    /// or transition for invalid input.
    /// </summary>
    AnimationBuild Build(AnimationInput p_Input, JointMap p_Joints);
}
