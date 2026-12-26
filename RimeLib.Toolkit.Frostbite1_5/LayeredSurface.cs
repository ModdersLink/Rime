using System.Collections.Concurrent;
using System.Numerics;
using RimeLib.Math;
using RimeLib.Shader.Frostbite1_5;
using RimeLib.Texture.Images;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>Triangles with all the texture coordinates that their vertices have.</summary>
/// <param name="TexCoords">Each pair of coordinates by its offset in the vertex.</param>
/// <param name="Lod">The LOD that they are of, from 0 for the finest.</param>
internal sealed record SurfaceGeometry(Vector3[] Positions, IReadOnlyList<(int Offset, bool IsHalf, Vector2[] Values)> TexCoords, int[] Indices, int Lod = 0);

/// <summary>
/// A material that blends several textures at several texture coordinates, as two: one that covers the model as its masks do,
/// with the colour that the shader gives each place, and the finest of its own textures for what the first one is too coarse for.
/// Their product is the colour.
/// </summary>
/// <remarks>
/// The walls of the game are plaster that is worn down to the bricks. One texture has both, and what the plaster looks like
/// without them in its alpha. A mask for the whole house says where the bricks come out, so the texture alone looks like
/// camouflage.
/// </remarks>
internal sealed class LayeredSurface
{
    /// <summary>How much of the squared colour may be off before a material needs more than one texture and a tint.</summary>
    private const float c_Tolerance = 0.02f;

    /// <summary>How much of the error with no fine texture one has to leave at most.</summary>
    private const float c_Gain = 0.92f;

    /// <summary>The change of the colour, from a texture black to it white, that makes it count.</summary>
    private const float c_Influence = 0.01f;

    /// <summary>About the metres of a texel of the texture that covers the model, twice as many for each further LOD, and its least and most texels on a side.</summary>
    private const float c_TexelSize = 0.04f;
    private const int c_MinSize = 64, c_MaxSize = 1024;

    /// <summary>Metres across which a fine texture has to follow the shader, and between two points that are compared.</summary>
    private const float c_PatchSize = 0.5f, c_PointSize = 0.02f;
    private const int c_Patches = 64, c_Points = 24, c_ReliefPoints = 4;

    /// <summary>The textures that all models use.</summary>
    private const string c_Shared = "textures/";

    /// <summary>The colour of a fine texture that changes nothing.</summary>
    private const float c_Neutral = 0.5f;

    private static readonly Vector3 s_One = Vector3.One;

    private readonly MaterialPass m_Pass;
    private readonly PassRun m_Run;
    private readonly Func<string, (TextureImage? Image, Vector4 Mean)> m_Textures;
    private readonly int[] m_Inputs;

    /// <summary>The square root of how much of a texture a square metre takes, by the register of the texture.</summary>
    private readonly Dictionary<int, float> m_Densities = [];

    /// <summary>The registers of the textures of which the model has only a part, as of a sheet of pictures. The mip levels of such a one mix them.</summary>
    private readonly HashSet<int> m_Sheets = [];

    /// <summary>The part of the surface that has the relief of a texture of normals, by the register of the texture.</summary>
    private readonly Dictionary<int, float> m_Reliefs = [];

    /// <summary>What the colours of the texture that covers the model are multiplied by for the mean of the surface as it is seen from close by.</summary>
    private Vector3 m_Correction = s_One;

    private readonly List<(Vector4[] Inputs, Vector2 A, Vector2 B, Vector2 C)> m_Triangles = [];
    private float m_Density;
    private int m_Lod;

    /// <summary>What shares a texture with the material: what has its textures in the same folder, and is of the same LOD.</summary>
    public string Family => $"{m_Pass.Textures.OrderBy(p_T => p_T.Key).Where(p_T => m_Run.Map(p_T.Key) == MainMap).Select(p_T => p_T.Value[..System.Math.Max(0, p_T.Value.LastIndexOf('/'))])
        .OrderBy(p_Folder => p_Folder.StartsWith(c_Shared, StringComparison.OrdinalIgnoreCase)).First()}#{m_Lod}".ToLowerInvariant();

    /// <summary>The texels on a side of the texture that covers the model.</summary>
    public int Size => (int)System.Math.Clamp(StableMath.Exp2(System.Math.Round(-StableMath.Log2(c_TexelSize * (1 << m_Lod) * m_Density))), c_MinSize, c_MaxSize >> m_Lod);

    /// <summary>Whether a texture has much smaller texels than the one that covers the model. Only then is it any use as the fine one.</summary>
    private bool IsFine(int p_Register) =>
        m_Textures(m_Pass.Textures[p_Register]).Image is { } s_Image && m_Densities.GetValueOrDefault(p_Register) * System.Math.Max(s_Image.Width, s_Image.Height) > 2 * m_Density * Size;

    /// <summary>Where the texture that covers the model is on the vertices.</summary>
    public TexCoordMap MainMap { get; private set; }

    /// <summary>The fine texture. None when there is nothing finer than what the other one has.</summary>
    public DetailTexture? Detail { get; private set; }

    /// <summary>The colours that are off with one texture and a tint, and with the two textures at a small place, as shares of the squared colour.</summary>
    public (float Single, float Layered) Error { get; private set; }

    /// <summary>What the colour gets more in each channel, for a material that is all but black. Such a one has no fine texture, as that would be as dark.</summary>
    public float Lift { get; private set; }

    /// <summary>A texture of the shader, or one channel of it as a grey.</summary>
    public sealed record DetailTexture(int Register, string Texture, int? Channel)
    {
        /// <summary>The name of the picture that <see cref="LayeredSurface.Grey"/> draws.</summary>
        public string Name => Channel is { } s_Channel ? $"{Texture}#{"rgba"[s_Channel]}" : Texture;
    }

    private LayeredSurface(MaterialPass p_Pass, PassRun p_Run, Func<string, (TextureImage? Image, Vector4 Mean)> p_Textures)
    {
        (m_Pass, m_Run, m_Textures) = (p_Pass, p_Run, p_Textures);
        m_Inputs = p_Pass.PixelShader.Inputs.Keys.ToArray();
    }

    /// <param name="p_Single">The register of the texture that the material would have alone, or -1, and the tint for it.</param>
    /// <returns>None for a material that one texture and a tint describe, or whose triangles do not say where its textures are.</returns>
    public static LayeredSurface? Create(MaterialPass p_Pass, PassRun p_Run, Func<string, (TextureImage? Image, Vector4 Mean)> p_Textures, SurfaceGeometry p_Geometry,
        (int Register, Vector3 Tint) p_Single)
    {
        var s_Surface = new LayeredSurface(p_Pass, p_Run, p_Textures) { m_Lod = p_Geometry.Lod };
        return s_Surface.FindMain(p_Geometry) && s_Surface.FindDetail(p_Geometry, p_Single) ? s_Surface : null;
    }

    private static IEnumerable<(int A, int B, int C)> Triangles(SurfaceGeometry p_Geometry)
    {
        for (var i = 0; i + 2 < p_Geometry.Indices.Length; i += 3)
            yield return (p_Geometry.Indices[i], p_Geometry.Indices[i + 1], p_Geometry.Indices[i + 2]);
    }

    private static float Area(SurfaceGeometry p_Geometry, (int A, int B, int C) p_T) =>
        Vector3.Cross(p_Geometry.Positions[p_T.B] - p_Geometry.Positions[p_T.A], p_Geometry.Positions[p_T.C] - p_Geometry.Positions[p_T.A]).Length() / 2;

    private static float Cross(Vector2 p_A, Vector2 p_B) => p_A.X * p_B.Y - p_A.Y * p_B.X;

    /// <summary>The coordinates of a texture for each vertex. None when the vertices do not have them, or nonsense.</summary>
    private static Vector2[]? Coordinates(SurfaceGeometry p_Geometry, TexCoordMap p_Map)
    {
        const float c_Far = 1000;
        var s_Values = p_Geometry.TexCoords.FirstOrDefault(p_Set => p_Set.Offset == p_Map.Offset).Values;
        if (s_Values == null || p_Geometry.Indices.Any(i => !(MathF.Abs(s_Values[i].X) + MathF.Abs(s_Values[i].Y) < c_Far)))
            return null;
        return s_Values.Select(p_V => StableMath.Transform(p_V, p_Map.Transform)).ToArray();
    }

    /// <summary>Whether most of the surface has the relief of a texture of normals. The bricks of a wall may be in it where the plaster is off, and masked where it is not.</summary>
    public bool HasRelief(int p_Register) => m_Reliefs.GetValueOrDefault(p_Register) > 0.5f;

    private bool IsPicture(int p_Register) =>
        m_Pass.Textures.TryGetValue(p_Register, out var s_Name) && m_Textures(s_Name).Image is { Kind: TextureKind.Texture2D } s_Image && !MaterialReader.IsNormal(s_Image);

    /// <summary>
    /// Finds the coordinates that cover the model with the fewest triangles on each other, and of those the coarsest, as each
    /// place needs a texel of its own.
    /// </summary>
    private bool FindMain(SurfaceGeometry p_Geometry)
    {
        const float c_Close = 1.6f, c_Sheet = 0.5f;
        var s_Area = Triangles(p_Geometry).Sum(p_T => Area(p_Geometry, p_T));
        if (!(s_Area > 0))
            return false;

        var s_Maps = new List<(TexCoordMap Map, float Density, float Overlap)>();
        foreach (var s_Register in m_Pass.Textures.Keys.Order().Where(IsPicture))
        {
            if (m_Run.Map(s_Register) is not { } s_Map)
                continue;
            if (Coordinates(p_Geometry, s_Map) is not { } s_Points)
                return false;

            var s_Taken = Triangles(p_Geometry).Sum(p_T => MathF.Abs(Cross(s_Points[p_T.B] - s_Points[p_T.A], s_Points[p_T.C] - s_Points[p_T.A])) / 2);
            m_Densities[s_Register] = MathF.Sqrt(s_Taken / s_Area);
            var (s_Overlap, s_Part) = Cover(Triangles(p_Geometry).Select(p_T => (s_Points[p_T.A], s_Points[p_T.B], s_Points[p_T.C])));
            if (s_Part < c_Sheet)
                m_Sheets.Add(s_Register);
            if (s_Taken > 0 && m_Run.Influence(s_Register).Color > c_Influence)
                s_Maps.Add((s_Map, m_Densities[s_Register], s_Overlap));
        }

        if (s_Maps.Count == 0)
            return false;

        var s_Least = s_Maps.Min(p_M => p_M.Overlap);
        (MainMap, m_Density, _) = s_Maps.Where(p_M => p_M.Overlap <= c_Close * s_Least).MinBy(p_M => p_M.Density);
        m_Sheets.RemoveWhere(p_Register => m_Run.Map(p_Register) == MainMap);
        return true;
    }

    /// <summary>How many triangles lie on a place of a texture that has any, and the part of the texture that has.</summary>
    private static (float Overlap, float Part) Cover(IEnumerable<(Vector2 A, Vector2 B, Vector2 C)> p_Triangles)
    {
        const int c_Size = 64;
        var (s_Hits, s_Covered) = (0L, new bool[c_Size * c_Size]);
        foreach (var (a, b, c) in p_Triangles)
        {
            foreach (var (x, y, _) in Texels(a, b, c, c_Size))
            {
                s_Hits++;
                s_Covered[Wrap(y, c_Size) * c_Size + Wrap(x, c_Size)] = true;
            }
        }

        var s_Count = s_Covered.Count(p_C => p_C);
        return ((float)s_Hits / System.Math.Max(1, s_Count), (float)s_Count / s_Covered.Length);
    }

    private static int Wrap(int p_Value, int p_Size) => (p_Value % p_Size + p_Size) % p_Size;

    /// <summary>The texels whose middles are in a triangle, with the shares of its corners there. One for a triangle that has none.</summary>
    private static IEnumerable<(int X, int Y, Vector3 Shares)> Texels(Vector2 p_A, Vector2 p_B, Vector2 p_C, int p_Size)
    {
        var (a, b, c) = (p_A * p_Size - new Vector2(0.5f), p_B * p_Size - new Vector2(0.5f), p_C * p_Size - new Vector2(0.5f));
        var s_Area = Cross(b - a, c - a);
        var s_Any = false;
        if (s_Area != 0)
        {
            var (s_Min, s_Max) = (Vector2.Min(a, Vector2.Min(b, c)), Vector2.Max(a, Vector2.Max(b, c)));
            for (var y = (int)MathF.Ceiling(s_Min.Y); y <= s_Max.Y; y++)
            for (var x = (int)MathF.Ceiling(s_Min.X); x <= s_Max.X; x++)
            {
                var s_At = new Vector2(x, y);
                var s_Shares = new Vector3(Cross(c - b, s_At - b), Cross(a - c, s_At - c), Cross(b - a, s_At - a)) / s_Area;
                if (s_Shares.X < 0 || s_Shares.Y < 0 || s_Shares.Z < 0)
                    continue;
                s_Any = true;
                yield return (x, y, s_Shares);
            }
        }

        if (!s_Any)
        {
            var s_Middle = (a + b + c) / 3;
            yield return ((int)MathF.Round(s_Middle.X), (int)MathF.Round(s_Middle.Y), new Vector3(1 / 3f));
        }
    }

    private float[] Vertex(SurfaceGeometry p_Geometry, int p_Index)
    {
        var s_Vertex = new float[PassRun.c_VertexSize / 2];
        foreach (var (s_Offset, s_IsHalf, s_Values) in p_Geometry.TexCoords)
            (s_Vertex[s_Offset / 2], s_Vertex[s_Offset / 2 + (s_IsHalf ? 1 : 2)]) = (Finite(s_Values[p_Index].X), Finite(s_Values[p_Index].Y));
        return s_Vertex;
    }

    private static float Finite(float p_Value) => float.IsFinite(p_Value) ? p_Value : 0;

    /// <summary>The colours of small places of the surface, and the texels that they are made of, tell which texture they follow.</summary>
    private bool FindDetail(SurfaceGeometry p_Geometry, (int Register, Vector3 Tint) p_Single)
    {
        var s_Triangles = Triangles(p_Geometry).ToList();
        var s_Areas = new float[s_Triangles.Count];
        var s_Sum = 0f;
        for (var i = 0; i < s_Areas.Length; i++)
            s_Areas[i] = s_Sum += Area(p_Geometry, s_Triangles[i]);

        var s_Random = new Random(1);
        Vector3 Shares()
        {
            var (u, v) = (s_Random.NextSingle(), s_Random.NextSingle());
            return u + v > 1 ? new Vector3(u + v - 1, 1 - u, 1 - v) : new Vector3(1 - u - v, u, v);
        }

        var s_Inputs = new Dictionary<int, Vector4[]>();
        Vector4[] Inputs(int p_V) => s_Inputs.TryGetValue(p_V, out var s_Known) ? s_Known : s_Inputs[p_V] = m_Run.Interpolants(Vertex(p_Geometry, p_V));

        // What the coarse textures do is for the other texture to have, so they stay as they are in the middle of the place.
        var (s_Pixel, s_Held) = (new Pixel(this, c_PointSize), new Pixel(this, c_PointSize, p_Holds: true));
        var s_Candidates = Candidates().ToList();
        var (s_Off, s_All, s_Mean) = (0f, 0f, Vector3.Zero);
        // Square roots, so that what is on all of the surface counts for more than an edge that is far off in a few places.
        var (s_Errors, s_Roots) = (new float[s_Candidates.Count + 1], new float[s_Candidates.Count + 1]);
        var s_Reliefs = m_Pass.Textures.Keys.Order().Where(p_R => m_Textures(m_Pass.Textures[p_R]).Image is { } s_Image && MaterialReader.IsNormal(s_Image)).Select(p_R => (Register: p_R, Test: new ReliefTest(this, p_R))).ToList();
        foreach (var (s_Register, _) in s_Reliefs)
            m_Reliefs[s_Register] = 0;
        var s_Placed = s_Reliefs.Count > 0 ? m_Run.Placed() : null;
        var (s_Colors, s_Texels) = (new Vector3[c_Points], new Vector3[c_Points, s_Candidates.Count + 1]);
        for (var s_Patch = 0; s_Patch < c_Patches; s_Patch++)
        {
            var s_Found = Array.BinarySearch(s_Areas, s_Random.NextSingle() * s_Sum);
            var (a, b, c) = s_Triangles[System.Math.Min(s_Found < 0 ? ~s_Found : s_Found, s_Triangles.Count - 1)];
            var s_Corners = new[] { a, b, c }.SelectMany(Inputs).ToArray();
            var s_Turned = s_Placed == null ? [] : new[] { a, b, c }.SelectMany(p_V => s_Placed.Interpolants(Vertex(p_Geometry, p_V))).ToArray();
            Vector3 Point(Vector3 p_Shares) => p_Geometry.Positions[a] * p_Shares.X + p_Geometry.Positions[b] * p_Shares.Y + p_Geometry.Positions[c] * p_Shares.Z;
            var s_Middle = Shares();
            s_Held.Release();
            for (var i = 0; i < c_Points; i++)
            {
                var s_Other = Shares();
                var s_Distance = Vector3.Distance(Point(s_Middle), Point(s_Other));
                var s_At = StableMath.Lerp(s_Middle, s_Other, System.Math.Min(1, c_PatchSize / System.Math.Max(s_Distance, 1e-6f)));
                var s_Color = s_Pixel.Shade(s_Corners, s_At);
                foreach (var (s_Register, s_Test) in s_Reliefs.Where(_ => i < c_ReliefPoints))
                    m_Reliefs[s_Register] += s_Test.IsSeen(s_Turned, s_At, s_Color) ? 1f / (c_Patches * c_ReliefPoints) : 0;
                var s_Alone = p_Single.Tint * (p_Single.Register < 0 ? s_One : s_Pixel.Texel(p_Single.Register));
                s_Off += (s_Color - s_Alone).LengthSquared();
                s_All += s_Color.LengthSquared();
                s_Mean += s_Color / (c_Patches * c_Points);

                s_Colors[i] = s_Held.Shade(s_Corners, s_At);
                for (var k = 0; k < s_Candidates.Count; k++)
                    s_Texels[i, k] = s_Held.Texel(s_Candidates[k]);
                s_Texels[i, s_Candidates.Count] = s_One;
            }

            var s_Square = s_Colors.Sum(p_C => p_C.LengthSquared());
            for (var k = 0; k <= s_Candidates.Count && s_Square > 0; k++)
            {
                var (s_Both, s_Own) = (Vector3.Zero, Vector3.Zero);
                for (var i = 0; i < c_Points; i++)
                    (s_Both, s_Own) = (s_Both + s_Colors[i] * s_Texels[i, k], s_Own + s_Texels[i, k] * s_Texels[i, k]);
                // The other texture has no colour above 1.
                var s_Factor = Vector3.Min(s_Both / Vector3.Max(s_Own, new Vector3(1e-9f)), k < s_Candidates.Count && s_Candidates[k].Channel == null ? new Vector3(1 / c_Neutral) : new Vector3(float.MaxValue));
                var s_Error = 0f;
                for (var i = 0; i < c_Points; i++)
                    s_Error += (s_Colors[i] - s_Factor * s_Texels[i, k]).LengthSquared() / s_Square;
                s_Errors[k] += s_Error / c_Patches;
                s_Roots[k] += MathF.Sqrt(s_Error) / c_Patches;
            }
        }

        if (!(s_All > 0) || !float.IsFinite(s_Off / s_All))
            return false;
        Lift = MaterialReader.Lift(s_Mean);

        var s_Best = Enumerable.Range(0, s_Candidates.Count).OrderBy(k => s_Roots[k]).FirstOrDefault(-1);
        if (Lift == 0 && s_Best >= 0 && s_Roots[s_Best] <= c_Gain * s_Roots[^1])
            Detail = s_Candidates[s_Best];
        if (Lift == 0)
            m_Correction = Correction();
        Error = (s_Off / s_All, Detail == null ? s_Errors[^1] : s_Errors[s_Best]);
        return Error.Single > c_Tolerance;

        // What a shader makes of coarse texels is not the mean of what it makes of the fine ones, as where letters are cut out of their own texture.
        Vector3 Correction()
        {
            const int c_Count = 4096;
            const float c_Most = 4, c_Black = 1e-4f;
            var (s_Near, s_Far) = (new Pixel(this, 0), new Pixel(this, 1 / (Size * m_Density)));
            var (s_Seen, s_Drawn) = (Vector3.Zero, Vector3.Zero);
            for (var i = 0; i < c_Count; i++)
            {
                var s_Found = Array.BinarySearch(s_Areas, s_Random.NextSingle() * s_Sum);
                var (a, b, c) = s_Triangles[System.Math.Min(s_Found < 0 ? ~s_Found : s_Found, s_Triangles.Count - 1)];
                var s_Corners = new[] { a, b, c }.SelectMany(Inputs).ToArray();
                var s_At = Shares();
                s_Seen += s_Near.Shade(s_Corners, s_At);
                s_Drawn += s_Far.Shade(s_Corners, s_At);
            }

            return Vector3.Clamp((s_Seen / c_Count + new Vector3(c_Black)) / (s_Drawn / c_Count + new Vector3(c_Black)), new Vector3(1 / c_Most), new Vector3(c_Most));
        }
    }

    /// <summary>The colours of each texture with a place on the vertices, and each of its channels that is no part of a colour.</summary>
    private IEnumerable<DetailTexture> Candidates()
    {
        const float c_Opaque = 0.995f, c_Dark = 0.02f;
        foreach (var s_Register in m_Pass.Textures.Keys.Order().Where(p_R => IsPicture(p_R) && IsFine(p_R) && m_Run.Influence(p_R).Color > c_Influence))
        {
            var s_Name = m_Pass.Textures[s_Register].ToLowerInvariant();
            var (s_Image, s_Mean) = m_Textures(s_Name);
            var s_IsColor = (s_Image!.Options & TextureOptions.SrgbGamma) != 0 && (m_Run.IsColor(s_Register) || !MaterialReader.IsOfMasks(s_Image));
            if (s_IsColor)
                yield return new DetailTexture(s_Register, s_Name, null);
            for (var i = s_IsColor ? 3 : 0; i < 4; i++)
            {
                if (s_Mean[i] is > c_Dark and < c_Opaque)
                    yield return new DetailTexture(s_Register, s_Name, i);
            }
        }
    }

    /// <summary>Adds triangles that are drawn with the material, so that the texture has their colours.</summary>
    public void Add(SurfaceGeometry p_Geometry)
    {
        // Coarser LODs lie at the same places of the texture.
        if (p_Geometry.Lod > m_Lod || Coordinates(p_Geometry, MainMap) is not { } s_Main)
            return;

        var s_Vertices = p_Geometry.Indices.Distinct().ToDictionary(i => i, i => m_Run.Interpolants(Vertex(p_Geometry, i)));
        foreach (var (a, b, c) in Triangles(p_Geometry))
            m_Triangles.Add(([.. s_Vertices[a], .. s_Vertices[b], .. s_Vertices[c]], s_Main[a], s_Main[b], s_Main[c]));
    }

    /// <summary>Where the triangles are on the texture that covers the model, texel by texel.</summary>
    public IEnumerable<(int Texel, int Triangle, Vector3 Shares)> Texels(int p_Size) => m_Triangles.SelectMany((p_T, i) =>
        Texels(p_T.A, p_T.B, p_T.C, p_Size).Select(p_Texel => (Wrap(p_Texel.Y, p_Size) * p_Size + Wrap(p_Texel.X, p_Size), i, p_Texel.Shares)));

    /// <summary>What gives the colours for the texture that covers the model, for one thread.</summary>
    /// <param name="p_Decoded">Takes the textures that it reads, for the other surfaces of the same texture.</param>
    public Pixel CreatePixel(int p_Size, ConcurrentDictionary<(TextureImage, int), Lazy<TextureSampler>> p_Decoded) => new(this, 1 / (p_Size * m_Density), p_Decoded: p_Decoded);

    /// <summary>The colour of a texel of the texture that covers the model: what the shader's colour is of twice the fine texture there.</summary>
    /// <param name="p_Texel">The triangles that lie on it.</param>
    public Vector3 Cover(Pixel p_Pixel, IReadOnlyList<(int Triangle, Vector3 Shares)> p_Texel)
    {
        var (s_Color, s_Detail) = (Vector3.Zero, Vector3.Zero);
        foreach (var (s_Triangle, s_Shares) in p_Texel)
        {
            s_Color += m_Correction * p_Pixel.Shade(m_Triangles[s_Triangle].Inputs, s_Shares) + new Vector3(Lift);
            s_Detail += Detail == null ? new Vector3(c_Neutral) : p_Pixel.Texel(Detail) * Scale(Detail);
        }

        s_Color = s_Color * c_Neutral / Vector3.Max(s_Detail, new Vector3(1e-3f));
        return float.IsFinite(s_Color.X + s_Color.Y + s_Color.Z) ? Vector3.Clamp(s_Color, Vector3.Zero, Vector3.One) : Vector3.Zero;
    }

    /// <summary>What a channel is multiplied with to be neutral on average.</summary>
    private float Scale(DetailTexture p_Detail) => p_Detail.Channel is { } s_Channel ? c_Neutral / m_Textures(p_Detail.Texture).Mean[s_Channel] : 1;

    /// <summary>The channel of a texture as a grey that is neutral on average.</summary>
    public TextureImage Grey(DetailTexture p_Detail)
    {
        var s_Image = m_Textures(p_Detail.Texture).Image!;
        var s_Texels = TextureTexels.Decode(s_Image, 0)!;
        var (s_Channel, s_Scale) = (p_Detail.Channel!.Value, Scale(p_Detail));
        var s_IsLinear = s_Channel == 3 || (s_Image.Options & TextureOptions.SrgbGamma) == 0;
        var s_Values = Enumerable.Range(0, 256).Select(i => new Vector3(System.Math.Min(1, (s_IsLinear ? i / 255f : MaterialReader.Linear(i / 255f)) * s_Scale))).ToArray();
        return Picture(Enumerable.Range(0, s_Texels.Length / 4).Select(i => s_Values[s_Texels[4 * i + s_Channel]]), s_Image.Width, s_Image.Height);
    }

    public static TextureImage Picture(IEnumerable<Vector3> p_Colors, int p_Width, int p_Height)
    {
        var s_Image = new TextureImage
        {
            Kind = TextureKind.Texture2D,
            Format = TexturePixelFormat.Argb8888,
            Options = TextureOptions.SrgbGamma,
            Width = p_Width,
            Height = p_Height,
            Data = p_Colors.SelectMany(p_C => new[] { ImageImport.Srgb(p_C.X), ImageImport.Srgb(p_C.Y), ImageImport.Srgb(p_C.Z), byte.MaxValue }).ToArray(),
        };
        ImageImport.GenerateMips(s_Image);
        if (ImageImport.CanCompress(s_Image))
            ImageImport.Compress(s_Image);
        return s_Image;
    }

    /// <summary>Compares a surface that is even with one that is not, to see where the shader uses a texture of normals.</summary>
    private sealed class ReliefTest
    {
        // Most textures of normals have X in alpha.
        private static readonly Vector4 s_Even = new(0.5f, 0.5f, 1, 0.5f), s_Slanted = new(1, 0.5f, 0.5f, 1);
        private readonly Pixel m_Even;
        private readonly Pixel m_Slanted;

        public ReliefTest(LayeredSurface p_Surface, int p_Register)
        {
            (m_Even, m_Slanted) = (new Pixel(p_Surface, c_PointSize), new Pixel(p_Surface, c_PointSize));
            m_Even.Slant(p_Register, s_Even);
            m_Slanted.Slant(p_Register, s_Slanted);
        }

        public bool IsSeen(Vector4[] p_Corners, Vector3 p_Shares, Vector3 p_Color)
        {
            const float c_Least = 0.1f;
            return (m_Even.Shade(p_Corners, p_Shares) - m_Slanted.Shade(p_Corners, p_Shares)).Length() > c_Least * p_Color.Length();
        }
    }

    /// <summary>The pixel shader on one thread, with its textures at the mip levels for one distance between two pixels.</summary>
    public sealed class Pixel
    {
        private const int c_Registers = 16;
        private readonly LayeredSurface m_Surface;
        private readonly ShaderProgram.State m_State;
        private readonly ShaderProgram.SampleTexture m_Sample;
        private readonly (TextureSampler? Sampler, bool IsColor, Vector4 Mean)[] m_Sources = new (TextureSampler?, bool, Vector4)[c_Registers];
        private readonly Vector4[] m_Texels = new Vector4[c_Registers];

        /// <summary>A bit for each register: whether its texel is known, and whether that one stays.</summary>
        private uint m_Read;
        private readonly uint m_Held;

        /// <param name="p_Step">Metres between two pixels.</param>
        /// <param name="p_Holds">Whether the coarse textures keep the texel that is read first.</param>
        /// <param name="p_Decoded">The textures that other surfaces read already, by their mip level.</param>
        public Pixel(LayeredSurface p_Surface, float p_Step, bool p_Holds = false, ConcurrentDictionary<(TextureImage, int), Lazy<TextureSampler>>? p_Decoded = null)
        {
            m_Surface = p_Surface;
            m_State = p_Surface.m_Run.CreatePixel();
            m_Sample = Sample;
            Array.Fill(m_Sources, (null, false, Vector4.One));
            foreach (var (s_Register, s_Name) in p_Surface.m_Pass.Textures)
            {
                var (s_Image, s_Mean) = p_Surface.m_Textures(s_Name);
                m_Sources[s_Register] = (null, false, s_Mean);
                if (!p_Surface.IsPicture(s_Register))
                    continue;

                if (p_Holds && !p_Surface.IsFine(s_Register))
                    m_Held |= 1u << s_Register;
                var s_Density = p_Surface.m_Densities.GetValueOrDefault(s_Register, p_Surface.m_Density);
                var s_Level = StableMath.Log2(System.Math.Max(1, p_Step * s_Density * System.Math.Max(s_Image!.Width, s_Image.Height)));
                var s_Mip = p_Surface.m_Sheets.Contains(s_Register) ? 0 : (int)System.Math.Min(System.Math.Round(s_Level), s_Image.MipCount - 1);
                var s_Sampler = p_Decoded?.GetOrAdd((s_Image, s_Mip), _ => new Lazy<TextureSampler>(() => new TextureSampler(s_Image, s_Mip))).Value ?? new TextureSampler(s_Image, s_Mip);
                m_Sources[s_Register] = (s_Sampler, (s_Image.Options & TextureOptions.SrgbGamma) != 0, s_Mean);
            }
        }

        /// <summary>Has light from the front only, so that the normals make a difference, and gives a texture the same texel everywhere.</summary>
        public void Slant(int p_Register, Vector4 p_Texel)
        {
            foreach (var s_Constant in m_Surface.m_Pass.PixelShader.Constants.Where(p_C => p_C.Set == ShaderConstant.Floats))
            {
                if (s_Constant.Name is "outdoorLightBottomColor" or "outdoorLightKeyColor")
                    m_State.Constants[s_Constant.Register] = s_Constant.Name == "outdoorLightKeyColor" ? Vector4.One : Vector4.Zero;
            }

            m_Sources[p_Register] = (null, false, p_Texel);
        }

        /// <summary>The same for another thread, which shares the textures.</summary>
        public Pixel(Pixel p_Other)
        {
            m_Surface = p_Other.m_Surface;
            m_State = m_Surface.m_Run.CreatePixel();
            m_Sample = Sample;
            m_Sources = p_Other.m_Sources;
            m_Held = p_Other.m_Held;
        }

        /// <summary>The colour at a place of a triangle.</summary>
        /// <param name="p_Corners">What the shader gets at the corners, one corner after another.</param>
        public Vector3 Shade(Vector4[] p_Corners, Vector3 p_Shares)
        {
            var s_Count = m_Surface.m_Inputs.Length;
            for (var i = 0; i < s_Count; i++)
                m_State.Inputs[m_Surface.m_Inputs[i]] = p_Corners[i] * p_Shares.X + p_Corners[s_Count + i] * p_Shares.Y + p_Corners[2 * s_Count + i] * p_Shares.Z;
            m_Read &= m_Held;
            m_Surface.m_Pass.PixelShader.Run(m_State, m_Sample);
            var s_Color = m_State.Outputs[0];
            return Vector3.Max(new Vector3(s_Color.X, s_Color.Y, s_Color.Z), Vector3.Zero);
        }

        /// <summary>Lets the coarse textures be read at the next place.</summary>
        public void Release() => m_Read = 0;

        /// <summary>The colour that the last run read from a texture.</summary>
        public Vector3 Texel(int p_Register) => new(m_Texels[p_Register].X, m_Texels[p_Register].Y, m_Texels[p_Register].Z);

        public Vector3 Texel(DetailTexture p_Detail) => p_Detail.Channel is { } s_Channel ? new Vector3(m_Texels[p_Detail.Register][s_Channel]) : Texel(p_Detail.Register);

        private Vector4 Sample(int p_Sampler, Vector4 p_TexCoord)
        {
            var s_Bit = 1u << p_Sampler;
            if ((m_Read & m_Held & s_Bit) != 0)
                return m_Texels[p_Sampler];

            var (s_Texture, s_IsColor, s_Mean) = m_Sources[p_Sampler];
            var s_Texel = s_Texture == null ? s_Mean : s_IsColor ? s_Texture.Linear(p_TexCoord.X, p_TexCoord.Y) : s_Texture.Raw(p_TexCoord.X, p_TexCoord.Y);
            if ((m_Read & s_Bit) == 0)
                (m_Texels[p_Sampler], m_Read) = (s_Texel, m_Read | s_Bit);
            return s_Texel;
        }
    }
}
