using System.Numerics;
using fb;
using RimeLib.Toolkit.Authoring;
using RimeLib.Toolkit.Frostbite2_0.Authoring;
using Xunit;

namespace RimeLib.Tests.Building;

public class LevelLightTest
{
    [Fact]
    public void TheExposureIsThatOfTheSource()
    {
        var s_Tonemap = new TonemapComponentData { MiddleGray = 0.22f, MinExposure = 0.6f, MaxExposure = 2.2f, ExposureAdjustTime = 0.8f };

        LevelLight.Expose(new ImportedExposure(0.08f, 0.1f, 6, 0.5f, new Vector3(0.1f, 0.2f, 0.3f)), s_Tonemap);

        Assert.Equal((0.08f, 0.1f, 6f, 0.5f), (s_Tonemap.MiddleGray, s_Tonemap.MinExposure, s_Tonemap.MaxExposure, s_Tonemap.ExposureAdjustTime));
        Assert.Equal((0.1f, 0.2f, 0.3f), (s_Tonemap.BloomScale.x, s_Tonemap.BloomScale.y, s_Tonemap.BloomScale.z));
    }

    [Fact]
    public void ThereIsNoFogInFrontOfTheCamera()
    {
        // Clear to 50 m, thick at once behind that, and little more to the horizon.
        const double c_End = 4000;
        var (s_Terms, _) = LevelLight.Cubic(p_Distance => System.Math.Clamp((p_Distance - 50) / 400, 0, 0.7));

        double At(double p_Distance) => s_Terms[0] + p_Distance / c_End * (s_Terms[1] + p_Distance / c_End * (s_Terms[2] + p_Distance / c_End * s_Terms[3]));
        Assert.Equal(0, s_Terms[0]);
        Assert.InRange(At(10), 0, 0.03);
        Assert.InRange(At(800), 0.5, 0.9);
    }
}
