using System.Collections.Concurrent;
using System.Numerics;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Editor.AssetData;
using RimeLib.Editor.Engine;
using RimeLib.Editor.Sessions;
using RimeLib.Terrain.Resources;

namespace RimeLib.Editor.Levels;

/// <summary>How the level editor shows a level's ground (View → Terrain).</summary>
public enum TerrainMode
{
    Hidden,

    /// <summary>Its shape only, in grey.</summary>
    Grey,

    /// <summary>Painted with its layers' textures, blended by their masks, in the Flat and Textured render modes.</summary>
    Painted,
}

/// <summary>One square of a level's ground, as a mesh for each look.</summary>
public sealed record TerrainTile(string Name, Engine.Mesh Grey, Engine.Mesh Painted);

/// <summary>A terrain layer's texels at one size, 8-bit RGBA.</summary>
public sealed record TerrainLayerImage(int Width, int Height, byte[] Rgba);

/// <summary>
/// A level's ground: a mesh per tile of its heightfield, and, for the painted look, a texture per tile blended
/// from the terrain layers' colour textures by the layer masks. The game blends the layers on the GPU with
/// shaders that aren't read yet, so the painting is an approximation: each layer's texture is repeated every
/// <see cref="LayerRepeat"/> metres (the real tiling is in the shaders) and the layers are laid over each other
/// in order, each by its mask.
/// </summary>
public sealed class LevelTerrain
{
    /// <summary>The names of the painted tile textures start with this; no game resource's does.</summary>
    public const string TexturePrefix = "terrain:";

    /// <summary>Metres between repeats of a layer's texture: a guess, the same for every layer.</summary>
    public const float LayerRepeat = 8f;

    // Vertices and painted texels for the whole level at most: tiles are drawn sparser and painted smaller to fit.
    private const int c_MaxVertices = 2_000_000;
    private const int c_MaxTexels = 24 << 20;
    private const int c_MaxTextureSize = 512;
    private const int c_MinTextureSize = 32;

    private static readonly Vector3 s_Grey = new(0.6f);
    private static readonly Vector3 s_Ground = new(0.45f);

    // Colours for layers without a texture, so their masks still show.
    private static readonly Vector3[] s_Palette =
    [
        new(0.55f, 0.55f, 0.5f), new(0.75f, 0.65f, 0.4f), new(0.35f, 0.5f, 0.25f), new(0.5f, 0.4f, 0.3f),
        new(0.6f, 0.3f, 0.25f), new(0.4f, 0.45f, 0.6f), new(0.25f, 0.35f, 0.2f), new(0.8f, 0.8f, 0.75f),
    ];

    private readonly Dictionary<string, TerrainSurfaceTile> m_ByTexture = new(StringComparer.OrdinalIgnoreCase);
    private readonly Func<string, int, CancellationToken, TerrainLayerImage?> m_ReadLayer;
    private readonly ConcurrentDictionary<(int Layer, int Size), Lazy<TerrainLayerImage?>> m_LayerImages = new();
    private readonly List<string> m_Warnings = [];

    /// <param name="p_Name">The streaming tree's name.</param>
    /// <param name="p_Surface">Its heights and masks.</param>
    /// <param name="p_LayerTextures">Each layer's colour texture, where one is known.</param>
    /// <param name="p_GetTexture">The texture library's entry for a painted tile texture's name.</param>
    /// <param name="p_ReadLayer">Reads a layer texture at the largest size no bigger than asked, in RGBA.</param>
    public LevelTerrain(string p_Name, TerrainSurface p_Surface, IReadOnlyList<string?> p_LayerTextures,
        Func<string, MeshTexture> p_GetTexture, Func<string, int, CancellationToken, TerrainLayerImage?> p_ReadLayer)
    {
        Name = p_Name;
        Surface = p_Surface;
        LayerTextures = p_LayerTextures;
        m_ReadLayer = p_ReadLayer;

        var s_Cells = p_Surface.SamplesPerSide - 2 * p_Surface.BorderWidth - 1;
        Stride = 1;
        while (Stride < 16 && s_Cells % (Stride * 2) == 0 && (long)p_Surface.Tiles.Count * Square(s_Cells / Stride + 1) > c_MaxVertices)
            Stride *= 2;

        TextureSize = c_MaxTextureSize;
        while (TextureSize > c_MinTextureSize && (long)p_Surface.Tiles.Count * TextureSize * TextureSize > c_MaxTexels)
            TextureSize /= 2;

        var s_Tiles = new List<TerrainTile>();
        foreach (var s_Tile in p_Surface.Tiles)
        {
            var s_TileName = $"{s_Tile.Level}_{s_Tile.IndexX}_{s_Tile.IndexY}";
            var s_TextureName = TexturePrefix + s_TileName;
            m_ByTexture[s_TextureName] = s_Tile;

            var s_Grey = BuildMesh(p_Surface, s_Tile, Stride, null);
            var s_Material = new MeshMaterial(s_TextureName, p_GetTexture(s_TextureName), null);
            var s_Painted = new Engine.Mesh(s_Grey.Vertices, s_Grey.Indices, MeshTopology.Triangles, [new MeshPart(0, s_Grey.Indices.Length, s_Material)]);
            s_Tiles.Add(new TerrainTile(s_TileName, s_Grey, s_Painted));
        }

        Tiles = s_Tiles;
    }

    private static long Square(int p_Value) => (long)p_Value * p_Value;

    public string Name { get; }

    public TerrainSurface Surface { get; }

    public IReadOnlyList<TerrainTile> Tiles { get; }

    /// <summary>Each layer's colour texture; none where the shader database names none (the layer is then a flat colour).</summary>
    public IReadOnlyList<string?> LayerTextures { get; }

    /// <summary>Every how many height samples a vertex is made (1: all of them).</summary>
    public int Stride { get; }

    /// <summary>The painted textures' width and height.</summary>
    public int TextureSize { get; }

    /// <summary>What couldn't be read or painted.</summary>
    public IReadOnlyList<string> Warnings
    {
        get
        {
            lock (m_Warnings)
                return m_Warnings.ToList();
        }
    }

    private void Warn(string p_Warning)
    {
        lock (m_Warnings)
            m_Warnings.Add(p_Warning);
    }

    /// <summary>
    /// A tile's mesh: a vertex every <paramref name="p_Stride"/> interior samples, its texture coordinates running
    /// 0 to 1 over the tile. Cells finer tiles draw, and holes (zero samples in a tile otherwise well above zero),
    /// are left out.
    /// </summary>
    public static Engine.Mesh BuildMesh(TerrainSurface p_Surface, TerrainSurfaceTile p_Tile, int p_Stride, MeshMaterial? p_Material)
    {
        var s_Side = p_Surface.SamplesPerSide;
        var s_Border = p_Surface.BorderWidth;
        var s_Cells = (s_Side - 2 * s_Border - 1) / p_Stride;
        var s_Count = s_Cells + 1;
        var s_Spacing = new Vector2(p_Tile.MaxX - p_Tile.MinX, p_Tile.MaxZ - p_Tile.MinZ) / s_Cells;
        var s_Scale = p_Surface.WorldScaleY;
        var s_Heights = p_Tile.Heights;

        float Height(int p_I, int p_J) => s_Heights[System.Math.Clamp(p_J, 0, s_Side - 1) * s_Side + System.Math.Clamp(p_I, 0, s_Side - 1)] * s_Scale;

        var s_Vertices = new Vertex[s_Count * s_Count];
        for (var j = 0; j < s_Count; ++j)
        for (var i = 0; i < s_Count; ++i)
        {
            var s_I = s_Border + i * p_Stride;
            var s_J = s_Border + j * p_Stride;
            var s_SlopeX = (Height(s_I + p_Stride, s_J) - Height(s_I - p_Stride, s_J)) / (2 * s_Spacing.X);
            var s_SlopeZ = (Height(s_I, s_J + p_Stride) - Height(s_I, s_J - p_Stride)) / (2 * s_Spacing.Y);
            s_Vertices[j * s_Count + i] = new Vertex(
                new Vector3(p_Tile.MinX + i * s_Spacing.X, Height(s_I, s_J), p_Tile.MinZ + j * s_Spacing.Y),
                Vector3.Normalize(new Vector3(-s_SlopeX, 1, -s_SlopeZ)),
                s_Grey,
                new Vector2((float)i / s_Cells, (float)j / s_Cells));
        }

        // Zero is a hole only where the ground is otherwise well above it.
        var s_Lowest = s_Heights.Where(p_H => p_H > 0).DefaultIfEmpty((ushort)0).Min() * s_Scale;
        var s_HasHoles = s_Lowest > 1f;

        var s_Indices = new List<uint>(s_Cells * s_Cells * 6);
        for (var j = 0; j < s_Cells; ++j)
        for (var i = 0; i < s_Cells; ++i)
        {
            var s_Centre = new Vector2(p_Tile.MinX + (i + 0.5f) * s_Spacing.X, p_Tile.MinZ + (j + 0.5f) * s_Spacing.Y);
            if (p_Tile.Excluded.Any(p_B => s_Centre.X >= p_B[0] && s_Centre.X < p_B[2] && s_Centre.Y >= p_B[1] && s_Centre.Y < p_B[3]))
                continue;

            if (s_HasHoles)
            {
                var s_I = s_Border + i * p_Stride;
                var s_J = s_Border + j * p_Stride;
                if (s_Heights[s_J * s_Side + s_I] == 0 || s_Heights[s_J * s_Side + s_I + p_Stride] == 0 ||
                    s_Heights[(s_J + p_Stride) * s_Side + s_I] == 0 || s_Heights[(s_J + p_Stride) * s_Side + s_I + p_Stride] == 0)
                    continue;
            }

            // Wound like Mesh.CreateCube's faces, seen from above.
            var s_Near = (uint)(j * s_Count + i);
            var s_Far = s_Near + (uint)s_Count;
            s_Indices.AddRange([s_Far, s_Far + 1, s_Near + 1, s_Far, s_Near + 1, s_Near]);
        }

        var s_Array = s_Indices.ToArray();
        return new Engine.Mesh(s_Vertices, s_Array, MeshTopology.Triangles, p_Material is null ? null : [new MeshPart(0, s_Array.Length, p_Material)]);
    }

    /// <summary>
    /// Paints the tile a painted texture name stands for; called by the texture library, in the background.
    /// </summary>
    public MeshTextureImage? Paint(string p_TextureName, CancellationToken p_Cancel)
    {
        if (!m_ByTexture.TryGetValue(p_TextureName, out var s_Tile))
            throw new InvalidDataException($"{p_TextureName} isn't one of {Name}'s tiles.");

        var s_MetresPerTexel = (s_Tile.MaxX - s_Tile.MinX) / TextureSize;
        var s_LayerSize = (int)System.Math.Clamp(System.Numerics.BitOperations.RoundUpToPowerOf2((uint)System.Math.Ceiling(LayerRepeat / s_MetresPerTexel)), 4, 512);

        return PaintTile(Surface, s_Tile, TextureSize, p_Layer =>
        {
            p_Cancel.ThrowIfCancellationRequested();
            return LayerImage(p_Layer, s_LayerSize, p_Cancel);
        });
    }

    private TerrainLayerImage? LayerImage(int p_Layer, int p_Size, CancellationToken p_Cancel)
    {
        if (p_Layer >= LayerTextures.Count || LayerTextures[p_Layer] is not { } s_Name)
            return null;

        return m_LayerImages.GetOrAdd((p_Layer, p_Size), _ => new Lazy<TerrainLayerImage?>(() =>
        {
            try
            {
                return m_ReadLayer(s_Name, p_Size, p_Cancel);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception s_Ex)
            {
                Warn($"Terrain layer {p_Layer}'s texture {s_Name} couldn't be read: {s_Ex.Message}");
                return null;
            }
        })).Value;
    }

    /// <summary>
    /// A tile's texture: each texel starts as plain ground and takes on each layer in turn by its weight there.
    /// A layer's weight comes from the deepest mask node that has a mask for it there: finer nodes carry only the
    /// layers that need the detail, the rest come from coarser ones.
    /// </summary>
    /// <param name="p_LayerImage">A layer's texture, or none to paint it a flat colour.</param>
    public static MeshTextureImage PaintTile(TerrainSurface p_Surface, TerrainSurfaceTile p_Tile, int p_Size, Func<int, TerrainLayerImage?> p_LayerImage)
    {
        var s_Width = p_Tile.MaxX - p_Tile.MinX;
        var s_Depth = p_Tile.MaxZ - p_Tile.MinZ;
        var s_Texels = p_Size * p_Size;

        var s_Weights = new Dictionary<int, (float[] Weight, int[] Level)>();
        foreach (var s_Node in p_Surface.MaskNodes)
        {
            if (s_Node.MaxX <= p_Tile.MinX || s_Node.MinX >= p_Tile.MaxX || s_Node.MaxZ <= p_Tile.MinZ || s_Node.MinZ >= p_Tile.MaxZ)
                continue;

            foreach (var s_Mask in s_Node.Layers)
            {
                var s_X0 = System.Math.Max(0, (int)MathF.Floor((s_Mask.MinX - p_Tile.MinX) / s_Width * p_Size));
                var s_X1 = System.Math.Min(p_Size, (int)MathF.Ceiling((s_Mask.MaxX - p_Tile.MinX) / s_Width * p_Size));
                var s_Z0 = System.Math.Max(0, (int)MathF.Floor((s_Mask.MinZ - p_Tile.MinZ) / s_Depth * p_Size));
                var s_Z1 = System.Math.Min(p_Size, (int)MathF.Ceiling((s_Mask.MaxZ - p_Tile.MinZ) / s_Depth * p_Size));
                if (s_X0 >= s_X1 || s_Z0 >= s_Z1)
                    continue;

                if (!s_Weights.TryGetValue(s_Mask.Layer, out var s_Layer))
                {
                    s_Layer = (new float[s_Texels], new int[s_Texels]);
                    Array.Fill(s_Layer.Level, -1);
                    s_Weights[s_Mask.Layer] = s_Layer;
                }

                for (var z = s_Z0; z < s_Z1; ++z)
                {
                    var s_Z = p_Tile.MinZ + (z + 0.5f) / p_Size * s_Depth;
                    if (s_Z < s_Mask.MinZ || s_Z >= s_Mask.MaxZ)
                        continue;
                    for (var x = s_X0; x < s_X1; ++x)
                    {
                        var s_X = p_Tile.MinX + (x + 0.5f) / p_Size * s_Width;
                        var s_Index = z * p_Size + x;
                        if (s_X < s_Mask.MinX || s_X >= s_Mask.MaxX || s_Layer.Level[s_Index] >= s_Node.Level)
                            continue;
                        s_Layer.Level[s_Index] = s_Node.Level;
                        s_Layer.Weight[s_Index] = SampleMask(s_Mask, s_X, s_Z, p_Surface.MaskSamplesPerSide, p_Surface.MaskBorderWidth);
                    }
                }
            }
        }

        var s_Layers = s_Weights.OrderBy(p_L => p_L.Key).Select(p_L => (p_L.Key, p_L.Value.Weight, Image: p_LayerImage(p_L.Key))).ToList();
        var s_Rgba = new byte[s_Texels * 4];
        for (var z = 0; z < p_Size; ++z)
        {
            var s_Z = p_Tile.MinZ + (z + 0.5f) / p_Size * s_Depth;
            for (var x = 0; x < p_Size; ++x)
            {
                var s_X = p_Tile.MinX + (x + 0.5f) / p_Size * s_Width;
                var s_Index = z * p_Size + x;
                var s_Colour = s_Ground;
                foreach (var (s_Layer, s_Weight, s_Image) in s_Layers)
                {
                    var s_W = s_Weight[s_Index];
                    if (s_W > 0)
                        s_Colour = Vector3.Lerp(s_Colour, s_Image is null ? s_Palette[s_Layer % s_Palette.Length] : SampleLayer(s_Image, s_X, s_Z), s_W);
                }

                s_Rgba[s_Index * 4] = (byte)(System.Math.Clamp(s_Colour.X, 0, 1) * 255 + 0.5f);
                s_Rgba[s_Index * 4 + 1] = (byte)(System.Math.Clamp(s_Colour.Y, 0, 1) * 255 + 0.5f);
                s_Rgba[s_Index * 4 + 2] = (byte)(System.Math.Clamp(s_Colour.Z, 0, 1) * 255 + 0.5f);
                s_Rgba[s_Index * 4 + 3] = 255;
            }
        }

        return new MeshTextureImage(MeshTextureFormat.Rgba8, p_Size, p_Size, MipChain(s_Rgba, p_Size));
    }

    /// <summary>A mask's weight (0 to 1) at a point, between its samples; its interior samples are centred on its cells.</summary>
    public static float SampleMask(TerrainLayerMask p_Mask, float p_X, float p_Z, int p_Side, int p_Border)
    {
        if (p_Mask.Samples is not { } s_Samples)
            return 1;

        var s_Interior = p_Side - 2 * p_Border;
        var s_U = System.Math.Clamp((p_X - p_Mask.MinX) / (p_Mask.MaxX - p_Mask.MinX) * s_Interior + p_Border - 0.5f, 0, p_Side - 1);
        var s_V = System.Math.Clamp((p_Z - p_Mask.MinZ) / (p_Mask.MaxZ - p_Mask.MinZ) * s_Interior + p_Border - 0.5f, 0, p_Side - 1);
        var s_I = System.Math.Min((int)s_U, p_Side - 2);
        var s_J = System.Math.Min((int)s_V, p_Side - 2);
        var s_Fx = s_U - s_I;
        var s_Fz = s_V - s_J;

        float At(int p_I, int p_J) => s_Samples[p_J * p_Side + p_I];
        var s_Near = At(s_I, s_J) + (At(s_I + 1, s_J) - At(s_I, s_J)) * s_Fx;
        var s_Far = At(s_I, s_J + 1) + (At(s_I + 1, s_J + 1) - At(s_I, s_J + 1)) * s_Fx;
        return (s_Near + (s_Far - s_Near) * s_Fz) / 255f;
    }

    /// <summary>A layer's colour at a point: its texture repeated every <see cref="LayerRepeat"/> metres, between texels.</summary>
    private static Vector3 SampleLayer(TerrainLayerImage p_Image, float p_X, float p_Z)
    {
        var s_U = p_X / LayerRepeat * p_Image.Width - 0.5f;
        var s_V = p_Z / LayerRepeat * p_Image.Height - 0.5f;
        var s_I = (int)MathF.Floor(s_U);
        var s_J = (int)MathF.Floor(s_V);
        var s_Fx = s_U - s_I;
        var s_Fz = s_V - s_J;

        Vector3 At(int p_I, int p_J)
        {
            var s_Offset = (Wrap(p_J, p_Image.Height) * p_Image.Width + Wrap(p_I, p_Image.Width)) * 4;
            return new Vector3(p_Image.Rgba[s_Offset], p_Image.Rgba[s_Offset + 1], p_Image.Rgba[s_Offset + 2]) / 255f;
        }

        var s_Near = Vector3.Lerp(At(s_I, s_J), At(s_I + 1, s_J), s_Fx);
        var s_Far = Vector3.Lerp(At(s_I, s_J + 1), At(s_I + 1, s_J + 1), s_Fx);
        return Vector3.Lerp(s_Near, s_Far, s_Fz);
    }

    private static int Wrap(int p_Value, int p_Size) => ((p_Value % p_Size) + p_Size) % p_Size;

    /// <summary>The image and its halvings down to 1x1, each texel the average of the four above it.</summary>
    private static List<byte[]> MipChain(byte[] p_Rgba, int p_Size)
    {
        var s_Mips = new List<byte[]> { p_Rgba };
        for (var s_Size = p_Size / 2; s_Size >= 1; s_Size /= 2)
        {
            var s_Above = s_Mips[^1];
            var s_AboveSize = s_Size * 2;
            var s_Mip = new byte[s_Size * s_Size * 4];
            for (var y = 0; y < s_Size; ++y)
            for (var x = 0; x < s_Size; ++x)
            for (var c = 0; c < 4; ++c)
            {
                var s_Sum = s_Above[((2 * y) * s_AboveSize + 2 * x) * 4 + c] + s_Above[((2 * y) * s_AboveSize + 2 * x + 1) * 4 + c]
                            + s_Above[((2 * y + 1) * s_AboveSize + 2 * x) * 4 + c] + s_Above[((2 * y + 1) * s_AboveSize + 2 * x + 1) * 4 + c];
                s_Mip[(y * s_Size + x) * 4 + c] = (byte)((s_Sum + 2) / 4);
            }

            s_Mips.Add(s_Mip);
        }

        return s_Mips;
    }

    /// <summary>
    /// The layers a terrain shader draws, from its name: "…_Terrain__1MV_2MV__2d__0" draws layers 1 and 2. None
    /// when the name doesn't say.
    /// </summary>
    public static IReadOnlyList<int>? ShaderLayers(string p_Shader)
    {
        var s_Name = p_Shader[(p_Shader.LastIndexOf('/') + 1)..];
        var s_Parts = s_Name.Split("__");
        if (s_Parts.Length < 3)
            return null;

        var s_Layers = new List<int>();
        foreach (var s_Token in s_Parts[1].Split('_'))
        {
            var s_Digits = s_Token.TakeWhile(char.IsAsciiDigit).Count();
            if (s_Digits == 0 || !int.TryParse(s_Token.AsSpan(0, s_Digits), out var s_Layer))
                return null;
            s_Layers.Add(s_Layer);
        }

        return s_Layers;
    }

    /// <summary>
    /// Each layer's colour texture, from the colour textures the shader database lists for the shaders that draw it.
    /// A layer's shaders also bind textures shared by every layer, and most layers are only ever drawn together with
    /// others, so each texture its shaders bind is scored by how many of them bind it, times how particular it is
    /// to the layer (of all the shaders binding it, the share that draw the layer). The shaders looked at are the
    /// layer's own 2d ones (the ground's flat painting), else its own 3d ones, else (with no shader of its own) those
    /// it's drawn with others in; a "distance" texture is passed over for the 3d shaders' choice. None where none of
    /// them binds a colour texture.
    /// </summary>
    /// <param name="p_ColourTextures">A shader's colour textures, best first.</param>
    public static IReadOnlyList<string?> FindLayerTextures(VisualTerrainInfo? p_Visual, int p_LayerCount, Func<string, IReadOnlyList<string>> p_ColourTextures)
    {
        var s_Textures = new string?[p_LayerCount];
        if (p_Visual is null)
            return s_Textures;

        var s_Draws = p_Visual.Draws
            .DistinctBy(p_D => p_D.Shader, StringComparer.OrdinalIgnoreCase)
            .Select(p_D => (Is2d: p_D.Kind.Equals("2d", StringComparison.OrdinalIgnoreCase), Layers: ShaderLayers(p_D.Shader), Textures: p_ColourTextures(p_D.Shader)))
            .Where(p_D => p_D.Layers is { Count: > 0 } && p_D.Textures.Count > 0)
            .OrderBy(p_D => p_D.Is2d ? 0 : 1)
            .ToList();

        var s_BoundBy = new Dictionary<string, List<IReadOnlyList<int>>>(StringComparer.OrdinalIgnoreCase);
        foreach (var s_Draw in s_Draws)
        foreach (var s_Texture in s_Draw.Textures)
        {
            if (!s_BoundBy.TryGetValue(s_Texture, out var s_Layers))
                s_BoundBy[s_Texture] = s_Layers = [];
            s_Layers.Add(s_Draw.Layers!);
        }

        for (var l = 0; l < p_LayerCount; ++l)
        {
            var s_Layer = l;
            var s_Own = s_Draws.Where(p_D => p_D.Layers is [var s_Only] && s_Only == s_Layer).ToList();
            List<(bool Is2d, IReadOnlyList<int>? Layers, IReadOnlyList<string> Textures)>[] s_Pools =
            [
                s_Own.Where(p_D => p_D.Is2d).ToList(),
                s_Own.Where(p_D => !p_D.Is2d).ToList(),
                s_Own.Count > 0 ? [] : s_Draws.Where(p_D => p_D.Layers!.Contains(s_Layer)).ToList(),
            ];

            // A "distance" texture is a far, large-scale version: repeated like the others it's a pattern, so the
            // near one from the layer's 3d shaders is better.
            var s_Picks = s_Pools.Select(p_Pool => Best(p_Pool, s_Layer)).OfType<string>().ToList();
            s_Textures[l] = s_Picks.FirstOrDefault(p_T => !p_T.Contains("distance", StringComparison.OrdinalIgnoreCase)) ?? s_Picks.FirstOrDefault();
        }

        string? Best(List<(bool Is2d, IReadOnlyList<int>? Layers, IReadOnlyList<string> Textures)> p_Pool, int p_Layer) =>
            p_Pool.SelectMany(p_D => p_D.Textures).Distinct(StringComparer.OrdinalIgnoreCase)
                .Select((p_T, p_Order) =>
                {
                    var s_Count = p_Pool.Count(p_D => p_D.Textures.Contains(p_T, StringComparer.OrdinalIgnoreCase));
                    var s_Binders = s_BoundBy[p_T];
                    var s_Particular = (double)s_Binders.Count(p_L => p_L.Contains(p_Layer)) / s_Binders.Count;
                    return (Texture: p_T, Score: s_Count * s_Particular, Order: p_Order);
                })
                .OrderByDescending(p_C => p_C.Score).ThenBy(p_C => p_C.Order)
                .Select(p_C => p_C.Texture)
                .FirstOrDefault();

        return s_Textures;
    }

    /// <summary>
    /// Reads the terrain of the level <paramref name="p_LevelPartition"/> is the LevelData of, from the bundles of
    /// its superbundle, its own bundle first. Mounts the game's chunk superbundles when its streamed chunks aren't
    /// mounted (an expansion's levels keep them in their own, such as Xp3Chunks). None when the level has no terrain.
    /// </summary>
    public static async Task<LevelTerrain?> LoadAsync(GameSession p_Session, string p_LevelPartition, MeshMaterialResolver p_Resolver,
        MeshTextureLibrary p_Textures, IProgress<string>? p_Progress, CancellationToken p_Cancel)
    {
        var (s_TreeName, s_Tree, s_Visual) = await Task.Run(() => FindResources(p_Session, p_LevelPartition), p_Cancel);
        if (s_Tree is null)
            return null;

        var s_Reader = p_Session.GetEngineInterface<ITerrainSurface>()
                       ?? throw new NotSupportedException($"{s_TreeName}: terrain can't be read for {p_Session.Engine} yet.");

        p_Progress?.Report($"Reading terrain {s_TreeName}…");
        var s_Surface = await Task.Run(() => ReadSurface(s_Reader, s_Tree, p_Session.Mounter, s_TreeName), p_Cancel);
        if (s_Surface.MissingChunks > 0)
        {
            var s_Missing = s_Surface.MissingChunks;
            var s_ChunkSuperbundles = p_Session.Assets.Superbundles
                .Where(p_S => p_S[(p_S.LastIndexOf('/') + 1)..].EndsWith("chunks", StringComparison.OrdinalIgnoreCase)
                              && !p_Session.IsMounted(p_S, MountKind.Superbundle))
                .ToList();
            foreach (var s_Superbundle in s_ChunkSuperbundles)
            {
                p_Progress?.Report($"Terrain: mounting {s_Superbundle} for its streamed chunks…");
                await p_Session.MountSuperbundleAsync(s_Superbundle, p_Cancel);
            }

            if (s_ChunkSuperbundles.Count > 0)
                s_Surface = await Task.Run(() => ReadSurface(s_Reader, s_Tree, p_Session.Mounter, s_TreeName), p_Cancel);
            if (s_Surface.MissingChunks > 0)
                s_Surface.Warnings.Add($"{s_Surface.MissingChunks} of the terrain's streamed chunks aren't in the game " +
                                       $"(of {s_Missing} not mounted at first): parts of it are coarser or missing.");
        }

        p_Progress?.Report($"Building terrain {s_TreeName}…");
        return await Task.Run(() =>
        {
            VisualTerrainInfo? s_Info = null;
            var s_Problems = new List<string>();
            if (s_Visual is not null && p_Session.GetEngineInterface<IVisualTerrain>() is { } s_VisualReader)
            {
                try
                {
                    if (!s_VisualReader.ReadVisualTerrain(s_Visual, p_Session.Mounter, out s_Info))
                        s_Problems.Add($"{s_TreeName}: its VisualTerrain couldn't be read; the layers are painted in flat colours.");
                }
                catch (Exception s_Ex)
                {
                    s_Problems.Add($"{s_TreeName}: its VisualTerrain couldn't be read ({s_Ex.Message}); the layers are painted in flat colours.");
                }
            }

            var s_LayerCount = System.Math.Max(s_Info?.LayerCount ?? 0,
                s_Surface.MaskNodes.SelectMany(p_N => p_N.Layers).Select(p_L => p_L.Layer + 1).DefaultIfEmpty(0).Max());
            var s_LayerTextures = FindLayerTextures(s_Info, s_LayerCount, p_Resolver.ShaderColourTextures);

            var s_Terrain = new LevelTerrain(s_TreeName, s_Surface, s_LayerTextures, p_Textures.Get,
                (p_Name, p_Size, p_TextureCancel) => ReadLayerImage(p_Session, p_Name, p_Size, p_TextureCancel));
            foreach (var s_Warning in s_Surface.Warnings.Concat(s_Problems))
                s_Terrain.Warn(s_Warning);
            var s_Untextured = Enumerable.Range(0, s_LayerTextures.Count).Where(p_L => s_LayerTextures[p_L] is null).ToList();
            if (s_Untextured.Count > 0)
                s_Terrain.Warn($"{s_TreeName}: no colour texture found for terrain layer{(s_Untextured.Count > 1 ? "s" : "")} " +
                               $"{string.Join(", ", s_Untextured)}; painted in flat colours.");
            return s_Terrain;
        }, p_Cancel);
    }

    private static TerrainSurface ReadSurface(ITerrainSurface p_Reader, IResourceObject p_Tree, IEngineMounter p_Mounter, string p_Name) =>
        p_Reader.ReadSurface(p_Tree, p_Mounter, out var s_Surface) && s_Surface is not null
            ? s_Surface
            : throw new InvalidDataException($"{p_Name} has no heightfield.");

    /// <summary>The level's terrain streaming tree, and the VisualTerrain beside it.</summary>
    private static (string Name, IResourceObject? Tree, IResourceObject? Visual) FindResources(GameSession p_Session, string p_LevelPartition)
    {
        var s_Bundle = p_Session.Assets.FindBundle(p_LevelPartition);
        if (s_Bundle is null)
            return ("", null, null);

        var s_Superbundle = p_Session.Assets.SuperbundleOf(s_Bundle);
        var s_Bundles = new[] { s_Bundle }.Concat(s_Superbundle is null ? [] : p_Session.Assets.BundlesIn(s_Superbundle).Where(p_B => p_B != s_Bundle));
        foreach (var s_In in s_Bundles)
        {
            var s_Resources = p_Session.Assets.ResourcesIn(s_In).ToList();
            var s_Tree = s_Resources.FirstOrDefault(p_R => p_R.ResourceType == ResourceType.TerrainStreamingTree);
            if (s_Tree.Name is null || Resource(p_Session, s_Tree.Name, s_In) is not { } s_TreeObject)
                continue;

            var s_VisualName = s_Tree.Name.EndsWith(".streamingtree", StringComparison.OrdinalIgnoreCase)
                ? s_Tree.Name[..^".streamingtree".Length] + ".visual"
                : null;
            var s_Visual = s_Resources.FirstOrDefault(p_R => p_R.ResourceType == ResourceType.VisualTerrain &&
                                                             (s_VisualName is null || p_R.Name.Equals(s_VisualName, StringComparison.OrdinalIgnoreCase)));
            return (s_Tree.Name, s_TreeObject, s_Visual.Name is null ? null : Resource(p_Session, s_Visual.Name, s_In));
        }

        return ("", null, null);
    }

    private static IResourceObject? Resource(GameSession p_Session, string p_Name, string p_Bundle) =>
        p_Session.Assets.Resources.TryGetValue(p_Name, out var s_Resource) ? s_Resource.VariantIn(p_Bundle) : null;

    /// <summary>A layer texture's largest mip level no bigger than <paramref name="p_MaxSize"/>, in RGBA.</summary>
    public static TerrainLayerImage? ReadLayerImage(GameSession p_Session, string p_Name, int p_MaxSize, CancellationToken p_Cancel)
    {
        var s_Data = p_Session.Readers.Read<TextureData>(p_Session, p_Name, p_Cancel);
        if (s_Data.Layers.Count == 0 || s_Data.Layers[0].Count == 0)
            throw new InvalidDataException(s_Data.Warnings.Count > 0 ? string.Join(" ", s_Data.Warnings) : "It has no texels.");

        var s_Surfaces = s_Data.Layers[0];
        var s_Surface = s_Surfaces.FirstOrDefault(p_S => System.Math.Max(p_S.Width, p_S.Height) <= p_MaxSize) ?? s_Surfaces[^1];
        var s_Texels = TexelDecoder.Decode(s_Data.Format, s_Surface);
        var s_Rgba = s_Texels.Rgba8;
        if (s_Rgba is null)
        {
            var s_Floats = s_Texels.RgbaF!;
            s_Rgba = new byte[s_Floats.Length];
            for (var i = 0; i < s_Floats.Length; ++i)
                s_Rgba[i] = (byte)(System.Math.Clamp(float.IsNaN(s_Floats[i]) ? 0 : s_Floats[i], 0, 1) * 255 + 0.5f);
        }

        return new TerrainLayerImage(s_Surface.Width, s_Surface.Height, s_Rgba);
    }
}
