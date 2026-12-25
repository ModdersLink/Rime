using System.Collections.Concurrent;
using RimeLib.Frostbite.Core;
using RimeLib.Mesh.Sets;
using RimeLib.Serialization.Conversion;
using RimeLib.Shader;

namespace RimeLib.Toolkit.Conversion;

/// <summary>A subset of a converted MeshSet as the target writes it, with its material's shader and its vertex declaration's hash.</summary>
/// <param name="Repackable">Whether its vertices are in one stream, which can be repacked.</param>
/// <param name="Skinning">
/// The skinning method the target draws it with (fb::ShaderSkinningMethod): none for a rigid mesh, for a composite one
/// null, or one bone where the mesh moves its parts (MeshRenderer); for a skinned one by the bones of its vertices.
/// </param>
/// <param name="Variation">Whether its shader is a material variation's, not its own material's.</param>
/// <param name="Instancing">
/// The instancing method the target draws it with, where only one does: an effect's mesh is drawn as particles,
/// instanced by their world transforms (fb::ShaderInstancingMethod_WorldTransform4x3Float), one laid along
/// broken edges with a lightmap offset each (fb::ShaderInstancingMethod_ObjectTransform4x3InstanceData4x1Half),
/// one the terrain scatters as its type has it (scatter_meshes).
/// </param>
/// <param name="DepthOnly">Whether only shadows and depth are drawn with it, which no light falls on.</param>
public sealed record ConvertedSubset(string Mesh, int Lod, int Index, InstanceRef Shader, MeshSubsetModel Subset, uint Declaration, bool Repackable,
    int? Skinning, bool Variation = false, int? Instancing = null, bool DepthOnly = false)
{
    /// <summary>The subset's vertices in one stream of the layout.</summary>
    public MeshSubsetModel In(VertexLayout p_Layout) =>
        Subset with { Elements = p_Layout.Elements, VertexStride = p_Layout.Stride, Streams = [new VertexStream(p_Layout.Stride, VertexClassification.PerVertex)] };
}

/// <summary>The vertex layouts the target's shaders have solutions for, from its shader databases.</summary>
/// <param name="p_Declarations">The databases' declarations, read when first needed: reading them loads every database.</param>
/// <param name="p_Key">The key the databases hold a shader under; none for a shader the target has not got.</param>
public sealed class SolutionLayouts(Func<ShaderDeclarations> p_Declarations, Func<InstanceRef, uint?> p_Key, IMeshSetCodec p_Codec)
{
    private readonly Lazy<ShaderDeclarations> m_Declarations = new(p_Declarations);
    private readonly ConcurrentDictionary<GUID, uint?> m_Keys = new();
    private readonly ConcurrentDictionary<uint, VertexLayout?> m_Layouts = new();
    private readonly ConcurrentDictionary<uint, VertexLayout?> m_InstancedLayouts = new();
    private readonly ConcurrentDictionary<(uint Shader, int? Skinning, int? Instancing), IReadOnlyList<VertexLayout>> m_ByShader = new();

    /// <summary>Whether the shader has a solution for the declaration with the skinning method (any where null).</summary>
    public bool Draws(InstanceRef p_Shader, uint p_Declaration, int? p_Skinning, int? p_Instancing = null) =>
        Key(p_Shader) is { } s_Key && Declarations.Draws(s_Key, p_Declaration, p_Skinning, p_Instancing);

    /// <summary>
    /// Whether the shader has a solution for the subset as it is: for an instanced one, for an instanced
    /// declaration whose per-vertex stream is its layout.
    /// </summary>
    public bool Draws(InstanceRef p_Shader, ConvertedSubset p_Subset) => p_Subset.Instancing != null
        ? VertexLayout.OneStream(p_Subset.Subset) is { } s_Own && Layouts(p_Shader, p_Subset.Skinning, p_Subset.Instancing).Contains(s_Own)
        : Draws(p_Shader, p_Subset.Declaration, p_Subset.Skinning);

    /// <summary>The instanced declarations whose per-vertex stream is the layout, by hash.</summary>
    public IEnumerable<uint> InstancedDeclarations(VertexLayout p_Layout)
    {
        foreach (var s_Hash in Declarations.Declarations.Keys)
        {
            if (Layout(s_Hash, true) is { } s_Layout && s_Layout.Equals(p_Layout))
                yield return s_Hash;
        }
    }

    /// <summary>A declaration's one-stream layout, or for an instanced one its per-vertex stream's.</summary>
    private VertexLayout? Layout(uint p_Hash, bool p_Instanced)
    {
        var s_Cache = p_Instanced ? m_InstancedLayouts : m_Layouts;
        if (!s_Cache.TryGetValue(p_Hash, out var s_Layout))
        {
            s_Cache[p_Hash] = s_Layout = Declarations.Declarations.TryGetValue(p_Hash, out var s_Bytes)
                && p_Codec.ReadDeclaration(s_Bytes) is var (s_Elements, s_Streams)
                ? p_Instanced ? VertexLayout.PerVertexOfInstanced(s_Elements, s_Streams) : VertexLayout.OneStream(s_Elements, s_Streams)
                : null;
        }

        return s_Layout;
    }

    /// <summary>The layout of a declaration the shader has a solution for with the subset's elements, if any.</summary>
    public VertexLayout? Fits(InstanceRef p_Shader, ConvertedSubset p_Subset) =>
        Draws(p_Shader, p_Subset) ? VertexLayout.OneStream(p_Subset.Subset)
        : Layouts(p_Shader, p_Subset.Skinning, p_Subset.Instancing).FirstOrDefault(p_L => p_L.Elements.SequenceEqual(p_Subset.Subset.Elements));

    /// <summary>The layout of a declaration the shader has a solution for that the subset's vertices fit best.</summary>
    public VertexLayout? Closest(InstanceRef p_Shader, ConvertedSubset p_Subset) =>
        VertexLayout.OneStream(p_Subset.Subset) is { } s_Own ? VertexLayoutChoice.Closest(s_Own, Layouts(p_Shader, p_Subset.Skinning, p_Subset.Instancing)) : null;

    /// <summary>
    /// The layout of the current one's elements, in any order, that every one of the shaders has a solution for;
    /// where there is none, one without the vertex colour alone. Of any elements with <paramref name="p_Any"/>.
    /// </summary>
    public VertexLayout? Shared(IEnumerable<InstanceRef> p_Shaders, ConvertedSubset p_Subset, VertexLayout p_Current, bool p_Any = false)
    {
        var s_Usages = p_Current.Elements.Select(p_E => p_E.Usage).ToHashSet();
        var s_Uncoloured = s_Usages.Where(p_U => p_U != VertexUsage.Color0).ToHashSet();
        var s_Shared = p_Shaders.Select(p_S => Layouts(p_S, p_Subset.Skinning, p_Subset.Instancing).ToList())
            .Aggregate((p_All, p_One) => p_All.Where(p_One.Contains).ToList())
            .Where(p_L => p_Any || s_Uncoloured.SetEquals(p_L.Elements.Select(p_E => p_E.Usage).Where(p_U => p_U != VertexUsage.Color0 || !s_Usages.Contains(p_U))));
        return VertexLayout.OneStream(p_Subset.Subset) is { } s_Own ? VertexLayoutChoice.Closest(s_Own, s_Shared) : null;
    }

    private ShaderDeclarations Declarations => m_Declarations.Value;

    private uint? Key(InstanceRef p_Shader)
    {
        if (!m_Keys.TryGetValue(p_Shader.Partition, out var s_Key))
            m_Keys[p_Shader.Partition] = s_Key = p_Key(p_Shader);
        return s_Key;
    }

    /// <summary>
    /// The one-stream layouts of the declarations the shader has solutions for with the skinning method (any
    /// where null), in hash order.
    /// </summary>
    private IReadOnlyList<VertexLayout> Layouts(InstanceRef p_Shader, int? p_Skinning, int? p_Instancing)
    {
        if (Key(p_Shader) is not { } s_Key || !Declarations.ByShader.TryGetValue(s_Key, out var s_Hashes))
            return [];

        if (!m_ByShader.TryGetValue((s_Key, p_Skinning, p_Instancing), out var s_Layouts))
        {
            m_ByShader[(s_Key, p_Skinning, p_Instancing)] = s_Layouts = s_Hashes.Order().Where(p_H => Declarations.Draws(s_Key, p_H, p_Skinning, p_Instancing))
                .Select(p_H => Layout(p_H, p_Instancing != null)).OfType<VertexLayout>().ToList();
        }

        return s_Layouts;
    }
}

/// <summary>
/// How many of a shader's subsets a target shader draws. Every target shader is asked, some many times, and most subsets
/// are alike in all that decides it: each kind of them is looked at once per target shader.
/// </summary>
internal sealed class SubsetsDrawn
{
    private readonly SolutionLayouts m_Declarations;
    private readonly List<(ConvertedSubset Subset, int Count)> m_Kinds;
    private readonly Dictionary<InstanceRef, int> m_AsTheyAre = new();
    private readonly Dictionary<InstanceRef, (int Fitting, int Reached)> m_Repacked = new();

    public SubsetsDrawn(SolutionLayouts p_Declarations, IEnumerable<ConvertedSubset> p_Subsets)
    {
        m_Declarations = p_Declarations;
        m_Kinds = p_Subsets.GroupBy(p_S => (p_S.Declaration, p_S.Skinning, p_S.Instancing, p_S.Repackable, VertexLayout.OneStream(p_S.Subset)))
            .Select(p_G => (p_G.First(), p_G.Count())).ToList();
        Count = m_Kinds.Sum(p_K => p_K.Count);
    }

    public int Count { get; }

    /// <summary>Those it draws as they are.</summary>
    public int AsTheyAre(InstanceRef p_StandIn)
    {
        if (!m_AsTheyAre.TryGetValue(p_StandIn, out var s_Drawn))
            m_AsTheyAre[p_StandIn] = s_Drawn = m_Kinds.Where(p_K => m_Declarations.Draws(p_StandIn, p_K.Subset)).Sum(p_K => p_K.Count);
        return s_Drawn;
    }

    /// <summary>Those it draws as they are or with the same elements in another stride.</summary>
    public int Fitting(InstanceRef p_StandIn) => Repacked(p_StandIn).Fitting;

    /// <summary>Those it draws as they are or repacked to any layout it has a solution for.</summary>
    public int Reached(InstanceRef p_StandIn) => Repacked(p_StandIn).Reached;

    /// <summary>
    /// A stand-in draws a subset it reaches at all before one it draws as it is: one with no solution for a
    /// subset's skinning method cannot be repacked to one either.
    /// </summary>
    public long Score(InstanceRef p_StandIn) => (long)Reached(p_StandIn) * 100000 + Fitting(p_StandIn);

    private (int Fitting, int Reached) Repacked(InstanceRef p_StandIn)
    {
        if (m_Repacked.TryGetValue(p_StandIn, out var s_Known))
            return s_Known;

        var (s_Fitting, s_Reached) = (0, 0);
        foreach (var (s_Subset, s_Count) in m_Kinds)
        {
            if (m_Declarations.Draws(p_StandIn, s_Subset) || s_Subset.Repackable && m_Declarations.Fits(p_StandIn, s_Subset) != null)
            {
                s_Fitting += s_Count;
                s_Reached += s_Count;
            }
            else if (s_Subset.Repackable && m_Declarations.Closest(p_StandIn, s_Subset) != null)
            {
                s_Reached += s_Count;
            }
        }

        return m_Repacked[p_StandIn] = (s_Fitting, s_Reached);
    }
}

/// <summary>What the shader selection chooses from, all of it read before it runs.</summary>
/// <param name="Subsets">Every converted subset with a shader, its material variations' included.</param>
/// <param name="Used">The converted mesh materials' shaders, with the parameters their materials set.</param>
/// <param name="AnyMesh">The target's shaders of any mesh.</param>
/// <param name="OfKind">The target's shaders of the kind of mesh a converted shader draws (skinned, composite or rigid).</param>
/// <param name="IsTargetOwn">Whether a shader is one of the target's own, which stays unless a stand-in draws more.</param>
/// <param name="Volumes">The target's shaders that draw a destruction volume.</param>
/// <param name="IsVolume">Whether a converted shader draws a destruction volume.</param>
/// <param name="EarlierTranslation">The stand-in an earlier bundle translated a shader onto, if any.</param>
/// <param name="Carried">The shaders carried over whole, which draw with their own solutions and are not chosen for.</param>
/// <param name="Translates">Whether a shader's pixel shader translates onto a stand-in; null where none is translated.</param>
/// <param name="EarlierLayouts">The layouts subsets are already repacked to, by mesh, LOD and subset index.</param>
public sealed record ShaderCandidates(
    SolutionLayouts Declarations,
    IMeshSetCodec Codec,
    IReadOnlyList<ConvertedSubset> Subsets,
    IReadOnlyDictionary<InstanceRef, (ShaderParameters Parameters, int Materials)> Used,
    ShaderStandIns AnyMesh,
    Func<InstanceRef, ShaderStandIns> OfKind,
    Func<InstanceRef, bool> IsTargetOwn,
    ShaderStandIns Volumes,
    Func<InstanceRef, bool> IsVolume,
    Func<InstanceRef, ShaderParameters, ShaderStandIn?> EarlierTranslation,
    IReadOnlySet<InstanceRef> Carried,
    Func<InstanceRef, InstanceRef, bool>? Translates,
    IReadOnlyDictionary<string, Dictionary<(int Lod, int Subset), VertexLayout>> EarlierLayouts);

/// <summary>The stand-ins chosen, the layouts subsets need for them, and why each subset left is not drawn.</summary>
public sealed class ShaderChoices
{
    /// <summary>The target shader each converted shader stands in by.</summary>
    public Dictionary<InstanceRef, ShaderStandIn> Picks { get; } = new();

    /// <summary>The most alike target shader of each, which its translation keeps the look of.</summary>
    public Dictionary<InstanceRef, InstanceRef> Alike { get; } = new();

    /// <summary>The layouts chosen for subsets, by mesh, LOD and subset index, over <see cref="ShaderCandidates.EarlierLayouts"/>.</summary>
    public Dictionary<string, Dictionary<(int Lod, int Subset), VertexLayout>> Layouts { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Every subset with its final layout and declaration.</summary>
    public IReadOnlyList<ConvertedSubset> Written { get; internal set; } = [];

    /// <summary>A destruction volume's shader, the volume shader that reaches most of its subsets, and how many.</summary>
    public List<(InstanceRef Shader, ShaderStandIn StandIn, int Reached, int Subsets)> Volumes { get; } = new();

    /// <summary>A stand-in taken over the better pick because the shader translates onto it.</summary>
    public List<(InstanceRef Shader, ShaderStandIn Onto, ShaderStandIn Instead)> Translatable { get; } = new();

    /// <summary>The first pass's stand-ins, with how many of the shader's subsets each draws as they are.</summary>
    public List<(InstanceRef Shader, ShaderStandIn StandIn, int Drawn, int Subsets)> FirstPicks { get; } = new();

    /// <summary>Subsets of the first pass no layout makes their stand-in draw, with the stand-in.</summary>
    public List<(ConvertedSubset Subset, InstanceRef Shader)> Unfitted { get; } = new();

    /// <summary>A stand-in picked again for the subsets as written, with how many of them each draws.</summary>
    public List<(InstanceRef Shader, InstanceRef Was, int WasDrawn, InstanceRef Now, int NowDrawn, int Subsets)> Repicks { get; } = new();

    /// <summary>A subset written in a layout every shader drawing it shares, with how many shaders those are.</summary>
    public List<(ConvertedSubset Subset, int Shaders)> Refitted { get; } = new();

    /// <summary>Subsets as written that the shader they are drawn with has no solution for, with that shader.</summary>
    public List<(ConvertedSubset Subset, InstanceRef Shader)> Undrawn { get; } = new();

    public int All { get; internal set; }
    public int AsAlike { get; internal set; }
    public int AsPicked { get; internal set; }
    public int Repacked { get; internal set; }
    public int Drawn { get; internal set; }
    public int VariationAll { get; internal set; }
    public int VariationDrawn { get; internal set; }
    public int Repicked { get; internal set; }

    /// <summary>Shaders stood in by the most used diffuse shader, none being alike.</summary>
    public int Plainly { get; internal set; }

    /// <summary>The target's own shaders stood in by one that draws more of their subsets.</summary>
    public int Owned { get; internal set; }

    /// <summary>The layout a subset is written in, chosen here or earlier; none where it stays as it is.</summary>
    public VertexLayout? LayoutOf(ShaderCandidates p_In, ConvertedSubset p_Subset) =>
        Layouts.GetValueOrDefault(p_Subset.Mesh)?.GetValueOrDefault((p_Subset.Lod, p_Subset.Index))
        ?? p_In.EarlierLayouts.GetValueOrDefault(p_Subset.Mesh)?.GetValueOrDefault((p_Subset.Lod, p_Subset.Index));

    /// <summary>Adds the first picks made for another shader.</summary>
    internal void AddPicks(ShaderChoices p_Other)
    {
        foreach (var (s_Shader, s_Pick) in p_Other.Picks)
            Picks.Add(s_Shader, s_Pick);
        foreach (var (s_Shader, s_Alike) in p_Other.Alike)
            Alike.Add(s_Shader, s_Alike);

        Volumes.AddRange(p_Other.Volumes);
        Translatable.AddRange(p_Other.Translatable);
        FirstPicks.AddRange(p_Other.FirstPicks);
        Plainly += p_Other.Plainly;
        Owned += p_Other.Owned;
    }

    internal void SetLayout(ConvertedSubset p_Subset, VertexLayout p_Layout)
    {
        if (!Layouts.TryGetValue(p_Subset.Mesh, out var s_Mesh))
            Layouts[p_Subset.Mesh] = s_Mesh = new Dictionary<(int, int), VertexLayout>();
        s_Mesh[(p_Subset.Lod, p_Subset.Index)] = p_Layout;
    }
}

/// <summary>
/// Chooses for each converted mesh shader a target shader that draws its subsets, and the layouts subsets are
/// repacked to for it to have solutions for them: a shader draws a subset only with a solution for its vertex
/// declaration, skinning and instancing method.
/// </summary>
public static class ShaderSelection
{
    /// <summary>The texture of the shader that stands in, by most use, where no target shader is alike.</summary>
    private const string c_Diffuse = "Diffuse";

    /// <summary>How many other stand-ins are tried for one the shader translates onto.</summary>
    private const int c_TranslatableTries = 40;

    public static ShaderChoices Choose(ShaderCandidates p_In)
    {
        var s_Choices = new ShaderChoices();
        var s_Subsets = p_In.Subsets.Where(p_S => !p_S.Variation).ToLookup(p_S => p_S.Shader);

        PickStandIns(p_In, s_Subsets, s_Choices);
        FitBase(p_In, s_Subsets, s_Choices);

        // Every subset as it is written: a shader draws its own material's subsets in the layouts fitted above, and a
        // material variation's in the layout their own material's shader left them in.
        ConvertedSubset AsWritten(ConvertedSubset p_Subset)
        {
            if (s_Choices.LayoutOf(p_In, p_Subset) is not { } s_Layout)
                return p_Subset;

            var s_Subset = p_Subset.In(s_Layout);
            return p_Subset with { Subset = s_Subset, Declaration = p_In.Codec.DeclarationHash(s_Subset) };
        }

        var s_FirstPass = p_In.Subsets.Select(AsWritten).ToList();
        var s_Written = s_FirstPass.ToLookup(p_S => p_S.Shader);
        var s_Skipped = CheckVariations(p_In, s_Written, s_Choices);
        ShareLayouts(p_In, s_Written, s_Skipped, s_Choices);
        var s_Repicked = RepickForVariations(p_In, s_Choices);
        s_Choices.Written = s_Choices.Refitted.Count == 0 && !s_Repicked ? s_FirstPass : p_In.Subsets.Select(AsWritten).ToList();
        if (s_Repicked)
        {
            var s_Left = s_Choices.Written.Where(p_S => !p_In.Carried.Contains(p_S.Shader) && !p_In.Declarations.Draws(DrawnWith(s_Choices, p_S.Shader), p_S)).ToList();
            s_Choices.Undrawn.Clear();
            s_Choices.Undrawn.AddRange(s_Left.Select(p_S => (p_S, DrawnWith(s_Choices, p_S.Shader))));
            s_Choices.VariationDrawn = s_Choices.VariationAll - s_Left.Count(p_S => p_S.Variation);
        }

        return s_Choices;
    }

    private static void PickStandIns(ShaderCandidates p_In, ILookup<InstanceRef, ConvertedSubset> p_Subsets, ShaderChoices p_Choices)
    {
        var s_Each = p_In.Used.Where(p_U => !p_In.Carried.Contains(p_U.Key)).ToList().AsParallel().AsOrdered().Select(p_U =>
        {
            var (s_Shader, (s_Parameters, _)) = p_U;
            var s_Choices = new ShaderChoices();
            var s_Subsets = new SubsetsDrawn(p_In.Declarations, p_Subsets[s_Shader]);
            if (p_In.IsTargetOwn(s_Shader))
                PickOverOwn(p_In, s_Choices, s_Shader, s_Parameters, s_Subsets);
            else
                PickStandIn(p_In, s_Choices, s_Shader, s_Parameters, s_Subsets);

            if (s_Choices.Picks.TryGetValue(s_Shader, out var s_Pick))
                s_Choices.FirstPicks.Add((s_Shader, s_Pick, s_Subsets.Fitting(s_Pick.Shader), s_Subsets.Count));

            return s_Choices;
        });

        foreach (var s_Choices in s_Each)
            p_Choices.AddPicks(s_Choices);
    }

    /// <summary>The target's own shader stays unless a stand-in draws more of its subsets.</summary>
    private static void PickOverOwn(ShaderCandidates p_In, ShaderChoices p_Choices, InstanceRef p_Shader, ShaderParameters p_Parameters,
        SubsetsDrawn p_Subsets)
    {
        var s_Own = p_Subsets.Reached(p_Shader);
        if (s_Own == p_Subsets.Count)
            return;

        var s_Better = Pool(p_In, p_Shader, p_Parameters).Choose(p_Parameters, p_S => p_Subsets.Reached(p_S));
        if (s_Better == null || p_Subsets.Reached(s_Better.Shader) <= s_Own)
            return;

        p_Choices.Picks[p_Shader] = s_Better;
        p_Choices.Alike[p_Shader] = p_Shader;
        ++p_Choices.Owned;
    }

    private static void PickStandIn(ShaderCandidates p_In, ShaderChoices p_Choices, InstanceRef p_Shader, ShaderParameters p_Parameters,
        SubsetsDrawn p_Subsets)
    {
        var s_From = Pool(p_In, p_Shader, p_Parameters);
        if (p_In.IsVolume(p_Shader) && PickVolume(p_In, p_Choices, p_Shader, p_Parameters, p_Subsets))
            return;

        var s_Chosen = MostReaching(p_In, p_Shader, p_Parameters, p_Subsets, s_From);
        var s_ChosenScore = s_Chosen == null ? 0 : p_Subsets.Score(s_Chosen.Shader);
        if (p_In.EarlierTranslation(p_Shader, p_Parameters) is { } s_Earlier && p_Subsets.Score(s_Earlier.Shader) >= s_ChosenScore)
        {
            // An earlier bundle translated the shader onto this stand-in: the database holds that entry under
            // the shader's name, so this bundle's meshes are fitted to the same stand-in and draw with it.
            p_Choices.Picks[p_Shader] = s_Earlier;
            p_Choices.Alike[p_Shader] = s_From.Choose(p_Parameters)?.Shader ?? s_Earlier.Shader;
        }
        else if (s_Chosen != null)
        {
            p_Choices.Picks[p_Shader] = s_Chosen;
            p_Choices.Alike[p_Shader] = s_From.Choose(p_Parameters)?.Shader ?? s_Chosen.Shader;
        }
        else if ((p_In.OfKind(p_Shader).MostUsed(c_Diffuse) ?? p_In.AnyMesh.MostUsed(c_Diffuse)) is { } s_Plain)
        {
            p_Choices.Picks[p_Shader] = s_Plain;
            p_Choices.Alike[p_Shader] = s_Plain.Shader;
            ++p_Choices.Plainly;
        }

        if (p_Choices.Picks.TryGetValue(p_Shader, out var s_Picked))
        {
            p_Choices.Picks[p_Shader] = Translatable(p_In, p_Choices, p_Shader, p_Parameters, s_Picked,
                p_Subsets.Score, p_Subsets.Reached);
        }
    }

    /// <summary>
    /// A shader of a destruction volume stands in by another one, the one that reaches most of its subsets, where
    /// that reaches all of them.
    /// </summary>
    private static bool PickVolume(ShaderCandidates p_In, ShaderChoices p_Choices, InstanceRef p_Shader, ShaderParameters p_Parameters,
        SubsetsDrawn p_Subsets)
    {
        if (p_In.Volumes.ChooseDrawing(p_Parameters, p_Subsets.Score) is not { } s_OfVolume)
            return false;

        var s_Reached = p_Subsets.Reached(s_OfVolume.Shader);
        p_Choices.Volumes.Add((p_Shader, s_OfVolume, s_Reached, p_Subsets.Count));
        if (s_Reached != p_Subsets.Count)
            return false;

        p_Choices.Picks[p_Shader] = s_OfVolume;
        p_Choices.Alike[p_Shader] = s_OfVolume.Shader;
        return true;
    }

    /// <summary>
    /// The alike stand-in that reaches most subsets; where none reaches every one (no solution for a composite
    /// mesh's skinning, say), any shader of the kind that reaches more, the most alike of those.
    /// </summary>
    private static ShaderStandIn? MostReaching(ShaderCandidates p_In, InstanceRef p_Shader, ShaderParameters p_Parameters,
        SubsetsDrawn p_Subsets, ShaderStandIns p_From)
    {
        var s_Chosen = p_From.Choose(p_Parameters, p_Subsets.Score);
        var s_ChosenReached = s_Chosen == null ? 0 : p_Subsets.Reached(s_Chosen.Shader);
        if (s_Chosen != null && s_ChosenReached == p_Subsets.Count)
            return s_Chosen;

        var s_OfKind = p_In.OfKind(p_Shader).ChooseDrawing(p_Parameters, p_Subsets.Score);
        var s_Reaching = s_OfKind != null && p_Subsets.Reached(s_OfKind.Shader) == p_Subsets.Count
            ? s_OfKind
            : p_In.AnyMesh.ChooseDrawing(p_Parameters, p_Subsets.Score);

        return s_Reaching != null && p_Subsets.Reached(s_Reaching.Shader) > s_ChosenReached ? s_Reaching : s_Chosen;
    }

    /// <summary>
    /// Subsets whose declaration their shader has no solution for are repacked to the layout of a declaration it
    /// has: the same elements in another stride, or the closest.
    /// </summary>
    private static void FitBase(ShaderCandidates p_In, ILookup<InstanceRef, ConvertedSubset> p_Subsets, ShaderChoices p_Choices)
    {
        foreach (var s_Group in p_Subsets)
        {
            var s_Shader = p_Choices.Picks.TryGetValue(s_Group.Key, out var s_Pick) ? s_Pick.Shader
                : p_In.IsTargetOwn(s_Group.Key) ? s_Group.Key : null;
            if (s_Shader == null)
                continue;

            var s_Alike = p_Choices.Alike.GetValueOrDefault(s_Group.Key, s_Shader);
            foreach (var s_Subset in s_Group)
                FitSubset(p_In, p_Choices, s_Subset, s_Shader, s_Alike);
        }
    }

    private static void FitSubset(ShaderCandidates p_In, ShaderChoices p_Choices, ConvertedSubset p_Subset, InstanceRef p_Shader, InstanceRef p_Alike)
    {
        var s_Declarations = p_In.Declarations;
        ++p_Choices.All;
        if (s_Declarations.Draws(p_Alike, p_Subset))
            ++p_Choices.AsAlike;

        if (s_Declarations.Draws(p_Shader, p_Subset))
        {
            ++p_Choices.AsPicked;
            ++p_Choices.Drawn;
            return;
        }

        if (!p_Subset.Repackable || (s_Declarations.Fits(p_Shader, p_Subset) ?? s_Declarations.Closest(p_Shader, p_Subset)) is not { } s_Layout)
        {
            p_Choices.Unfitted.Add((p_Subset, p_Shader));
            return;
        }

        p_Choices.SetLayout(p_Subset, s_Layout);
        ++p_Choices.Repacked;
        if (p_Subset.Instancing != null || s_Declarations.Draws(p_Shader, p_In.Codec.DeclarationHash(p_Subset.In(s_Layout)), p_Subset.Skinning))
            ++p_Choices.Drawn;
    }

    /// <summary>
    /// Counts the material variations' subsets as written that their shader draws, after a shader whose stand-in
    /// does not draw all of its subsets stands in by the one that draws most, where one draws more.
    /// </summary>
    /// <returns>The subsets as written that the shader they are drawn with has no solution for, with that shader.</returns>
    private static List<(ConvertedSubset Subset, InstanceRef Shader)> CheckVariations(ShaderCandidates p_In, ILookup<InstanceRef, ConvertedSubset> p_Written,
        ShaderChoices p_Choices)
    {
        var s_Declarations = p_In.Declarations;
        var s_Skipped = new List<(ConvertedSubset Subset, InstanceRef Shader)>();
        foreach (var s_Group in p_Written)
        {
            var s_Shader = s_Group.Key;
            if (p_In.Carried.Contains(s_Shader))
                continue;

            if (!p_In.IsTargetOwn(s_Shader) && p_In.Used.TryGetValue(s_Shader, out var s_Bound))
                Repick(p_In, p_Choices, s_Shader, s_Bound.Parameters, new SubsetsDrawn(s_Declarations, s_Group));

            var s_DrawnWith = DrawnWith(p_Choices, s_Shader);
            foreach (var s_Subset in s_Group.Where(p_S => p_S.Variation))
            {
                ++p_Choices.VariationAll;
                if (s_Declarations.Draws(s_DrawnWith, s_Subset))
                    ++p_Choices.VariationDrawn;
            }

            foreach (var s_Subset in s_Group.Where(p_S => !s_Declarations.Draws(s_DrawnWith, p_S)))
                s_Skipped.Add((s_Subset, s_DrawnWith));
        }

        return s_Skipped;
    }

    private static void Repick(ShaderCandidates p_In, ShaderChoices p_Choices, InstanceRef p_Shader, ShaderParameters p_Parameters,
        SubsetsDrawn p_Subsets)
    {
        var s_Current = p_Choices.Picks.TryGetValue(p_Shader, out var s_Was) ? p_Subsets.AsTheyAre(s_Was.Shader) : -1;
        if (s_Current >= p_Subsets.Count)
            return;

        var s_From = Pool(p_In, p_Shader, p_Parameters);
        var s_Best = s_From.Choose(p_Parameters, p_S => p_Subsets.AsTheyAre(p_S));
        var s_BestDrawn = s_Best == null ? 0 : p_Subsets.AsTheyAre(s_Best.Shader);
        if ((s_Best == null || s_BestDrawn < p_Subsets.Count) &&
            p_In.AnyMesh.ChooseDrawing(p_Parameters, p_S => p_Subsets.AsTheyAre(p_S)) is { } s_Any && p_Subsets.AsTheyAre(s_Any.Shader) > s_BestDrawn)
            s_Best = s_Any;

        if (s_Best == null || p_Subsets.AsTheyAre(s_Best.Shader) <= s_Current)
            return;

        s_Best = Translatable(p_In, p_Choices, p_Shader, p_Parameters, s_Best, p_S => p_Subsets.AsTheyAre(p_S), p_Subsets.AsTheyAre);
        if (s_Was != null)
            p_Choices.Repicks.Add((p_Shader, s_Was.Shader, s_Current, s_Best.Shader, p_Subsets.AsTheyAre(s_Best.Shader), p_Subsets.Count));

        p_Choices.Picks[p_Shader] = s_Best;
        p_Choices.Alike[p_Shader] = s_From.Choose(p_Parameters)?.Shader ?? s_Best.Shader;
        ++p_Choices.Repicked;
    }

    /// <summary>
    /// A subset is fitted to its own material's shader, which may draw a layout its variations' shaders do not:
    /// where all of them draw another one of its elements, it is written in that.
    /// </summary>
    private static void ShareLayouts(ShaderCandidates p_In, ILookup<InstanceRef, ConvertedSubset> p_Written,
        List<(ConvertedSubset Subset, InstanceRef Shader)> p_Skipped, ShaderChoices p_Choices)
    {
        var s_Drawings = p_Written.SelectMany(p_G => p_G).ToLookup(p_S => (p_S.Mesh, p_S.Lod, p_S.Index));
        foreach (var s_Group in p_Skipped.GroupBy(p_S => (p_S.Subset.Mesh, p_S.Subset.Lod, p_S.Subset.Index)))
        {
            var s_Own = p_In.Subsets.FirstOrDefault(p_S => !p_S.Variation && (p_S.Mesh, p_S.Lod, p_S.Index) == s_Group.Key);
            var s_Users = s_Drawings[s_Group.Key].Select(p_S => p_S.Shader).Distinct().ToList();
            if (s_Own is { Repackable: true, Instancing: null } && !s_Users.Any(p_In.Carried.Contains) &&
                VertexLayout.OneStream(s_Group.First().Subset.Subset) is { } s_Current &&
                p_In.Declarations.Shared(s_Users.Select(p_S => DrawnWith(p_Choices, p_S)), s_Own, s_Current) is { } s_Layout)
            {
                p_Choices.SetLayout(s_Own, s_Layout);
                p_Choices.VariationDrawn += s_Group.Count(p_S => p_S.Subset.Variation);
                p_Choices.Refitted.Add((s_Own, s_Users.Count));
                continue;
            }

            p_Choices.Undrawn.AddRange(s_Group);
        }
    }

    /// <summary>
    /// Stand-ins are chosen for each shader's own subsets, so those a subset and its variations are drawn with may have
    /// no layout in common, and the variation would not be drawn: a tree's crown without its trunk. One of the
    /// shaders then stands in by another that draws more of all it is used for, each subset in a layout every shader
    /// drawing it has. What a shader carried over draws stays in the layout it was fitted to before. What is still not drawn is
    /// written without the elements the shaders do not share: better a plainer wall than none.
    /// </summary>
    /// <returns>Whether any stand-in was chosen again.</returns>
    private static bool RepickForVariations(ShaderCandidates p_In, ShaderChoices p_Choices)
    {
        var s_All = p_In.Subsets.GroupBy(p_S => (p_S.Mesh, p_S.Lod, p_S.Index)).Select(p_G => p_G.ToList()).ToList();
        bool IsDrawn(IReadOnlyList<ConvertedSubset> p_Drawings) => Together(p_In, p_Choices, p_Drawings, null, null, false) is (true, null);
        var s_Undrawn = s_All.Where(p_D => p_D.Exists(p_S => p_S.Variation) && !IsDrawn(p_D)).ToList();
        if (s_Undrawn.Count == 0)
            return false;

        var s_ByShader = s_All.SelectMany(p_D => p_D.Select(p_S => p_S.Shader).Distinct().Select(p_S => (Shader: p_S, Drawings: p_D))).ToLookup(p_D => p_D.Shader, p_D => p_D.Drawings);
        var s_Changed = RepickForVariations(p_In, p_Choices, s_Undrawn, s_ByShader, false);
        foreach (var s_Drawings in s_Undrawn)
        {
            if (Together(p_In, p_Choices, s_Drawings, null, null, true).Layout is { } s_Layout)
            {
                p_Choices.SetLayout(s_Drawings[0], s_Layout);
                s_Changed = true;
            }
        }

        return RepickForVariations(p_In, p_Choices, s_Undrawn, s_ByShader, true) || s_Changed;
    }

    /// <param name="p_Any">Whether a layout may leave out elements of the subset the shaders do not share.</param>
    private static bool RepickForVariations(ShaderCandidates p_In, ShaderChoices p_Choices, IReadOnlyList<IReadOnlyList<ConvertedSubset>> p_Undrawn,
        ILookup<InstanceRef, List<ConvertedSubset>> p_ByShader, bool p_Any)
    {
        var s_Repicked = false;
        var s_Tried = new HashSet<InstanceRef>();
        foreach (var s_Drawings in p_Undrawn)
        foreach (var s_Shader in s_Drawings.OrderByDescending(p_S => p_S.Variation).Select(p_S => p_S.Shader).Distinct())
        {
            if (Together(p_In, p_Choices, s_Drawings, null, null, p_Any).Drawn)
                break;

            if (p_In.Carried.Contains(s_Shader) || p_In.IsTargetOwn(s_Shader) || !p_In.Used.TryGetValue(s_Shader, out var s_Bound) || !s_Tried.Add(s_Shader))
                continue;

            // Most are alike in all that decides it, as in SubsetsDrawn.
            var s_Kinds = p_ByShader[s_Shader].GroupBy(p_D => (Own(p_D) is { } s_Own ? (s_Own.Shader == s_Shader, s_Own.Repackable) : (false, false), p_D[0].Declaration, p_D[0].Skinning,
                    p_D[0].Instancing, VertexLayout.OneStream(p_D[0].Subset), p_Choices.LayoutOf(p_In, p_D[0]),
                    string.Join(",", p_D.Select(p_S => p_S.Shader).Where(p_S => p_S != s_Shader).Distinct().Select(p_S => $"{p_In.Carried.Contains(p_S)} {DrawnWith(p_Choices, p_S)}").Order(StringComparer.Ordinal))))
                .Select(p_G => (Drawings: p_G.First(), Count: p_G.Count())).ToList();
            var s_Scores = new Dictionary<InstanceRef, int>();
            int Score(InstanceRef p_StandIn)
            {
                if (!s_Scores.TryGetValue(p_StandIn, out var s_Score))
                    s_Scores[p_StandIn] = s_Score = s_Kinds.Where(p_K => Together(p_In, p_Choices, p_K.Drawings, s_Shader, p_StandIn, p_Any).Drawn).Sum(p_K => p_K.Count);
                return s_Score;
            }

            var s_Was = DrawnWith(p_Choices, s_Shader);
            if (p_In.AnyMesh.ChooseDrawing(s_Bound.Parameters, p_S => Score(p_S)) is not { } s_Best || Score(s_Best.Shader) <= Score(s_Was))
                continue;

            s_Best = Translatable(p_In, p_Choices, s_Shader, s_Bound.Parameters, s_Best, p_S => Score(p_S), Score);
            p_Choices.Repicks.Add((s_Shader, s_Was, Score(s_Was), s_Best.Shader, Score(s_Best.Shader), s_Kinds.Sum(p_K => p_K.Count)));
            ++p_Choices.Repicked;
            p_Choices.Picks[s_Shader] = s_Best;
            p_Choices.Alike[s_Shader] = Pool(p_In, s_Shader, s_Bound.Parameters).Choose(s_Bound.Parameters)?.Shader ?? s_Best.Shader;
            foreach (var s_Drawn in p_ByShader[s_Shader])
            {
                if (Together(p_In, p_Choices, s_Drawn, null, null, p_Any).Layout is { } s_Layout)
                    p_Choices.SetLayout(s_Drawn[0], s_Layout);
            }

            s_Repicked = true;
        }

        return s_Repicked;
    }

    /// <summary>What draws a subset as its own material has it; none for a mesh an earlier bundle wrote.</summary>
    private static ConvertedSubset? Own(IEnumerable<ConvertedSubset> p_Drawings) => p_Drawings.FirstOrDefault(p_S => !p_S.Variation);

    /// <summary>
    /// Whether every shader drawing a subset has a solution for one layout of it, and that layout where it is not the
    /// one the subset is in. With <paramref name="p_StandIn"/> as the stand-in of <paramref name="p_Shader"/>;
    /// <paramref name="p_Any"/> as for <see cref="SolutionLayouts.Shared"/>, where no layout has all elements.
    /// </summary>
    private static (bool Drawn, VertexLayout? Layout) Together(ShaderCandidates p_In, ShaderChoices p_Choices, IReadOnlyList<ConvertedSubset> p_Drawings,
        InstanceRef? p_Shader, InstanceRef? p_StandIn, bool p_Any)
    {
        var s_First = p_Drawings[0];
        var s_Carried = p_Drawings.Any(p_S => p_In.Carried.Contains(p_S.Shader));
        var s_With = p_Drawings.Select(p_S => p_S.Shader).Where(p_S => !p_In.Carried.Contains(p_S)).Distinct()
            .Select(p_S => p_S == p_Shader ? p_StandIn! : DrawnWith(p_Choices, p_S)).Distinct().ToList();
        bool Draws(VertexLayout? p_Layout)
        {
            var s_Subset = p_Layout == null ? s_First.Subset : s_First.In(p_Layout);
            var s_Written = s_First with { Subset = s_Subset, Declaration = p_Layout == null ? s_First.Declaration : p_In.Codec.DeclarationHash(s_Subset) };
            return s_With.All(p_S => p_In.Declarations.Draws(p_S, s_Written));
        }

        var s_Original = VertexLayout.OneStream(s_First.Subset);
        var s_Current = p_Choices.LayoutOf(p_In, s_First);
        // The layout a shader carried over draws it in.
        var s_Fitted = p_In.EarlierLayouts.GetValueOrDefault(s_First.Mesh)?.GetValueOrDefault((s_First.Lod, s_First.Index)) ?? s_Original;
        if ((!s_Carried || s_Current == null || s_Current.Equals(s_Fitted)) && Draws(s_Current))
            return (true, null);

        if (Own(p_Drawings) is not { Repackable: true, Instancing: null } s_Own || s_Original == null)
            return (false, null);

        if (s_Carried)
            return Draws(s_Fitted) ? (true, s_Fitted) : (false, null);

        var s_Layout = s_With.Count == 1 ? p_In.Declarations.Fits(s_With[0], s_Own) ?? p_In.Declarations.Closest(s_With[0], s_Own)
            : p_In.Declarations.Shared(s_With, s_Own, s_Current ?? s_Original) ?? (p_Any ? p_In.Declarations.Shared(s_With, s_Own, s_Original, true) : null);
        return (s_Layout != null, s_Layout);
    }

    private static InstanceRef DrawnWith(ShaderChoices p_Choices, InstanceRef p_Shader) =>
        p_Choices.Picks.TryGetValue(p_Shader, out var s_Pick) ? s_Pick.Shader : p_Shader;

    private static ShaderStandIns Pool(ShaderCandidates p_In, InstanceRef p_Shader, ShaderParameters p_Parameters) =>
        p_In.OfKind(p_Shader).Choose(p_Parameters) != null ? p_In.OfKind(p_Shader) : p_In.AnyMesh;

    // A stand-in the shader does not translate onto would draw as it is, a weapon's shader on a flight of
    // stairs: the next best that draws as many of the subsets and takes the translation, where there is one.
    private static ShaderStandIn Translatable(ShaderCandidates p_In, ShaderChoices p_Choices, InstanceRef p_Shader, ShaderParameters p_Parameters,
        ShaderStandIn p_Pick, Func<InstanceRef, long> p_Score, Func<InstanceRef, int> p_Drawn)
    {
        if (p_In.Translates is not { } s_Translates || s_Translates(p_Shader, p_Pick.Shader))
            return p_Pick;

        var s_Tried = new HashSet<InstanceRef> { p_Pick.Shader };
        while (s_Tried.Count <= c_TranslatableTries &&
               p_In.AnyMesh.ChooseDrawing(p_Parameters, p_S => s_Tried.Contains(p_S) ? -1 : p_Score(p_S)) is { } s_Other &&
               s_Tried.Add(s_Other.Shader) && p_Drawn(s_Other.Shader) >= p_Drawn(p_Pick.Shader))
        {
            if (!s_Translates(p_Shader, s_Other.Shader))
                continue;

            p_Choices.Translatable.Add((p_Shader, s_Other, p_Pick));
            return s_Other;
        }

        return p_Pick;
    }
}
