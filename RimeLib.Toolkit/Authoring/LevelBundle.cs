using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Serialization;
using RimeLib.Toolkit.Building;

namespace RimeLib.Toolkit.Authoring;

/// <summary>What a project puts in a level: partitions, placed objects and terrain, each optional.</summary>
public abstract class LevelContent
{
    /// <summary>A file of complete JSON partitions to put in the bundle.</summary>
    public string? Partitions { get; set; }

    /// <summary>
    /// The .sb files of finished superbundles with one bundle each, such as weapon models, whose contents go into the
    /// bundle. Each has its .toc beside it. Equal textures of the models are stored once.
    /// </summary>
    public string[]? Bundles { get; set; }

    /// <summary>Pictures of new weapons for the deployment screen, in the bundle <c>&lt;superbundle&gt;_menu</c>.</summary>
    public MenuImage[]? Images { get; set; }

    public LevelWorldRequest? World { get; set; }

    /// <summary>The level's terrain and the project's strokes on it.</summary>
    public TerrainRequest? Terrain { get; set; }
}

/// <summary>A level build: the content in the bundle of one superbundle.</summary>
public sealed class LevelRequest : LevelContent
{
    /// <summary>The superbundle to build, including the platform.</summary>
    public string? Superbundle { get; set; }
}

/// <summary>
/// A PNG file that becomes three interface textures, in the sizes of the game's own weapon pictures: <c>Name</c>,
/// <c>Name_small</c> for lists and <c>Name_unlock</c> for the end of the round.
/// </summary>
public sealed record MenuImage(string Name, string File, string? Label = null);

public sealed record LevelBundleReport
{
    public string? Superbundle { get; init; }
    public string? TerrainBundle { get; init; }
    public string? StreamingTree { get; init; }
    public int Partitions { get; init; }
    public int Bundles { get; init; }
    public int Images { get; init; }
    public int HeightTiles { get; init; }
    public double Spacing { get; init; }
    public int Chunks { get; init; }
    public long Bytes { get; init; }
    public int ChangedMaskSamples { get; init; }
    public int ClippedMaskSamples { get; init; }
    public LevelWorldReport? World { get; init; }
    public string[] Warnings { get; init; } = [];
}

/// <summary>
/// Builds a level's non-CAS superbundle: JSON partitions, finished bundles and the world of placed objects in the bundle named as the
/// superbundle, the menu pictures in their own bundle, and optionally the terrain. The stock tree is decoded once, the project's strokes change its heights, masks and materials, and the
/// whole tree is encoded again with new chunks, which the engine fetches by id as it does the stock ones.
/// </summary>
/// <remarks>
/// The tree goes in its own bundle, <c>&lt;superbundle&gt;_terrain</c>, under the stock name. The engine keeps the
/// first resource of a name it loads, so that bundle must load before the level's bundle.
/// </remarks>
public static class LevelBundle
{
    public static LevelBundleReport Build(IEngineMounter p_Mounter, LevelRequest p_Request, IPartitionConverter p_Reader, IPartitionGenerator p_Writer,
        string p_Output)
    {
        if (string.IsNullOrWhiteSpace(p_Request.Superbundle))
            throw new BuildException(BuildError.InvalidInput, "Name the superbundle to build.", Field: "superbundle");

        var s_Sb = SuperbundleBuilder.Create(p_Mounter.GetEngineType(), p_Request.Superbundle);
        var s_Terrain = p_Request.Terrain is { Edits.Strokes.Count: > 0 } ? p_Request.Terrain : null;
        var s_Placements = p_Request.World?.Placements ?? [];
        var s_Report = new LevelBundleReport { Superbundle = p_Request.Superbundle };

        var s_Bundle = BundleBuilder.Create(p_Request.Superbundle);
        if (!string.IsNullOrWhiteSpace(p_Request.Partitions))
            s_Report = s_Report with { Partitions = AddJsonPartitions(s_Bundle, p_Request.Partitions, p_Reader, p_Writer) };

        if (p_Request.Bundles is { Length: > 0 })
        {
            AddBundles(s_Sb, s_Bundle, p_Mounter, p_Request.Bundles, p_Request.Superbundle);
            s_Report = s_Report with { Bundles = p_Request.Bundles.Length };
        }

        if (s_Placements.Count > 0)
        {
            if (!EngineInterfaceRegistry.IsSupported<ILevelWorld>(p_Mounter.GetEngineType()))
                throw new BuildException(BuildError.Unsupported, $"Placing objects is not supported on {p_Mounter.GetEngineType()}.", Field: "world");

            var s_Name = p_Request.Superbundle[(p_Request.Superbundle.LastIndexOf('/') + 1)..];
            var (s_World, s_Ids) = EngineInterfaceRegistry.Create<ILevelWorld>(p_Mounter.GetEngineType()).Build(s_Name, s_Placements, p_Hash => Variation(p_Mounter, p_Reader, p_Hash));
            s_Bundle.WithPartition(s_World.Name.ToLowerInvariant(), new MemoryObject(p_Writer.ToBytes(s_World)));
            s_Report = s_Report with { Partitions = s_Report.Partitions + 1, World = s_Ids };
        }
        s_Sb.WithBundle(s_Bundle.Build());

        if (p_Request.Images is { Length: > 0 })
        {
            AddMenuBundle(s_Sb, p_Mounter, p_Request.Images, p_Request.Superbundle);
            s_Report = s_Report with { Images = p_Request.Images.Length };
        }

        if (s_Terrain == null && s_Report.Partitions == 0 && s_Report.Bundles == 0 && s_Report.Images == 0)
            throw new BuildException(BuildError.InvalidInput, "There are no terrain edits, placed objects or partitions to build.", Field: "terrain");

        if (s_Terrain != null)
            s_Report = BuildTerrain(s_Sb, p_Mounter, p_Request.Superbundle, s_Terrain, s_Report);

        return s_Report with { Warnings = [..s_Report.Warnings, ..SuperbundleOutput.Write(s_Sb, p_Output, p_Request.Superbundle)] };
    }

    /// <summary>The contents of finished superbundles, by their .sb files.</summary>
    internal static void AddBundles(SuperbundleBuilder p_Sb, BundleBuilder p_Bundle, IEngineMounter p_Mounter, string[] p_Files, string p_Superbundle)
    {
        var s_Partitions = EngineInterfaceRegistry.Create<IAssetPartitions>(p_Mounter.GetEngineType());
        foreach (var s_Path in p_Files)
            s_Partitions.CopyBundle(Path.ChangeExtension(s_Path, null), p_Bundle, p_Sb);

        s_Partitions.ShareTextures(p_Bundle, p_Superbundle);
    }

    internal static void AddMenuBundle(SuperbundleBuilder p_Sb, IEngineMounter p_Mounter, MenuImage[] p_Images, string p_Superbundle)
    {
        var s_Partitions = EngineInterfaceRegistry.Create<IAssetPartitions>(p_Mounter.GetEngineType());
        var s_Bundle = BundleBuilder.Create(p_Superbundle + "_menu");

        foreach (var s_Image in p_Images)
        {
            var s_Png = File.ReadAllBytes(s_Image.File);

            try
            {
                foreach (var (s_Resource, s_Chunk) in s_Partitions.MenuPictures(s_Image.Name.ToLowerInvariant(), s_Png))
                {
                    s_Bundle.WithResource(s_Resource);
                    // A texture that is loaded on demand reads its chunk from the superbundle.
                    p_Sb.WithChunk(s_Chunk);
                }
            }
            catch (InvalidDataException s_Error)
            {
                throw new BuildException(BuildError.InvalidInput, $"{s_Image.Label ?? s_Image.File} cannot be used: {s_Error.Message}", Field: "images");
            }
        }

        p_Sb.WithBundle(s_Bundle.Build());
    }

    /// <summary>The object variation with the name hash. It has the name of its partition.</summary>
    internal static DatabasePartitionBase Variation(IEngineMounter p_Mounter, IPartitionConverter p_Reader, uint p_Hash)
    {
        if (!p_Mounter.TryGetPartitionByHashLower(p_Hash, out var s_Partition))
            throw new BuildException(BuildError.InvalidInput, $"The game has no object variation with the hash {p_Hash}.", Field: "world.placements");

        return p_Reader.FromPartitionObject(s_Partition.OriginalName.ToLowerInvariant(), s_Partition.FirstVariant);
    }

    /// <summary>Each partition of a JSON array of named partitions, under its name in lower case.</summary>
    internal static int AddJsonPartitions(BundleBuilder p_Bundle, string p_Path, IPartitionConverter p_Reader, IPartitionGenerator p_Writer)
    {
        using var s_File = File.OpenText(p_Path);
        using var s_Reader = new JsonTextReader(s_File) { DateParseHandling = DateParseHandling.None };
        var s_Partitions = JArray.Load(s_Reader);

        if (s_Partitions.Any(p_P => string.IsNullOrWhiteSpace((string?)p_P["Name"])))
            throw new BuildException(BuildError.InvalidInput, "A partition is missing its name.", Field: "partitions");

        foreach (var s_Json in s_Partitions)
        {
            using var s_Input = new StringReader(s_Json.ToString(Formatting.None));
            var s_Partition = p_Reader.FromJsonStream(s_Input);
            p_Bundle.WithPartition(s_Partition.Name.ToLowerInvariant(), new MemoryObject(p_Writer.ToBytes(s_Partition)));
        }

        return s_Partitions.Count;
    }

    static LevelBundleReport BuildTerrain(SuperbundleBuilder p_Sb, IEngineMounter p_Mounter, string p_Superbundle, TerrainRequest p_Request,
        LevelBundleReport p_Report)
    {
        var s_Writer = LevelTerrain.Writer(p_Mounter);
        var s_State = LevelTerrain.Load(p_Mounter, p_Request);
        var s_Layers = LevelTerrain.Decode(p_Mounter, s_State);
        var s_Warnings = new List<string>();
        var s_ChangedMask = 0;
        var s_Clipped = 0;

        // Heights, masks and materials do not depend on each other, so each takes its strokes in project order on its
        // own. Masks are clipped once per layer, layers in ascending order.
        LevelTerrain.ApplyHeightStrokes(s_Layers.Height, p_Request);

        foreach (var s_Layer in LevelTerrain.PaintedLayers(p_Request.Edits))
        {
            if (s_Layers.Masks is null)
                throw new BuildException(BuildError.Unsupported, $"{s_State.Name} has no layer masks.", Field: "edits");

            s_ChangedMask += LevelTerrain.ApplyPaintStrokes(s_Layers.Masks, s_Layer, p_Request.Edits, out var s_LayerClipped);
            s_Clipped += s_LayerClipped;
        }

        if (s_Clipped > 0)
            s_Warnings.Add($"{s_Clipped} mask samples kept their value: painting there would add or remove a layer where the terrain has no combination for it.");

        if (p_Request.Edits!.Strokes!.Any(p_S => p_S.Op == "material"))
        {
            if (s_Layers.Material is null)
                throw new BuildException(BuildError.Unsupported, $"{s_State.Name} has no physical material tree.", Field: "edits");

            LevelTerrain.ApplyMaterialStrokes(s_Layers.Material, p_Request.Edits);
        }

        var (s_Tree, s_Chunks) = s_Writer.Encode(s_Layers, s_State.Name);

        // Read back through the chunks just made: a tree or chunk that does not parse fails here.
        var s_Made = s_Chunks.ToDictionary(p_C => p_C.Id, p_C => p_C.Data);
        var s_Surface = LevelTerrain.ReadSurface(p_Mounter, new TerrainState { Name = s_State.Name, Tree = s_Tree }, p_Id => s_Made.GetValueOrDefault(p_Id)?.ToArray());
        s_Warnings.AddRange(s_Surface.Warnings);

        var s_TerrainBundle = p_Superbundle + "_terrain";
        var s_Bundle = BundleBuilder.Create(s_TerrainBundle);
        s_Bundle.WithResource(s_State.Name, new MemoryResource(s_State.Name, s_Tree, ResourceType.TerrainStreamingTree, null));
        p_Sb.WithBundle(s_Bundle.Build());
        foreach (var (s_Id, s_Bytes) in s_Chunks)
            p_Sb.WithChunk(s_Id, new MemoryChunk(s_Bytes, null, (int)Frostbite.Utils.HashQuick(s_State.Name)));

        return p_Report with
        {
            StreamingTree = s_State.Name,
            TerrainBundle = s_TerrainBundle,
            HeightTiles = s_Surface.Tiles.Count,
            Spacing = s_Layers.Height.Spacing,
            Chunks = s_Chunks.Count,
            Bytes = s_Tree.Length + s_Chunks.Sum(p_C => p_C.Data.Length),
            ChangedMaskSamples = s_ChangedMask,
            ClippedMaskSamples = s_Clipped,
            Warnings = s_Warnings.ToArray(),
        };
    }
}
