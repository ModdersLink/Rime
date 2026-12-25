using System;
using System.Collections.Generic;
using System.Linq;
using fb;
using RimeLib.Cmd;
using RimeLib.Cmd.Commands.SbBuilding;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using Xunit;

namespace RimeLib.Tests.Cmd;

/// <summary>What <see cref="LevelCheck"/> finds wrong with small levels, and what a registry lists of them.</summary>
public class LevelCheckTest
{
    static LevelCheckTest() => RimeLib.Utils.AssemblyUtils.LoadEngine(EngineType.Frostbite2_0);

    private static DatabasePartitionBase Partition(string p_Name, params DataContainer[] p_Instances)
    {
        foreach (var s_Instance in p_Instances)
            s_Instance.InstanceId = new DataContainerId.Guid(new GUID(Guid.NewGuid()));
        return new EbxTypeLibrary().CreatePartition(p_Name, new GUID(Guid.NewGuid()), ((DataContainerId.Guid)p_Instances[0].InstanceId).Id, p_Instances);
    }

    private static CtrRef<T> To<T>(DatabasePartitionBase p_Partition, DataContainerBase? p_Instance = null) where T : DataContainer =>
        new(p_Partition.PartitionGuid, (p_Instance ?? p_Partition.PrimaryInstance).InstanceId);

    private static LevelCheck.Bundle Bundle(string p_Name, IReadOnlyList<DatabasePartitionBase> p_Partitions, params string[] p_Resources) =>
        new(p_Name, p_Partitions, p_Resources.ToDictionary(p_R => p_R, _ => new Func<(byte[], byte[]?)>(() => ([], null))));

    private static List<string> Faults(LevelCheck.Bundle p_Level, params LevelCheck.Bundle[] p_Worlds)
    {
        var s_Game = LevelPortReaderTest.Stub.Of<IEngineMounter>((p_Method, _) => p_Method.Name == nameof(IEngineMounter.GetEngineType) ? EngineType.Frostbite2_0 : null);
        return new LevelCheck(s_Game, LevelPortReaderTest.Stub.Of<IPartitionConverter>((_, _) => null)).Faults(p_Level, p_Worlds).ToList();
    }

    /// <summary>A tree of the level's bundle that a layer of a mode places: the mode's registry has to list the reference to it, and to the layer.</summary>
    [Fact]
    public void ListsWhatPlacesANetworkedObjectOfTheLevelsBundle()
    {
        var s_Tree = Partition("objects/tree", new ObjectBlueprint { Name = "objects/tree", NeedNetworkId = true });
        var s_Rock = Partition("objects/rock", new ObjectBlueprint { Name = "objects/rock" });
        var (s_Placed, s_Still) = (new ReferenceObjectData { Blueprint = To<Blueprint>(s_Tree) }, new ReferenceObjectData { Blueprint = To<Blueprint>(s_Rock) });
        var s_Part = new WorldPartData { Name = "levels/yard/layer" };
        var s_Layer = Partition("levels/yard/layer", s_Part, s_Placed, s_Still);
        s_Part.Objects.AddRange([To<GameObjectData>(s_Layer, s_Placed), To<GameObjectData>(s_Layer, s_Still)]);

        var s_World = new SubWorldData { Name = "levels/yard/mode" };
        var s_Reference = new WorldPartReferenceObjectData { Blueprint = To<Blueprint>(s_Layer) };
        var s_Registry = new RegistryContainer();
        var s_Mode = Partition("levels/yard/mode", s_World, s_Reference, s_Registry);
        s_World.Objects.Add(To<GameObjectData>(s_Mode, s_Reference));
        s_World.RegistryContainer = To<RegistryContainer>(s_Mode, s_Registry);

        var s_LevelRegistry = new RegistryContainer();
        var s_Level = Partition("levels/yard/yard", new LevelData { Name = "levels/yard/yard" }, s_LevelRegistry);
        s_LevelRegistry.BlueprintRegistry.Add(To<DataContainer>(s_Tree));
        var (s_Main, s_Sub) = (Bundle("yard", [s_Level, s_Tree, s_Rock]), Bundle("mode", [s_Mode, s_Layer]));

        Assert.Equal(["ReferenceObjectData", "SubWorldData", "WorldPartData", "WorldPartReferenceObjectData"], Faults(s_Main, s_Sub).Select(p_F => p_F.Split(' ')[2]).Order());

        DataContainerBase? Resolve(CtrRefBase p_Ref) => s_Main.Partitions.Concat(s_Sub.Partitions).FirstOrDefault(p_P => p_P.PartitionGuid.Equals(p_Ref.PartitionGuid))?.FindInstance(p_Ref.InstanceId);
        var s_Added = NetworkedObjects.Add(s_Registry, NetworkedObjects.Of(new RegistryRules(), s_Sub.Partitions, s_Main.Partitions, Resolve));
        Assert.Equal(new Dictionary<string, int> { ["BlueprintRegistry"] = 2, ["ReferenceObjectRegistry"] = 2 }, s_Added);
        Assert.Empty(Faults(s_Main, s_Sub));

        s_Registry.EntityRegistry.Add(new CtrRef<DataContainer>());
        Assert.Contains("EntityRegistry[0]", Assert.Single(Faults(s_Main, s_Sub)));
    }

    /// <summary>A lamp that breaks into another object and sparks: the server sends the object, and each client plays the sparks.</summary>
    [Fact]
    public void AnEffectThatABreakingObjectSpawnsIsInNoRegistry()
    {
        var s_Bulb = Partition("objects/bulb", new ObjectBlueprint { Name = "objects/bulb" });
        var s_Sparks = Partition("fx/sparks", new EffectBlueprint { Name = "fx/sparks" });
        var (s_Object, s_Effect) = (new ReferenceObjectData { Blueprint = To<Blueprint>(s_Bulb) }, new ReferenceObjectData { Blueprint = To<Blueprint>(s_Sparks) });
        var s_State = new HealthStateData();
        var s_Lamp = Partition("objects/lamp", new ObjectBlueprint { Name = "objects/lamp" }, s_State, s_Object, s_Effect);
        s_State.Objects.AddRange([To<GameObjectData>(s_Lamp, s_Object), To<GameObjectData>(s_Lamp, s_Effect)]);
        var s_Part = new PartComponentData();
        s_Part.HealthStates.Add(To<HealthStateData>(s_Lamp, s_State));
        var s_Model = new StaticModelEntityData();
        foreach (var s_Instance in new DataContainer[] { s_Part, s_Model })
            (s_Instance.InstanceId, s_Instance.Partition) = (new DataContainerId.Guid(new GUID(Guid.NewGuid())), s_Lamp);
        ((RimeLib.Serialization.Frostbite2_0.Ebx.DatabasePartition)s_Lamp).InstanceMap.Add(((DataContainerId.Guid)s_Part.InstanceId).Id, s_Part);
        ((RimeLib.Serialization.Frostbite2_0.Ebx.DatabasePartition)s_Lamp).InstanceMap.Add(((DataContainerId.Guid)s_Model.InstanceId).Id, s_Model);
        s_Model.Components.Add(To<GameObjectData>(s_Lamp, s_Part));
        ((ObjectBlueprint)s_Lamp.PrimaryInstance).Object = To<GameObjectData>(s_Lamp, s_Model);

        var s_World = new LevelData { Name = "levels/yard/yard" };
        var s_Placed = new ReferenceObjectData { Blueprint = To<Blueprint>(s_Lamp) };
        var s_Level = Partition("levels/yard/yard", s_World, s_Placed, new RegistryContainer());
        s_World.Objects.Add(To<GameObjectData>(s_Level, s_Placed));

        Assert.Contains($"{s_Object.InstanceId} is in no EntityRegistry", Assert.Single(Faults(Bundle("yard", [s_Level, s_Lamp, s_Bulb, s_Sparks]))));
    }

    /// <summary>Collision that no bundle loaded with it has: what stands on it would start without.</summary>
    [Fact]
    public void FindsAnAssetWithoutItsResource()
    {
        var s_Level = Partition("levels/yard/yard", new LevelData { Name = "levels/yard/yard" }, new RegistryContainer());
        var s_House = Partition("objects/house_physics", new HavokAsset { Name = "Objects/House_Physics" });
        var s_Main = Bundle("yard", [s_Level], "objects/house_physics");
        Assert.Empty(Faults(s_Main, Bundle("content", [s_House])));
        Assert.Contains("objects/house_physics", Assert.Single(Faults(s_Main with { Resources = Bundle("", []).Resources }, Bundle("content", [s_House]))));
    }

    /// <summary>The game copies the LOD group of each mesh it loads, so without it the level crashes.</summary>
    [Fact]
    public void FindsAMeshWithoutItsLodGroup()
    {
        var s_Level = Partition("levels/yard/yard", new LevelData { Name = "levels/yard/yard" }, new RegistryContainer());
        var s_Lods = Partition("lodgroups/small", new MeshLodGroup { Name = "LodGroups/Small" });
        var s_Asset = new RigidMeshAsset { Name = "objects/crate_mesh", LodGroup = To<MeshLodGroup>(s_Lods) };
        var s_Mesh = Partition("objects/crate_mesh", s_Asset);
        List<string> Lods(params DatabasePartitionBase[] p_InLevel) => Faults(Bundle("yard", [s_Level, .. p_InLevel]), Bundle("mode", [s_Mesh], "objects/crate_mesh")).FindAll(p_F => p_F.Contains("MESH"));

        Assert.Empty(Lods(s_Lods));
        Assert.Contains(s_Lods.PartitionGuid.ToString(), Assert.Single(Lods()));
        s_Asset.LodGroup = new CtrRef<MeshLodGroup>();
        Assert.Contains("MESH objects/crate_mesh without its LodGroup", Assert.Single(Lods(s_Lods)));
    }

    /// <summary>A sub-world with the level's sky and sun, which the level's content loads: without that nothing does, and the level has no light.</summary>
    [Fact]
    public void FindsASubWorldNothingLoadsAndALevelWithoutALook()
    {
        SubWorldReferenceObjectData Loads(string p_World) => new() { BundleName = p_World, IsWin32SubLevel = true, AutoLoad = true };
        var (s_Sky, s_Sun, s_Entity) = (new SkyComponentData(), new OutdoorLightComponentData(), new VisualEnvironmentEntityData());
        var s_Blueprint = new VisualEnvironmentBlueprint { Name = "levels/yard/look" };
        var s_Look = Partition("levels/yard/look", s_Blueprint, s_Entity, s_Sky, s_Sun);
        s_Blueprint.Object = To<GameObjectData>(s_Look, s_Entity);
        s_Entity.Components.AddRange([To<GameObjectData>(s_Look, s_Sky), To<GameObjectData>(s_Look, s_Sun)]);
        var s_Placed = new VisualEnvironmentReferenceObjectData { Blueprint = To<Blueprint>(s_Look) };
        var s_World = new SubWorldData { Name = "levels/yard/light" };
        var s_Lit = Partition("levels/yard/light", s_World, s_Placed);

        var (s_ToContent, s_ToLight) = (Loads("Levels/Yard/Content"), Loads("Levels/Yard/Light"));
        var s_Main = Bundle("Win32/Levels/Yard/Yard", [Partition("levels/yard/yard", new LevelData { Name = "levels/yard/yard" }, s_ToContent)]);
        var s_Content = Bundle("Win32/Levels/Yard/Content", [Partition("levels/yard/content", new SubWorldData { Name = "levels/yard/content" }, s_ToLight)]);
        var s_Light = Bundle("Win32/Levels/Yard/Light", [s_Lit, s_Look]);
        List<string> Found() => LevelCheck.WorldFaults(s_Main, [s_Content, s_Light]).ConvertAll(p_F => p_F.Split(' ')[1]);

        Assert.Empty(Found());
        s_ToLight.Excluded = true;
        Assert.Equal(["WORLD", "LOOK"], Found());
        (s_ToLight.Excluded, s_ToLight.AutoLoad) = (false, false);
        Assert.Equal(["LOOK"], Found());

        // One that logic fades in is no look the level always has.
        s_ToLight.AutoLoad = true;
        s_World.PropertyConnections.Add(new PropertyConnection { Target = To<DataContainer>(s_Lit, s_Placed), TargetFieldId = unchecked((int)RimeLib.Frostbite.Utils.HashQuick("Visibility")) });
        Assert.Equal(["LOOK"], Found());
    }

    /// <summary>Some levels have their sub-worlds in a folder named as the level is, in the level's.</summary>
    [Theory]
    [InlineData("Content", "Win32/Levels/BF4_Yard_CL/Content", "xp4/levels/yard/content")]
    [InlineData("Yard/Content", "Win32/Levels/BF4_Yard_CL/BF4_Yard_CL/Content", "xp4/levels/yard/yard/content")]
    public void NamesABundleOfTheInnerFolderAsTheTarget(string p_Name, string p_Bundle, string p_Partition)
    {
        var s_Port = new LevelPort { Source = "xp4/levels/yard/yard", Target = "Levels/BF4_Yard_CL/BF4_Yard_CL", Template = "levels/mp_dock/mp_dock" };
        s_Port.Bundles.Add(new LevelPort.BundlePort { Name = p_Name });
        var s_Step = Assert.Single(s_Port.Steps("out").OfType<ConvertBundleCommand>());
        Assert.Equal((p_Bundle, $"{p_Partition},{p_Partition}/meshvariationdb_win32"), (s_Step.Bundle, s_Step.Partitions));
    }
}
