using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Terrain.Resources;
using RimeLib.Toolkit.Authoring;
using static RimeLib.Toolkit.Authoring.LevelTerrain;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Writes a level's terrain heights, with the request's strokes applied, as a .r16 heightmap and a .json beside it. " +
                        "Request: {level | streamingTree, folder, file, bounds?, spacing?, edits?: {strokes}}. Report: <output-dir>/inspection.json.")]
    public class ExportTerrainHeightmapCommand : TerrainCommand
    {
        protected override object Run(GameContext p_Game, TerrainRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(p_Request.File))
                throw new BuildException(BuildError.InvalidInput, "Name the heightmap file to write.", Field: "file");

            var s_Mounter = p_Game.GetMounter();
            var s_State = Load(s_Mounter, p_Request);

            TerrainHeightmap s_Map;
            try
            {
                s_Map = TerrainHeightmap.FromSurface(ReadSurface(s_Mounter, s_State), s_State.Name, p_Request.Bounds, p_Request.Spacing);
            }
            catch (InvalidDataException s_Error)
            {
                throw new BuildException(BuildError.InvalidInput, s_Error.Message, Field: "bounds");
            }

            var s_Changed = ApplyHeightStrokes(s_Map, p_Request);

            var s_File = TerrainPath(p_Request, p_Request.File);
            Directory.CreateDirectory(Path.GetDirectoryName(s_File)!);
            s_Map.Write(s_File);

            var (s_MinHeight, s_MaxHeight) = s_Map.HeightRange();
            return new
            {
                Path = Path.ChangeExtension(p_Request.File, ".r16"),
                Format = "r16",
                s_Map.Width,
                s_Map.Height,
                Bounds = new[] { s_Map.MinX, s_Map.MinZ, s_Map.MaxX, s_Map.MaxZ },
                s_Map.Spacing,
                s_Map.HeightScale,
                MinHeight = s_MinHeight,
                MaxHeight = s_MaxHeight,
                s_Map.Resampled,
                ChangedSamples = s_Changed,
                StreamingTree = s_State.Name,
            };
        }
    }
}
