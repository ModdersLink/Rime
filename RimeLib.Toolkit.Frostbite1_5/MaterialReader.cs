using System.Numerics;
using RimeLib.Content.Frostbite;
using RimeLib.Shader.Frostbite1_5;
using RimeLib.Texture.Frostbite1_5;
using RimeLib.Texture.Images;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>Which of the texture coordinates of a vertex a texture is read at, and how they are scaled and moved for it.</summary>
/// <param name="Offset">Where the coordinates are in the vertex.</param>
public readonly record struct TexCoordMap(int Offset, Matrix3x2 Transform);

/// <summary>A material with where its textures are on the vertices.</summary>
public sealed record MappedMaterial(ImportedMaterial Material, TexCoordMap TexCoords);

/// <summary>
/// Finds the texture that gives a material its colour, and the normal map that goes with it. The materials are shader graphs
/// that blend several textures by masks, so the shader is asked: it is run with one texture black and then white, and the
/// texture that changes the colour the most is the one.
/// </summary>
public sealed class MaterialReader(GameContent p_Content)
{
    private const int c_Float2 = 1;
    private const int c_Float4 = 3;
    private const int c_HalfFormat = 15;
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

    /// <summary>Whether a shader takes its colour from a texture. A wreck's burns away most of the colour of its "_c".</summary>
    private static bool IsColor(PassRun p_Run, int p_Register, string p_Name)
    {
        return p_Name.EndsWith("_c", StringComparison.OrdinalIgnoreCase) || p_Run.IsColor(p_Register);
    }

    /// <summary>The materials that were not read.</summary>
    public HashSet<string> Skipped { get; } = new(StringComparer.OrdinalIgnoreCase);

    public TextureImage? Texture(string p_Name)
    {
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
    public MappedMaterial? Read(string p_Shader, IReadOnlyList<MaterialPass> p_Passes)
    {
        var s_Result = Find(p_Shader, p_Passes);
        if (s_Result == null)
            Skipped.Add(p_Shader);
        return s_Result;
    }

    private MappedMaterial? Find(string p_Shader, IReadOnlyList<MaterialPass> p_Passes)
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
        return new MappedMaterial(new ImportedMaterial(p_Shader, s_IsColor ? s_Diffuse.ToLowerInvariant() : null, s_Normal,
            Vector3.Max(s_Tint, Vector3.Zero), s_Best.HasHoles, s_Pass.IsTwoSided), s_Map);
    }

    private static bool HasColor(string p_Name, TextureImage p_Image) => (p_Image.Options & TextureOptions.SrgbGamma) != 0 && !IsOneOf(p_Name, s_Colorless);

    private static bool IsOneOf(string p_Name, string[] p_Starts) => p_Starts.Any(p_Start => p_Name.StartsWith(p_Start, StringComparison.OrdinalIgnoreCase));

    private static bool IsNormal(TextureImage p_Image) =>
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

    private static float Linear(float p_Value) => p_Value <= 0.04045f ? p_Value / 12.92f : MathF.Pow((p_Value + 0.055f) / 1.055f, 2.4f);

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

    /// <summary>A pass run for one pixel, in plain white light from everywhere.</summary>
    private sealed class PassRun
    {
        private const int c_VertexSize = 256;
        private readonly MaterialPass m_Pass;
        private readonly Func<int, Vector4> m_Mean;
        private readonly ShaderProgram.State m_Vertex;
        private readonly ShaderProgram.State m_Pixel;
        private readonly Dictionary<int, TexCoordMap?> m_Maps = [];

        public PassRun(MaterialPass p_Pass, Func<int, Vector4> p_Mean)
        {
            m_Pass = p_Pass;
            m_Mean = p_Mean;
            m_Vertex = p_Pass.VertexShader.CreateState();
            m_Pixel = p_Pass.PixelShader.CreateState();

            foreach (var s_Constant in p_Pass.VertexShader.Constants.Where(p_C => p_C.Set == ShaderConstant.Floats))
            {
                // Whatever is not a matrix says how much of a thing there is, e.g. of each branch of a tree.
                var s_IsMatrix = s_Constant.Name.Contains("matri", StringComparison.OrdinalIgnoreCase);
                for (var i = 0; i < s_Constant.Count; i++)
                    m_Vertex.Constants[s_Constant.Register + i] = !s_IsMatrix ? Vector4.One : new Vector4(i == 0 ? 1 : 0, i == 1 ? 1 : 0, i == 2 ? 1 : 0, i == 3 ? 1 : 0);
            }

            foreach (var (s_Register, s_Value) in p_Pass.Constants)
                m_Pixel.Constants[s_Register] = s_Value;
            SetWhiteLight(p_Pass.VertexShader, m_Vertex);
            SetWhiteLight(p_Pass.PixelShader, m_Pixel);
            FindMaps();
        }

        /// <summary>The colour with each texture at its mean.</summary>
        public Vector4 Color()
        {
            RunVertex(new float[c_VertexSize / 2]);
            m_Pass.PixelShader.Run(m_Pixel, (p_Sampler, _) => m_Mean(p_Sampler));
            return m_Pixel.Outputs[0];
        }

        /// <summary>Where the texture is read, none when that does not follow from one pair of texture coordinates.</summary>
        public TexCoordMap? Map(int p_Register) => m_Maps.GetValueOrDefault(p_Register);

        /// <summary>The colour with one texture at the given texel, and the others at their means.</summary>
        private Vector4 Shade(int p_Register, Vector4 p_Texel)
        {
            RunVertex(new float[c_VertexSize / 2]);
            m_Pass.PixelShader.Run(m_Pixel, (p_Sampler, _) => p_Sampler == p_Register ? p_Texel : m_Mean(p_Sampler));
            return m_Pixel.Outputs[0];
        }

        /// <summary>
        /// Whether the channels of the texture are those of the colour. Others keep a mask in each channel, of which each
        /// changes the whole colour.
        /// </summary>
        public bool IsColor(int p_Register)
        {
            const float c_Share = 0.6f;
            var s_Black = Shade(p_Register, Vector4.UnitW);
            var (s_Own, s_All) = (0f, 0f);
            for (var i = 0; i < 3; i++)
            {
                var s_Texel = Vector4.UnitW;
                s_Texel[i] = 1;
                var s_Change = Vector4.Abs(Shade(p_Register, s_Texel) - s_Black);
                s_Own += s_Change[i];
                s_All += s_Change.X + s_Change.Y + s_Change.Z;
            }

            return s_Own >= c_Share * s_All;
        }

        /// <summary>How much the colour and the alpha change from the texture black to the texture white.</summary>
        public (float Color, float Alpha) Influence(int p_Register)
        {
            var s_Change = Vector4.Abs(Shade(p_Register, Vector4.One) - Shade(p_Register, Vector4.Zero));
            var s_Color = s_Change.X + s_Change.Y + s_Change.Z;
            return float.IsFinite(s_Color + s_Change.W) ? (s_Color, s_Change.W) : default;
        }

        /// <summary>Moves each number of the vertex that may be a texture coordinate, and sees which texture is read elsewhere.</summary>
        private void FindMaps()
        {
            var s_Start = ReadCoordinates(new float[c_VertexSize / 2]);
            var s_Slopes = new Dictionary<int, List<(int Offset, Vector2 Slope)>>();
            foreach (var s_Offset in TexCoordOffsets())
            {
                var s_Vertex = new float[c_VertexSize / 2];
                s_Vertex[s_Offset / 2] = 1;
                foreach (var (s_Sampler, s_Coordinate) in ReadCoordinates(s_Vertex))
                {
                    if (s_Coordinate - s_Start.GetValueOrDefault(s_Sampler) is var s_Slope && s_Slope.LengthSquared() > 0)
                        (s_Slopes.TryGetValue(s_Sampler, out var s_List) ? s_List : s_Slopes[s_Sampler] = []).Add((s_Offset, s_Slope));
                }
            }

            foreach (var (s_Sampler, s_List) in s_Slopes)
            {
                var (s_U, s_V) = (s_List[0], s_List.Count > 1 ? s_List[1] : default);
                var s_Origin = s_Start[s_Sampler];
                if (s_List.Count == 2 && float.IsFinite(s_Origin.X + s_Origin.Y + s_U.Slope.X + s_U.Slope.Y + s_V.Slope.X + s_V.Slope.Y))
                    m_Maps[s_Sampler] = new TexCoordMap(s_U.Offset, new Matrix3x2(s_U.Slope.X, s_U.Slope.Y, s_V.Slope.X, s_V.Slope.Y, s_Origin.X, s_Origin.Y));
            }
        }

        private Dictionary<int, Vector2> ReadCoordinates(float[] p_Vertex)
        {
            var s_Result = new Dictionary<int, Vector2>();
            RunVertex(p_Vertex);
            m_Pass.PixelShader.Run(m_Pixel, (p_Sampler, p_Coordinate) =>
            {
                s_Result.TryAdd(p_Sampler, new Vector2(p_Coordinate.X, p_Coordinate.Y));
                return m_Mean(p_Sampler);
            });
            return s_Result;
        }

        private IEnumerable<int> TexCoordOffsets() => from s_Element in m_Pass.Declaration
            where s_Element.Stream == 0 && Usage(s_Element) == GeometryElement.Generic && s_Element.Format is c_HalfFormat or c_HalfFormat + 1 or c_Float2
            let s_Size = s_Element.Format >= c_HalfFormat ? 2 : 4
            from i in Enumerable.Range(0, s_Element.Format is c_HalfFormat or c_Float2 ? 2 : 4)
            select s_Element.Offset + i * s_Size;

        private int Usage(DeclarationElement p_Element) =>
            m_Pass.Layout?.Elements.Where(p_E => p_E.Stream == p_Element.Stream && p_E.Offset <= p_Element.Offset).OrderByDescending(p_E => p_E.Offset).Select(p_E => (int)p_E.Usage).FirstOrDefault(-1) ?? -1;

        /// <param name="p_Vertex">The texture coordinates by half their offsets in the vertex.</param>
        private void RunVertex(float[] p_Vertex)
        {
            foreach (var (s_Register, s_Semantic) in m_Pass.VertexShader.Inputs)
            {
                var s_Element = m_Pass.Declaration.FirstOrDefault(p_E => p_E.Semantic == s_Semantic);
                var s_Step = s_Element.Format >= c_HalfFormat ? 1 : 2;
                m_Vertex.Inputs[s_Register] = Usage(s_Element) switch
                {
                    GeometryElement.Position => Vector4.UnitW,
                    GeometryElement.Normal => Vector4.UnitY,
                    GeometryElement.Tangent => Vector4.UnitX,
                    GeometryElement.Binormal => Vector4.UnitZ,
                    // How dark and how far from the camera a leaf is.
                    GeometryElement.Generic when s_Element.Format == c_Float4 => Vector4.One,
                    GeometryElement.Generic when s_Element.Stream == 0 => new Vector4(p_Vertex[s_Element.Offset / 2], p_Vertex[s_Element.Offset / 2 + s_Step],
                        p_Vertex[s_Element.Offset / 2 + 2 * s_Step], p_Vertex[s_Element.Offset / 2 + 3 * s_Step]),
                    _ => Vector4.Zero,
                };
            }

            m_Pass.VertexShader.Run(m_Vertex, (_, _) => Vector4.Zero);
            foreach (var (s_Register, s_Semantic) in m_Pass.PixelShader.Inputs)
                m_Pixel.Inputs[s_Register] = m_Pass.VertexShader.Outputs.Where(p_O => p_O.Value == s_Semantic).Select(p_O => m_Vertex.Outputs[p_O.Key]).FirstOrDefault();
        }
    }
}
