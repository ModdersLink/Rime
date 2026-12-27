using RimeLib.Content.Mounting;
using RimeLib.Shader.Authoring;
using RimeLib.Shader.Compilation;
using RimeLib.Shader.Generation;
using RimeLib.Shader.Inspection;
using RimeLib.Terrain.Resources;

namespace RimeLib.Toolkit.Authoring;

/// <summary>
/// Shaders that draw the near ground with combinations of layers that the game has no shader for. Each one starts from the
/// game's shader for as many of the lower layers as it has, and gets the others from the shaders that draw one layer over
/// the lowest layer of the terrain.
/// </summary>
public static class GroundShaders
{
    const int c_Seeds = 4;

    sealed record Surface(SurfaceModel Model, IReadOnlyDictionary<(int Path, string Permutation), AnchoredProgram> Programs);

    /// <summary>A database with the shaders of these names, from the database with the game's shaders of the terrain.</summary>
    public static byte[] Join(ISurfaceCodec p_Codec, byte[] p_Database, IReadOnlyCollection<string> p_Names)
    {
        if (!HlslCompiler.IsAvailable(out var s_Problem))
            throw new BuildException(BuildError.ShaderCompilerUnavailable, s_Problem);

        var s_Terrain = p_Names.First().Split("__")[0];
        var s_Wanted = p_Names.Select(p_N => TerrainLayerTextures.ShaderLayers(p_N)!).ToList();
        var s_Starts = s_Wanted.SelectMany(p_S => Enumerable.Range(1, p_S.Count).Select(p_S.Take)).Concat(s_Wanted.SelectMany(p_S => p_S).SelectMany(p_L => new int[][] { [0], [0, p_L] }));
        var s_Names = s_Starts.Select(p_L => TerrainLayerTextures.NearShader(s_Terrain, p_L)).Distinct().ToList();
        var s_Surfaces = s_Names.Zip(p_Codec.Decode("", p_Database, s_Names.Select(p_Codec.GetSurfaceKey), [])).AsParallel()
            .Where(p_S => p_S.Second != null).ToDictionary(p_S => p_S.First, p_S => Read(p_S.Second!));

        return p_Codec.Encode(p_Names.Zip(s_Wanted).AsParallel().AsOrdered().Select(p_S => new SurfaceEdit(p_Codec.GetSurfaceKey(p_S.First), Join(s_Surfaces, s_Terrain, p_S.Second))).ToList(), p_Database);
    }

    static Surface Read(SurfaceModel p_Model) => new(p_Model, p_Model.Variants.Where(IsColorPass).GroupBy(Permutation).ToDictionary(p_G => p_G.Key, p_G =>
    {
        var s_Pixel = p_G.First().Stages.Single(p_S => p_S.Stage == "Pixel");
        return new AnchoredProgram(s_Pixel.Program, ShaderProgram.Read(s_Pixel.Bytecode), ShaderGraphRecovery.Recover(DxbcInstructions.Read(s_Pixel.Bytecode)), s_Pixel.Bindings);
    }));

    static bool IsColorPass(SurfaceVariant p_Variant) => p_Variant.State["mode"].Contains("GBuffer");

    static (int, string) Permutation(SurfaceVariant p_Variant) => (p_Variant.Source.RenderPath, p_Variant.State["boolPermutation"]);

    static List<VariantEdit> Join(IReadOnlyDictionary<string, Surface> p_Surfaces, string p_Terrain, IReadOnlyList<int> p_Layers)
    {
        Surface? Drawing(IEnumerable<int> p_L) => p_Surfaces.GetValueOrDefault(TerrainLayerTextures.NearShader(p_Terrain, p_L));

        var s_Count = Enumerable.Range(1, p_Layers.Count - 1).LastOrDefault(p_C => Drawing(p_Layers.Take(p_C)) != null);
        var s_Start = s_Count > 0 ? Drawing(p_Layers.Take(s_Count))! : Drawing([0, p_Layers[0]])!;
        var s_Lowest = Drawing([0])!;
        // The masks are numbered without the lowest layer of the terrain, which has none.
        var s_FirstMask = p_Layers[0] == 0 ? 1 : 0;

        var s_Pixels = s_Start.Programs.ToDictionary(p_P => p_P.Key, p_P =>
        {
            var s_Program = s_Count > 0 ? p_P.Value : GroundLayerJoin.Covering(p_P.Value);
            for (var i = System.Math.Max(s_Count, 1); i < p_Layers.Count; i++)
                s_Program = GroundLayerJoin.Add(s_Program, Drawing([0, p_Layers[i]])!.Programs[p_P.Key], s_Lowest.Programs[p_P.Key], i - s_FirstMask);

            var s_Result = GraphRegeneration.Regenerate(s_Program.Interface, s_Program.Graph, c_Seeds);
            if (!s_Result.Succeeded)
                throw new BuildException(BuildError.ShaderGeneration, $"The shader of the ground layers {string.Join(", ", p_Layers)} does not compile: {s_Result.Problem}.");
            return (s_Result.Bytecode, s_Program.Bindings);
        });

        return s_Start.Model.Variants.Select(p_V => IsColorPass(p_V) && s_Pixels[Permutation(p_V)] is var (s_Bytecode, s_Bindings)
            ? new VariantEdit(p_V.Source, s_Bytecode, s_Bindings) : new VariantEdit(p_V.Source)).ToList();
    }
}
