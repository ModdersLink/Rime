using System;
using System.Linq;
using RimeLib.Cmd;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using Xunit;

namespace RimeLib.Tests.Cmd;

public class CarriedShadersTest
{
    /// <summary>A bush the terrain scatters in the level's bundle, whose shader draws a placed one in a bundle after it.</summary>
    [Fact]
    public void AShaderCarriedForTheTerrainIsTranslatedForPlacedMeshes()
    {
        var (s_Leaves, s_Grass, s_Glass, s_Wood) = (Shader(1), Shader(2), Shader(3), Shader(4));
        (InstanceRef, string)[] s_Shaders = [(s_Leaves, "leaves"), (s_Grass, "grass"), (s_Glass, "glass"), (s_Wood, "wood")];
        string[] s_Carried = ["leaves", "grass", "glass"], s_Scattering = ["leaves", "grass"];

        Assert.Equal([s_Grass, s_Glass], ConvertedClosure.DrawnCarried(s_Shaders, s_Carried, s_Scattering.ToHashSet(), new[] { s_Leaves, s_Glass, s_Wood }.ToHashSet()));
    }

    private static InstanceRef Shader(int p_Number) => new(new GUID(new Guid(p_Number, 0, 0, new byte[8])), new GUID(new Guid(p_Number, 1, 0, new byte[8])));
}
