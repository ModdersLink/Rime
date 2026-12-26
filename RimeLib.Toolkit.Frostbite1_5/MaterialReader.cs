using System.Numerics;
using RimeLib.Content.Frostbite;
using RimeLib.Math;
using RimeLib.Shader.Frostbite1_5;
using RimeLib.Texture.Frostbite1_5;
using RimeLib.Texture.Images;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>Which of the texture coordinates of a vertex a texture is read at, and how they are scaled and moved for it.</summary>
/// <param name="Offset">Where the coordinates are in the vertex.</param>
public readonly record struct TexCoordMap(int Offset, Matrix3x2 Transform);

/// <summary>A material with where its textures are on the vertices.</summary>
/// <param name="Cover">Where the texture that covers the model is, for a material that has one.</param>
public sealed record MappedMaterial(ImportedMaterial Material, TexCoordMap TexCoords, TexCoordMap? Cover = null);

/// <summary>
/// Finds the texture that gives a material its colour, and the normal map that goes with it. The materials are shader graphs
/// that blend several textures by masks, so the shader is asked: it is run with one texture black and then white, and the
/// texture that changes the colour the most is the one. A material that one texture is not enough for gets two, see
/// <see cref="LayeredSurface"/>.
/// </summary>
public sealed class MaterialReader(GameContent p_Content)
{
    private const float c_Holes = 1000;
    private const float c_Solid = 0.9f;
    private const float c_Overlay = 1e-3f;

    /// <summary>A texture of masks has no colour of its own. Its place on the vertices still serves a material of one colour.</summary>
    private const float c_Mask = 1e-6f;

    /// <summary>
    /// The least colour of a material, about that of soot. The game has burnt metal that is all but black and only shows by
    /// what it mirrors, which an imported material does not: it would be a hole in the picture.
    /// </summary>
    internal const float c_Darkest = 0.015f;

    /// <summary>The name of the picture with the colours of the ground around the camera.</summary>
    private const string c_GroundColor = "ugCacheColormap";

    private const string c_Decals = "textures/_atlas/decal_";

    /// <summary>Words of the names of the shaders that draw glass, with that of lamps.</summary>
    private static readonly string[] s_Glass = ["glass", "window", "light"];

    /// <summary>Light in the air, which adds to what is behind it.</summary>
    private static readonly string[] s_Glows = ["lightning", "lightcone"];

    /// <summary>Words of the names of what is only shade, light, or in the way of players.</summary>
    private static readonly string[] s_Unseen = ["shadow", "smoke", "occluder", "inv_wall", "waterfall", "bird", "invisible", "_keep_", ..s_Glows];

    /// <summary>Tiled textures of wear, which lie over the material itself.</summary>
    private static readonly string[] s_Overlays = ["textures/_general/dt_dirt", "textures/_general/dt_rust", "textures/_general/dt_concreteedgecracks"];

    /// <summary>Textures that are clear at most places, and masks.</summary>
    private static readonly string[] s_Colorless = [c_Decals, "textures/_atlas/roadsigns_", "textures/_mask/", "textures/vehicles/ussymbols/", "textures/vehicles/dirt/"];

    private readonly Dictionary<string, (TextureImage? Image, Vector4 Mean)> m_Textures = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The materials of more than one texture, by all that the way they are drawn depends on. None for one that does not need it.</summary>
    private readonly Dictionary<string, (LayeredSurface Surface, MappedMaterial Material)?> m_Layered = [];

    /// <summary>The names of the textures that are drawn for materials with holes, by the same.</summary>
    private readonly Dictionary<string, string> m_Painted = [];

    /// <summary>The pictures that are drawn for these materials, by their names.</summary>
    private readonly Dictionary<string, Func<TextureImage>> m_Drawn = [];

    /// <summary>
    /// Whether a shader takes its colour from a texture. A wreck's burns away most of the colour of its "_c", but some of that
    /// name have a mask in each channel. One that only says where the surface is does not colour it.
    /// </summary>
    internal bool IsColor(PassRun p_Run, int p_Register, string p_Name)
    {
        return p_Run.Influence(p_Register).Color > 0 &&
            (p_Run.IsColor(p_Register) || p_Name.EndsWith("_c", StringComparison.OrdinalIgnoreCase) && Load(p_Name).Image is { } s_Image && !IsOfMasks(s_Image));
    }

    /// <summary>Whether the channels of a texture have nothing to do with each other. Those of a picture get light and dark together.</summary>
    internal static bool IsOfMasks(TextureImage p_Image)
    {
        const int c_Side = 64;
        const double c_Alike = 0.6;
        var s_Level = System.Math.Clamp((int)StableMath.Log2((double)System.Math.Max(p_Image.Width, p_Image.Height) / c_Side), 0, p_Image.MipCount - 1);
        if (TextureTexels.Decode(p_Image, s_Level) is not { } s_Texels)
            return false;

        return Alike(0, 1) < c_Alike || Alike(1, 2) < c_Alike;

        // The correlation, 0 for a channel that is the same everywhere while the other one is not.
        double Alike(int p_A, int p_B)
        {
            var (s_A, s_B, s_AA, s_BB, s_AB) = (0L, 0L, 0L, 0L, 0L);
            for (var i = 0; i < s_Texels.Length; i += 4)
            {
                var (a, b) = (s_Texels[i + p_A], s_Texels[i + p_B]);
                (s_A, s_B, s_AA, s_BB, s_AB) = (s_A + a, s_B + b, s_AA + a * a, s_BB + b * b, s_AB + a * b);
            }

            var s_Count = s_Texels.Length / 4;
            double s_VarA = s_Count * s_AA - s_A * s_A, s_VarB = s_Count * s_BB - s_B * s_B;
            return s_VarA == 0 && s_VarB == 0 ? 1 : s_VarA == 0 || s_VarB == 0 ? 0 : (s_Count * s_AB - s_A * s_B) / System.Math.Sqrt(s_VarA * s_VarB);
        }
    }

    /// <summary>The materials that were not read.</summary>
    public HashSet<string> Skipped { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The materials that were darker than <see cref="c_Darkest"/>, with their largest channel, for the log. One that is not burnt was read wrong.</summary>
    internal SortedDictionary<string, float> Dark { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>What a colour that is too dark needs more in each channel.</summary>
    internal static float Lift(Vector3 p_Color) => System.Math.Max(0, c_Darkest - System.Math.Max(p_Color.X, System.Math.Max(p_Color.Y, p_Color.Z)));

    /// <summary>The colour of a material, made no darker than the darkest there is.</summary>
    private Vector3 Seen(string p_Shader, Vector4 p_Color)
    {
        var s_Color = Vector3.Max(new Vector3(p_Color.X, p_Color.Y, p_Color.Z), Vector3.Zero);
        if (Lift(s_Color) is var s_Lift && s_Lift > 0)
            Dark[p_Shader] = c_Darkest - s_Lift;
        return s_Color + new Vector3(s_Lift);
    }

    /// <summary>The textures that cover the models, once all of them are read.</summary>
    private CoverSheets? m_Sheets;

    /// <summary>What the layered materials are made of and how far off one texture would be, for the log.</summary>
    internal IEnumerable<(ImportedMaterial Material, LayeredSurface Surface)> Layered => m_Layered.Values.OfType<(LayeredSurface Surface, MappedMaterial Material)>().Select(p_L => (p_L.Material.Material, p_L.Surface));

    /// <summary>Adds a texture that is drawn when it is first asked for.</summary>
    internal string Draw(string p_Name, Func<TextureImage> p_Picture)
    {
        var s_Picture = new Lazy<TextureImage>(p_Picture);
        m_Drawn[p_Name] = () => s_Picture.Value;
        return p_Name;
    }

    /// <summary>A texture of the game, or one that a material got here. That can be drawn once all models are read.</summary>
    public TextureImage? Texture(string p_Name)
    {
        if (m_Drawn.TryGetValue(p_Name, out var s_Draw))
            return s_Draw();

        var s_Image = Load(p_Name).Image;
        if (s_Image?.Format != TexturePixelFormat.NormalDxt5)
            return s_Image;

        // The x of the normal is only in the alpha, and the red has a copy of the y. As an imported normal takes their
        // product, both red end points of each block become 1. DXT5 always has four colours, so their order is free.
        const int c_BlockSize = 16, c_EndPoints = 8;
        const byte c_Red = 0xF8;
        var s_Full = s_Image.Copy();
        s_Full.Data = s_Image.Data.ToArray();
        for (var i = c_EndPoints; i < s_Full.Data.Length; i += c_BlockSize)
        {
            s_Full.Data[i + 1] |= c_Red;
            s_Full.Data[i + 3] |= c_Red;
        }

        return s_Full;
    }

    /// <returns>None for a material that is neither glass nor drawn as a solid surface: decals, smoke, and volumes nobody sees.</returns>
    /// <param name="p_Geometry">What is drawn with it. None for no more than the texture that colours it the most.</param>
    internal MappedMaterial? Read(string p_Shader, IReadOnlyList<MaterialPass> p_Passes, SurfaceGeometry? p_Geometry = null)
    {
        var s_Result = Find(p_Shader, p_Passes, p_Geometry);
        if (s_Result == null)
            Skipped.Add(p_Shader);
        return s_Result;
    }

    internal static bool IsShadow(string p_Shader) => p_Shader.Contains("_shadow", StringComparison.OrdinalIgnoreCase);

    private MappedMaterial? Find(string p_Shader, IReadOnlyList<MaterialPass> p_Passes, SurfaceGeometry? p_Geometry)
    {
        var s_Pass = p_Passes.Where(p_P => p_P.PixelShader.Constants.Any(p_C => p_C.Name.StartsWith("outdoorLight", StringComparison.Ordinal)))
            .OrderByDescending(p_P => p_P.Textures.Count).ThenBy(p_P => p_P.PixelShader.Constants.Count).FirstOrDefault();
        if (s_Pass == null && !IsHidden(p_Shader))
            s_Pass = Backdrop(p_Passes);
        var s_IsBlended = s_Pass == null || s_Pass.IsBlended;
        if (s_IsBlended)
        {
            if (p_Passes.Any(p_P => p_P.IsBlended) && IsGlass(p_Shader))
                return new MappedMaterial(new ImportedMaterial(p_Shader, null, null, Vector3.One, false, true, true), new TexCoordMap(0, Matrix3x2.Identity));

            // Signs, cables and nets are blended with what is behind them, but have next to nothing that is half seen.
            s_Pass ??= p_Passes.Where(p_P => p_P.IsBlended && p_P.Textures.Count > 0).MaxBy(p_P => p_P.Textures.Count);
            if (s_Pass == null || IsHidden(p_Shader))
                return null;
        }

        // A tree throws its shadow with a few cards that are not seen.
        if (IsShadow(p_Shader))
            return null;

        // Cranes and cables can have a colour and no texture.
        if (s_Pass!.Textures.Count == 0)
        {
            var s_Plain = new PassRun(s_Pass, _ => Vector4.One).Color();
            return IsHidden(p_Shader) || !float.IsFinite(s_Plain.X + s_Plain.Y + s_Plain.Z)
                ? null
                : new MappedMaterial(new ImportedMaterial(p_Shader, null, null, Vector3.Min(Seen(p_Shader, s_Plain), Vector3.One), false, s_Pass.IsTwoSided || s_IsBlended),
                    new TexCoordMap(0, Matrix3x2.Identity));
        }

        var s_CanHaveHoles = s_Pass.IsAlphaTested || s_IsBlended;
        var s_Run = new PassRun(s_Pass, p_Register => s_Pass.Textures.TryGetValue(p_Register, out var s_Name) ? Load(s_Name).Mean : Vector4.One);
        var s_Best = (Register: -1, Weight: 0f, HasHoles: false);
        foreach (var (s_Register, s_Name) in s_Pass.Textures)
        {
            if (Load(s_Name).Image is not { Kind: TextureKind.Texture2D } s_Image || IsNormal(s_Image) || s_Run.Map(s_Register) == null)
                continue;

            var (s_Weight, s_Alpha) = s_Run.Influence(s_Register);
            // The texture with the holes has to be the one.
            if (s_CanHaveHoles && s_Alpha > 0)
                s_Weight += c_Holes;
            else if (IsOneOf(s_Name, s_Overlays))
                s_Weight *= c_Overlay;
            else if (!HasColor(s_Name, s_Image) || !IsColor(s_Run, s_Register, s_Name))
                s_Weight *= c_Mask;
            if (s_Weight > s_Best.Weight)
                s_Best = (s_Register, s_Weight, s_CanHaveHoles && s_Alpha > 0);
        }

        if (s_Best.Register < 0 || s_IsBlended && !(s_Best.HasHoles && IsCut(Load(s_Pass.Textures[s_Best.Register]).Image!)))
            return null;

        var s_Map = s_Run.Map(s_Best.Register)!.Value;
        // The alpha may be cut off by the shader itself, in steps that the two runs do not show.
        if (s_Pass.IsAlphaTested && !s_Best.HasHoles && Load(s_Pass.Textures[s_Best.Register]).Mean.W < c_Solid)
            s_Best.HasHoles = true;
        var s_Normal = s_Pass.Textures.Where(p_T => Load(p_T.Value).Image is { } s_Image && IsNormal(s_Image) && s_Run.Map(p_T.Key) is { } s_Other && IsSame(s_Other, s_Map))
            .Select(p_T => p_T.Value.ToLowerInvariant()).FirstOrDefault();
        var s_Diffuse = s_Pass.Textures[s_Best.Register];
        var s_IsColor = s_Best.HasHoles || HasColor(s_Diffuse, Load(s_Diffuse).Image!) && IsColor(s_Run, s_Best.Register, s_Diffuse);
        var s_Texture = s_IsColor ? Load(s_Diffuse).Mean : Vector4.One;
        var s_Color = s_Run.Color();
        var s_Tint = Tint();
        if (!s_Best.HasHoles && p_Geometry != null && Layer(p_Shader, s_Pass, s_Run, p_Geometry, (s_IsColor ? s_Best.Register : -1, s_Tint)) is { } s_Layered)
            return s_Layered;
        if (s_Best.HasHoles)
        {
            // It is drawn with nothing but its texture, so that one gets the colours that the shader makes of it. Of plants, which are
            // lighter than their textures, it gets the hue alone. How light they are is how the shader lights them, and that is left to the other game.
            var s_IsMask = !HasColor(s_Diffuse, Load(s_Diffuse).Image!) || !IsColor(s_Run, s_Best.Register, s_Diffuse);
            var s_Bright = 1f;
            if (!s_IsMask && Largest(s_Tint) > 1)
            {
                s_Run.UseSun();
                s_Color = s_Run.Color();
                s_Tint = Tint();
                if (Largest(s_Tint) > 0)
                    s_Bright = Largest(s_Tint);
            }

            var s_Drawn = s_IsMask || IsTinted(s_Tint / s_Bright) ? Painted(p_Shader, s_Pass, s_Run, s_Best.Register, 1 / s_Bright) : s_Diffuse.ToLowerInvariant();
            return new MappedMaterial(new ImportedMaterial(p_Shader, s_Drawn, s_Normal, Vector3.One, true, s_Pass.IsTwoSided) { Shine = s_Run.Shine() }, s_Map);
        }

        if (Lift(new Vector3(s_Color.X, s_Color.Y, s_Color.Z)) > 0 && Seen(p_Shader, s_Color) / new Vector3(s_Texture.X, s_Texture.Y, s_Texture.Z) is var s_Lifted && float.IsFinite(s_Lifted.X + s_Lifted.Y + s_Lifted.Z))
            s_Tint = s_Lifted;
        return new MappedMaterial(new ImportedMaterial(p_Shader, s_IsColor ? s_Diffuse.ToLowerInvariant() : null, s_Normal, s_Tint, false, s_Pass.IsTwoSided), s_Map);

        Vector3 Tint()
        {
            var s_Change = new Vector3(s_Color.X / s_Texture.X, s_Color.Y / s_Texture.Y, s_Color.Z / s_Texture.Z);
            return float.IsFinite(s_Change.X + s_Change.Y + s_Change.Z) ? Vector3.Max(s_Change, Vector3.Zero) : Vector3.One;
        }
    }

    /// <summary>
    /// The pass that shows a picture with holes as it is, without light: the hills on the horizon. The same material has passes for
    /// its depth alone, which take no colour from the picture, as do cards that only throw a shadow.
    /// </summary>
    /// <returns>None for a material that is blended with what is behind it.</returns>
    internal static MaterialPass? Backdrop(IReadOnlyList<MaterialPass> p_Passes)
    {
        const float c_Grey = 0.5f;
        return p_Passes.Any(p_P => p_P.IsBlended) ? null : p_Passes.Where(p_P => p_P.IsAlphaTested && p_P.Textures.Count > 0)
            .FirstOrDefault(p_P => new PassRun(p_P, _ => new Vector4(c_Grey)) is var s_Run && p_P.Textures.Keys.Any(p_Register => s_Run.IsColor(p_Register) && s_Run.Influence(p_Register) is { Color: > 0, Alpha: > 0 }));
    }

    private static float Largest(Vector3 p_Color) => System.Math.Max(p_Color.X, System.Math.Max(p_Color.Y, p_Color.Z));

    /// <summary>Whether a tint is one that can be seen.</summary>
    private static bool IsTinted(Vector3 p_Tint)
    {
        const float c_Close = 0.1f;
        return Largest(Vector3.Abs(p_Tint - Vector3.One)) > c_Close;
    }

    /// <summary>
    /// The name of a texture as the shader of a material draws it. It keeps the holes that it has itself, as shaders dissolve what
    /// is far away. Those of a texture of masks are where the shader makes them.
    /// </summary>
    private string Painted(string p_Shader, MaterialPass p_Pass, PassRun p_Run, int p_Register, float p_Scale)
    {
        const int c_Largest = 1024;
        var s_Key = Key(p_Shader, p_Pass, p_Run);
        if (m_Painted.TryGetValue(s_Key, out var s_Known))
            return s_Known;

        var s_Name = $"{p_Shader.ToLowerInvariant()}#painted";
        for (var i = 2; m_Drawn.ContainsKey(s_Name); i++)
            s_Name = $"{p_Shader.ToLowerInvariant()}#painted{i}";
        return m_Painted[s_Key] = Draw(s_Name, () =>
        {
            var s_Image = Load(p_Pass.Textures[p_Register]).Image!;
            var s_Level = 0;
            while (System.Math.Max(s_Image.Width, s_Image.Height) >> s_Level > c_Largest && s_Level < s_Image.MipCount - 1)
                s_Level++;
            var s_Map = p_Run.Map(p_Register)!.Value;
            var s_Textures = p_Pass.Textures.Where(p_T => p_T.Key == p_Register || p_Run.Map(p_T.Key) is { } s_Other && IsSame(s_Other, s_Map))
                .Select(p_T => (p_T.Key, Load(p_T.Value).Image)).Where(p_T => p_T.Image is { Kind: TextureKind.Texture2D } s_Picture && !IsNormal(s_Picture))
                .ToDictionary(p_T => p_T.Key, p_T => (new TextureSampler(p_T.Image!, p_T.Key == p_Register ? s_Level : 0), (p_T.Image!.Options & TextureOptions.SrgbGamma) != 0));
            var (s_Width, s_Height) = (TextureImage.Level(s_Image.Width, s_Level), TextureImage.Level(s_Image.Height, s_Level));
            var s_Colors = p_Run.Paint(s_Textures, s_Width, s_Height);
            var s_Own = TextureTexels.Decode(s_Image, s_Level)!;
            if (Enumerable.Range(0, s_Colors.Length).Any(i => s_Own[4 * i + 3] <= byte.MaxValue / 2))
            {
                for (var i = 0; i < s_Colors.Length; i++)
                    s_Colors[i].W = s_Own[4 * i + 3] / (float)byte.MaxValue;
            }

            var s_Scale = new Vector4(p_Scale, p_Scale, p_Scale, 1);
            return PaintedTexture.Create(s_Width, s_Height, Shown(s_Colors.Select(p_Color => p_Color * s_Scale).ToArray()));
        });
    }

    /// <summary>Colours that are no lighter as a whole than those that a texture can show, and no darker than soot. The game's snow goes beyond white.</summary>
    internal static Vector4[] Shown(Vector4[] p_Colors)
    {
        const float c_Brightest = 0.9f, c_Half = 0.5f;
        const int c_Lightest = 20;
        var s_Solid = p_Colors.Where(p_Color => p_Color.W >= c_Half).Select(p_Color => Vector3.Max(new Vector3(p_Color.X, p_Color.Y, p_Color.Z), Vector3.Zero)).ToList();
        if (s_Solid.Count == 0)
            return p_Colors;

        // A few texels can be lighter.
        var s_Light = s_Solid.Select(Largest).Order().ElementAt(s_Solid.Count - 1 - s_Solid.Count / c_Lightest);
        var s_Scale = System.Math.Min(1, c_Brightest / System.Math.Max(s_Light, 1e-3f));
        var s_Lift = Lift(s_Scale * s_Solid.Aggregate(Vector3.Zero, (p_Sum, p_Color) => p_Sum + p_Color) / s_Solid.Count);
        return p_Colors.Select(p_Color => p_Color * new Vector4(s_Scale, s_Scale, s_Scale, 1) + new Vector4(s_Lift, s_Lift, s_Lift, 0)).ToArray();
    }

    /// <summary>All that the way a material is drawn depends on.</summary>
    private static string Key(string p_Shader, MaterialPass p_Pass, PassRun p_Run) =>
        string.Join('|', p_Pass.Textures.OrderBy(p_T => p_T.Key).Select(p_T => $"{p_T.Key}:{p_T.Value}:{p_Run.Map(p_T.Key)}")
            .Concat(p_Pass.Constants.OrderBy(p_C => p_C.Key).Select(p_C => $"{p_C.Key}:{p_C.Value}")).Prepend(p_Shader)).ToLowerInvariant();

    /// <summary>
    /// The mean colour of grass or of another thing that is spread over the ground. The shaders of the plants mix in the
    /// colour of the ground below, which they read from a picture that the game keeps of the ground around the camera.
    /// </summary>
    /// <param name="p_Ground">The colour of that picture.</param>
    /// <returns>The colour, and whether all of its hue is that of the ground. None when the game does not light it.</returns>
    internal (Vector3 Color, bool IsGrounds)? GrowthColor(IEnumerable<MaterialPass> p_Passes, Vector3 p_Ground, ImportedModel p_Model)
    {
        var s_Pass = p_Passes.Where(p_P => p_P.PixelShader.Constants.Any(p_C => p_C.Name.StartsWith("outdoorLight", StringComparison.Ordinal))).MinBy(p_P => p_P.PixelShader.Constants.Count);
        if (s_Pass == null)
            return null;

        var s_Ground = s_Pass.PixelShader.Constants.Where(p_C => p_C.Set == ShaderConstant.Samplers && p_C.Name.Contains(c_GroundColor, StringComparison.OrdinalIgnoreCase)).Select(p_C => p_C.Register).ToHashSet();
        var s_Solids = s_Pass.Textures.ToDictionary(p_T => p_T.Key, p_T => Solid(p_T.Value, p_Model.Lods[0]));
        Vector3 On(Vector3 p_Below) => new PassRun(s_Pass, p_Register => s_Ground.Contains(p_Register) ? new Vector4(p_Below, 1) : s_Solids.GetValueOrDefault(p_Register, Vector4.One)).Color().AsVector3();

        var s_Color = On(p_Ground);
        return float.IsFinite(s_Color.X + s_Color.Y + s_Color.Z) ? (Vector3.Clamp(s_Color, Vector3.Zero, Vector3.One), s_Ground.Count > 0 && IsGrey(On(Vector3.One)) && Largest(On(Vector3.Zero)) < c_Darkest) : null;
    }

    /// <summary>Whether a colour has nearly no hue.</summary>
    private static bool IsGrey(Vector3 p_Color)
    {
        const float c_Grey = 0.8f;
        return Largest(p_Color) is > 0 and var s_Most && MathF.Min(p_Color.X, MathF.Min(p_Color.Y, p_Color.Z)) > c_Grey * s_Most;
    }

    /// <summary>The mean of the colours of a texture where the surfaces draw it and it is not a hole. Several plants can share one texture.</summary>
    private Vector4 Solid(string p_Name, IEnumerable<ImportedSubset> p_Surfaces)
    {
        var (s_Image, s_Mean) = Load(p_Name);
        if (s_Image is not { Kind: TextureKind.Texture2D } || IsNormal(s_Image))
            return s_Mean;

        const int c_Side = 256;
        var s_Texture = new TextureSampler(s_Image, System.Math.Clamp((int)StableMath.Log2((double)s_Image.Width / c_Side), 0, s_Image.MipCount - 1));
        return Solid(s_Texture, (s_Image.Options & TextureOptions.SrgbGamma) != 0, p_Surfaces) ?? s_Mean;
    }

    /// <returns>None where the surfaces draw nothing but holes.</returns>
    internal static Vector4? Solid(TextureSampler p_Texture, bool p_IsColor, IEnumerable<ImportedSubset> p_Surfaces)
    {
        const float c_Cut = 0.5f;
        const int c_Steps = 24;
        var (s_Sum, s_Weight) = (Vector4.Zero, 0f);
        foreach (var s_Surface in p_Surfaces)
        for (var i = 0; i + 2 < s_Surface.Indices.Length; i += 3)
        {
            var (a, b, c) = (s_Surface.Indices[i], s_Surface.Indices[i + 1], s_Surface.Indices[i + 2]);
            var (s_From, s_Right, s_Down) = (s_Surface.TexCoords[a], s_Surface.TexCoords[b] - s_Surface.TexCoords[a], s_Surface.TexCoords[c] - s_Surface.TexCoords[a]);
            var s_Area = Vector3.Cross(s_Surface.Positions[b] - s_Surface.Positions[a], s_Surface.Positions[c] - s_Surface.Positions[a]).Length();
            for (var y = 0; y < c_Steps; y++)
            for (var x = 0; x < c_Steps - y; x++)
            {
                var s_At = s_From + (x + 1 / 3f) / c_Steps * s_Right + (y + 1 / 3f) / c_Steps * s_Down;
                var s_Texel = p_IsColor ? p_Texture.Linear(s_At.X, s_At.Y) : p_Texture.Raw(s_At.X, s_At.Y);
                if (s_Texel.W < c_Cut)
                    continue;

                s_Sum += s_Area * s_Texel;
                s_Weight += s_Area;
            }
        }

        return s_Weight > 0 ? s_Sum / s_Weight : null;
    }

    /// <summary>The material as a layered one, with the triangles added to those that are drawn into its texture.</summary>
    /// <returns>None when one texture is enough for it.</returns>
    private MappedMaterial? Layer(string p_Shader, MaterialPass p_Pass, PassRun p_Run, SurfaceGeometry p_Geometry, (int Register, Vector3 Tint) p_Single)
    {
        var s_Key = Key(p_Shader, p_Pass, p_Run);
        if (!m_Layered.TryGetValue(s_Key, out var s_Known))
        {
            if (LayeredSurface.Create(p_Pass, p_Run, Load, p_Geometry, p_Single) is { } s_Surface)
            {
                var s_Name = $"{p_Shader.ToLowerInvariant()}#cover";
                for (var i = 2; m_Drawn.ContainsKey(s_Name); i++)
                    s_Name = $"{p_Shader.ToLowerInvariant()}#cover{i}";
                if (s_Surface.Lift > 0)
                    Dark[p_Shader] = c_Darkest - s_Surface.Lift;
                m_Drawn[s_Name] = () => (m_Sheets ??= new CoverSheets(Layered.Select(p_L => p_L.Surface)))[s_Surface];
                if (s_Surface.Detail is { Channel: not null } s_Grey)
                    m_Drawn.TryAdd(s_Grey.Name, () => s_Surface.Grey(s_Grey));

                // The fine texture and the normals share their place. Without the first, that of the normals is taken.
                var s_Normals = p_Pass.Textures.OrderBy(p_T => p_T.Key).Where(p_T => Load(p_T.Value).Image is { } s_Image && IsNormal(s_Image) && p_Run.Map(p_T.Key) != null && s_Surface.HasRelief(p_T.Key))
                    .Select(p_T => (Name: p_T.Value.ToLowerInvariant(), Map: p_Run.Map(p_T.Key)!.Value)).ToList();
                var s_Map = s_Surface.Detail is { } s_Detail ? p_Run.Map(s_Detail.Register)!.Value : s_Normals.Select(p_N => (TexCoordMap?)p_N.Map).FirstOrDefault() ?? s_Surface.MainMap;
                s_Known = (s_Surface, new MappedMaterial(new ImportedMaterial(p_Shader, s_Surface.Detail?.Name, s_Normals.Where(p_N => IsSame(p_N.Map, s_Map)).Select(p_N => p_N.Name).FirstOrDefault(),
                    Vector3.One, false, p_Pass.IsTwoSided) { Cover = s_Name }, s_Map, s_Surface.MainMap));
            }

            m_Layered[s_Key] = s_Known;
        }

        s_Known?.Surface.Add(p_Geometry);
        return s_Known?.Material;
    }

    /// <summary>Whether the last part of a shader's name is that of glass. Light in the air would be dark panes.</summary>
    internal static bool IsGlass(string p_Shader) => !s_Glows.Any(p_Word => p_Shader.Contains(p_Word, StringComparison.OrdinalIgnoreCase)) &&
                                                     s_Glass.Any(p_Word => p_Shader[(p_Shader.LastIndexOf('/') + 1)..].Contains(p_Word, StringComparison.OrdinalIgnoreCase));

    private static bool IsHidden(string p_Shader) => s_Unseen.Any(p_Word => p_Shader.Contains(p_Word, StringComparison.OrdinalIgnoreCase));

    /// <summary>Whether nearly all of a texture is either there or not, so that it can be drawn with holes.</summary>
    private static bool IsCut(TextureImage p_Image)
    {
        const int c_Low = 48, c_High = 208, c_Side = 128;
        const double c_Between = 0.3, c_Clear = 0.02;
        var s_Level = System.Math.Clamp((int)StableMath.Log2((double)System.Math.Max(p_Image.Width, p_Image.Height) / c_Side), 0, p_Image.MipCount - 1);
        if (TextureTexels.Decode(p_Image, s_Level) is not { } s_Texels)
            return false;

        var (s_Clear, s_Half) = (0, 0);
        for (var i = 3; i < s_Texels.Length; i += 4)
        {
            if (s_Texels[i] < c_Low)
                s_Clear++;
            else if (s_Texels[i] < c_High)
                s_Half++;
        }

        // What is half there is counted against what is there at all, as a cable takes little of its texture.
        var s_Count = s_Texels.Length / 4;
        return s_Clear > c_Clear * s_Count && s_Half < c_Between * (s_Count - s_Clear);
    }

    private static bool HasColor(string p_Name, TextureImage p_Image) => (p_Image.Options & TextureOptions.SrgbGamma) != 0 && !IsOneOf(p_Name, s_Colorless);

    private static bool IsOneOf(string p_Name, string[] p_Starts) => p_Starts.Any(p_Start => p_Name.StartsWith(p_Start, StringComparison.OrdinalIgnoreCase));

    internal static bool IsNormal(TextureImage p_Image) =>
        p_Image.Format is TexturePixelFormat.NormalDxt1 or TexturePixelFormat.NormalDxt5 or TexturePixelFormat.NormalDxt5Rga;

    private static bool IsSame(TexCoordMap p_A, TexCoordMap p_B)
    {
        const float c_Close = 1e-3f;
        var s_Difference = p_A.Transform - p_B.Transform;
        return p_A.Offset == p_B.Offset && System.Math.Abs(s_Difference.M11) + System.Math.Abs(s_Difference.M12) + System.Math.Abs(s_Difference.M21) + System.Math.Abs(s_Difference.M22) < c_Close;
    }

    /// <summary>A texture, none when it cannot be read, and the mean of its linear colours.</summary>
    internal (TextureImage? Image, Vector4 Mean) Load(string p_Name)
    {
        if (!m_Textures.TryGetValue(p_Name, out var s_Texture))
        {
            var s_Image = p_Content.Resource(p_Name) is (var s_Data, ResourceType.ITexture) ? TextureFile.Read(p_Name, s_Data) : null;
            var s_Mean = s_Image == null ? new Vector4(0.5f) : Mean(s_Image);
            if (p_Name.StartsWith(c_Decals, StringComparison.OrdinalIgnoreCase))
                s_Mean.W = 0;
            m_Textures[p_Name] = s_Texture = (s_Image, s_Mean);
        }

        return s_Texture;
    }

    /// <summary>The colour of the smallest mip level.</summary>
    private static Vector4 Mean(TextureImage p_Image)
    {
        var s_Level = p_Image.MipCount - 1;
        var s_Texels = TextureTexels.Decode(p_Image, s_Level);
        if (s_Texels == null)
            return new Vector4(0.5f);

        var s_Sum = Vector4.Zero;
        for (var i = 0; i < s_Texels.Length; i += 4)
            s_Sum += new Vector4(s_Texels[i], s_Texels[i + 1], s_Texels[i + 2], s_Texels[i + 3]);
        s_Sum /= 255f * (s_Texels.Length / 4);
        return (p_Image.Options & TextureOptions.SrgbGamma) == 0 ? s_Sum : new Vector4(Linear(s_Sum.X), Linear(s_Sum.Y), Linear(s_Sum.Z), s_Sum.W);
    }

    internal static float Linear(float p_Value) => p_Value <= 0.04045f ? p_Value / 12.92f : (float)StableMath.Pow((p_Value + 0.055f) / 1.055f, 2.4f);

    /// <summary>Plain white light from the whole sky, and none that a surface mirrors.</summary>
    /// <param name="p_Other">The other shader of the pass, if it runs in this light too. One can have that of the sky for both.</param>
    internal static void SetWhiteLight(ShaderProgram p_Program, ShaderProgram.State p_State, ShaderProgram? p_Other = null)
    {
        const string c_Sky = "outdoorLightTopColor";
        foreach (var s_Constant in p_Program.Constants.Where(p_C => p_C.Set == ShaderConstant.Floats))
        {
            p_State.Constants[s_Constant.Register] = s_Constant.Name switch
            {
                c_Sky or "outdoorLightBottomColor" => Vector4.One,
                // The cheap shaders have only the sun.
                "outdoorLightKeyColor" => p_Program.Constants.Concat(p_Other?.Constants ?? []).Any(p_C => p_C.Name == c_Sky) ? Vector4.Zero : Vector4.One,
                "outdoorLightDir" or "outdoorLightHemisphereDir" => Vector4.UnitY,
                "cameraPos" => new Vector4(0, 10, 0, 1),
                _ => p_State.Constants[s_Constant.Register],
            };
        }
    }
}
