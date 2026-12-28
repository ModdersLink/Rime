using System.Numerics;
using RimeLib.Math;
using RimeLib.Shader.Frostbite1_5;
using RimeLib.Texture.Images;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>
/// Draws a road or another mark on the ground by running its shader in plain white light, for each place across it and along it.
/// The shaders mix several textures, and fade them out at the sides by masks, so none of them alone looks like the road.
/// </summary>
internal sealed class RoadShader
{
    /// <summary>Texels of a side of the picture.</summary>
    private const int c_Side = 1024;

    /// <summary>What repeats this much off a whole number of times does not fit in the picture.</summary>
    private const float c_Whole = 0.01f;

    private const string c_Craters = "sampler_dynamicMask";

    private readonly MaterialPass m_Pass;
    private readonly Func<string, (TextureImage? Image, Vector4 Mean)> m_Textures;
    private readonly HashSet<int> m_Craters;

    /// <summary>How often the picture repeats for each step of the road's coordinate along it.</summary>
    public float Repeat { get; }

    private RoadShader(MaterialPass p_Pass, Func<string, (TextureImage? Image, Vector4 Mean)> p_Textures, bool p_IsRoad)
    {
        (m_Pass, m_Textures) = (p_Pass, p_Textures);
        m_Craters = p_Pass.PixelShader.Constants.Where(p_C => p_C.Set == ShaderConstant.Samplers && p_C.Name.StartsWith(c_Craters, StringComparison.Ordinal)).Select(p_C => p_C.Register).ToHashSet();
        // The picture has what repeats most often once. Marks have their picture once in all.
        Repeat = p_IsRoad ? Steps().Where(p_S => p_S.Across.Y == 0 && p_S.Along is { X: 0, Y: > 0 }).Select(p_S => p_S.Along.Y).DefaultIfEmpty(1).Max() : 1;
    }

    /// <returns>None when the game has no program for the shader. It does not draw what has that one.</returns>
    public static RoadShader? Of(ShaderDatabase p_Shaders, string p_Shader, Func<string, (TextureImage? Image, Vector4 Mean)> p_Textures, bool p_IsRoad) =>
        p_Shaders.Passes(p_Shader).Where(p_P => p_P.Textures.Count > 0 && p_P.PixelShader.Constants.Any(p_C => p_C.Name.StartsWith("outdoorLight", StringComparison.Ordinal)))
            .MinBy(p_P => p_P.PixelShader.Constants.Count) is { } s_Pass ? new RoadShader(s_Pass, p_Textures, p_IsRoad) : null;

    /// <summary>The road from one side to the other along x, and one repeat of it along y. The alpha is how much it covers.</summary>
    public TextureImage Picture()
    {
        var s_Reads = Steps().Select(Reader).ToArray();
        var s_Texels = new Vector4[c_Side * c_Side];
        using var s_Runs = new ThreadLocal<Run>(() => new Run(this));
        Parallel.For(0, c_Side, y =>
        {
            for (var x = 0; x < c_Side; x++)
                s_Texels[y * c_Side + x] = Unmixed(s_Runs.Value!.Color((x + 0.5f) / c_Side, (y + 0.5f) / c_Side / Repeat, (p_Read, _, p_At) => s_Reads[p_Read](p_At)));
        });
        return PaintedTexture.Create(c_Side, c_Side, s_Texels);
    }

    // The colours come multiplied with what they cover.
    private static Vector4 Unmixed(Vector4 p_Color)
    {
        const float c_Nothing = 1e-3f;
        var s_Alpha = System.Math.Clamp(p_Color.W, 0, 1);
        return new Vector4(Vector3.Clamp(new Vector3(p_Color.X, p_Color.Y, p_Color.Z) / System.Math.Max(s_Alpha, c_Nothing), Vector3.Zero, Vector3.One), s_Alpha);
    }

    /// <summary>The value of a texture without a place to read it at.</summary>
    private Vector4 Mean(int p_Sampler) => m_Pass.Textures.TryGetValue(p_Sampler, out var s_Name) ? m_Textures(s_Name).Mean : m_Craters.Contains(p_Sampler) ? Vector4.Zero : Vector4.One;

    /// <summary>For each read of the shader how far it goes in its texture for a step across the road and for one along it.</summary>
    private List<(int Sampler, Vector2 Across, Vector2 Along)> Steps()
    {
        var s_Run = new Run(this);
        List<(int Sampler, Vector2 At)> Trace(float p_U, float p_V)
        {
            var s_Trace = new List<(int, Vector2)>();
            s_Run.Color(p_U, p_V, (_, p_Sampler, p_At) =>
            {
                s_Trace.Add((p_Sampler, p_At));
                return Mean(p_Sampler);
            });
            return s_Trace;
        }

        var (s_Start, s_Across, s_Along) = (Trace(0, 0), Trace(1, 0), Trace(0, 1));
        return s_Start.Select((p_Read, i) => (p_Read.Sampler, s_Across[i].At - p_Read.At, s_Along[i].At - p_Read.At)).ToList();
    }

    /// <summary>What a read gives in the picture by where it is in the texture.</summary>
    private Func<Vector2, Vector4> Reader((int Sampler, Vector2 Across, Vector2 Along) p_Read)
    {
        var s_Mean = Mean(p_Read.Sampler);
        // Not a texture, or one that lies on the ground and not on the road.
        if (!m_Pass.Textures.TryGetValue(p_Read.Sampler, out var s_Name) || m_Textures(s_Name).Image is not { Kind: TextureKind.Texture2D } s_Image || p_Read.Across == Vector2.Zero && p_Read.Along == Vector2.Zero)
            return _ => s_Mean;

        var s_Texture = new TextureSampler(s_Image, System.Math.Clamp((int)StableMath.Log2((double)s_Image.Width / c_Side), 0, s_Image.MipCount - 1));
        var s_IsColor = (s_Image.Options & TextureOptions.SrgbGamma) != 0;
        // A paved road has a texture of one half, from the verge to the line in the middle, and the other half mirrors it.
        var s_IsHalf = MathF.Abs(p_Read.Across.X - 2) < c_Whole;
        float Mirrored(float p_X) => s_IsHalf ? 1 - MathF.Abs(1 - (p_X - 2 * MathF.Floor(p_X / 2))) : p_X;
        Vector4 At(Vector2 p_At) => s_IsColor ? s_Texture.Linear(Mirrored(p_At.X), p_At.Y) : s_Texture.Raw(Mirrored(p_At.X), p_At.Y);

        bool Fits(float p_Step) => MathF.Abs(p_Step / Repeat - MathF.Round(p_Step / Repeat)) < c_Whole;
        if (Fits(p_Read.Along.X) && Fits(p_Read.Along.Y))
            return At;
        if (p_Read is not { Along.X: 0, Across.Y: 0 })
            return _ => s_Mean;

        // It repeats at another length than the picture, which then has what it is like all along.
        var s_Columns = Enumerable.Range(0, s_Texture.Width).Select(x =>
        {
            var s_Sum = Vector4.Zero;
            for (var y = 0; y < s_Texture.Height; y++)
                s_Sum += At(new Vector2((x + 0.5f) / s_Texture.Width, (y + 0.5f) / s_Texture.Height));
            return s_Sum / s_Texture.Height;
        }).ToArray();
        return p_At =>
        {
            var x = Mirrored(p_At.X) * s_Columns.Length - 0.5f;
            var s_Left = (int)MathF.Floor(x);
            Vector4 Column(int p_X) => s_Columns[(p_X % s_Columns.Length + s_Columns.Length) % s_Columns.Length];
            return StableMath.Lerp(Column(s_Left), Column(s_Left + 1), x - s_Left);
        };
    }

    /// <summary>The registers of the shaders on one thread.</summary>
    private sealed class Run
    {
        private readonly RoadShader m_Shader;
        private readonly ShaderProgram.State m_Vertex, m_Pixel;
        private readonly (int Pixel, int Vertex)[] m_Inputs;

        public Run(RoadShader p_Shader)
        {
            m_Shader = p_Shader;
            var s_Pass = p_Shader.m_Pass;
            (m_Vertex, m_Pixel) = (s_Pass.VertexShader.CreateState(), s_Pass.PixelShader.CreateState());
            m_Inputs = s_Pass.PixelShader.Inputs.Select(p_I => (p_I.Key, s_Pass.VertexShader.Outputs.Where(p_O => p_O.Value == p_I.Value).Select(p_O => p_O.Key).DefaultIfEmpty(-1).First())).ToArray();
            foreach (var (s_Register, s_Value) in s_Pass.Constants)
                m_Pixel.Constants[s_Register] = s_Value;
            MaterialReader.SetWhiteLight(s_Pass.PixelShader, m_Pixel);
        }

        /// <param name="p_Read">Gives what is read by the number of the read, its sampler and where it is.</param>
        public Vector4 Color(float p_U, float p_V, Func<int, int, Vector2, Vector4> p_Read)
        {
            foreach (var (s_Register, s_Semantic) in m_Shader.m_Pass.VertexShader.Inputs)
            {
                m_Vertex.Inputs[s_Register] = s_Semantic.Index switch
                {
                    0 => Vector4.UnitW,
                    1 => new Vector4(p_U, p_V, 0, 1),
                    // How solid the road is there.
                    _ => Vector4.One,
                };
            }

            m_Shader.m_Pass.VertexShader.Run(m_Vertex, (_, _) => Vector4.One);
            foreach (var (s_Pixel, s_Vertex) in m_Inputs)
                m_Pixel.Inputs[s_Pixel] = s_Vertex < 0 ? Vector4.Zero : m_Vertex.Outputs[s_Vertex];
            var s_Read = 0;
            m_Shader.m_Pass.PixelShader.Run(m_Pixel, (p_Sampler, p_At) => p_Read(s_Read++, p_Sampler, new Vector2(p_At.X, p_At.Y)));
            return m_Pixel.Outputs[0];
        }
    }
}
