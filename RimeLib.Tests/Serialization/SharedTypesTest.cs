using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Shared;
using Xunit;

namespace RimeLib.Tests.Serialization;

public class SharedTypesTest
{
    public static TheoryData<string, EngineType> Games => new()
    {
        { "Venice", EngineType.Frostbite2_0 },
        { "Warsaw", EngineType.Frostbite2013_2 },
        { "Havana", EngineType.Frostbite2013_2 },
    };

    /// <summary>With the games whose resources the engine code does not read.</summary>
    public static TheoryData<string> AllGames => new() { "Venice", "NFS12", "CNC", "AO4", "Warsaw", "Havana", "DAI", "Tunguska", "Whiteshark", "PVZGW2", "Pamplona", "Genesis", "Contact", "Hashtag", "Walrus", "Incom", "Casablanca", "PVZGW3", "Roboto", "Kingston", "Beyond", "Excalibur", "Morrison", "Talladega", "FC25", "FC26", "Madden25", "Madden26", "Glacier", "Dingo" };

    private static Assembly Game(string p_Name) => Assembly.Load($"RimeLib.Serialization.{p_Name}");

    /// <summary>Resources store these numbers, so code reading them needs an enum with exactly the engine's.</summary>
    [Theory, MemberData(nameof(Games))]
    public void EnumsWithValues_HaveTheGamesValues(string p_Game, EngineType p_Engine)
    {
        var s_PerEngine = Game(p_Engine.ToString()).GetTypes().Where(p_Type => p_Type.IsEnum && p_Type.Namespace == $"Rime.Serialization.{p_Engine}").ToList();
        var s_Common = typeof(IAsset).Assembly.GetTypes().Where(p_Type => p_Type.IsEnum && s_PerEngine.All(p_Own => p_Own.Name != p_Type.Name)).ToList();
        Assert.NotEmpty(s_PerEngine);

        var s_Checked = 0;
        foreach (var s_Enum in s_PerEngine.Concat(s_Common))
        {
            if (Game(p_Game).GetType($"Rime.Serialization.{p_Game}.{s_Enum.Name}") is not { IsEnum: true } s_Own)
                continue;

            foreach (var s_Name in Enum.GetNames(s_Enum).Where(p_Name => !p_Name.EndsWith("Count", StringComparison.Ordinal)))
            {
                if (!Enum.TryParse(s_Own, s_Name, true, out var s_Value))
                    continue;

                Assert.True(Convert.ToInt64(s_Value) == Convert.ToInt64(Enum.Parse(s_Enum, s_Name)), $"{s_Enum.FullName}.{s_Name} is not {p_Game}'s.");
                ++s_Checked;
            }
        }

        Assert.True(s_Checked > 1000, $"Only {s_Checked} values were compared.");
    }

    /// <summary>Games derive some classes from different bases; "is" has to say what the class is in its own game.</summary>
    [Theory, MemberData(nameof(AllGames))]
    public void AnObject_IsOnlyWhatItIsInItsGame(string p_Game)
    {
        var s_Types = Game(p_Game).GetExportedTypes().Where(p_Type => p_Type.IsClass).ToDictionary(p_Type => p_Type.Name);

        Assert.Empty(s_Types.Values.SelectMany(p_Type => p_Type.GetInterfaces()
            .Where(p_Interface => p_Interface.Assembly == typeof(IAsset).Assembly && s_Types.TryGetValue(p_Interface.Name[1..], out var s_Class) && !s_Class.IsAssignableFrom(p_Type))
            .Select(p_Interface => $"{p_Type.Name} is no {p_Interface.Name}")));
    }

    [Theory, MemberData(nameof(AllGames))]
    public void ASharedStruct_BecomesTheGamesOwn(string p_Game)
    {
        var s_Entity = GameTypes.In(Game(p_Game)).Create<IReferenceObjectData>();
        s_Entity.BlueprintTransform = new LinearTransform { right = new Vec3 { x = 1, y = 2, z = 3 }, trans = new Vec3 { z = 4 } };

        Assert.Equal(Game(p_Game), s_Entity.BlueprintTransform.GetType().Assembly);
        Assert.Equal(Game(p_Game), s_Entity.BlueprintTransform.right.GetType().Assembly);
        Assert.Equal((1f, 2f, 3f, 4f), (s_Entity.BlueprintTransform.right.x, s_Entity.BlueprintTransform.right.y, s_Entity.BlueprintTransform.right.z, s_Entity.BlueprintTransform.trans.z));
    }

    [Theory, MemberData(nameof(AllGames))]
    public void ASharedReference_BecomesTheGamesOwn(string p_Game)
    {
        var s_Partition = new GUID(Guid.NewGuid().ToString());
        var s_Id = new DataContainerId.Guid(new GUID(Guid.NewGuid().ToString()));
        var s_Entity = GameTypes.In(Game(p_Game)).Create<IReferenceObjectData>();
        s_Entity.Blueprint = new SharedRef<IBlueprint>(s_Partition, s_Id);

        Assert.Equal(Game(p_Game), s_Entity.Blueprint.GetType().GetGenericArguments().Single().Assembly);
        Assert.Equal((s_Partition, (DataContainerId)s_Id), (s_Entity.Blueprint.PartitionGuid, s_Entity.Blueprint.InstanceId));
    }

    [Theory, MemberData(nameof(AllGames))]
    public void SettingAList_LeavesTheOldOneAsItWas(string p_Game)
    {
        var s_Types = GameTypes.In(Game(p_Game));
        var s_Prefab = s_Types.Create<IPrefabBlueprint>();
        s_Prefab.EventConnections.Add(s_Types.Create<IEventConnection>());
        s_Prefab.Objects.Add(new SharedRef<IGameObjectData>());
        var (s_Connections, s_Objects) = (s_Prefab.EventConnections, s_Prefab.Objects);

        s_Prefab.EventConnections = [];
        s_Prefab.Objects = [];

        Assert.Equal((1, 1), (s_Connections.Count, s_Objects.Count));
        Assert.Equal((0, 0), (s_Prefab.EventConnections.Count, s_Prefab.Objects.Count));
    }

    [Fact]
    public void RemoveAll_ChangesTheGamesList()
    {
        IList<int> s_List = new List<int> { 1, 2, 3, 4 };
        Assert.Equal(2, s_List.RemoveAll(p_Value => p_Value % 2 == 0));
        Assert.Equal([1, 3], s_List);
    }
}
