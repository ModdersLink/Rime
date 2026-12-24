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

    private const string c_Decals = "textures/_atlas/decal_";

    /// <summary>Words of the names of the shaders that draw glass, with that of lamps.</summary>
    private static readonly string[] s_Glass = ["glass", "window", "light"];

    /// <summary>Tiled textures of wear, which lie over the material itself.</summary>
    private static readonly string[] s_Overlays = ["textures/_general/dt_dirt", "textures/_general/dt_rust", "textures/_general/dt_concreteedgecracks"];

    /// <summary>Textures that are clear at most places, and masks.</summary>
    private static readonly string[] s_Colorless = [c_Decals, "textures/_atlas/roadsigns_", "textures/_mask/", "textures/vehicles/ussymbols/", "textures/vehicles/dirt/"];

    private readonly Dictionary<string, (TextureImage? Image, Vector4 Mean)> m_Textures = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The materials of more than one texture, by all that the way they are drawn depends on. None for one that does not need it.</summary>
    private readonly Dictionary<string, (LayeredSurface Surface, MappedMaterial Material)?> m_Layered = [];

    /// <summary>The pictures that are drawn for these materials, by their names.</summary>
    private readonly Dictionary<string, Func<TextureImage>> m_Drawn = [];

    /// <summary>Whether a shader takes its colour from a texture. A wreck's burns away most of the colour of its "_c".</summary>
    private static bool IsColor(PassRun p_Run, int p_Register, string p_Name)
    {
        return p_Name.EndsWith("_c", StringComparison.OrdinalIgnoreCase) || p_Run.IsColor(p_Register);
    }

    /// <summary>The materials that were not read.</summary>
    public HashSet<string> Skipped { get; } = new(StringComparer.OrdinalIgnoreCase);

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
        var s_Pass = p_Passes.Where(p_P => p_P.Textures.Count > 0 && p_P.PixelShader.Constants.Any(p_C => p_C.Name.StartsWith("outdoorLight", StringComparison.Ordinal)))
            .OrderByDescending(p_P => p_P.Textures.Count).ThenBy(p_P => p_P.PixelShader.Constants.Count).FirstOrDefault();
        if (s_Pass == null || s_Pass.IsBlended)
        {
            var s_Last = p_Shader[(p_Shader.LastIndexOf('/') + 1)..];
            return p_Passes.Any(p_P => p_P.IsBlended) && s_Glass.Any(p_Word => s_Last.Contains(p_Word, StringComparison.OrdinalIgnoreCase))
                ? new MappedMaterial(new ImportedMaterial(p_Shader, null, null, Vector3.One, false, true, true), new TexCoordMap(0, Matrix3x2.Identity))
                : null;
        }

        // A tree throws its shadow with a few cards that are not seen.
        if (p_Shader.Contains("_shadow", StringComparison.OrdinalIgnoreCase))
            return null;

        var s_Run = new PassRun(s_Pass, p_Register => s_Pass.Textures.TryGetValue(p_Register, out var s_Name) ? Load(s_Name).Mean : Vector4.One);
        var s_Best = (Register: -1, Weight: 0f, HasHoles: false);
        foreach (var (s_Register, s_Name) in s_Pass.Textures)
        {
            if (Load(s_Name).Image is not { Kind: TextureKind.Texture2D } s_Image || IsNormal(s_Image) || s_Run.Map(s_Register) == null)
                continue;

            var (s_Weight, s_Alpha) = s_Run.Influence(s_Register);
            // The texture with the holes has to be the one.
            if (s_Pass.IsAlphaTested && s_Alpha > 0)
                s_Weight += c_Holes;
            else if (IsOneOf(s_Name, s_Overlays))
                s_Weight *= c_Overlay;
            else if (!HasColor(s_Name, s_Image) || !IsColor(s_Run, s_Register, s_Name))
                s_Weight *= c_Mask;
            if (s_Weight > s_Best.Weight)
                s_Best = (s_Register, s_Weight, s_Pass.IsAlphaTested && s_Alpha > 0);
        }

        if (s_Best.Register < 0)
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
        return new MappedMaterial(new ImportedMaterial(p_Shader, s_IsColor ? s_Diffuse.ToLowerInvariant() : null, s_Normal, s_Tint, s_Best.HasHoles, s_Pass.IsTwoSided), s_Map);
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

    private static float Linear(float p_Value) => p_Value <= 0.04045f ? p_Value / 12.92f : (float)StableMath.Pow((p_Value + 0.055f) / 1.055f, 2.4f);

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
