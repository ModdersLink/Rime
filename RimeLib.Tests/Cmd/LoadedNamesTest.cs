using System;
using System.Linq;
using fb;
using RimeLib.Cmd;
using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using Xunit;

namespace RimeLib.Tests.Cmd;

/// <summary>What <see cref="LoadedNames"/> makes of references to a partition whose name another one took.</summary>
public class LoadedNamesTest
{
    private static DatabasePartitionBase Partition(string p_Name, params DataContainer[] p_Instances)
    {
        foreach (var s_Instance in p_Instances)
            s_Instance.InstanceId = new DataContainerId.Guid(new GUID(Guid.NewGuid()));
        return new EbxTypeLibrary().CreatePartition(p_Name, new GUID(Guid.NewGuid()), ((DataContainerId.Guid)p_Instances[0].InstanceId).Id, p_Instances);
    }

    private static CtrRef<MeshLodGroup> To(DatabasePartitionBase p_Lods) => new(p_Lods.PartitionGuid, p_Lods.PrimaryInstance.InstanceId);

    /// <summary>A gun of the game, whose LOD group shares its name with a converted one that the level's bundle has.</summary>
    [Fact]
    public void PointsAtThePartitionLoadedUnderTheName()
    {
        var (s_Games, s_Converted) = (Partition("lodgroups/small", new MeshLodGroup { Lod1Distance = 20 }), Partition("lodgroups/small", new MeshLodGroup { Lod1Distance = 30 }));
        var s_Other = Partition("lodgroups/large", new MeshLodGroup());
        IObjectVariant Variant(DatabasePartitionBase p_Partition) => new BundlePartitionVariant(new MemoryObject([]), p_Partition.PartitionGuid.ToString());
        var s_All = new[] { s_Games, s_Converted, s_Other }.Select(p_P => (Partition: p_P, Variant: Variant(p_P))).ToList();
        IReadableObject? s_Held = s_All[1].Variant;

        var s_Game = LevelPortReaderTest.Stub.Of<IEngineMounter>((p_Method, p_Args) =>
        {
            if (p_Method.Name != nameof(IEngineMounter.TryGetPartitionByGuid))
                return null;
            var s_At = s_All.FindIndex(p_P => p_P.Partition != s_Converted && p_P.Partition.PartitionGuid.Equals(p_Args[0]));
            if (s_At < 0)
                return false;
            (p_Args[1], p_Args[2]) = (s_All[s_At].Partition.Name, LevelPortReaderTest.Stub.Of<IMountedObject>((p_Get, _) =>
                p_Get.Name.Contains("Variants") ? Variants(s_All[s_At].Variant) : s_All[s_At].Variant));
            return true;
        });
        var s_Reader = LevelPortReaderTest.Stub.Of<IPartitionConverter>((_, p_Args) => s_All.Find(p_P => ReferenceEquals(p_P.Variant, p_Args[1])).Partition);
        LoadedNames Names() => new(s_Game, s_Reader, p_Name => p_Name == "lodgroups/small" ? s_Held : null);

        var (s_Gun, s_Tower) = (new RigidMeshAsset { Name = "gun_mesh", LodGroup = To(s_Games) }, new RigidMeshAsset { Name = "tower_mesh", LodGroup = To(s_Other) });
        var s_Meshes = Partition("gun_mesh", s_Gun, s_Tower);
        Assert.Equal((1, 0), Assert.Single(LoadedNames.Point(s_Meshes, Names().For)).Value);
        Assert.Equal((s_Converted.PartitionGuid, s_Converted.PrimaryInstance.InstanceId), (s_Gun.LodGroup.PartitionGuid, s_Gun.LodGroup.InstanceId));
        Assert.Equal(s_Other.PartitionGuid, s_Tower.LodGroup.PartitionGuid);

        // The game's own in the level's bundle is what the gun means.
        s_Held = s_All[0].Variant;
        Assert.Null(Names().For(s_Games.PartitionGuid));
    }

    private static object Variants(IObjectVariant p_Variant) => new[] { p_Variant };
}
