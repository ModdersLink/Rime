using RimeLib.Frostbite;
using RimeLib.Shader;
using Xunit;
using Havana = Rime.Serialization.Havana;
using Warsaw = Rime.Serialization.Warsaw;

namespace RimeLib.Tests.Shader;

/// <summary>Kept shader results are found by the game types they were made with.</summary>
public class KeptGameTypesTest
{
    [Fact]
    public void GamesOfOneEngineHaveResultsOfTheirOwn()
    {
        var s_Builder = EngineInterfaceRegistry.Create<IShaderDatabaseBuilder>(EngineType.Frostbite2013_2);
        var s_Converter = EngineInterfaceRegistry.Create<IShaderDatabaseConverter>(EngineType.Frostbite2013_2);
        var s_Default = KeptResults.TypesOf(typeof(Warsaw.DataContainer).Assembly);
        Assert.Equal(s_Default, KeptResults.TypesOf(s_Builder));
        Assert.Equal(s_Default, KeptResults.TypesOf(s_Converter));

        ((IGameInterface)s_Builder).UseGame(typeof(Havana.DataContainer).Assembly);
        ((IGameInterface)s_Converter).UseGame(typeof(Havana.DataContainer).Assembly);
        Assert.NotEqual(s_Default, KeptResults.TypesOf(s_Builder));
        Assert.Equal(KeptResults.TypesOf(s_Builder), KeptResults.TypesOf(s_Converter));
        Assert.Equal("", KeptResults.TypesOf(EngineInterfaceRegistry.Create<IShaderDatabaseBuilder>(EngineType.Frostbite2_0)));
    }
}
