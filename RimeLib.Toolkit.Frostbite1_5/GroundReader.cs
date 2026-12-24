using System.Numerics;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Shader.Frostbite1_5;
using RimeLib.Terrain.Frostbite1_5;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>Reads the ground of a level: its heights, the layers that cover it, its roads and its water.</summary>
public static class GroundReader
{
    /// <summary>The craters of explosions, which every name of a combination ends with. Its count of layers has them.</summary>
    private const string c_Craters = "Destruction";

    private const int c_MasksPerCell = 4;

    /// <summary>Texels of a side of a tile of masks, without its border.</summary>
    private const int c_MaskSide = 64;

    /// <summary>What the shaders of the roads multiply the coordinate along the road by.</summary>
    private const float c_PavedRepeat = 0.25f, c_DirtRepeat = 0.2f;

    private static readonly (string Word, GroundKind Kind)[] s_Kinds =
    [
        ("grass", GroundKind.Grass), ("cliff", GroundKind.Rock), ("rock", GroundKind.Rock), ("gravel", GroundKind.Loose), ("rubble", GroundKind.Loose), ("sand", GroundKind.Loose),
        ("dirt", GroundKind.Loose), ("asphalt", GroundKind.Paved), ("concrete", GroundKind.Paved), ("tile", GroundKind.Paved), ("floor", GroundKind.Paved),
    ];

    public static ImportedGround Read(IEngineMounter p_Mounter, GameContent p_Content, ShaderDatabase p_Shaders, MaterialReader p_Materials, TextWriter p_Log)
    {
        IEnumerable<byte[]> Resources(ResourceType p_Type) =>
            p_Mounter.GetResources().Where(p_R => p_R.Value.FirstVariant.GetResourceType() == p_Type).Select(p_R => p_R.Value.FirstVariant.ReadAll());

        // The tile in the middle has all of the playable area. The ones around it are the coarse land to the horizon.
        var s_Tiles = Resources(ResourceType.TerrainHeightfield).Select(p_Data => new Heightfield(p_Data)).ToList();
        var s_Tile = s_Tiles.Where(p_Tile => p_Tile.Covers(0, 0)).MinBy(p_Tile => p_Tile.Spacing) ??
                     throw new BuildException(BuildError.Unsupported, "The level has no terrain at its middle.");
        if (s_Tile.MinX != -s_Tile.MaxX || s_Tile.MinZ != -s_Tile.MaxZ || s_Tile.MaxX != s_Tile.MaxZ)
            throw new BuildException(BuildError.Unsupported, "The terrain's tile is not a square around the middle of the level.");

        var s_Outer = s_Tiles.Where(p_Tile => p_Tile != s_Tile).ToList();
        double Height(double p_X, double p_Z) =>
            (s_Tile.Covers(p_X, p_Z) ? s_Tile : s_Outer.Find(p_Tile => p_Tile.Covers(p_X, p_Z)) ?? s_Tile).HeightAt(p_X, p_Z);

        var s_Visual = Resources(ResourceType.VisualTerrain).Select(p_Data => new VisualTerrain(p_Data)).FirstOrDefault();
        return new ImportedGround((int)(s_Tile.MaxX - s_Tile.MinX), (int)(2 * s_Tiles.Max(p_Tile => p_Tile.MaxX)), s_Tile.MinY, s_Tile.MaxY, Height,
            s_Visual == null ? null : Cover(p_Content, s_Visual, p_Shaders, p_Materials, s_Tile, Height), s_Visual == null ? [] : Decals(s_Visual, p_Shaders, p_Log).ToList(),
            Resources(ResourceType.VisualWater).Select(p_Data => Water(new WaterSurface(p_Data))).FirstOrDefault());
    }

    private static ImportedCover Cover(GameContent p_Content, VisualTerrain p_Visual, ShaderDatabase p_Shaders, MaterialReader p_Materials, Heightfield p_Heights,
        Func<double, double, double> p_Height)
    {
        var s_Combinations = Layers(p_Visual.Combinations);
        var s_Unmasked = p_Visual.Combinations.SelectMany((p_C, i) => s_Combinations[i].SkipLast(p_C.MaskCount)).ToHashSet();
        var s_Names = s_Combinations.SelectMany(p_C => p_C).Distinct().ToList();
        var s_Layers = s_Names.Select(p_Name =>
        {
            var s_Texture = Texture(p_Visual, s_Combinations, p_Name, p_Shaders);
            var s_Kind = s_Kinds.Where(p_K => s_Texture.Contains(p_K.Word, StringComparison.OrdinalIgnoreCase)).Select(p_K => p_K.Kind).FirstOrDefault(GroundKind.Loose);
            return new ImportedLayer(p_Name, s_Unmasked.Contains(p_Name) ? GroundKind.Base : s_Kind, s_Texture);
        }).ToList();
        var s_Indices = s_Combinations.Select(p_C => p_C.Select(p_Name => s_Names.IndexOf(p_Name)).ToArray()).ToArray();

        var s_Tile = p_Visual.Tiles.MaxBy(p_T => p_T.Side)!;
        var s_Atlas = new GroundAtlas(p_Content.Resource(s_Tile.Atlas)?.Data ?? throw new BuildException(BuildError.Unsupported, $"The level has no '{s_Tile.Atlas}'."));
        var s_CellSize = (s_Tile.Max.X - (double)s_Tile.Min.X) / s_Tile.Side;
        var s_Finest = s_Tile.CellsPerMask.Where(p_S => p_S > 0).Select(p_S => (int)p_S).DefaultIfEmpty(c_MaskSide).Min();
        var s_Spacing = s_CellSize * s_Finest / c_MaskSide;
        var s_Drawings = p_Visual.Combinations.Select((p_C, i) =>
            !s_Tile.Combinations.Contains((byte)i) ? null : p_Shaders.Passes(p_C.Shader).Where(p_P => p_P.Textures.Count > 0 && p_P.PixelShader.Constants.Any(p_L => p_L.Name.StartsWith("outdoorLight", StringComparison.Ordinal)))
                .MinBy(p_P => p_P.PixelShader.Constants.Count) is { } s_Pass
                ? new GroundShader(s_Pass, p_Materials.Load, p_Height, p_Heights.MaxY, p_Heights.MaxX - (double)p_Heights.MinX, p_Heights.Spacing, s_Spacing)
                : throw new BuildException(BuildError.Unsupported, $"The ground is not lit by its shader {p_C.Shader}.")).ToArray();
        return new ImportedCover(s_Layers, s_Spacing, Shares, Color);

        (int Cell, double X, double Z) Cell(double p_X, double p_Z)
        {
            // The land around the tile goes on as its edge is. The game has the lowest layer there, which shows as a square.
            const double c_Inside = 1e-3;
            var s_CellX = System.Math.Clamp((p_X - s_Tile.Min.X) / s_CellSize, 0, s_Tile.Side - c_Inside);
            var s_CellZ = System.Math.Clamp((p_Z - s_Tile.Min.Z) / s_CellSize, 0, s_Tile.Side - c_Inside);
            return ((int)s_CellZ * s_Tile.Side + (int)s_CellX, s_CellX, s_CellZ);
        }

        Vector3 Color(double p_X, double p_Z)
        {
            var (s_Cell, s_CellX, s_CellZ) = Cell(p_X, p_Z);
            Span<float> s_Masks = stackalloc float[c_MasksPerCell];
            for (var i = 0; i < p_Visual.Combinations[s_Tile.Combinations[s_Cell]].MaskCount; i++)
                s_Masks[i] = Mask(c_MasksPerCell * s_Cell + i, s_CellX, s_CellZ);
            return s_Drawings[s_Tile.Combinations[s_Cell]]!.Color(p_X, p_Z, s_Masks);
        }

        void Shares(double p_X, double p_Z, float[] p_Shares)
        {
            Array.Clear(p_Shares);
            var (s_Cell, s_CellX, s_CellZ) = Cell(p_X, p_Z);
            var s_Drawn = s_Indices[s_Tile.Combinations[s_Cell]];
            var s_First = s_Drawn.Length - p_Visual.Combinations[s_Tile.Combinations[s_Cell]].MaskCount;
            var s_Left = 1f;
            for (var i = s_Drawn.Length - 1; i > 0 && i >= s_First; i--)
            {
                var s_Mask = Mask(c_MasksPerCell * s_Cell + i - s_First, s_CellX, s_CellZ);
                p_Shares[s_Drawn[i]] = s_Left * s_Mask;
                s_Left *= 1 - s_Mask;
            }

            p_Shares[s_Drawn[0]] += s_Left;
        }

        float Mask(int p_Index, double p_CellX, double p_CellZ)
        {
            int s_Cells = s_Tile.CellsPerMask[p_Index];
            if (s_Cells == 0)
                return 0;

            var (u, v) = (p_CellX % s_Cells / s_Cells * c_MaskSide - 0.5, p_CellZ % s_Cells / s_Cells * c_MaskSide - 0.5);
            var (s_Left, s_Top) = ((int)System.Math.Floor(u), (int)System.Math.Floor(v));
            double At(int p_X, int p_Y) => s_Atlas.At(s_Tile, s_Tile.Masks[p_Index], s_Left + p_X, s_Top + p_Y);
            var (tx, ty) = (u - s_Left, v - s_Top);
            return (float)(((At(0, 0) * (1 - tx) + At(1, 0) * tx) * (1 - ty) + (At(0, 1) * (1 - tx) + At(1, 1) * tx) * ty) / byte.MaxValue);
        }
    }

    /// <summary>
    /// The layers of each combination, from the lowest. Its name has theirs with a '_' between them, and they can have one
    /// themselves. The words that belong together are found by the count of the layers.
    /// </summary>
    private static List<string[]> Layers(IReadOnlyList<GroundCombination> p_Combinations)
    {
        var s_Words = p_Combinations.Select(p_C => p_C.Shader[(p_C.Shader.LastIndexOf('/') + 1)..].Split('_').Where(p_Word => p_Word != c_Craters).ToArray()).ToList();
        // A word that goes on with the one before always follows the same.
        var s_Joined = s_Words.SelectMany(p_W => p_W.Select((p_Word, i) => (Word: p_Word, Before: i == 0 ? "" : p_W[i - 1]))).GroupBy(p_P => p_P.Word)
            .Where(p_G => p_G.All(p_P => p_P.Before != "" && p_P.Before == p_G.First().Before)).Select(p_G => p_G.Key).ToList();

        const int c_JoinedMax = 16;
        List<string[]>? s_Best = null;
        for (var s_Set = 0; s_Set < 1 << System.Math.Min(s_Joined.Count, c_JoinedMax); s_Set++)
        {
            var s_Later = s_Joined.Where((_, i) => (s_Set & 1 << i) != 0).ToHashSet();
            if (!s_Words.Select((p_W, i) => p_W.Count(p_Word => !s_Later.Contains(p_Word)) == p_Combinations[i].LayerCount - 1).All(p_Fits => p_Fits))
                continue;

            var s_Split = s_Words.Select(p_W => p_W.Aggregate(new List<string>(), (p_Names, p_Word) =>
            {
                if (s_Later.Contains(p_Word))
                    p_Names[^1] += "_" + p_Word;
                else
                    p_Names.Add(p_Word);
                return p_Names;
            }).ToArray()).ToList();
            // Of several ways the one with the fewest layers is right.
            if (s_Best == null || Count(s_Split) < Count(s_Best))
                s_Best = s_Split;
        }

        return s_Best ?? throw new BuildException(BuildError.Unsupported, "The layers of the ground cannot be told from the names of its shaders.");

        static int Count(List<string[]> p_Layers) => p_Layers.SelectMany(p_L => p_L).Distinct().Count();
    }

    /// <summary>The texture with the colour of a layer: the first of the shader that draws it alone, or else the first that one more layer brings.</summary>
    private static string Texture(VisualTerrain p_Visual, List<string[]> p_Layers, string p_Layer, ShaderDatabase p_Shaders)
    {
        IEnumerable<string> Textures(int p_Combination) => ShaderTextures(p_Shaders, p_Visual.Combinations[p_Combination].Shader);

        var s_With = Enumerable.Range(0, p_Layers.Count).Where(i => p_Layers[i].Contains(p_Layer)).OrderBy(i => p_Layers[i].Length).ToList();
        foreach (var i in s_With)
        {
            if (p_Layers[i].Length == 1 && Textures(i).FirstOrDefault() is { } s_Alone)
                return s_Alone;

            var s_Rest = p_Layers.FindIndex(p_L => p_L.SequenceEqual(p_Layers[i].Where(p_Name => p_Name != p_Layer)));
            if (s_Rest >= 0 && Textures(i).Except(Textures(s_Rest)).FirstOrDefault(IsColor) is { } s_Added)
                return s_Added;
        }

        throw new BuildException(BuildError.Unsupported, $"The layer {p_Layer} of the ground has no texture.");
    }

    /// <summary>The textures end with what they are: a color, a normal or masks. Some have no such end.</summary>
    private static bool IsColor(string p_Texture) => !new[] { "_N", "_RGBM", "_M", "_OCC" }.Any(p_End => p_Texture.EndsWith(p_End, StringComparison.OrdinalIgnoreCase));

    /// <summary>The textures of the pass that has the most, in the order of their registers.</summary>
    private static IEnumerable<string> ShaderTextures(ShaderDatabase p_Shaders, string p_Shader) =>
        p_Shaders.Passes(p_Shader).Select(p_P => p_P.Textures.OrderBy(p_T => p_T.Key).Select(p_T => p_T.Value).ToList()).MaxBy(p_T => p_T.Count) ?? [];

    private static IEnumerable<ImportedDecal> Decals(VisualTerrain p_Visual, ShaderDatabase p_Shaders, TextWriter p_Log)
    {
        foreach (var s_Same in p_Visual.Decals.GroupBy(p_D => p_D.Shader))
        {
            var s_Name = s_Same.Key[(s_Same.Key.LastIndexOf('/') + 1)..];
            DecalKind? s_Kind = s_Name.Contains("Dirt", StringComparison.OrdinalIgnoreCase) ? DecalKind.DirtRoad
                : s_Name.StartsWith("Asphalt", StringComparison.OrdinalIgnoreCase) || s_Name.Contains("Road", StringComparison.OrdinalIgnoreCase) ? DecalKind.PavedRoad : null;
            if (s_Kind is not { } s_Road || ShaderTextures(p_Shaders, s_Same.Key).FirstOrDefault(IsColor) is not { } s_Texture)
            {
                p_Log.WriteLine($"Left out {s_Same.Count()} ground marks: {s_Name}");
                continue;
            }

            var s_Repeat = s_Road == DecalKind.DirtRoad ? c_DirtRepeat : c_PavedRepeat;
            foreach (var s_Decal in s_Same)
            {
                static bool IsSet(GroundDecalVertex p_Vertex) => float.IsFinite(p_Vertex.Position.LengthSquared() + p_Vertex.TexCoord.LengthSquared()) && Half.IsFinite(p_Vertex.Opacity);
                yield return new ImportedDecal(s_Road, s_Texture,
                    s_Decal.Vertices.Select(p_V => new ImportedDecalVertex(p_V.Position, p_V.TexCoord with { Y = p_V.TexCoord.Y * s_Repeat }, System.Math.Clamp((float)p_V.Opacity, 0, 1))).ToArray(),
                    s_Decal.Indices.Chunk(3).Where(p_T => p_T.All(i => IsSet(s_Decal.Vertices[i]))).SelectMany(p_T => p_T).ToArray());
            }
        }
    }

    /// <summary>The largest part of the water. The others are what floats on it, like the foam at the shore.</summary>
    private static ImportedWater Water(WaterSurface p_Water)
    {
        var s_Largest = p_Water.Parts.MaxBy(p_Part => p_Part.Indices.Chunk(3).Sum(p_T =>
            Vector3.Cross(p_Water.Vertices[p_T[1]] - p_Water.Vertices[p_T[0]], p_Water.Vertices[p_T[2]] - p_Water.Vertices[p_T[0]]).Length())).Indices;
        return new ImportedWater(p_Water.Vertices[s_Largest[0]].Y, p_Water.Vertices.Select(p_V => new Vector2(p_V.X, p_V.Z)).ToArray(), s_Largest);
    }
}
