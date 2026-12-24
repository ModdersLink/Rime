using fb;
using RimeLib.Content.Mounting;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <summary>
/// What Battlefield 3 has for what things are made of. A material of the game is a pair of a physics property, which says what
/// damages something, and a physical material, which says how it sounds and what a bullet throws up.
/// </summary>
sealed class Surfaces
{
    const string c_Container = "materials/materialcontainer";

    /// <summary>The property of what no damage breaks.</summary>
    const byte c_Solid = 34;

    /// <summary>The physical materials that most of the game's own models of the kind have.</summary>
    static readonly Dictionary<SurfaceKind, byte> s_Physical = new()
    {
        [SurfaceKind.Unknown] = 9, [SurfaceKind.Concrete] = 8, [SurfaceKind.Brick] = 8, [SurfaceKind.Stone] = 14, [SurfaceKind.Wood] = 13, [SurfaceKind.Metal] = 3,
        [SurfaceKind.Wire] = 95, [SurfaceKind.Glass] = 10, [SurfaceKind.Soil] = 12, [SurfaceKind.Dust] = 8,
    };

    /// <summary>
    /// The properties of what breaks: walls as the storefronts and garage doors of the game, which only explosives and heavy
    /// weapons go through, props as its lamp posts and benches, and glass as its windows.
    /// </summary>
    static readonly Dictionary<SurfaceKind, byte> s_Breaking = new()
    {
        [SurfaceKind.Unknown] = 73, [SurfaceKind.Concrete] = 72, [SurfaceKind.Brick] = 72, [SurfaceKind.Stone] = 72, [SurfaceKind.Wood] = 73, [SurfaceKind.Metal] = 73,
        [SurfaceKind.Wire] = 73, [SurfaceKind.Glass] = 75, [SurfaceKind.Soil] = 72, [SurfaceKind.Dust] = 72,
    };

    const string c_Effects = "fx/destruction/generic/";

    /// <summary>The effects of what flies around when something small, of a metre or two, or large breaks.</summary>
    static readonly Dictionary<SurfaceKind, string[]> s_Debris = new()
    {
        [SurfaceKind.Unknown] = ["props/default/fx_propdefault_01_s", "props/default/fx_propdefault_01_m", "props/default/fx_propdefault_01_l"],
        [SurfaceKind.Concrete] = ["props/concrete/fx_propconcrete_01_s", "props/concrete/fx_propconcrete_01_m", "props/concrete/fx_propconcrete_01_l"],
        [SurfaceKind.Brick] = ["debris/fx_bricks_mp_01_s", "props/concrete/fx_propredbrick_01_m", "building/facadecollapse/fx_facadecollapse_01_m_bricks"],
        [SurfaceKind.Stone] = ["props/concrete/fx_propconcrete_01_s", "props/concrete/fx_propconcrete_01_m", "props/concrete/fx_propconcrete_01_l"],
        [SurfaceKind.Wood] = ["props/wood/fx_propwood_01_s", "props/wood/fx_propwood_01_m", "props/wood/fx_propwood_01_l"],
        [SurfaceKind.Metal] = ["props/metal/fx_propmetal_s_01", "props/metal/fx_propmetal_m_01", "props/metal/fx_propmetal_l_01"],
        [SurfaceKind.Wire] = ["props/metal/fx_propmetal_s_01", "props/metal/fx_propmetal_s_01", "props/metal/fx_propmetal_m_01"],
        [SurfaceKind.Glass] = ["props/glass/fx_propglass_01_s", "props/glass/fx_propglass_01_m", "props/glass/fx_propglass_01_l"],
        [SurfaceKind.Soil] = ["props/sand/fx_propsand_m_01", "props/sand/fx_propsand_m_01", "props/sand/fx_propsand_m_01"],
        [SurfaceKind.Dust] = ["props/concrete/fx_concretedust_01_m", "props/concrete/fx_concretedust_01_m", "building/facade/fx_facade_01_m"],
    };

    readonly Dictionary<(byte Property, byte Physical), uint> m_Words;

    public Surfaces(IEngineMounter p_Mounter)
    {
        if (!p_Mounter.TryGetPartition(c_Container, out var s_Object))
            throw new BuildException(BuildError.DependencyMissing, $"The game has no partition '{c_Container}'.");

        using var s_Reader = new EbxReader();
        m_Words = s_Reader.ParsePartition(c_Container, s_Object.FirstVariant).InstanceMap.Values.OfType<MaterialContainerPair>()
            .ToDictionary(p_Pair => (unchecked((byte)p_Pair.PhysicsPropertyIndex), unchecked((byte)p_Pair.PhysicsMaterialIndex)), p_Pair => p_Pair.FlagsAndIndex);
    }

    /// <summary>The word that a shape names its material by, which is an index with flags in its high byte.</summary>
    /// <param name="p_Breaking">What it breaks like, if it breaks.</param>
    public uint Material(SurfaceKind p_Surface, SurfaceKind? p_Breaking) => m_Words[(p_Breaking is { } s_Kind ? s_Breaking[s_Kind] : c_Solid, s_Physical[p_Surface])];

    /// <param name="p_Size">Metres of the longest side of what breaks.</param>
    public static string Debris(SurfaceKind p_Surface, float p_Size) => c_Effects + s_Debris[p_Surface][p_Size < 0.8f ? 0 : p_Size < 2.5f ? 1 : 2];
}
