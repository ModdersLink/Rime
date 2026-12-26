using System.Numerics;
using RimeLib.Math;
using RimeLib.Shader.Frostbite1_5;
using RimeLib.Texture.Images;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>A pass run for one pixel, in plain white light from everywhere.</summary>
internal sealed class PassRun
{
    private const int c_Float2 = 1;
    private const int c_Float4 = 3;
    private const int c_HalfFormat = 15;
    private const int c_RowSize = 16;
    public const int c_VertexSize = 256;
    private readonly MaterialPass m_Pass;
    private readonly Func<int, Vector4> m_Mean;
    private readonly ShaderProgram.State m_Vertex;
    private readonly ShaderProgram.State m_Pixel;
    private readonly Dictionary<int, TexCoordMap?> m_Maps = [];
    // The vertex that the pass is seen on when no other is asked for.
    private readonly float[] m_Plain = new float[c_VertexSize / 2];
    private bool m_IsPlaced;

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
        MaterialReader.SetWhiteLight(p_Pass.VertexShader, m_Vertex, p_Pass.PixelShader);
        MaterialReader.SetWhiteLight(p_Pass.PixelShader, m_Pixel, p_Pass.VertexShader);
        FindMaps();
    }

    /// <summary>
    /// Leaves the sky dark and has the sun straight above the front of the surface. The shaders of plants make the light of the sky
    /// up to seven times brighter than the texture, with a hue of its own, and that of the sun is what most of a plant is seen in
    /// by day. Does nothing for a pass without the sun.
    /// </summary>
    public void UseSun()
    {
        var s_Sky = Color();
        var s_All = Registers("outdoorLightTopColor").Concat(Registers("outdoorLightBottomColor")).Concat(Registers("outdoorLightKeyColor")).Concat(Registers("outdoorLightDir"))
            .Select(p_R => (p_R.State, p_R.Register, Value: p_R.State.Constants[p_R.Register])).ToList();
        foreach (var (s_State, s_Register) in Registers("outdoorLightTopColor").Concat(Registers("outdoorLightBottomColor")))
            s_State.Constants[s_Register] = Vector4.Zero;
        foreach (var (s_State, s_Register) in Registers("outdoorLightKeyColor"))
            s_State.Constants[s_Register] = Vector4.One;

        // Some light comes through a leaf, so the side with the most is the front.
        var s_Best = (Light: 0f, Direction: Vector4.Zero);
        foreach (var s_Direction in new[] { -Vector4.UnitY, Vector4.UnitY })
        {
            Point(s_Direction);
            var s_Color = Color();
            var s_Light = s_Color.X + s_Color.Y + s_Color.Z;
            if (float.IsFinite(s_Light) && s_Light > s_Best.Light)
                s_Best = (s_Light, s_Direction);
        }

        const float c_Least = 0.05f;
        if (s_Best.Light > c_Least * (s_Sky.X + s_Sky.Y + s_Sky.Z))
            Point(s_Best.Direction);
        else
        {
            foreach (var (s_State, s_Register, s_Value) in s_All)
                s_State.Constants[s_Register] = s_Value;
        }

        void Point(Vector4 p_Direction)
        {
            foreach (var (s_State, s_Register) in Registers("outdoorLightDir"))
                s_State.Constants[s_Register] = p_Direction;
        }
    }

    /// <summary>Where the two shaders have a constant.</summary>
    private IEnumerable<(ShaderProgram.State State, int Register)> Registers(string p_Name) => new[] { (State: m_Vertex, Program: m_Pass.VertexShader), (State: m_Pixel, Program: m_Pass.PixelShader) }
        .SelectMany(p_P => p_P.Program.Constants.Where(p_C => p_C.Set == ShaderConstant.Floats && p_C.Name == p_Name).Select(p_C => (p_P.State, p_C.Register)));

    /// <summary>The same pass with a place in the level for a mesh that is drawn many times at once. Such a mesh has no normals without one.</summary>
    public PassRun Placed() => new(m_Pass, m_Mean) { m_IsPlaced = true };

    /// <summary>What the pixel shader gets for a vertex, for each of its inputs in turn.</summary>
    /// <param name="p_Vertex">The texture coordinates by half their offsets in the vertex.</param>
    public Vector4[] Interpolants(float[] p_Vertex)
    {
        RunVertex(p_Vertex);
        return m_Pass.PixelShader.Inputs.Keys.Select(p_Register => m_Pixel.Inputs[p_Register]).ToArray();
    }

    /// <summary>The registers of the pixel shader in the same light, for another thread.</summary>
    public ShaderProgram.State CreatePixel()
    {
        var s_State = m_Pass.PixelShader.CreateState();
        m_Pixel.Constants.CopyTo(s_State.Constants, 0);
        return s_State;
    }

    /// <summary>The colour with each texture at its mean.</summary>
    public Vector4 Color()
    {
        RunVertex(m_Plain);
        m_Pass.PixelShader.Run(m_Pixel, (p_Sampler, _) => m_Mean(p_Sampler));
        return m_Pixel.Outputs[0];
    }

    /// <summary>Where the texture is read, none when that does not follow from one pair of texture coordinates.</summary>
    public TexCoordMap? Map(int p_Register) => m_Maps.GetValueOrDefault(p_Register);

    /// <summary>The colour with one texture at the given texel, and the others at their means.</summary>
    private Vector4 Shade(int p_Register, Vector4 p_Texel)
    {
        RunVertex(m_Plain);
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

    /// <summary>
    /// How much of the light of the sun the surface mirrors, as the mean over the angles that it can be seen at while the sun is
    /// right above it. None for a shader that mirrors nothing.
    /// </summary>
    public float Shine()
    {
        const string c_Mirrored = "outdoorLightKeySpecularColor", c_Camera = "cameraPos";
        const int c_Steps = 8;
        const double c_Distance = 10;
        var s_Constants = m_Pass.PixelShader.Constants.Where(p_C => p_C.Set == ShaderConstant.Floats).ToList();
        if (s_Constants.Where(p_C => p_C.Name.StartsWith(c_Mirrored, StringComparison.Ordinal)).Select(p_C => (int?)p_C.Register).FirstOrDefault() is not { } s_Light)
            return 0;

        var s_Cameras = Registers(c_Camera).ToList();
        var (s_Dark, s_Usual) = (m_Pixel.Constants[s_Light], s_Cameras.Select(p_C => p_C.State.Constants[p_C.Register]).ToList());
        var s_Sum = 0f;
        for (var i = 0; i < c_Steps; i++)
        {
            var (s_Sin, s_Cos) = StableMath.SinCos(System.Math.PI / 2 * (i + 0.5) / c_Steps);
            foreach (var (s_State, s_Register) in s_Cameras)
                s_State.Constants[s_Register] = new Vector4((float)(c_Distance * s_Sin), (float)(c_Distance * s_Cos), 0, 1);
            m_Pixel.Constants[s_Light] = s_Dark with { X = 0, Y = 0, Z = 0 };
            var s_Without = Color();
            m_Pixel.Constants[s_Light] = s_Dark with { X = 1, Y = 1, Z = 1 };
            var s_Change = Color() - s_Without;
            s_Sum += System.Math.Max(0, (s_Change.X + s_Change.Y + s_Change.Z) / 3);
        }

        m_Pixel.Constants[s_Light] = s_Dark;
        foreach (var ((s_State, s_Register), s_Camera) in s_Cameras.Zip(s_Usual))
            s_State.Constants[s_Register] = s_Camera;
        return float.IsFinite(s_Sum) ? s_Sum / c_Steps : 0;
    }

    /// <summary>
    /// The colour and the alpha for each texel of a texture. The textures that lie at the same place are read there, and the others
    /// have their means. An alpha of the reference of the pass or more comes out as a half or more.
    /// </summary>
    public Vector4[] Paint(IReadOnlyDictionary<int, (TextureSampler Texture, bool IsColor)> p_Textures, int p_Width, int p_Height)
    {
        const float c_Half = 0.5f;
        RunVertex(m_Plain);
        var s_Reference = m_Pass.IsAlphaTested ? System.Math.Clamp(m_Pass.AlphaReference / (float)byte.MaxValue, 1f / byte.MaxValue, 1 - 1f / byte.MaxValue) : c_Half;
        var s_Colors = new Vector4[p_Width * p_Height];
        Parallel.For(0, p_Height, CreatePixel, (y, _, p_State) =>
        {
            for (var x = 0; x < p_Width; x++)
            {
                var (u, v) = ((x + 0.5f) / p_Width, (y + 0.5f) / p_Height);
                foreach (var s_Register in m_Pass.PixelShader.Inputs.Keys)
                    p_State.Inputs[s_Register] = m_Pixel.Inputs[s_Register];
                m_Pass.PixelShader.Run(p_State, (p_Sampler, _) => !p_Textures.TryGetValue(p_Sampler, out var s_Source) ? m_Mean(p_Sampler) : s_Source.IsColor ? s_Source.Texture.Linear(u, v) : s_Source.Texture.Raw(u, v));
                var s_Color = p_State.Outputs[0];
                s_Color.W = s_Color.W < s_Reference ? c_Half * s_Color.W / s_Reference : c_Half + c_Half * (s_Color.W - s_Reference) / (1 - s_Reference);
                s_Colors[y * p_Width + x] = s_Color;
            }

            return p_State;
        }, _ => { });
        return s_Colors;
    }

    /// <summary>Moves each number of the vertex that may be a texture coordinate, and sees which texture is read elsewhere.</summary>
    private void FindMaps()
    {
        var s_Start = ReadCoordinates(new float[c_VertexSize / 2]);
        var s_Slopes = new Dictionary<int, List<(int Offset, Vector2 Slope)>>();
        var s_Moving = new HashSet<int>();
        foreach (var s_Offset in TexCoordOffsets())
        {
            var s_Vertex = new float[c_VertexSize / 2];
            s_Vertex[s_Offset / 2] = 1;
            foreach (var (s_Sampler, s_Coordinate) in ReadCoordinates(s_Vertex))
            {
                if (s_Coordinate - s_Start.GetValueOrDefault(s_Sampler) is var s_Slope && s_Slope.LengthSquared() > 0)
                {
                    s_Moving.Add(s_Offset);
                    (s_Slopes.TryGetValue(s_Sampler, out var s_List) ? s_List : s_Slopes[s_Sampler] = []).Add((s_Offset, s_Slope));
                }
            }
        }

        // Four numbers that no texture is read by are how light the vertex is.
        foreach (var s_Element in m_Pass.Declaration.Where(p_E => p_E.Stream == 0 && p_E.Format == c_HalfFormat + 1 && Usage(p_E) == GeometryElement.Generic))
        {
            if (!Enumerable.Range(0, 4).Any(p_I => s_Moving.Contains(s_Element.Offset + 2 * p_I)))
                Array.Fill(m_Plain, 1, s_Element.Offset / 2, 4);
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
                // The rows of its own matrix, for a mesh that is drawn many times at once.
                _ when m_IsPlaced && s_Element is { Format: c_Float4, Stream: > 0, Offset: < 3 * c_RowSize } => new Vector4(s_Element.Offset == 0 ? 1 : 0, s_Element.Offset == c_RowSize ? 1 : 0, s_Element.Offset == 2 * c_RowSize ? 1 : 0, 0),
                _ => Vector4.Zero,
            };
        }

        m_Pass.VertexShader.Run(m_Vertex, (_, _) => Vector4.Zero);
        foreach (var (s_Register, s_Semantic) in m_Pass.PixelShader.Inputs)
            m_Pixel.Inputs[s_Register] = m_Pass.VertexShader.Outputs.Where(p_O => p_O.Value == s_Semantic).Select(p_O => m_Vertex.Outputs[p_O.Key]).FirstOrDefault();
    }
}
