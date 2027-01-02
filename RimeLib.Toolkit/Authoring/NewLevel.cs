using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Terrain.Resources;
using RimeLib.Toolkit.Building;

namespace RimeLib.Toolkit.Authoring;

/// <summary>A new level: flat ground, and the partitions of the level and of all that it has.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class NewLevelRequest : LevelContent
{
    /// <summary>
    /// The level's name, which is also the name of its folder. Its LevelData is in the partition <c>levels/NAME/NAME</c> of the file
    /// of partitions, and refers to the terrain <c>Levels/NAME/Terrain/NAME</c>.
    /// </summary>
    public string? Level { get; set; }

    public LevelTemplate? Template { get; set; }

    /// <summary>Metres of the playable area along x. The level's origin is in its middle.</summary>
    public int Width { get; set; }

    /// <summary>Metres of the playable area along z.</summary>
    public int Length { get; set; }

    /// <summary>The partitions of the game that the scripts of the level need, with all that they refer to.</summary>
    public List<Guid>? Assets { get; set; }

    /// <summary>The names of the TextureAssets in the file of partitions that get a small black picture.</summary>
    public string[]? BlackTextures { get; set; }
}

/// <summary>The level of the game that gives a new one its ground and what every level has.</summary>
/// <param name="Level">Its partition and bundle, without the platform.</param>
/// <param name="Terrain">Its terrain.</param>
/// <param name="Partitions">The partitions the engine asks a level for by their names, so nothing in it refers to them.</param>
/// <param name="Superbundles">The superbundles that the game loads with every level. What they have does not go into the new one.</param>
/// <param name="Prefixes">The prefixes of the partitions that the game leaves to the bundle of each level, such as those of weapons.</param>
/// <param name="Bundles">The ends of the names of its bundles that every level has: settings, screens and music.</param>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record LevelTemplate(string Level, string Terrain, string[] Partitions, string[] Superbundles, string[] Prefixes, string[] Bundles);

/// <summary>A bundle of a new level beside its own.</summary>
/// <param name="Root">The partition with the name of the bundle, without the platform. It gets the registry.</param>
/// <param name="Others">The other partitions that the request puts into it.</param>
public sealed record LevelSubBundle(string Name, string Root, IReadOnlyList<string> Others);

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

    public int Width { get; init; }
    public int Length { get; init; }
    public NewLevelTerrain? Terrain { get; init; }
    public string[] Warnings { get; init; } = [];
    public double Seconds { get; init; }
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
    /// terrain, and the bundles that the request names. The game's content they need is not in it. The terrain's streamed chunks and
    /// the bundles <c>Win32/Chunks/NAME_menu</c> with the pictures and <c>Win32/Chunks/NAME_shaders</c> with the edited shaders go
    /// into <c>Win32/Chunks/NAME</c> under the output folder.
    /// </summary>
    /// <returns><c>Added</c> names the partitions of the project in the level's bundle.</returns>
    public static (NewLevelReport Report, IReadOnlyList<LevelSubBundle> SubBundles, IReadOnlyList<string> Added) WriteParts(IEngineMounter p_Mounter,
        NewLevelRequest p_Request, IPartitionConverter p_Reader, IPartitionGenerator p_Writer, string p_Folder, string p_Output, TextWriter p_Log)
    {
        var s_Engine = p_Mounter.GetEngineType();
        if (!EngineInterfaceRegistry.IsSupported<ITemplateVisualTerrain>(s_Engine))
            throw new BuildException(BuildError.Unsupported, $"New levels are not supported on {s_Engine}.");
        if (p_Request.Level is not { } s_Short || !LevelName.IsMatch(s_Short))
            throw new BuildException(BuildError.InvalidInput, "A level's name has 3 to 32 letters, digits and '_', and starts with a letter.", Field: "level");
        if (p_Request.Template is not { Level: not null, Terrain: not null, Partitions: not null, Superbundles: not null, Prefixes: not null, Bundles: not null } s_Template)
            throw new BuildException(BuildError.InvalidInput, "Give the template: the level, terrain, partitions, superbundles, prefixes and bundles.", Field: "template");
        CheckSize(p_Request.Width, "width");
        CheckSize(p_Request.Length, "length");

        var s_Name = $"Levels/{s_Short}/{s_Short}";
        if (p_Mounter.TryGetPartition(s_Name.ToLowerInvariant(), out _))
            throw new BuildException(BuildError.InvalidInput, $"The game has a level '{s_Short}'.", Field: "level");

        var s_TerrainSize = TerrainSize(p_Request.Width, p_Request.Length);
        var s_Spacing = s_TerrainSize > 8192 ? 2 : 1;
        var s_Superbundle = "Win32/" + s_Name;
        var s_Main = BundleBuilder.Create(s_Superbundle);
        var s_Sb = SuperbundleBuilder.Create(s_Engine, s_Superbundle);
        var s_ChunkSuperbundle = $"Win32/Chunks/{s_Short}";
        var s_ChunkSb = SuperbundleBuilder.Create(s_Engine, s_ChunkSuperbundle);

        if (!string.IsNullOrWhiteSpace(p_Request.Partitions))
            LevelBundle.AddJsonPartitions(s_Main, p_Request.Partitions, p_Reader, p_Writer);

        if (!s_Main.GetPartitions().ContainsKey(s_Name.ToLowerInvariant()))
            throw new BuildException(BuildError.InvalidInput, $"The partitions have no level '{s_Name}'.", Field: "partitions");

        var s_SubBundles = new List<LevelSubBundle>();
        foreach (var s_Builder in LevelBundle.AddContent(s_Main, s_ChunkSb, p_Mounter, p_Request, s_Superbundle))
        {
            var s_Bundle = s_Builder.Build();
            var s_Root = s_Bundle.BundleName[(s_Bundle.BundleName.IndexOf('/') + 1)..].ToLowerInvariant();
            if (!s_Bundle.Partitions.ContainsKey(s_Root))
                throw new BuildException(BuildError.InvalidInput, $"The bundle {s_Bundle.BundleName} has no partition {s_Root}.", Field: "subBundles");

            s_SubBundles.Add(new LevelSubBundle(s_Bundle.BundleName, s_Root, s_Bundle.Partitions.Keys.Where(p_Partition => p_Partition != s_Root).ToList()));
            s_Sb.WithBundle(s_Bundle);
        }

        var s_Added = s_Main.GetPartitions().Keys.ToList();
        LevelBundle.AddBorders(s_Main, s_ChunkSb, p_Mounter, p_Request.Borders);
        AddBlackTextures(s_Main, s_Engine, p_Request.BlackTextures ?? []);

        var s_Terrain = $"Levels/{s_Short}/Terrain/{s_Short}";
        AddTerrain(s_Main, s_ChunkSb, p_Mounter, s_Template.Terrain, s_Terrain, s_TerrainSize, s_Spacing, p_Request, p_Log);
        if (p_Request.Images is { Length: > 0 })
            LevelBundle.AddMenuBundle(s_ChunkSb, p_Mounter, p_Request.Images, s_ChunkSuperbundle);
        if (p_Request.Shaders is { Length: > 0 })
            LevelBundle.AddShaderBundle(s_ChunkSb, p_Mounter, p_Request.Shaders, s_ChunkSuperbundle);

        var s_Warnings = SuperbundleOutput.Write(s_ChunkSb, p_Output, s_ChunkSuperbundle, p_Mounter).ToList();
        s_Sb.WithBundle(s_Main.Build());
        s_Warnings.AddRange(SuperbundleOutput.Write(s_Sb, p_Folder, s_Superbundle, p_Mounter));

        return (new NewLevelReport
        {
            Level = s_Name,
            Superbundle = s_Superbundle,
            Superbundles = [s_Superbundle, s_ChunkSuperbundle],
            Files = [s_Superbundle + ".toc", s_Superbundle + ".sb", s_ChunkSuperbundle + ".toc", s_ChunkSuperbundle + ".sb"],
            Width = p_Request.Width,
            Length = p_Request.Length,
            Terrain = new NewLevelTerrain(s_Terrain.ToLowerInvariant() + ".streamingtree", s_Terrain.ToLowerInvariant() + ".visual", s_TerrainSize, s_Spacing, c_Ground, 0, c_HeightMax),
            Warnings = s_Warnings.ToArray(),
        }, s_SubBundles, s_Added);
    }

    /// <summary>The texels for pictures that something else replaces while the level runs.</summary>
    static void AddBlackTextures(BundleBuilder p_Bundle, EngineType p_Engine, string[] p_Names)
    {
        const int c_Size = 4;
        var s_Partitions = EngineInterfaceRegistry.Create<IAssetPartitions>(p_Engine);

        foreach (var s_Name in p_Names)
        {
            if (!p_Bundle.GetPartitions().ContainsKey(s_Name.ToLowerInvariant()))
                throw new BuildException(BuildError.InvalidInput, $"There is no partition {s_Name}.", Field: "blackTextures");

            var s_Texture = s_Partitions.GreyTexture(AssetIds.For(s_Name, "texture"), s_Name, c_Size, c_Size, new byte[c_Size * c_Size]);
            p_Bundle.WithResource(s_Texture.Resource).WithChunk(s_Texture.Chunk);
        }
    }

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
    /// bundles.
    /// </remarks>
    static void AddTerrain(BundleBuilder p_Bundle, SuperbundleBuilder p_Chunks, IEngineMounter p_Mounter, string p_Template, string p_Terrain, int p_Size, int p_Spacing, NewLevelRequest p_Request,
        TextWriter p_Log)
    {
        var s_TemplateLayers = LevelTerrain.Decode(p_Mounter, LevelTerrain.Load(p_Mounter, new TerrainRequest { StreamingTree = p_Template + ".streamingtree" }), p_WithHeights: false);
        var s_TemplateSize = s_TemplateLayers.Masks!.Coverage[2] - s_TemplateLayers.Masks.Coverage[0];
        var s_PaintMaterials = p_Request.Terrain?.Edits?.Strokes?.Any(p_S => p_S.Op == "material") == true;
        var s_Layers = FlatTerrain.Create(s_TemplateLayers, p_Size, p_Spacing, c_Ground, c_HeightMax, s_PaintMaterials);
        s_Layers.DetailArea = [-p_Request.Width / 2.0, -p_Request.Length / 2.0, p_Request.Width / 2.0, p_Request.Length / 2.0];

        if (!p_Mounter.TryGetResource(p_Template + ".visual", out var s_Visual))
            throw new BuildException(BuildError.Unsupported, $"The game has no terrain '{p_Template}'.");

        var s_TreeName = p_Terrain.ToLowerInvariant() + ".streamingtree";
        if (p_Request.Terrain != null)
        {
            LevelTerrain.ApplyHeightStrokes(s_Layers.Height, p_Request.Terrain);
            foreach (var s_Warning in LevelTerrain.PaintMasks(p_Mounter, s_Layers, p_Template + ".visual", p_Request.Terrain.Edits))
                p_Log.WriteLine(s_Warning);

            LevelTerrain.PaintColors(s_Layers, p_Request.Terrain.Edits);
            LevelTerrain.ApplyMaterialStrokes(s_Layers.Material!, p_Request.Terrain.Edits);
        }

        var (s_Tree, s_Chunks) = LevelTerrain.Writer(p_Mounter).Encode(s_Layers, s_TreeName);
        var s_TreeResource = new MemoryResource(s_TreeName, s_Tree, ResourceType.TerrainStreamingTree, null);
        foreach (var s_Chunk in s_Chunks)
            p_Chunks.WithChunk(s_Chunk.Id, new MemoryChunk(s_Chunk.Data, null, (int)Frostbite.Utils.HashQuick(s_TreeName)));

        var s_Visuals = EngineInterfaceRegistry.Create<ITemplateVisualTerrain>(p_Mounter.GetEngineType());
        var s_Made = s_Visuals.Build(new TemplateVisualTerrainRequest
        {
            Terrain = p_Terrain,
            TemplateGame = p_Mounter,
            Template = s_Visual.FirstVariant,
            TemplateName = p_Template,
            LevelOffset = (int)System.Math.Round(System.Math.Log2(p_Size / s_TemplateSize)),
            TerrainSize = p_Size,
            EveryNearDraw = true,
        }, p_Log) ?? throw new BuildException(BuildError.Unsupported, $"The visuals of the terrain '{p_Template}' cannot be used.");

        p_Bundle.WithResource(s_TreeName, s_TreeResource);
        foreach (var s_Resource in s_Made.Append(s_Visuals.Terrain(p_Terrain)))
            p_Bundle.WithResource(s_Resource.Name, new MemoryResource(s_Resource.Name, s_Resource.Data, s_Resource.Type, s_Resource.Meta));
    }
}
