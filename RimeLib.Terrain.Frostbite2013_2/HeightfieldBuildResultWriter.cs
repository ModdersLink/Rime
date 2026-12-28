using System.Linq;
using RimeLib.Terrain.Frostbite2_0;
using RimeLib.Terrain.Frostbite2_0.Frostbite;
using HfTree = RimeLib.Terrain.Frostbite2013_2.Frostbite.HeightfieldTree;
using HfNode = RimeLib.Terrain.Frostbite2013_2.Frostbite.HeightfieldTreeNode;

namespace RimeLib.Terrain.Frostbite2013_2;

/// <summary>A built heightfield tree in the Frostbite 2013.2 node format: pruned min/max stacks and density maps.</summary>
public static class HeightfieldBuildResultWriter
{
    /// <summary>
    /// Writes the header fields the pipeline derives and the node tree into <paramref name="p_Target"/>. Fields the
    /// pipeline takes straight from the TerrainData (atlas sample counts, physics settings, the PS3 RSX settings) are left
    /// as the target has them.
    /// </summary>
    public static void WriteTo(this HeightfieldBuildResult p_Result, HfTree p_Target)
    {
        p_Target.NodeSamplesPerSide = p_Result.NodeSamplesPerSide;
        p_Target.NodeBorderWidth = p_Result.NodeBorderWidth;
        p_Target.ResourceBlurrinessFactorExponent = p_Result.Blurriness;
        p_Target.ResourceBlurrinessFactor = 1u << p_Result.Blurriness;
        p_Target.WorldSizeY = p_Result.WorldSizeY;
        p_Target.WorldScaleY = p_Result.WorldSizeY / 65535.0f;
        p_Target.MinMaxStackDepth = p_Result.MinMaxStackDepth;
        p_Target.OccluderGridStackDepth = p_Result.OccluderGridStackDepth;
        p_Target.DensityMapNodeSamplesPerSide = p_Result.DensityMapNodeSamplesPerSide;
        p_Target.DensityMapBorderWidth = p_Result.DensityMapBorderWidth;
        p_Target.DensityMapNodeSamplesPerSidePot = p_Result.DensityMapNodeSamplesPerSidePot;
        p_Target.DensityMapResolutionRatio = p_Result.DensityMapResolutionRatio;
        p_Target.NodeCount = p_Result.NodeCount;
        p_Target.PersistentNodeCount = p_Result.PersistentNodeCount;
        p_Target.PersistentDedicatedServerNodeCount = p_Result.PersistentDedicatedServerNodeCount;
        p_Target.SkippedNodeCount = p_Result.SkippedNodeCount;
        p_Target.LevelMax = p_Result.LevelMax;
        p_Target.ComputeStackSizes();

        uint s_FirstFree = 1;
        p_Target.RootNode = ToNode(p_Result.Root, ref s_FirstFree);
    }

    private static HfNode ToNode(HeightfieldBuiltNode p_Node, ref uint p_FirstFree)
    {
        var s_Node = new HfNode
        {
            ID = new QuadtreeNodeId(p_Node.ID),
            Disabled = p_Node.Disabled,
            HasBeenPruned = p_Node.Skipped,
            HasData = p_Node.HasData,
            PartialNonPhysics = p_Node.ContainsHoles,
            HasPersistent = p_Node.Persistent,
        };
        s_Node.BoundingBox.min.x = p_Node.BoundingBoxMin[0];
        s_Node.BoundingBox.min.y = p_Node.BoundingBoxMin[1];
        s_Node.BoundingBox.min.z = p_Node.BoundingBoxMin[2];
        s_Node.BoundingBox.max.x = p_Node.BoundingBoxMax[0];
        s_Node.BoundingBox.max.y = p_Node.BoundingBoxMax[1];
        s_Node.BoundingBox.max.z = p_Node.BoundingBoxMax[2];

        // the flags the reader derives (HeightfieldTree.LoadNodes)
        if (s_Node.Disabled)
        {
            s_Node.Flags |= (ushort)RasterTreeNodeFlags.Disabled;
            return s_Node;
        }
        if (s_Node.HasData)
            s_Node.Flags |= (ushort)RasterTreeNodeFlags.CanBeStreamedIn;
        else if (s_Node.HasBeenPruned)
            s_Node.Flags |= (ushort)RasterTreeNodeFlags.Pruned;

        if (s_Node.HasBeenPruned)
            s_Node.PrunedMinMaxData = TerrainHeightfieldBuilder.ToBytes(p_Node.MinMaxStack);

        if (s_Node.HasData && s_Node.HasPersistent)
        {
            s_Node.EmbeddedData = TerrainHeightfieldBuilder.ToBytes(p_Node.Samples!);
            s_Node.MinMaxData = TerrainHeightfieldBuilder.ToBytes(p_Node.MinMaxStack);
            s_Node.OccluderGridData = TerrainHeightfieldBuilder.ToBytes(p_Node.OccluderGrids.SelectMany(p_G => p_G).ToArray());
            s_Node.DensityMapData = (byte[])p_Node.DensityMap.Clone();
        }

        if (p_Node.Children.Length > 0)
        {
            s_Node.FirstChildIndex = (ushort)p_FirstFree;
            p_FirstFree += 4;
            var s_Children = new RasterTreeNode[4];
            for (var i = 0; i < 4; ++i)
                s_Children[i] = ToNode(p_Node.Children[i], ref p_FirstFree);
            s_Node.Children = s_Children;
        }

        return s_Node;
    }
}
