using RimeLib.Serialization.Frostbite1_5;
using RimeLib.Toolkit.Frostbite1_5;
using Xunit;

namespace RimeLib.Tests.Frostbite1_5;

public class WeatherReaderTest
{
    /// <summary>A level with its weather as one of its own objects, and an object that sets the second state when there is one.</summary>
    private static DbxPartition Level(bool p_IsSet)
    {
        var s_File = new DbxTest.Writer();
        s_File.Open("partition", ("guid", "P"), ("primaryInstance", "A"));
        s_File.Open("instance", ("guid", "A"), ("type", "LevelData"));
        s_File.Open("array", ("name", "Objects"));
        s_File.Open("item", ("ref", "W"));
        s_File.Close();
        s_File.Close();
        s_File.Close();
        s_File.Open("instance", ("guid", "W"), ("type", "Entity.WeatherSystemEntityData"));
        s_File.Close();
        s_File.Open("instance", ("guid", "S"), ("type", "WeatherSystemSettings"));
        s_File.Numbers("field", [3], 1, ("name", "ActiveState"));
        s_File.Close();
        if (p_IsSet)
        {
            s_File.Open("instance", ("guid", "E"), ("type", "Entity.WeatherStateEntityData"));
            s_File.Numbers("field", [1], 1, ("name", "StartTransitionOnSpawn"));
            s_File.Numbers("field", [2], 1, ("name", "State"));
            s_File.Close();
        }

        s_File.Close();
        return new DbxPartition("levels/a", s_File.ToArray());
    }

    [Fact]
    public void TheWeatherCanBeAnObjectOfTheLevel()
    {
        var s_Level = Level(false);
        Assert.Same(s_Level.Find("W"), WeatherReader.FindSystem(new GameContent(null!), s_Level.Primary!));
    }

    [Theory]
    [InlineData(true, 2)]
    [InlineData(false, 3)]
    public void TheSettingsHaveTheStateThatNoObjectSets(bool p_IsSet, int p_State)
    {
        var s_Level = Level(p_IsSet);
        Assert.Equal(p_State, WeatherReader.StartState(s_Level, s_Level.Find("S")));
    }
}
