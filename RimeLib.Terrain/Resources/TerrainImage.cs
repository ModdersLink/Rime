using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using RimeLib.Json;

namespace RimeLib.Terrain.Resources;

/// <summary>
/// One byte per sample on a regular grid: a layer mask's coverage (0 to 255) or a physical material index.
/// </summary>
/// <remarks>
/// On disk it is a raw .r8 file and a JSON file beside it with the placement, as <see cref="TerrainHeightmap"/> does
/// for heights. X varies fastest and rows run along +Z.
/// </remarks>
public sealed class TerrainImage
{
    /// <summary>A material index for samples no node covers: the terrain's background material.</summary>
    public const byte Background = 0xFF;

    public int Width { get; set; }
    public int Height { get; set; }

    /// <summary>World X and Z of the centre of sample (0, 0).</summary>
    public double MinX { get; set; }
    public double MinZ { get; set; }

    /// <summary>Metres between neighbouring samples.</summary>
    public double Spacing { get; set; }

    public byte[] Samples { get; set; } = [];

    /// <summary>For a material image: the packed material of each index, as the engine stores it.</summary>
    public List<uint>? Palette { get; set; }

    /// <summary>For a material image: the packed material of <see cref="Background"/> samples.</summary>
    public uint? BackgroundMaterial { get; set; }

    /// <summary>Writes <paramref name="p_Path"/> with any extension replaced: the samples as .r8 and their placement as .json.</summary>
    public void Write(string p_Path)
    {
        var s_Raw = Path.ChangeExtension(p_Path, ".r8");
        File.WriteAllBytes(s_Raw, Samples);
        File.WriteAllText(Path.ChangeExtension(p_Path, ".json"), JsonSerializer.Serialize(new Sidecar
        {
            Format = "r8",
            Samples = Path.GetFileName(s_Raw),
            Width = Width,
            Height = Height,
            MinX = MinX,
            MinZ = MinZ,
            Spacing = Spacing,
            Palette = Palette,
            BackgroundMaterial = BackgroundMaterial,
        }, CommandJson.WithoutNulls));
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
        public List<uint>? Palette { get; set; }
        public uint? BackgroundMaterial { get; set; }
    }
}
