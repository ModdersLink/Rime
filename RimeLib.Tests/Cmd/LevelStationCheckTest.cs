using System;
using System.Linq;
using System.Numerics;
using RimeLib.Cmd;
using RimeLib.Toolkit.Authoring;
using Xunit;

namespace RimeLib.Tests.Cmd;

/// <summary>What <see cref="LevelStationCheck"/> finds wrong with a station that stands on a floor above the ground and faces along x.</summary>
public class LevelStationCheckTest
{
    private const float c_Ground = 10, c_Floor = 12;

    private static string[] Faults(double p_Height, params (string Name, Vector3 At)[] p_Boxes)
    {
        ImportedModel Box(string p_Name, Vector3 p_Half)
        {
            var s_Corners = Enumerable.Range(0, 8).Select(i => p_Half * new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1)).ToArray();
            int[] s_Indices = [0, 1, 3, 0, 3, 2, 4, 5, 7, 4, 7, 6, 0, 1, 5, 0, 5, 4, 2, 3, 7, 2, 7, 6, 0, 2, 6, 0, 6, 4, 1, 3, 7, 1, 7, 5];
            return new ImportedModel(p_Name, [new ImportedMaterial(p_Name, null, null, Vector3.One, false, true)], [[new ImportedSubset(0, s_Corners, s_Corners, s_Corners.Select(_ => Vector2.Zero).ToArray(), s_Indices)]], [], []);
        }

        // The front is the back of the place, which is turned to look along -x.
        var s_Stage = new LevelModeStage { Stations = [[100, 50, -90, p_Height]] };
        ImportedModel[] s_Models = [Box("floor", new Vector3(3, 0.1f, 3)), .. p_Boxes.Select(p_B => Box(p_B.Name, new Vector3(0.5f)))];
        Vector3[] s_Places = [new(100, c_Floor - 0.1f, 50), .. p_Boxes.Select(p_B => p_B.At)];
        var s_Level = new ImportedLevel("A", null, new ImportedGround(100, 200, 0, 100, (_, _) => c_Ground, null, [], null), s_Models, s_Places.Select((p_At, i) => new ImportedPlacement($"{i}", i, Matrix4x4.CreateTranslation(p_At))).ToArray(),
            new LevelModeSetup { Area = [], Stages = [s_Stage] }, [], new ImportedAmbience([], []), _ => throw new InvalidOperationException(), []);
        return [.. LevelStationCheck.Faults(s_Level)];
    }

    [Fact]
    public void AStationIsSeenFromItsFront()
    {
        Assert.Empty(Faults(c_Floor));
        Assert.Empty(Faults(c_Floor, ("behind", new Vector3(98.5f, c_Floor + 0.5f, 50))));
        Assert.Empty(Faults(c_Floor, ("beside", new Vector3(101.2f, c_Floor + 0.9f, 50.6f))));

        // A wagon where a soldier would stand at full reach, but with room for him in front of it.
        Assert.Empty(Faults(c_Floor, [.. new[] { 49.5f, 50.5f }.SelectMany(z => new[] { 0.9f, 1.9f }.Select(y => ("wagon", new Vector3(101.8f, c_Floor + y, z))))]));
        Assert.Contains("chest", Assert.Single(Faults(c_Floor, ("chest", new Vector3(100, c_Floor + 0.5f, 50)))));
        Assert.Contains("wall", Assert.Single(Faults(c_Floor, ("wall", new Vector3(101.2f, c_Floor + 0.9f, 50)))));
    }

    [Fact]
    public void AStationStandsOnTheFloor() => Assert.Contains("1.0 m above the floor", Assert.Single(Faults(c_Floor + 1)));
}
