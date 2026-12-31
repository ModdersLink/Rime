using RimeLib.Frostbite;
using RimeLib.Serialization;
using RimeLib.Shader;
using RimeLib.Shader.Frostbite2013_2;
using Xunit;
using Havana = Rime.Serialization.Havana;
using SurfaceShaderType = Rime.Serialization.Frostbite2_0.SurfaceShaderType;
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

    [Fact]
    public void ASurfaceIsOfTheKindItsOwnGameNumbersIt()
    {
        SurfaceShaderType Kind<T>(int p_Number) => ShaderDatabaseConverter.TargetKind(GameTypes.In(typeof(T).Assembly), (SurfaceShaderType)p_Number);

        Assert.Equal(SurfaceShaderType.SurfaceShaderType_Transparent, Kind<Warsaw.DataContainer>(3));
        Assert.Equal(SurfaceShaderType.SurfaceShaderType_Transparent, Kind<Havana.DataContainer>(5));
        // Hardline's opaque water.
        Assert.Equal(SurfaceShaderType.SurfaceShaderType_Opaque, Kind<Havana.DataContainer>(4));
    }
}
