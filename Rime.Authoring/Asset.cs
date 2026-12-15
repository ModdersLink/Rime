using System.Text.Json;

namespace Rime.Authoring;

internal record Material(string Id, string Name, float[] Color, string? Texture);
internal record Part(string Id, float[] Positions, float[] Normals, float[] Uv, int[] Indices, int[] Slots);
internal record Collider(string Part, float[] Min, float[] Max);
internal record Editor(Dictionary<string, float[]>? Colors);
internal record Asset(string Id, string Name, long Revision, Part[] Parts, Material[] Materials,
    Collider[] Colliders, JsonElement[]? Bones, JsonElement[]? Clips, Editor? Editor);
