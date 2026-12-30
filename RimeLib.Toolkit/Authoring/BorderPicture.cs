using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Toolkit.Building;

namespace RimeLib.Toolkit.Authoring;

/// <param name="Id">The partition of the asset that shows the area.</param>
/// <param name="Name">The name of that asset.</param>
/// <param name="Corners">The corners [x, z] of the area on the map.</param>
/// <param name="Center">The middle [x, z] of the minimap.</param>
/// <param name="Size">The sides of the minimap in meters.</param>
public sealed record BorderRequest(Guid Id, string Name, double[][] Corners, double[] Center, double Size);

/// <param name="Area">The asset for UICombatAreaEntityData.</param>
public sealed record BorderData(AssetReference Area, IReadOnlyList<PartitionData> Partitions, ResourceData Resource, ChunkData Chunk);

/// <summary>The picture with which the minimap and the spawn screen show what is outside a combat area.</summary>
public static class BorderPicture
{
    /// <summary>The sides of the picture in texels, as those of the game.</summary>
    const int c_Size = 128;

    /// <summary>The texels over which the picture goes from inside to outside.</summary>
    const double c_Edge = 2;

    public static BorderData Create(IAssetPartitions p_Partitions, BorderRequest p_Request)
    {
        var s_Id = p_Request.Id.ToString();
        var s_Texture = p_Partitions.GreyTexture(AssetIds.For(s_Id, "texture"), p_Request.Name + "_texture", c_Size, c_Size,
            Draw(p_Request.Corners, p_Request.Center, p_Request.Size), p_IsOnDemand: true);
        var (s_Field, s_FieldReference) = p_Partitions.DistanceField(AssetIds.For(s_Id, "field"), p_Request.Name + "_field", s_Texture);
        var (s_Area, s_AreaReference) = p_Partitions.CombatArea(p_Request.Id, p_Request.Name, s_FieldReference);

        return new BorderData(s_AreaReference, [s_Texture.Partition, s_Field, s_Area], s_Texture.Resource, s_Texture.Chunk);
    }

    /// <summary>Writes the picture in the bundle of a superbundle of its own under the output folder.</summary>
    /// <returns>The partitions in the bundle.</returns>
    public static Guid[] Build(IEngineMounter p_Mounter, string p_Superbundle, BorderRequest p_Request, string p_Output)
    {
        if (p_Request is not { Corners.Length: > 2, Center.Length: 2, Size: > 0 })
            throw new BuildException(BuildError.InvalidInput, "A border needs at least three corners. The minimap needs a middle and a size.", Field: "border");

        var s_Picture = Create(EngineInterfaceRegistry.Create<IAssetPartitions>(p_Mounter.GetEngineType()), p_Request);
        var s_Bundle = BundleBuilder.Create(p_Superbundle);
        var s_Superbundle = SuperbundleBuilder.Create(p_Mounter.GetEngineType(), p_Superbundle);
        Add(s_Bundle, s_Superbundle, s_Picture);

        SuperbundleOutput.Write(s_Superbundle.WithBundle(s_Bundle.Build()), p_Output, p_Superbundle, p_Mounter);
        return [..s_Picture.Partitions.Select(p_P => p_P.Partition)];
    }

    /// <param name="p_Superbundle">Also gets the texels, because the game streams them.</param>
    public static void Add(BundleBuilder p_Bundle, SuperbundleBuilder p_Superbundle, BorderData p_Picture)
    {
        foreach (var s_Partition in p_Picture.Partitions)
            p_Bundle.WithPartition(s_Partition);

        p_Bundle.WithResource(p_Picture.Resource).WithChunk(p_Picture.Chunk);
        p_Superbundle.WithChunk(p_Picture.Chunk);
    }

    /// <summary>Texels from 0 inside to 255 outside. The border is in the middle between them.</summary>
    /// <param name="p_Corners">The corners [x, z] of the area on the map.</param>
    /// <param name="p_Center">The middle [x, z] of the minimap. The first texel is at the largest x and z.</param>
    /// <param name="p_WorldSize">The sides of the minimap in meters.</param>
    static byte[] Draw(double[][] p_Corners, double[] p_Center, double p_WorldSize)
    {
        var s_Texel = p_WorldSize / c_Size;
        var s_Texels = new byte[c_Size * c_Size];

        for (var i = 0; i < s_Texels.Length; i++)
        {
            var s_X = p_Center[0] + p_WorldSize / 2 - (i % c_Size + 0.5) * s_Texel;
            var s_Z = p_Center[1] + p_WorldSize / 2 - (i / c_Size + 0.5) * s_Texel;
            var s_Outside = Distance(p_Corners, s_X, s_Z) / s_Texel;
            s_Texels[i] = (byte)System.Math.Round(System.Math.Clamp(0.5 + s_Outside / c_Edge, 0, 1) * 255);
        }

        return s_Texels;
    }

    /// <summary>The meters from a place to the border, below 0 inside.</summary>
    static double Distance(double[][] p_Corners, double p_X, double p_Z)
    {
        var s_Nearest = double.MaxValue;
        var s_Inside = false;

        for (var i = 0; i < p_Corners.Length; i++)
        {
            var (s_From, s_To) = (p_Corners[i], p_Corners[(i + 1) % p_Corners.Length]);
            var (s_X, s_Z) = (s_To[0] - s_From[0], s_To[1] - s_From[1]);
            var s_Length = s_X * s_X + s_Z * s_Z;
            var s_Part = s_Length > 0 ? System.Math.Clamp(((p_X - s_From[0]) * s_X + (p_Z - s_From[1]) * s_Z) / s_Length, 0, 1) : 0;
            s_Nearest = System.Math.Min(s_Nearest, double.Hypot(s_From[0] + s_X * s_Part - p_X, s_From[1] + s_Z * s_Part - p_Z));

            if (s_From[1] > p_Z != s_To[1] > p_Z && p_X < s_From[0] + s_X * (p_Z - s_From[1]) / s_Z)
                s_Inside = !s_Inside;
        }

        return s_Inside ? -s_Nearest : s_Nearest;
    }
}

/// <summary>The pictures of the combat areas of one level. Areas with the same corners share one.</summary>
/// <param name="p_Name">Their names begin with it.</param>
/// <param name="p_Center">The middle [x, z] of the minimap.</param>
/// <param name="p_Size">The sides of the minimap in meters.</param>
public sealed class BorderPictures(IAssetPartitions p_Partitions, BundleBuilder p_Bundle, SuperbundleBuilder p_Superbundle, string p_Id, string p_Name,
    double[] p_Center, double p_Size)
{
    readonly Dictionary<string, AssetReference> m_Areas = [];

    public int Count => m_Areas.Count;

    /// <returns>The asset for UICombatAreaEntityData.</returns>
    public AssetReference Of(double[][] p_Corners)
    {
        var s_Key = string.Join(' ', p_Corners.SelectMany(p_Corner => p_Corner));
        if (m_Areas.TryGetValue(s_Key, out var s_Area))
            return s_Area;

        var s_Name = "border" + Count;
        var s_Picture = BorderPicture.Create(p_Partitions, new BorderRequest(AssetIds.For(p_Id, s_Name), $"{p_Name}/{s_Name}", p_Corners, p_Center, p_Size));
        BorderPicture.Add(p_Bundle, p_Superbundle, s_Picture);
        m_Areas.Add(s_Key, s_Picture.Area);

        return s_Picture.Area;
    }
}
