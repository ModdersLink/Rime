using System.Linq;
using fb;
using RimeLib.Toolkit.Authoring;
using Xunit;
using LevelWorld = RimeLib.Toolkit.Frostbite2_0.Authoring.LevelWorld;

namespace RimeLib.Tests.Building;

public class LevelWorldTest
{
    [Theory]
    [InlineData(null, 30)]
    [InlineData(120f, 120)]
    public void AVehicleComesBackAfterTheTimeOfItsPlacement(float? p_RespawnTime, float p_Delay)
    {
        var s_Placement = new LevelPlacement
        {
            Id = "a",
            Blueprint = new LevelBlueprint { Partition = System.Guid.NewGuid().ToString(), Instance = System.Guid.NewGuid().ToString(), Type = nameof(VehicleBlueprint) },
            Transform = [1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0],
            RespawnTime = p_RespawnTime,
        };

        var (s_World, _) = new LevelWorld().Build("Levels/A", [s_Placement], _ => null);

        Assert.Equal(p_Delay, Assert.Single(s_World.Instances.OfType<VehicleSpawnReferenceObjectData>()).SpawnDelay);
    }
}
