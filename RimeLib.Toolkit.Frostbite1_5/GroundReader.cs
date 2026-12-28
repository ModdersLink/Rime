using System.Numerics;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Serialization.Frostbite1_5;
using RimeLib.Shader.Frostbite1_5;
using RimeLib.Terrain.Frostbite1_5;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>Reads the ground of a level: its heights, the layers that cover it, its roads and its water.</summary>
public static class GroundReader
{
    private const int c_MasksPerCell = 4;

    /// <summary>Metres that a player usually sees the ground from.</summary>
    internal const double c_Steps = 15;

    /// <summary>Texels of a side of a tile of masks, without its border.</summary>
    private const int c_MaskSide = 64;

    private static readonly (string Word, GroundKind Kind)[] s_Kinds =
    [
        ("grass", GroundKind.Grass), ("cliff", GroundKind.Rock), ("mountain", GroundKind.Rock), ("rock", GroundKind.Rock), ("gravel", GroundKind.Loose), ("rubble", GroundKind.Loose), ("sand", GroundKind.Loose),
        ("dirt", GroundKind.Loose), ("asphalt", GroundKind.Paved), ("concrete", GroundKind.Paved), ("pavement", GroundKind.Paved), ("tile", GroundKind.Paved), ("floor", GroundKind.Paved),
    ];

    /// <param name="p_Area">The corners of the area that is played in. The textures are those of the ground there.</param>
    public static ImportedGround Read(IEngineMounter p_Mounter, GameContent p_Content, DbxInstance p_Level, ShaderDatabase p_Shaders, MaterialReader p_Materials, ModelReader p_Models, double[][] p_Area, TextWriter p_Log)
    {
        // The files of a level can bring the terrains of the others of the same expansion too.
        var s_Entity = p_Level.Partition.Instances.FirstOrDefault(p_I => p_I.Type == "TerrainEntityData" && p_I.Reference("TerrainAsset") != null);
        var s_Asset = s_Entity == null ? "" : DbxPartition.Split(s_Entity.Reference("TerrainAsset")!).Partition + ".";
        IEnumerable<byte[]> Resources(ResourceType p_Type) =>
            p_Mounter.GetResources().Where(p_R => p_R.Value.FirstVariant.GetResourceType() == p_Type && p_R.Key.StartsWith(s_Asset, StringComparison.OrdinalIgnoreCase)).OrderBy(p_R => p_R.Key, StringComparer.Ordinal).Select(p_R => p_R.Value.FirstVariant.ReadAll());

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
        if (s_Visual == null)
            p_Log.WriteLine($"Warning: the game has no layers for the ground '{s_Asset.TrimEnd('.')}'. It is drawn as that of the template.");
        return new ImportedGround((int)(s_Tile.MaxX - s_Tile.MinX), (int)(2 * s_Tiles.Max(p_Tile => p_Tile.MaxX)), s_Tile.MinY, s_Tile.MaxY, Height,
            s_Visual == null ? null : Cover(p_Content, s_Visual, p_Shaders, p_Materials, p_Models, s_Tile, Height, p_Area), s_Visual == null ? [] : Decals(s_Visual, p_Shaders, p_Materials, p_Log).ToList(),
            Resources(ResourceType.VisualWater).Select(p_Data => Water(new WaterSurface(p_Data))).FirstOrDefault());
    }

    private static ImportedCover Cover(GameContent p_Content, VisualTerrain p_Visual, ShaderDatabase p_Shaders, MaterialReader p_Materials, ModelReader p_Models, Heightfield p_Heights,
        Func<double, double, double> p_Height, double[][] p_Area)
    {
        const float c_Grey = 0.18f;
        var s_Layered = GroundLayers.Of(p_Visual.Combinations);
        var s_Masked = s_Layered.SelectMany(p_C => p_C).Where(p_L => p_L.Mask >= 0).Select(p_L => p_L.Name).ToHashSet();
        var s_Combinations = s_Layered.Select(p_C => p_C.Select(p_L => p_L.Name).ToArray()).ToList();
        var s_Names = s_Combinations.SelectMany(p_C => p_C).Distinct().ToList();
        var s_Growth = GroundLayers.Grown(p_Visual.Combinations, s_Combinations);
        var s_Grown = new Dictionary<(string Layer, string Mesh), (GroundGrowth Growth, ImportedModel Model)>();
        var s_Layers = s_Names.Select(p_Name =>
        {
            var s_Texture = Texture(p_Visual, s_Combinations, p_Name, p_Shaders);
            var s_Kind = (s_Texture == null ? null : Kind(s_Texture[(s_Texture.LastIndexOf('/') + 1)..])) ?? Kind(p_Name) ?? GroundKind.Loose;
            return new ImportedLayer(p_Name, s_Masked.Contains(p_Name) ? s_Kind : Kind(p_Name) == GroundKind.Rock ? GroundKind.Rock : GroundKind.Base, s_Texture ?? Plain(p_Name, new Vector3(c_Grey)))
            {
                Growth = Growth(s_Growth.GetValueOrDefault(p_Name, []), p_Name, p_Models, s_Grown),
            };
        }).ToList();
        var s_Indices = s_Combinations.Select(p_C => p_C.Select(p_Name => s_Names.IndexOf(p_Name)).ToArray()).ToArray();

        var s_Tile = p_Visual.Tiles.MaxBy(p_T => p_T.Side)!;
        var s_Atlas = new GroundAtlas(p_Content.Resource(s_Tile.Atlas)?.Data ?? throw new BuildException(BuildError.Unsupported, $"The level has no '{s_Tile.Atlas}'."));
        var s_CellSize = (s_Tile.Max.X - (double)s_Tile.Min.X) / s_Tile.Side;
        var s_Finest = s_Tile.CellsPerMask.Where(p_S => p_S > 0).Select(p_S => (int)p_S).DefaultIfEmpty(c_MaskSide).Min();
        var s_Spacing = s_CellSize * s_Finest / c_MaskSide;
        var s_Drawings = p_Visual.Combinations.Select((p_C, i) =>
            !s_Tile.Combinations.Contains((byte)i) ? null : p_Shaders.Passes(p_C.Shader).Where(p_P => p_P.PixelShader.Constants.Any(p_L => p_L.Name.StartsWith("outdoorLight", StringComparison.Ordinal)))
                .MinBy(p_P => p_P.PixelShader.Constants.Count) is { } s_Pass
                ? Ground(s_Pass)
                : null).ToArray();
        // The database of a level can lack the shader of a few cells. The one with the most of their layers draws them.
        var s_Drawn = s_Layered.Select((p_Layers, i) => s_Drawings[i] != null || !s_Tile.Combinations.Contains((byte)i) ? i
            : Enumerable.Range(0, s_Layered.Count).Where(j => s_Drawings[j] != null).OrderBy(j => s_Combinations[j].Except(s_Combinations[i]).Count() + s_Combinations[i].Except(s_Combinations[j]).Count())
                .Select(j => (int?)j).FirstOrDefault() ?? throw new BuildException(BuildError.Unsupported, $"The ground is not lit by its shader {p_Visual.Combinations[i].Shader}.")).ToArray();
        return new ImportedCover(Painted(), s_Spacing, Shares, Color);

        GroundShader Ground(MaterialPass p_Pass) =>
            new(p_Pass, p_Materials.Load, p_Height, (x, z) => Viewer(p_Area, x, z), p_Heights.MaxY, p_Heights.MaxX - (double)p_Heights.MinX, p_Heights.Spacing, s_Spacing);

        // Each layer as the shaders of the source draw it at a place that has much of it.
        List<ImportedLayer> Painted()
        {
            const int c_Places = 96, c_Steep = 10, c_Tries = 16;
            const float c_Much = 0.6f, c_OtherHue = 0.3f;
            var s_Played = Places(p_Area.Min(p_C => p_C[0]), p_Area.Min(p_C => p_C[1]), p_Area.Max(p_C => p_C[0]), p_Area.Max(p_C => p_C[1]), (x, z) => LevelModeSetup.IsInside(p_Area, x, z));
            var s_All = Places(s_Tile.Min.X, s_Tile.Min.Z, s_Tile.Max.X, s_Tile.Max.Z, (_, _) => true);
            // The same layer can look otherwise far out. Rock is steepest there, and next to none may be where players are.
            var s_Places = s_Layers.Select((p_Layer, i) => p_Layer.Kind != GroundKind.Rock && s_Played[i].Any(p_P => p_P.Share >= c_Much) ? s_Played[i] : s_All[i]).ToList();

            List<(double X, double Z, float Share)>[] Places(double p_MinX, double p_MinZ, double p_MaxX, double p_MaxZ, Func<double, double, bool> p_IsIn)
            {
                var s_Found = s_Layers.Select(_ => new List<(double X, double Z, float Share)>()).ToArray();
                var s_Shares = new float[s_Layers.Count];
                for (var i = 0; i < c_Places * c_Places; i++)
                {
                    var (x, z) = (p_MinX + (i % c_Places + 0.5) * (p_MaxX - p_MinX) / c_Places, p_MinZ + (i / c_Places + 0.5) * (p_MaxZ - p_MinZ) / c_Places);
                    if (!p_IsIn(x, z))
                        continue;

                    Shares(x, z, s_Shares);
                    for (var s_Layer = 0; s_Layer < s_Shares.Length; s_Layer++)
                    {
                        if (s_Shares[s_Layer] > 0)
                            s_Found[s_Layer].Add((x, z, s_Shares[s_Layer]));
                    }
                }

                return s_Found;
            }

            var s_Spread = p_Shaders.Materials.Where(p_M => p_M.Contains("_mesh/", StringComparison.OrdinalIgnoreCase)).Order(StringComparer.Ordinal).ToList();

            // The plants take the colour of the ground from a picture that a shader of its own paints, often with other textures.
            var s_Pictures = new Dictionary<string, GroundShader?>(StringComparer.OrdinalIgnoreCase);
            GroundShader? Picture(string p_Shader)
            {
                if (!s_Pictures.TryGetValue(p_Shader, out var s_Known))
                    s_Pictures[p_Shader] = s_Known = p_Shader.Length > 0 && p_Shaders.Passes(p_Shader).FirstOrDefault() is { } s_Pass ? Ground(s_Pass) : null;
                return s_Known;
            }

            Vector3 Below(string p_Layer, string p_Mesh, List<(double X, double Z, float Share)> p_Where, Vector3 p_Color)
            {
                if (Picture(s_Grown[(p_Layer, p_Mesh)].Growth.ColorShader) is not { } s_Picture)
                    return p_Color;

                var s_Colors = p_Where.Select(p_P => s_Picture.Color(p_P.X, p_P.Z, [], true)).ToList();
                return s_Colors[ByUsual(s_Colors)[0]];
            }

            double Slope(double p_X, double p_Z) => new Vector2((float)(p_Height(p_X + 1, p_Z) - p_Height(p_X - 1, p_Z)), (float)(p_Height(p_X, p_Z + 1) - p_Height(p_X, p_Z - 1))).Length();

            ImportedGrowth Colored(ImportedGrowth p_Growth, string p_Layer, List<(double X, double Z, float Share)> p_Where, Vector3 p_Ground)
            {
                const float c_SameHue = 0.25f;
                var s_Passes = s_Spread.Where(p_M => p_M.Contains($"/{p_Growth.Name}/", StringComparison.OrdinalIgnoreCase)).SelectMany(p_Shaders.Passes);
                return p_Materials.GrowthColor(s_Passes, Below(p_Layer, p_Growth.Name, p_Where, p_Ground), s_Grown[(p_Layer, p_Growth.Name)].Model) is var (s_Color, s_IsGrounds)
                    ? p_Growth with { Color = s_Color, IsGroundColored = s_IsGrounds && ColorHue.Spread([s_Color], p_Ground) < c_SameHue } : p_Growth;
            }

            return s_Layers.Select((p_Layer, i) =>
            {
                if (s_Places[i].Count == 0)
                    return p_Layer;

                var s_Much = s_Places[i].Max(p_P => p_P.Share) * c_Much;
                var s_Rich = s_Places[i].Where(p_P => p_P.Share >= s_Much).ToList();
                if (p_Layer.Kind == GroundKind.Rock)
                    s_Rich = s_Rich.OrderByDescending(p_P => Slope(p_P.X, p_P.Z)).Take((s_Rich.Count + c_Steep - 1) / c_Steep).ToList();

                // Height and slope change the colour, so the place is one that looks like the most others. Where that has no texture, others may.
                var s_Seen = s_Rich.Select(p_P => Color(p_P.X, p_P.Z)).ToList();
                var s_Order = ByUsual(s_Seen);
                var s_Usual = s_Order.Select(p_I => s_Rich[p_I]).ToList();
                var s_Color = s_Seen[s_Order[0]];
                // Each place gets its colour by a tint of the picture. That of another hue turns brown spots in grass pink.
                var s_Hue = System.Math.Clamp(1 - ColorHue.Spread(s_Seen, s_Color) / c_OtherHue, 0, 1);
                var s_Painted = s_Usual.Where((_, p_I) => p_I % ((s_Usual.Count + c_Tries - 1) / c_Tries) == 0).Select(p_P =>
                {
                    var s_Masks = new float[c_MasksPerCell];
                    return Drawing(p_P.X, p_P.Z, s_Masks).Tile(p_P.X, p_P.Z, s_Masks, s_Hue, p_Name => Kind(p_Name[(p_Name.LastIndexOf('/') + 1)..]) == p_Layer.Kind);
                }).FirstOrDefault(p_Tile => p_Tile != null);
                return p_Layer with
                {
                    Growth = p_Layer.Growth.Select(p_G => Colored(p_G, p_Layer.Name, s_Rich, s_Color)).ToList(),
                    Texture = s_Painted is { } s_Tiled ? p_Materials.Draw($"{s_Tiled.Texture}#{p_Layer.Name}", s_Tiled.Picture) : Plain(p_Layer.Name, s_Color)
                };
            }).ToList();
        }

        string Plain(string p_Layer, Vector3 p_Color) => p_Materials.Draw($"plain#{p_Layer}", () => PaintedTexture.Create(4, 4, Enumerable.Repeat(new Vector4(p_Color, 1), 16).ToArray()));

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
            Span<float> s_Masks = stackalloc float[c_MasksPerCell];
            return Drawing(p_X, p_Z, s_Masks).Color(p_X, p_Z, s_Masks);
        }

        // The shader of a place, and the masks that it takes.
        GroundShader Drawing(double p_X, double p_Z, Span<float> p_Masks)
        {
            var (s_Cell, s_CellX, s_CellZ) = Cell(p_X, p_Z);
            int s_Own = s_Tile.Combinations[s_Cell];
            if (s_Drawn[s_Own] == s_Own)
            {
                for (var i = 0; i < p_Visual.Combinations[s_Own].MaskCount; i++)
                    p_Masks[i] = Mask(c_MasksPerCell * s_Cell + i, s_CellX, s_CellZ);
                return s_Drawings[s_Own]!;
            }

            foreach (var s_Layer in s_Layered[s_Drawn[s_Own]])
            {
                if (s_Layer.Mask >= 0)
                    p_Masks[s_Layer.Mask] = s_Layered[s_Own].FirstOrDefault(p_L => p_L.Name == s_Layer.Name) is { Name: not null, Mask: >= 0 } s_Same ? Mask(c_MasksPerCell * s_Cell + s_Same.Mask, s_CellX, s_CellZ) : 0;
            }

            return s_Drawings[s_Drawn[s_Own]]!;
        }

        void Shares(double p_X, double p_Z, float[] p_Shares)
        {
            Array.Clear(p_Shares);
            var (s_Cell, s_CellX, s_CellZ) = Cell(p_X, p_Z);
            var s_Present = s_Indices[s_Tile.Combinations[s_Cell]];
            var s_Of = s_Layered[s_Tile.Combinations[s_Cell]];
            var s_Left = 1f;
            for (var i = s_Present.Length - 1; i > 0; i--)
            {
                // The shaders put rock that has no mask where the ground is steep.
                var s_IsRock = s_Layers[s_Present[i]].Kind == GroundKind.Rock;
                if (s_Of[i].Mask < 0 && !s_IsRock)
                    continue;

                var s_Mask = s_Of[i].Mask >= 0 ? Mask(c_MasksPerCell * s_Cell + s_Of[i].Mask, s_CellX, s_CellZ) : Steepness(p_X, p_Z);
                p_Shares[s_Present[i]] = s_Left * s_Mask;
                s_Left *= 1 - s_Mask;
            }

            p_Shares[s_Present[0]] += s_Left;
        }

        // From nothing at 18 degrees to all of it at 28.
        float Steepness(double p_X, double p_Z)
        {
            const double c_Step = 2;
            const float c_From = 0.32f, c_To = 0.53f;
            var s_Slope = new Vector2((float)(p_Height(p_X + c_Step, p_Z) - p_Height(p_X - c_Step, p_Z)), (float)(p_Height(p_X, p_Z + c_Step) - p_Height(p_X, p_Z - c_Step))).Length() / (2 * (float)c_Step);
            return System.Math.Clamp((s_Slope - c_From) / (c_To - c_From), 0, 1);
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
    /// Where the ground at a place is seen from: from a few steps away in the area that is played in, and from the edge of it further
    /// out. Some layers have another colour right at the feet than from those few steps on, and others a darker one from far away.
    /// </summary>
    internal static (double X, double Z) Viewer(double[][] p_Area, double p_X, double p_Z) =>
        (System.Math.Clamp(p_X, p_Area.Min(p_C => p_C[0]), p_Area.Max(p_C => p_C[0])) + c_Steps, System.Math.Clamp(p_Z, p_Area.Min(p_C => p_C[1]), p_Area.Max(p_C => p_C[1])));

    /// <summary>The numbers of the colours, from the one that is the least different from all of them to the one that is the most different from it.</summary>
    internal static List<int> ByUsual(IReadOnlyList<Vector3> p_Colors)
    {
        const int c_Compared = 1024;
        // About as the eye sees them, as the brightest would count for the most otherwise.
        var s_Colors = p_Colors.Select(p_Color => Vector3.SquareRoot(Vector3.Max(p_Color, Vector3.Zero))).ToList();
        var s_Step = (s_Colors.Count + c_Compared - 1) / c_Compared;
        var s_Some = s_Colors.Where((_, i) => i % s_Step == 0).ToList();
        var s_Usual = s_Some.MinBy(p_Color => s_Some.Sum(p_Other => (double)(p_Other - p_Color).Length()));
        return Enumerable.Range(0, s_Colors.Count).OrderBy(i => (s_Colors[i] - s_Usual).LengthSquared()).ToList();
    }

    /// <summary>What is spread over a layer.</summary>
    private static List<ImportedGrowth> Growth(IReadOnlyList<GroundGrowth> p_Growth, string p_Layer, ModelReader p_Models, Dictionary<(string Layer, string Mesh), (GroundGrowth Growth, ImportedModel Model)> p_Grown)
    {
        return p_Growth.Where(p_G => p_G.Density > 0).Select(p_G =>
        {
            var s_Model = p_Models.Read(p_G.Mesh, null, p_G.Mesh.ToLowerInvariant(), null, null, null);
            var s_Points = s_Model?.Lods[0].SelectMany(p_S => p_S.Positions).ToList();
            if (s_Points is not { Count: > 0 })
                return null;

            var s_Name = p_G.Mesh[(p_G.Mesh.LastIndexOf('/') + 1)..];
            p_Grown.TryAdd((p_Layer, s_Name), (p_G, s_Model!));

            var s_Side = s_Points.Aggregate(Vector3.Max) - s_Points.Aggregate(Vector3.Min);
            var s_Size = System.Math.Max(s_Side.X, System.Math.Max(s_Side.Y, s_Side.Z));
            return new ImportedGrowth(s_Name, p_G.Density, p_G.MinMask, p_G.MaxMask, s_Size * p_G.MinScale.X, s_Size * p_G.MaxScale.X) { Height = s_Side.Y / s_Size };
        }).OfType<ImportedGrowth>().ToList();
    }

    private static GroundKind? Kind(string p_Name) =>
        s_Kinds.Where(p_K => p_Name.Contains(p_K.Word, StringComparison.OrdinalIgnoreCase)).Select(p_K => (GroundKind?)p_K.Kind).FirstOrDefault();

    /// <summary>The texture with the colour of a layer: the first of the shader that draws it alone, or else the first that it brings to other layers.</summary>
    /// <returns>None for a layer that only has textures of others, or masks.</returns>
    private static string? Texture(VisualTerrain p_Visual, List<string[]> p_Layers, string p_Layer, ShaderDatabase p_Shaders)
    {
        IEnumerable<string> Textures(int p_Combination) => ShaderTextures(p_Shaders, p_Visual.Combinations[p_Combination].Shader);

        var s_With = Enumerable.Range(0, p_Layers.Count).Where(i => p_Layers[i].Contains(p_Layer)).OrderBy(i => p_Layers[i].Length).ToList();
        foreach (var i in s_With)
        {
            if (p_Layers[i].Length == 1 && Textures(i).FirstOrDefault(IsColor) is { } s_Alone)
                return s_Alone;

            var s_Rest = p_Layers.FindIndex(p_L => p_L.SequenceEqual(p_Layers[i].Where(p_Name => p_Name != p_Layer)));
            if (s_Rest >= 0 && Textures(i).Except(Textures(s_Rest)).FirstOrDefault(IsColor) is { } s_Added)
                return s_Added;
        }

        // One that brings no texture of its own is drawn with that of another. The rarest of those it always has is the most likely.
        return s_With.Select(i => Textures(i).Where(IsColor)).Aggregate((p_A, p_B) => p_A.Intersect(p_B).ToList())
                   .MinBy(p_T => Enumerable.Range(0, p_Layers.Count).Count(i => !p_Layers[i].Contains(p_Layer) && Textures(i).Contains(p_T)));
    }

    /// <summary>The textures end with what they are: a color, a normal or masks. Some have no such end.</summary>
    private static bool IsColor(string p_Texture) => !p_Texture.Contains("occlusion", StringComparison.OrdinalIgnoreCase) && !p_Texture.Contains("mask", StringComparison.OrdinalIgnoreCase) && !new[] { "_N", "_RGBM", "_M", "_OCC" }.Any(p_End => p_Texture.EndsWith(p_End, StringComparison.OrdinalIgnoreCase));

    /// <summary>The textures of the pass that has the most, in the order of their registers.</summary>
    private static IEnumerable<string> ShaderTextures(ShaderDatabase p_Shaders, string p_Shader) =>
        p_Shaders.Passes(p_Shader).Select(p_P => p_P.Textures.OrderBy(p_T => p_T.Key).Select(p_T => p_T.Value).ToList()).MaxBy(p_T => p_T.Count) ?? [];

    private static IEnumerable<ImportedDecal> Decals(VisualTerrain p_Visual, ShaderDatabase p_Shaders, MaterialReader p_Materials, TextWriter p_Log)
    {
        foreach (var s_Same in p_Visual.Decals.GroupBy(p_D => p_D.Shader))
        {
            var s_Name = s_Same.Key[(s_Same.Key.LastIndexOf('/') + 1)..];
            bool Has(params string[] p_Words) => p_Words.Any(p_Word => s_Name.Contains(p_Word, StringComparison.OrdinalIgnoreCase));
            var s_Kind = Has("Line", "QuadDecal") ? DecalKind.Mark : Has("Dirt", "Gravel", "Tracks", "Snow") ? DecalKind.DirtRoad : Has("Asphalt", "Tarmac", "Road") ? DecalKind.PavedRoad : DecalKind.Mark;
            if (RoadShader.Of(p_Shaders, s_Same.Key, p_Materials.Load, s_Kind != DecalKind.Mark || Has("Line")) is not { } s_Shader)
            {
                p_Log.WriteLine($"Left out {s_Same.Count()} ground marks that the game does not draw: {s_Name}");
                continue;
            }

            var s_Texture = p_Materials.Draw(s_Same.Key, s_Shader.Picture);
            foreach (var s_Decal in s_Same)
            {
                static bool IsSet(GroundDecalVertex p_Vertex) => float.IsFinite(p_Vertex.Position.LengthSquared() + p_Vertex.TexCoord.LengthSquared()) && Half.IsFinite(p_Vertex.Opacity);
                yield return new ImportedDecal(s_Kind, s_Texture,
                    s_Decal.Vertices.Select(p_V => new ImportedDecalVertex(p_V.Position, p_V.TexCoord with { Y = p_V.TexCoord.Y * s_Shader.Repeat }, System.Math.Clamp((float)p_V.Opacity, 0, 1))).ToArray(),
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
