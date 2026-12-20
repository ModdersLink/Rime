namespace RimeLib.Havok;

/// <summary>
/// A placement of shapes that numbers parts of its own, as a static model group's member is: the
/// shapes under it are shared with the other members of the same model.
/// </summary>
public class hkpShapeInstance
{
    /// <summary>The instance's position among those of its root.</summary>
    public int Index { get; set; }

    /// <summary>Where the instance is in the resource.</summary>
    public hkpPlacement Placement { get; set; } = hkpPlacement.Identity;

    /// <summary>The resource part of the instance's first part; the shapes under it number theirs from it.</summary>
    public int FirstPart { get; set; }

    public int PartCount { get; set; }

    /// <summary>
    /// The shapes without those of the instances whose parts are taken out; the other instances' parts move up to where
    /// the resource has them without the taken ones.
    /// </summary>
    /// <exception cref="System.IO.InvalidDataException">The parts taken are not whole instances.</exception>
    public static List<hkpCollisionShape> Without(IEnumerable<hkpCollisionShape> p_Shapes, IReadOnlyList<(int First, int Count)> p_Parts)
    {
        var s_Left = new List<hkpCollisionShape>();
        var s_Moved = new Dictionary<hkpShapeInstance, bool>(ReferenceEqualityComparer.Instance);
        foreach (var s_Shape in p_Shapes)
        {
            if (s_Shape.Instance is not { } s_Instance)
                throw new System.IO.InvalidDataException("A shape of no instance in physics to take instances out of.");

            if (!s_Moved.TryGetValue(s_Instance, out var s_Stays))
            {
                s_Stays = !p_Parts.Any(p_P => s_Instance.FirstPart >= p_P.First && s_Instance.FirstPart < p_P.First + p_P.Count);
                if (p_Parts.Any(p_P => s_Instance.FirstPart < p_P.First + p_P.Count && s_Instance.FirstPart + s_Instance.PartCount > p_P.First
                                       && (s_Instance.FirstPart < p_P.First || s_Instance.FirstPart + s_Instance.PartCount > p_P.First + p_P.Count)))
                    throw new System.IO.InvalidDataException($"The instance of part {s_Instance.FirstPart} is only partly among the parts taken out.");
                if (s_Stays)
                    s_Instance.FirstPart -= p_Parts.Where(p_P => p_P.First < s_Instance.FirstPart).Sum(p_P => p_P.Count);
                s_Moved[s_Instance] = s_Stays;
            }

            if (s_Stays)
                s_Left.Add(s_Shape);
        }

        return s_Left;
    }
}
