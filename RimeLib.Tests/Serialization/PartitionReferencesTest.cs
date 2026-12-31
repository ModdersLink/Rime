using System;
using System.Linq;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;
using Xunit;
using Bf3 = RimeLib.Serialization.Frostbite2_0.Ebx.DatabasePartition;
using Venice = Rime.Serialization.Venice;

namespace RimeLib.Tests.Serialization;

public class PartitionReferencesTest
{
    // Even numbers only: the lowest bit of a GUID is the compression flag.
    private static GUID Id(int p_Number) => new(Guid.Parse($"00000000-0000-0000-0000-{p_Number:D12}"));

    /// <summary>A material's shader is in a struct and a mesh's materials in a list: both are found, and can be set.</summary>
    [Fact]
    public void FindsReferencesInStructsAndLists()
    {
        var s_Material = new Venice.MeshMaterial { InstanceId = new DataContainerId.Guid(Id(2)) };
        s_Material.Shader.Shader.SetValue(Id(10), new DataContainerId.Guid(Id(12)));
        var s_Mesh = new Venice.RigidMeshAsset { InstanceId = new DataContainerId.Guid(Id(4)), Name = "objects/rack_mesh" };
        s_Mesh.Materials.AddRef(new CtrRefBase(Id(6), s_Material.InstanceId));
        var s_Partition = new Bf3 { Name = "objects/rack_mesh", PartitionGuid = Id(6), PrimaryInstanceGuid = Id(4) };
        s_Partition.InstanceMap.Add(new DataContainerId.Guid(Id(4)), s_Mesh);
        s_Partition.InstanceMap.Add(new DataContainerId.Guid(Id(2)), s_Material);

        Assert.Equal([Id(6), Id(10)], PartitionReferences.Of(s_Partition).Select(p_R => p_R.PartitionGuid).OrderBy(p_G => p_G.ToString()));

        PartitionReferences.Of(s_Partition).Single(p_R => p_R.PartitionGuid == Id(10)).SetValue(Id(20), new DataContainerId.Guid(Id(22)));
        Assert.Equal(Id(20), s_Material.Shader.Shader.PartitionGuid);
    }

    [Fact]
    public void ATextThatLooksLikeADate_StaysAsItIsInJson()
    {
        const string c_Text = "2004-02-10T16:22:00Z";
        var s_Partition = new Bf3 { Name = "objects/rack_mesh", PartitionGuid = Id(6), PrimaryInstanceGuid = Id(4) };
        s_Partition.InstanceMap.Add(new DataContainerId.Guid(Id(4)), new Venice.RigidMeshAsset { InstanceId = new DataContainerId.Guid(Id(4)), Name = c_Text });

        var s_Read = Bf3.FromJsonStream(new System.IO.StringReader(s_Partition.ToJsonString()), GameTypes.Default(EngineType.Frostbite2_0));

        Assert.Equal(c_Text, Assert.IsType<Venice.RigidMeshAsset>(s_Read.InstanceMap.Values.Single()).Name);
    }
}
