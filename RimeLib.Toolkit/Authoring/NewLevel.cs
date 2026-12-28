using System.Numerics;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Terrain.Resources;
using RimeLib.Toolkit.Building;

namespace RimeLib.Toolkit.Authoring;

/// <summary>A new level: flat ground, light, game modes and what the project puts in it.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class NewLevelRequest : LevelContent
{
    /// <summary>The project's guid. The identifiers of the level's objects derive from it, not from the name, size or modes.</summary>
    public Guid Id { get; set; }

    /// <summary>The level's name, which is also the name of its folder.</summary>
    public string? Level { get; set; }

    /// <summary>The name players see. The level's name when absent.</summary>
    public string? Title { get; set; }

    /// <summary>Metres of the playable area along x. The level's origin is in its middle.</summary>
    public int Width { get; set; }

    /// <summary>Metres of the playable area along z.</summary>
    public int Length { get; set; }

    /// <summary>Whether the level also has the animations of the campaign, co-op, faces and voices, which take 320 MB.</summary>
    public bool AllAnimations { get; set; }

    /// <summary>The game modes by the names the map list takes.</summary>
    public List<string>? Modes { get; set; }

    /// <summary>
    /// By mode, where its flags, bases and spawns are. Such a mode has all its objects in the world part itself, as the game's
    /// own levels do, so it also plays on the unchanged game. Without one, the positions come from the size of the map.
    /// </summary>
    public Dictionary<string, LevelModeSetup>? Setups { get; set; }

    /// <summary>The partitions of the game that the scripts of the level need, with all that they refer to.</summary>
    public List<Guid>? Assets { get; set; }

    /// <summary>The level of another game that this one is made from: its ground, models and the places of its game mode.</summary>
    [JsonIgnore]
    public ImportedLevel? Import { get; set; }
}

public sealed record NewLevelMode(string Mode, string Bundle, string Partition);

/// <param name="Size">Metres of a side of the ground, which goes on behind the playable area.</param>
/// <param name="Spacing">Metres between two samples of the heights.</param>
public sealed record NewLevelTerrain(string StreamingTree, string Visual, int Size, int Spacing, float Ground, float MinHeight, float MaxHeight);

public sealed record NewLevelReport
{
    public string? Level { get; init; }

    /// <summary>The superbundle with the level's bundles, and all the superbundles a server and a client must mount.</summary>
    public string? Superbundle { get; init; }
    public string[] Superbundles { get; init; } = [];

    /// <summary>The written files, relative to the output directory.</summary>
    public string[] Files { get; init; } = [];

    public static string[] FilesOf(IEnumerable<string> p_Superbundles) => p_Superbundles.SelectMany(p_S => new[] { p_S + ".toc", p_S + ".sb" }).ToArray();

    public int Width { get; init; }
    public int Length { get; init; }
    public NewLevelMode[] Modes { get; init; } = [];
    public NewLevelTerrain? Terrain { get; init; }
    public string? Environment { get; init; }
    public LevelWorldReport? World { get; init; }
    public string[] Warnings { get; init; } = [];
    public double Seconds { get; init; }
}

/// <summary>The engine's level of the game that new levels take their settings and ground from.</summary>
/// <param name="Level">Its partition and bundle, without the platform.</param>
/// <param name="Terrain">Its terrain.</param>
/// <param name="Named">The partitions the engine asks a level for by their names, so nothing in it refers to them.</param>
/// <param name="Superbundles">The superbundles that the game loads with every level.</param>
/// <param name="Weapons">The prefixes of the weapon partitions that the game leaves to the bundle of each level.</param>
/// <param name="Unused">The prefixes of what no level of several players needs. The list of all animations names it.</param>
/// <param name="Bundles">The ends of the names of its bundles that every level has: settings, screens and music.</param>
public sealed record NewLevelTemplate(string Level, string Terrain, IReadOnlyList<string> Named, IReadOnlyList<string> Superbundles, IReadOnlyList<string> Weapons, IReadOnlyList<string> Unused, IReadOnlyList<string> Bundles);

/// <summary>What the partitions of a new level are made from.</summary>
/// <param name="Name">The level, e.g. Levels/MyMap/MyMap.</param>
/// <param name="Modes">The sub-world bundle of each game mode with the name of the mode.</param>
/// <param name="TerrainSize">Metres of a side of the ground.</param>
/// <param name="MinimapSize">
/// Metres of a side of the square that the minimap shows, with some ground around the playable area: the game repeats the
/// last texels outside of the square. The level's origin is in its middle.
/// </param>
/// <param name="Minimap">Empty pictures of the minimap in the level's bundle. None for an imported level, which draws its own.</param>
/// <param name="World">The parts with the objects that the project places.</param>
/// <param name="Open">Reads a partition of the game.</param>
/// <param name="HasLight">Whether the level is given its light from elsewhere, so that what its environment is made from only fills in the rest.</param>
public sealed record NewLevelParts(string Id, string Name, string Title, IReadOnlyList<NewLevelMode> Modes,
    int TerrainSize, int MinimapSize, MinimapAssets? Minimap, DatabasePartitionBase? World, Func<string, DatabasePartitionBase> Open, bool HasLight)
{
    public string Folder => Name[..Name.LastIndexOf('/')];
    public string Terrain => $"{Folder}/Terrain/{Name[(Name.LastIndexOf('/') + 1)..]}";
    public string Environment => $"{Folder}/Lighting/VE_{Name[(Name.LastIndexOf('/') + 1)..]}";
}

public interface INewLevel : IEngineInterface
{
    NewLevelTemplate Template { get; }

    /// <summary>The level, the world part with its ground, the terrain's assets and the light.</summary>
    IReadOnlyList<DatabasePartitionBase> Partitions(NewLevelParts p_Parts);

    /// <summary>The resource that names the parts of the terrain.</summary>
    GeneratedResource Terrain(string p_Terrain);
}

/// <summary>Makes what is a new level's own, in a superbundle a mounted game can read as one of its levels.</summary>
public static partial class NewLevel
{
    private const float c_Ground = 64;
    private const float c_HeightMax = 1024;
    private const int c_SizeMin = 64;
    private const int c_SizeMax = 32768;

    /// <summary>The ground behind each side of the playable area.</summary>
    private const int c_Margin = 64;

    /// <summary>The smallest terrain of the game.</summary>
    private const int c_TerrainSizeMin = 1024;

    [GeneratedRegex("^[A-Za-z][A-Za-z0-9_]{2,31}$")]
    private static partial Regex LevelName { get; }

    /// <summary>
    /// Writes the superbundle <c>Win32/Levels/NAME/NAME</c> under the folder: the level's bundle with its own partitions and
    /// terrain, and a bundle of each game mode. The game's content they need is not in it. The terrain's streamed chunks and
    /// the bundle <c>Win32/Chunks/NAME_menu</c> with the pictures go into <c>Win32/Chunks/NAME</c> under the output folder, or under the same one without it.
    /// </summary>
    /// <returns><c>Added</c> names the partitions of the project, which nothing in the level refers to.</returns>
    public static (NewLevelReport Report, IReadOnlyDictionary<string, IReadOnlyList<string>> Prefabs, LevelGround Ground, SuperbundleBuilder Chunks, IReadOnlyList<string> Added) WriteParts(IEngineMounter p_Mounter,
        NewLevelRequest p_Request, IPartitionConverter p_Reader, IPartitionGenerator p_Writer, string p_Folder, string? p_Output, TextWriter p_Log, WorkProgress p_Progress)
    {
        var s_Engine = p_Mounter.GetEngineType();
        if (!EngineInterfaceRegistry.IsSupported<INewLevel>(s_Engine))
            throw new BuildException(BuildError.Unsupported, $"New levels are not supported on {s_Engine}.");
        if (p_Request.Id == Guid.Empty)
            throw new BuildException(BuildError.InvalidInput, "Give the project's identifier.", Field: "id");
        if (p_Request.Level is not { } s_Short || !LevelName.IsMatch(s_Short))
            throw new BuildException(BuildError.InvalidInput, "A level's name has 3 to 32 letters, digits and '_', and starts with a letter.", Field: "level");
        CheckSize(p_Request.Width, "width");
        CheckSize(p_Request.Length, "length");

        var s_Name = $"Levels/{s_Short}/{s_Short}";
        if (p_Mounter.TryGetPartition(s_Name.ToLowerInvariant(), out _))
            throw new BuildException(BuildError.InvalidInput, $"The game has a level '{s_Short}'.", Field: "level");

        DatabasePartitionBase Open(string p_Name) => p_Mounter.TryGetPartition(p_Name.ToLowerInvariant(), out var s_Partition)
            ? p_Reader.FromPartitionObject(p_Name.ToLowerInvariant(), s_Partition.FirstVariant)
            : throw new BuildException(BuildError.Unsupported, $"The game has no partition '{p_Name}'.");

        var s_Id = p_Request.Id.ToString();
        var s_TerrainSize = System.Math.Max(TerrainSize(p_Request.Width, p_Request.Length), p_Request.Import?.Ground.Reach ?? 0);
        var s_Spacing = s_TerrainSize > 8192 ? 2 : 1;
        var s_Modes = (p_Request.Modes ?? []).Select(p_Mode =>
        {
            var s_Bundle = $"Levels/{s_Short}/{p_Mode.TrimEnd('0')}";
            return new NewLevelMode(p_Mode, s_Bundle, s_Bundle.ToLowerInvariant());
        }).ToArray();
        if (p_Request.Setups?.Keys.Except(s_Modes.Select(p_Mode => p_Mode.Mode)).FirstOrDefault() is { } s_Unused)
            throw new BuildException(BuildError.InvalidInput, $"There is a setup for '{s_Unused}', which is not in the modes.", Field: "setups");

        var s_New = EngineInterfaceRegistry.Create<INewLevel>(s_Engine);
        var s_Main = BundleBuilder.Create("Win32/" + s_Name);
        var s_Placements = p_Request.World?.Placements ?? [];
        var s_Import = p_Request.Import == null ? null : EngineInterfaceRegistry.Create<ILevelImport>(s_Engine);
        if (s_Import != null)
            s_Placements = [..s_Import.Write(p_Mounter, p_Request.Import!, "Levels/" + s_Short, s_Main, p_Log, p_Progress.Part(0, 0.7)), ..s_Placements];

        var (s_World, s_Objects) = s_Placements.Count > 0
            ? EngineInterfaceRegistry.Create<ILevelWorld>(s_Engine).Build("Levels/" + s_Short, s_Placements, p_Hash => LevelBundle.Variation(p_Mounter, p_Reader, p_Hash))
            : default;
        var s_Superbundle = "Win32/" + s_Name;
        // An imported level draws a picture of its own.
        var s_Minimap = p_Request.Import != null ? null : MinimapPictures.AddEmpty(s_Main, s_Engine, AssetIds.For(s_Id, "minimap"), $"Levels/{s_Short}/Minimap");
        var s_Parts = new NewLevelParts(s_Id, s_Name, p_Request.Title ?? s_Short, s_Modes, s_TerrainSize,
            System.Math.Max(p_Request.Width, p_Request.Length) + 2 * c_Margin, s_Minimap, s_World, Open, p_Request.Import?.Environment != null);
        var s_Warnings = new List<string>();
        var s_Sb = SuperbundleBuilder.Create(s_Engine, s_Superbundle);

        foreach (var s_Partition in s_New.Partitions(s_Parts))
        {
            if (s_Parts.HasLight && s_Partition.Name.Equals(s_Parts.Environment, StringComparison.OrdinalIgnoreCase))
                s_Import!.Light(p_Request.Import!.Environment!, s_Partition, "Levels/" + s_Short + "/Lighting", s_Main, p_Log);
            if (s_Partition.Name.Equals(s_Name, StringComparison.OrdinalIgnoreCase))
                s_Import?.Map(p_Request.Import!, s_Partition, "Levels/" + s_Short + "/UI", s_Main);
            Add(s_Main, s_Partition);
        }

        if (s_World != null)
            Add(s_Main, s_World);

        var s_ChunkSuperbundle = $"Win32/Chunks/{s_Short}";
        var s_ChunkSb = SuperbundleBuilder.Create(s_Engine, s_ChunkSuperbundle);
        var s_Own = s_Main.GetPartitions().Keys.ToHashSet();
        if (!string.IsNullOrWhiteSpace(p_Request.Partitions))
            LevelBundle.AddJsonPartitions(s_Main, p_Request.Partitions, p_Reader, p_Writer);
        if (p_Request.Bundles is { Length: > 0 })
            LevelBundle.AddBundles(s_ChunkSb, s_Main, p_Mounter, p_Request.Bundles, s_Superbundle);
        var s_Added = s_Main.GetPartitions().Keys.Except(s_Own).ToList();

        p_Progress.Report(0.7, "Building the ground");
        var s_Ground = s_Import?.Ground(p_Mounter, p_Request.Import!, s_Parts.Folder + "/Terrain", s_Main, p_Log) ?? LevelGround.None;
        p_Progress.Report(0.8, "Building the terrain");
        AddTerrain(s_Main, s_ChunkSb, p_Mounter, s_New, s_Parts, s_Spacing, p_Request, s_Ground, p_Log);
        if (p_Request.Images is { Length: > 0 })
            LevelBundle.AddMenuBundle(s_ChunkSb, p_Mounter, p_Request.Images, s_ChunkSuperbundle);

        // Shows the area of the modes that have no setup.
        AssetReference? s_Border = null;
        if (p_Request.Import == null)
        {
            var s_Picture = BorderPicture.Create(EngineInterfaceRegistry.Create<IAssetPartitions>(s_Engine), new BorderRequest(
                AssetIds.For(s_Id, "border"), s_Parts.Folder + "/Border", LevelModeSetup.Border(p_Request.Width, p_Request.Length), [0, 0], s_Parts.MinimapSize));
            BorderPicture.Add(s_Main, s_ChunkSb, s_Picture);
            s_Border = s_Picture.Area;
        }

        var s_Chunks = p_Output == null ? SplitOutput.WriteTogether(s_ChunkSb, p_Folder, s_ChunkSuperbundle, long.MaxValue) : SplitOutput.WriteTogether(s_ChunkSb, p_Output, s_ChunkSuperbundle);
        s_Warnings.AddRange(s_Chunks.Warnings);
        s_Sb.WithBundle(s_Main.Build());

        var s_Prefabs = new Dictionary<string, IReadOnlyList<string>>();
        var s_LevelModes = EngineInterfaceRegistry.Create<ILevelModes>(s_Engine);
        foreach (var s_Mode in s_Modes)
        {
            var s_Setup = p_Request.Setups?.GetValueOrDefault(s_Mode.Mode);
            var s_Middle = p_Request.Import != null ? Middle(p_Request.Import) : s_Setup == null ? c_Ground : Middle(s_Setup);
            var s_Built = s_LevelModes.Build(s_Id, s_Mode.Bundle, s_Mode.Mode, p_Request.Width, p_Request.Length, s_Middle, s_Border, Open, p_Request.Import?.Setup ?? s_Setup);
            var s_Bundle = BundleBuilder.Create("Win32/" + s_Mode.Bundle);
            foreach (var s_Partition in s_Built.Own.Concat([s_Built.World, s_Built.Objects]))
                Add(s_Bundle, s_Partition);
            s_Sb.WithBundle(s_Bundle.Build());
            s_Prefabs[s_Mode.Bundle] = s_Built.Prefabs;
        }

        s_Warnings.AddRange(SuperbundleOutput.Write(s_Sb, p_Folder, s_Superbundle));

        var s_Terrain = s_Parts.Terrain.ToLowerInvariant();
        return (new NewLevelReport
        {
            Level = s_Name,
            Superbundle = s_Superbundle,
            Superbundles = [s_Superbundle, ..s_Chunks.Superbundles],
            Files = NewLevelReport.FilesOf([s_Superbundle, ..s_Chunks.Superbundles]),
            Width = p_Request.Width,
            Length = p_Request.Length,
            Modes = s_Modes,
            Terrain = new NewLevelTerrain(s_Terrain + ".streamingtree", s_Terrain + ".visual", s_TerrainSize, s_Spacing, c_Ground, 0, c_HeightMax),
            Environment = s_Parts.Environment.ToLowerInvariant(),
            World = s_Objects,
            Warnings = s_Warnings.ToArray(),
        }, s_Prefabs, s_Ground, s_ChunkSb, s_Added);

        void Add(BundleBuilder p_Bundle, DatabasePartitionBase p_Partition) =>
            p_Bundle.WithPartition(p_Partition.Name.ToLowerInvariant(), new MemoryObject(p_Writer.ToBytes(p_Partition)));
    }

    /// <summary>The mean height of what a mode places, for the corners of its area.</summary>
    static double Middle(ImportedLevel p_Level) =>
        p_Level.Setup.Flags.Select(p_Flag => p_Flag.At).Concat(p_Level.Setup.Zones.SelectMany(p_Zone => p_Zone.Spawns)).Concat(p_Level.Setup.Stages.SelectMany(p_Stage => p_Stage.Stations))
            .Select(p_At => p_Level.Ground.Height(p_At[0], p_At[1])).DefaultIfEmpty(p_Level.Ground.Height(0, 0)).Average();

    /// <summary>The mean height of the flags that have one.</summary>
    static double Middle(LevelModeSetup p_Setup) =>
        p_Setup.Flags.Where(p_Flag => p_Flag.At.Length > 3).Select(p_Flag => p_Flag.At[3]).DefaultIfEmpty(c_Ground).Average();

    static void CheckSize(int p_Size, string p_Field)
    {
        if (p_Size is < c_SizeMin or > c_SizeMax)
            throw new BuildException(BuildError.InvalidInput, $"The {p_Field} is from {c_SizeMin} to {c_SizeMax} meters.", Field: p_Field);
    }

    static int TerrainSize(int p_Width, int p_Length)
    {
        var s_Size = c_TerrainSizeMin;
        while (s_Size < System.Math.Max(p_Width, p_Length) + 2 * c_Margin)
            s_Size *= 2;
        return s_Size;
    }

    /// <remarks>
    /// The engine looks for the chunks that it streams while the level runs in the lists of the superbundles, not in the
    /// bundles. The list of a CAS superbundle can only name chunks of the game, so these need a superbundle that is not CAS.
    /// </remarks>
    static void AddTerrain(BundleBuilder p_Bundle, SuperbundleBuilder p_Chunks, IEngineMounter p_Mounter, INewLevel p_New, NewLevelParts p_Parts, int p_Spacing, NewLevelRequest p_Request,
        LevelGround p_Ground, TextWriter p_Log)
    {
        var s_Template = p_New.Template.Terrain;
        var s_TemplateLayers = LevelTerrain.Decode(p_Mounter, LevelTerrain.Load(p_Mounter, new TerrainRequest { StreamingTree = s_Template + ".streamingtree" }), p_WithHeights: false);
        var s_TemplateSize = s_TemplateLayers.Masks!.Coverage[2] - s_TemplateLayers.Masks.Coverage[0];
        var s_PaintMaterials = p_Request.Terrain?.Edits?.Strokes?.Any(p_S => p_S.Op == "material") == true;
        var s_Layers = FlatTerrain.Create(s_TemplateLayers, p_Parts.TerrainSize, p_Spacing, c_Ground, c_HeightMax, s_PaintMaterials);
        s_Layers.DetailArea = [-p_Request.Width / 2.0, -p_Request.Length / 2.0, p_Request.Width / 2.0, p_Request.Length / 2.0];

        if (p_Request.Import is { } s_Import)
            LevelTerrain.SetHeights(s_Layers.Height, s_Import.Ground.Height);
        if (p_Ground.Color != null && s_TemplateLayers.Color is { } s_Color)
            s_Layers.Color = LevelTerrain.Writer(p_Mounter).PaintColor(s_Color, s_Layers.Masks!.Coverage, p_Ground.Area, p_Ground.ColorSpacing, p_Ground.Color);

        if (!p_Mounter.TryGetResource(s_Template + ".visual", out var s_Visual))
            throw new BuildException(BuildError.Unsupported, $"The game has no terrain '{s_Template}'.");

        var s_TreeName = p_Parts.Terrain.ToLowerInvariant() + ".streamingtree";
        LevelTerrain.CoverGround(p_Mounter, s_Layers, s_Template + ".visual", p_Ground.Masks);
        if (p_Request.Terrain != null)
        {
            LevelTerrain.ApplyHeightStrokes(s_Layers.Height, p_Request.Terrain);
            foreach (var s_Warning in LevelTerrain.PaintMasks(p_Mounter, s_Layers, s_Template + ".visual", p_Request.Terrain.Edits))
                p_Log.WriteLine(s_Warning);

            LevelTerrain.PaintColors(s_Layers, p_Request.Terrain.Edits);
            LevelTerrain.ApplyMaterialStrokes(s_Layers.Material!, p_Request.Terrain.Edits);
        }

        var (s_Tree, s_Chunks) = LevelTerrain.Writer(p_Mounter).Encode(s_Layers, s_TreeName);
        var s_TreeResource = new MemoryResource(s_TreeName, s_Tree, ResourceType.TerrainStreamingTree, null);
        foreach (var s_Chunk in s_Chunks)
            p_Chunks.WithChunk(s_Chunk.Id, new MemoryChunk(s_Chunk.Data, null, (int)Frostbite.Utils.HashQuick(s_TreeName)));

        var s_Made = EngineInterfaceRegistry.Create<ITemplateVisualTerrain>(p_Mounter.GetEngineType()).Build(new TemplateVisualTerrainRequest
        {
            Terrain = p_Parts.Terrain,
            TemplateGame = p_Mounter,
            Template = s_Visual.FirstVariant,
            TemplateName = s_Template,
            LevelOffset = (int)System.Math.Round(System.Math.Log2(p_Parts.TerrainSize / s_TemplateSize)),
            Decals = p_Ground.Decals,
            Height = p_Request.Import?.Ground.Height,
            OpenWater = p_Ground.Water,
            Growth = p_Ground.Growth,
            EveryNearDraw = true,
        }, p_Log) ?? throw new BuildException(BuildError.Unsupported, $"The visuals of the terrain '{s_Template}' cannot be used.");

        p_Bundle.WithResource(s_TreeName, s_TreeResource);
        foreach (var s_Resource in s_Made.Append(p_New.Terrain(p_Parts.Terrain)))
            p_Bundle.WithResource(s_Resource.Name, new MemoryResource(s_Resource.Name, s_Resource.Data, s_Resource.Type, s_Resource.Meta));
    }
}
