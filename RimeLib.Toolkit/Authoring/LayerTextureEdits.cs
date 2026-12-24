using System.Globalization;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Shader.Authoring;
using RimeLib.Shader.Generation;
using RimeLib.Shader.Inspection;
using RimeLib.Terrain.Resources;

namespace RimeLib.Toolkit.Authoring;

/// <summary>The edits that a surface of the level has in the editor.</summary>
public sealed record EditedSurface(string SurfaceKey, IReadOnlyList<ProgramEdits> Programs);

/// <summary>
/// The surfaces that the editor changed, and the change to make. Textures and Scale name an entry of the report that gets
/// a size, or Textures one texture that gets a replacement. Without both nothing changes.
/// </summary>
public sealed class LayerTextureEditsRequest
{
    public string? Level { get; set; }
    public List<EditedSurface> Surfaces { get; set; } = [];
    public List<string> Textures { get; set; } = [];
    public float Scale { get; set; }

    /// <summary>Metres that one repeat of the textures covers.</summary>
    public double? Size { get; set; }

    /// <summary>The texture that the ground shows in place of another. A texture in place of itself is the level's own.</summary>
    public string? Replacement { get; set; }
}

/// <summary>
/// Textures that the ground repeats with one size, and the layers that show them. Scale is what the shaders of the level
/// multiply a position with. Size is what one repeat covers now, in metres. Shown is what the ground shows now for each of
/// Textures. Surface is one that shows few other layers.
/// </summary>
public sealed record LayerTextures(IReadOnlyList<string> Textures, IReadOnlyList<int> Layers, float Scale, double Size, IReadOnlyList<string> Shown, string Surface);

/// <summary>A texture that the level loads whole. Color is false for one that holds other data, such as normals.</summary>
public sealed record LoadedTexture(string Name, bool Color);

/// <summary>A changed surface: its edits, and its database in base64 when it still has any.</summary>
public sealed record ChangedSurface(string SurfaceKey, string Surface, IReadOnlyList<ProgramEdits> Programs, string? Data);

public sealed record LayerTexturesReport(IReadOnlyList<LayerTextures> Textures, IReadOnlyList<LoadedTexture> Loaded, IReadOnlyList<ChangedSurface> Surfaces);

/// <summary>
/// The textures of the terrain layers and their sizes. The ground has one surface for each combination of layers, and each
/// reads a layer's textures at the position on the ground times a number. A new size is a new number for these reads in
/// every combination, as an edit of the surface with a node of its own. Edits made in the shader editor add no nodes,
/// so both can change one surface. Another texture is an entry of its own in each surface that reads the replaced one.
/// </summary>
public static class LayerTextureEdits
{
    private sealed record Read(PixelProgram Program, GraphNode Sample, GraphNode Multiply, string Texture, float Scale)
    {
        public string AddedNode => $"{Program.Program.Id[..8]}_{Sample.Id}";
    }

    private sealed record GroundSurface(string Name, string Kind, IReadOnlyList<int> Layers, SurfaceModel Model,
        IReadOnlyList<PixelProgram> Programs, IReadOnlyList<Read> Reads);

    /// <param name="p_Loaded">The textures that the level loads whole.</param>
    public static LayerTexturesReport Run(IEngineMounter p_Mounter, ISurfaceCodec p_Codec, LayerTextureEditsRequest p_Request, IEnumerable<LoadedTexture> p_Loaded,
        string p_Output)
    {
        var s_State = LevelTerrain.Load(p_Mounter, new TerrainRequest { Level = p_Request.Level });
        var s_Database = p_Codec.Databases(p_Mounter, [BundleNames.Engine(p_Request.Level!)]).FirstOrDefault();
        if (LevelTerrain.ReadVisual(p_Mounter, s_State.Visual) is not { } s_Visual || s_Database is null)
            throw new BuildException(BuildError.Unsupported, "The level has no shaders for its ground.", Field: "level");

        var s_Draws = s_Visual.Draws.DistinctBy(p_D => p_D.Shader, StringComparer.OrdinalIgnoreCase)
            .Where(p_D => TerrainLayerTextures.DrawnLayers(p_D.Shader) is { Count: > 0 }).ToList();
        var s_Models = p_Codec.Decode(s_Database.Name, s_Database.Data, s_Draws.Select(p_D => p_Codec.GetSurfaceKey(p_D.Shader)), []);
        var s_Surfaces = s_Draws.Zip(s_Models).Where(p_S => p_S.Second != null)
            .AsParallel().AsOrdered().Select(p_S => ReadSurface(p_S.First, p_S.Second!)).ToList();
        var s_Edits = p_Request.Surfaces.ToDictionary(p_S => p_S.SurfaceKey, p_S => p_S.Programs, StringComparer.OrdinalIgnoreCase);

        IReadOnlyList<ProgramEdits> Edits(GroundSurface p_Surface) => s_Edits.GetValueOrDefault(p_Surface.Model.Key, []);

        List<ChangedSurface> s_Changed = [];
        if (p_Request.Replacement is { } s_Replacement)
        {
            var s_Texture = p_Request.Textures.Single();
            s_Changed = s_Surfaces.AsParallel().AsOrdered().Where(p_S => p_S.Programs.Any(p_P => p_P.Program.Bindings.Any(p_B => p_B.Name == s_Texture)))
                .Select(p_S => Generate(p_Codec, s_Database, p_S, Replace(p_S, Edits(p_S), s_Texture, s_Replacement), p_Output)).ToList();
        }
        else if (p_Request.Size is { } s_Size)
        {
            if (s_Size is not (>= 0.01 and <= 100000))
                throw new BuildException(BuildError.InvalidInput, "The size must be between 0.01 and 100000 metres.", Field: "size");

            s_Changed = s_Surfaces.AsParallel().AsOrdered().Where(p_S => p_S.Reads.Any(p_R => IsRequested(p_Request, p_R)))
                .Select(p_S => Generate(p_Codec, s_Database, p_S, Resize(p_S, Edits(p_S), p_Request, s_Size), p_Output)).ToList();
        }

        foreach (var s_Surface in s_Changed)
            s_Edits[s_Surface.SurfaceKey] = s_Surface.Programs;

        return new LayerTexturesReport(Textures(s_Surfaces, s_Edits), GroundFirst(p_Loaded, s_Surfaces), s_Changed);
    }

    /// <summary>The textures by name, first the ones from the folders of the textures that the layers repeat.</summary>
    private static List<LoadedTexture> GroundFirst(IEnumerable<LoadedTexture> p_Loaded, IReadOnlyList<GroundSurface> p_Surfaces)
    {
        static string Folder(string p_Texture) => p_Texture[..(p_Texture.LastIndexOf('/') + 1)];

        var s_Folders = p_Surfaces.SelectMany(p_S => p_S.Reads).Select(p_R => Folder(p_R.Texture)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return p_Loaded.OrderByDescending(p_T => s_Folders.Contains(Folder(p_T.Name))).ThenBy(p_T => p_T.Name).ToList();
    }

    private static GroundSurface ReadSurface(VisualTerrainDraw p_Draw, SurfaceModel p_Model)
    {
        var s_Programs = SurfaceGenerator.PixelPrograms(p_Model, []);
        return new GroundSurface(p_Draw.Shader, p_Draw.Kind, TerrainLayerTextures.DrawnLayers(p_Draw.Shader)!, p_Model, s_Programs,
            s_Programs.SelectMany(Reads).ToList());
    }

    private static IEnumerable<Read> Reads(PixelProgram p_Program)
    {
        var s_Nodes = p_Program.Program.Graph.Nodes.ToDictionary(p_N => p_N.Id);
        foreach (var s_Node in s_Nodes.Values.Where(p_N => p_N.Opcode == "sample"))
        {
            var s_Register = s_Node.Arguments.First(p_A => p_A.Pin == "texture").Register;
            var s_Texture = p_Program.Program.Bindings.FirstOrDefault(p_B => p_B.Register == s_Register && p_B.Name?.Contains('/') == true)?.Name;
            if (s_Texture != null && Scale(s_Nodes, s_Node) is { } s_Scale)
                yield return new Read(p_Program, s_Node, s_Scale.Multiply, s_Texture, s_Scale.Scale);
        }
    }

    /// <summary>The number that both coordinates of a texture read are multiplied with. None for another coordinate.</summary>
    private static (GraphNode Multiply, float Scale)? Scale(IReadOnlyDictionary<string, GraphNode> p_Nodes, GraphNode p_Sample)
    {
        var s_Coordinates = Coordinates(p_Sample);
        var s_Multiply = p_Nodes[GraphShaderSource.NodeOf(s_Coordinates[0])];
        if (s_Multiply.Opcode != "mul" || s_Coordinates.Any(p_C => GraphShaderSource.NodeOf(p_C) != s_Multiply.Id))
            return null;

        foreach (var s_Factor in s_Multiply.Arguments)
        {
            var s_Numbers = s_Coordinates.Select(p_C => Literal(p_Nodes, Source(s_Multiply, s_Factor, p_C))).Distinct().ToList();
            if (s_Numbers is [> 0 and var s_Scale] && !s_Factor.Negate)
                return (s_Multiply, s_Scale);
        }

        return null;
    }

    private static IReadOnlyList<string> Coordinates(GraphNode p_Sample) => p_Sample.Arguments.First(p_A => p_A.Pin == "coordinate").Sources;

    /// <summary>What an argument of a node reads for one of the node's lanes.</summary>
    private static string Source(GraphNode p_Node, GraphArgument p_Argument, string p_Lane) =>
        p_Argument.Sources[p_Node.Lanes.ToList().IndexOf(GraphShaderSource.LaneOf(p_Lane))];

    private static float? Literal(IReadOnlyDictionary<string, GraphNode> p_Nodes, string p_Source) =>
        p_Nodes[GraphShaderSource.NodeOf(p_Source)] is { Kind: "literal", Values: { } s_Values } s_Node
            ? BitConverter.UInt32BitsToSingle(s_Values[s_Node.Lanes.ToList().IndexOf(GraphShaderSource.LaneOf(p_Source))])
            : null;

    private static bool IsRequested(LayerTextureEditsRequest p_Request, Read p_Read) =>
        p_Read.Scale == p_Request.Scale && p_Request.Textures.Contains(p_Read.Texture);

    /// <summary>The replacements in the one entry that holds them, by the lowercase name of the texture of the level.</summary>
    private static IReadOnlyDictionary<string, string> ReplacedTextures(IReadOnlyList<ProgramEdits> p_Edits) =>
        p_Edits.FirstOrDefault(p_E => p_E.Textures != null)?.Textures ?? new Dictionary<string, string>();

    private static List<ProgramEdits> Replace(GroundSurface p_Surface, IReadOnlyList<ProgramEdits> p_Edits, string p_Texture, string p_Replacement)
    {
        var s_Textures = new Dictionary<string, string>(ReplacedTextures(p_Edits)) { [p_Texture.ToLowerInvariant()] = p_Replacement };
        if (p_Replacement.Equals(p_Texture, StringComparison.OrdinalIgnoreCase))
            s_Textures.Remove(p_Texture.ToLowerInvariant());

        var s_Programs = p_Edits.Where(p_E => p_E.Textures == null).ToList();
        if (s_Textures.Count > 0)
            s_Programs.Add(new ProgramEdits(p_Surface.Programs[0].Program.Id, null, Textures: s_Textures));
        return s_Programs;
    }

    private static List<ProgramEdits> Resize(GroundSurface p_Surface, IReadOnlyList<ProgramEdits> p_Edits, LayerTextureEditsRequest p_Request, double p_Size)
    {
        var s_Reads = p_Surface.Reads.Where(p_R => IsRequested(p_Request, p_R)).ToList();
        var s_Programs = p_Edits.Select(p_E => WithoutSize(p_E, s_Reads)).Where(p_E => p_E.Edits is not { Count: 0 }).ToList();

        // The size that the level has needs no edit.
        if (System.Math.Abs(p_Size * p_Request.Scale - 1) > 1e-5)
        {
            var s_Scale = (float)(1 / p_Size);
            foreach (var s_Read in s_Reads.GroupBy(p_R => p_R.Program))
            {
                // The edits of one program change most others too.
                if (!s_Read.All(p_R => EditedScale(p_Surface, p_R, s_Programs) == s_Scale))
                    AddSize(s_Programs, s_Read.Key.Program.Id, s_Read, s_Scale);
            }
        }

        return s_Programs;
    }

    private static ChangedSurface Generate(ISurfaceCodec p_Codec, ShaderDatabaseSource p_Database, GroundSurface p_Surface, IReadOnlyList<ProgramEdits> p_Programs,
        string p_Output)
    {
        string? s_Data = null;
        if (p_Programs.Count > 0)
        {
            var s_Output = Directory.CreateDirectory(Path.Join(p_Output, p_Surface.Model.Key)).FullName;
            var s_Generation = SurfaceGenerator.Generate(p_Codec, new SurfaceGenerationRequest(p_Programs, p_Surface.Name), p_Database, p_Surface.Model, [], s_Output);
            if (s_Generation.Refusal != null)
                throw new BuildException(BuildError.Refused, $"{p_Surface.Name}: {s_Generation.Refusal}");
            s_Data = s_Generation.Data;
        }

        return new ChangedSurface(p_Surface.Model.Key, p_Surface.Name, p_Programs, s_Data);
    }

    private static ProgramEdits WithoutSize(ProgramEdits p_Edits, IReadOnlyList<Read> p_Reads)
    {
        var s_Added = p_Reads.Where(p_R => p_R.Program.Program.Id == p_Edits.Program).Select(p_R => p_R.AddedNode).ToHashSet();
        return p_Edits.Additions == null ? p_Edits : p_Edits with
        {
            Edits = p_Edits.Edits!.Where(p_E => p_E.Sources is not [var s_Source, ..] || !s_Added.Contains(GraphShaderSource.NodeOf(s_Source).TrimStart('+'))).ToList(),
            Additions = p_Edits.Additions.Where(p_A => !s_Added.Contains(p_A.Id)).ToList(),
        };
    }

    /// <summary>Adds the scale to the program's entry with additions. An edit without them was made in the shader editor.</summary>
    private static void AddSize(List<ProgramEdits> p_Programs, string p_Program, IEnumerable<Read> p_Reads, float p_Scale)
    {
        var s_Index = p_Programs.FindIndex(p_P => p_P.Program == p_Program && p_P.Additions is { Count: > 0 });
        if (s_Index < 0)
        {
            s_Index = p_Programs.Count;
            p_Programs.Add(new ProgramEdits(p_Program, [], []));
        }

        var s_Entry = p_Programs[s_Index];
        p_Programs[s_Index] = s_Entry with
        {
            Edits = [.. s_Entry.Edits!, .. p_Reads.Select(p_R => new ShaderEdit(p_R.Sample.Id, "coordinate", Sources: [$"+{p_R.AddedNode}:x", $"+{p_R.AddedNode}:y"]))],
            Additions = [.. s_Entry.Additions!, .. p_Reads.Select(p_R => ScaledPosition(p_R, p_Scale))],
        };
    }

    /// <summary>What a read multiplies the position with after the edits of the surface.</summary>
    private static float EditedScale(GroundSurface p_Surface, Read p_Read, IReadOnlyList<ProgramEdits> p_Edits)
    {
        var s_Nodes = SurfaceGenerator.EditedGraph(p_Read.Program, p_Surface.Programs, p_Edits).Nodes.ToDictionary(p_N => p_N.Id);
        return Scale(s_Nodes, s_Nodes[p_Read.Sample.Id])?.Scale ?? p_Read.Scale;
    }

    /// <summary>The multiplication of a texture read for that read alone, with another number.</summary>
    private static ShaderNodeAddition ScaledPosition(Read p_Read, float p_Scale)
    {
        var s_Nodes = p_Read.Program.Program.Graph.Nodes.ToDictionary(p_N => p_N.Id);
        var s_Number = $"#{BitConverter.SingleToUInt32Bits(p_Scale).ToString("x8", CultureInfo.InvariantCulture)}";
        return new ShaderNodeAddition(p_Read.AddedNode, "mul", ["x", "y"], p_Read.Multiply.Arguments.Select(p_A => p_A with
        {
            Sources = Coordinates(p_Read.Sample).Select(p_C => Source(p_Read.Multiply, p_A, p_C))
                .Select(p_S => Literal(s_Nodes, p_S) == p_Read.Scale ? s_Number : p_S).ToList(),
        }).ToList(), p_Read.Multiply.Saturate);
    }

    private static List<LayerTextures> Textures(IReadOnlyList<GroundSurface> p_Surfaces, IReadOnlyDictionary<string, IReadOnlyList<ProgramEdits>> p_Edits)
    {
        IReadOnlyList<ProgramEdits> Edits(GroundSurface p_Surface) => p_Edits.GetValueOrDefault(p_Surface.Model.Key, []);

        string Shown(GroundSurface p_Surface, string p_Texture) =>
            ReplacedTextures(Edits(p_Surface)).GetValueOrDefault(p_Texture.ToLowerInvariant(), p_Texture);

        LayerTextures Entry(IReadOnlyList<(string Texture, IReadOnlyList<int> Layers, GroundSurface Surface, Read Read)> p_Textures)
        {
            var (_, s_Layers, s_Surface, s_Read) = p_Textures[0];
            return new LayerTextures(p_Textures.Select(p_T => p_T.Texture).ToList(), s_Layers, s_Read.Scale, 1.0 / EditedScale(s_Surface, s_Read, Edits(s_Surface)),
                p_Textures.Select(p_T => Shown(p_T.Surface, p_T.Texture)).ToList(), s_Surface.Name);
        }

        return p_Surfaces.SelectMany(p_S => p_S.Reads.Select(p_R => (Surface: p_S, Read: p_R)))
            .GroupBy(p_R => (p_R.Read.Texture, p_R.Read.Scale))
            .Select(p_G =>
            {
                // The surface with the fewest layers that shows a texture stands for all of them.
                var (s_Surface, s_Read) = p_G.MinBy(p_R => p_R.Surface.Layers.Count);
                return (p_G.Key.Texture, Layers: ShowingLayers(p_Surfaces, p_G.Select(p_R => p_R.Surface).ToHashSet()), Surface: s_Surface, Read: s_Read);
            })
            .GroupBy(p_T => (p_T.Read.Scale, Layers: string.Join(",", p_T.Layers)))
            .Select(p_G => Entry(p_G.OrderBy(p_T => p_T.Texture).ToList()))
            .OrderByDescending(p_T => p_T.Scale).ToList();
    }

    /// <summary>
    /// The layers that a texture belongs to, from the surfaces that read it. A layer has it when all surfaces with the
    /// layer read it. A layer with a surface of its own explains the surfaces with it, then the layer in most of the rest.
    /// </summary>
    private static IReadOnlyList<int> ShowingLayers(IReadOnlyList<GroundSurface> p_Surfaces, IReadOnlySet<GroundSurface> p_Readers)
    {
        var s_Showing = new SortedSet<int>();
        foreach (var s_Kind in p_Surfaces.GroupBy(p_S => p_S.Kind))
        {
            var s_Open = s_Kind.Where(p_Readers.Contains).ToList();
            var s_Candidates = s_Open.SelectMany(p_S => p_S.Layers).Distinct()
                .Where(p_L => s_Kind.Where(p_S => p_S.Layers.Contains(p_L)).All(p_Readers.Contains)).ToList();
            while (s_Open.Count > 0 && s_Candidates.Count > 0)
            {
                var s_Layer = s_Candidates.MaxBy(p_L => (s_Open.Any(p_S => p_S.Layers is [var s_Only] && s_Only == p_L), s_Open.Count(p_S => p_S.Layers.Contains(p_L))));
                if (s_Open.RemoveAll(p_S => p_S.Layers.Contains(s_Layer)) > 0)
                    s_Showing.Add(s_Layer);
                s_Candidates.Remove(s_Layer);
            }
        }

        return s_Showing.ToList();
    }
}
