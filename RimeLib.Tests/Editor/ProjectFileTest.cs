using System;
using System.IO;
using System.Linq;
using RimeLib.Editor.Projects;
using RimeLib.Frostbite;
using Xunit;

namespace RimeLib.Tests.Editor;

public sealed class ProjectFileTest : IDisposable
{
    private readonly string m_Root = Path.Combine(Path.GetTempPath(), "rime-tests-" + Guid.NewGuid().ToString("N"));

    public ProjectFileTest() => Directory.CreateDirectory(m_Root);

    public void Dispose() => Directory.Delete(m_Root, true);

    [Fact]
    public void Create_MakesTheFolderAndFiles()
    {
        var s_Project = Project.Create(m_Root, "MyMod");

        Assert.Equal(Path.Combine(m_Root, "MyMod", "MyMod.rimeproj"), s_Project.FilePath);
        Assert.True(File.Exists(s_Project.FilePath));
        Assert.True(File.Exists(Path.Combine(m_Root, "MyMod", "MyMod.rimeproj.user")));
        Assert.Equal("*.user\n.rime/\n", File.ReadAllText(Path.Combine(m_Root, "MyMod", ".gitignore")));
        Assert.Throws<IOException>(() => Project.Create(m_Root, "MyMod"));
        Assert.Throws<ArgumentException>(() => Project.Create(m_Root, "  "));
    }

    [Fact]
    public void Reopen_KeepsGamesAndUserState_AndSavingUnchangedRewritesNothing()
    {
        var s_Project = Project.Create(m_Root, "MyMod");
        s_Project.File.Games.Add(new ProjectGame { Alias = "bf3", Name = "Battlefield 3", Engine = EngineType.Frostbite2_0 });
        s_Project.User.Games["bf3"] = new ProjectGameUser
        {
            Path = "/games/bf3",
            Mounted = new MountState { Superbundles = ["win32/levels/mp_subway/mp_subway"], Bundles = ["win32/ui"] },
        };
        s_Project.User.RemountOnOpen = false;
        s_Project.Save();

        var s_Before = File.ReadAllText(s_Project.FilePath);
        var s_Written = File.GetLastWriteTimeUtc(s_Project.FilePath);

        var s_Reopened = Project.Open(s_Project.FilePath);
        var s_Game = Assert.Single(s_Reopened.Games);
        Assert.Equal("Battlefield 3", s_Game.Game.Name);
        Assert.Equal(EngineType.Frostbite2_0, s_Game.Game.Engine);
        Assert.Null(s_Game.Game.GameName);
        Assert.Equal("/games/bf3", s_Game.UserState.Path);
        Assert.Equal(["win32/ui"], s_Game.UserState.Mounted.Bundles);
        Assert.False(s_Reopened.ShouldRemount(new EditorSettings { RemountOnOpen = true }));
        Assert.Contains("\"engine\": \"Frostbite2_0\"", s_Before);

        s_Reopened.Save();
        Assert.Equal(s_Before, File.ReadAllText(s_Project.FilePath));
        Assert.Equal(s_Written, File.GetLastWriteTimeUtc(s_Project.FilePath));
    }

    [Fact]
    public void RemountSetting_FallsBackToGlobal()
    {
        var s_Project = Project.Create(m_Root, "MyMod");

        Assert.True(s_Project.ShouldRemount(new EditorSettings { RemountOnOpen = true }));
        Assert.False(s_Project.ShouldRemount(new EditorSettings { RemountOnOpen = false }));
    }

    [Fact]
    public void AGameMissingFromTheUserFile_IsNotLocated()
    {
        var s_Project = Project.Create(m_Root, "MyMod");
        s_Project.File.Games.Add(new ProjectGame { Alias = "bf4", Name = "Battlefield 4", Engine = EngineType.Frostbite2013_2, GameName = "Warsaw" });
        s_Project.Save();
        File.Delete(s_Project.UserFilePath);

        var s_Game = Assert.Single(Project.Open(s_Project.FilePath).Games);
        Assert.False(s_Game.IsLocated);
        Assert.Equal("Warsaw", s_Game.Game.GameName);
    }

    [Fact]
    public void AnOlderProjectsBindings_BecomeTheGameName()
    {
        var s_Project = Project.Create(m_Root, "MyMod");
        s_Project.File.Games.Add(new ProjectGame { Alias = "bf4", Name = "Battlefield 4", Engine = EngineType.Frostbite2013_2, GameName = "Warsaw" });
        s_Project.Save();
        File.WriteAllText(s_Project.FilePath, File.ReadAllText(s_Project.FilePath).Replace("\"gameName\": \"Warsaw\"", "\"bindings\": \"Warsaw\""));

        var s_Reopened = Project.Open(s_Project.FilePath);
        Assert.Equal("Warsaw", Assert.Single(s_Reopened.Games).Game.GameName);

        s_Reopened.Save();
        var s_Saved = File.ReadAllText(s_Project.FilePath);
        Assert.Contains("\"gameName\": \"Warsaw\"", s_Saved);
        Assert.DoesNotContain("bindings", s_Saved);
    }

    [Fact]
    public void NewerFormat_IsRefused()
    {
        var s_Project = Project.Create(m_Root, "MyMod");
        File.WriteAllText(s_Project.FilePath, "{ \"formatVersion\": 99, \"name\": \"MyMod\", \"games\": [] }");

        Assert.Throws<NotSupportedException>(() => Project.Open(s_Project.FilePath));
    }

    [Fact]
    public void Settings_RecentLists_MoveToTheFront_AndAreCapped()
    {
        var s_Path = Path.Combine(m_Root, "settings.json");
        var s_Settings = new EditorSettings();

        for (var i = 0; i < 15; i++)
            s_Settings.AddRecentProject(Path.Combine(m_Root, $"p{i}.rimeproj"));
        s_Settings.AddRecentProject(Path.Combine(m_Root, "p5.rimeproj"));
        s_Settings.AddRecentGame(new RecentGame("/games/bf3", EngineType.Frostbite2_0, null, "BF3"));
        s_Settings.AddRecentGame(new RecentGame("/games/bf4", EngineType.Frostbite2013_2, "Warsaw", "BF4"));
        s_Settings.AddRecentGame(new RecentGame("/games/bf3/", EngineType.Frostbite2_0, null, "Battlefield 3"));
        s_Settings.Save(s_Path);

        var s_Loaded = EditorSettings.Load(s_Path);
        Assert.Equal(EditorSettings.MaxRecent, s_Loaded.RecentProjects.Count);
        Assert.EndsWith("p5.rimeproj", s_Loaded.RecentProjects[0]);
        Assert.Equal(1, s_Loaded.RecentProjects.Count(p_P => p_P.EndsWith("p5.rimeproj")));
        Assert.Equal(["Battlefield 3", "BF4"], s_Loaded.RecentGames.Select(p_G => p_G.Name));
    }

    [Fact]
    public void Settings_Broken_FallBackToDefaults()
    {
        var s_Path = Path.Combine(m_Root, "settings.json");
        File.WriteAllText(s_Path, "{ not json");

        var s_Settings = EditorSettings.Load(s_Path);
        Assert.True(s_Settings.RemountOnOpen);
        Assert.Empty(s_Settings.RecentProjects);
    }
}
