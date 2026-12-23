using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Terrain.Resources;
using RimeLib.Toolkit.Authoring;
using static RimeLib.Toolkit.Authoring.LevelTerrain;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Writes one of a level's terrain layers, with the request's strokes applied, as a .r8 image and a .json beside it: " +
                        "a visual layer's mask, or the physical materials with their palette. " +
                        "Request: {level | streamingTree, layer: mask|material, index?, folder, file, edits?: {strokes}}. Report: <output-dir>/inspection.json.")]
    public class ExportTerrainLayerCommand : TerrainCommand
    {
        protected override object Run(GameContext p_Game, TerrainRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(p_Request.File))
                throw new BuildException(BuildError.InvalidInput, "Name the layer file to write.", Field: "file");

            var s_Mounter = p_Game.GetMounter();
            var s_State = Load(s_Mounter, p_Request);
            var s_Layers = Decode(s_Mounter, s_State, p_WithHeights: false);

            TerrainImage s_Image;
            int s_Changed;
            var s_Clipped = 0;

            switch (p_Request.Layer)
            {
                case "mask":
                    if (p_Request.Index is not { } s_Index)
                        throw new BuildException(BuildError.InvalidInput, "Name the visual layer of the mask.", Field: "index");
                    if (s_Layers.Masks is null)
                        throw new BuildException(BuildError.Unsupported, $"{s_State.Name} has no layer masks.", Field: "layer");

                    // The file shows what a build makes of the strokes: they are written into the subtiles with the
                    // clip rule and read back.
                    s_Changed = ApplyPaintStrokes(s_Layers.Masks, s_Index, p_Request.Edits, out s_Clipped);
                    s_Image = TerrainMaskEdit.Grid(s_Layers.Masks, s_Index);
                    break;

                case "material":
                    s_Image = s_Layers.Material ?? throw new BuildException(BuildError.Unsupported, $"{s_State.Name} has no physical material tree.", Field: "layer");
                    s_Changed = ApplyMaterialStrokes(s_Image, p_Request.Edits);
                    break;

                default:
                    throw new BuildException(BuildError.InvalidInput, "The layer to export is mask or material.", Field: "layer");
            }

            var s_File = TerrainPath(p_Request, p_Request.File);
            Directory.CreateDirectory(Path.GetDirectoryName(s_File)!);
            s_Image.Write(s_File);

            return new
            {
                Path = Path.ChangeExtension(p_Request.File, ".r8"),
                Format = "r8",
                p_Request.Layer,
                p_Request.Index,
                s_Image.Width,
                s_Image.Height,
                s_Image.MinX,
                s_Image.MinZ,
                s_Image.Spacing,
                s_Image.Palette,
                s_Image.BackgroundMaterial,
                ChangedSamples = s_Changed,
                ClippedSamples = s_Clipped,
                StreamingTree = s_State.Name,
            };
        }
    }
}
