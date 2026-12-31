using System;
using System.Collections.Generic;
using System.Linq;
using Rime.Serialization.Warsaw;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;
using Xunit;
using Bf4 = RimeLib.Serialization.Frostbite2_0.Ebx.DatabasePartition;
using Venice = Rime.Serialization.Venice;
using Warsaw = Rime.Serialization.Warsaw;

namespace RimeLib.Tests.Serialization;

/// <summary>What Frostbite 2013.2 packs tighter or keeps elsewhere in its sounds, put where Frostbite 2 reads it.</summary>
public class SoundConversionTest
{
    private static readonly GUID s_PatchPartition = new("11111111-2222-3333-4444-555555555555");
    private static readonly GUID s_ConfigurationPartition = new("11111111-2222-3333-4444-666666666666");
    private static readonly GUID s_Master = new("1df3d4c0-835e-4b6c-96dd-b72fc098d9e6");
    private static readonly GUID s_MixerSystem = new("4705f56e-73e8-11df-b364-a6a8deb4f741");
    private static readonly DataContainerId s_GameMixMain = new DataContainerId.Guid(new GUID("96df4bbd-5190-42e1-b346-6c2097bb0526"));
    private static readonly DataContainerId s_Ambients = new DataContainerId.Guid(new GUID("192de6a1-a06f-4ad2-811b-a3b7e64a39f0"));
    private static readonly DataContainerId s_AmbientSpots = new DataContainerId.Guid(new GUID("e1147279-c5e7-4532-b881-9d07dba9bdcd"));

    private static readonly GUID s_AudioSystem = new("0ddf7c04-9ea3-11dd-8413-9752fc5e9f27");
    private static readonly string[] s_Scopes = ["Explosion_Scope", "Explosion_Vehicles_Scope", "Ambient_Object, Latest 1", "Ambient_Events", "Fire_Medium_Scope", "Vehicle_Engine", "______a"];
    private static readonly string[] s_TargetScopes = ["AI_Vehicles", "Ambient Effect Static", "Ambient Object", "Explosion_Scope", "Fire_Small_Scope", "Fire_Big_Scope"];

    private static DataContainerId Id(int p_Id) => new DataContainerId.Guid(new GUID(new Guid(p_Id, 0, 0, new byte[8])));

    private static Bf4 Partition(GUID p_Guid, params DataContainerBase[] p_Instances)
    {
        var s_Partition = new Bf4 { Name = "sound/test", PartitionGuid = p_Guid, PrimaryInstanceGuid = ((DataContainerId.Guid)p_Instances[0].InstanceId).Id };
        foreach (var s_Instance in p_Instances)
            s_Partition.InstanceMap.Add(s_Instance.InstanceId, s_Instance);
        return s_Partition;
    }

    /// <summary>A patch whose sampler's voice sends to another, which plays out on a bus of the master patch.</summary>
    private static Bf4 Patch()
    {
        var s_Patch = new SoundPatchAsset { InstanceId = Id(1), Name = "Sound/Test" };
        var s_Graph = new SoundGraphData { InstanceId = Id(2), ValueCount = 8 };
        var s_Sampler = new SamplerNodeData { InstanceId = Id(3), Pitch = new AudioGraphNodePort { IsConnected = true, UnconnectedValue = 0.6f, ValueIndex = 4 } };
        var s_Filter = new HighPassIir2NodeData { InstanceId = Id(4) };
        var s_Output = new ConeOutputNodeData { InstanceId = Id(5), MinDistance = 1 };
        s_Output.MainSend.SetValue(s_Master, s_GameMixMain);
        s_Output.MixGroup.SetValue(s_MixerSystem, s_AmbientSpots);
        var s_Late = new AudioGraphParameter { InstanceId = Id(6), NameHash = 900 };
        var s_Early = new AudioGraphParameter { InstanceId = Id(7), NameHash = 100 };

        s_Patch.Graph.SetValue(s_PatchPartition, s_Graph.InstanceId);
        s_Patch.OutputNodes.AddRef(new CtrRefBase(s_PatchPartition, s_Output.InstanceId));
        foreach (var s_Node in new DataContainerBase[] { s_Sampler, s_Filter, s_Output })
            s_Graph.Nodes.AddRef(new CtrRefBase(s_PatchPartition, s_Node.InstanceId));
        s_Graph.PublicParameters.AddRef(new CtrRefBase(s_PatchPartition, s_Late.InstanceId));
        s_Graph.PublicParameters.Add(new CtrRef<AudioGraphParameter>());
        s_Graph.PublicParameters.AddRef(new CtrRefBase(s_PatchPartition, s_Early.InstanceId));

        // The first voice gets the second's signal.
        s_Graph.Info.Voices.Add(new SoundGraphVoiceInfo { Plugins = [new SoundGraphPluginInfo(), new SoundGraphPluginInfo { ConnectionIndex = 2 }] });
        s_Graph.Info.Voices.Add(new SoundGraphVoiceInfo { Plugins = [new SoundGraphPluginInfo { ConnectionIndex = 1 }] });
        s_Graph.Info.Connections.Add(new SoundGraphPluginConnection { ConnectionType = SoundGraphPluginConnectionType.SoundGraphPluginConnectionType_Signal, VoiceIndex = 0 });
        var s_Bus = new SoundGraphPluginConnection { ConnectionType = SoundGraphPluginConnectionType.SoundGraphPluginConnectionType_Bus };
        s_Bus.Bus.SetValue(s_Master, s_GameMixMain);
        s_Graph.Info.Connections.Add(s_Bus);
        s_Graph.Info.LinkedPluginAttributes.Add(new SoundGraphLinkedPluginAttribute { NodeIndexAndFlags = 0x4001, PluginIndex = 1, ValueIndex = 5, UnconnectedValue = 24000 });
        s_Graph.Info.LinkedPluginAttributes.Add(new SoundGraphLinkedPluginAttribute { NodeIndexAndFlags = 0x8002, VoiceIndex = 1, AttributeIndex = 1 });
        return Partition(s_PatchPartition, s_Patch, s_Graph, s_Sampler, s_Filter, s_Output, s_Late, s_Early);
    }

    private static PartitionConversion Conversion() => PartitionConversion.Between(EngineType.Frostbite2013_2, EngineType.Frostbite2_0);

    private static readonly GUID s_TargetMaster = new("99999999-2222-3333-4444-555555555555");

    /// <summary>A conversion between games that both have a master patch and a mixer system, with ids of their own and in other folders.</summary>
    private static PartitionConversion BetweenGames()
    {
        Bf4 Held(string p_Name, GUID p_Guid, params DataContainerBase[] p_Instances)
        {
            var s_Held = Partition(p_Guid, p_Instances);
            s_Held.Name = p_Name;
            return s_Held;
        }
        GameContent Game(params Bf4[] p_Partitions) => new(p_Partitions.Select(p_P => p_P.Name), p_Name => p_Partitions.Single(p_P => p_P.Name == p_Name), _ => null);

        return PartitionConversion.Between(EngineType.Frostbite2013_2, EngineType.Frostbite2_0,
            Game(Held("dlc/sound/master", s_Master, new SoundMasterPatchAsset { InstanceId = Id(1), Name = "Sound/Master" }, new BusNodeData { InstanceId = s_GameMixMain, BusName = "GameMixMain" }),
                Held("dlc/sound/mixersystem", s_MixerSystem, new MixerSystemAsset { InstanceId = Id(1) }, new MixGroup { InstanceId = s_AmbientSpots, Name = "AmbientSpots", GroupIndex = 2, ParentGroupIndex = 1 },
                    new MixGroup { InstanceId = Id(11), Name = "AmbientExtras", GroupIndex = 1, ParentGroupIndex = 0 }, new MixGroup { InstanceId = Id(12), Name = "Ambients", GroupIndex = 0, ParentGroupIndex = 65535 },
                    new MixGroup { InstanceId = Id(13), Name = "Alone", GroupIndex = 3, ParentGroupIndex = 3 }),
                Held("sound/audiosystem", s_AudioSystem, [new AudioSystemAsset { InstanceId = Id(1) }, .. s_Scopes.Select((p_N, p_I) => new SoundScopeData { InstanceId = Id(20 + p_I), Name = p_N })])),
            Game(Held("sound/master", s_TargetMaster, new Venice.SoundMasterPatchAsset { InstanceId = Id(2), Name = "Sound/Master" },
                    new Venice.BusNodeData { InstanceId = new DataContainerId.Guid(new GUID("b735bfcd-0afb-4210-8ca2-6f9c61989002")), BusName = "GameMixMain" }),
                // Another partition of the name that is not the same thing.
                Held("ui/master", new GUID("99999999-2222-3333-4444-666666666666"), new Venice.SoundPatchAsset { InstanceId = Id(3), Name = "UI/Master" }),
                Held("sound/mixersystem", s_MixerSystem, new Venice.MixerSystemAsset { InstanceId = Id(1) }, new Venice.MixGroup { InstanceId = s_Ambients, Name = "Ambients" }),
                Held("sound/audiosystem", s_AudioSystem, [new Venice.AudioSystemAsset { InstanceId = Id(1) }, .. s_TargetScopes.Select((p_N, p_I) => new Venice.SoundScopeData { InstanceId = Id(40 + p_I), Name = p_N })])));
    }

    private static T Of<T>(DatabasePartitionBase p_Partition) => p_Partition.Instances.OfType<T>().Single();

    private static GUID Instance(CtrRefBase p_Ref) => Assert.IsType<DataContainerId.Guid>(p_Ref.InstanceId).Id;

    [Fact]
    public void UnpacksAGraphsVoicesAndLinkedAttributes()
    {
        var s_Info = Of<Venice.SoundGraphData>(Conversion().Convert(Patch())).Info;

        Assert.Equal(new[] { 1, 0 }, s_Info.Voices.Select(p_V => (int)p_V.ProcessingStage));
        Assert.Equal(Venice.SoundGraphPluginConnectionType.SoundGraphPluginConnectionType_Voice, s_Info.Connections[0].ConnectionType);

        var (s_First, s_Second) = (s_Info.LinkedPluginAttributes[0], s_Info.LinkedPluginAttributes[1]);
        Assert.Equal(Id(4), s_First.Node.InstanceId);
        Assert.Equal((true, 0, 1), (s_First.Plugin.IsValid, (int)s_First.Plugin.VoiceIndex, (int)s_First.Plugin.PluginIndex));
        Assert.Equal((true, (ushort)5, 24000f, false), (s_First.Port.IsConnected, s_First.Port.ValueIndex, s_First.Port.UnconnectedValue, s_First.AllowExtremeValues));
        Assert.Equal(Id(5), s_Second.Node.InstanceId);
        Assert.Equal((false, 1, true), (s_Second.Port.IsConnected, (int)s_Second.AttributeIndex, s_Second.AllowExtremeValues));
    }

    [Fact]
    public void ListsPublicParametersByHashWithoutHoles()
    {
        var s_Graph = Of<Venice.SoundGraphData>(Conversion().Convert(Patch()));

        Assert.Equal(new[] { Id(7), Id(6) }, s_Graph.PublicParameters.Select(p_P => p_P.InstanceId));
    }

    [Fact]
    public void ScalesAConnectedPitchByTheBasePitch()
    {
        var s_Source = Patch();
        var s_Connected = Of<Venice.SamplerNodeData>(Conversion().Convert(s_Source));
        Assert.Equal((0.6f, 1f, (ushort)4), (s_Connected.BasePitch, s_Connected.Pitch.UnconnectedValue, s_Connected.Pitch.ValueIndex));

        Of<SamplerNodeData>(s_Source).Pitch = new AudioGraphNodePort { UnconnectedValue = 0.9f };
        var s_Set = Of<Venice.SamplerNodeData>(Conversion().Convert(s_Source));
        Assert.Equal((1f, 0.9f), (s_Set.BasePitch, s_Set.Pitch.UnconnectedValue));
    }

    [Fact]
    public void PlaysOnTheTargetsBusesAndInItsMixGroups()
    {
        var s_Conversion = BetweenGames();
        Assert.Equal((s_TargetMaster, ((DataContainerId.Guid)Id(2)).Id), s_Conversion.Equivalents[(s_Master, ((DataContainerId.Guid)Id(1)).Id)]);

        var s_Partition = s_Conversion.Convert(Patch());

        var s_Bus = new GUID("b735bfcd-0afb-4210-8ca2-6f9c61989002");
        Assert.Equal(s_Bus, Instance(Of<Venice.ConeOutputNodeData>(s_Partition).MainSend));
        Assert.Equal(s_Bus, Instance(Of<Venice.SoundGraphData>(s_Partition).Info.Connections[1].Bus));
        // Frostbite 2 has no group for ambient spots.
        Assert.Equal(s_Ambients, Of<Venice.SoundPatchAsset>(s_Partition).MixGroup.InstanceId);
    }

    /// <summary>A group goes to the closest above it that the target has, past one it has not; one below nothing known goes nowhere.</summary>
    [Fact]
    public void TakesAGroupTheTargetHasNotForTheOneAboveIt()
    {
        var s_Equivalents = BetweenGames().Equivalents;
        foreach (var s_Group in new[] { s_AmbientSpots, Id(11), Id(12) })
            Assert.Equal((s_MixerSystem, ((DataContainerId.Guid)s_Ambients).Id), s_Equivalents[(s_MixerSystem, ((DataContainerId.Guid)s_Group).Id)]);
        Assert.DoesNotContain((s_MixerSystem, ((DataContainerId.Guid)Id(13)).Id), s_Equivalents.Keys);
    }

    [Theory]
    [InlineData("Explosion_Scope", "Explosion_Scope")]
    [InlineData("Explosion_Vehicles_Scope", "Explosion_Scope")]
    [InlineData("Ambient_Object, Latest 1", "Ambient Object")]
    [InlineData("Ambient_Events", "Ambient Object")]
    [InlineData("Fire_Medium_Scope", "Fire_Big_Scope")]
    [InlineData("Vehicle_Engine", null)]
    [InlineData("______a", null)]
    public void TakesAScopeTheTargetHasNotForTheOneNamedMostAlike(string p_Scope, string? p_Target)
    {
        var s_Found = BetweenGames().Equivalents.GetValueOrDefault((s_AudioSystem, ((DataContainerId.Guid)Id(20 + Array.IndexOf(s_Scopes, p_Scope))).Id));
        Assert.Equal(p_Target == null ? default : (s_AudioSystem, ((DataContainerId.Guid)Id(40 + Array.IndexOf(s_TargetScopes, p_Target))).Id), s_Found);
    }

    /// <summary>A configuration of the patch with a wave, and where p_Changes another distance of its output.</summary>
    private static Bf4 Configuration(bool p_Changes)
    {
        var s_Asset = new SoundPatchConfigurationAsset { InstanceId = Id(1), Name = "Sound/Test_Configured" };
        s_Asset.Sound.SetValue(s_PatchPartition, Id(1));
        var s_Wave = new AudioGraphAssetParameterConfigData { InstanceId = Id(2), NameHash = 5 };
        s_Wave.Asset.SetValue(new GUID("11111111-2222-3333-4444-777777777777"), Id(1));
        var s_Value = new AudioGraphValueParameterConfigData { InstanceId = Id(3), NameHash = 6, Value = 2.5f };
        s_Asset.ParameterConfigs.AddRef(new CtrRefBase(s_ConfigurationPartition, s_Wave.InstanceId));
        s_Asset.ParameterConfigs.AddRef(new CtrRefBase(s_ConfigurationPartition, s_Value.InstanceId));
        var s_Output = new ConeOutputNodeConfigData { InstanceId = Id(4), MinDistance = 7 };
        s_Output.Node.SetValue(s_PatchPartition, Id(5));
        if (p_Changes)
            s_Asset.NodeConfigs.AddRef(new CtrRefBase(s_ConfigurationPartition, s_Output.InstanceId));
        return Partition(s_ConfigurationPartition, s_Asset, s_Wave, s_Value, s_Output);
    }

    [Fact]
    public void SetsAPatchsParametersByItsConfiguration()
    {
        var s_Partition = Conversion().Convert(Configuration(false));

        var s_Asset = Assert.IsType<Venice.SoundPatchConfigurationAsset>(s_Partition.PrimaryInstance);
        Assert.Equal(s_PatchPartition, s_Asset.Sound.PartitionGuid);
        Assert.Equal(new[] { Id(2), Id(3) }, s_Asset.Entries.Select(p_E => p_E.InstanceId));
        Assert.Equal((5u, Id(1)), (Of<Venice.SoundPatchConfigurationAssetEntry>(s_Partition).NameHash, Of<Venice.SoundPatchConfigurationAssetEntry>(s_Partition).Value.InstanceId));
        Assert.Equal((6u, 2.5f), (Of<Venice.SoundPatchConfigurationParameterEntry>(s_Partition).NameHash, Of<Venice.SoundPatchConfigurationParameterEntry>(s_Partition).Value));
        Assert.Empty(s_Partition.Instances.OfType<Venice.SoundPatchAsset>());
    }

    [Fact]
    public void GivesAConfigurationThatChangesNodesAPatchOfItsOwn()
    {
        var s_Source = Patch();
        var s_Conversion = BetweenGames();
        s_Conversion.SourcePartitions = p_Guid => p_Guid == s_PatchPartition ? s_Source : null;

        var s_Partition = s_Conversion.Convert(Configuration(true));

        var s_Patch = Of<Venice.SoundPatchAsset>(s_Partition);
        var s_Output = Of<Venice.ConeOutputNodeData>(s_Partition);
        Assert.Equal((s_ConfigurationPartition, s_Patch.InstanceId), (((Venice.SoundPatchConfigurationAsset)s_Partition.PrimaryInstance).Sound.PartitionGuid, ((Venice.SoundPatchConfigurationAsset)s_Partition.PrimaryInstance).Sound.InstanceId));
        Assert.Equal(7, s_Output.MinDistance);
        Assert.Equal(s_Output.InstanceId, Assert.Single(s_Patch.OutputNodes).InstanceId);
        Assert.Equal(Of<Venice.SoundGraphData>(s_Partition).InstanceId, s_Patch.Graph.InstanceId);
        // The configuration names no mix group, which leaves the patch its own.
        Assert.Equal(s_Ambients, s_Patch.MixGroup.InstanceId);
        Assert.Equal(1, Of<ConeOutputNodeData>(s_Source).MinDistance);
        Assert.All(s_Partition.Instances.SelectMany(PartitionConversion.References).Where(p_R => p_R.PartitionGuid == s_ConfigurationPartition),
            p_R => Assert.Contains(s_Partition.Instances, p_I => Equals(p_I.InstanceId, p_R.InstanceId)));
    }

    [Fact]
    public void ObstructsAPlacedSoundByNoObject()
    {
        var s_Sound = new Warsaw.SoundEntityData { InstanceId = Id(1) };

        Assert.Equal(-1, Of<Venice.SoundEntityData>(Conversion().Convert(Partition(s_PatchPartition, s_Sound))).ObstructionHandle);
    }
}
