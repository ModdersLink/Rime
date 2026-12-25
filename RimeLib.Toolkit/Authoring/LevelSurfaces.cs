using System.Numerics;
using RimeLib.Texture.Images;

namespace RimeLib.Toolkit.Authoring;

/// <summary>
/// Finds the objects of a level and its ground at a place. Leaves and nets do not count. Floors do, though the material of many
/// a house can have holes, for its broken edges.
/// </summary>
/// <param name="p_Texture">The textures of the materials.</param>
public sealed class LevelSurfaces(IReadOnlyList<ImportedModel> p_Models, IReadOnlyList<ImportedPlacement> p_Placements, Func<double, double, double> p_Ground, Func<string, TextureImage> p_Texture)
{
    /// <summary>Metres above the place where the search starts, so that a place on a thin floor is not taken for one above the next floor down.</summary>
    private const float c_Above = 0.5f;

    /// <summary>The side of a station of a rush, in metres.</summary>
    public const double Station = 0.8;

    private readonly Dictionary<int, (Vector3 Middle, float Radius)> m_Bounds = [];
    private readonly Dictionary<string, TextureSampler> m_Holes = [];

    /// <summary>The height of the first surface below a place in the air: the top of an object, or the ground.</summary>
    public double Below(double p_X, double p_Y, double p_Z)
    {
        var s_From = new Vector3((float)p_X, (float)p_Y + c_Above, (float)p_Z);
        return System.Math.Max(p_Ground(p_X, p_Z), s_From.Y - (Hits(s_From, -Vector3.UnitY, float.PositiveInfinity).Select(p_H => (float?)p_H.Distance).Min() ?? float.PositiveInfinity));
    }

    /// <summary>The height that something of a size and near a height stands at. There can be a gap between two boards below its middle.</summary>
    public double Floor(double p_X, double p_Y, double p_Z, double p_Side) =>
        new[] { (0, 0), (-1, -1), (-1, 1), (1, -1), (1, 1) }.Select(p_At => Below(p_X + p_At.Item1 * p_Side / 2, p_Y, p_Z + p_At.Item2 * p_Side / 2)).MinBy(p_Height => System.Math.Abs(p_Height - p_Y));

    /// <summary>The model of the first object that is between two places. None when one can be seen from the other.</summary>
    public ImportedModel? Between(Vector3 p_From, Vector3 p_To) =>
        Hits(p_From, p_To - p_From, 1).Select(p_H => ((float Distance, int Model)?)p_H).MinBy(p_H => p_H!.Value.Distance) is var (_, s_Model) ? p_Models[s_Model] : null;

    /// <summary>What a line crosses, and after how many times its direction.</summary>
    private IEnumerable<(float Distance, int Model)> Hits(Vector3 p_From, Vector3 p_Along, float p_Times)
    {
        foreach (var s_Placement in p_Placements)
        {
            var s_Model = p_Models[s_Placement.Model];
            var (s_Middle, s_Radius) = Bounds(s_Placement.Model);
            var s_Scale = new[] { Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ }.Max(p_Axis => Vector3.TransformNormal(p_Axis, s_Placement.Transform).Length());
            var s_To = Vector3.Transform(s_Middle, s_Placement.Transform) - p_From;
            var s_Nearest = System.Math.Clamp(Vector3.Dot(s_To, p_Along) / p_Along.LengthSquared(), 0, p_Times);
            if (Vector3.Distance(s_To, s_Nearest * p_Along) > s_Radius * s_Scale || !Matrix4x4.Invert(s_Placement.Transform, out var s_Inverse))
                continue;

            var (s_Origin, s_Direction) = (Vector3.Transform(p_From, s_Inverse), Vector3.TransformNormal(p_Along, s_Inverse));
            foreach (var s_Subset in s_Model.Whole(0))
            {
                for (var i = 0; i + 2 < s_Subset.Indices.Length; i += 3)
                {
                    if (Distance(s_Origin, s_Direction, s_Subset.Positions[s_Subset.Indices[i]], s_Subset.Positions[s_Subset.Indices[i + 1]], s_Subset.Positions[s_Subset.Indices[i + 2]]) is var (s_Distance, u, v) && s_Distance <= p_Times
                        && IsSolid(s_Model.Materials[s_Subset.Material], s_Subset, i, u, v))
                        yield return (s_Distance, s_Placement.Model);
                }
            }
        }
    }

    /// <summary>Whether nearly nothing around a place on a triangle is a hole.</summary>
    private bool IsSolid(ImportedMaterial p_Material, ImportedSubset p_Subset, int p_Triangle, float p_U, float p_V)
    {
        if (!p_Material.IsAlphaTested)
            return true;
        if (p_Material.Diffuse is not { } s_Name)
            return false;

        const float c_Solid = 0.9f;
        if (!m_Holes.TryGetValue(s_Name, out var s_Texture))
        {
            const int c_Side = 16;
            var s_Image = p_Texture(s_Name);
            m_Holes[s_Name] = s_Texture = new TextureSampler(s_Image, System.Math.Clamp(BitOperations.Log2((uint)System.Math.Max(s_Image.Width, 1)) - BitOperations.Log2(c_Side), 0, s_Image.MipCount - 1));
        }

        var (a, b, c) = (p_Subset.TexCoords[p_Subset.Indices[p_Triangle]], p_Subset.TexCoords[p_Subset.Indices[p_Triangle + 1]], p_Subset.TexCoords[p_Subset.Indices[p_Triangle + 2]]);
        var s_At = a + p_U * (b - a) + p_V * (c - a);
        return s_Texture.Raw(s_At.X, s_At.Y).W > c_Solid;
    }

    private (Vector3 Middle, float Radius) Bounds(int p_Model)
    {
        if (m_Bounds.TryGetValue(p_Model, out var s_Known))
            return s_Known;

        var s_Points = p_Models[p_Model].Whole(0).SelectMany(p_S => p_S.Positions).DefaultIfEmpty().ToList();
        var s_Middle = (s_Points.Aggregate(Vector3.Min) + s_Points.Aggregate(Vector3.Max)) / 2;
        return m_Bounds[p_Model] = (s_Middle, s_Points.Max(p_P => Vector3.Distance(p_P, s_Middle)));
    }

    /// <summary>How many times its direction a line goes to a triangle, and how far that is along its sides. None when it misses it.</summary>
    private static (float Distance, float U, float V)? Distance(Vector3 p_Origin, Vector3 p_Direction, Vector3 p_A, Vector3 p_B, Vector3 p_C)
    {
        var (s_Ab, s_Ac) = (p_B - p_A, p_C - p_A);
        var s_Cross = Vector3.Cross(p_Direction, s_Ac);
        var s_Determinant = Vector3.Dot(s_Ab, s_Cross);
        if (s_Determinant == 0)
            return null;

        var s_To = p_Origin - p_A;
        var u = Vector3.Dot(s_To, s_Cross) / s_Determinant;
        var s_Other = Vector3.Cross(s_To, s_Ab);
        var v = Vector3.Dot(p_Direction, s_Other) / s_Determinant;
        var t = Vector3.Dot(s_Ac, s_Other) / s_Determinant;
        return u >= 0 && v >= 0 && u + v <= 1 && t >= 0 ? (t, u, v) : null;
    }
}
