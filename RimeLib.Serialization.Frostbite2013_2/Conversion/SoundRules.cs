using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Rime.Serialization.Types;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Attributes;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Shared;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>
/// What sounds become in Frostbite 2, whose engine reads the same graphs, plugins and wave data:
/// the parts this engine packs tighter, or keeps with another object, put back.
/// </summary>
internal static class SoundRules
{
    /// <summary>The bits of a linked attribute's node field that are not the index of its node.</summary>
    private const ushort c_Connected = 0x4000, c_AllowExtremeValues = 0x8000;

    public static Conversion.ConversionRules ToFrostbite2 { get; } = new()
    {
        Types = new Dictionary<string, string>
        {
            ["AudioGraphValueParameterConfigData"] = "SoundPatchConfigurationParameterEntry",
            ["AudioGraphAssetParameterConfigData"] = "SoundPatchConfigurationAssetEntry",
        },
        Added = ConfiguredPatches,
        Fields = new Dictionary<(string, string), FieldSource>
        {
            [("SoundGraphData", "Info")] = new("", p_Graph => Info((ISoundGraphData)p_Graph)) { Reads = ["Info"] },
            // A sampler scales a connected pitch by its base pitch, which is the port's own value here.
            [("SamplerNodeData", "BasePitch")] = new("Pitch", p_Pitch => p_Pitch is IAudioGraphNodePort { IsConnected: true } s_Port ? s_Port.UnconnectedValue : 1f),
            [("SamplerNodeData", "Pitch")] = new("Pitch", p_Pitch => p_Pitch is IAudioGraphNodePort { IsConnected: true } s_Port
                ? GameTypes.Of(s_Port).Create<IAudioGraphNodePort>(p_New => { p_New.UnconnectedValue = 1f; p_New.ValueIndex = s_Port.ValueIndex; p_New.IsConnected = true; })
                : p_Pitch),
            // Frostbite 2 mixes a patch in one group; a patch's outputs are all in the same here.
            [("SoundPatchAsset", "MixGroup")] = new("OutputNodes.0.MixGroup"),
            [("SoundPatchConfigurationAsset", "Sound")] = new("", p_Configuration => Configured((ISoundPatchConfigurationAsset)p_Configuration))
            {
                Reads = ["Sound", "NodeConfigs"],
            },
            [("SoundPatchConfigurationAsset", "Entries")] = new("ParameterConfigs"),
            [("AudioGraphAssetParameterConfigData", "Value")] = new("Asset"),
            // Obstructed by no object of its own, as every sound Frostbite 2 ships.
            [("SoundEntityData", "ObstructionHandle")] = new("", _ => -1),
            [("SoundWaveAsset", "Variations")] = new("", p_Wave => Variations((ISoundWaveAsset)p_Wave))
            {
                Reads = ["RuntimeVariations", "Segments", "Subtitles"],
            },
            // Set exactly where the variation's segments have seek tables, in both engines.
            [("SoundWaveVariation", "SeekTablesSize")] = new("PersistentDataSize"),
        },
        EnumValues = new Dictionary<(string, string), string>
        {
            [("SoundWaveVariationSelection", "SoundWaveVariationSelection_Sequential")] = "SwvsSequential",
            [("SoundWaveVariationSelection", "SoundWaveVariationSelection_Random")] = "SwvsRandom",
            // The value between Unconnected and Bus in both engines.
            [("SoundGraphPluginConnectionType", "SoundGraphPluginConnectionType_Signal")] = "SoundGraphPluginConnectionType_Voice",
        },
        Unwrap = new Dictionary<string, string> { ["AudioGraphNodePort"] = "UnconnectedValue" },
    };

    /// <summary>
    /// A sound wave's variations, each with its range of the wave's segments and subtitles, as
    /// Frostbite 2 has them.
    /// </summary>
    private static List<ISoundWaveVariation> Variations(ISoundWaveAsset p_Wave) => p_Wave.RuntimeVariations.Select(p_Variation =>
    {
        var s_Variation = GameTypes.Of(p_Wave).Create<ISoundWaveVariation>();
        s_Variation.Segments = p_Wave.Segments.Skip(p_Variation.FirstSegmentIndex).Take(p_Variation.SegmentCount).ToList();
        s_Variation.Subtitles = p_Wave.Subtitles.Skip(p_Variation.FirstSubtitleIndex).Take(p_Variation.SubtitleCount).ToList();
        s_Variation.PersistentDataSize = p_Variation.PersistentDataSize;
        s_Variation.ChunkIndex = p_Variation.ChunkIndex;
        s_Variation.FirstLoopSegmentIndex = p_Variation.FirstLoopSegmentIndex;
        s_Variation.LastLoopSegmentIndex = p_Variation.LastLoopSegmentIndex;
        return s_Variation;
    }).ToList();

    /// <summary>
    /// The graph's voices and plugins as Frostbite 2 has them: a voice says in which stage it is
    /// mixed, one after the last voice it gets signal from, and a linked attribute refers to its
    /// node and has a port of its own.
    /// </summary>
    private static GraphInfo Info(ISoundGraphData p_Graph)
    {
        var s_Types = GameTypes.Of(p_Graph);
        var s_Info = p_Graph.Info;
        var s_Stages = new int?[s_Info.Voices.Count];

        int Stage(int p_Voice, int p_Depth)
        {
            if (p_Depth > s_Stages.Length)
                throw new System.IO.InvalidDataException("the graph's voices send to each other in a circle");
            return s_Stages[p_Voice] ??= Enumerable.Range(0, s_Stages.Length)
                .Where(p_From => s_Info.Voices[p_From].Plugins.Any(p_P => p_P.ConnectionIndex > 0
                    && s_Info.Connections[p_P.ConnectionIndex - 1] is { ConnectionType: SoundGraphPluginConnectionType.SoundGraphPluginConnectionType_Signal } s_To
                    && s_To.VoiceIndex == p_Voice))
                .Select(p_From => Stage(p_From, p_Depth + 1) + 1).DefaultIfEmpty(0).Max();
        }

        return new GraphInfo
        {
            Voices = s_Info.Voices.Select((p_V, i) => new Voice { Plugins = p_V.Plugins.ToList(), ProcessingStage = Stage(i, 0) }).ToList(),
            LinkedPluginAttributes = s_Info.LinkedPluginAttributes.Select(p_A => new LinkedAttribute
            {
                Plugin = s_Types.Create<ISoundGraphPluginRef>(p_New => { p_New.IsValid = true; p_New.VoiceIndex = p_A.VoiceIndex; p_New.PluginIndex = p_A.PluginIndex; }),
                Node = p_Graph.Nodes[p_A.NodeIndexAndFlags & ~(c_Connected | c_AllowExtremeValues)],
                Port = s_Types.Create<IAudioGraphNodePort>(p_New =>
                {
                    p_New.UnconnectedValue = p_A.UnconnectedValue;
                    p_New.ValueIndex = p_A.ValueIndex;
                    p_New.IsConnected = (p_A.NodeIndexAndFlags & c_Connected) != 0;
                }),
                AttributeIndex = checked((byte)p_A.AttributeIndex),
                AllowExtremeValues = (p_A.NodeIndexAndFlags & c_AllowExtremeValues) != 0,
            }).ToList(),
            Connections = s_Info.Connections.ToList(),
            ConstructParams = s_Info.ConstructParams.ToList(),
            PluginsParamCount = s_Info.PluginsParamCount,
            PluginCount = s_Info.PluginCount,
        };
    }

    /// <summary>The patch a configuration plays: its own copy of it (<see cref="ConfiguredPatches"/>) where it changes nodes.</summary>
    private static ICtrRef<ISoundPatchAsset> Configured(ISoundPatchConfigurationAsset p_Configuration) =>
        p_Configuration.NodeConfigs.FirstOrDefault(p_C => !p_C.IsNull()) is { } s_Config && !p_Configuration.Sound.IsNull()
            ? new SharedRef<ISoundPatchAsset>(s_Config.PartitionGuid, new DataContainerId.Guid(CopyId(s_Config.PartitionGuid, (CtrRefBase)p_Configuration.Sound)))
            : new SharedRef<ISoundPatchAsset>((CtrRefBase)p_Configuration.Sound);

    private static GUID CopyId(GUID p_Partition, CtrRefBase p_Copied) =>
        PartitionConversion.Derived(p_Partition, $"copy/{PartitionConversion.InstanceGuid(p_Copied.PartitionGuid, p_Copied.InstanceId)}");

    /// <summary>
    /// A copy of the patch each configuration changes nodes of, with its changes: Frostbite 2's
    /// configurations set a patch's parameters only. The configuration's partition gets the copy.
    /// </summary>
    public static IEnumerable<DataContainerBase> ConfiguredPatches(DatabasePartitionBase p_Partition, Func<GUID, DatabasePartitionBase?> p_Partitions)
    {
        foreach (var s_Configuration in p_Partition.Instances.OfType<ISoundPatchConfigurationAsset>())
        {
            var s_Configs = p_Partition.Instances.OfType<IAudioGraphNodeConfigData>()
                .Where(p_C => s_Configuration.NodeConfigs.Any(p_R => Equals(p_R.InstanceId, ((DataContainerBase)p_C).InstanceId))).ToList();
            if (s_Configs.Count == 0 || s_Configuration.Sound.IsNull() || p_Partitions(s_Configuration.Sound.PartitionGuid) is not { } s_Patch)
                continue;

            foreach (var s_Instance in s_Patch.Instances)
            {
                var s_Copy = (DataContainerBase)Copy(s_Instance, p_Ref => p_Ref.PartitionGuid == s_Patch.PartitionGuid
                    ? new(p_Partition.PartitionGuid, new DataContainerId.Guid(CopyId(p_Partition.PartitionGuid, p_Ref)))
                    : new(p_Ref.PartitionGuid, p_Ref.InstanceId));
                s_Copy.InstanceId = new DataContainerId.Guid(CopyId(p_Partition.PartitionGuid, new(s_Patch.PartitionGuid, s_Instance.InstanceId)));
                foreach (var s_Config in s_Configs.Where(p_C => p_C.Node.PartitionGuid == s_Patch.PartitionGuid && Equals(p_C.Node.InstanceId, s_Instance.InstanceId)))
                foreach (var s_Field in EbxFields(s_Config.GetType()).Where(p_F => p_F.Name != nameof(s_Config.Node)))
                {
                    // A configuration without a mix group leaves the patch its own.
                    var s_Value = s_Field.GetValue(s_Config);
                    if (s_Value is CtrRefBase s_Ref && s_Ref.IsNull())
                        continue;
                    s_Copy.GetType().GetProperty(s_Field.Name)?.SetValue(s_Copy, s_Value);
                }
                yield return s_Copy;
            }
        }
    }

    private static object Copy(object p_Object, Func<CtrRefBase, CtrRefBase> p_References)
    {
        var s_Copy = Activator.CreateInstance(p_Object.GetType())!;
        foreach (var s_Field in EbxFields(p_Object.GetType()))
            s_Field.SetValue(s_Copy, Value(s_Field.GetValue(p_Object)));
        return s_Copy;

        object? Value(object? p_Value)
        {
            switch (p_Value)
            {
                case CtrRefBase s_Ref:
                    var s_To = (CtrRefBase)Activator.CreateInstance(s_Ref.GetType())!;
                    if (!s_Ref.IsNull())
                        s_To.SetValue(p_References(s_Ref));
                    return s_To;
                case IList s_List:
                    var s_Items = (IList)Activator.CreateInstance(s_List.GetType())!;
                    foreach (var s_Item in s_List)
                        s_Items.Add(Value(s_Item));
                    return s_Items;
                case EbxSerializable:
                    return Copy(p_Value, p_References);
                default:
                    return p_Value;
            }
        }
    }

    private static IEnumerable<PropertyInfo> EbxFields(Type p_Type) =>
        p_Type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(p_P => p_P.GetCustomAttribute<ContainerFieldAttribute>() != null);

    private sealed class GraphInfo : EbxSerializable
    {
        [ContainerField(0)] public List<Voice> Voices { get; set; } = new();
        [ContainerField(0)] public List<LinkedAttribute> LinkedPluginAttributes { get; set; } = new();
        [ContainerField(0)] public List<ISoundGraphPluginConnection> Connections { get; set; } = new();
        [ContainerField(0)] public List<ISoundGraphPluginConstructParam> ConstructParams { get; set; } = new();
        [ContainerField(0)] public uint PluginsParamCount { get; set; }
        [ContainerField(0)] public uint PluginCount { get; set; }
    }

    private sealed class Voice : EbxSerializable
    {
        [ContainerField(0)] public List<ISoundGraphPluginInfo> Plugins { get; set; } = new();
        [ContainerField(0)] public int ProcessingStage { get; set; }
    }

    private sealed class LinkedAttribute : EbxSerializable
    {
        [ContainerField(0)] public ISoundGraphPluginRef? Plugin { get; set; }
        [ContainerField(0)] public ICtrRef<IAudioGraphNodeData>? Node { get; set; }
        [ContainerField(0)] public IAudioGraphNodePort? Port { get; set; }
        [ContainerField(0)] public byte AttributeIndex { get; set; }
        [ContainerField(0)] public bool AllowExtremeValues { get; set; }
    }
}
