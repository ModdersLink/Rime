using System;
using System.IO;
using System.Linq;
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
    [InlineData("DragonAgeInquisition.exe", "DAI")]
    [InlineData("bf1.exe", "Tunguska")]
    [InlineData("other.exe", null)]
    [InlineData("starwarsbattlefront.exe", "Whiteshark")]
    [InlineData("GW2.Main_Win64_Retail.exe", "PVZGW2")]
    [InlineData("MirrorsEdgeCatalyst.exe", "Pamplona")]
    [InlineData("NFS16.exe", "Genesis")]
    [InlineData("MassEffectAndromeda.exe", "Contact")]
    [InlineData("NeedForSpeedPayback.exe", "Hashtag")]
    [InlineData("starwarsbattlefrontii.exe", "Walrus")]
    [InlineData("starwarssquadrons.exe", "Incom")]
    [InlineData("bfv.exe", "Casablanca")]
    [InlineData("PVZBattleforNeighborville.exe", "PVZGW3")]
    [InlineData("NeedForSpeedHeat.exe", "Roboto")]
    [InlineData("BF2042.exe", "Kingston")]
    [InlineData("Dead Space.exe", "Beyond")]
    [InlineData("NeedForSpeedUnbound.exe", "Excalibur")]
    [InlineData("Dragon Age The Veilguard.exe", "Morrison")]
    [InlineData("PGATour.exe", "Talladega")]
    [InlineData("FC25.exe", "FC25")]
    [InlineData("FC26.exe", "FC26")]
    [InlineData("Madden25.exe", "Madden25")]
    [InlineData("Madden26.exe", "Madden26")]
    [InlineData("bf6.exe", "Glacier")]
    [InlineData("Skate.exe", "Dingo")]
    public void In_KnowsAGameByItsExecutable(string p_Executable, string? p_Game)
    {
        var s_Folder = Directory.CreateTempSubdirectory("rime-game");
        try
        {
            File.WriteAllBytes(Path.Combine(s_Folder.FullName, p_Executable), []);
            Assert.Equal(p_Game, GameInfo.In(s_Folder.FullName)?.Name);
        }
        finally
        {
            s_Folder.Delete(true);
        }
    }

    [Theory]
    [InlineData("ao4", EngineType.Frostbite2_0)]
    [InlineData("Battlefield Hardline", EngineType.Frostbite2013_2)]
    public void Find_GivesTheEngineOfANamedGame(string p_Name, EngineType p_Engine) => Assert.Equal(p_Engine, GameInfo.Find(p_Name)?.Engine);

    [Fact]
    public void EveryGame_HasItsTypes()
    {
        Assert.Contains(GameInfo.All, p_Game => p_Game.Name == GameTypes.DefaultGame(EngineType.Frostbite2_0));
        Assert.All(GameInfo.All, p_Game => Assert.True(p_Game.HasTypes, p_Game.Name));
        Assert.Equal(GameInfo.All.Count, GameInfo.All.Select(p_Game => p_Game.Title).Distinct().Count());
    }

    [Fact]
    public void AGameWithoutItsAssembly_HasNoTypes() =>
        Assert.False(new GameInfo("NotBuilt", "A game that was not built", EngineType.Frostbite2_0).HasTypes);

    [Fact]
    public void AFolderThatCannotBeRead_HasNoGame()
    {
        // Windows has no such modes, and root reads everything.
        if (OperatingSystem.IsWindows() || Environment.UserName == "root")
            return;

        var s_Folder = Directory.CreateTempSubdirectory("rime-game");
        try
        {
            File.WriteAllBytes(Path.Combine(s_Folder.FullName, "bf4.exe"), []);
            File.SetUnixFileMode(s_Folder.FullName, UnixFileMode.None);
            Assert.Null(GameInfo.In(s_Folder.FullName));
            Assert.Null(GameBuild.Of(s_Folder.FullName, GameInfo.Find("Warsaw")!));
        }
        finally
        {
            File.SetUnixFileMode(s_Folder.FullName, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            s_Folder.Delete(true);
        }
    }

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

    [Fact]
    public void AGame_NamesTheBuildItsTypesAreFrom()
    {
        Assert.Equal(new GameBuild("1.4.0.11", "2026-12-04"), GameInfo.Find("Havana")!.Build);
        Assert.Equal(new GameBuild(null, "2013-02-21"), GameInfo.Find("AO4")!.Build);
    }

    [Theory]
    [InlineData("1.8.2.48785", "2026-12-04", true)]
    // Linked again, or a version from the installer that is not quite the executable's
    [InlineData("1.8.2.48785", "2025-01-01", true)]
    [InlineData("1.8.2.48786", "2026-12-04", true)]
    [InlineData("1.8.2.47955", "2016-05-20", false)]
    [InlineData(null, "2016-05-20", false)]
    [InlineData("1.8.2.47955", null, false)]
    [InlineData(null, null, true)]
    public void Matches_TakesTheSameVersionOrDay(string? p_Version, string? p_Date, bool p_Expected)
    {
        var s_Known = new GameBuild("1.8.2.48785", "2026-12-04");
        Assert.Equal(p_Expected, new GameBuild(p_Version, p_Date).Matches(s_Known));
        Assert.Equal(p_Expected, s_Known.Matches(new GameBuild(p_Version, p_Date)));
    }

    [Fact]
    public void AnUnreadableOrMissingExecutable_HasNoBuild()
    {
        var s_Folder = Directory.CreateTempSubdirectory("rime-game");
        try
        {
            var s_Game = GameInfo.Find("Warsaw")!;
            Assert.Null(GameBuild.Of(s_Folder.FullName, s_Game));
            File.WriteAllBytes(Path.Combine(s_Folder.FullName, "bf4.exe"), []);
            Assert.Null(GameBuild.Of(s_Folder.FullName, s_Game));
        }
        finally
        {
            s_Folder.Delete(true);
        }
    }
}
