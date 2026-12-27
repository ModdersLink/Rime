using System;
using System.Collections.Generic;
using System.Linq;

namespace RimeLib.Terrain.Resources;

/// <summary>Which colour texture each layer of a terrain shows.</summary>
public static class TerrainLayerTextures
{
    /// <summary>
    /// The layers a terrain shader draws, from its name: "…_Terrain__1MV_2MV__2d__0" draws layers 1 and 2. None
    /// when the name doesn't say.
    /// </summary>
    public static IReadOnlyList<int>? ShaderLayers(string p_Shader) => Layers(p_Shader)?.Select(p_L => p_L.Layer).ToList();

    /// <summary>
    /// The layers of <see cref="ShaderLayers"/> whose textures the shader reads. Of a layer with an M alone it reads
    /// the mask only.
    /// </summary>
    public static IReadOnlyList<int>? DrawnLayers(string p_Shader) =>
        Layers(p_Shader)?.Where(p_L => p_L.Flags.Contains('D') || p_L.Flags.Contains('V')).Select(p_L => p_L.Layer).ToList();

    /// <summary>The name of the shader that draws these layers of a terrain near the camera.</summary>
    /// <param name="p_Terrain">What the names of the terrain's shaders start with.</param>
    public static string NearShader(string p_Terrain, IEnumerable<int> p_Layers) => $"{p_Terrain}__{string.Join('_', p_Layers.Select(p_L => $"{p_L}MD"))}__3d__0";

    private static List<(int Layer, string Flags)>? Layers(string p_Shader)
    {
        var s_Name = p_Shader[(p_Shader.LastIndexOf('/') + 1)..];
        var s_Parts = s_Name.Split("__");
        if (s_Parts.Length < 3)
            return null;

        var s_Layers = new List<(int, string)>();
        foreach (var s_Token in s_Parts[1].Split('_'))
        {
            var s_Digits = s_Token.TakeWhile(char.IsAsciiDigit).Count();
            if (s_Digits == 0 || !int.TryParse(s_Token.AsSpan(0, s_Digits), out var s_Layer))
                return null;
            s_Layers.Add((s_Layer, s_Token[s_Digits..]));
        }

        return s_Layers;
    }

    /// <summary>
    /// Each layer's colour texture, from the colour textures the shader database lists for the shaders that draw it.
    /// A layer's shaders also bind textures shared by every layer, and most layers are only ever drawn together with
    /// others, so each texture its shaders bind is scored by how many of them bind it, times how particular it is
    /// to the layer (of all the shaders binding it, the share that draw the layer). The shaders looked at are the
    /// layer's own 2d ones (the ground's flat painting), else its own 3d ones, else (with no shader of its own) those
    /// it's drawn with others in; a "distance" texture is passed over for the 3d shaders' choice. None where none of
    /// them binds a colour texture.
    /// </summary>
    /// <param name="p_ColourTextures">A shader's colour textures, best first.</param>
    public static IReadOnlyList<string?> Find(VisualTerrainInfo? p_Visual, int p_LayerCount, Func<string, IReadOnlyList<string>> p_ColourTextures)
    {
        var s_Textures = new string?[p_LayerCount];
        if (p_Visual is null)
            return s_Textures;

        var s_Draws = p_Visual.Draws
            .DistinctBy(p_D => p_D.Shader, StringComparer.OrdinalIgnoreCase)
            .Select(p_D => (Is2d: p_D.Kind.Equals("2d", StringComparison.OrdinalIgnoreCase), Layers: ShaderLayers(p_D.Shader), Textures: p_ColourTextures(p_D.Shader)))
            .Where(p_D => p_D.Layers is { Count: > 0 } && p_D.Textures.Count > 0)
            .OrderBy(p_D => p_D.Is2d ? 0 : 1)
            .ToList();

        var s_BoundBy = new Dictionary<string, List<IReadOnlyList<int>>>(StringComparer.OrdinalIgnoreCase);
        foreach (var s_Draw in s_Draws)
        foreach (var s_Texture in s_Draw.Textures)
        {
            if (!s_BoundBy.TryGetValue(s_Texture, out var s_Layers))
                s_BoundBy[s_Texture] = s_Layers = [];
            s_Layers.Add(s_Draw.Layers!);
        }

        for (var l = 0; l < p_LayerCount; ++l)
        {
            var s_Layer = l;
            var s_Own = s_Draws.Where(p_D => p_D.Layers is [var s_Only] && s_Only == s_Layer).ToList();
            List<(bool Is2d, IReadOnlyList<int>? Layers, IReadOnlyList<string> Textures)>[] s_Pools =
            [
                s_Own.Where(p_D => p_D.Is2d).ToList(),
                s_Own.Where(p_D => !p_D.Is2d).ToList(),
                s_Own.Count > 0 ? [] : s_Draws.Where(p_D => p_D.Layers!.Contains(s_Layer)).ToList(),
            ];

            // A "distance" texture is a far, large-scale version: repeated like the others it's a pattern, so the
            // near one from the layer's 3d shaders is better.
            var s_Picks = s_Pools.Select(p_Pool => Best(p_Pool, s_Layer)).OfType<string>().ToList();
            s_Textures[l] = s_Picks.FirstOrDefault(p_T => !p_T.Contains("distance", StringComparison.OrdinalIgnoreCase)) ?? s_Picks.FirstOrDefault();
        }

        string? Best(List<(bool Is2d, IReadOnlyList<int>? Layers, IReadOnlyList<string> Textures)> p_Pool, int p_Layer) =>
            p_Pool.SelectMany(p_D => p_D.Textures).Distinct(StringComparer.OrdinalIgnoreCase)
                .Select((p_T, p_Order) =>
                {
                    var s_Count = p_Pool.Count(p_D => p_D.Textures.Contains(p_T, StringComparer.OrdinalIgnoreCase));
                    var s_Binders = s_BoundBy[p_T];
                    var s_Particular = (double)s_Binders.Count(p_L => p_L.Contains(p_Layer)) / s_Binders.Count;
                    return (Texture: p_T, Score: s_Count * s_Particular, Order: p_Order);
                })
                .OrderByDescending(p_C => p_C.Score).ThenBy(p_C => p_C.Order)
                .Select(p_C => p_C.Texture)
                .FirstOrDefault();

        return s_Textures;
    }
}
