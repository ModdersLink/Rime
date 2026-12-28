using System;
using fb.Core;
using fb.GameShared;
using fb.Terrain;
using RimeLib.Cmd;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using Xunit;
using Partition = RimeLib.Serialization.Frostbite2013_2.Ebx.DatabasePartition;

namespace RimeLib.Tests.Cmd;

public class TerrainNeedsTest
{
    private static Partition Of(string p_Name, DataContainer p_Instance)
    {
        var s_Partition = new Partition { Name = p_Name, PartitionGuid = new GUID(Guid.NewGuid()), PrimaryInstanceGuid = new GUID(Guid.NewGuid()) };
        p_Instance.InstanceId = new DataContainerId.Guid(s_Partition.PrimaryInstanceGuid);
        s_Partition.AddInstance(p_Instance);
        return s_Partition;
    }

    [Fact]
    public void ANamedTerrainNeedsItsHeightTree()
    {
        var s_Terrain = Of("levels/a/terrain", new TerrainData { TerrainStreamingTreeResource = new ResourceRef(0x1234) });
        var s_Level = Of("levels/a/a", new TerrainEntityData { TerrainAsset = new CtrRef<TerrainData>(s_Terrain.PartitionGuid, s_Terrain.PrimaryInstance.InstanceId) });

        Assert.Null(TerrainNeeds.Missing([s_Level, s_Terrain], _ => true, p_R => p_R.Id == 0x1234));
        Assert.Contains("levels/a/terrain names the height tree 0000000000001234", TerrainNeeds.Missing([s_Level, s_Terrain], _ => true, _ => false));
        Assert.Contains("levels/a/a names the terrain", TerrainNeeds.Missing([s_Level], _ => false, _ => true));
    }

    [Fact]
    public void ALevelMayHaveNoTerrain()
    {
        Assert.Null(TerrainNeeds.Missing([Of("levels/a/a", new TerrainEntityData()), Of("levels/a/none", new TerrainData())], _ => false, _ => false));
    }
}
