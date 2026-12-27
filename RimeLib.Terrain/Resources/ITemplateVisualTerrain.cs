using System;
using System.Collections.Generic;
using System.IO;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;

namespace RimeLib.Terrain.Resources;

/// <summary>A resource to add to a bundle: its name, payload, type and meta.</summary>
public sealed record GeneratedResource(string Name, byte[] Data, ResourceType Type, byte[]? Meta);

/// <summary>What <see cref="ITemplateVisualTerrain.Build"/> gives a terrain the visuals of.</summary>
public sealed class TemplateVisualTerrainRequest
{
    /// <summary>The terrain, as its TerrainData names it.</summary>
    public string Terrain { get; init; } = string.Empty;

    /// <summary>The game the template is in, which also holds the template's decals.</summary>
    public required IEngineMounter TemplateGame { get; init; }

    /// <summary>The template's visual terrain and its name.</summary>
    public required IResourceObject Template { get; init; }
    public string TemplateName { get; init; } = string.Empty;

    /// <summary>
    /// How many quadtree levels more the terrain has than the template for the same metres. The engine picks the shader
    /// of the near ground by level.
    /// </summary>
    public int LevelOffset { get; init; }

    /// <summary>
    /// Whether the near ground is drawn for every set of layers, for a terrain that an author paints. The level then has to
    /// hold the shaders that the game does not have.
    /// </summary>
    public bool EveryNearDraw { get; init; }

    /// <summary>The bundle's resources, where the terrain's streaming tree may be.</summary>
    public IReadOnlyDictionary<string, IResourceObject> BundleResources { get; init; } = new Dictionary<string, IResourceObject>();

    /// <summary>The engine of the terrain's own decals and visual terrain.</summary>
    public EngineType OwnEngine { get; init; }

    /// <summary>The game the terrain's own visual terrain is in, when it is given.</summary>
    public IEngineMounter? OwnGame { get; init; }

    /// <summary>The terrain's own decals, or null for decals with no geometry.</summary>
    public IResourceObject? OwnDecals { get; init; }

    /// <summary>What lies on the terrain when it has no decals of its own, in the order it is drawn, and the height of the terrain by an x and a z.</summary>
    public IReadOnlyList<GroundDecals> Decals { get; init; } = [];
    public Func<double, double, double>? Height { get; init; }

    /// <summary>The water of a terrain that has no decals of its own.</summary>
    public GroundWater? OpenWater { get; init; }

    /// <summary>What is spread over the template's layers, by their number. Only meshes that the template spreads have the shaders for it.</summary>
    public IReadOnlyDictionary<int, IReadOnlyList<TerrainGrowth>> Growth { get; init; } = new Dictionary<int, IReadOnlyList<TerrainGrowth>>();

    /// <summary>The terrain's own visual terrain and layer combinations, or null to draw with the template's layers.</summary>
    public IResourceObject? OwnVisual { get; init; }
    public IResourceObject? OwnLayerCombinations { get; init; }

    /// <summary>Decal shaders chosen by hand, as pattern=shader pairs separated by ';', the shader '*' for the decal's own.</summary>
    public string? DecalShaders { get; init; }

    /// <summary>Names to move in the terrain's own shaders' names, as 'from=to'.</summary>
    public string? MoveNames { get; init; }

    /// <summary>The terrain's water: level stretches, each between two corners at the height of its surface. It is drawn with the template's water shader.</summary>
    public IReadOnlyList<(System.Numerics.Vector3 Min, System.Numerics.Vector3 Max)> Water { get; init; } = [];

    /// <summary>Whether the terrain's own layers keep their 3d draw methods, whose shaders the level then has to hold too.</summary>
    public bool Keep3d { get; init; }

    /// <summary>Whether the terrain's own layers keep the meshes scattered on them, which the level then has to hold with the mask scale shaders.</summary>
    public bool Scattering { get; init; }

    /// <summary>The meshes the level has shaders for that draw them scattered, as this engine names them; others are not scattered.</summary>
    public IReadOnlyCollection<string> ScatteredMeshes { get; init; } = [];
}

/// <summary>A mesh that is spread over a layer of the ground.</summary>
/// <param name="Density">How many there are on a square metre.</param>
/// <param name="MinMask">The least of the layer's mask that it is on.</param>
public sealed record TerrainGrowth(string Mesh, float Density, float MinMask, float MaxMask, float MinScale, float MaxScale)
{
    /// <summary>The mesh that the template spreads which this one is drawn like, for one that the template does not.</summary>
    public string? Like { get; init; }
}

/// <summary>A mesh a terrain scatters, as its own engine names it, and the instancing method it is drawn with (fb::ShaderInstancingMethod).</summary>
public readonly record struct ScatteredMesh(string Name, int Instancing);

/// <summary>Gives a terrain the visuals of one of this engine's own terrains.</summary>
public interface ITemplateVisualTerrain : IEngineInterface
{
    /// <summary>
    /// The meshes another engine's visual terrain scatters in this engine's, each with every method it is drawn with.
    /// <paramref name="p_Source"/> needs its <see cref="VisualTerrainInfo.Conversion"/>.
    /// </summary>
    IReadOnlyList<ScatteredMesh> ScatteredMeshes(VisualTerrainInfo p_Source);

    /// <summary>
    /// The visual terrain, decals and, where the bundle holds it, the streaming tree to add, or null
    /// when that cannot be done; what it did and why not are written to <paramref name="p_Log"/>.
    /// </summary>
    IReadOnlyList<GeneratedResource>? Build(TemplateVisualTerrainRequest p_Request, TextWriter p_Log);
}
