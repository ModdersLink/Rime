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

    /// <summary>Words of the names of what is only shade, light, or in the way of players.</summary>
    private static readonly string[] s_Unseen = ["shadow", "smoke", "occluder", "inv_wall", "waterfall", "bird", "invisible", "_keep_"];

    /// <summary>Tiled textures of wear, which lie over the material itself.</summary>
    private static readonly string[] s_Overlays = ["textures/_general/dt_dirt", "textures/_general/dt_rust", "textures/_general/dt_concreteedgecracks"];

    /// <summary>Textures that are clear at most places, and masks.</summary>
    private static readonly string[] s_Colorless = [c_Decals, "textures/_atlas/roadsigns_", "textures/_mask/", "textures/vehicles/ussymbols/", "textures/vehicles/dirt/"];

    private readonly Dictionary<string, (TextureImage? Image, Vector4 Mean)> m_Textures = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The materials of more than one texture, by all that the way they are drawn depends on. None for one that does not need it.</summary>
    private readonly Dictionary<string, (LayeredSurface Surface, MappedMaterial Material)?> m_Layered = [];

    /// <summary>The pictures that are drawn for these materials, by their names.</summary>
    private readonly Dictionary<string, Func<TextureImage>> m_Drawn = [];

    /// <summary>
    /// Whether a shader takes its colour from a texture. A wreck's burns away most of the colour of its "_c", but some of that
    /// name have a mask in each channel.
    /// </summary>
    private bool IsColor(PassRun p_Run, int p_Register, string p_Name)
    {
        return p_Run.IsColor(p_Register) || p_Name.EndsWith("_c", StringComparison.OrdinalIgnoreCase) && Load(p_Name).Image is { } s_Image && !IsOfMasks(s_Image);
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

    private MappedMaterial? Find(string p_Shader, IReadOnlyList<MaterialPass> p_Passes, SurfaceGeometry? p_Geometry)
    {
        var s_Pass = p_Passes.Where(p_P => p_P.PixelShader.Constants.Any(p_C => p_C.Name.StartsWith("outdoorLight", StringComparison.Ordinal)))
            .OrderByDescending(p_P => p_P.Textures.Count).ThenBy(p_P => p_P.PixelShader.Constants.Count).FirstOrDefault();
        var s_IsBlended = s_Pass == null || s_Pass.IsBlended;
        if (s_IsBlended)
        {
            var s_Last = p_Shader[(p_Shader.LastIndexOf('/') + 1)..];
            if (p_Passes.Any(p_P => p_P.IsBlended) && s_Glass.Any(p_Word => s_Last.Contains(p_Word, StringComparison.OrdinalIgnoreCase)))
                return new MappedMaterial(new ImportedMaterial(p_Shader, null, null, Vector3.One, false, true, true), new TexCoordMap(0, Matrix3x2.Identity));

            // Signs, cables and nets are blended with what is behind them, but have next to nothing that is half seen.
            s_Pass ??= p_Passes.Where(p_P => p_P.IsBlended && p_P.Textures.Count > 0).MaxBy(p_P => p_P.Textures.Count);
            if (s_Pass == null || IsHidden(p_Shader))
                return null;
        }

        // A tree throws its shadow with a few cards that are not seen.
        if (p_Shader.Contains("_shadow", StringComparison.OrdinalIgnoreCase))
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
        var (s_Color, s_Texture) = (s_Run.Color(), s_IsColor ? Load(s_Diffuse).Mean : Vector4.One);
        var s_Tint = new Vector3(s_Color.X / s_Texture.X, s_Color.Y / s_Texture.Y, s_Color.Z / s_Texture.Z);
        if (!float.IsFinite(s_Tint.X + s_Tint.Y + s_Tint.Z))
            s_Tint = Vector3.One;
        s_Tint = Vector3.Max(s_Tint, Vector3.Zero);
        if (!s_Best.HasHoles && p_Geometry != null && Layer(p_Shader, s_Pass, s_Run, p_Geometry, (s_IsColor ? s_Best.Register : -1, s_Tint)) is { } s_Layered)
            return s_Layered;
        if (Lift(new Vector3(s_Color.X, s_Color.Y, s_Color.Z)) > 0 && Seen(p_Shader, s_Color) / new Vector3(s_Texture.X, s_Texture.Y, s_Texture.Z) is var s_Lifted && float.IsFinite(s_Lifted.X + s_Lifted.Y + s_Lifted.Z))
            s_Tint = s_Lifted;
        return new MappedMaterial(new ImportedMaterial(p_Shader, s_IsColor ? s_Diffuse.ToLowerInvariant() : null, s_Normal, s_Tint, s_Best.HasHoles, s_Pass.IsTwoSided), s_Map);
    }

    /// <summary>
    /// The mean colour of grass or of another thing that is spread over ground of a colour. The shaders of the plants mix in the
    /// colour of the ground below, which they read from a picture that the game keeps of the ground around the camera.
    /// </summary>
    /// <returns>None when the game does not light it.</returns>
    internal Vector3? GrowthColor(IEnumerable<MaterialPass> p_Passes, Vector3 p_Ground)
    {
        var s_Pass = p_Passes.Where(p_P => p_P.PixelShader.Constants.Any(p_C => p_C.Name.StartsWith("outdoorLight", StringComparison.Ordinal))).MinBy(p_P => p_P.PixelShader.Constants.Count);
        if (s_Pass == null)
            return null;

        var s_Ground = s_Pass.PixelShader.Constants.Where(p_C => p_C.Set == ShaderConstant.Samplers && p_C.Name.Contains(c_GroundColor, StringComparison.OrdinalIgnoreCase)).Select(p_C => p_C.Register).ToHashSet();
        var s_Color = new PassRun(s_Pass, p_Register => s_Ground.Contains(p_Register) ? new Vector4(p_Ground, 1) : s_Pass.Textures.TryGetValue(p_Register, out var s_Name) ? Solid(s_Name) : Vector4.One).Color();
        return float.IsFinite(s_Color.X + s_Color.Y + s_Color.Z) ? Vector3.Clamp(new Vector3(s_Color.X, s_Color.Y, s_Color.Z), Vector3.Zero, Vector3.One) : null;
    }

    /// <summary>The mean of the colours of a texture where it is not a hole.</summary>
    private Vector4 Solid(string p_Name)
    {
        const float c_Cut = 0.5f;
        var (s_Image, s_Mean) = Load(p_Name);
        if (s_Image is not { Kind: TextureKind.Texture2D } || IsNormal(s_Image))
            return s_Mean;

        var s_Texture = new TextureSampler(s_Image);
        var s_IsColor = (s_Image.Options & TextureOptions.SrgbGamma) != 0;
        var (s_Sum, s_Count) = (Vector4.Zero, 0);
        for (var y = 0; y < s_Texture.Height; y++)
        for (var x = 0; x < s_Texture.Width; x++)
        {
            var (u, v) = ((x + 0.5f) / s_Texture.Width, (y + 0.5f) / s_Texture.Height);
            if ((s_IsColor ? s_Texture.Linear(u, v) : s_Texture.Raw(u, v)) is var s_Texel && s_Texel.W < c_Cut)
                continue;

            s_Sum += s_Texel;
            s_Count++;
        }

        return s_Count == 0 ? s_Mean : s_Sum / s_Count;
    }

    /// <summary>The material as a layered one, with the triangles added to those that are drawn into its texture.</summary>
    /// <returns>None when one texture is enough for it.</returns>
    private MappedMaterial? Layer(string p_Shader, MaterialPass p_Pass, PassRun p_Run, SurfaceGeometry p_Geometry, (int Register, Vector3 Tint) p_Single)
    {
        var s_Key = string.Join('|', p_Pass.Textures.OrderBy(p_T => p_T.Key).Select(p_T => $"{p_T.Key}:{p_T.Value}:{p_Run.Map(p_T.Key)}")
            .Concat(p_Pass.Constants.OrderBy(p_C => p_C.Key).Select(p_C => $"{p_C.Key}:{p_C.Value}")).Prepend(p_Shader)).ToLowerInvariant();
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
                var s_Normals = p_Pass.Textures.OrderBy(p_T => p_T.Key).Where(p_T => Load(p_T.Value).Image is { } s_Image && IsNormal(s_Image) && p_Run.Map(p_T.Key) != null)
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
    internal static void SetWhiteLight(ShaderProgram p_Program, ShaderProgram.State p_State)
    {
        foreach (var s_Constant in p_Program.Constants.Where(p_C => p_C.Set == ShaderConstant.Floats))
        {
            p_State.Constants[s_Constant.Register] = s_Constant.Name switch
            {
                "outdoorLightTopColor" or "outdoorLightBottomColor" => Vector4.One,
                // The cheap shaders have only the sun.
                "outdoorLightKeyColor" => p_Program.Constants.Any(p_C => p_C.Name == "outdoorLightTopColor") ? Vector4.Zero : Vector4.One,
                "outdoorLightDir" or "outdoorLightHemisphereDir" => Vector4.UnitY,
                "cameraPos" => new Vector4(0, 10, 0, 1),
                _ => p_State.Constants[s_Constant.Register],
            };
        }
    }
}
