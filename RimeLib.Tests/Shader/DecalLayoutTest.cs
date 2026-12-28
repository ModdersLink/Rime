using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Mesh.Frostbite2_0.Frostbite;
using RimeLib.Shader.Frostbite2013_2;
using VertexElementUsage = Rime.Serialization.Frostbite2_0.VertexElementUsage;
using SharpDX.Direct3D11;
using SharpDX.DXGI;
using Xunit;

namespace RimeLib.Tests.Shader;

public class DecalLayoutTest
{
    private static readonly (VertexElementUsage Usage, VertexElementFormat Format, byte Offset, Format Input)[] s_Own =
    [
        (VertexElementUsage.VertexElementUsage_Pos, VertexElementFormat.VertexElementFormat_Float3, 0, Format.R32G32B32_Float),
        (VertexElementUsage.VertexElementUsage_Normal, VertexElementFormat.VertexElementFormat_Float3, 12, Format.R32G32B32_Float),
        (VertexElementUsage.VertexElementUsage_Tangent, VertexElementFormat.VertexElementFormat_Float3, 24, Format.R32G32B32_Float),
        (VertexElementUsage.VertexElementUsage_Binormal, VertexElementFormat.VertexElementFormat_Float3, 36, Format.R32G32B32_Float),
        (VertexElementUsage.VertexElementUsage_TexCoord0, VertexElementFormat.VertexElementFormat_Float2, 48, Format.R32G32_Float),
        (VertexElementUsage.VertexElementUsage_SpawnTime, VertexElementFormat.VertexElementFormat_Float, 56, Format.R32_Float),
        (VertexElementUsage.VertexElementUsage_BoneIndices, VertexElementFormat.VertexElementFormat_UByte4, 60, Format.R8G8B8A8_UInt),
    ];

    /// <summary>The layout Battlefield 4 builds its decals in.</summary>
    private static GeometryDeclarationDesc Own() => new()
    {
        Elements = s_Own.Select(p_E => new GeometryDeclarationDesc.Element { Usage = p_E.Usage, Format = p_E.Format, Offset = p_E.Offset }).ToList(),
        Streams = [new GeometryDeclarationDesc.Stream { Stride = 64 }],
    };

    private static InputElement[] Elements() =>
        s_Own.Select((p_E, i) => new InputElement("TEXCOORD", i, p_E.Input, p_E.Offset, 0)).ToArray();

    /// <summary>The engines find a solution by these hashes, as the games' own decal shaders have them.</summary>
    [Fact]
    public void LayoutsAreTheEngines()
    {
        Assert.Equal(DecalLayout.c_Source, Own().Hash);
        Assert.Equal(0xF02C6D3E, DecalLayout.Target.Hash);
        Assert.Equal(96, DecalLayout.Target.Streams.Single().Stride);
    }

    [Fact]
    public void ElementsAreReadFromWhereTheTargetHasThem()
    {
        var s_From = Elements();
        var s_Moved = DecalLayout.Move(s_From, Own(), DecalLayout.Target);

        Assert.NotNull(s_Moved);
        Assert.Equal([0, 12, 24, 36, 48, 68, 72], s_Moved.Select(p_E => p_E.AlignedByteOffset));
        Assert.Equal(s_From.Select(p_E => (p_E.SemanticIndex, p_E.Format)), s_Moved.Select(p_E => (p_E.SemanticIndex, p_E.Format)));
        // The source's elements are its database's own.
        Assert.Equal(56, s_From[5].AlignedByteOffset);
    }

    [Fact]
    public void ElementsTheTargetLacksAreRefused()
    {
        var s_Without = new GeometryDeclarationDesc { Elements = DecalLayout.Target.Elements.Where(p_E => p_E.Usage != VertexElementUsage.VertexElementUsage_SpawnTime).ToList(), Streams = DecalLayout.Target.Streams };
        Assert.Null(DecalLayout.Move(Elements(), Own(), s_Without));
    }
}
