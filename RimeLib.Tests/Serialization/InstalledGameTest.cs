using System.IO;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Serialization;
using RimeLib.Utils;
using Xunit;

namespace RimeLib.Tests.Serialization;

public class InstalledGameTest
{
    [Theory]
    [InlineData("bf3.exe", "Venice")]
    [InlineData("bf4.exe", "Warsaw")]
    [InlineData("BFH.exe", "Havana")]
    [InlineData("other.exe", null)]
    public void In_KnowsAGameByItsExecutable(string p_Executable, string? p_Game)
    {
        var s_Folder = Directory.CreateTempSubdirectory("rime-game");
        try
        {
            File.WriteAllBytes(Path.Combine(s_Folder.FullName, p_Executable), []);
            Assert.Equal(p_Game, KnownGame.In(s_Folder.FullName)?.Name);
        }
        finally
        {
            s_Folder.Delete(true);
        }
    }

    [Theory]
    [InlineData("ao4", EngineType.Frostbite2_0)]
    [InlineData("Battlefield Hardline", EngineType.Frostbite2013_2)]
    public void Find_GivesTheEngineOfANamedGame(string p_Name, EngineType p_Engine) => Assert.Equal(p_Engine, KnownGame.Find(p_Name)?.Engine);

    [Fact]
    public void ANamedGame_GoesBeforeTheExecutable()
    {
        AssemblyUtils.LoadSupportAssembly(AssemblyType.Content, EngineType.Frostbite2_0);
        var s_Mounter = EngineInterfaceRegistry.Create<IEngineMounter>(EngineType.Frostbite2_0);
        Assert.Null(s_Mounter.GetGame());
        Assert.Same(GameTypes.Default(EngineType.Frostbite2_0), GameTypes.Mounted(s_Mounter));

        s_Mounter.SetGame("AO4");
        Assert.Equal("RimeLib.Serialization.AO4", GameTypes.Mounted(s_Mounter).GetType("MeshAsset").Assembly.GetName().Name);
    }

    [Fact]
    public void ANumber_IsReadAsTheOpenGameNumbersIt()
    {
        var s_Number = (Rime.Serialization.Frostbite2013_2.ShaderLightingModel)5;
        Assert.Equal("ShaderLightingModel_Translucent", GameTypes.Default(EngineType.Frostbite2013_2).InGame(s_Number).ToString());
        Assert.Equal("ShaderLightingModel_Glossy", GameTypes.In(typeof(Rime.Serialization.Havana.DataContainer).Assembly).InGame(s_Number).ToString());
    }
}
