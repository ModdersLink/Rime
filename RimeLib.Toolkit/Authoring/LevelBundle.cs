using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Serialization;
using RimeLib.Shader;
using RimeLib.Toolkit.Building;

namespace RimeLib.Toolkit.Authoring;

/// <summary>What a project puts in a level: partitions, placed objects and terrain, each optional.</summary>
public abstract class LevelContent
{
    /// <summary>A file of complete JSON partitions to put in the bundle.</summary>
    public string? Partitions { get; set; }

    /// <summary>
    /// The .sb files of finished superbundles, such as weapon models. Each has its .toc beside it. The bundle with the name of
    /// its superbundle goes into the bundle of the project. Equal textures of the models are stored once. Other bundles, such
    /// as the poses of a soldier in a seat, stay apart, because the mod chooses which of them it loads.
    /// </summary>
    public string[]? Bundles { get; set; }

    /// <summary>Pictures of new weapons for the deployment screen, in the bundle <c>&lt;superbundle&gt;_menu</c>.</summary>
    public MenuImage[]? Images { get; set; }

    /// <summary>Databases of edited surfaces, as <c>generate_surface</c> makes them, in the bundle <c>&lt;superbundle&gt;_shaders</c>.</summary>
    public byte[][]? Shaders { get; set; }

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
    public int Shaders { get; init; }
    public int HeightTiles { get; init; }
    public double Spacing { get; init; }
    public int Chunks { get; init; }
    public long Bytes { get; init; }
    public LevelWorldReport? World { get; init; }
    public string[] Warnings { get; init; } = [];
}

/// <summary>
/// Builds a level's superbundle: JSON partitions, finished bundles and the world of placed objects in the bundle named as the
/// superbundle, what needs a game mode in <c>&lt;superbundle&gt;_mode</c>, the menu pictures and the edited shaders in their own
/// bundles, and optionally the terrain. The stock tree is decoded once, the project's strokes change its heights, masks and
/// materials, and the tree is encoded again with new chunks, which the engine fetches by id as it does the stock ones. A tree in
/// the game's catalog keeps the stock chunks of the ground that no stroke changes.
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
        var s_Report = new LevelBundleReport { Superbundle = p_Request.Superbundle };

        var s_Bundle = BundleBuilder.Create(p_Request.Superbundle);
        if (!string.IsNullOrWhiteSpace(p_Request.Partitions))
            s_Report = s_Report with { Partitions = AddJsonPartitions(s_Bundle, p_Request.Partitions, p_Reader, p_Writer) };

        var s_Files = p_Request.Bundles ?? [];
        var s_Mode = p_Request.World?.Mode;
        if (s_Mode?.Bundles?.Any(p_Index => p_Index < 0 || p_Index >= s_Files.Length) == true)
            throw new BuildException(BuildError.InvalidInput, "The game mode names a finished bundle that is not in the list.", Field: "world.mode.bundles");

        var s_ModeFiles = (s_Mode?.Bundles ?? []).Select(p_Index => s_Files[p_Index]).ToHashSet();
        AddBundles(s_Sb, s_Bundle, p_Mounter, s_Files.Except(s_ModeFiles).ToArray(), p_Request.Superbundle);
        s_Report = s_Report with { Bundles = s_Files.Length };

        IReadOnlyDictionary<string, List<object>>? s_Rules = null;
        if (p_Request.World is { LevelName: not null } s_Request)
        {
            var s_Pictures = new BorderPictures(EngineInterfaceRegistry.Create<IAssetPartitions>(p_Mounter.GetEngineType()), s_Bundle, s_Sb,
                p_Request.Superbundle, p_Request.Superbundle, s_Request.Center!, s_Request.Size);
            s_Rules = EngineInterfaceRegistry.Create<ILevelModes>(p_Mounter.GetEngineType()).Rules(s_Request, p_Mounter, p_Reader, s_Pictures.Of);
            s_Report = s_Report with { Partitions = s_Report.Partitions + s_Pictures.Count };
        }

        var s_World = AddWorld(s_Bundle, p_Mounter, p_Request.World?.Placements, p_Request.Superbundle, p_Reader, p_Writer,
            p_Request.World?.ReadyObjects);
        if (s_World != null)
            s_Report = s_Report with { Partitions = s_Report.Partitions + 1 };

        if (s_Mode != null)
        {
            var s_Name = p_Request.Superbundle + "_mode";
            var s_ModeBundle = BundleBuilder.Create(s_Name);
            foreach (var s_Partition in s_Mode.Partitions ?? [])
            {
                var s_Key = s_Partition.ToLowerInvariant();
                if (!s_Bundle.GetPartitions().TryGetValue(s_Key, out var s_Data))
                    throw new BuildException(BuildError.InvalidInput, $"There is no partition {s_Partition}.", Field: "world.mode.partitions");

                s_ModeBundle.WithPartition(s_Key, s_Data);
                s_Bundle.RemovePartition(s_Key);
            }

            AddBundles(s_Sb, s_ModeBundle, p_Mounter, s_ModeFiles, s_Name);
            if (AddWorld(s_ModeBundle, p_Mounter, s_Mode.Placements, s_Name, p_Reader, p_Writer, s_Mode.ReadyObjects) is { } s_ModeWorld)
            {
                s_World = (s_World ?? LevelWorldReport.Empty) with { Mode = s_ModeWorld };
                s_Report = s_Report with { Partitions = s_Report.Partitions + 1 };
            }

            s_Sb.WithBundle(s_ModeBundle.Build());
        }

        if (s_Rules != null)
            s_World = (s_World ?? LevelWorldReport.Empty) with { Rules = s_Rules };

        s_Sb.WithBundle(s_Bundle.Build());
        s_Report = s_Report with { World = s_World };

        if (p_Request.Images is { Length: > 0 })
        {
            AddMenuBundle(s_Sb, p_Mounter, p_Request.Images, p_Request.Superbundle);
            s_Report = s_Report with { Images = p_Request.Images.Length };
        }

        if (p_Request.Shaders is { Length: > 0 })
        {
            AddShaderBundle(s_Sb, p_Mounter, p_Request.Shaders, p_Request.Superbundle);
            s_Report = s_Report with { Shaders = p_Request.Shaders.Length };
        }

        if (s_Terrain == null && s_World?.Rules == null && s_Report.Partitions == 0 && s_Report.Bundles == 0 && s_Report.Images == 0 && s_Report.Shaders == 0)
            throw new BuildException(BuildError.InvalidInput, "There are no terrain edits, placed objects, shaders or partitions to build.", Field: "terrain");

        if (s_Terrain != null)
            s_Report = BuildTerrain(s_Sb, p_Mounter, p_Request.Superbundle, s_Terrain, s_Report);

        return s_Report with { Warnings = [..s_Report.Warnings, ..SuperbundleOutput.Write(s_Sb, p_Output, p_Request.Superbundle, p_Mounter)] };
    }

    /// <summary>The partition of the placed objects of one bundle, with the prefabs of the ready-made ones.</summary>
    static LevelWorldReport? AddWorld(BundleBuilder p_Bundle, IEngineMounter p_Mounter, List<LevelPlacement>? p_Placements, string p_Name,
        IPartitionConverter p_Reader, IPartitionGenerator p_Writer, IReadOnlyList<ReadyObject>? p_ReadyObjects)
    {
        List<LevelBlueprint>? s_Prefabs = null;
        if (p_ReadyObjects is { Count: > 0 })
        {
            s_Prefabs = AddPrefabs(p_Bundle, p_Mounter, p_ReadyObjects, p_Name, p_Reader, p_Writer);
            // The last prefab has all others in it.
            p_Placements = [..p_Placements ?? [], new LevelPlacement { Id = "ready", Blueprint = s_Prefabs[^1], Transform = [1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0] }];
        }

        if (p_Placements is not { Count: > 0 })
            return null;

        if (!EngineInterfaceRegistry.IsSupported<ILevelWorld>(p_Mounter.GetEngineType()))
            throw new BuildException(BuildError.Unsupported, $"Placing objects is not supported on {p_Mounter.GetEngineType()}.", Field: "world");

        var (s_World, s_Report) = EngineInterfaceRegistry.Create<ILevelWorld>(p_Mounter.GetEngineType())
            .Build(p_Name[(p_Name.LastIndexOf('/') + 1)..], p_Placements, p_Hash => Variation(p_Mounter, p_Reader, p_Hash));
        p_Bundle.WithPartition(s_World.Name.ToLowerInvariant(), new MemoryObject(p_Writer.ToBytes(s_World)));

        return s_Report with { Prefabs = s_Prefabs };
    }

    /// <summary>Makes prefabs of ready-made objects. The bundle gets them.</summary>
    static List<LevelBlueprint> AddPrefabs(BundleBuilder p_Bundle, IEngineMounter p_Mounter, IReadOnlyList<ReadyObject> p_Objects, string p_Name,
        IPartitionConverter p_Reader, IPartitionGenerator p_Writer)
    {
        DatabasePartitionBase Open(string p_Asset) => p_Mounter.TryGetPartition(p_Asset.ToLowerInvariant(), out var s_Partition)
            ? p_Reader.FromPartitionObject(p_Asset.ToLowerInvariant(), s_Partition.FirstVariant)
            : throw new BuildException(BuildError.InvalidInput, $"The game has no object '{p_Asset}'.", Field: "world.readyObjects");

        var s_Prefabs = new List<LevelBlueprint>();
        foreach (var s_Prefab in EngineInterfaceRegistry.Create<ILevelModes>(p_Mounter.GetEngineType()).Prefab(p_Name, p_Objects, Open))
        {
            p_Bundle.WithPartition(s_Prefab.Name.ToLowerInvariant(), new MemoryObject(p_Writer.ToBytes(s_Prefab)));
            s_Prefabs.Add(new LevelBlueprint
            {
                Partition = new Guid(s_Prefab.PartitionGuid.Id).ToString(),
                Instance = s_Prefab.PrimaryInstance.InstanceId.ToString(),
                Type = s_Prefab.PrimaryInstance.GetType().Name,
            });
        }

        return s_Prefabs;
    }

    /// <summary>The contents of finished superbundles, by their .sb files.</summary>
    internal static void AddBundles(SuperbundleBuilder p_Sb, BundleBuilder p_Bundle, IEngineMounter p_Mounter, IReadOnlyCollection<string> p_Files, string p_Superbundle)
    {
        if (p_Files.Count == 0)
            return;

        var s_Partitions = EngineInterfaceRegistry.Create<IAssetPartitions>(p_Mounter.GetEngineType());
        foreach (var s_Path in p_Files)
            s_Partitions.CopyBundles(p_Mounter, Path.ChangeExtension(s_Path, null), p_Bundle, p_Sb);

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

    /// <summary>
    /// The databases of edited surfaces. They need a bundle of their own that loads after the level, because the game takes a
    /// surface from the last bundle that has it.
    /// </summary>
    internal static void AddShaderBundle(SuperbundleBuilder p_Sb, IEngineMounter p_Mounter, byte[][] p_Shaders, string p_Superbundle)
    {
        var s_Databases = EngineInterfaceRegistry.Create<IShaderDatabaseBuilder>(p_Mounter.GetEngineType());
        var s_Name = p_Superbundle + "_shaders";
        var s_Bundle = BundleBuilder.Create(s_Name);

        foreach (var (s_Index, s_Data) in p_Shaders.Index())
        {
            try
            {
                s_Databases.GetShaderKeys(new MemoryObject(s_Data));
            }
            catch (Exception s_Error)
            {
                throw new BuildException(BuildError.InvalidInput, $"The edited shader {s_Index + 1} cannot be read: {s_Error.Message}", Field: "shaders");
            }

            s_Bundle.WithResource(new ResourceData($"{s_Name.ToLowerInvariant()}/{s_Index}/shaderdb", ResourceType.IShaderDatabase, s_Data, new byte[16]));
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
        var s_GameHeight = s_State.IsInCatalog ? s_Layers.Height.Copy() : null;
        var s_Warnings = new List<string>();

        // Heights, masks, colours and materials do not depend on each other, so each takes its strokes in project order
        // on its own.
        LevelTerrain.ApplyHeightStrokes(s_Layers.Height, p_Request);
        s_Warnings.AddRange(LevelTerrain.PaintMasks(p_Mounter, s_Layers, s_State.Visual, p_Request.Edits));
        LevelTerrain.PaintColors(s_Layers, p_Request.Edits);

        if (p_Request.Edits!.Strokes!.Any(p_S => p_S.Op == "material"))
        {
            if (s_Layers.Material is null)
                throw new BuildException(BuildError.Unsupported, $"{s_State.Name} has no physical material tree.", Field: "edits");

            LevelTerrain.ApplyMaterialStrokes(s_Layers.Material, p_Request.Edits);
        }

        var s_GameChunks = LevelTerrain.ChunkReader(p_Mounter);
        var (s_Tree, s_Chunks) = s_GameHeight != null
            ? s_Writer.EncodeEdited(s_Layers, s_State.Name, s_State.Tree, s_GameHeight, s_GameChunks)
            : s_Writer.Encode(s_Layers, s_State.Name);

        // Read back through the chunks just made: a tree or chunk that does not parse fails here.
        var s_Made = s_Chunks.ToDictionary(p_C => p_C.Id, p_C => p_C.Data);
        var s_Surface = LevelTerrain.ReadSurface(p_Mounter, new TerrainState { Name = s_State.Name, Tree = s_Tree }, p_Id => s_Made.GetValueOrDefault(p_Id)?.ToArray() ?? s_GameChunks(p_Id));
        s_Warnings.AddRange(s_Surface.Warnings);

        var s_TerrainBundle = p_Superbundle + "_terrain";
        var s_Bundle = BundleBuilder.Create(s_TerrainBundle);
        s_Bundle.WithResource(s_State.Name, new MemoryResource(s_State.Name, s_Tree, ResourceType.TerrainStreamingTree, null));
        foreach (var s_Chunk in s_Chunks)
        {
            var s_Data = new MemoryChunk(s_Chunk.Data, null, (int)Frostbite.Utils.HashQuick(s_State.Name));
            p_Sb.WithChunk(s_Chunk.Id, s_Data);

            // A client keeps the tiles of a loaded bundle at any distance. It loads the others when the player is near.
            if (s_Chunk.Replaced.Any(p_Id => p_Mounter.TryGetChunk(p_Id, out var s_Replaced) && s_Replaced.Variants.Any(p_V => p_V.GetContainedBundle() != null)))
                s_Bundle.WithChunk(s_Chunk.Id, s_Data);
        }

        p_Sb.WithBundle(s_Bundle.Build());

        return p_Report with
        {
            StreamingTree = s_State.Name,
            TerrainBundle = s_TerrainBundle,
            HeightTiles = s_Surface.Tiles.Count,
            Spacing = s_Layers.Height.Spacing,
            Chunks = s_Chunks.Count,
            Bytes = s_Tree.Length + s_Chunks.Sum(p_C => p_C.Data.Length),
            Warnings = s_Warnings.ToArray(),
        };
    }
}
