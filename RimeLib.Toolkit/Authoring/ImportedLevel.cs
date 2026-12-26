using System.Numerics;
using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Havok;
using RimeLib.Serialization;
using RimeLib.Terrain.Resources;
using RimeLib.Texture.Images;
using RimeLib.Toolkit.Building;

namespace RimeLib.Toolkit.Authoring;

/// <summary>
/// A level of another engine's game in no engine's terms: the ground, the models with their places, and where the objects of a
/// game mode stand. All of it is in metres, in the coordinates of the level.
/// </summary>
/// <param name="Name">The name of the level, e.g. MP_006CQ.</param>
/// <param name="Environment">None for a level that has no light of its own.</param>
/// <param name="Texture">Reads one of the textures the materials name.</param>
/// <param name="Notes">What of the level is left out, for the log.</param>
public sealed record ImportedLevel(string Name, ImportedEnvironment? Environment, ImportedGround Ground, IReadOnlyList<ImportedModel> Models, IReadOnlyList<ImportedPlacement> Placements,
    LevelModeSetup Setup, IReadOnlyList<ImportedVehicle> Vehicles, ImportedAmbience Ambience, Func<string, TextureImage> Texture, IReadOnlyList<string> Notes)
{
    /// <summary>The game mode that the setup is for, as the map list names it.</summary>
    public string Mode { get; init; } = "ConquestSmall0";

    /// <summary>The height above which the engines of vehicles lose their power. None when that is not known.</summary>
    public float? MaxVehicleHeight { get; init; }
}

/// <summary>How the brightness of the picture follows what is seen: the middle grey by the mean of it, between two limits.</summary>
/// <param name="AdjustTime">The seconds it takes to follow.</param>
/// <param name="Bloom">How much of the blurred picture is added.</param>
public sealed record ImportedExposure(float MiddleGray, float Min, float Max, float AdjustTime, Vector3 Bloom);

/// <summary>The light, the sky and the fog. The colours are linear and can be above 1.</summary>
public sealed record ImportedEnvironment
{
    /// <summary>Whether it is one that all levels of the source have. A level is hardly meant to look like that.</summary>
    public bool IsShared { get; init; }

    /// <summary>The direction to where the sun's light comes from.</summary>
    public required Vector3 ToSun { get; init; }
    public required Vector3 SunColor { get; init; }

    /// <summary>What lights surfaces that face up, and those that face down, in the shade too.</summary>
    public required Vector3 SkyColor { get; init; }
    public required Vector3 GroundColor { get; init; }

    /// <summary>How wide the sun is seen, by 1 less the g of a Henyey-Greenstein lobe.</summary>
    public required float SunDiscSize { get; init; }
    public required Vector3 SunDiscColor { get; init; }

    /// <summary>Whether the lens of the camera shows flares in front of the sun.</summary>
    public bool HasFlare { get; init; } = true;

    /// <summary>The colour of the sky in a direction, without the disc of the sun.</summary>
    public required Func<Vector3, Vector3> Sky { get; init; }

    /// <summary>The colour of the fog in a direction.</summary>
    public required Func<Vector3, Vector3> Haze { get; init; }

    /// <summary>How much of what is so many metres away is fog, from 0 to 1.</summary>
    public required Func<double, double> Fog { get; init; }

    /// <summary>From where to where see-through things vanish into the fog, and how much of them.</summary>
    public required Vector3 TransparentFog { get; init; }

    /// <summary>Metres to the farthest thing that is drawn. None when that is not known.</summary>
    public float? ViewDistance { get; init; }

    public required ImportedExposure Exposure { get; init; }
    public required Vector3 Brightness { get; init; }
    public required Vector3 Contrast { get; init; }
    public required Vector3 Saturation { get; init; }

    /// <summary>Degrees that the colours are turned.</summary>
    public float Hue { get; init; }
}

/// <param name="Size">Metres of a side of the ground that is worth keeping. Its middle is the origin.</param>
/// <param name="Reach">Metres of a side of all the ground, with the land behind it to the horizon.</param>
/// <param name="Height">The height at a place by its x and z.</param>
/// <param name="Cover">None for a ground that is only known by its heights.</param>
/// <param name="Water">None for a level without water.</param>
public sealed record ImportedGround(int Size, int Reach, float MinHeight, float MaxHeight, Func<double, double, double> Height, ImportedCover? Cover, IReadOnlyList<ImportedDecal> Decals, ImportedWater? Water);

/// <summary>What a layer of the ground is, for an engine that draws it with layers of its own.</summary>
public enum GroundKind
{
    Base,
    Grass,
    Rock,
    Loose,
    Paved,
}

/// <param name="Texture">The texture with its colour.</param>
public sealed record ImportedLayer(string Name, GroundKind Kind, string Texture)
{
    /// <summary>What is spread over it.</summary>
    public IReadOnlyList<ImportedGrowth> Growth { get; init; } = [];
}

/// <summary>Grass, plants or stones that are spread over a layer of the ground.</summary>
/// <param name="Density">How many there are on a square metre.</param>
/// <param name="MinMask">The least of the layer that there has to be, from 0 to 1.</param>
/// <param name="MinSize">The longest side of the smallest one, in metres.</param>
public sealed record ImportedGrowth(string Name, float Density, float MinMask, float MaxMask, float MinSize, float MaxSize)
{
    /// <summary>Its mean linear colour on this layer. None when that is not known.</summary>
    public Vector3? Color { get; init; }

    /// <summary>Whether its own colour is grey, and that of the ground below gives it one.</summary>
    public bool IsGroundColored { get; init; }

    /// <summary>How high it is, as a part of its longest side.</summary>
    public float Height { get; init; } = 1;
}

/// <summary>What covers the ground.</summary>
/// <param name="Spacing">Metres between two places that can have other layers.</param>
/// <param name="Shares">Gives by an x and a z how much is seen of each layer there. The shares add up to 1.</param>
/// <param name="Color">Gives by an x and a z the linear colour of the ground there, without that of the light. None when it is that of the textures of its layers.</param>
public sealed record ImportedCover(IReadOnlyList<ImportedLayer> Layers, double Spacing, Action<double, double, float[]> Shares, Func<double, double, Vector3>? Color = null);

public enum DecalKind
{
    PavedRoad,
    DirtRoad,

    /// <summary>Lines on a road, arrows and the like.</summary>
    Mark,
}

/// <param name="TexCoord">Across the road from 0 to 1, and along it in repeats of the texture.</param>
public readonly record struct ImportedDecalVertex(Vector3 Position, Vector2 TexCoord, float Opacity);

/// <summary>Triangles that lie on the ground or, for a road over a bridge, above it.</summary>
/// <param name="Texture">The colour, with how much it covers in its alpha.</param>
public sealed record ImportedDecal(DecalKind Kind, string Texture, ImportedDecalVertex[] Vertices, int[] Indices);

/// <summary>Triangles of level water.</summary>
public sealed record ImportedWater(float Height, Vector2[] Vertices, int[] Indices);

/// <param name="Lods">From the finest. The materials of all of them are indices into <paramref name="Materials"/>.</param>
/// <param name="Collision">What the world collides with, in the space of the model. None for a model that is only seen.
/// The user data of a shape is the number of its piece, and its material a <see cref="SurfaceKind"/> or 0 for that of the piece.</param>
/// <param name="Pieces">One for a model that is always whole.</param>
/// <param name="Destruction">None for a model that does not break.</param>
public sealed record ImportedModel(string Name, IReadOnlyList<ImportedMaterial> Materials, IReadOnlyList<IReadOnlyList<ImportedSubset>> Lods,
    IReadOnlyList<hkpCollisionShape> Collision, IReadOnlyList<ImportedPiece> Pieces, ImportedDestruction? Destruction = null)
{
    /// <summary>The subsets of a LOD that are seen before anything is destroyed.</summary>
    public IEnumerable<ImportedSubset> Whole(int p_Lod)
    {
        if (Destruction == null)
            return Lods[p_Lod];

        var s_Shown = Destruction.Parts.Select(p_Part => p_Part.States[0].Piece).ToHashSet();
        return Lods[p_Lod].Where(p_Subset => s_Shown.Contains(p_Subset.Piece));
    }
}

/// <summary>What something is made of, for how it sounds, what bullets do to it and what flies around when it breaks.</summary>
public enum SurfaceKind
{
    Unknown,
    Concrete,
    Brick,
    Stone,
    Wood,
    Metal,
    Wire,
    Glass,
    Soil,
    Dust,
}

/// <summary>A piece of a model that is shown and collided with, or not, as a whole.</summary>
/// <param name="Surface">What it breaks like. A wall of metal sheets may take as much as one of bricks, so its shapes can be of something else.</param>
public sealed record ImportedPiece(string Name, SurfaceKind Surface);

/// <summary>How a model breaks: its parts, and which of them hold each other.</summary>
public sealed record ImportedDestruction(IReadOnlyList<ImportedPart> Parts, IReadOnlyList<(int First, int Second)> Links);

/// <param name="States">From the intact one to the one with no health left. Only one for a part that does not break.</param>
/// <param name="IsSupported">Whether it stands on its own. The other parts of a model with links fall with what they are linked to.</param>
/// <param name="IsFragile">Whether nothing can stand on it.</param>
public sealed record ImportedPart(string Name, IReadOnlyList<ImportedPartState> States, bool IsSupported, bool IsFragile);

/// <param name="Health">The health in percent at which the part comes into the state.</param>
/// <param name="Piece">What is left of the part, if anything is.</param>
/// <param name="Debris">What flies around when the part comes into the state.</param>
public sealed record ImportedPartState(float Health, int? Piece, IReadOnlyList<SurfaceKind> Debris);

/// <summary>The triangles of a LOD that are drawn with one material.</summary>
/// <param name="TexCoords">Where the vertices are on the material's textures.</param>
/// <param name="Piece">The piece of the model that they are of.</param>
/// <param name="Cover">Where the vertices are on the <see cref="ImportedMaterial.Cover"/> of a material that has one.</param>
public sealed record ImportedSubset(int Material, Vector3[] Positions, Vector3[] Normals, Vector2[] TexCoords, int[] Indices, int Piece = 0, Vector2[]? Cover = null);

/// <param name="Diffuse">The texture with the colour, and with the alpha of an alpha tested material. None for one of a single colour.</param>
/// <param name="Normal">The texture with the normals: the x is the red times the alpha, the y is the green.</param>
/// <param name="Tint">What the linear colour of the texture is multiplied by.</param>
/// <param name="IsGlass">Whether it is seen through. The engine draws it as glass of its own.</param>
public sealed record ImportedMaterial(string Name, string? Diffuse, string? Normal, Vector3 Tint, bool IsAlphaTested, bool IsTwoSided, bool IsGlass = false)
{
    /// <summary>
    /// A second texture with colours at texture coordinates of its own, which cover the model once. The colour is twice the
    /// product of both, so half is neutral, also for a material without the first texture. None for a material of one texture.
    /// </summary>
    public string? Cover { get; init; }

    /// <summary>
    /// How much of the light of the sun it mirrors, as the mean over the angles that it can be seen at: 0 for one that is dull.
    /// None when that is not known.
    /// </summary>
    public float? Shine { get; init; }
}

/// <param name="Model">An index into the level's models.</param>
public sealed record ImportedPlacement(string Id, int Model, Matrix4x4 Transform);

/// <param name="Kind">What the source calls it, e.g. m1a2.</param>
/// <param name="Team">0 for the first team and 1 for the second. When it is not known, the team of the nearest base.</param>
/// <param name="RespawnTime">The seconds until a lost one is back. None when that is not known.</param>
public sealed record ImportedVehicle(string Id, string Kind, Matrix4x4 Transform, int? Team = null, float? RespawnTime = null);

/// <summary>Reads a level of another engine's game for a level of this one.</summary>
public interface ILevelSource : IEngineInterface
{
    /// <summary>What a level's name begins with when this game has one of the same name.</summary>
    string Game { get; }

    /// <summary>The superbundles of the level that a mounted game does not have yet.</summary>
    IReadOnlyList<string> Superbundles(string p_Level);

    /// <param name="p_Mounter">The game, with the level mounted.</param>
    /// <param name="p_Level">The partition of the level, e.g. levels/mp_006cq.</param>
    ImportedLevel Read(IEngineMounter p_Mounter, string p_Level, TextWriter p_Log);
}

/// <summary>The ground of an imported level for the layers and the shaders of this engine.</summary>
/// <param name="Masks">Where the layers above the lowest one are, over the square of the ground that has a cover.</param>
/// <param name="Color">The tint of the ground by an x and a z, from 0 to 1. A half leaves it as it is.</param>
/// <param name="ColorSpacing">Metres between two samples of the tint.</param>
/// <param name="Area">Min x, min z, max x and max z of the ground with that tint. It goes on around it with less detail.</param>
/// <param name="Textures">The folder with the textures that take the place of those of the same last name in the shaders of the game.</param>
/// <param name="Shaders">The names of shaders that the level needs for its decals and water, besides those of the terrain it is made from.</param>
public sealed record LevelGround(IReadOnlyDictionary<int, TerrainImage> Masks, Func<double, double, Vector3>? Color, double ColorSpacing, float[] Area,
    IReadOnlyList<GroundDecals> Decals, GroundWater? Water, string? Textures, IReadOnlyList<string> Shaders)
{
    public static LevelGround None { get; } = new(new Dictionary<int, TerrainImage>(), null, 0, [], [], null, null, []);

    /// <summary>What is spread over the ground, by the number of the layer in the terrain that the new one is made from.</summary>
    public IReadOnlyDictionary<int, IReadOnlyList<TerrainGrowth>> Growth { get; init; } = new Dictionary<int, IReadOnlyList<TerrainGrowth>>();
}

/// <summary>Writes the models, the ground and the light of an imported level as assets of this engine.</summary>
public interface ILevelImport : IEngineInterface
{
    /// <summary>
    /// Puts the models with their textures and collision into the bundle, under the folder.
    /// </summary>
    /// <param name="p_Mounter">The game, which has the shaders that the materials use.</param>
    /// <returns>The models, vehicles, effects and sounds where the level has them.</returns>
    IReadOnlyList<LevelPlacement> Write(IEngineMounter p_Mounter, ImportedLevel p_Level, string p_Folder, BundleBuilder p_Bundle, TextWriter p_Log, WorkProgress p_Progress);

    /// <summary>What the ground is drawn with, for a level of the engine whose terrain a new level's is made from.</summary>
    LevelGround Ground(IEngineMounter p_Mounter, ImportedLevel p_Level, string p_Folder, BundleBuilder p_Bundle, TextWriter p_Log);

    /// <summary>What the water of a level is drawn with whose ground is the template's.</summary>
    LevelGround Water(IEngineMounter p_Mounter, ImportedWater p_Water, string p_Folder, BundleBuilder p_Bundle, TextWriter p_Log);

    /// <summary>Gives a partition of the game with light and sky those of the level. Their textures go into the bundle, under the folder.</summary>
    void Light(ImportedEnvironment p_Source, DatabasePartitionBase p_Environment, string p_Folder, BundleBuilder p_Bundle, TextWriter p_Log);

    /// <summary>Gives the partition of a new level a picture of it from above, for the map. Its texture goes into the bundle, under the folder.</summary>
    void Map(ImportedLevel p_Source, DatabasePartitionBase p_Level, string p_Folder, BundleBuilder p_Bundle);
}
