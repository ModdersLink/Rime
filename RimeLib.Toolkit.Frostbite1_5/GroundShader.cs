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

    private readonly MaterialPass m_Pass;
    private readonly Func<double, double, double> m_Height;
    private readonly double m_MaxHeight;
    private readonly double m_Size;
    private readonly Source?[] m_Sources = new Source?[16];
    private readonly ThreadLocal<Run> m_Run;

    /// <summary>For each read of the shader in turn the mip level to read at the place. None for a mean.</summary>
    private readonly TextureSampler?[] m_Reads;

    /// <param name="p_Textures">Gives a texture and the mean of its colours by its name.</param>
    /// <param name="p_Size">Metres of a side of the square around the origin that the heights are for.</param>
    /// <param name="p_Spacing">Metres between two heights.</param>
    /// <param name="p_Detail">Metres between two places whose colours are asked for.</param>
    public GroundShader(MaterialPass p_Pass, Func<string, (TextureImage? Image, Vector4 Mean)> p_Textures, Func<double, double, double> p_Height, double p_MaxHeight, double p_Size,
        double p_Spacing, double p_Detail)
    {
        (m_Pass, m_Height, m_MaxHeight, m_Size) = (p_Pass, p_Height, p_MaxHeight, p_Size);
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
    public Vector3 Color(double p_X, double p_Z, ReadOnlySpan<float> p_Masks)
    {
        var s_Color = m_Run.Value!.Color(p_X, p_Z, p_Masks);
        return Vector3.Clamp(new Vector3(s_Color.X, s_Color.Y, s_Color.Z), Vector3.Zero, Vector3.One);
    }

    /// <summary>Moves the place by a metre and sees how far each read goes in its texture.</summary>
    private TextureSampler?[] FindReads(double p_Detail)
    {
        var s_Run = m_Run.Value!;
        var (s_Masks, s_Start, s_X, s_Z) = (new float[4], new List<(int Sampler, Vector2 At)>(), new List<(int Sampler, Vector2 At)>(), new List<(int Sampler, Vector2 At)>());
        s_Run.Trace(s_Start, 0, 0, s_Masks);
        s_Run.Trace(s_X, 1, 0, s_Masks);
        s_Run.Trace(s_Z, 0, 1, s_Masks);
        return s_Start.Select((p_Read, i) =>
        {
            if (m_Sources[p_Read.Sampler]?.Image is not { Kind: TextureKind.Texture2D } s_Image)
                return null;

            var s_Step = System.Math.Max((s_X[i].At - p_Read.At).Length(), (s_Z[i].At - p_Read.At).Length());
            if (!(s_Step > 0) || s_Step * c_Tiled > 1)
                return null;

            var s_Level = (int)System.Math.Clamp(System.Math.Round(StableMath.Log2(System.Math.Max(s_Step * p_Detail * s_Image.Width, 1))), 0, s_Image.MipCount - 1);
            return new TextureSampler(s_Image, s_Level);
        }).ToArray();
    }

    /// <summary>The registers of the shaders on one thread.</summary>
    private sealed class Run
    {
        private readonly GroundShader m_Shader;
        private readonly ShaderProgram.State m_Vertex, m_Pixel;
        private readonly float[] m_Masks = new float[4];
        private readonly ShaderProgram.SampleTexture m_Sample;
        private readonly (int Pixel, int Vertex)[] m_Inputs;
        private List<(int Sampler, Vector2 At)>? m_Trace;
        private int m_Read;

        public Run(GroundShader p_Shader, float p_Step, float p_Slope)
        {
            m_Shader = p_Shader;
            m_Sample = Sample;
            var s_Pass = p_Shader.m_Pass;
            (m_Vertex, m_Pixel) = (s_Pass.VertexShader.CreateState(), s_Pass.PixelShader.CreateState());
            m_Inputs = s_Pass.PixelShader.Inputs.Select(p_I => (p_I.Key, s_Pass.VertexShader.Outputs.Where(p_O => p_O.Value == p_I.Value).Select(p_O => p_O.Key).DefaultIfEmpty(-1).First())).ToArray();

            // From metres to where a place is on the heights, and back.
            var s_Map = new Vector4((float)(1 / p_Shader.m_Size), (float)(1 / p_Shader.m_Size), 0.5f, 0.5f);
            if (Block(s_Pass.VertexShader) is { } s_Grid)
            {
                m_Vertex.Constants[s_Grid.Register] = new Vector4(1, (float)p_Shader.m_MaxHeight, 1, 0);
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
                        : i == 0 ? s_Map : s_Value;
                }
            }

            MaterialReader.SetWhiteLight(s_Pass.PixelShader, m_Pixel);
        }

        private static ShaderConstant? Block(ShaderProgram p_Program) => p_Program.Constants.FirstOrDefault(p_C => p_C is { Set: ShaderConstant.Floats, Name: c_Constants });

        public void Trace(List<(int Sampler, Vector2 At)> p_Trace, double p_X, double p_Z, ReadOnlySpan<float> p_Masks)
        {
            m_Trace = p_Trace;
            Color(p_X, p_Z, p_Masks);
            m_Trace = null;
        }

        public Vector4 Color(double p_X, double p_Z, ReadOnlySpan<float> p_Masks)
        {
            p_Masks.CopyTo(m_Masks);
            m_Read = 0;
            foreach (var (s_Register, s_Semantic) in m_Shader.m_Pass.VertexShader.Inputs)
            {
                m_Vertex.Inputs[s_Register] = s_Semantic.Index switch
                {
                    0 => new Vector4((float)p_X, (float)p_Z, 0, 1),
                    1 => new Vector4((float)(2 * m_Shader.m_Height(p_X, p_Z) / m_Shader.m_MaxHeight - 1), 0, 0, 1),
                    // The masks are told apart by where they are read.
                    var i => new Vector4(2 * i - 4, 0, 2 * i - 3, 0),
                };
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
