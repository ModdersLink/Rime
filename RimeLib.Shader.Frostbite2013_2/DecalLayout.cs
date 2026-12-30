using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Mesh.Frostbite2_0.Frostbite;
using SharpDX.Direct3D11;
using VertexElementUsage = Rime.Serialization.Frostbite2_0.VertexElementUsage;

namespace RimeLib.Shader.Frostbite2013_2;

/// <summary>
/// The vertices the engines build decals of. Both give a decal shader the same values, but Frostbite 2 keeps more
/// between them (a second texture coordinate, where to fade, which material, a clip distance), so the same vertex
/// shader draws them once its elements are read from where they lie there.
/// </summary>
public static class DecalLayout
{
    /// <summary>The hash of the layout this engine builds its decals in.</summary>
    public const uint c_Source = 0xBE2648E9;

    /// <summary>The layout Frostbite 2 builds its decals in: its DecalRenderer's elements, one after the other.</summary>
    public static GeometryDeclarationDesc Target { get; } = Packed(
        (VertexElementUsage.VertexElementUsage_Pos, VertexElementFormat.VertexElementFormat_Float3, 12),
        (VertexElementUsage.VertexElementUsage_Normal, VertexElementFormat.VertexElementFormat_Float3, 12),
        (VertexElementUsage.VertexElementUsage_Tangent, VertexElementFormat.VertexElementFormat_Float3, 12),
        (VertexElementUsage.VertexElementUsage_Binormal, VertexElementFormat.VertexElementFormat_Float3, 12),
        (VertexElementUsage.VertexElementUsage_TexCoord0, VertexElementFormat.VertexElementFormat_Float2, 8),
        (VertexElementUsage.VertexElementUsage_TexCoord1, VertexElementFormat.VertexElementFormat_Float2, 8),
        (VertexElementUsage.VertexElementUsage_FadePos, VertexElementFormat.VertexElementFormat_Float, 4),
        (VertexElementUsage.VertexElementUsage_SpawnTime, VertexElementFormat.VertexElementFormat_Float, 4),
        (VertexElementUsage.VertexElementUsage_BoneIndices, VertexElementFormat.VertexElementFormat_UByte4, 4),
        (VertexElementUsage.VertexElementUsage_SubMaterialIndex, VertexElementFormat.VertexElementFormat_Float, 4),
        (VertexElementUsage.VertexElementUsage_ClipDistance0, VertexElementFormat.VertexElementFormat_Float4, 16));

    /// <summary>A vertex shader's elements read from the same values in another layout; null where it lacks one of them.</summary>
    public static InputElement[]? Move(InputElement[] p_Elements, GeometryDeclarationDesc p_From, GeometryDeclarationDesc p_To)
    {
        var s_Moved = (InputElement[])p_Elements.Clone();
        for (var i = 0; i < s_Moved.Length; i++)
        {
            var s_Own = p_From.Elements.FirstOrDefault(p_E => p_E.StreamIndex == s_Moved[i].Slot && p_E.Offset == s_Moved[i].AlignedByteOffset);
            if (s_Own == null || p_To.GetByUsage(s_Own.Usage) is not { } s_There || s_There.Format != s_Own.Format)
                return null;

            s_Moved[i].Slot = s_There.StreamIndex;
            s_Moved[i].AlignedByteOffset = s_There.Offset;
        }

        return s_Moved;
    }

    private static GeometryDeclarationDesc Packed(params (VertexElementUsage Usage, VertexElementFormat Format, byte Size)[] p_Elements)
    {
        var s_Layout = new GeometryDeclarationDesc();
        byte s_Offset = 0;
        foreach (var (s_Usage, s_Format, s_Size) in p_Elements)
        {
            s_Layout.Elements.Add(new GeometryDeclarationDesc.Element { Usage = s_Usage, Format = s_Format, Offset = s_Offset });
            s_Offset += s_Size;
        }

        s_Layout.Streams.Add(new GeometryDeclarationDesc.Stream { Stride = s_Offset });
        return s_Layout;
    }
}
