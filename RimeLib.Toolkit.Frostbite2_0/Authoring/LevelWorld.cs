using System.Text;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Serialization.Shared;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <summary>A SubWorldData with objects as ReferenceObjectData. The identifiers derive from the name, so a new build keeps them.</summary>
public class LevelWorld : ILevelWorld
{
    private static readonly IContainerTypeResolver s_Types = GameTypes.Default(EngineType.Frostbite2_0);

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public DatabasePartitionBase ObjectRoot(string p_Name, IEnumerable<(DatabasePartitionBase Blueprint, DatabasePartitionBase? Variation)> p_Objects)
    {
        var s_Partition = new DatabasePartition { Name = p_Name, PartitionGuid = Derive(p_Name), PrimaryInstanceGuid = Derive(p_Name + "/root") };
        var s_Root = s_Types.CreateEmpty<ISubWorldData>(p_New => { ((DataContainerBase)p_New).InstanceId = new DataContainerId.Guid(s_Partition.PrimaryInstanceGuid); p_New.Name = p_Name; });
        s_Partition.AddInstance((DataContainerBase)s_Root);

        foreach (var (s_Blueprint, s_Variation) in p_Objects)
        {
            var s_Object = s_Types.CreateEmpty<IReferenceObjectData>(p_New =>
            {
                ((DataContainerBase)p_New).InstanceId = new DataContainerId.Guid(Derive(p_Name + "/" + s_Blueprint.Name + s_Variation?.Name));
                p_New.Blueprint = new SharedRef<IBlueprint>(s_Blueprint.PartitionGuid, s_Blueprint.PrimaryInstance.InstanceId);
                p_New.BlueprintTransform = LevelComposer.Identity();
            });
            if (s_Variation != null)
                s_Object.ObjectVariation = new SharedRef<IObjectVariation>(s_Variation.PartitionGuid, s_Variation.PrimaryInstance.InstanceId);
            s_Root.Objects.Add(new SharedRef<IGameObjectData>(s_Partition.PartitionGuid, ((DataContainerBase)s_Object).InstanceId));
            s_Partition.AddInstance((DataContainerBase)s_Object);
        }

        return s_Partition;
    }

    /// <summary>MapEditor's EbxEdits.DeriveGuid: four hashes of the seed, formatted as a name-based guid.</summary>
    internal static GUID Derive(string p_Seed)
    {
        var s_A = Hash(p_Seed, 5381);
        var s_B = Hash(p_Seed + "|b", 2166136261);
        var s_C = Hash(p_Seed + "|c", 16777619);
        var s_D = Hash(p_Seed + "|d", 1315423911);

        return new GUID($"{s_A:X8}-{(s_B >> 16) & 0xFFFF:X4}-5{s_B & 0x0FFF:X3}-{((s_C >> 16) & 0x3FFF) | 0x8000:X4}-{s_C & 0xFFFF:X4}{s_D:X8}");
    }

    static uint Hash(string p_Text, uint p_Seed)
    {
        var s_Hash = p_Seed;
        foreach (var s_Byte in Encoding.UTF8.GetBytes(p_Text))
            s_Hash = unchecked(s_Hash * 33) ^ s_Byte;

        // murmur3's finalizer.
        s_Hash = unchecked((s_Hash ^ (s_Hash >> 16)) * 0x85EBCA6B);
        s_Hash = unchecked((s_Hash ^ (s_Hash >> 13)) * 0xC2B2AE35);
        return s_Hash ^ (s_Hash >> 16);
    }
}
