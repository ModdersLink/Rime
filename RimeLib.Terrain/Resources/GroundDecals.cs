using System.Collections.Generic;
using System.Numerics;

namespace RimeLib.Terrain.Resources;

/// <param name="Masks">What the shader makes of these is its own.</param>
public readonly record struct GroundDecalVertex(Vector3 Position, Vector2 TexCoord, Vector4 Masks);

/// <summary>Triangles on the ground that are drawn with the same shaders, e.g. those of a road.</summary>
/// <param name="FarShader">Draws them into the texture of the ground, which is all that is seen from afar.</param>
/// <param name="NearShader">Draws them as triangles near the camera.</param>
public sealed record GroundDecals(string FarShader, string NearShader, IReadOnlyList<GroundDecalVertex> Vertices, IReadOnlyList<int> Indices);

/// <summary>Triangles of level water, by their x and z.</summary>
public sealed record GroundWater(string Shader, float Height, IReadOnlyList<Vector2> Vertices, IReadOnlyList<int> Indices);
