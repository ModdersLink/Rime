using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Terrain.Resources;
using RimeLib.Toolkit.Authoring;
using static RimeLib.Toolkit.Authoring.LevelTerrain;

namespace RimeLib.Cmd.Commands.Game
{
    /// <summary>
    /// Checks a heightmap against a level's terrain before it is imported, and stores it under its content hash
    /// for the heightmap stroke that imports it.
    /// </summary>
    [CommandDescription("Compares a .r16 heightmap (with its .json, or the size of the terrain's export) with a level's terrain and its strokes, " +
                        "and stores it as <sha256>.r16 and .json in the terrain folder. Request: {level | streamingTree, folder, file, edits?: {strokes}}. " +
                        "Report: <output-dir>/inspection.json.")]
    public class PreviewTerrainHeightmapCommand : TerrainCommand
    {
        private const double c_Tolerance = 1e-6;

        protected override object Run(GameContext p_Game, TerrainRequest p_Request, string p_Output, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(p_Request.File))
                throw new BuildException(BuildError.InvalidInput, "Name the heightmap file to import.", Field: "file");

            var s_Mounter = p_Game.GetMounter();
            var s_State = Load(s_Mounter, p_Request);
            var s_Terrain = TerrainHeightmap.FromSurface(ReadSurface(s_Mounter, s_State), s_State.Name);
            ApplyHeightStrokes(s_Terrain, p_Request);

            TerrainHeightmap s_Map;
            try
            {
                s_Map = TerrainHeightmap.Read(TerrainPath(p_Request, p_Request.File), s_Terrain);
            }
            catch (InvalidDataException s_Error)
            {
                throw new BuildException(BuildError.InvalidInput, s_Error.Message, Field: "file");
            }

            var s_Warnings = new List<string>();
            var s_Coverage = Near(s_Map.MinX, s_Terrain.MinX) && Near(s_Map.MinZ, s_Terrain.MinZ) && Near(s_Map.Spacing, s_Terrain.Spacing) &&
                             s_Map.Width == s_Terrain.Width && s_Map.Height == s_Terrain.Height
                ? "match"
                : "mismatch";
            if (s_Coverage == "mismatch")
            {
                s_Warnings.Add($"The heightmap covers {s_Map.Width}x{s_Map.Height} samples {s_Map.Spacing} m apart from ({s_Map.MinX}, {s_Map.MinZ}); " +
                               $"the terrain's grid is {s_Terrain.Width}x{s_Terrain.Height} samples {s_Terrain.Spacing} m apart from " +
                               $"({s_Terrain.MinX}, {s_Terrain.MinZ}). Terrain samples between heightmap samples are interpolated and " +
                               "terrain outside it keeps its heights.");
            }

            // In the terrain's units: a heightmap of another height scale can hold heights the terrain cannot.
            var s_Scale = s_Map.HeightScale / s_Terrain.HeightScale;
            var s_OutOfRange = 0;
            foreach (var s_Sample in s_Map.Samples)
            {
                if (System.Math.Round(s_Sample * (double)s_Scale) > ushort.MaxValue)
                    ++s_OutOfRange;
            }

            if (s_OutOfRange > 0)
                s_Warnings.Add($"{s_OutOfRange} heightmap samples are higher than the terrain's {ushort.MaxValue * s_Terrain.HeightScale} m and would be clamped.");

            // Counted on the terrain's export grid.
            var s_Changed = 0;
            var s_Covered = 0;
            for (var z = 0; z < s_Terrain.Height; ++z)
            {
                for (var x = 0; x < s_Terrain.Width; ++x)
                {
                    if (!s_Map.TrySample(s_Terrain.MinX + x * s_Terrain.Spacing, s_Terrain.MinZ + z * s_Terrain.Spacing, out var s_Value))
                        continue;

                    ++s_Covered;
                    var s_New = System.Math.Clamp(System.Math.Round(s_Value * s_Scale), 0, ushort.MaxValue);
                    if (s_New != s_Terrain.Samples[z * s_Terrain.Width + x])
                        ++s_Changed;
                }
            }

            if (s_Covered == 0)
                s_Warnings.Add("The heightmap does not overlap the terrain.");

            var s_Source = Store(p_Request, s_Map);
            var (s_MinHeight, s_MaxHeight) = s_Map.HeightRange();
            return new
            {
                Source = s_Source,
                s_Map.Width,
                s_Map.Height,
                Bounds = new[] { s_Map.MinX, s_Map.MinZ, s_Map.MaxX, s_Map.MaxZ },
                s_Map.Spacing,
                s_Map.HeightScale,
                MinHeight = s_MinHeight,
                MaxHeight = s_MaxHeight,
                Coverage = s_Coverage,
                OutOfRange = s_OutOfRange,
                ChangedSamples = s_Changed,
                CoveredSamples = s_Covered,
                StreamingTree = s_State.Name,
                Warnings = s_Warnings,
            };
        }

        private static bool Near(double p_A, double p_B) => System.Math.Abs(p_A - p_B) <= c_Tolerance * System.Math.Max(1, System.Math.Abs(p_B));

        /// <summary>Writes the heightmap under its content hash in the terrain folder and returns the .r16's name.</summary>
        private static string Store(TerrainRequest p_Request, TerrainHeightmap p_Map)
        {
            var s_Bytes = new byte[p_Map.Samples.Length * 2];
            Buffer.BlockCopy(p_Map.Samples, 0, s_Bytes, 0, s_Bytes.Length);

            using var s_Hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            s_Hash.AppendData(s_Bytes);
            s_Hash.AppendData(Encoding.UTF8.GetBytes($"{p_Map.Width},{p_Map.Height},{p_Map.MinX:R},{p_Map.MinZ:R},{p_Map.Spacing:R},{p_Map.HeightScale:R}"));
            var s_Name = Convert.ToHexString(s_Hash.GetHashAndReset()).ToLowerInvariant() + ".r16";

            var s_Path = TerrainPath(p_Request, s_Name);
            Directory.CreateDirectory(Path.GetDirectoryName(s_Path)!);
            p_Map.Write(s_Path);
            return s_Name;
        }
    }
}
