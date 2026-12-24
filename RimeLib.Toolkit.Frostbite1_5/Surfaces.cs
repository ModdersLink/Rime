using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>What the names of the game's physics materials and destruction effects say things are made of.</summary>
internal static class Surfaces
{
    /// <summary>The first word that a name has decides, e.g. chickenwire_metal is wire.</summary>
    private static readonly (string Word, SurfaceKind Kind)[] s_Words =
    [
        ("wire", SurfaceKind.Wire), ("fence", SurfaceKind.Wire), ("glass", SurfaceKind.Glass), ("wood", SurfaceKind.Wood), ("brick", SurfaceKind.Brick), ("concrete", SurfaceKind.Concrete),
        ("asphalt", SurfaceKind.Concrete), ("plaster", SurfaceKind.Concrete), ("stone", SurfaceKind.Stone), ("rock", SurfaceKind.Stone), ("metal", SurfaceKind.Metal), ("jeep", SurfaceKind.Metal),
        ("vehicle", SurfaceKind.Metal), ("bridge", SurfaceKind.Concrete), ("sand", SurfaceKind.Soil), ("dirt", SurfaceKind.Soil), ("soil", SurfaceKind.Soil), ("grass", SurfaceKind.Soil),
        ("gravel", SurfaceKind.Soil), ("mud", SurfaceKind.Soil),
    ];

    /// <summary>None when the name says nothing.</summary>
    public static SurfaceKind? Of(string p_Name)
    {
        foreach (var (s_Word, s_Kind) in s_Words)
        {
            if (p_Name.Contains(s_Word, StringComparison.OrdinalIgnoreCase))
                return s_Kind;
        }

        return null;
    }

    /// <summary>What an effect throws around, none for one that is only heard or burns.</summary>
    public static SurfaceKind? OfEffect(string p_Name) =>
        p_Name.Contains("ambient", StringComparison.OrdinalIgnoreCase) ? null
        : p_Name.Contains("destructionsmoke", StringComparison.OrdinalIgnoreCase) ? SurfaceKind.Dust
        : Of(p_Name) ?? (p_Name.Contains("destruction_object", StringComparison.OrdinalIgnoreCase) ? SurfaceKind.Unknown : null);
}
