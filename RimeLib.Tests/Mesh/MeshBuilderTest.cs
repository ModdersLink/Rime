using System.Collections.Generic;
using System.Linq;
using RimeLib.Mesh.Authoring;
using RimeLib.Mesh.Frostbite2_0;
using RimeLib.Mesh.Sets;
using Xunit;

namespace RimeLib.Tests.Mesh;

public class MeshBuilderTest
{
    private static MeshPart Triangle(string p_Name, int p_Slot, float p_At = 0) => new(p_Name, [p_At, 0, 0, p_At + 1, 0, 0, p_At, 1, 0], [0, 0, 1, 0, 0, 1, 0, 0, 1], [0, 0, 4, 0, 0, 4], [0, 1, 2], [p_Slot])
    {
        CoverUv = [0, 0, 1, 0, 0, 1]
    };

    [Theory]
    [InlineData(MeshKind.Rigid, 32, 0xC83353E0u)]
    [InlineData(MeshKind.Composite, 48, 0xFC3E2403u)]
    public void WritesSecondCoordinatesForACoveredMaterial(MeshKind p_Kind, int p_Stride, uint p_Declaration)
    {
        var s_Set = MeshBuilder.Build(new MeshInput("a/b", [Triangle("wall", 0)], ["brick"], p_Kind, CoverSlots: new HashSet<int> { 0 }), new MeshSetCodec());

        var s_Subset = s_Set.Lods[0].Subsets[0];
        Assert.Equal(p_Stride, s_Subset.VertexStride);
        // Those of the game's own meshes with this shader. With another one the game finds no solution and does not draw the subset.
        Assert.Equal(p_Declaration, new MeshSetCodec().DeclarationHash(s_Subset));
        var s_Data = MeshGeometry.Decode(s_Set, _ => s_Set.EmbeddedData).Lods[0].Subsets[0];
        Assert.Equal([0f, 4, 0], s_Data.Attributes[VertexUsage.TexCoord0].Select(p_V => p_V.X));
        Assert.Equal([0f, 1, 0], s_Data.Attributes[VertexUsage.TexCoord1].Select(p_V => p_V.X));
    }

    [Theory]
    [InlineData(MeshKind.Rigid)]
    [InlineData(MeshKind.Composite)]
    public void DrawsTheShadowsOfSolidMaterialsAtOnce(MeshKind p_Kind)
    {
        var s_Set = MeshBuilder.Build(new MeshInput("a/b", [Triangle("wall", 0), Triangle("fence", 1, 2), Triangle("floor", 2), Triangle("window", 3)], ["brick", "wire", "wood", "glass"], p_Kind,
            TransparentSlots: new HashSet<int> { 3 }, DepthSlots: new HashSet<int> { 0, 2 }), new MeshSetCodec());

        var s_Lod = s_Set.Lods[0];
        Assert.Equal([[0, 1, 2], [3], [], [1, 4]], s_Lod.CategorySubsetIndices);
        var s_Depth = s_Lod.Subsets[4];
        Assert.Equal((2u, (byte)16, VertexFormat.Half4), (s_Depth.PrimitiveCount, s_Depth.VertexStride, s_Depth.Elements[0].Format));
        // The two triangles are at the same place, so only the part they are of keeps their corners apart.
        Assert.Equal(p_Kind == MeshKind.Rigid ? 3u : 6u, s_Depth.VertexCount);
        if (p_Kind == MeshKind.Composite)
            Assert.Equal((5 * 24, 0b101), (s_Lod.SubsetPartIndices.Length, s_Lod.SubsetPartIndices[4 * 24]));
        Assert.True(MeshGeometry.IsDepthOnly(s_Lod, 4));
    }
}
