using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace LightBaker;

/// <summary>Four boxes and what is in them. The same is in walk.glsl.</summary>
[InlineArray(TreeBuilder.Width * 7)]
public struct TreeNode
{
    private float m_First;
}

/// <summary>Builds trees with Embree, for the shaders that walk through them.</summary>
public sealed unsafe class TreeBuilder : IDisposable
{
    public const int Width = 4;
    private const int c_MostInLeaf = 8;
    private const uint c_Leaf = 1u << 31;
    private const uint c_None = uint.MaxValue;

    /// <summary>A node or a leaf in the memory of Embree. Embree makes several of them at the same time.</summary>
    private struct Built
    {
        public TreeNode Boxes;
        public fixed long Children[Width];
        /// <summary>For a node how many children it has, for a leaf how many boxes.</summary>
        public int Count;
        public bool IsLeaf;
        public fixed uint Numbers[c_MostInLeaf];
    }

    private readonly nint m_Device = Embree.rtcNewDevice("threads=1");
    private readonly nint m_Bvh;

    /// <summary>The nodes of all trees.</summary>
    public List<TreeNode> Nodes { get; } = [];

    public TreeBuilder() => m_Bvh = Embree.rtcNewBVH(m_Device);

    /// <param name="p_FirstLeaf">Where the boxes start among those of all trees.</param>
    /// <param name="p_MostInLeaf">At most 8.</param>
    /// <returns>The root for walk.glsl, the order of the boxes in the leaves, and the most nodes on the way to one.</returns>
    public (uint Root, List<uint> Order, int Depth) Build((Vector3 Low, Vector3 High)[] p_Boxes, int p_FirstLeaf, int p_MostInLeaf)
    {
        var s_Order = new List<uint>(p_Boxes.Length);
        if (p_Boxes.Length == 0)
        {
            var s_Empty = NewNode(0);
            return (Add(&s_Empty, 0, s_Order, out var s_EmptyDepth), s_Order, s_EmptyDepth);
        }

        var s_Primitives = (Embree.BuildPrimitive*)NativeMemory.AlignedAlloc((nuint)p_Boxes.Length * (nuint)sizeof(Embree.BuildPrimitive), 32);
        for (var i = 0; i < p_Boxes.Length; ++i)
            s_Primitives[i] = new Embree.BuildPrimitive { Low = p_Boxes[i].Low, High = p_Boxes[i].High, Number = (uint)i };

        var s_Arguments = new Embree.BuildArguments
        {
            Size = (nuint)sizeof(Embree.BuildArguments),
            Quality = Embree.BuildQualityMedium,
            MostChildren = Width,
            MostDepth = 32,
            BlockSize = 1,
            FewestInLeaf = 1,
            MostInLeaf = (uint)p_MostInLeaf,
            NodeCost = 1.0f,
            LeafCost = 1.0f,
            Bvh = m_Bvh,
            Primitives = s_Primitives,
            Count = (nuint)p_Boxes.Length,
            Capacity = (nuint)p_Boxes.Length,
            CreateNode = &CreateNode,
            SetChildren = &SetChildren,
            SetBounds = &SetBounds,
            CreateLeaf = &CreateLeaf,
        };
        var s_Built = (Built*)Embree.rtcBuildBVH(&s_Arguments);
        NativeMemory.AlignedFree(s_Primitives);

        if (s_Built == null)
            throw new InvalidOperationException($"Embree error {Embree.rtcGetDeviceError(m_Device)}");

        return (Add(s_Built, (uint)p_FirstLeaf, s_Order, out var s_Depth), s_Order, s_Depth);
    }

    public void Dispose()
    {
        Embree.rtcReleaseBVH(m_Bvh);
        Embree.rtcReleaseDevice(m_Device);
    }

    private static Built NewNode(int p_Count)
    {
        // No ray meets a box that is a point far away.
        var s_Node = new Built { Count = p_Count };
        ((Span<float>)s_Node.Boxes).Fill(1e30f);
        return s_Node;
    }

    /// <summary>Copies a node and all below it, always in the same order.</summary>
    private uint Add(Built* p_Built, uint p_FirstLeaf, List<uint> p_Order, out int p_Depth)
    {
        p_Depth = 0;
        if (p_Built->IsLeaf)
        {
            var s_First = p_FirstLeaf + (uint)p_Order.Count;
            var s_Numbers = new Span<uint>(p_Built->Numbers, p_Built->Count);
            s_Numbers.Sort();
            p_Order.AddRange(s_Numbers);
            return c_Leaf | (uint)(p_Built->Count - 1) << 28 | s_First;
        }

        var s_Number = Nodes.Count;
        Nodes.Add(p_Built->Boxes);

        Span<uint> s_Children = stackalloc uint[Width];
        s_Children.Fill(c_None);
        for (var i = 0; i < p_Built->Count; ++i)
        {
            s_Children[i] = Add((Built*)p_Built->Children[i], p_FirstLeaf, p_Order, out var s_Depth);
            p_Depth = Math.Max(p_Depth, s_Depth);
        }

        Span<float> s_Node = CollectionsMarshal.AsSpan(Nodes)[s_Number];
        MemoryMarshal.Cast<uint, float>(s_Children).CopyTo(s_Node[(Width * 6)..]);
        ++p_Depth;
        return (uint)s_Number;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static nint CreateNode(nint p_Allocator, uint p_Count, nint p_User)
    {
        var s_Node = (Built*)Embree.rtcThreadLocalAlloc(p_Allocator, (nuint)sizeof(Built), 16);
        *s_Node = NewNode((int)p_Count);
        return (nint)s_Node;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void SetChildren(nint p_Node, nint* p_Children, uint p_Count, nint p_User)
    {
        for (var i = 0; i < p_Count; ++i)
            ((Built*)p_Node)->Children[i] = p_Children[i];
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void SetBounds(nint p_Node, Vector4** p_Bounds, uint p_Count, nint p_User)
    {
        Span<float> s_Boxes = ((Built*)p_Node)->Boxes;
        for (var i = 0; i < p_Count; ++i)
        {
            for (var s_Axis = 0; s_Axis < 3; ++s_Axis)
            {
                s_Boxes[s_Axis * Width + i] = p_Bounds[i][0][s_Axis];
                s_Boxes[(s_Axis + 3) * Width + i] = p_Bounds[i][1][s_Axis];
            }
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static nint CreateLeaf(nint p_Allocator, Embree.BuildPrimitive* p_Primitives, nuint p_Count, nint p_User)
    {
        var s_Leaf = (Built*)Embree.rtcThreadLocalAlloc(p_Allocator, (nuint)sizeof(Built), 16);
        *s_Leaf = new Built { Count = (int)p_Count, IsLeaf = true };
        for (var i = 0; i < s_Leaf->Count; ++i)
            s_Leaf->Numbers[i] = p_Primitives[i].Number;

        return (nint)s_Leaf;
    }
}
