using System.Numerics;
using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Math;
using RimeLib.Terrain.Resources;
using RimeLib.Texture.Frostbite2_0;
using RimeLib.Texture.Images;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <summary>
/// Draws the ground of another engine's level with the layers of the level that new levels have their terrain from,
/// Operation Firestorm. The layers get textures of the source, and a tint gives the ground the colours of the source where
/// one layer stands for several.
/// </summary>
sealed class GroundImport(IEngineMounter p_Mounter, ImportedLevel? p_Source, string p_Folder, BundleBuilder p_Bundle, TextWriter p_Log)
{
    ImportedLevel p_Level => p_Source ?? throw new InvalidOperationException("Only water can be made without a level.");

    const string c_Textures = "Levels/MP_012/Terrain/Textures/";
    const string c_Sand = c_Textures + "T_Sand_02_D", c_Shrub = c_Textures + "T_Shrub_01_D", c_Rock = c_Textures + "T_Rock_01_D";
    const string c_LooseSand = c_Textures + "T_Sand_03_D", c_Distance = c_Textures + "T_Sand_Distance_01_D", c_Asphalt = "Levels/MP_007/Textures/MP_007_Asphalt01_D";

    /// <summary>
    /// The dirt road of Kharg Island. Its shader shows its texture as it is, with the light of the ground below. Those of the
    /// template's roads have a normal that lies along the ground, so that their light comes from the side: roads are black
    /// where the sun is on the other one.
    /// </summary>
    const string c_RoadShader = "Levels/MP_018/Terrain/Shaders/MP018_DirtRoad", c_Road = "Levels/MP_018/Terrain/Textures/MP018_DirtRoad_01_D";

    /// <summary>The sea of Kharg Island. Its shader takes how solid it is and its foam from a texture that lies over that level once.</summary>
    const string c_Water = "Levels/MP_018/Terrain/Shaders/Water", c_WaterMask = "Levels/MP_018/Terrain/Textures/MaskCircle";
    const byte c_WaterFoam = 200;

    /// <summary>What the shaders multiply the layers by that take only the brightness of their texture, and the grass.</summary>
    static readonly Vector3 s_BaseTint = new(0.789f, 0.707f, 0.617f), s_LooseTint = new(1.218f, 0.981f, 0.738f), s_PavedTint = new(0.75f, 0.718f, 0.836f);
    const float c_GrassTint = 0.666f;

    /// <summary>
    /// The masks that thin out what grows and mix the colours of the lowest layer: one tiled, the other once over the level. They
    /// follow the dunes of Operation Firestorm, so other levels get plain ones: plants wherever their layer is, and one colour.
    /// </summary>
    const string c_TiledMask = c_Textures + "T_RGBM", c_LevelMask = c_Textures + "T_RGBMask";

    /// <summary>Rock is only drawn where the up part of the normal is less than the first, and all of it a little below.</summary>
    const float c_RockSlope = 0.9187f, c_RockSharpness = 18;

    /// <summary>How often the picture of the lowest layer from afar has its texture along a side. It covers 71 m.</summary>
    const int c_FarRepeat = 8;

    /// <summary>A mask that is nearly nothing or nearly all of a place is made that, for a layer costs memory wherever it has any.</summary>
    const float c_Faint = 0.03f;

    const float c_TintMin = 0.03f;

    /// <summary>The part of a road's strip in the texture that goes on on each side.</summary>
    const float c_RoadMargin = 1 / 32f;

    /// <summary>The layer of the template for each kind. One with a higher number lies over the others.</summary>
    static readonly (GroundKind Kind, int Layer)[] s_Layers = [(GroundKind.Rock, 1), (GroundKind.Loose, 2), (GroundKind.Grass, 3), (GroundKind.Paved, 5)];

    /// <summary>A mesh of the game that is spread for one of the source.</summary>
    /// <param name="Size">How high it is, and the longest side for a stone.</param>
    /// <param name="Density">The most of them that a layer may have.</param>
    /// <param name="Color">What the shader makes of the mean of the texture and of the ground.</param>
    /// <param name="IsLinear">Whether the shader takes the texture as it is. The others square it.</param>
    internal sealed record StandIn(string Mesh, float Size, float Density, string Texture, Func<Vector3, Vector3, Vector3> Color, bool IsGrey = false, bool IsLinear = false)
    {
        public bool IsStone => this == s_Stone;
    }

    /// <summary>The grass that the template spreads. It is not used itself, as its shader makes any texture yellow.</summary>
    const string c_TemplateGrass = c_Scattered + "meshes/mp_012_desertgrass_01_mesh";

    /// <summary>Another grass of the template, whose shader shows the texture as it is.</summary>
    static readonly StandIn s_Grass = new(c_Scattered + "meshes/mp_012_deadgrass_01_mesh", 0.41f, 1.25f, c_Scattered + "textures/mp_012_deadgrass_01", (p_Texture, _) => Squared(p_Texture));

    /// <summary>The bush that the template spreads, which takes some of its colour from the ground below.</summary>
    static readonly StandIn s_Bush = new(c_Scattered + "meshes/mp_012_desertbush_01_mesh", 0.48f, 0.3f, c_Scattered + "textures/mp_012_desertbush_01",
        (p_Texture, p_Ground) => Squared(p_Texture * (new Vector3(0.515f) + 0.97f * Vector3.SquareRoot(p_Ground))));

    static readonly StandIn s_Stone = new(c_Scattered + "meshes/mp_012_desertrock_03_mesh", 1.12f, 0.2f, c_Scattered + "textures/mp_012_desertrock_01", (p_Texture, _) => p_Texture);

    /// <summary>The grass of the subway level, high and low. It has the colour of the ground below, as most of what the source spreads.</summary>
    static readonly StandIn s_HighBlades = new(c_Blades + "meshes/mp_subway_grass_01_mesh", 0.41f, 1.25f, c_Blades + "textures/grass_01_d", (p_Texture, p_Ground) => 2 * p_Texture.Y * p_Ground, true, true),
        s_LowBlades = s_HighBlades with { Mesh = c_Blades + "meshes/mp_subway_grass_02_mesh", Size = 0.29f, Density = 2 };

    static readonly StandIn[] s_StandIns = [s_Grass, s_Bush, s_Stone, s_HighBlades, s_LowBlades];
    static readonly string[] s_GrassWords = ["grass", "weed"], s_PlantWords = ["fern", "leaf", "plant", "bush", "flower", "shrub", "mix"], s_StoneWords = ["concrete", "brick", "rock", "stone", "rubble"];
    const string c_Blades = "levels/mp_subway/messscattering/";
    const string c_Scattered = "levels/mp_012/scattermeshes/";

    /// <summary>The layers of the template that something grows on. The others cannot get anything.</summary>
    static readonly int[] s_Fertile = [0, 2, 3];

    public LevelGround Write()
    {
        var s_Ground = p_Level.Ground;
        var s_Result = (s_Ground.Water is { } s_Water ? Watered(s_Water) : LevelGround.None with { Textures = p_Folder + "/Textures" }) with { Decals = Decals() };
        if (s_Result.Decals.Count > 0)
            s_Result = s_Result with { Shaders = [..s_Result.Shaders, c_RoadShader.ToLowerInvariant()] };
        return s_Ground.Cover is { } s_Cover ? Covered(s_Cover, s_Result) : s_Result;
    }

    /// <summary>Ground that has nothing but water of its own.</summary>
    public LevelGround Watered(ImportedWater p_Water)
    {
        Add(c_WaterMask, Solid(byte.MaxValue, c_WaterFoam, 0));
        return LevelGround.None with
        {
            Water = new GroundWater(c_Water, p_Water.Height, p_Water.Vertices, p_Water.Indices), Textures = p_Folder + "/Textures", Shaders = [c_Water.ToLowerInvariant()],
        };
    }

    LevelGround Covered(ImportedCover p_Cover, LevelGround p_Ground)
    {
        var s_Side = (int)System.Math.Round(p_Level.Ground.Size / p_Cover.Spacing);
        var s_First = (p_Cover.Spacing - p_Level.Ground.Size) / 2;
        var s_Masks = s_Layers.ToDictionary(p_L => p_L.Layer, _ => new TerrainImage
        {
            Width = s_Side, Height = s_Side, MinX = s_First, MinZ = s_First, Spacing = p_Cover.Spacing, Samples = new byte[s_Side * s_Side]
        });

        p_Cover = p_Cover with { Layers = p_Cover.Layers.Zip(Kinds(p_Cover, s_Side, s_First), (p_L, p_K) => p_L with { Kind = p_K }).ToList() };
        var s_Rows = new (double InArea, double All)[s_Side][];
        Parallel.For(0, s_Side, z =>
        {
            var s_Shares = new float[p_Cover.Layers.Count];
            var s_Row = new (double InArea, double All)[s_Shares.Length];
            for (var x = 0; x < s_Side; x++)
            {
                var (s_X, s_Z) = (s_First + x * p_Cover.Spacing, s_First + z * p_Cover.Spacing);
                p_Cover.Shares(s_X, s_Z, s_Shares);
                var s_Left = 1f;
                foreach (var (s_Kind, s_Layer) in s_Layers.Reverse())
                {
                    // What a higher layer covers does not matter for the ones below it.
                    var s_Mask = s_Left < c_Faint || s_Kind == GroundKind.Rock && Up(s_X, s_Z) > c_RockSlope ? 0 : Share(p_Cover, s_Shares, s_Kind) / s_Left;
                    s_Mask = s_Mask < c_Faint ? 0 : s_Mask > 1 - c_Faint ? 1 : s_Mask;
                    s_Masks[s_Layer].Samples[z * s_Side + x] = (byte)MathF.Round(s_Mask * byte.MaxValue);
                    s_Left *= 1 - s_Mask;
                }

                var s_IsPlayed = LevelModeSetup.IsInside(p_Level.Setup.Area, s_X, s_Z);
                for (var i = 0; i < s_Row.Length; i++)
                    s_Row[i] = (s_Row[i].InArea + (s_IsPlayed ? s_Shares[i] : 0), s_Row[i].All + s_Shares[i]);
            }

            s_Rows[z] = s_Row;
        });

        // One row after another: a sum in the order that the rows are ready in differs from run to run.
        var s_Totals = p_Cover.Layers.Select((_, i) => (InArea: s_Rows.Sum(p_Row => p_Row[i].InArea), All: s_Rows.Sum(p_Row => p_Row[i].All))).ToArray();
        var s_Played = System.Math.Max(s_Totals.Sum(p_T => p_T.InArea), 1);
        string Part(int p_Layer) => $"{s_Totals[p_Layer].InArea / s_Played:0.0%} ({s_Totals[p_Layer].All / s_Side / s_Side:0.0%} with the land around)";

        var s_Colors = p_Cover.Layers.Select(p_L => Mean(p_Level.Texture(p_L.Texture))).ToArray();
        p_Log.WriteLine("Ground: " + string.Join(", ", p_Cover.Layers.Select((p_L, i) => $"{p_L.Name} {Part(i)} as {p_L.Kind} of {p_L.Texture[(p_L.Texture.LastIndexOf('/') + 1)..]}")));

        int Main(Func<GroundKind, bool> p_IsKind) => MostUsed(s_Totals, i => p_IsKind(p_Cover.Layers[i].Kind));
        Vector3 Replace(int p_Layer, string p_Stock)
        {
            if (p_Layer < 0)
                return Mean(Stock(p_Stock));

            Add(p_Stock, Colored(p_Level.Texture(p_Cover.Layers[p_Layer].Texture)));
            return s_Colors[p_Layer];
        }

        // Rock without a mask is all of the ground in some places, and what is not steep there needs another layer.
        var s_BaseLayer = Main(p_K => p_K == GroundKind.Base) is >= 0 and var s_Lowest ? s_Lowest : Main(p_K => p_K != GroundKind.Rock) is >= 0 and var s_Other ? s_Other : Main(_ => true);
        var s_Base = Replace(s_BaseLayer, c_Sand);
        Replace(Main(p_K => p_K == GroundKind.Grass) is >= 0 and var s_GrassLayer ? s_GrassLayer : s_BaseLayer, c_Shrub);
        var s_Rock = Replace(Main(p_K => p_K == GroundKind.Rock), c_Rock);
        var s_Mains = s_Layers.Select(p_L => (p_L.Layer, Main: Main(p_K => p_K == p_L.Kind))).Prepend((Layer: 0, Main: s_BaseLayer)).Where(p_L => p_L.Main >= 0 && s_Fertile.Contains(p_L.Layer)).ToList();
        var s_Growing = s_Mains.Select(p_L => (p_L.Layer, Growth: Growth(p_Cover.Layers[p_L.Main]))).Where(p_L => p_L.Growth.Count > 0)
            .ToDictionary(p_L => p_L.Layer, p_L => (IReadOnlyList<TerrainGrowth>)p_L.Growth);
        foreach (var (i, s_Layer) in p_Cover.Layers.Index().Where(p_L => s_Mains.All(p_M => p_M.Main != p_L.Index) && p_L.Item.Growth.Any(p_G => For(p_G) != null)))
        {
            // The layers that become one have one mask, so what grows on the most used is on all of them.
            var s_Same = s_Mains.Where(p_M => p_Cover.Layers[p_M.Main].Kind == s_Layer.Kind).Select(p_M => p_Cover.Layers[p_M.Main].Name).FirstOrDefault();
            p_Log.WriteLine($"Left out what grows on {s_Layer.Name}, {Part(i)} of the ground, {(s_Same == null ? "where nothing can grow" : $"which gets that of {s_Same}")}: {string.Join(", ", s_Layer.Growth.Select(p_G => p_G.Name))}");
        }

        PaintGrowth(s_Mains.OrderByDescending(p_M => s_Totals[p_M.Main].InArea).ThenByDescending(p_M => s_Totals[p_M.Main].All).Select(p_M => (p_Cover.Layers[p_M.Main], s_Colors[p_M.Main])).ToList());
        var s_Paved = Replace(Main(p_K => p_K == GroundKind.Paved), c_Asphalt).Y * s_PavedTint;
        if (s_BaseLayer >= 0)
            Add(c_Distance, Repeated(p_Level.Texture(p_Cover.Layers[s_BaseLayer].Texture), c_FarRepeat));

        Add(c_LevelMask, Solid(byte.MaxValue, 0, 0));
        Add(c_TiledMask, Solid(0, byte.MaxValue, 0));

        // The shader makes the loose sand more red than its texture, so it gets the brightness of the lowest layer and the tint does the rest.
        var s_LooseTexture = Main(p_K => p_K == GroundKind.Loose) is >= 0 and var s_LooseLayer ? p_Level.Texture(p_Cover.Layers[s_LooseLayer].Texture) : Stock(c_LooseSand);
        var s_LooseBrightness = Vector3.Dot(s_Base / s_BaseTint, Vector3.One) / 3;
        Add(c_LooseSand, Tinted(s_LooseTexture, new Vector3(s_LooseBrightness / Mean(s_LooseTexture).Y)));
        var s_Loose = s_LooseBrightness * s_LooseTint;

        var s_Half = p_Level.Ground.Size / 2f;

        Vector3 Tint(double p_X, double p_Z)
        {
            var s_Shares = new float[p_Cover.Layers.Count];
            p_Cover.Shares(p_X, p_Z, s_Shares);
            var s_Target = p_Cover.Color?.Invoke(p_X, p_Z) ?? Vector3.Zero;
            for (var i = 0; p_Cover.Color == null && i < s_Shares.Length; i++)
                s_Target += s_Shares[i] * s_Colors[i];

            // The ground around the area has the lowest layer alone.
            var s_IsInside = System.Math.Max(System.Math.Abs(p_X), System.Math.Abs(p_Z)) < s_Half;
            float Of(GroundKind p_Kind) => s_IsInside ? Share(p_Cover, s_Shares, p_Kind) : 0;
            var s_RockShare = Of(GroundKind.Rock);
            if (s_RockShare > 0)
                s_RockShare *= System.Math.Clamp((c_RockSlope - Up(p_X, p_Z)) * c_RockSharpness, 0, 1);
            var (s_LooseShare, s_Grass, s_PavedShare) = (Of(GroundKind.Loose), Of(GroundKind.Grass), Of(GroundKind.Paved));

            // The tint is squared in the lowest layer and the grass.
            var a = 4 * ((1 - s_RockShare - s_LooseShare - s_Grass - s_PavedShare) * s_Base + s_Grass * c_GrassTint * s_Base);
            var b = 2 * (s_RockShare * s_Rock + s_LooseShare * s_Loose + s_PavedShare * s_Paved);
            float Solve(float p_A, float p_B, float p_Target) =>
                System.Math.Clamp(p_A < 1e-4f ? p_Target / p_B : (MathF.Sqrt(p_B * p_B + 4 * p_A * p_Target) - p_B) / (2 * p_A), c_TintMin, 1);
            return new Vector3(Solve(a.X, b.X, s_Target.X), Solve(a.Y, b.Y, s_Target.Y), Solve(a.Z, b.Z, s_Target.Z));
        }

        return p_Ground with
        {
            Masks = s_Masks.Where(p_M => p_M.Value.Samples.AsSpan().ContainsAnyExcept((byte)0)).ToDictionary(),
            Growth = s_Growing, Color = Tint, ColorSpacing = p_Cover.Spacing, Area = [-s_Half, -s_Half, s_Half, s_Half],
        };
    }

    /// <summary>
    /// The kinds of the layers. Those of one kind become one layer, which has the plants of the most used of them. Where the
    /// source has no layer of a kind on which something can grow, that is for one with plants that would be lost or be on others too.
    /// </summary>
    GroundKind[] Kinds(ImportedCover p_Cover, int p_Side, double p_First)
    {
        // Every few places are enough for how much there is of each.
        const int c_Step = 4;
        var s_Rows = new double[(p_Side + c_Step - 1) / c_Step][];
        Parallel.For(0, s_Rows.Length, z =>
        {
            var (s_Shares, s_Row) = (new float[p_Cover.Layers.Count], new double[p_Cover.Layers.Count]);
            for (var x = 0; x < p_Side; x += c_Step)
            {
                var (s_X, s_Z) = (p_First + x * p_Cover.Spacing, p_First + c_Step * z * p_Cover.Spacing);
                if (!LevelModeSetup.IsInside(p_Level.Setup.Area, s_X, s_Z))
                    continue;

                p_Cover.Shares(s_X, s_Z, s_Shares);
                for (var i = 0; i < s_Row.Length; i++)
                    s_Row[i] += s_Shares[i];
            }

            s_Rows[z] = s_Row;
        });

        // Any grass is better than none.
        float Of(ImportedLayer p_Layer, params StandIn[] p_Meshes) => p_Meshes.Sum(p_S => System.Math.Min(p_Layer.Growth.Where(p_G => For(p_G) == p_S).Sum(p_G => p_G.Density), p_S.Density));
        var s_Grown = p_Cover.Layers.Select(p_L => new[] { Of(p_L, s_Grass, s_HighBlades, s_LowBlades), Of(p_L, s_Bush), Of(p_L, s_Stone) }).ToArray();
        return Kinds(p_Cover.Layers.Select(p_L => p_L.Kind).ToArray(), p_Cover.Layers.Select((_, i) => s_Rows.Sum(p_Row => p_Row[i])).ToArray(), s_Grown);
    }

    /// <param name="p_Areas">How much of the area that is played in has each layer.</param>
    /// <param name="p_Grown">How much grass, how many bushes and how many stones are on each layer.</param>
    internal static GroundKind[] Kinds(IReadOnlyList<GroundKind> p_Kinds, IReadOnlyList<double> p_Areas, IReadOnlyList<float[]> p_Grown)
    {
        // A layer keeps its kind unless that puts right what grows on a part of the area.
        const double c_Least = 0.001;
        GroundKind[] s_Fertile = [GroundKind.Base, GroundKind.Loose, GroundKind.Grass];
        var s_Kinds = p_Kinds.ToArray();
        // The others with the same plants follow the first that goes to a kind that is free. Then those that others give their texture go where their plants are.
        foreach (var (s_To, s_IsFree) in s_Fertile.Where(p_K => p_K != GroundKind.Base && !p_Kinds.Contains(p_K)).Select(p_K => (p_K, true)).Concat(s_Fertile.Select(p_K => (p_K, false))))
        {
            while (Enumerable.Range(0, s_Kinds.Length).Where(i => p_Grown[i].Any(p_G => p_G > 0) && s_Fertile.Contains(s_Kinds[i]) && s_Kinds[i] != s_To && (s_IsFree ? s_Kinds.Count(p_K => p_K == s_Kinds[i]) > 1 : Main(s_Kinds, i) != i))
                       .Select(i => (Layer: i, Wrong: Wrong(With(i, s_To)))).OrderBy(p_M => p_M.Wrong).Select(p_M => ((int Layer, double Wrong)?)p_M).FirstOrDefault() is var (s_Layer, s_Wrong)
                   && s_Wrong < Wrong(s_Kinds) - c_Least * p_Areas.Sum())
                s_Kinds = With(s_Layer, s_To);
        }

        return s_Kinds;

        GroundKind[] With(int p_Layer, GroundKind p_Kind) => s_Kinds.Select((p_K, i) => i == p_Layer ? p_Kind : p_K).ToArray();

        int Main(GroundKind[] p_To, int p_Layer) => MostUsed(p_Areas.Select(p_A => (p_A, 0d)).ToArray(), i => p_To[i] == p_To[p_Layer]);

        double Wrong(GroundKind[] p_To) => Enumerable.Range(0, p_To.Length).Where(i => s_Fertile.Contains(p_To[i]))
            .Sum(i => p_Areas[i] * p_Grown[i].Zip(p_Grown[Main(p_To, i)], (p_Own, p_Gets) => System.Math.Abs((double)p_Own - p_Gets)).Sum());
    }

    /// <summary>Each kind of what grows on a layer as one mesh, as large as the most frequent one.</summary>
    List<TerrainGrowth> Growth(ImportedLayer p_Layer)
    {
        var s_Result = new List<TerrainGrowth>();
        foreach (var s_StandIn in s_StandIns)
        {
            var s_Kind = p_Layer.Growth.Where(p_G => For(p_G) == s_StandIn).OrderByDescending(p_G => p_G.Density).ToList();
            if (s_Kind.Count == 0)
                continue;

            // Plants are as high as in the source. By the longest side, one that lies flat on the ground would become a tall bush.
            var s_Main = s_Kind[0];
            var s_Scale = (s_StandIn.IsStone ? 1 : s_Main.Height) / s_StandIn.Size;
            s_Result.Add(new TerrainGrowth(s_StandIn.Mesh, System.Math.Min(s_Kind.Sum(p_G => p_G.Density), s_StandIn.Density), s_Main.MinMask, s_Main.MaxMask, s_Main.MinSize * s_Scale, s_Main.MaxSize * s_Scale)
            {
                Like = s_StandIn == s_Grass || s_StandIn.Mesh.StartsWith(c_Blades, StringComparison.Ordinal) ? c_TemplateGrass : null,
            });
        }

        if (s_Result.Count > 0)
            p_Log.WriteLine($"On {p_Layer.Name}: " + string.Join(", ", s_Result.Select(p_G => $"{p_G.Density:0.##} per square metre of {p_G.Mesh[(p_G.Mesh.LastIndexOf('/') + 1)..]} at {p_G.MinScale:0.##} to {p_G.MaxScale:0.##}, where it is {p_G.MinMask:0.##} to {p_G.MaxMask:0.##}")));
        return s_Result;
    }

    /// <summary>The mesh for one of the source, by its name, its colour and its height.</summary>
    internal static StandIn? For(ImportedGrowth p_Growth)
    {
        // Between the heights of the two meshes of blades, for their sides.
        const float c_Low = 0.43f;
        bool Is(string[] p_Words) => p_Words.Any(p_W => p_Growth.Name.Contains(p_W, StringComparison.OrdinalIgnoreCase));
        var s_Grown = Is(s_GrassWords) ? s_Grass : Is(s_PlantWords) ? s_Bush : null;
        return s_Grown == null ? Is(s_StoneWords) ? s_Stone : null : !p_Growth.IsGroundColored ? s_Grown : p_Growth.Height < c_Low ? s_LowBlades : s_HighBlades;
    }

    /// <summary>Gives the textures of what is spread the brightness that it has in the source, and the bush and the stones its colour too.</summary>
    /// <param name="p_Layers">The layers with their colours, the most used first. It is the one that counts, as there is one texture for all.</param>
    void PaintGrowth(IReadOnlyList<(ImportedLayer Layer, Vector3 Color)> p_Layers)
    {
        foreach (var s_StandIn in s_StandIns.DistinctBy(p_S => p_S.Texture))
        {
            var (s_Grown, s_Ground) = p_Layers.Select(p_L => (Growth: p_L.Layer.Growth.Where(p_G => For(p_G)?.Texture == s_StandIn.Texture).MaxBy(p_G => p_G.Density), p_L.Color)).FirstOrDefault(p_L => p_L.Growth != null);
            if (s_Grown?.Color is not { } s_Target)
                continue;

            var s_Stock = Stock(s_StandIn.Texture);
            var s_Drawn = s_StandIn.Color(SolidMean(s_Stock), s_Ground);
            var s_Factor = GrowthFactor(s_Drawn, s_Target, s_StandIn.IsGrey);
            p_Log.WriteLine($"{s_Grown.Name} is {s_Target.X:0.000} {s_Target.Y:0.000} {s_Target.Z:0.000} on ground of {s_Ground.X:0.000} {s_Ground.Y:0.000} {s_Ground.Z:0.000}, and its mesh of the game {s_Drawn.X:0.000} {s_Drawn.Y:0.000} {s_Drawn.Z:0.000}.");
            Add(s_StandIn.Texture, Scaled(s_Stock, s_StandIn.IsLinear || (s_Stock.Options & TextureOptions.SrgbGamma) != 0 ? s_Factor : Vector3.SquareRoot(s_Factor)));
        }
    }

    /// <summary>What a colour has to be multiplied by for another one, or for no more than its brightness.</summary>
    internal static Vector3 GrowthFactor(Vector3 p_Drawn, Vector3 p_Target, bool p_IsGrey)
    {
        const float c_Least = 1e-3f;
        var s_Luminance = new Vector3(0.2126f, 0.7152f, 0.0722f);
        return p_IsGrey ? new Vector3(Vector3.Dot(p_Target, s_Luminance) / MathF.Max(Vector3.Dot(p_Drawn, s_Luminance), c_Least)) : p_Target / Vector3.Max(p_Drawn, new Vector3(c_Least));
    }

    static Vector3 Squared(Vector3 p_Value) => p_Value * p_Value;

    /// <summary>The mean of a texture where it is not a hole: linear for one of sRGB colours, as it is for another.</summary>
    static Vector3 SolidMean(TextureImage p_Image)
    {
        const float c_Cut = 0.4f;
        var s_IsColor = (p_Image.Options & TextureOptions.SrgbGamma) != 0;
        var s_Sum = Average(new TextureSampler(p_Image), (p_S, u, v) => (s_IsColor ? p_S.Linear(u, v) : p_S.Raw(u, v)) is var s_Texel && s_Texel.W >= c_Cut ? s_Texel with { W = 1 } : Vector4.Zero);
        return new Vector3(s_Sum.X, s_Sum.Y, s_Sum.Z) / s_Sum.W;
    }

    /// <summary>A texture with each of its mip levels multiplied by a colour, linear for one of sRGB colours. The levels keep what they have of the holes.</summary>
    internal static TextureImage Scaled(TextureImage p_Image, Vector3 p_Factor)
    {
        var s_IsColor = (p_Image.Options & TextureOptions.SrgbGamma) != 0;
        var s_Result = p_Image.Copy();
        s_Result.Format = TexturePixelFormat.Argb8888;
        var s_Values = Enumerable.Range(0, 3).Select(p_C => Enumerable.Range(0, 256).Select(i =>
            s_IsColor ? ImageImport.Srgb(ImageImport.Linear(i / 255f) * p_Factor[p_C]) : (byte)MathF.Round(MathF.Min(i * p_Factor[p_C], byte.MaxValue))).ToArray()).ToArray();
        s_Result.Data = Enumerable.Range(0, p_Image.MipCount).SelectMany(p_Mip =>
        {
            var s_Texels = TextureTexels.Decode(p_Image, p_Mip)!;
            for (var i = 0; i < s_Texels.Length; i++)
                s_Texels[i] = (i & 3) == 3 ? s_Texels[i] : s_Values[i & 3][s_Texels[i]];
            return s_Texels;
        }).ToArray();
        ImageImport.Compress(s_Result);
        return s_Result;
    }

    /// <summary>
    /// The layer that gives those like it its texture and what grows on it: the one with the most of the area that is played in.
    /// The land to the horizon is larger, and often has a layer of one plain colour.
    /// </summary>
    internal static int MostUsed(IReadOnlyList<(double InArea, double All)> p_Totals, Func<int, bool> p_IsLike) =>
        Enumerable.Range(0, p_Totals.Count).Where(p_IsLike).OrderByDescending(i => p_Totals[i].InArea).ThenByDescending(i => p_Totals[i].All).FirstOrDefault(-1);

    static float Share(ImportedCover p_Cover, float[] p_Shares, GroundKind p_Kind)
    {
        var s_Sum = 0f;
        for (var i = 0; i < p_Shares.Length; i++)
            s_Sum += p_Cover.Layers[i].Kind == p_Kind ? p_Shares[i] : 0;
        return s_Sum;
    }

    /// <summary>The up part of the normal of the ground.</summary>
    float Up(double p_X, double p_Z)
    {
        const double c_Step = 2;
        double Slope(double p_StepX, double p_StepZ) =>
            (p_Level.Ground.Height(p_X + p_StepX, p_Z + p_StepZ) - p_Level.Ground.Height(p_X - p_StepX, p_Z - p_StepZ)) / (2 * c_Step);
        var (x, z) = (Slope(c_Step, 0), Slope(0, c_Step));
        return (float)(1 / System.Math.Sqrt(1 + x * x + z * z));
    }

    List<GroundDecals> Decals()
    {
        // One shader draws all roads. It has one texture, so theirs lie side by side in it: each keeps its own along the road.
        const int c_MaxSide = 4096, c_Side = 1024;
        var s_Names = p_Level.Ground.Decals.Select(p_D => p_D.Texture).Distinct().ToList();
        if (s_Names.Count == 0)
            return [];

        var s_Count = (int)BitOperations.RoundUpToPowerOf2((uint)s_Names.Count);
        var s_Width = System.Math.Min(c_Side, c_MaxSide / s_Count);
        var s_Textures = s_Names.Select(p_Name => new TextureSampler(p_Level.Texture(p_Name))).ToList();
        Add(c_Road, Painted(s_Width * s_Count, c_Side, (u, v) =>
        {
            var i = (int)(u * s_Count);
            if (i >= s_Textures.Count)
                return Vector4.Zero;

            // Both sides go on for a margin, as smaller mip levels mix what is next to each other.
            var s_Half = 0.5f / s_Textures[i].Width;
            return s_Textures[i].Linear(System.Math.Clamp((u * s_Count - i - c_RoadMargin) / (1 - 2 * c_RoadMargin), s_Half, 1 - s_Half), v);
        }));

        // The paved roads lie over the others, and the lines over the roads.
        return p_Level.Ground.Decals.OrderBy(p_D => p_D.Kind switch { DecalKind.DirtRoad => 0, DecalKind.PavedRoad => 1, _ => 2 }).Select(p_D =>
        {
            var i = s_Names.IndexOf(p_D.Texture);
            return new GroundDecals(c_RoadShader + "_2D", c_RoadShader + "_3D", p_D.Vertices.Select(p_V => OnRoads(p_V, i, s_Count)).ToArray(), p_D.Indices);
        }).ToList();
    }

    /// <summary>A vertex of the road that has the strip with this number in the texture of all roads. The shader takes the square of how solid it is.</summary>
    internal static GroundDecalVertex OnRoads(ImportedDecalVertex p_Vertex, int p_Strip, int p_Count) => new(p_Vertex.Position,
        p_Vertex.TexCoord with { X = (p_Strip + c_RoadMargin + System.Math.Clamp(p_Vertex.TexCoord.X, 0, 1) * (1 - 2 * c_RoadMargin)) / p_Count }, new Vector4(MathF.Sqrt(MathF.Max(p_Vertex.Opacity, 0))));

    TextureImage Stock(string p_Name)
    {
        var s_Codec = new TextureCodec();
        if (!p_Mounter.TryGetResource(p_Name.ToLowerInvariant(), out var s_Resource))
            throw new BuildException(BuildError.DependencyMissing, $"The game has no texture '{p_Name}'.");

        var s_Header = s_Resource.FirstVariant.ReadAll();
        return s_Codec.Decode(p_Name, s_Header, p_Mounter.ReadChunk(s_Codec.Decode(p_Name, s_Header, []).ChunkId)
                                                ?? throw new BuildException(BuildError.DependencyMissing, $"The game has no texels of '{p_Name}'."));
    }

    /// <summary>Puts a texture into the level that takes the place of one of the game.</summary>
    void Add(string p_Stock, TextureImage p_Image)
    {
        var s_Texture = AssetPartitions.NamedTexture(p_Folder.ToLowerInvariant(), $"{p_Folder}/Textures/{p_Stock[(p_Stock.LastIndexOf('/') + 1)..]}", p_Image);
        p_Bundle.WithPartition(s_Texture.Partition).WithResource(s_Texture.Resource).WithChunk(s_Texture.Chunk);
    }

    /// <summary>The mean of the linear colours.</summary>
    static Vector3 Mean(TextureImage p_Image)
    {
        var s_Color = Average(new TextureSampler(p_Image), (p_S, u, v) => p_S.Linear(u, v));
        return new Vector3(s_Color.X, s_Color.Y, s_Color.Z);
    }

    static Vector4 Average(TextureSampler p_Sampler, Func<TextureSampler, float, float, Vector4> p_Read)
    {
        var s_Sum = Vector4.Zero;
        for (var y = 0; y < p_Sampler.Height; y++)
        for (var x = 0; x < p_Sampler.Width; x++)
            s_Sum += p_Read(p_Sampler, (x + 0.5f) / p_Sampler.Width, (y + 0.5f) / p_Sampler.Height);
        return s_Sum / (p_Sampler.Width * p_Sampler.Height);
    }

    static TextureImage Colored(TextureImage p_Image)
    {
        var s_Image = p_Image.Copy();
        s_Image.Options = TextureOptions.NoSkipMip | TextureOptions.SrgbGamma;
        return s_Image;
    }

    static TextureImage Tinted(TextureImage p_Image, Vector3 p_Factor)
    {
        var s_Sampler = new TextureSampler(p_Image);
        return Painted(s_Sampler.Width, s_Sampler.Height, (u, v) =>
        {
            var s_Texel = s_Sampler.Linear(u, v);
            return new Vector4(new Vector3(s_Texel.X, s_Texel.Y, s_Texel.Z) * p_Factor, s_Texel.W);
        });
    }

    static TextureImage Repeated(TextureImage p_Image, int p_Times)
    {
        const int c_Side = 1024;
        // Each texel has the mean of what it covers.
        var s_Sampler = new TextureSampler(p_Image, System.Math.Clamp((int)StableMath.Log2((double)p_Image.Width * p_Times / c_Side), 0, p_Image.MipCount - 1));
        return Painted(c_Side, c_Side, (u, v) => s_Sampler.Linear(u * p_Times, v * p_Times));
    }

    static TextureImage Solid(byte p_Red, byte p_Green, byte p_Blue)
    {
        const int c_Size = 4;
        return new TextureImage
        {
            Kind = TextureKind.Texture2D, Format = TexturePixelFormat.Argb8888, Options = TextureOptions.NoSkipMip, Width = c_Size, Height = c_Size,
            Data = Enumerable.Repeat(new[] { p_Red, p_Green, p_Blue, byte.MaxValue }, c_Size * c_Size).SelectMany(p_T => p_T).ToArray(),
        };
    }

    /// <summary>A compressed texture of linear colours.</summary>
    static TextureImage Painted(int p_Width, int p_Height, Func<float, float, Vector4> p_Color)
    {
        var s_Data = new byte[4 * p_Width * p_Height];
        Parallel.For(0, p_Height, y =>
        {
            for (var x = 0; x < p_Width; x++)
            {
                var s_Texel = p_Color((x + 0.5f) / p_Width, (y + 0.5f) / p_Height);
                var i = 4 * (y * p_Width + x);
                (s_Data[i], s_Data[i + 1], s_Data[i + 2]) = (ImageImport.Srgb(s_Texel.X), ImageImport.Srgb(s_Texel.Y), ImageImport.Srgb(s_Texel.Z));
                s_Data[i + 3] = (byte)MathF.Round(System.Math.Clamp(s_Texel.W, 0, 1) * byte.MaxValue);
            }
        });
        var s_Image = new TextureImage
        {
            Kind = TextureKind.Texture2D, Format = TexturePixelFormat.Argb8888, Options = TextureOptions.NoSkipMip | TextureOptions.SrgbGamma, Width = p_Width, Height = p_Height, Data = s_Data
        };
        ImageImport.GenerateMips(s_Image);
        ImageImport.Compress(s_Image);
        return s_Image;
    }
}
