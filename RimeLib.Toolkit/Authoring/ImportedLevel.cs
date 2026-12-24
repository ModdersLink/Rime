using System.Numerics;
using RimeLib.Content.Mounting;
using RimeLib.Havok;
using RimeLib.Texture.Images;

namespace RimeLib.Toolkit.Authoring;

/// <summary>
/// A level of another engine's game in no engine's terms: the ground, the models with their places, and where the objects of a
/// game mode stand. All of it is in metres, in the coordinates of the level.
/// </summary>
/// <param name="Name">The name of the level, e.g. MP_006CQ.</param>
/// <param name="Texture">Reads one of the textures the materials name.</param>
/// <param name="Notes">What of the level is left out, for the log.</param>
public sealed record ImportedLevel(string Name, ImportedGround Ground, IReadOnlyList<ImportedModel> Models, IReadOnlyList<ImportedPlacement> Placements,
    LevelModeSetup Setup, IReadOnlyList<ImportedVehicle> Vehicles, Func<string, TextureImage> Texture, IReadOnlyList<string> Notes);

/// <param name="Size">Metres of a side of the ground that is worth keeping. Its middle is the origin.</param>
/// <param name="Height">The height at a place by its x and z.</param>
public sealed record ImportedGround(int Size, float MinHeight, float MaxHeight, Func<double, double, double> Height);

/// <param name="Lods">From the finest. The materials of all of them are indices into <paramref name="Materials"/>.</param>
/// <param name="Collision">What the world collides with, in the space of the model. None for a model that is only seen.</param>
public sealed record ImportedModel(string Name, IReadOnlyList<ImportedMaterial> Materials, IReadOnlyList<IReadOnlyList<ImportedSubset>> Lods,
    IReadOnlyList<hkpCollisionShape> Collision);

/// <summary>The triangles of a LOD that are drawn with one material.</summary>
/// <param name="TexCoords">Where the vertices are on the material's textures.</param>
/// <param name="DetailTexCoords">Where they are on its detail texture and its normal map.</param>
public sealed record ImportedSubset(int Material, Vector3[] Positions, Vector3[] Normals, Vector2[] TexCoords, Vector2[] DetailTexCoords, int[] Indices);

/// <param name="Diffuse">The texture with the colour.</param>
/// <param name="Detail">A tiled texture whose colour multiplies the other, none when the first has all of it.</param>
public sealed record ImportedMaterial(string Name, string? Diffuse, string? Detail, string? Normal, bool IsAlphaTested, bool IsTwoSided);

/// <param name="Model">An index into the level's models.</param>
public sealed record ImportedPlacement(string Id, int Model, Matrix4x4 Transform);

/// <param name="Kind">What the source calls it, e.g. m1a2.</param>
public sealed record ImportedVehicle(string Id, string Kind, Matrix4x4 Transform);

/// <summary>Reads a level of another engine's game for a level of this one.</summary>
public interface ILevelSource : IEngineInterface
{
    /// <param name="p_Mounter">The game, with the level mounted.</param>
    /// <param name="p_Level">The partition of the level, e.g. levels/mp_006cq.</param>
    ImportedLevel Read(IEngineMounter p_Mounter, string p_Level, TextWriter p_Log);
}
