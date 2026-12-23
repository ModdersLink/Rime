using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace RimeLib.Terrain.Resources;

/// <summary>
/// Paint strokes written into the masks of a terrain, by the rule of vu-ng's TerrainMaskPainter and LayerPaint, which
/// show the strokes in the editor. A build and the editor must give the same ground, so change both together. The
/// functions have the same names there.
/// </summary>
public sealed class TerrainMaskPainter
{
    private const int c_BorderWidth = 1;
    private const int c_BaseLayer = 0;
    private const int c_Full = 255 * 128;

    private static readonly int c_CoverageGridStackSize = (TerrainLayerMask.CoverageBit(TerrainLayerMask.CoverageGridLevels, 0, 0) + 7) / 8;

    /// <summary>A mask value of 0 to 255 becomes clamp(value + Add, Low, High). All are in 1 / 128 of the unit of the mask.</summary>
    private readonly record struct Sample(int Add, int Low, int High)
    {
        public static readonly Sample Unpainted = new(0, 0, c_Full);

        public byte Apply(byte p_Value) => (byte)((System.Math.Clamp(p_Value * 128 + Add, Low, High) + 64) / 128);

        public Sample Then(int p_Change) => new(
            System.Math.Clamp(Add + p_Change, -c_Full, c_Full),
            System.Math.Clamp(Low + p_Change, 0, c_Full),
            System.Math.Clamp(High + p_Change, 0, c_Full));
    }

    /// <summary>A square of samples of one layer. The cells of a level are half as large as those of the level above it.</summary>
    private readonly record struct CellId(int Layer, int Level, int X, int Y)
    {
        public CellId Parent => new(Layer, Level - 1, X >> 1, Y >> 1);
    }

    private readonly record struct CellCoverage(float MinX, float MinZ, float Size)
    {
        public bool IsIn(TerrainLayerMask p_Mask) =>
            p_Mask.MinX <= MinX + Size / 2 && MinX + Size / 2 < p_Mask.MaxX && p_Mask.MinZ <= MinZ + Size / 2 && MinZ + Size / 2 < p_Mask.MaxZ;
    }

    private readonly TerrainMaskLayers m_Masks;
    private readonly int[] m_Combinations;
    private readonly int m_SamplesPerSide;
    private readonly int m_SubtileLevelDepth;
    private readonly int m_FinestLevel;
    private readonly int[] m_Layers;
    private readonly Dictionary<CellId, Sample[]> m_Cells = [];
    private readonly Dictionary<TerrainNodeId, TerrainMaskNode> m_Nodes;

    /// <summary>The masks of the nodes before the paint.</summary>
    private readonly Dictionary<TerrainMaskNode, List<TerrainLayerMask>> m_LevelMasks = [];

    private readonly Dictionary<int, double> m_HiddenArea = [];

    private TerrainMaskPainter(TerrainMaskLayers p_Masks, IReadOnlyDictionary<int, List<TerrainDab>> p_Paint, IEnumerable<IReadOnlyList<int>> p_Combinations, double p_Spacing)
    {
        m_Masks = p_Masks;
        m_Combinations = p_Combinations.Select(p_C => p_C.Aggregate(0, (p_Bits, p_Layer) => p_Bits | 1 << p_Layer)).ToArray();
        m_SamplesPerSide = p_Masks.TileSamplesPerSide - 2 * c_BorderWidth;
        m_SubtileLevelDepth = BitOperations.Log2((uint)p_Masks.TilesPerNodeSide);
        m_Layers = p_Paint.Keys.Order().ToArray();
        m_Nodes = p_Masks.Nodes.ToDictionary(p_N => new TerrainNodeId(p_N.Level, p_N.IndexX, p_N.IndexY));

        var s_Level = p_Masks.Nodes.Max(p_N => p_N.Level);
        if (s_Level == 0)
        {
            for (var s_Spacing = CellSize(m_SubtileLevelDepth) / m_SamplesPerSide; s_Spacing > p_Spacing; s_Spacing /= 2)
                ++s_Level;
        }

        m_FinestLevel = s_Level + m_SubtileLevelDepth;

        foreach (var (s_Layer, s_Dabs) in p_Paint)
        {
            foreach (var s_Dab in s_Dabs.Where(p_D => p_D.IsUsable))
                Apply(s_Layer, s_Dab);
        }

        IEnumerable<CellId> s_Cells = m_Cells.Keys.ToList();
        for (var i = m_FinestLevel; i > 0; --i)
        {
            s_Cells = s_Cells.Select(p_C => p_C.Parent).Distinct().ToList();
            foreach (var s_Cell in s_Cells)
                UpdateParent(s_Cell);
        }
    }

    /// <summary>Paints the dabs of each layer, in order, on the masks.</summary>
    /// <param name="p_Combinations">The layers that can be drawn together, in the order of the VisualTerrain.</param>
    /// <param name="p_Spacing">Metres between two samples of the paint on a terrain whose masks have only one node.</param>
    /// <returns>
    /// The square metres of each layer that stay hidden, because the terrain has no combination of it and the other
    /// layers there.
    /// </returns>
    public static IReadOnlyDictionary<int, double> Paint(TerrainMaskLayers p_Masks, IReadOnlyDictionary<int, List<TerrainDab>> p_Paint, IEnumerable<IReadOnlyList<int>> p_Combinations, double p_Spacing)
    {
        var s_Painter = new TerrainMaskPainter(p_Masks, p_Paint, p_Combinations, p_Spacing);
        s_Painter.PaintNode(p_Masks.Nodes[0], []);
        s_Painter.CountSubtiles();
        return s_Painter.m_HiddenArea;
    }

    private double CellSize(int p_Level) => (double)(m_Masks.Coverage[2] - m_Masks.Coverage[0]) / (1 << p_Level);

    private bool IsPainted(CellId p_Cell) => m_Cells.ContainsKey(p_Cell);

    private bool IsErased(CellId p_Cell) => m_Cells.TryGetValue(p_Cell, out var s_Samples) && s_Samples.Any(p_S => p_S.High < c_Full);

    private void Apply(int p_Layer, TerrainDab p_Dab)
    {
        var s_Size = CellSize(m_FinestLevel);
        var s_Spacing = s_Size / m_SamplesPerSide;

        // The border of a cell shows the samples of its neighbours.
        var s_Reach = p_Dab.Radius + s_Spacing;
        int Index(double p_Distance) => System.Math.Clamp((int)System.Math.Floor(p_Distance / s_Size), -1, 1 << m_FinestLevel);
        var s_X = p_Dab.X - m_Masks.Coverage[0];
        var s_Z = p_Dab.Z - m_Masks.Coverage[1];

        for (var y = System.Math.Max(Index(s_Z - s_Reach), 0); y <= System.Math.Min(Index(s_Z + s_Reach), (1 << m_FinestLevel) - 1); ++y)
        for (var x = System.Math.Max(Index(s_X - s_Reach), 0); x <= System.Math.Min(Index(s_X + s_Reach), (1 << m_FinestLevel) - 1); ++x)
        {
            var s_Cell = new CellId(p_Layer, m_FinestLevel, x, y);
            if (!m_Cells.TryGetValue(s_Cell, out var s_Samples))
            {
                m_Cells[s_Cell] = s_Samples = new Sample[m_SamplesPerSide * m_SamplesPerSide];
                Array.Fill(s_Samples, Sample.Unpainted);
            }

            for (var i = 0; i < s_Samples.Length; ++i)
            {
                var s_Falloff = p_Dab.Falloff(
                    m_Masks.Coverage[0] + x * s_Size + (i % m_SamplesPerSide + 0.5) * s_Spacing,
                    m_Masks.Coverage[1] + y * s_Size + (i / m_SamplesPerSide + 0.5) * s_Spacing);
                if (s_Falloff > 0)
                    s_Samples[i] = s_Samples[i].Then((int)System.Math.Round(s_Falloff * p_Dab.Amount * c_Full, MidpointRounding.AwayFromZero));
            }
        }
    }

    /// <summary>The samples of a cell are the means of the four finer cells below it.</summary>
    private void UpdateParent(CellId p_Parent)
    {
        var s_Samples = new Sample[m_SamplesPerSide * m_SamplesPerSide];
        for (var i = 0; i < s_Samples.Length; ++i)
        {
            var s_X = i % m_SamplesPerSide * 2;
            var s_Y = i / m_SamplesPerSide * 2;
            var s_Id = new CellId(p_Parent.Layer, p_Parent.Level + 1, p_Parent.X * 2 + s_X / m_SamplesPerSide, p_Parent.Y * 2 + s_Y / m_SamplesPerSide);
            if (!m_Cells.TryGetValue(s_Id, out var s_Child))
            {
                s_Samples[i] = Sample.Unpainted;
                continue;
            }

            var s_First = s_Y % m_SamplesPerSide * m_SamplesPerSide + s_X % m_SamplesPerSide;
            Sample[] s_Four = [s_Child[s_First], s_Child[s_First + 1], s_Child[s_First + m_SamplesPerSide], s_Child[s_First + m_SamplesPerSide + 1]];
            s_Samples[i] = new Sample(s_Four.Sum(p_S => p_S.Add) / 4, s_Four.Sum(p_S => p_S.Low) / 4, s_Four.Sum(p_S => p_S.High) / 4);
        }

        m_Cells[p_Parent] = s_Samples;
    }

    private List<TerrainMaskNode> Children(TerrainMaskNode p_Node) =>
        Enumerable.Range(0, 4)
            .Select(i => m_Nodes.GetValueOrDefault(new TerrainNodeId(p_Node.Level + 1, p_Node.IndexX * 2 + (i & 1), p_Node.IndexY * 2 + (i >> 1))))
            .OfType<TerrainMaskNode>()
            .ToList();

    private List<TerrainMaskNode> AddChildren(TerrainMaskNode p_Node)
    {
        var s_Size = (p_Node.MaxX - p_Node.MinX) / 2;
        for (var i = 0; i < 4; ++i)
        {
            var s_MinX = p_Node.MinX + (i & 1) * s_Size;
            var s_MinZ = p_Node.MinZ + (i >> 1) * s_Size;
            var s_Child = new TerrainMaskNode
            {
                Level = p_Node.Level + 1,
                IndexX = p_Node.IndexX * 2 + (i & 1),
                IndexY = p_Node.IndexY * 2 + (i >> 1),
                MinX = s_MinX,
                MinZ = s_MinZ,
                MaxX = s_MinX + s_Size,
                MaxZ = s_MinZ + s_Size,
            };
            m_Masks.Nodes.Add(s_Child);
            m_Nodes[new TerrainNodeId(s_Child.Level, s_Child.IndexX, s_Child.IndexY)] = s_Child;
        }

        return Children(p_Node);
    }

    private void PaintNode(TerrainMaskNode p_Node, List<TerrainMaskNode> p_Ancestors)
    {
        var s_Cells = GetCells(p_Node);
        if (!s_Cells.Any(p_C => m_Layers.Any(p_L => IsPainted((p_C with { Layer = p_L }).Parent))))
            return;

        var s_Children = Children(p_Node);
        if (p_Node.Level + m_SubtileLevelDepth < m_FinestLevel && s_Children.Count == 0 && HasPaint(p_Node))
            s_Children = AddChildren(p_Node);

        m_LevelMasks[p_Node] = [.. p_Node.Layers];
        foreach (var s_Cell in s_Cells)
            PaintCell(s_Cell, p_Ancestors, s_Children.Count == 0, p_Node);

        p_Node.Layers.Sort((p_A, p_B) => (p_A.Layer, p_A.MinZ, p_A.MinX).CompareTo((p_B.Layer, p_B.MinZ, p_B.MinX)));
        p_Node.Pruned = p_Node.Layers.Count == 0 && s_Children.Count > 0;

        foreach (var s_Child in s_Children)
            PaintNode(s_Child, [.. p_Ancestors, p_Node]);
    }

    private void PaintCell(CellId p_Cell, List<TerrainMaskNode> p_Ancestors, bool p_IsLeaf, TerrainMaskNode p_Node)
    {
        var s_Coverage = GetCoverage(p_Cell);
        var s_LevelMasks = p_Node.Layers.Where(s_Coverage.IsIn).ToDictionary(p_L => p_L.Layer);

        var s_PaintedLayers = new List<(int Layer, TerrainLayerMask? LevelMask, byte[] Samples)>();
        foreach (var s_Layer in m_Layers)
        {
            var s_Cell = p_Cell with { Layer = s_Layer };
            var s_IsInNode = s_LevelMasks.TryGetValue(s_Layer, out var s_LevelMask);
            var s_IsPainted = IsPainted(s_Cell);
            if (!s_IsPainted && (s_IsInNode || !IsPainted(s_Cell.Parent)))
                continue;

            s_LevelMask ??= FindLevelLeaf(p_Ancestors, s_Coverage, s_Layer);
            if (s_IsPainted || s_LevelMask is not null)
            {
                s_PaintedLayers.Add((s_Layer, s_LevelMask, GetSamples(s_Cell, s_LevelMask)));
                s_LevelMasks.Remove(s_Layer);
            }
        }

        if (s_PaintedLayers.Count == 0)
            return;

        var s_AncestorMasks = p_Ancestors.SelectMany(p_A => p_A.Layers).Where(p_L => p_L.IsLeaf && s_Coverage.IsIn(p_L)).ToList();
        var s_Layers = s_LevelMasks.Values.Concat(s_AncestorMasks).Aggregate(0, (p_Bits, p_L) => p_Bits | 1 << p_L.Layer);

        // A layer that the ground does not have yet needs a shader that draws it together with the others.
        var s_ShownLayers = new List<(int Layer, byte[] Samples)>();
        foreach (var (s_Layer, s_LevelMask, s_Samples) in s_PaintedLayers.OrderBy(p_L => p_L.LevelMask is null))
        {
            if (!s_Samples.AsSpan().ContainsAnyExcept((byte)0))
                continue;

            var s_Combination = s_Layers | 1 << s_Layer;
            if (s_LevelMask is not null || HasCombination(s_Combination))
            {
                s_Layers = s_Combination;
                s_ShownLayers.Add((s_Layer, s_Samples));
            }
            else if (p_IsLeaf)
            {
                m_HiddenArea[s_Layer] = m_HiddenArea.GetValueOrDefault(s_Layer) + s_Coverage.Size * s_Coverage.Size;
            }
        }

        var s_IsErased = s_PaintedLayers.Any(p_L => p_L.LevelMask is not null && IsErased(p_Cell with { Layer = p_L.Layer }));
        var s_IsUncovered = s_IsErased && HasCombination(s_Layers | 1 << c_BaseLayer);

        // The last layer cannot be erased.
        if (s_Layers == 0 && !s_IsUncovered && s_PaintedLayers[0].LevelMask is not null)
        {
            Array.Fill(s_PaintedLayers[0].Samples, (byte)255);
            s_ShownLayers.Add((s_PaintedLayers[0].Layer, s_PaintedLayers[0].Samples));
        }

        p_Node.Layers.RemoveAll(p_L => s_Coverage.IsIn(p_L) && !s_LevelMasks.ContainsKey(p_L.Layer));
        foreach (var (s_Layer, s_Samples) in s_ShownLayers)
            AddMask(s_Layer, s_Samples, GetCoverageGrid(s_Samples), s_Coverage, p_IsLeaf, p_Node);

        if (s_IsUncovered)
            UncoverLayers(s_Coverage, s_LevelMasks.Values, s_AncestorMasks, p_IsLeaf, p_Node);

        // The engine draws each part of the ground with one combination of layers and reads a mask for every layer of it.
        foreach (var (s_Layer, s_CoverageGrid) in MissingLayers([.. s_AncestorMasks, .. p_Node.Layers.Where(s_Coverage.IsIn)], s_Coverage))
            AddMask(s_Layer, new byte[m_Masks.TileSamplesPerSide * m_Masks.TileSamplesPerSide], s_CoverageGrid, s_Coverage, p_IsLeaf, p_Node);
    }

    /// <param name="p_Samples">Null for a layer that covers the whole cell.</param>
    private static void AddMask(int p_Layer, byte[]? p_Samples, byte[] p_CoverageGrid, CellCoverage p_Coverage, bool p_IsLeaf, TerrainMaskNode p_Node) =>
        p_Node.Layers.Add(new TerrainLayerMask
        {
            Layer = p_Layer,
            MinX = p_Coverage.MinX,
            MinZ = p_Coverage.MinZ,
            MaxX = p_Coverage.MinX + p_Coverage.Size,
            MaxZ = p_Coverage.MinZ + p_Coverage.Size,
            Samples = p_Samples.AsSpan().ContainsAnyExcept((byte)255) ? p_Samples : null,
            IsLeaf = p_IsLeaf,
            CoverageGridStack = p_CoverageGrid,
        });

    /// <summary>The masks of a level leave out what another layer covers, up to the base layer, which is below all others.</summary>
    private void UncoverLayers(CellCoverage p_Coverage, IEnumerable<TerrainLayerMask> p_Unpainted, List<TerrainLayerMask> p_AncestorMasks, bool p_IsLeaf, TerrainMaskNode p_Node)
    {
        foreach (var s_Mask in p_Unpainted)
            s_Mask.CoverageGridStack = s_Mask.Samples is { } s_Samples ? GetCoverageGrid(s_Samples) : GetCoverageGrid((_, _, _) => true);

        if (p_Node.Layers.Any(p_L => p_L.Layer == c_BaseLayer && p_Coverage.IsIn(p_L)))
            return;

        var s_AncestorBase = p_AncestorMasks.Find(p_L => p_L.Layer == c_BaseLayer);
        var s_CoverageGrid = GetCoverageGrid((p_Level, p_PartX, p_PartZ) =>
        {
            var s_PartSize = p_Coverage.Size / (1 << p_Level);
            return s_AncestorBase is null || !IsCovered(s_AncestorBase, p_Coverage.MinX + (p_PartX + 0.5f) * s_PartSize, p_Coverage.MinZ + (p_PartZ + 0.5f) * s_PartSize, s_PartSize);
        });
        AddMask(c_BaseLayer, null, s_CoverageGrid, p_Coverage, p_IsLeaf, p_Node);
    }

    /// <summary>One bit for each part of the cell that has the layer.</summary>
    private byte[] GetCoverageGrid(byte[] p_Samples) => GetCoverageGrid((p_Level, p_PartX, p_PartZ) =>
    {
        var s_PartSize = m_SamplesPerSide >> p_Level;
        return Enumerable.Range(0, s_PartSize + 2 * c_BorderWidth).Any(y => p_Samples
            .AsSpan((p_PartZ * s_PartSize + y) * m_Masks.TileSamplesPerSide + p_PartX * s_PartSize, s_PartSize + 2 * c_BorderWidth)
            .ContainsAnyExcept((byte)0));
    });

    /// <summary>One bit for each part of a cell, in grids of 1, 2, 4 and 8 parts per side.</summary>
    /// <param name="p_HasLayer">Takes the level of the grid and the place of the part in it.</param>
    private static byte[] GetCoverageGrid(Func<int, int, int, bool> p_HasLayer)
    {
        var s_Stack = new byte[c_CoverageGridStackSize];
        for (var s_Level = 0; s_Level < TerrainLayerMask.CoverageGridLevels; ++s_Level)
        {
            for (var s_Part = 0; s_Part < 1 << 2 * s_Level; ++s_Part)
            {
                var (s_PartX, s_PartZ) = (s_Part & (1 << s_Level) - 1, s_Part >> s_Level);
                if (p_HasLayer(s_Level, s_PartX, s_PartZ))
                    SetBit(s_Stack, TerrainLayerMask.CoverageBit(s_Level, s_PartX, s_PartZ));
            }
        }

        return s_Stack;
    }

    private static void SetBit(byte[] p_Stack, int p_Bit) => p_Stack[p_Bit / 8] |= (byte)(1 << p_Bit % 8);

    private static bool IsCovered(TerrainLayerMask p_Mask, float p_X, float p_Z, float p_PartSize)
    {
        var s_Size = p_Mask.MaxX - p_Mask.MinX;
        var s_Level = System.Math.Min(BitOperations.Log2((uint)(s_Size / p_PartSize)), TerrainLayerMask.CoverageGridLevels - 1);
        var s_Side = 1 << s_Level;
        var s_Bit = TerrainLayerMask.CoverageBit(s_Level, (int)((p_X - p_Mask.MinX) / s_Size * s_Side), (int)((p_Z - p_Mask.MinZ) / s_Size * s_Side));
        return (p_Mask.CoverageGridStack[s_Bit / 8] & 1 << s_Bit % 8) != 0;
    }

    private bool HasPaint(TerrainMaskNode p_Node) => GetCells(p_Node).Any(p_C => m_Layers.Any(p_L => IsPainted(p_C with { Layer = p_L })));

    /// <summary>The cells of a node, with layer 0.</summary>
    private List<CellId> GetCells(TerrainMaskNode p_Node)
    {
        var s_Side = m_Masks.TilesPerNodeSide;
        return Enumerable.Range(0, s_Side * s_Side)
            .Select(i => new CellId(0, p_Node.Level + m_SubtileLevelDepth, p_Node.IndexX * s_Side + i % s_Side, p_Node.IndexY * s_Side + i / s_Side))
            .ToList();
    }

    private bool HasCombination(int p_Layers) => m_Combinations.Any(p_C => (p_C & p_Layers) == p_Layers);

    private TerrainLayerMask? FindLevelLeaf(List<TerrainMaskNode> p_Ancestors, CellCoverage p_Coverage, int p_Layer) =>
        p_Ancestors.SelectMany(p_A => m_LevelMasks[p_A]).FirstOrDefault(p_L => p_L.IsLeaf && p_L.Layer == p_Layer && p_Coverage.IsIn(p_L));

    private CellCoverage GetCoverage(CellId p_Cell)
    {
        var s_Size = (float)CellSize(p_Cell.Level);
        return new CellCoverage(m_Masks.Coverage[0] + p_Cell.X * s_Size, m_Masks.Coverage[1] + p_Cell.Y * s_Size, s_Size);
    }

    /// <summary>The samples of a cell with its paint, and a border of its neighbours' samples.</summary>
    private byte[] GetSamples(CellId p_Cell, TerrainLayerMask? p_LevelMask)
    {
        var s_Side = m_Masks.TileSamplesPerSide;
        var s_Samples = new byte[s_Side * s_Side];

        if (p_LevelMask is { Samples: null })
        {
            Array.Fill(s_Samples, (byte)255);
        }
        else if (p_LevelMask is { Samples: { } s_LevelSamples })
        {
            var s_Coverage = GetCoverage(p_Cell);
            var s_LevelSize = p_LevelMask.MaxX - p_LevelMask.MinX;
            float Position(int p_Sample, float p_Offset) =>
                (p_Sample - c_BorderWidth + 0.5f) * s_Coverage.Size / s_LevelSize + p_Offset / s_LevelSize * m_SamplesPerSide + c_BorderWidth - 0.5f;

            for (var y = 0; y < s_Side; ++y)
            {
                var s_Y = Position(y, s_Coverage.MinZ - p_LevelMask.MinZ);
                var s_Y0 = System.Math.Min((int)s_Y, s_Side - 2);
                for (var x = 0; x < s_Side; ++x)
                {
                    var s_X = Position(x, s_Coverage.MinX - p_LevelMask.MinX);
                    var s_X0 = System.Math.Min((int)s_X, s_Side - 2);
                    var s_First = s_Y0 * s_Side + s_X0;
                    var s_Above = float.Lerp(s_LevelSamples[s_First], s_LevelSamples[s_First + 1], s_X - s_X0);
                    var s_Below = float.Lerp(s_LevelSamples[s_First + s_Side], s_LevelSamples[s_First + s_Side + 1], s_X - s_X0);
                    s_Samples[y * s_Side + x] = (byte)MathF.Round(float.Lerp(s_Above, s_Below, s_Y - s_Y0), MidpointRounding.AwayFromZero);
                }
            }
        }

        if (!IsPainted(p_Cell))
            return s_Samples;

        for (var i = 0; i < s_Samples.Length; ++i)
        {
            var s_X = p_Cell.X * m_SamplesPerSide + i % s_Side - c_BorderWidth;
            var s_Y = p_Cell.Y * m_SamplesPerSide + i / s_Side - c_BorderWidth;
            if (s_X >= 0 && s_Y >= 0 && m_Cells.TryGetValue(p_Cell with { X = s_X / m_SamplesPerSide, Y = s_Y / m_SamplesPerSide }, out var s_Paint))
                s_Samples[i] = s_Paint[s_Y % m_SamplesPerSide * m_SamplesPerSide + s_X % m_SamplesPerSide].Apply(s_Samples[i]);
        }

        return s_Samples;
    }

    /// <summary>
    /// The layers that the combinations of a cell's parts have and its masks do not, each with the coverage grids of the
    /// parts that need it. The engine takes its empty subtile for them.
    /// </summary>
    private SortedDictionary<int, byte[]> MissingLayers(List<TerrainLayerMask> p_Masks, CellCoverage p_Coverage)
    {
        var s_Missing = new SortedDictionary<int, byte[]>();

        for (var s_Level = 0; s_Level < TerrainLayerMask.CoverageGridLevels; ++s_Level)
        {
            var s_PartSize = p_Coverage.Size / (1 << s_Level);
            for (var s_Part = 0; s_Part < 1 << 2 * s_Level; ++s_Part)
            {
                var (s_PartX, s_PartZ) = (s_Part & (1 << s_Level) - 1, s_Part >> s_Level);
                var s_X = p_Coverage.MinX + (s_PartX + 0.5f) * s_PartSize;
                var s_Z = p_Coverage.MinZ + (s_PartZ + 0.5f) * s_PartSize;
                var s_Layers = p_Masks.Where(p_M => IsCovered(p_M, s_X, s_Z, s_PartSize)).Aggregate(0, (p_Bits, p_M) => p_Bits | 1 << p_M.Layer);

                for (var s_Bits = m_Combinations.First(p_C => (p_C & s_Layers) == s_Layers) & ~s_Layers; s_Bits != 0; s_Bits &= s_Bits - 1)
                {
                    var s_Layer = BitOperations.TrailingZeroCount(s_Bits);
                    if (!s_Missing.TryGetValue(s_Layer, out var s_Stack))
                        s_Missing[s_Layer] = s_Stack = new byte[c_CoverageGridStackSize];

                    SetBit(s_Stack, TerrainLayerMask.CoverageBit(s_Level, s_PartX, s_PartZ));
                }
            }
        }

        return s_Missing;
    }

    /// <summary>The counts of the subtiles with samples, as the engine's pipeline makes them.</summary>
    private void CountSubtiles()
    {
        foreach (var s_Node in m_Masks.Nodes)
        {
            s_Node.NonTrivialSubtileCount = s_Node.Layers.Count(p_L => p_L.Samples is not null);
            s_Node.NonTrivialPersistentSubtileCountRecursive = 0;
        }

        foreach (var s_Node in m_Masks.Nodes.Where(p_N => p_N.Persistent))
        {
            for (var i = 0; i <= s_Node.Level; ++i)
                m_Nodes[new TerrainNodeId(s_Node.Level - i, s_Node.IndexX >> i, s_Node.IndexY >> i)].NonTrivialPersistentSubtileCountRecursive += s_Node.NonTrivialSubtileCount;
        }

        m_Masks.SubtileCount = (uint)m_Masks.Nodes.Sum(p_N => p_N.Layers.Count);
        m_Masks.PersistentNonTrivialSubtileCount = (uint)m_Masks.Nodes[0].NonTrivialPersistentSubtileCountRecursive;
    }
}
