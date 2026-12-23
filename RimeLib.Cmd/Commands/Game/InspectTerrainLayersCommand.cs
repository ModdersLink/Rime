using System;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Terrain.Resources;
using RimeLib.Toolkit.Authoring;
using static RimeLib.Toolkit.Authoring.LevelTerrain;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Reports a terrain's visual layers and physical materials, and whether they can be painted and rebuilt, as <out-dir>/inspection.json. Request: {\"level\":\"<level>\"} or {\"streamingTree\":\"<resource>\"}.")]
    public class InspectTerrainLayersCommand : TerrainCommand
    {
        private const string c_StreamingTreeSuffix = ".streamingtree";

        protected override object Run(GameContext p_Game, TerrainRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            var s_Mounter = p_Game.GetMounter();
            var s_State = Load(s_Mounter, p_Request);
            if (!s_State.Name.EndsWith(c_StreamingTreeSuffix, StringComparison.OrdinalIgnoreCase))
                throw new BuildException(BuildError.InvalidInput, "The request names no level or .streamingtree resource.", Field: "streamingTree");

            var s_Engine = s_Mounter.GetEngineType();
            var s_Decoded = Decode(s_Mounter, s_State, p_WithHeights: false);

            // Visual layer index to the number of mask subtiles it has and how many of them store samples.
            var s_Masks = (s_Decoded.Masks?.Nodes ?? []).Where(p_Node => !p_Node.Pruned).SelectMany(p_Node => p_Node.Layers)
                .GroupBy(p_Mask => p_Mask.Layer)
                .ToDictionary(p_G => p_G.Key, p_G => (Subtiles: p_G.Count(), Partial: p_G.Count(p_Mask => p_Mask.Samples != null)));

            // The visual resource sits beside the tree: VisualTerrainEntity appends .Visual to the terrain's name.
            VisualTerrainInfo? s_Visual = null;
            var s_VisualName = s_State.Visual ?? s_State.Name[..^c_StreamingTreeSuffix.Length] + ".visual";
            if (EngineInterfaceRegistry.IsSupported<IVisualTerrain>(s_Engine)
                && s_Mounter.TryGetResource(s_VisualName, out var s_VisualResource) && s_VisualResource.FirstVariant != null)
                EngineInterfaceRegistry.Create<IVisualTerrain>(s_Engine).ReadVisualTerrain(s_VisualResource.FirstVariant, s_Mounter, out s_Visual);

            var s_LayerCount = System.Math.Max(s_Visual?.LayerCount ?? 0, s_Masks.Count == 0 ? 0 : s_Masks.Keys.Max() + 1);
            var s_Layers = Enumerable.Range(0, s_LayerCount).Select(p_Index =>
            {
                s_Masks.TryGetValue(p_Index, out var s_Counts);
                return new
                {
                    index = p_Index,
                    name = $"Layer {p_Index}",
                    scatter = s_Visual?.Scattering.Where(p_S => p_S.Layer == p_Index).Select(p_S => p_S.MeshName).ToArray() ?? [],
                    subtiles = s_Counts.Subtiles,
                    partialSubtiles = s_Counts.Partial,
                };
            }).ToArray();

            var s_Material = s_Decoded.Material;
            var s_Writable = EngineInterfaceRegistry.IsSupported<ITerrainWriter>(s_Engine);
            var s_Paint = s_Writable && s_Masks.Values.Any(p_M => p_M.Partial > 0);
            var s_NotWritten = $"Terrains are read but not rebuilt on {s_Engine}.";

            return new
            {
                streamingTree = s_State.Name,
                visual = s_Visual != null ? s_VisualName : null,
                layers = s_Layers,
                materials = s_Material != null
                    ? new { palette = s_Material.Palette, background = s_Material.BackgroundMaterial, max = TerrainStrokes.MaterialPaletteMax }
                    : null,
                paint = s_Paint,
                material = s_Writable && s_Material != null,
                writable = s_Writable,
                reasons = new
                {
                    paint = !s_Writable ? s_NotWritten
                        : s_Paint
                            ? "Paint changes coverage only where the layer is already painted. Raising a layer where it is absent needs new layer combinations, which are not generated."
                            : "This terrain has no layer masks with stored samples.",
                    material = !s_Writable ? s_NotWritten : s_Material != null ? null : "This terrain has no physical material tree.",
                    import = s_Writable ? null : s_NotWritten,
                },
            };
        }
    }
}
