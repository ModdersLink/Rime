using fb;
using RimeLib.Serialization.Frostbite2_0;
using Xunit;

namespace RimeLib.Tests.Serialization;

/// <summary>The small rules <see cref="LevelComposer"/> sets up a mode of flags by.</summary>
public class LevelComposerTest
{
    [Theory]
    [InlineData("CString \"ID_CAP_MESS_HALL\"", "CString \"MESS HALL\"")]
    [InlineData("CString \"Mess Hall\"", "CString \"Mess Hall\"")]
    [InlineData("Float32 15", "Float32 15")]
    public void SpellsOutATextTheGameDoesNotHave(string p_Value, string p_Expected) => Assert.Equal(p_Expected, LevelComposer.Spelled(p_Value));

    /// <summary>An L: the corner cut out of it is outside, at any height.</summary>
    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(1, 9, true)]
    [InlineData(9, 9, false)]
    [InlineData(-1, 1, false)]
    public void KnowsWhatAShapeHolds(float p_X, float p_Z, bool p_Inside)
    {
        var s_Shape = new VolumeVectorShapeData();
        foreach (var (s_X, s_Z) in new[] { (0, 0), (10, 0), (10, 5), (5, 5), (5, 10), (0, 10) })
            s_Shape.Points.Add(new Vec3 { x = s_X, z = s_Z });
        Assert.Equal(p_Inside, LevelComposer.Holds(s_Shape, new Vec3 { x = p_X, y = 50, z = p_Z }));
    }
}
