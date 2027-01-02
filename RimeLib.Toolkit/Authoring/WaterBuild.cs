using System.Numerics;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Havok;
using RimeLib.Mesh.Sets;
using RimeLib.Shader.Authoring;
using RimeLib.Toolkit.Building;

namespace RimeLib.Toolkit.Authoring;

/// <param name="Surface">A surface shader with which a terrain of the game draws water.</param>
/// <param name="Source">The superbundle of a level that has it.</param>
/// <param name="Color">Red, green and blue (linear) of the light that comes from below the surface, in place of its own. The reflection stays as it is.</param>
/// <param name="Clarity">How many times deeper the ground can be seen than in the game.</param>
public sealed record WaterLookRequest(string Surface, string Source, float[]? Color = null, float? Clarity = null);

/// <param name="Areas">All the water of the level that is not the terrain's own.</param>
/// <param name="Keep">The physics resources of the terrain's own water, which the new one then has as well.</param>
public sealed record WaterRequest(WaterArea[]? Areas = null, string[]? Keep = null);

/// <param name="Look">The name of the build with the <see cref="WaterLookRequest"/>.</param>
/// <param name="Height">The height of the surface.</param>
/// <param name="Outline">The corners as x and z.</param>
/// <param name="Waves">How steep the waves are: 0 is flat, and 1 is as in the game.</param>
public sealed record WaterArea(string Look, float Height, float[][] Outline, float Waves = 1);

/// <summary>
/// Water as a model and a physics resource of the same triangles, so that a level can get it while it runs. The water of
/// the game is a part of the terrain, whose shaders the model takes.
/// </summary>
public static class WaterBuild
{
    /// <summary>The number of the game's water in Materials/MaterialContainer, with its flags.</summary>
    const uint c_Material = 0x09003033;

    /// <summary>The game's shaders have effects that depend on the distance, which they count for each vertex.</summary>
    const float c_Cell = 128;

    const float c_NoWater = -500;

    /// <summary>Writes a superbundle with the shader of a look and its textures, under names of its own.</summary>
    public static void BuildLook(IEngineMounter p_Mounter, string p_Superbundle, string p_Name, WaterLookRequest p_Request, string p_Output)
    {
        if (p_Request.Color is { } s_Color && (s_Color.Length != 3 || !s_Color.All(p_C => p_C >= 0 && float.IsFinite(p_C))) ||
            p_Request.Clarity is { } s_Clarity && !(s_Clarity > 0 && float.IsFinite(s_Clarity)))
            throw new BuildException(BuildError.InvalidInput, "A color needs three numbers of 0 or more, and the clarity must be above 0.", Field: "waterLook");

        var s_Engine = p_Mounter.GetEngineType();
        var s_Codec = EngineInterfaceRegistry.Create<ISurfaceCodec>(s_Engine);
        var s_Partitions = EngineInterfaceRegistry.Create<IWaterPartitions>(s_Engine);
        var s_Key = s_Codec.GetSurfaceKey(p_Request.Surface);

        foreach (var s_Source in s_Codec.Databases(p_Mounter, null))
        {
            if (s_Codec.Decode(s_Source.Name, s_Source.Data, s_Key, []) is not { } s_Surface)
                continue;

            var s_Name = LookName(p_Name);
            var s_Textures = s_Surface.Variants.SelectMany(p_V => p_V.Stages).SelectMany(p_S => p_S.Bindings).Where(p_B => p_B.Kind == "texture")
                .Select(p_B => p_B.Name!.ToLowerInvariant()).Distinct().Order(StringComparer.Ordinal).ToList();
            var s_Names = s_Textures.ToDictionary(p_T => p_T, p_T => $"{s_Name}/{p_T.Split('/')[^1]}");
            var s_Variants = WaterShader.Variants(s_Surface, p_Request);

            var s_Bundle = BundleBuilder.Create(p_Superbundle)
                .WithPartition(s_Partitions.Look(s_Name))
                .WithResource(new ResourceData(s_Name + "/shaderdb", ResourceType.IShaderDatabase,
                    s_Codec.Encode([new SurfaceEdit(s_Codec.GetSurfaceKey(s_Name), s_Variants, s_Names)], s_Source.Data), new byte[16]));
            foreach (var (s_Texture, s_New) in s_Names)
            {
                var s_Data = s_Partitions.CopyTexture(p_Mounter, s_Texture, s_New);
                s_Bundle.WithPartition(s_Data.Partition).WithResource(s_Data.Resource).WithChunk(s_Data.Chunk);
            }

            SuperbundleOutput.Write(SuperbundleBuilder.Create(s_Engine, p_Superbundle).WithBundle(s_Bundle.Build()), p_Output, p_Superbundle, p_Mounter);
            return;
        }

        throw new BuildException(BuildError.InvalidInput, $"{p_Request.Source} has no surface shader {p_Request.Surface}.", Field: "waterLook");
    }

    /// <summary>
    /// Writes a superbundle with the water. Its root partition has the name of the superbundle and lists the entity with the
    /// physics and then the one with the model.
    /// </summary>
    public static void Build(IEngineMounter p_Mounter, string p_Superbundle, string p_Name, WaterRequest p_Request, string p_Output)
    {
        var s_Engine = p_Mounter.GetEngineType();
        var s_Partitions = EngineInterfaceRegistry.Create<IWaterPartitions>(s_Engine);
        var s_Havok = EngineInterfaceRegistry.Create<IHavokObjectModel>(s_Engine);
        var s_Areas = (p_Request.Areas ?? []).Select((p_Area, i) => (p_Area.Look, p_Area.Waves, Triangles: Triangles(p_Area, $"water.areas[{i}]"))).ToList();

        var s_Physics = new List<Vector3>();
        foreach (var s_Resource in p_Request.Keep ?? [])
        {
            if (!p_Mounter.TryGetResource(s_Resource, out var s_Water))
                throw new BuildException(BuildError.DependencyMissing, $"The level has no physics resource {s_Resource}.", Field: "water.keep");

            // The game's water is a storage mesh, which only the converter reads. Water of Rime is a compressed one, as in WriteWater.
            var s_Data = s_Water.FirstVariant.ReadAll();
            var s_Shapes = EngineInterfaceRegistry.Create<IHavokConverter>(s_Engine).ReadCollision(s_Data).Shapes;
            foreach (var s_Shape in s_Shapes.Count > 0 ? s_Shapes : s_Havok.Leaves(s_Data))
                s_Physics.AddRange(s_Shape.Indices.Select(p_I => s_Shape.Placement.Apply(s_Shape.Vertices[p_I])));
        }
        s_Physics.AddRange(s_Areas.SelectMany(p_A => p_A.Triangles));
        // The engine keeps the last water of a level until it gets another one, so a level without water gets some below the ground.
        if (s_Physics.Count == 0)
            s_Physics.AddRange([new(0, c_NoWater, 0), new(0, c_NoWater, 1), new(1, c_NoWater, 0)]);

        var s_Bundle = BundleBuilder.Create(p_Superbundle);
        var s_Looks = s_Areas.GroupBy(p_A => LookName(p_A.Look)).Select(p_G => (p_G.Key, p_G.SelectMany(p_A => Cells(p_A.Triangles).Select(p_C => (p_C, p_A.Waves))).ToList())).ToList();
        foreach (var s_Partition in s_Partitions.Water(p_Name, s_Looks.Select(p_L => p_L.Key).ToList()))
            s_Bundle.WithPartition(s_Partition);

        var s_Collision = s_Havok.WriteWater(s_Physics, c_Material);
        s_Bundle.WithResource(new ResourceData(s_Partitions.PhysicsName(p_Name), ResourceType.HavokPhysicsData, s_Collision, s_Havok.Meta(s_Collision)));

        if (s_Looks.Count > 0)
        {
            var s_Mesh = EngineInterfaceRegistry.Create<IMeshSetCodec>(s_Engine).Encode(Mesh(s_Partitions.MeshName(p_Name), s_Looks));
            s_Bundle.WithResource(new ResourceData(s_Partitions.MeshName(p_Name), ResourceType.MeshSet, s_Mesh.Data, s_Mesh.Meta));
        }

        SuperbundleOutput.Write(SuperbundleBuilder.Create(s_Engine, p_Superbundle).WithBundle(s_Bundle.Build()), p_Output, p_Superbundle, p_Mounter);
    }

    static string LookName(string p_Look) => "water/looks/" + p_Look.ToLowerInvariant();

    /// <summary>The number that a vertex of the game's water keeps. The physics gets the same one.</summary>
    static float Kept(float p_Value) => (float)(Half)p_Value;

    /// <summary>The triangles of an area, which face up, as three corners each.</summary>
    internal static List<Vector3> Triangles(WaterArea p_Area, string p_Field)
    {
        if (string.IsNullOrEmpty(p_Area.Look) || p_Area.Outline is not { Length: >= 3 } || p_Area.Outline.Any(p_C => p_C.Length != 2 || !p_C.All(float.IsFinite)) || !float.IsFinite(p_Area.Height) || !(p_Area.Waves >= 0 && float.IsFinite(p_Area.Waves)))
            throw new BuildException(BuildError.InvalidInput, "Water needs a look, a height, waves of 0 or more and at least three corners.", Field: p_Field);

        var s_Corners = p_Area.Outline.Select(p_C => new Vector2(Kept(p_C[0]), Kept(p_C[1]))).ToList();
        var s_Height = Kept(p_Area.Height);
        if (s_Corners.Select((p_C, i) => Cross(p_C, s_Corners[(i + 1) % s_Corners.Count])).Sum() > 0)
            s_Corners.Reverse();

        var s_Triangles = new List<Vector3>();
        while (s_Corners.Count >= 3)
        {
            var s_Ear = Enumerable.Range(0, s_Corners.Count).FirstOrDefault(p_I => IsEar(s_Corners, p_I), -1);
            if (s_Ear < 0)
                throw new BuildException(BuildError.InvalidInput, "The outline of the water crosses itself.", Field: p_Field);

            var (s_Before, s_Corner, s_After) = Around(s_Corners, s_Ear);
            if (Cross(s_Corner - s_Before, s_After - s_Corner) < 0)
                s_Triangles.AddRange(new[] { s_Before, s_Corner, s_After }.Select(p_C => new Vector3(p_C.X, s_Height, p_C.Y)));
            s_Corners.RemoveAt(s_Ear);
        }

        if (s_Triangles.Count == 0)
            throw new BuildException(BuildError.InvalidInput, "The outline of the water has no area.", Field: p_Field);

        return s_Triangles;
    }

    static float Cross(Vector2 p_A, Vector2 p_B) => p_A.X * p_B.Y - p_A.Y * p_B.X;

    static (Vector2 Before, Vector2 Corner, Vector2 After) Around(List<Vector2> p_Corners, int p_Index) =>
        (p_Corners[(p_Index + p_Corners.Count - 1) % p_Corners.Count], p_Corners[p_Index], p_Corners[(p_Index + 1) % p_Corners.Count]);

    /// <summary>Whether a corner can be cut off. A corner on a straight side can.</summary>
    static bool IsEar(List<Vector2> p_Corners, int p_Index)
    {
        var (s_A, s_B, s_C) = Around(p_Corners, p_Index);
        var s_Turn = Cross(s_B - s_A, s_C - s_B);
        if (s_Turn >= 0)
            return s_Turn == 0;

        return !p_Corners.Any(p_P => p_P != s_A && p_P != s_B && p_P != s_C &&
            Cross(s_B - s_A, p_P - s_A) <= 0 && Cross(s_C - s_B, p_P - s_B) <= 0 && Cross(s_A - s_C, p_P - s_C) <= 0);
    }

    /// <summary>The triangles cut at the sides of the cells.</summary>
    static List<Vector3> Cells(List<Vector3> p_Triangles)
    {
        var s_Result = new List<Vector3>();
        for (var i = 0; i < p_Triangles.Count; i += 3)
        {
            foreach (var s_Row in Strips([.. p_Triangles.GetRange(i, 3)], 0))
            {
                foreach (var s_Piece in Strips(s_Row, 2))
                {
                    for (var c = 2; c < s_Piece.Count; c++)
                        s_Result.AddRange([s_Piece[0], s_Piece[c - 1], s_Piece[c]]);
                }
            }
        }

        return s_Result;
    }

    static IEnumerable<List<Vector3>> Strips(List<Vector3> p_Polygon, int p_Axis)
    {
        var s_Last = p_Polygon.Max(p_P => p_P[p_Axis]);
        for (var s_Start = MathF.Floor(p_Polygon.Min(p_P => p_P[p_Axis]) / c_Cell) * c_Cell; s_Start < s_Last; s_Start += c_Cell)
        {
            var s_Strip = Clip(Clip(p_Polygon, p_Axis, s_Start, 1), p_Axis, s_Start + c_Cell, -1);
            if (s_Strip.Count >= 3)
                yield return s_Strip;
        }
    }

    static List<Vector3> Clip(List<Vector3> p_Polygon, int p_Axis, float p_Limit, int p_Side)
    {
        var s_Result = new List<Vector3>();
        for (var i = 0; i < p_Polygon.Count; i++)
        {
            var (s_From, s_To) = (p_Polygon[i], p_Polygon[(i + 1) % p_Polygon.Count]);
            var (s_Start, s_End) = ((s_From[p_Axis] - p_Limit) * p_Side, (s_To[p_Axis] - p_Limit) * p_Side);
            if (s_Start >= 0)
                s_Result.Add(s_From);
            if (s_Start * s_End < 0)
            {
                var s_Cut = Vector3.Lerp(s_From, s_To, s_Start / (s_Start - s_End));
                s_Cut[p_Axis] = p_Limit;
                s_Result.Add(s_Cut);
            }
        }

        return s_Result;
    }

    /// <summary>The model, with the vertices of the terrain's water, so that its shaders can draw it.</summary>
    static MeshSetModel Mesh(string p_Name, List<(string Look, List<(Vector3 Place, float Waves)> Corners)> p_Looks)
    {
        const byte c_Stride = 36;
        const float c_TextureSize = 512;
        var s_Subsets = new List<MeshSubsetModel>();
        var s_Geometry = new List<MeshSubsetData>();

        foreach (var (s_Look, s_Corners) in p_Looks)
        {
            var s_Points = s_Corners.Select(p_C => (Place: new Vector3(Kept(p_C.Place.X), p_C.Place.Y, Kept(p_C.Place.Z)), p_C.Waves)).ToList();
            var s_Vertices = s_Points.Distinct().ToList();
            var s_Numbers = s_Vertices.Select((p_V, i) => (p_V, i)).ToDictionary(p_V => p_V.p_V, p_V => (uint)p_V.i);

            s_Subsets.Add(new MeshSubsetModel
            {
                MaterialIndex = (uint)s_Subsets.Count,
                MaterialName = s_Look,
                PrimitiveCount = (uint)s_Points.Count / 3,
                VertexStride = c_Stride,
                TexCoordRatios = [c_TextureSize, 1, 1, 1, 1, 1],
                Streams = [new(c_Stride, VertexClassification.PerVertex)],
                Elements =
                [
                    new(VertexUsage.Pos, VertexFormat.Half4, 0, 0),
                    new(VertexUsage.Normal, VertexFormat.Half4, 8, 0),
                    new(VertexUsage.Tangent, VertexFormat.Half4, 16, 0),
                    new(VertexUsage.TexCoord0, VertexFormat.Half2, 24, 0),
                    new(VertexUsage.UserMasks, VertexFormat.Half4, 28, 0)
                ]
            });
            s_Geometry.Add(new MeshSubsetData
            {
                MaterialIndex = (uint)s_Geometry.Count,
                MaterialName = s_Look,
                VertexCount = s_Vertices.Count,
                Indices = s_Points.Select(p_P => s_Numbers[p_P]).ToArray(),
                Attributes = new Dictionary<VertexUsage, Vector4[]>
                {
                    [VertexUsage.Pos] = s_Vertices.Select(p_V => new Vector4(p_V.Place, 1)).ToArray(),
                    [VertexUsage.Normal] = s_Vertices.Select(_ => Vector4.UnitY).ToArray(),
                    // The shaders lean the normal along the tangent as far as it is long.
                    [VertexUsage.Tangent] = s_Vertices.Select(p_V => new Vector4(p_V.Waves, 0, 0, 0)).ToArray(),
                    [VertexUsage.TexCoord0] = s_Vertices.Select(p_V => new Vector4(p_V.Place.X / c_TextureSize, p_V.Place.Z / c_TextureSize, 0, 0)).ToArray(),
                    [VertexUsage.UserMasks] = s_Vertices.Select(_ => Vector4.One).ToArray()
                }
            });
        }

        var s_LodName = p_Name + "_lod0";
        var (s_Lod, s_Data) = MeshGeometry.Encode(new MeshLodModel
        {
            Kind = MeshKind.Rigid,
            Name = s_LodName,
            ShortName = s_LodName.Split('/')[^1],
            NameHash = RimeLib.Frostbite.Utils.HashQuickLowerCase(s_LodName),
            ShaderDebugName = "Mesh:" + s_LodName,
            Flags = MeshFlags.IsBaseLod,
            IndexSize = s_Geometry.Max(p_G => p_G.VertexCount) <= 65536 ? 2 : 4,
            Subsets = s_Subsets,
            // All are transparent.
            CategorySubsetIndices = [[], [.. Enumerable.Range(0, s_Subsets.Count).Select(i => (byte)i)], [], []]
        }, s_Geometry);

        var s_All = p_Looks.SelectMany(p_L => p_L.Corners).Select(p_C => p_C.Place).ToList();
        return new MeshSetModel
        {
            Kind = MeshKind.Rigid,
            Name = p_Name,
            ShortName = p_Name.Split('/')[^1],
            NameHash = RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Name),
            Lods = [s_Lod],
            BoundsMin = s_All.Aggregate(Vector3.Min) - Vector3.One,
            BoundsMax = s_All.Aggregate(Vector3.Max) + Vector3.One,
            EmbeddedData = s_Data
        };
    }
}

/// <summary>The engine's objects for water.</summary>
public interface IWaterPartitions : IEngineInterface
{
    string PhysicsName(string p_Name);

    string MeshName(string p_Name);

    /// <summary>The partition of a look's surface shader.</summary>
    PartitionData Look(string p_Name);

    /// <summary>A texture of the game under another name.</summary>
    TextureData CopyTexture(IEngineMounter p_Mounter, string p_Texture, string p_Name);

    /// <summary>The root partition with the entities, and the mesh with its materials when there are looks.</summary>
    IReadOnlyList<PartitionData> Water(string p_Name, IReadOnlyList<string> p_Looks);
}
