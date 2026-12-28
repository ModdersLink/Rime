using System;
using RimeLib.Frostbite;
using RimeLib.Serialization;
using Xunit;
using Bf4Types = RimeLib.Serialization.Frostbite2013_2.ContainerTypeResolverFactory;
using Bf3Types = RimeLib.Serialization.Frostbite2_0.ContainerTypeResolverFactory;

namespace RimeLib.Tests.Serialization;

public class ContainerTypeResolverTest
{
    [Fact]
    public void EachGameHasItsOwnTypes()
    {
        var s_Battlefield3 = Bf3Types.Default.FindType("MeshAsset");
        var s_Battlefield4 = Bf4Types.Default.FindType("MeshAsset");

        Assert.Same(typeof(Rime.Serialization.Venice.MeshAsset), s_Battlefield3);
        Assert.Same(typeof(Rime.Serialization.Warsaw.MeshAsset), s_Battlefield4);
        Assert.True(typeof(Rime.Serialization.Types.IMeshAsset).IsAssignableFrom(s_Battlefield3));
        Assert.True(typeof(Rime.Serialization.Types.IMeshAsset).IsAssignableFrom(s_Battlefield4));
    }

    [Fact]
    public void AGivenGame_WinsOverTheEnginesDefault()
    {
        var s_Types = new Bf4Types().Create([typeof(Rime.Serialization.Havana.DataContainer).Assembly]);

        Assert.Same(typeof(Rime.Serialization.Havana.MeshAsset), s_Types.FindType("MeshAsset"));
        Assert.Null(s_Types.FindType("NoSuchType"));
        Assert.Throws<ArgumentException>(() => s_Types.GetType("NoSuchType"));
    }

    [Fact]
    public void AnEngineWithoutItsOwnImplementation_UsesTheOlderOne()
    {
        Assert.IsType<RimeLib.Serialization.Frostbite2_0.PartitionImportReader>(EngineInterfaceRegistry.Create<IPartitionImportReader>(EngineType.Frostbite2013_2));
        Assert.IsType<RimeLib.Serialization.Frostbite2013_2.PartitionConverter>(EngineInterfaceRegistry.Create<IPartitionConverter>(EngineType.Frostbite2013_2));
    }
}
