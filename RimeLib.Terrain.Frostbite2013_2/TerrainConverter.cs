using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Terrain.Resources;

namespace RimeLib.Terrain.Frostbite2013_2;

/// <summary>
/// This engine's terrain as Frostbite 2's. The streaming tree is decoded by <see cref="TerrainCodec"/> and encoded
/// again by the target's writer, with the target's materials. The visual terrain becomes Frostbite 2's terrain
/// resource, which names the streaming tree.
/// </summary>
public class TerrainConverter : ITerrainConverter
{
    private const string c_StreamingTreeSuffix = ".streamingtree_win32";
    private const string c_Frostbite2StreamingTreeSuffix = ".streamingtree";

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public IReadOnlyList<ConvertedTerrainResource> Convert(IResourceObject p_Resource, string p_Name, IEngineMounter p_Mounter, EngineType p_Target,
        Func<uint, uint> p_Materials, TextWriter p_Log)
    {
        if (p_Target != EngineType.Frostbite2_0)
            throw new NotSupportedException($"terrain is converted to Frostbite 2 only, not {p_Target}");

        return p_Resource.GetResourceType() switch
        {
            // Node for node: the writer rebuilds the whole root at full resolution, which a Frostbite 2 client never finishes
            // streaming while it loads the level (the server, which loads every node, is fine).
            ResourceType.TerrainStreamingTree => [TerrainStreamingTreePort.StreamingTree(p_Resource, p_Name, p_Mounter, p_Materials, p_Log)],
            ResourceType.VisualTerrain => [TerrainResource(p_Name)],
            _ => [],
        };
    }

    /// <summary>Frostbite 2's terrain resource: the name of the streaming tree, which carries the terrain's own.</summary>
    private static ConvertedTerrainResource TerrainResource(string p_Name) =>
        new(p_Name, ResourceType.Terrain, Encoding.ASCII.GetBytes(p_Name + c_Frostbite2StreamingTreeSuffix + '\0'));

    private static ConvertedTerrainResource StreamingTree(IResourceObject p_Resource, string p_Name, IEngineMounter p_Mounter, EngineType p_Target,
        Func<uint, uint> p_Materials, TextWriter p_Log)
    {
        var s_Layers = new TerrainCodec().Decode(p_Resource.ReadAll(), p_Id => p_Mounter.ReadChunk(p_Id));
        if (s_Layers.Material is { } s_Material)
        {
            s_Material.Palette = s_Material.Palette.Select(p_Materials).ToList();
            if (s_Material.BackgroundMaterial is { } s_Background)
                s_Material.BackgroundMaterial = p_Materials(s_Background);
        }

        var s_Name = p_Name.EndsWith(c_StreamingTreeSuffix, StringComparison.Ordinal) ? p_Name[..^c_StreamingTreeSuffix.Length] + c_Frostbite2StreamingTreeSuffix : p_Name;
        var (s_Tree, s_Chunks) = EngineInterfaceRegistry.Create<ITerrainWriter>(p_Target).Encode(s_Layers, s_Name);
        p_Log.WriteLine($"TERRAIN {p_Name}: {s_Layers.Height.Width}x{s_Layers.Height.Height} heights every {s_Layers.Height.Spacing} m, " +
            $"{s_Layers.Holes?.Count(p_H => p_H) ?? 0} hole sample(s); {s_Tree.Length} bytes and {s_Chunks.Count} chunk(s) of {s_Chunks.Sum(p_C => p_C.Data.Length)} bytes.");
        return new ConvertedTerrainResource(s_Name, ResourceType.TerrainStreamingTree, s_Tree, s_Chunks.Select(p_C => (p_C.Id, p_C.Data.ToArray())).ToList());
    }
}
