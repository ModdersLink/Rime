using System;
using System.IO;
using System.Linq;
using System.Reflection;
using RimeLib.Frostbite;
using RimeLib.Serialization;
using Xunit;

namespace RimeLib.Tests.Serialization;

public class ContainerTypeResolverTest
{
    [Fact]
    public void EachGameHasItsOwnTypes()
    {
        var s_Battlefield3 = GameTypes.Default(EngineType.Frostbite2_0).FindType("MeshAsset");
        var s_Battlefield4 = GameTypes.Default(EngineType.Frostbite2013_2).FindType("MeshAsset");

        Assert.Same(typeof(Rime.Serialization.Venice.MeshAsset), s_Battlefield3);
        Assert.Same(typeof(Rime.Serialization.Warsaw.MeshAsset), s_Battlefield4);
        Assert.True(typeof(Rime.Serialization.Types.IMeshAsset).IsAssignableFrom(s_Battlefield3));
        Assert.True(typeof(Rime.Serialization.Types.IMeshAsset).IsAssignableFrom(s_Battlefield4));
    }

    [Fact]
    public void AGivenGame_HasOnlyItsOwnTypes()
    {
        IContainerTypeResolver s_Types = GameTypes.In(typeof(Rime.Serialization.Havana.DataContainer).Assembly);

        Assert.Same(typeof(Rime.Serialization.Havana.MeshAsset), s_Types.FindType("MeshAsset"));
        Assert.Null(s_Types.FindType("NoSuchType"));
        Assert.Throws<ArgumentException>(() => s_Types.GetType("NoSuchType"));
    }

    /// <summary>
    /// Engine code works for every game of an engine, and for newer engines through the registry, so it only knows the
    /// interfaces the games share.
    /// </summary>
    [Fact]
    public void EngineAssemblies_DontUseAGamesTypes()
    {
        var s_Assemblies = Directory.GetFiles(AppContext.BaseDirectory, "RimeLib.*Frostbite*.dll").Select(Assembly.LoadFrom).ToList();
        Assert.NotEmpty(s_Assemblies);

        var s_Games = Directory.GetFiles(AppContext.BaseDirectory, "RimeLib.Serialization.*.dll").Select(p_Path => Path.GetFileNameWithoutExtension(p_Path)!)
            .Where(p_Name => !p_Name.Contains("Frostbite") && p_Name != "RimeLib.Serialization.Types").ToHashSet();
        Assert.Contains("RimeLib.Serialization.Venice", s_Games);

        Assert.Empty(s_Assemblies.SelectMany(p_Assembly => p_Assembly.GetReferencedAssemblies()
            .Where(p_Reference => s_Games.Contains(p_Reference.Name!)).Select(p_Reference => $"{p_Assembly.GetName().Name} uses {p_Reference.Name}")));
    }

    [Fact]
    public void AnEngineWithoutItsOwnImplementation_UsesTheOlderOne()
    {
        Assert.IsType<RimeLib.Serialization.Frostbite2_0.Ebx.EbxTypesGenerator>(EngineInterfaceRegistry.Create<RimeLib.Serialization.Generation.IEbxTypesGenerator>(EngineType.Frostbite2013_2));
        Assert.IsType<RimeLib.Serialization.Frostbite2013_2.PartitionConverter>(EngineInterfaceRegistry.Create<IPartitionConverter>(EngineType.Frostbite2013_2));
        Assert.IsType<RimeLib.Serialization.Frostbite2013_2.PartitionConverter>(EngineInterfaceRegistry.Create<IPartitionConverter>(EngineType.Frostbite2014_1));
        Assert.IsType<RimeLib.Serialization.Frostbite2013_2.PartitionConverter>(EngineInterfaceRegistry.Create<IPartitionConverter>(EngineType.Frostbite2014_4));
        Assert.IsType<RimeLib.Serialization.Frostbite2013_2.PartitionConverter>(EngineInterfaceRegistry.Create<IPartitionConverter>(EngineType.Frostbite2015_4));
        Assert.IsType<RimeLib.Serialization.Frostbite2013_2.PartitionConverter>(EngineInterfaceRegistry.Create<IPartitionConverter>(EngineType.Frostbite2016_4));
        Assert.IsType<RimeLib.Serialization.Frostbite2013_2.PartitionGenerator>(EngineInterfaceRegistry.Create<IPartitionGenerator>(EngineType.Frostbite2014_1));
        Assert.IsType<RimeLib.Serialization.Frostbite2013_2.PartitionGenerator>(EngineInterfaceRegistry.Create<IPartitionGenerator>(EngineType.Frostbite2014_4));
    }

    [Fact]
    public void Content_LoadsForSupportedEnginesOnly()
    {
        Assert.True(RimeLib.Utils.AssemblyUtils.LoadSupportAssembly(AssemblyType.Content, EngineType.Frostbite2014_1));
        Assert.True(RimeLib.Utils.AssemblyUtils.LoadSupportAssembly(AssemblyType.Content, EngineType.Frostbite2014_4));
        Assert.True(RimeLib.Utils.AssemblyUtils.LoadSupportAssembly(AssemblyType.Content, EngineType.Frostbite2015_4));
        Assert.True(RimeLib.Utils.AssemblyUtils.LoadSupportAssembly(AssemblyType.Content, EngineType.Frostbite2016_4));
        Assert.True(RimeLib.Utils.AssemblyUtils.LoadSupportAssembly(AssemblyType.Content, EngineType.Frostbite2018_2));
        Assert.True(RimeLib.Utils.AssemblyUtils.LoadSupportAssembly(AssemblyType.Content, EngineType.Frostbite2021_1));
        Assert.True(RimeLib.Utils.AssemblyUtils.LoadSupportAssembly(AssemblyType.Content, EngineType.Frostbite2024_1));
        Assert.True(RimeLib.Utils.AssemblyUtils.LoadSupportAssembly(AssemblyType.Content, EngineType.Frostbite2025_1));
        Assert.False(RimeLib.Utils.AssemblyUtils.LoadSupportAssembly(AssemblyType.Content, EngineType.Frostbite2022_2));
    }
}
