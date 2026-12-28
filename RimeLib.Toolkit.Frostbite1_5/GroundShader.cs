using System.Numerics;
using RimeLib.Math;
using RimeLib.Shader.Frostbite1_5;
using RimeLib.Texture.Images;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>
/// The colour of the ground where a combination of layers covers it, by running the shader the game draws it with in plain white
/// light. The shaders mix, darken and replace the textures of the layers by the height, the slope and by textures that lie over
/// the whole level once, so the colour does not follow from the textures alone.
/// </summary>
sealed class GroundShader
{
    /// <summary>Metres that a texture has to cover to be read where it is. The mean of a smaller one is taken.</summary>
    private const double c_Tiled = 24;

    private const string c_Heights = "sampler_heightmap", c_Masks = "sampler_maskTileMap", c_Constants = "constants";

    /// <summary>The names of what an engine only knows while it runs: the craters, of which there are none.</summary>
    private const string c_Craters = "sampler_dynamicMask";

    /// <summary>What the shaders have as the values of the constants that are set later: the highest height, and the step and scale of a slope.</summary>
    private static readonly Vector4 s_HeightConstant = new(500, 0, 0, 0), s_SlopeConstant = new(1, 1, 0, 0);

    /// <summary>What a sampler of the pixel shader reads.</summary>
    /// <param name="Mean">Of a texture, for each read that does not follow the place.</param>
    private sealed record Source(TextureImage? Image, Vector4 Mean, bool IsHeight, bool IsMask);

    /// <summary>What draws a picture of the ground from above, for what grows on it. Its constants have another order.</summary>
    private const string c_Picture = "/Generate2d";

    /// <summary>The constants for the craters, which come before the others there.</summary>
    private const int c_CraterConstants = 3;

    private readonly MaterialPass m_Pass;
    private readonly Func<double, double, double> m_Height;
    private readonly Func<double, double, (double X, double Z)> m_Viewer;
    private readonly double m_MaxHeight;
    private readonly double m_Size;
    private readonly Source?[] m_Sources = new Source?[16];
    private readonly ThreadLocal<Run> m_Run;

    /// <summary>For each read of the shader in turn the mip level to read at the place. None for a mean.</summary>
    private readonly TextureSampler?[] m_Reads;

    /// <summary>Texels of a side of the pictures that are painted, and of those that are tried for them.</summary>
    private const int c_Painted = 1024, c_Tried = 32;

    /// <summary>What colours differ by within a picture that shows something.</summary>
    private const float c_Seen = 0.004f;

    /// <summary>How much more a texture counts that is of the same kind as the layer.</summary>
    private const float c_Wanted = 3;

    /// <summary>The most light that the ground throws back. The game's snow goes beyond white, where no texture shows.</summary>
    private const float c_Brightest = 0.9f;

    /// <param name="p_Textures">Gives a texture and the mean of its colours by its name.</param>
    /// <param name="p_Viewer">Where a place is seen from. The shaders draw what is far from the camera without its fine textures.</param>
    /// <param name="p_Size">Metres of a side of the square around the origin that the heights are for.</param>
    /// <param name="p_Spacing">Metres between two heights.</param>
    /// <param name="p_Detail">Metres between two places whose colours are asked for.</param>
    public GroundShader(MaterialPass p_Pass, Func<string, (TextureImage? Image, Vector4 Mean)> p_Textures, Func<double, double, double> p_Height, Func<double, double, (double X, double Z)> p_Viewer, double p_MaxHeight, double p_Size,
        double p_Spacing, double p_Detail)
    {
        (m_Pass, m_Height, m_Viewer, m_MaxHeight, m_Size) = (p_Pass, p_Height, p_Viewer, p_MaxHeight, p_Size);
        foreach (var s_Sampler in p_Pass.PixelShader.Constants.Where(p_C => p_C.Set == ShaderConstant.Samplers))
        {
            var (s_Image, s_Mean) = p_Pass.Textures.TryGetValue(s_Sampler.Register, out var s_Name) ? p_Textures(s_Name)
                : (null, s_Sampler.Name.StartsWith(c_Craters, StringComparison.Ordinal) ? Vector4.Zero : Vector4.One);
            m_Sources[s_Sampler.Register] = new Source(s_Image, s_Mean, s_Sampler.Name == c_Heights, s_Sampler.Name == c_Masks);
        }

        m_Run = new ThreadLocal<Run>(() => new Run(this, (float)(p_Spacing / p_Size), (float)(p_MaxHeight / (2 * p_Spacing))));
        m_Reads = FindReads(p_Detail);
    }

    /// <summary>The linear colour at a place.</summary>
    /// <param name="p_Masks">How much of each layer with a mask is there.</param>
    /// <param name="p_IsNear">Whether it is seen from right above instead of from where players are.</param>
    public Vector3 Color(double p_X, double p_Z, ReadOnlySpan<float> p_Masks, bool p_IsNear = false)
    {
        var s_Color = m_Run.Value!.Color(p_X, p_Z, p_Masks, p_IsNear);
        return Vector3.Clamp(new Vector3(s_Color.X, s_Color.Y, s_Color.Z), Vector3.Zero, new Vector3(c_Brightest));
    }

    /// <summary>
    /// A tile of the ground as it is drawn at a place: the shader's colour for each texel of the texture that changes it the most
    /// there, seen from there. The textures themselves do not have to look like it, as many hold masks and shades in their channels.
    /// </summary>
    /// <param name="p_Hue">How much of the differences in hue the picture keeps. What is left is light and dark of its mean colour.</param>
    /// <param name="p_IsWanted">Whether a texture goes before others that change the colour somewhat more, by its name.</param>
    /// <returns>The name of that texture, and the picture. Neither when the ground has one colour there.</returns>
    public (string Texture, Func<TextureImage> Picture)? Tile(double p_X, double p_Z, float[] p_Masks, float p_Hue, Func<string, bool> p_IsWanted)
    {
        var s_Steps = Steps(p_X, p_Z, p_Masks);
        var s_Best = (Reads: (HashSet<int>?)null, Sampler: -1, Contrast: c_Seen);
        foreach (var s_Same in s_Steps.Index().Where(p_S => p_S.Item.Step * c_Tiled > 1 && m_Sources[p_S.Item.Sampler]?.Image is { Kind: TextureKind.Texture2D } s_Image && !MaterialReader.IsNormal(s_Image))
                     .GroupBy(p_S => p_S.Item.Sampler))
        {
            // A texture can also be read at a larger scale, for how the ground differs from tile to tile.
            var s_Finest = s_Same.Max(p_S => p_S.Item.Step);
            var s_Reads = s_Same.Where(p_S => 2 * p_S.Item.Step >= s_Finest).Select(p_S => p_S.Index).ToHashSet();
            var s_Colors = Paint(s_Reads, s_Same.Key, c_Tried, p_X, p_Z, p_Masks);
            var s_Mean = Mean(s_Colors);
            var s_Contrast = MathF.Sqrt(s_Colors.Average(p_Color => (p_Color - s_Mean).LengthSquared()));
            if (s_Contrast > c_Seen && p_IsWanted(m_Pass.Textures[s_Same.Key]))
                s_Contrast *= c_Wanted;
            if (s_Contrast > s_Best.Contrast)
                s_Best = (s_Reads, s_Same.Key, s_Contrast);
        }

        if (s_Best.Reads is not { } s_Found)
            return null;

        return (m_Pass.Textures[s_Best.Sampler], () =>
        {
            var s_Size = System.Math.Min(c_Painted, System.Math.Max(m_Sources[s_Best.Sampler]!.Image!.Width, m_Sources[s_Best.Sampler]!.Image!.Height));
            return PaintedTexture.Create(s_Size, s_Size, Muted(Paint(s_Found, s_Best.Sampler, s_Size, p_X, p_Z, p_Masks), p_Hue).Select(p_Color => new Vector4(p_Color, 1)).ToArray());
        });
    }

    /// <summary>The colours with less of their differences in hue. Their mean stays.</summary>
    internal static Vector3[] Muted(Vector3[] p_Colors, float p_Hue)
    {
        var s_Mean = Mean(p_Colors);
        var s_Grey = Grey(s_Mean);
        return s_Grey <= 0 ? p_Colors : p_Colors.Select(p_Color => StableMath.Lerp(Vector3.Min(s_Mean * (Grey(p_Color) / s_Grey), Vector3.One), p_Color, p_Hue)).ToArray();
    }

    private static float Grey(Vector3 p_Color) => (p_Color.X + p_Color.Y + p_Color.Z) / 3;

    private static Vector3 Mean(Vector3[] p_Colors) => p_Colors.Aggregate(Vector3.Zero, (p_Sum, p_Color) => p_Sum + p_Color) / p_Colors.Length;

    private Vector3[] Paint(HashSet<int> p_Reads, int p_Sampler, int p_Size, double p_X, double p_Z, float[] p_Masks)
    {
        var s_Image = m_Sources[p_Sampler]!.Image!;
        // A small picture has single texels of the large one, as their means would hide what fine grass and gravel look like.
        var s_Texture = new TextureSampler(s_Image, System.Math.Clamp((int)StableMath.Log2((double)s_Image.Width / c_Painted), 0, s_Image.MipCount - 1));
        var s_IsColor = (s_Image.Options & TextureOptions.SrgbGamma) != 0;
        var s_Colors = new Vector3[p_Size * p_Size];
        Parallel.For(0, p_Size, y =>
        {
            for (var x = 0; x < p_Size; x++)
            {
                var (u, v) = ((x + 0.5f) / p_Size, (y + 0.5f) / p_Size);
                var s_Color = m_Run.Value!.Color(p_X, p_Z, p_Masks, true, (p_Reads, s_IsColor ? s_Texture.Linear(u, v) : s_Texture.Raw(u, v)));
                s_Colors[y * p_Size + x] = Vector3.Max(new Vector3(s_Color.X, s_Color.Y, s_Color.Z), Vector3.Zero);
            }
        });

        var s_Mean = Mean(s_Colors);
        var s_Scale = System.Math.Min(1, c_Brightest / System.Math.Max(System.Math.Max(s_Mean.X, s_Mean.Y), System.Math.Max(s_Mean.Z, 1e-3f)));
        return s_Colors.Select(p_Color => Vector3.Min(p_Color * s_Scale, Vector3.One)).ToArray();
    }

    /// <summary>The sampler of each read at a place, and how far the read goes in its texture for a metre.</summary>
    private List<(int Sampler, float Step)> Steps(double p_X, double p_Z, float[] p_Masks)
    {
        List<(int Sampler, Vector2 At)> Trace(double p_StepX, double p_StepZ)
        {
            var s_Trace = new List<(int, Vector2)>();
            m_Run.Value!.Trace(s_Trace, p_X + p_StepX, p_Z + p_StepZ, p_Masks);
            return s_Trace;
        }

        var (s_Start, s_X, s_Z) = (Trace(0, 0), Trace(1, 0), Trace(0, 1));
        return s_Start.Select((p_Read, i) => (p_Read.Sampler, System.Math.Max((s_X[i].At - p_Read.At).Length(), (s_Z[i].At - p_Read.At).Length()))).ToList();
    }

    /// <summary>The reads that follow the place by a texture that is spread over more than <see cref="c_Tiled"/>.</summary>
    private TextureSampler?[] FindReads(double p_Detail) => Steps(0, 0, new float[4]).Select(p_Read =>
    {
        if (m_Sources[p_Read.Sampler]?.Image is not { Kind: TextureKind.Texture2D } s_Image || !(p_Read.Step > 0) || p_Read.Step * c_Tiled > 1)
            return null;

        var s_Level = (int)System.Math.Clamp(System.Math.Round(StableMath.Log2(System.Math.Max(p_Read.Step * p_Detail * s_Image.Width, 1))), 0, s_Image.MipCount - 1);
        return new TextureSampler(s_Image, s_Level);
    }).ToArray();

    /// <summary>The registers of the shaders on one thread.</summary>
    private sealed class Run
    {
        private readonly GroundShader m_Shader;
        private readonly ShaderProgram.State m_Vertex, m_Pixel;
        private readonly float[] m_Masks = new float[4];
        private readonly ShaderProgram.SampleTexture m_Sample;
        private readonly (int Pixel, int Vertex)[] m_Inputs;
        private readonly int m_Camera;
        private readonly bool m_IsPicture;
        private List<(int Sampler, Vector2 At)>? m_Trace;
        private (HashSet<int> Reads, Vector4 Value)? m_Texel;
        private int m_Read;

        public Run(GroundShader p_Shader, float p_Step, float p_Slope)
        {
            m_Shader = p_Shader;
            m_Sample = Sample;
            var s_Pass = p_Shader.m_Pass;
            (m_Vertex, m_Pixel) = (s_Pass.VertexShader.CreateState(), s_Pass.PixelShader.CreateState());
            m_Inputs = s_Pass.PixelShader.Inputs.Select(p_I => (p_I.Key, s_Pass.VertexShader.Outputs.Where(p_O => p_O.Value == p_I.Value).Select(p_O => p_O.Key).DefaultIfEmpty(-1).First())).ToArray();

            m_Camera = s_Pass.PixelShader.Constants.Where(p_C => p_C is { Set: ShaderConstant.Floats, Name: "cameraPos" }).Select(p_C => p_C.Register).FirstOrDefault(-1);

            m_IsPicture = s_Pass.Fragment.EndsWith(c_Picture, StringComparison.Ordinal);
            var s_MapAt = m_IsPicture && s_Pass.PixelShader.Constants.Any(p_C => p_C.Name.StartsWith(c_Craters, StringComparison.Ordinal)) ? c_CraterConstants : 0;

            // From metres to where a place is on the heights, and back.
            var s_Map = new Vector4((float)(1 / p_Shader.m_Size), (float)(1 / p_Shader.m_Size), 0.5f, 0.5f);
            if (Block(s_Pass.VertexShader) is { } s_Grid)
            {
                m_Vertex.Constants[s_Grid.Register] = m_IsPicture ? s_Map : new Vector4(1, (float)p_Shader.m_MaxHeight, 1, 0);
                if (!m_IsPicture)
                    m_Vertex.Constants[s_Grid.Register + 2] = s_Map;
            }

            foreach (var (s_Register, s_Value) in s_Pass.Constants)
                m_Pixel.Constants[s_Register] = s_Value;
            if (Block(s_Pass.PixelShader) is { } s_Block)
            {
                for (var i = 0; i < s_Block.Count; i++)
                {
                    ref var s_Value = ref m_Pixel.Constants[s_Block.Register + i];
                    s_Value = s_Value == s_HeightConstant ? new Vector4((float)p_Shader.m_MaxHeight, 0, 0, 0) : s_Value == s_SlopeConstant ? new Vector4(p_Step, p_Slope, 0, 0)
                        : i == s_MapAt ? s_Map : s_Value;
                }
            }

            MaterialReader.SetWhiteLight(s_Pass.PixelShader, m_Pixel);
        }

        private static ShaderConstant? Block(ShaderProgram p_Program) => p_Program.Constants.FirstOrDefault(p_C => p_C is { Set: ShaderConstant.Floats, Name: c_Constants });

        /// <summary>Sees where each texture is read at a place, from close by.</summary>
        public void Trace(List<(int Sampler, Vector2 At)> p_Trace, double p_X, double p_Z, ReadOnlySpan<float> p_Masks)
        {
            m_Trace = p_Trace;
            Color(p_X, p_Z, p_Masks, true);
            m_Trace = null;
        }

        /// <param name="p_IsNear">Whether it is seen from right above instead of from where players are.</param>
        /// <param name="p_Texel">What some of the reads give instead of what is at the place.</param>
        public Vector4 Color(double p_X, double p_Z, ReadOnlySpan<float> p_Masks, bool p_IsNear = false, (HashSet<int> Reads, Vector4 Value)? p_Texel = null)
        {
            m_Texel = p_Texel;
            p_Masks.CopyTo(m_Masks);
            m_Read = 0;
            foreach (var (s_Register, s_Semantic) in m_Shader.m_Pass.VertexShader.Inputs)
            {
                m_Vertex.Inputs[s_Register] = s_Semantic.Index switch
                {
                    0 => m_IsPicture ? new Vector4((float)p_X, 0, (float)p_Z, 1) : new Vector4((float)p_X, (float)p_Z, 0, 1),
                    1 => new Vector4((float)(2 * m_Shader.m_Height(p_X, p_Z) / m_Shader.m_MaxHeight - 1), 0, 0, 1),
                    // The masks are told apart by where they are read.
                    var i => new Vector4(2 * i - 4, 0, 2 * i - 3, 0),
                };
            }

            if (m_Camera >= 0)
            {
                const double c_Above = 5;
                var (s_X, s_Z) = p_IsNear ? (p_X, p_Z) : m_Shader.m_Viewer(p_X, p_Z);
                m_Pixel.Constants[m_Camera] = new Vector4((float)s_X, (float)(m_Shader.m_Height(s_X, s_Z) + c_Above), (float)s_Z, 1);
            }

            m_Shader.m_Pass.VertexShader.Run(m_Vertex, m_Sample);
            foreach (var (s_Pixel, s_Vertex) in m_Inputs)
                m_Pixel.Inputs[s_Pixel] = s_Vertex < 0 ? Vector4.Zero : m_Vertex.Outputs[s_Vertex];
            m_Shader.m_Pass.PixelShader.Run(m_Pixel, m_Sample);
            return m_Pixel.Outputs[0];
        }

        private Vector4 Sample(int p_Sampler, Vector4 p_TexCoord)
        {
            var s_Read = m_Read++;
            m_Trace?.Add((p_Sampler, new Vector2(p_TexCoord.X, p_TexCoord.Y)));
            if (m_Texel is { } s_Texel && s_Texel.Reads.Contains(s_Read))
                return s_Texel.Value;
            if (m_Shader.m_Sources[p_Sampler] is not { } s_Source)
                return Vector4.One;
            if (s_Source.IsHeight)
                return new Vector4((float)(m_Shader.m_Height((p_TexCoord.X - 0.5) * m_Shader.m_Size, (p_TexCoord.Y - 0.5) * m_Shader.m_Size) / m_Shader.m_MaxHeight));
            if (s_Source.IsMask)
                return new Vector4(m_Masks[(int)MathF.Round(p_TexCoord.X) & 3]);
            // While the reads are looked at, none is known yet.
            if (m_Shader.m_Reads is not { } s_Reads || s_Read >= s_Reads.Length || s_Reads[s_Read] is not { } s_Texture)
                return s_Source.Mean;
            return (s_Source.Image!.Options & TextureOptions.SrgbGamma) != 0 ? s_Texture.Linear(p_TexCoord.X, p_TexCoord.Y) : s_Texture.Raw(p_TexCoord.X, p_TexCoord.Y);
        }
    }
}
