using RimeLib.Texture.Images;

namespace RimeLib.Editor.AssetData;

/// <summary>
/// A texture with its texels split into surfaces: per layer (face or slice), per mip level. Texels
/// stay in their stored <see cref="Format"/>; decoding them to RGBA for display is the texture
/// viewer's job (Phase 2 step 6).
/// </summary>
public sealed class TextureData : AssetData
{
    public TextureKind Kind { get; init; }
    public TexturePixelFormat Format { get; init; }

    public int Width { get; init; }
    public int Height { get; init; }

    /// <summary>The depth of a 3D texture; 1 for the others.</summary>
    public int Depth { get; init; } = 1;

    public int MipCount { get; init; }

    /// <summary>The first mip level the engine loads at full quality settings.</summary>
    public int MipBaseIndex { get; init; }

    /// <summary>The streaming group the engine budgets it under.</summary>
    public string Group { get; init; } = "";

    /// <summary>[layer][mip]; empty when the texture's chunk isn't mounted.</summary>
    public required IReadOnlyList<IReadOnlyList<TextureSurface>> Layers { get; init; }

    /// <summary>The model the surfaces were split from.</summary>
    public required TextureImage Source { get; init; }
}

/// <summary>One mip level of one layer: its size and its texels in the texture's format, packed tightly.</summary>
public sealed record TextureSurface(int Mip, int Width, int Height, int Depth, ReadOnlyMemory<byte> Data);
