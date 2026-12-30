using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;
using Xunit;
using NFS12 = Rime.Serialization.NFS12;
using Venice = Rime.Serialization.Venice;

namespace RimeLib.Tests.Serialization;

/// <summary>An engine's code makes the objects of the game it is for, not of the engine's default game.</summary>
public class GameCodeTest
{
    private static readonly System.Reflection.Assembly s_TheRun = typeof(NFS12.DataContainer).Assembly;

    [Fact]
    public void MakesARegistryOfTheGameItIsFor()
    {
        Assert.IsType<NFS12.RegistryContainer>(MountedGame.For<IRegistryRules>(EngineType.Frostbite2_0, s_TheRun).CreateRegistry(new Dictionary<string, List<CtrRefBase>>()));
        Assert.IsType<NFS12.RegistryContainer>(MountedGame.For<IRegistryContainerBuilder>(EngineType.Frostbite2_0, s_TheRun).Create());
    }

    [Fact]
    public void MakesTheDefaultGamesWhereNoneIsNamed() =>
        Assert.IsType<Venice.RegistryContainer>(MountedGame.For<IRegistryContainerBuilder>(EngineType.Frostbite2_0, null).Create());

    [Fact]
    public void ConvertsToTheTypesOfTheTargetGame()
    {
        var s_Id = new GUID(Guid.NewGuid());
        var s_Source = MountedGame.For<IEbxTypeLibrary>(EngineType.Frostbite2_0, null)
            .CreatePartition("test", s_Id, s_Id, [new Venice.TextureAsset { InstanceId = new DataContainerId.Guid(s_Id), Name = "test" }]);
        GameContent Empty(System.Reflection.Assembly? p_Types) => new([], _ => null, _ => null, p_Types);

        var s_Converted = PartitionConversion.Between(EngineType.Frostbite2_0, EngineType.Frostbite2_0, Empty(null), Empty(s_TheRun)).Convert(s_Source);

        Assert.Equal("test", Assert.IsType<NFS12.TextureAsset>(s_Converted.Instances.Single()).Name);
    }
}
