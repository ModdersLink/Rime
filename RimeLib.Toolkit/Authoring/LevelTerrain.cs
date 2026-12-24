using System.Globalization;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Terrain.Resources;

namespace RimeLib.Toolkit.Authoring;

/// <summary>A request on a level's terrain; each terrain command and the level bundle build use the fields they need.</summary>
public sealed class TerrainRequest
{
    /// <summary>The level's bundle or map name; its streaming tree is used.</summary>
    public string? Level { get; set; }

    /// <summary>The streaming tree resource, instead of the level's.</summary>
    public string? StreamingTree { get; set; }

    /// <summary>The project's terrain folder, absolute: every file the request names is a name in it.</summary>
    public string? Folder { get; set; }

    /// <summary>A heightmap or layer file to write or read.</summary>
    public string? File { get; set; }

    /// <summary>Exported area: min x, min z, max x, max z. Every tile when absent.</summary>
    public double[]? Bounds { get; set; }

    /// <summary>Exported metres between samples. The finest tile's when absent.</summary>
    public double? Spacing { get; set; }

    /// <summary>The layer to export: "mask" or "material".</summary>
    public string? Layer { get; set; }

    /// <summary>The visual layer of a mask export.</summary>
    public int? Index { get; set; }

    /// <summary>The project's strokes in apply order. A level bundle build rebuilds the terrain when there are any.</summary>
    public TerrainEditsRequest? Edits { get; set; }
}

public sealed class TerrainEditsRequest
{
    public List<TerrainStrokeRequest>? Strokes { get; set; }
}

/// <summary>One stroke of the project's terrain layer, as MapEditor's TerrainEdits records it.</summary>
public sealed class TerrainStrokeRequest
{
    public string? Id { get; set; }
    public string? Op { get; set; }

    /// <summary>"x,z,radius,amount;..." in metres.</summary>
    public string? Dabs { get; set; }

    public int? Layer { get; set; }

    /// <summary>A material stroke's material, packed as the terrain's material palette holds it.</summary>
    public uint? Material { get; set; }

    /// <summary>A heightmap stroke's stored file.</summary>
    public string? Source { get; set; }
}

/// <summary>A level's streaming tree as mounted.</summary>
public sealed class TerrainState
{
    public required string Name { get; init; }
    public string? Visual { get; init; }
    public required byte[] Tree { get; init; }
}

/// <summary>A level's terrain in the mounted game, and the request's terrain files and strokes.</summary>
public static class LevelTerrain
{
    /// <summary>Gives each sample of the heights the height at its place, in metres by its x and z.</summary>
    public static void SetHeights(TerrainHeightmap p_Map, Func<double, double, double> p_Height)
    {
        for (var z = 0; z < p_Map.Height; z++)
        for (var x = 0; x < p_Map.Width; x++)
        {
            var s_Height = p_Height(p_Map.MinX + x * p_Map.Spacing, p_Map.MinZ + z * p_Map.Spacing);
            p_Map.Samples[z * p_Map.Width + x] = (ushort)System.Math.Clamp(System.Math.Round(s_Height / p_Map.HeightScale), 0, ushort.MaxValue);
        }
    }

    /// <summary>The requested streaming tree as mounted.</summary>
    public static TerrainState Load(IEngineMounter p_Mounter, TerrainRequest p_Request)
    {
        var s_Name = p_Request.StreamingTree;
        string? s_Visual = null;

        if (string.IsNullOrWhiteSpace(s_Name))
        {
            if (string.IsNullOrWhiteSpace(p_Request.Level))
                throw new BuildException(BuildError.InvalidInput, "The request names no level or streaming tree.", Field: "level");

            (s_Name, s_Visual) = FindStreamingTree(p_Mounter, p_Request.Level);
        }

        if (!p_Mounter.TryGetResource(s_Name, out var s_Resource) || s_Resource.FirstVariant is null)
            throw new BuildException(BuildError.InvalidInput, $"Could not find the terrain resource {s_Name}.", Field: "streamingTree");

        var s_Tree = s_Resource.FirstVariant.ReadAll();

        return new TerrainState { Name = s_Name, Visual = s_Visual, Tree = s_Tree };
    }

    /// <summary>
    /// The streaming tree in the level's own bundle, and the VisualTerrain beside it when there is one.
    /// <paramref name="p_Level"/> is the level's bundle, with or without the win32/ prefix, or the map name alone
    /// (mp_001 for levels/mp_001/mp_001).
    /// </summary>
    static (string Tree, string? Visual) FindStreamingTree(IEngineMounter p_Mounter, string p_Level)
    {
        var s_Level = p_Level.Trim().Replace('\\', '/');
        if (!s_Level.Contains('/'))
            s_Level = $"levels/{s_Level}/{s_Level}";
        s_Level = BundleNames.Engine(s_Level);

        var s_Bundle = p_Mounter.GetMountedBundles().FirstOrDefault(p_B => p_B.Equals(s_Level, StringComparison.OrdinalIgnoreCase))
            ?? throw new BuildException(BuildError.Unsupported, $"The level bundle {s_Level} is not mounted.", Field: "level");

        var s_Resources = p_Mounter.GetResourcesInBundle(s_Bundle).ToList();
        var s_Trees = s_Resources.Where(p_R => p_R.ResourceType == ResourceType.TerrainStreamingTree)
            .Select(p_R => p_R.Name)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (s_Trees.Count == 0)
            throw new BuildException(BuildError.Unsupported, $"The level {s_Level} has no terrain.", Field: "level");

        if (s_Trees.Count > 1)
            throw new BuildException(BuildError.Unsupported, $"The level {s_Level} has {s_Trees.Count} terrain streaming trees ({string.Join(", ", s_Trees)}); " +
                                                             "name the one to use.", Field: "level");

        var s_Tree = s_Trees[0];
        var s_VisualName = s_Tree.EndsWith(".streamingtree", StringComparison.OrdinalIgnoreCase)
            ? s_Tree[..^".streamingtree".Length] + ".visual"
            : null;
        var s_Visual = s_Resources.Where(p_R => p_R.ResourceType == ResourceType.VisualTerrain)
            .Select(p_R => p_R.Name)
            .FirstOrDefault(p_Name => s_VisualName is null || p_Name.Equals(s_VisualName, StringComparison.OrdinalIgnoreCase));

        return (s_Tree, s_Visual);
    }

    static Func<GUID, byte[]?> ChunkReader(IEngineMounter p_Mounter) => p_Id => p_Mounter.ReadChunk(p_Id);

    static ITerrainCodec Codec(IEngineMounter p_Mounter)
    {
        var s_Engine = p_Mounter.GetEngineType();
        if (!EngineInterfaceRegistry.IsSupported<ITerrainCodec>(s_Engine))
            throw new BuildException(BuildError.Unsupported, $"Terrains cannot be read on {s_Engine}.");

        return EngineInterfaceRegistry.Create<ITerrainCodec>(s_Engine);
    }

    /// <summary>The mounted engine's terrain writer. Some engines' terrains are read but not written.</summary>
    public static ITerrainWriter Writer(IEngineMounter p_Mounter)
    {
        var s_Engine = p_Mounter.GetEngineType();
        if (!EngineInterfaceRegistry.IsSupported<ITerrainWriter>(s_Engine))
            throw new BuildException(BuildError.Unsupported, $"Terrains cannot be rebuilt on {s_Engine}.");

        return EngineInterfaceRegistry.Create<ITerrainWriter>(s_Engine);
    }

    /// <summary>Every layer of the tree, read through the mounted chunks. The heights can be left out.</summary>
    public static TerrainLayers Decode(IEngineMounter p_Mounter, TerrainState p_State, bool p_WithHeights = true)
    {
        try
        {
            return Codec(p_Mounter).Decode(p_State.Tree, ChunkReader(p_Mounter), p_WithHeights);
        }
        catch (InvalidDataException s_Error)
        {
            throw new BuildException(BuildError.Unsupported, $"{p_State.Name} cannot be read: {s_Error.Message}");
        }
    }

    /// <summary>The heights and masks of the tree, through the given chunks or the mounted ones.</summary>
    public static TerrainSurface ReadSurface(IEngineMounter p_Mounter, TerrainState p_State, Func<GUID, byte[]?>? p_ReadChunk = null)
    {
        var s_Engine = p_Mounter.GetEngineType();
        if (!EngineInterfaceRegistry.IsSupported<ITerrainSurface>(s_Engine))
            throw new BuildException(BuildError.Unsupported, $"Terrain heights cannot be read on {s_Engine}.");

        if (!EngineInterfaceRegistry.Create<ITerrainSurface>(s_Engine).ReadSurface(p_State.Tree, p_ReadChunk ?? ChunkReader(p_Mounter), out var s_Surface)
            || s_Surface is null)
            throw new BuildException(BuildError.Unsupported, $"{p_State.Name} has no heightfield.");

        if (s_Surface.MissingChunks > 0)
            throw new BuildException(BuildError.Unsupported, $"{s_Surface.MissingChunks} chunks of {p_State.Name} are not mounted, so some of its heights cannot be read.");

        return s_Surface;
    }

    /// <summary>A file the request names, in its terrain folder.</summary>
    public static string TerrainPath(TerrainRequest p_Request, string p_File) =>
        p_Request.Folder is { } s_Folder && Path.IsPathFullyQualified(s_Folder)
            ? Path.Combine(s_Folder, p_File)
            : throw new BuildException(BuildError.InvalidInput, "Give the terrain folder as an absolute path.", Field: "folder");

    /// <summary>Applies the request's height strokes (raise, lower, flatten, smooth and heightmap) to the map in order.</summary>
    public static int ApplyHeightStrokes(TerrainHeightmap p_Map, TerrainRequest p_Request)
    {
        var s_Strokes = new List<(IReadOnlyList<TerrainDab>? Dabs, TerrainHeightmapFile? Source)>();

        foreach (var s_Stroke in Strokes(p_Request.Edits))
        {
            switch (s_Stroke.Op)
            {
                case "raise" or "lower" or "flatten" or "smooth":
                    s_Strokes.Add((ParseDabs(s_Stroke), null));
                    break;

                case "heightmap":
                    if (string.IsNullOrWhiteSpace(s_Stroke.Source))
                        throw new BuildException(BuildError.InvalidInput, $"{Label(s_Stroke)} names no heightmap.", Field: "edits");

                    s_Strokes.Add((null, TerrainHeightmap.Open(TerrainPath(p_Request, s_Stroke.Source))));
                    break;
            }
        }

        return TerrainStrokes.ApplyHeights(p_Map, s_Strokes);
    }

    /// <summary>The visual layers the request's paint strokes change, in ascending order.</summary>
    public static IEnumerable<int> PaintedLayers(TerrainEditsRequest? p_Edits) =>
        Strokes(p_Edits).Where(p_S => p_S.Op == "paint").Select(p_S => p_S.Layer!.Value).Distinct().Order();

    /// <summary>
    /// Applies the request's paint strokes of one visual layer to its masks, as <see cref="TerrainMaskEdit.Paint"/>
    /// writes them. Returns the subtile samples that changed, and in <paramref name="p_Clipped"/> those it kept.
    /// </summary>
    public static int ApplyPaintStrokes(TerrainMaskLayers p_Masks, int p_Layer, TerrainEditsRequest? p_Edits, out int p_Clipped)
    {
        var s_Painted = TerrainMaskEdit.Grid(p_Masks, p_Layer);
        TerrainStrokes.PaintMask(s_Painted, Strokes(p_Edits).Where(p_S => p_S.Op == "paint" && p_S.Layer == p_Layer).SelectMany(ParseDabs));
        return TerrainMaskEdit.Paint(p_Masks, p_Layer, s_Painted, out p_Clipped);
    }

    /// <summary>Puts visual layers on ground that the terrain's lowest layer covers, first those of the cover and then what the request paints.</summary>
    public static void PaintGround(IEngineMounter p_Mounter, TerrainLayers p_Layers, IResourceObject p_Visual, IReadOnlyDictionary<int, TerrainImage> p_Cover, TerrainEditsRequest? p_Edits)
    {
        var s_Paint = PaintedLayers(p_Edits)
            .ToDictionary(p_Layer => p_Layer, p_Layer => Strokes(p_Edits).Where(p_S => p_S.Op == "paint" && p_S.Layer == p_Layer).SelectMany(ParseDabs).ToList());
        if (s_Paint.Count == 0 && p_Cover.Count == 0)
            return;

        if (!EngineInterfaceRegistry.Create<IVisualTerrain>(p_Mounter.GetEngineType()).ReadVisualTerrain(p_Visual, p_Mounter, out var s_Visual))
            throw new BuildException(BuildError.Unsupported, "The layers of the ground cannot be read.");

        if (s_Paint.Keys.FirstOrDefault(p_Layer => p_Layer < 0 || p_Layer >= s_Visual!.LayerCount, -1) is >= 0 and var s_Unknown)
            throw new BuildException(BuildError.InvalidInput, $"The ground has no layer {s_Unknown}.", Field: "edits");

        // A combination without a 3d draw has no detail near the camera.
        var s_Combinations = s_Visual!.Combinations
            .Select((p_C, i) => (p_C.Layers, Kinds: s_Visual.Draws.Where(p_D => p_D.Combination == i).Select(p_D => p_D.Kind).ToHashSet()))
            .Where(p_C => p_C.Kinds.Contains("2d"))
            .OrderByDescending(p_C => p_C.Kinds.Contains("3d"))
            .ThenBy(p_C => p_C.Layers.Count)
            .Select(p_C => p_C.Layers);
        p_Layers.Masks = Writer(p_Mounter).PaintGround(p_Layers.Masks!, p_Cover, s_Paint, s_Combinations, p_Layers.Height.Spacing);
    }

    /// <summary>Applies the request's material strokes to the material image in order.</summary>
    public static int ApplyMaterialStrokes(TerrainImage p_Material, TerrainEditsRequest? p_Edits)
    {
        var s_Changed = 0;
        foreach (var s_Stroke in Strokes(p_Edits).Where(p_S => p_S.Op == "material"))
        {
            try
            {
                s_Changed += TerrainStrokes.PaintMaterial(p_Material, s_Stroke.Material!.Value, ParseDabs(s_Stroke));
            }
            catch (InvalidOperationException s_Error)
            {
                throw new BuildException(BuildError.InvalidInput, $"{Label(s_Stroke)}: {s_Error.Message}", Field: "edits");
            }
        }

        return s_Changed;
    }

    /// <summary>The request's strokes, each checked for an operation and the value it needs.</summary>
    static IEnumerable<TerrainStrokeRequest> Strokes(TerrainEditsRequest? p_Edits)
    {
        foreach (var s_Stroke in p_Edits?.Strokes ?? [])
        {
            var s_Missing = s_Stroke.Op switch
            {
                "raise" or "lower" or "flatten" or "smooth" or "heightmap" => null,
                "paint" => s_Stroke.Layer is null ? "layer" : null,
                "material" => s_Stroke.Material is null ? "material" : null,
                _ => throw new BuildException(BuildError.InvalidInput, $"{Label(s_Stroke)} has the unknown operation '{s_Stroke.Op}'.", Field: "edits"),
            };

            if (s_Missing is not null)
                throw new BuildException(BuildError.InvalidInput, $"{Label(s_Stroke)} names no {s_Missing}.", Field: "edits");

            yield return s_Stroke;
        }
    }

    static string Label(TerrainStrokeRequest p_Stroke) => $"Terrain stroke {p_Stroke.Id ?? "(no id)"}";

    /// <summary>"x,z,r,amount;..." as dabs.</summary>
    static List<TerrainDab> ParseDabs(TerrainStrokeRequest p_Stroke)
    {
        var s_Dabs = new List<TerrainDab>();
        foreach (var s_Dab in (p_Stroke.Dabs ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var s_Parts = s_Dab.Split(',');
            var s_Values = new float[4];
            if (s_Parts.Length != 4 || !s_Parts.Select((p_P, i) => float.TryParse(p_P, NumberStyles.Float, CultureInfo.InvariantCulture, out s_Values[i])).All(p_Ok => p_Ok))
                throw new BuildException(BuildError.InvalidInput, $"{Label(p_Stroke)} has the malformed dab '{s_Dab}'.", Field: "edits");

            s_Dabs.Add(new TerrainDab(s_Values[0], s_Values[1], s_Values[2], s_Values[3]));
        }

        return s_Dabs;
    }
}
