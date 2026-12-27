using System.Collections.Generic;
using System.Numerics;
using System.Text.Json.Serialization;
using RimeLib.Animation.Authoring;
using RimeLib.Json;
using RimeLib.Mesh.Sets;

namespace RimeLib.Mesh.Authoring;

/// <summary>
/// One part as the Blender export contract writes it. Slots index <see cref="MeshInput.SlotNames"/>, one per triangle.
/// Joints and Weights hold four source joints and weights per vertex. A skinned part without both follows the reference joint.
/// </summary>
public sealed record MeshPart(string Id,
    [property: JsonConverter(typeof(NumberArrayJsonConverter<float>))] float[] Positions,
    [property: JsonConverter(typeof(NumberArrayJsonConverter<float>))] float[] Normals,
    [property: JsonConverter(typeof(NumberArrayJsonConverter<float>))] float[] Uv,
    [property: JsonConverter(typeof(NumberArrayJsonConverter<int>))] int[] Indices,
    [property: JsonConverter(typeof(NumberArrayJsonConverter<int>))] int[] Slots,
    [property: JsonConverter(typeof(NumberArrayJsonConverter<int>))] int[]? Joints = null,
    [property: JsonConverter(typeof(NumberArrayJsonConverter<float>))] float[]? Weights = null)
{
    public string? Name { get; init; }

    /// <summary>Second texture coordinates of the vertices, for the materials in <see cref="MeshInput.CoverSlots"/>. None for those of the first.</summary>
    [JsonIgnore]
    public float[]? CoverUv { get; init; }

    /// <summary>What the author calls the part.</summary>
    public string Label => string.IsNullOrWhiteSpace(Name) ? Id : Name;
}

/// <summary>
/// Name is the MeshSet name (the caller passes "&lt;asset name&gt;_Mesh"). Kind selects the mesh type. A skinned mesh needs
/// Joints, the animation build's joint map: unweighted parts follow its reference joint. A composite mesh draws each part under the part index of its position in Parts.
/// A reticle is a rigid mesh that is drawn only as a transparent one.
/// Places are where the parts of a composite mesh with parts that move stand in the model. Each part is then in a space of its own.
/// Kept is geometry of a mesh of the game that a composite mesh draws too. Its slots follow those of SlotNames.
/// </summary>
/// <param name="TransparentSlots">The material slots of glass, which is drawn over what is solid and throws no shadow.</param>
/// <param name="DepthSlots">
/// The material slots whose surface is solid everywhere, so that one subset with their positions draws all their shadows.
/// Their surfaces must have a z-only shader for that layout. The others draw their shadows themselves.
/// </param>
/// <param name="CoverSlots">The material slots whose shader reads the second texture coordinates.</param>
public sealed record MeshInput(string Name, IReadOnlyList<MeshPart> Parts, IReadOnlyList<string> SlotNames,
    MeshKind Kind = MeshKind.Rigid, JointMap? Joints = null, bool IsReticle = false, IReadOnlySet<int>? TransparentSlots = null, IReadOnlySet<int>? CoverSlots = null,
    IReadOnlySet<int>? DepthSlots = null, IReadOnlyList<Matrix4x4>? Places = null, IReadOnlyList<KeptSubset>? Kept = null);

