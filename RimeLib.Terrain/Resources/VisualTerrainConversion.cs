using System.Collections.Generic;

namespace RimeLib.Terrain.Resources;

/// <summary>
/// A visual terrain as another engine takes it. The editable values of <see cref="VisualTerrainInfo"/> stay as the
/// resource holds them; these are read at the one quality level the source reader takes, with no per-level values.
/// </summary>
public class VisualTerrainConversion
{
    public float MeshScatteringCellFov { get; set; }
    public uint MeshScatteringCellMaskSamplesPerSide { get; set; }
    public uint MeshScatteringInstancePoolSize { get; set; }
    public uint MeshScatteringInstanceDrawBufferSize { get; set; }

    /// <summary>The factor the source scales its scattering buffers by at that quality level.</summary>
    public float MeshScatteringScaleFactor { get; set; }

    public float ResourcePatchFov { get; set; }
    public float ResourceLodScale { get; set; }
    public float ResourceTriangleSizeMin { get; set; }
    public float TextureDetailFalloffCurve { get; set; }
    public float TextureDetailFalloffDistance { get; set; }
    public float TextureDetailFalloffFactor { get; set; }
    public float TextureInvisibleDetailReductionFactor { get; set; }
    public float TextureOccludedDetailReductionFactor { get; set; }

    /// <summary>Whether each layer draws through a virtual texture.</summary>
    public List<bool> LayerVirtualTexture { get; set; } = new();

    /// <summary>
    /// The scattering types that grow at that quality level, as in <see cref="VisualTerrainInfo.Scattering"/>, with
    /// <see cref="VisualTerrainScattering.InstanceType"/> 0 for none, 1 for the terrain's normal and 2 for its normal
    /// and colour.
    /// </summary>
    public List<VisualTerrainScattering> Scattering { get; set; } = new();

    /// <summary>What the source has that these values do not carry.</summary>
    public List<string> Warnings { get; set; } = new();
}
