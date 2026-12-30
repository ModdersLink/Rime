using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using RimeLib.Mesh;
using RimeLib.Mesh.Sets;
using Xunit;

namespace RimeLib.Tests.Mesh;

public sealed class MeshExporterTest
{
    private static MeshSubsetData Triangle(string p_Material, bool p_DepthOnly = false) => new()
    {
        MaterialName = p_Material,
        IsDepthOnly = p_DepthOnly,
        Primitive = MeshPrimitive.TriangleList,
        VertexCount = 3,
        Attributes = new Dictionary<VertexUsage, Vector4[]> { [VertexUsage.Pos] = [new(0, 0, 0, 1), new(1, 0, 0, 1), new(0, 0, 1, 1)] },
        Indices = [0, 1, 2],
    };

    [Fact]
    public void Meshes_ExportsEveryDrawnSubset_AndNoDepthCopies()
    {
        var s_Lod = new MeshLodData
        {
            Index = 0, Name = "car_lod0", ShortName = "car",
            Subsets = [Triangle("body"), Triangle("glass"), Triangle("shadow", p_DepthOnly: true), Triangle("decal")],
        };

        var s_Model = MeshExporter.ToModel(MeshExporter.Meshes(s_Lod));

        Assert.Equal(["body", "glass", "decal"], s_Model.LogicalMeshes.SelectMany(p_Mesh => p_Mesh.Primitives).Select(p_Primitive => p_Primitive.Material.Name));
    }
}
