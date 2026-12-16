using System.Text.Json;

namespace Rime.Authoring;

internal record Material(string Id, string Name, float[] Color, string? Texture);
internal record Part(string Id, float[] Positions, float[] Normals, float[] Uv, int[] Indices, int[] Slots,
    bool Fixed = false, int[]? Joints = null, float[]? Weights = null);
internal record Collider(string Part, float[] Min, float[] Max, string Kind = "box", int? Bone = null,
    float[]? LocalMin = null, float[]? LocalMax = null, RagdollBody? Ragdoll = null,
    float[]? Vertices = null, float[]? Planes = null, int[]? Indices = null, bool BoneCollision = true);
internal record Editor(Dictionary<string, float[]>? Colors, Dictionary<string, bool>? Fixed = null,
    string[][]? Connections = null, JsonElement? Animation = null, Dictionary<string, string>? Sources = null,
    float[]? Placement = null);
internal record Asset(string Id, string Name, long Revision, Part[] Parts, Material[] Materials,
    Collider[] Colliders, Bone[]? Bones, Clip[]? Clips, Editor? Editor);
