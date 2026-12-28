using RimeLib.Serialization.Frostbite1_5;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <summary>
/// The pieces of a model by the names that the parts of its mesh and of its collision share. The blueprint has a component for
/// each part that can break, with the name of the mesh part to show for each state of its health.
/// </summary>
internal sealed class ModelPieces
{
    /// <summary>What the parts of the mesh that no component names are together.</summary>
    private const string c_Rest = "rest";

    private readonly Dictionary<string, int?> m_ByName = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<uint, int?> m_ByHash = [];
    private readonly Dictionary<string, SurfaceKind> m_Surfaces = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<ImportedPiece> m_Pieces = [];
    private readonly ImportedDestruction? m_Destruction;
    private bool m_HasRest;

    /// <param name="p_Physics">The asset with the collision, which has the materials of the parts.</param>
    public ModelPieces(GameContent p_Content, DbxInstance? p_Blueprint, DbxInstance? p_Physics)
    {
        foreach (var s_Info in p_Physics?.Items("PartInfoDatas").Select(DbxInstance.Named) ?? [])
        {
            if (s_Info.GetValueOrDefault("Name")?.Text is { } s_Name)
                m_Surfaces[s_Name] = Surfaces.Of(s_Info.GetValueOrDefault("MaterialName")?.Text ?? "") ?? SurfaceKind.Unknown;
        }

        var s_Entity = p_Content.Follow(p_Blueprint, "Object");
        var s_Components = (s_Entity == null ? [] : p_Content.FollowAll(s_Entity, "Components")).Where(p_I => p_I.Type == "PartComponentData").ToList();
        var s_States = s_Components.Select(p_Part => p_Content.FollowAll(p_Part, "HealthStates").OrderByDescending(p_S => p_S.Float("Health")).ToList()).ToList();
        if (s_States.All(p_S => p_S.Count < 2))
            return;

        var s_Parts = s_Components.Zip(s_States).Where(p_P => p_P.Second.Count > 0).Select(p_P => new ImportedPart(p_P.First.Text("Name"),
            p_P.Second.Select(p_S => new ImportedPartState(p_S.Float("Health"), Named(p_S.Text("MeshName")), Debris(p_S))).ToList(),
            p_P.First.Bool("IsSupported"), p_P.First.Bool("IsFragile"))).ToList();
        m_Destruction = new ImportedDestruction(s_Parts, Links(p_Content, s_Entity!, s_Parts));
    }

    /// <summary>The pieces that were asked for by a name or have one.</summary>
    public IReadOnlyList<ImportedPiece> Pieces => m_Destruction == null ? [new ImportedPiece(c_Rest, Common())] : m_HasRest ? [.. m_Pieces, new ImportedPiece(c_Rest, Common())] : m_Pieces;

    public ImportedDestruction? Destruction => m_Destruction == null || !m_HasRest
        ? m_Destruction
        : m_Destruction with { Parts = [.. m_Destruction.Parts, new ImportedPart(c_Rest, [new ImportedPartState(100, m_Pieces.Count, [])], true, false)] };

    /// <summary>The piece with a part of the mesh, or with a mesh without parts, which is that of a model's only part.</summary>
    public int Of(string? p_Part) => (p_Part != null ? m_ByName.GetValueOrDefault(p_Part) : m_Destruction is { Parts: [{ States: [{ Piece: var s_Whole }, ..] }] } ? s_Whole : null) ?? Rest();

    /// <summary>The piece with a part of the collision, by the hash of its name.</summary>
    public int Of(uint? p_Part) => (p_Part is { } s_Hash ? m_ByHash.GetValueOrDefault(s_Hash) : null) ?? Rest();

    private int Rest()
    {
        m_HasRest = true;
        return m_Pieces.Count;
    }

    /// <summary>What most parts are made of.</summary>
    private SurfaceKind Common() => m_Surfaces.Values.Where(p_S => p_S != SurfaceKind.Unknown).GroupBy(p_S => p_S).OrderByDescending(p_G => p_G.Count()).Select(p_G => p_G.Key).FirstOrDefault();

    private int? Named(string p_Mesh)
    {
        if (p_Mesh.Length == 0)
            return null;
        if (!m_ByName.TryGetValue(p_Mesh, out var s_Piece))
        {
            m_ByName[p_Mesh] = s_Piece = m_Pieces.Count;
            m_ByHash[RimeLib.Frostbite.Utils.HashQuick(p_Mesh.ToLowerInvariant())] = s_Piece;
            m_Pieces.Add(new ImportedPiece(p_Mesh, m_Surfaces.GetValueOrDefault(p_Mesh)));
        }

        return s_Piece;
    }

    private static List<SurfaceKind> Debris(DbxInstance p_State) => p_State.References("Effects").Select(p_Effect => DbxPartition.Split(p_Effect).Partition)
        .Where(p_Name => p_Name != null).Select(p_Name => Surfaces.OfEffect(p_Name![(p_Name!.LastIndexOf('/') + 1)..])).OfType<SurfaceKind>().Distinct().ToList();

    private static List<(int, int)> Links(GameContent p_Content, DbxInstance p_Entity, List<ImportedPart> p_Parts)
    {
        int Index(DbxInstance p_Link, string p_Field) => p_Parts.FindIndex(p_P => p_P.Name.Equals(p_Link.Text(p_Field), StringComparison.OrdinalIgnoreCase));

        return p_Content.FollowAll(p_Entity, "PartLinks").Select(p_L => (Index(p_L, "PartComponentName1"), Index(p_L, "PartComponentName2"))).Where(p_L => p_L.Item1 >= 0 && p_L.Item2 >= 0).Distinct().ToList();
    }
}
