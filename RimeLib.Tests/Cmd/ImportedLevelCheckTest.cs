using System;
using System.Linq;
using System.Numerics;
using RimeLib.Cmd;
using RimeLib.Toolkit.Authoring;
using Xunit;

namespace RimeLib.Tests.Cmd;

/// <summary>What <see cref="ImportedLevelCheck"/> finds missing in a small level with one flag.</summary>
public class ImportedLevelCheckTest
{
    private static string[] Faults(bool? p_IsShared, double p_FlagHeight)
    {
        Func<Vector3, Vector3> s_Color = p_Direction => p_Direction;
        var s_Environment = p_IsShared is { } s_IsShared ? new ImportedEnvironment
        {
            IsShared = s_IsShared, ToSun = Vector3.UnitY, SunColor = Vector3.One, SkyColor = Vector3.One, GroundColor = Vector3.One, SunDiscSize = 1, SunDiscColor = Vector3.One,
            Sky = s_Color, Haze = s_Color, Fog = _ => 0, TransparentFog = Vector3.One, Exposure = new ImportedExposure(1, 1, 1, 1, Vector3.One),
            Brightness = Vector3.One, Contrast = Vector3.One, Saturation = Vector3.One,
        } : null;
        var s_Setup = new LevelModeSetup
        {
            Area = [], Flags = [new LevelModeBase { At = [5, 5, 0, p_FlagHeight] }],
            DeathAreas = [new LevelModeDeathArea([[0, 0], [10, 0], [10, 10], [0, 10]], -10, 4, 10, 100)],
        };
        return ImportedLevelCheck.Faults(new ImportedLevel("A", s_Environment, new ImportedGround(100, 200, 0, 100, (_, _) => 0, null, [], null), [], [], s_Setup, [],
            new ImportedAmbience([], []), _ => throw new InvalidOperationException(), [])).ToArray();
    }

    [Fact]
    public void ALevelHasAWeatherOfItsOwn()
    {
        Assert.Empty(Faults(false, 5));
        Assert.StartsWith("WEATHER", Assert.Single(Faults(true, 5)));
        Assert.StartsWith("WEATHER", Assert.Single(Faults(null, 5)));
    }

    [Fact]
    public void NoFlagIsInADeathArea() => Assert.Contains("flag 1", Assert.Single(Faults(false, 3)));
}
