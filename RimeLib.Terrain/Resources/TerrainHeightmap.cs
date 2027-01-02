using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using RimeLib.Json;

namespace RimeLib.Terrain.Resources;

/// <summary>
/// A terrain's heights on one regular grid, for exchange with other tools.
/// </summary>
/// <remarks>
/// On disk it is a raw little-endian UInt16 file (.r16, as World Machine, Gaea, Unity and Unreal read it) and a
/// JSON file beside it with the grid's placement. The samples keep the terrain's own units, so a terrain exported
/// and imported again is unchanged.
/// </remarks>
public sealed class TerrainHeightmap
{
    /// <summary>Samples along X.</summary>
    public int Width { get; set; }

    /// <summary>Samples along Z.</summary>
    public int Height { get; set; }

    /// <summary>World X and Z of sample (0, 0).</summary>
    public double MinX { get; set; }
    public double MinZ { get; set; }

    /// <summary>Metres between neighbouring samples.</summary>
    public double Spacing { get; set; }

    /// <summary>A sample's height in metres is the sample times this.</summary>
    public float HeightScale { get; set; }

    /// <summary>Width * Height samples, X varying fastest, rows running along +Z.</summary>
    public ushort[] Samples { get; set; } = [];

    /// <summary>The streaming tree it was exported from, if any.</summary>
    public string? Terrain { get; set; }

    /// <summary>How the export resampled tiles of a different spacing, or null when it did not.</summary>
    public string? Resampled { get; set; }

    public double MaxX => MinX + (Width - 1) * Spacing;
    public double MaxZ => MinZ + (Height - 1) * Spacing;

    public TerrainHeightmap Copy()
    {
        var s_Copy = (TerrainHeightmap)MemberwiseClone();
        s_Copy.Samples = (ushort[])Samples.Clone();
        return s_Copy;
    }

    /// <summary>
    /// The sample at world (<paramref name="p_X"/>, <paramref name="p_Z"/>) in this heightmap's units: exact on a
    /// sample, bilinear between them. False outside the grid.
    /// </summary>
    public bool TrySample(double p_X, double p_Z, out double p_Value)
    {
        p_Value = 0;
        var s_U = (p_X - MinX) / Spacing;
        var s_V = (p_Z - MinZ) / Spacing;

        s_U = SnapToGrid(s_U, Snap);
        s_V = SnapToGrid(s_V, Snap);

        if (s_U < 0 || s_V < 0 || s_U > Width - 1 || s_V > Height - 1)
            return false;

        var s_X0 = System.Math.Min((int)s_U, Width - 1);
        var s_Z0 = System.Math.Min((int)s_V, Height - 1);
        var s_X1 = System.Math.Min(s_X0 + 1, Width - 1);
        var s_Z1 = System.Math.Min(s_Z0 + 1, Height - 1);
        var s_Fx = s_U - s_X0;
        var s_Fz = s_V - s_Z0;

        var s_Row0 = At(s_X0, s_Z0) + (At(s_X1, s_Z0) - At(s_X0, s_Z0)) * s_Fx;
        var s_Row1 = At(s_X0, s_Z1) + (At(s_X1, s_Z1) - At(s_X0, s_Z1)) * s_Fx;
        p_Value = s_Row0 + (s_Row1 - s_Row0) * s_Fz;
        return true;
    }

    /// <summary>Positions computed in single precision land this much of a sample off the grid.</summary>
    internal const double Snap = 1e-4;

    private double At(int p_X, int p_Z) => Samples[p_Z * Width + p_X];

    private static double SnapToGrid(double p_Value, double p_Tolerance)
    {
        var s_Nearest = System.Math.Round(p_Value);
        return System.Math.Abs(p_Value - s_Nearest) < p_Tolerance ? s_Nearest : p_Value;
    }

    /// <summary>
    /// The heights of <paramref name="p_Surface"/> on one grid. The grid lines up with the tree's grid at the
    /// level of <paramref name="p_Spacing"/>, or of the finest tile that fits in one heightmap when it is null, and covers
    /// <paramref name="p_Bounds"/> (min x, min z, max x, max z), or every tile when it is null. Each grid
    /// sample comes from the finest tile under it: exactly where a tile sample sits on it, bilinear between
    /// the samples of coarser tiles.
    /// </summary>
    public static TerrainHeightmap FromSurface(TerrainSurface p_Surface, string? p_Terrain, double[]? p_Bounds = null,
        double? p_Spacing = null)
    {
        if (p_Surface.Tiles.Count == 0)
            throw new InvalidDataException("The terrain has no height tiles that could be read.");

        var s_Grid = TerrainGrid.Of(p_Surface);
        var s_Spacing = p_Spacing ?? s_Grid.FinestSpacing;
        if (s_Spacing <= 0)
            throw new InvalidDataException("Give a positive spacing.");

        var s_Bounds = p_Bounds ?? [s_Grid.MinX, s_Grid.MinZ, s_Grid.MaxX, s_Grid.MaxZ];
        if (s_Bounds.Length != 4 || s_Bounds[2] <= s_Bounds[0] || s_Bounds[3] <= s_Bounds[1])
            throw new InvalidDataException("Give the bounds as min x, min z, max x, max z.");

        // Snap to the tree's grid, so that tile samples land on heightmap samples. Without a requested spacing a grid
        // too large for one heightmap takes every second sample until it fits.
        TerrainHeightmap s_Map;
        while (true)
        {
            var s_First = System.Math.Ceiling((s_Bounds[0] - s_Grid.MinX) / s_Spacing - 1e-6);
            var s_FirstZ = System.Math.Ceiling((s_Bounds[1] - s_Grid.MinZ) / s_Spacing - 1e-6);
            var s_Last = System.Math.Floor((s_Bounds[2] - s_Grid.MinX) / s_Spacing + 1e-6);
            var s_LastZ = System.Math.Floor((s_Bounds[3] - s_Grid.MinZ) / s_Spacing + 1e-6);

            s_Map = new TerrainHeightmap
            {
                Width = (int)(s_Last - s_First) + 1,
                Height = (int)(s_LastZ - s_FirstZ) + 1,
                MinX = s_Grid.MinX + s_First * s_Spacing,
                MinZ = s_Grid.MinZ + s_FirstZ * s_Spacing,
                Spacing = s_Spacing,
                HeightScale = p_Surface.WorldScaleY,
                Terrain = p_Terrain,
            };

            if ((long)s_Map.Width * s_Map.Height <= (p_Spacing is null ? c_MaxSamples : c_MaxRequestedSamples))
                break;

            if (p_Spacing is not null)
                throw new InvalidDataException($"A {s_Map.Width}x{s_Map.Height} heightmap is too large. Give smaller bounds or a larger spacing.");

            s_Spacing *= 2;
        }

        if (s_Map.Width < 2 || s_Map.Height < 2)
            throw new InvalidDataException("The bounds hold fewer than two samples on a side.");

        s_Map.Samples = new ushort[s_Map.Width * s_Map.Height];
        var s_Covered = new BitArray(s_Map.Samples.Length);
        var s_OnTileSample = new BitArray(s_Map.Samples.Length);
        var s_Upsampled = new SortedSet<double>();

        // Coarsest first, so that finer tiles overwrite the samples they share. A tile's border samples are source
        // samples too: next to a coarser tile they are finer than its interpolation, but not than its own samples.
        foreach (var s_Level in p_Surface.Tiles.GroupBy(p_T => p_T.Level).OrderBy(p_G => p_G.Key))
        {
            foreach (var s_Tile in s_Level)
                s_Map.FillBorder(s_Tile, p_Surface, s_OnTileSample);

            foreach (var s_Tile in s_Level)
            {
                if (s_Map.Fill(s_Tile, p_Surface, s_Covered, s_OnTileSample))
                {
                    var s_TileSpacing = (s_Tile.MaxX - s_Tile.MinX) / (p_Surface.SamplesPerSide - 2 * p_Surface.BorderWidth - 1);
                    if (s_TileSpacing > s_Spacing * (1 + 1e-6))
                        s_Upsampled.Add(s_TileSpacing);
                }
            }
        }

        var s_Holes = 0;
        for (var i = 0; i < s_Covered.Length; ++i)
        {
            if (!s_Covered[i])
                ++s_Holes;
        }

        var s_Notes = new List<string>();
        if (s_Upsampled.Count > 0)
            s_Notes.Add($"Tiles with {string.Join(", ", s_Upsampled.Select(p_S => p_S + " m"))} spacing were interpolated to {s_Spacing} m.");
        if (s_Spacing > s_Grid.FinestSpacing * (1 + 1e-6))
            s_Notes.Add($"Tiles finer than {s_Spacing} m were subsampled; the finest has {s_Grid.FinestSpacing} m.");
        if (s_Holes > 0)
            s_Notes.Add($"{s_Holes} samples have no tile under them and are zero.");
        s_Map.Resampled = s_Notes.Count > 0 ? string.Join(" ", s_Notes) : null;

        return s_Map;
    }

    /// <summary>Most samples in one heightmap without a requested spacing: 8193² (8192 intervals), 128 MiB of samples.</summary>
    private const long c_MaxSamples = 8193L * 8193L;

    /// <summary>Most samples with a requested spacing: 32 km every 2 m, the largest terrain a level has.</summary>
    private const long c_MaxRequestedSamples = 16385L * 16385L;

    /// <summary>Writes the tile's heights onto every grid sample inside its box. False when none is.</summary>
    private bool Fill(TerrainSurfaceTile p_Tile, TerrainSurface p_Surface, BitArray p_Covered, BitArray p_OnTileSample)
    {
        var s_Side = p_Surface.SamplesPerSide;
        var s_Border = p_Surface.BorderWidth;
        var s_Intervals = s_Side - 2 * s_Border - 1;
        var s_TileSpacing = (double)(p_Tile.MaxX - p_Tile.MinX) / s_Intervals;

        var s_X0 = System.Math.Max(0, (int)System.Math.Ceiling((p_Tile.MinX - MinX) / Spacing - 1e-6));
        var s_Z0 = System.Math.Max(0, (int)System.Math.Ceiling((p_Tile.MinZ - MinZ) / Spacing - 1e-6));
        var s_X1 = System.Math.Min(Width - 1, (int)System.Math.Floor((p_Tile.MaxX - MinX) / Spacing + 1e-6));
        var s_Z1 = System.Math.Min(Height - 1, (int)System.Math.Floor((p_Tile.MaxZ - MinZ) / Spacing + 1e-6));
        if (s_X0 > s_X1 || s_Z0 > s_Z1)
            return false;

        for (var z = s_Z0; z <= s_Z1; ++z)
        {
            var s_V = SnapToGrid((MinZ + z * Spacing - p_Tile.MinZ) / s_TileSpacing, 1e-4);
            var s_Row = System.Math.Clamp((int)s_V, 0, s_Intervals - 1);
            var s_Fz = s_V - s_Row;

            for (var x = s_X0; x <= s_X1; ++x)
            {
                var s_U = SnapToGrid((MinX + x * Spacing - p_Tile.MinX) / s_TileSpacing, 1e-4);
                var s_Column = System.Math.Clamp((int)s_U, 0, s_Intervals - 1);
                var s_Fx = s_U - s_Column;

                double TileAt(int p_Cx, int p_Cz) => p_Tile.Heights[(p_Cz + s_Border) * s_Side + p_Cx + s_Border];

                var s_Row0 = TileAt(s_Column, s_Row) + (TileAt(s_Column + 1, s_Row) - TileAt(s_Column, s_Row)) * s_Fx;
                var s_Row1 = TileAt(s_Column, s_Row + 1) + (TileAt(s_Column + 1, s_Row + 1) - TileAt(s_Column, s_Row + 1)) * s_Fx;
                var s_Index = z * Width + x;
                Samples[s_Index] = (ushort)System.Math.Clamp(System.Math.Round(s_Row0 + (s_Row1 - s_Row0) * s_Fz), 0, ushort.MaxValue);
                p_Covered[s_Index] = true;
                p_OnTileSample[s_Index] |= s_Fx == 0 && s_Fz == 0;
            }
        }

        return true;
    }

    /// <summary>Writes the tile's border samples onto the grid samples they sit on exactly, where no tile sample is.</summary>
    private void FillBorder(TerrainSurfaceTile p_Tile, TerrainSurface p_Surface, BitArray p_OnTileSample)
    {
        var s_Side = p_Surface.SamplesPerSide;
        var s_Border = p_Surface.BorderWidth;
        var s_TileSpacing = (double)(p_Tile.MaxX - p_Tile.MinX) / (s_Side - 2 * s_Border - 1);

        bool GridIndex(int p_Sample, double p_TileMin, double p_GridMin, int p_GridSize, out int p_Index)
        {
            var s_At = SnapToGrid((p_TileMin + (p_Sample - s_Border) * s_TileSpacing - p_GridMin) / Spacing, 1e-4);
            p_Index = (int)s_At;
            return s_At == p_Index && p_Index >= 0 && p_Index < p_GridSize;
        }

        for (var z = 0; z < s_Side; ++z)
        {
            if (!GridIndex(z, p_Tile.MinZ, MinZ, Height, out var s_Z))
                continue;

            var s_InnerRow = z >= s_Border && z < s_Side - s_Border;
            for (var x = 0; x < s_Side; ++x)
            {
                if (s_InnerRow && x >= s_Border && x < s_Side - s_Border)
                    continue;

                if (GridIndex(x, p_Tile.MinX, MinX, Width, out var s_X) && !p_OnTileSample[s_Z * Width + s_X])
                    Samples[s_Z * Width + s_X] = p_Tile.Heights[z * s_Side + x];
            }
        }
    }

    /// <summary>Lowest and highest sample in metres.</summary>
    public (float Min, float Max) HeightRange()
    {
        if (Samples.Length == 0)
            return (0, 0);

        var s_Min = ushort.MaxValue;
        var s_Max = ushort.MinValue;
        foreach (var s_Sample in Samples)
        {
            s_Min = System.Math.Min(s_Min, s_Sample);
            s_Max = System.Math.Max(s_Max, s_Sample);
        }

        return (s_Min * HeightScale, s_Max * HeightScale);
    }

    /// <summary>
    /// Writes <paramref name="p_Path"/> with any extension replaced: the samples as .r16 and their placement as
    /// .json. Returns the path of the .json.
    /// </summary>
    public string Write(string p_Path)
    {
        var s_Raw = Path.ChangeExtension(p_Path, ".r16");
        var s_Json = Path.ChangeExtension(p_Path, ".json");

        File.WriteAllBytes(s_Raw, MemoryMarshal.AsBytes(Samples.AsSpan()));

        var (s_MinHeight, s_MaxHeight) = HeightRange();
        File.WriteAllText(s_Json, JsonSerializer.Serialize(new Sidecar
        {
            Format = "r16",
            Samples = Path.GetFileName(s_Raw),
            Width = Width,
            Height = Height,
            MinX = MinX,
            MinZ = MinZ,
            Spacing = Spacing,
            HeightScale = HeightScale,
            MinHeight = s_MinHeight,
            MaxHeight = s_MaxHeight,
            Terrain = Terrain,
            Resampled = Resampled,
        }, CommandJson.Options));

        return s_Json;
    }

    /// <summary>
    /// Reads a heightmap from its .json, or from a .r16 with its .json beside it. A .r16 without one takes its
    /// placement from <paramref name="p_Fallback"/> when its size matches that grid's; the samples are then in the
    /// fallback's units. <paramref name="p_Metadata"/> is the .json when it is not beside the samples.
    /// </summary>
    public static TerrainHeightmap Read(string p_Path, TerrainHeightmap? p_Fallback = null, string? p_Metadata = null)
    {
        var s_File = Open(p_Path, p_Fallback, p_Metadata);
        var s_Map = s_File.Rows(0, s_File.Map.Height);
        s_Map.Terrain = s_File.Map.Terrain;
        return s_Map;
    }

    /// <summary><see cref="Read"/> without the samples.</summary>
    public static TerrainHeightmapFile Open(string p_Path, TerrainHeightmap? p_Fallback = null, string? p_Metadata = null)
    {
        var s_JsonPath = p_Metadata ?? Path.ChangeExtension(p_Path, ".json");
        TerrainHeightmap s_Map;
        string s_RawPath;

        if (File.Exists(s_JsonPath))
        {
            var s_Sidecar = ReadSidecar<Sidecar>(s_JsonPath);
            if (s_Sidecar.Format != "r16")
                throw new InvalidDataException($"{s_JsonPath} describes a '{s_Sidecar.Format}' heightmap; only r16 is read.");
            if (s_Sidecar.Width < 2 || s_Sidecar.Height < 2 || s_Sidecar.Spacing <= 0 || s_Sidecar.HeightScale <= 0)
                throw new InvalidDataException($"{s_JsonPath} needs a width and height of at least 2 and a positive spacing and height scale.");

            s_Map = new TerrainHeightmap
            {
                Width = s_Sidecar.Width,
                Height = s_Sidecar.Height,
                MinX = s_Sidecar.MinX,
                MinZ = s_Sidecar.MinZ,
                Spacing = s_Sidecar.Spacing,
                HeightScale = s_Sidecar.HeightScale,
                Terrain = s_Sidecar.Terrain,
            };
            s_RawPath = p_Metadata != null
                ? p_Path
                : Path.Combine(Path.GetDirectoryName(Path.GetFullPath(s_JsonPath))!,
                    string.IsNullOrEmpty(s_Sidecar.Samples) ? Path.GetFileName(Path.ChangeExtension(s_JsonPath, ".r16")) : Path.GetFileName(s_Sidecar.Samples));
        }
        else if (p_Fallback is not null)
        {
            s_Map = new TerrainHeightmap
            {
                Width = p_Fallback.Width,
                Height = p_Fallback.Height,
                MinX = p_Fallback.MinX,
                MinZ = p_Fallback.MinZ,
                Spacing = p_Fallback.Spacing,
                HeightScale = p_Fallback.HeightScale,
                Terrain = p_Fallback.Terrain,
            };
            s_RawPath = p_Path;
        }
        else
        {
            throw new InvalidDataException($"{p_Path} has no {Path.GetFileName(s_JsonPath)} beside it to place it.");
        }

        var s_Length = new FileInfo(s_RawPath).Length;
        if (s_Length != (long)s_Map.Width * s_Map.Height * 2)
        {
            throw new InvalidDataException($"{Path.GetFileName(s_RawPath)} has {s_Length} bytes; a {s_Map.Width}x{s_Map.Height} " +
                                           $"heightmap of 16-bit samples has {(long)s_Map.Width * s_Map.Height * 2}.");
        }

        return new TerrainHeightmapFile(s_Map, s_RawPath);
    }

    /// <summary>A layer file's .json.</summary>
    /// <exception cref="InvalidDataException">The file is empty or not JSON of the sidecar.</exception>
    internal static T ReadSidecar<T>(string p_Path) where T : class
    {
        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(p_Path), CommandJson.Options) ?? throw new InvalidDataException($"{p_Path} is empty.");
        }
        catch (JsonException s_Error)
        {
            throw new InvalidDataException($"{p_Path} cannot be read: {s_Error.Message}");
        }
    }

    private sealed class Sidecar
    {
        public string? Format { get; set; }
        public string? Samples { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public double MinX { get; set; }
        public double MinZ { get; set; }
        public double Spacing { get; set; }
        public float HeightScale { get; set; }
        public float MinHeight { get; set; }
        public float MaxHeight { get; set; }
        public string? Terrain { get; set; }
        public string? Resampled { get; set; }
    }
}

/// <summary>A heightmap whose samples stay in its file, for a grid too large to hold beside the terrain's own.</summary>
/// <param name="Map">The placement, without samples.</param>
public sealed record TerrainHeightmapFile(TerrainHeightmap Map, string RawPath)
{
    /// <summary>The one or two rows that the heights at world Z <paramref name="p_Z"/> lie between.</summary>
    public TerrainHeightmap RowsAt(double p_Z)
    {
        var s_First = System.Math.Clamp((int)System.Math.Floor((p_Z - Map.MinZ) / Map.Spacing + TerrainHeightmap.Snap), 0, Map.Height - 1);
        return Rows(s_First, System.Math.Min(2, Map.Height - s_First));
    }

    /// <summary>Some of the rows as a heightmap.</summary>
    public TerrainHeightmap Rows(int p_First, int p_Count)
    {
        var s_Rows = new TerrainHeightmap
        {
            Width = Map.Width,
            Height = p_Count,
            MinX = Map.MinX,
            MinZ = Map.MinZ + p_First * Map.Spacing,
            Spacing = Map.Spacing,
            HeightScale = Map.HeightScale,
            Samples = new ushort[Map.Width * p_Count],
        };

        using var s_File = File.OpenRead(RawPath);
        s_File.Position = (long)p_First * Map.Width * 2;
        for (var z = 0; z < p_Count; ++z)
            s_File.ReadExactly(MemoryMarshal.AsBytes(s_Rows.Samples.AsSpan(z * Map.Width, Map.Width)));

        return s_Rows;
    }
}

/// <summary>Where a surface's quadtree sits: its root box and the spacing of its finest tiles.</summary>
public sealed record TerrainGrid(double MinX, double MinZ, double MaxX, double MaxZ, double FinestSpacing)
{
    public static TerrainGrid Of(TerrainSurface p_Surface)
    {
        var s_Intervals = p_Surface.SamplesPerSide - 2 * p_Surface.BorderWidth - 1;

        // Every tile gives the root box: a tile at level L is 1/2^L of the root and sits at its index.
        var s_Tile = p_Surface.Tiles[0];
        var s_Size = (double)(s_Tile.MaxX - s_Tile.MinX);
        var s_RootSize = s_Size * (1 << s_Tile.Level);
        var s_MinX = s_Tile.MinX - s_Tile.IndexX * s_Size;
        var s_MinZ = s_Tile.MinZ - s_Tile.IndexY * s_Size;
        var s_Finest = p_Surface.Tiles.Max(p_T => p_T.Level);

        return new TerrainGrid(s_MinX, s_MinZ, s_MinX + s_RootSize, s_MinZ + s_RootSize, s_RootSize / s_Intervals / (1 << s_Finest));
    }
}
