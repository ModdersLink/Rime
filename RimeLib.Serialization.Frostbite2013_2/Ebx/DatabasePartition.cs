using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Frostbite2013_2.Json;

namespace RimeLib.Serialization.Frostbite2013_2.Ebx;

public class DatabasePartition : DatabasePartitionBase
{
    public GUID PrimaryInstanceGuid { get; set; } = GUID.Empty;

    /// <summary>The layouts of the partition's file that differ from those in <see cref="EbxLayoutLibrary"/>.</summary>
    [JsonIgnore]
    internal IReadOnlyDictionary<string, EbxTypeLayout> OwnLayouts { get; set; } = FrozenDictionary<string, EbxTypeLayout>.Empty;

    [JsonProperty("Instances")]
    public Dictionary<DataContainerId, DataContainerBase> InstanceMap { get; set; } = new();

    [JsonIgnore]
    public override IEnumerable<DataContainerBase> Instances => InstanceMap.Values;

    [JsonIgnore]
    public override DataContainerBase PrimaryInstance => InstanceMap[new DataContainerId.Guid(PrimaryInstanceGuid)];

    public override bool AddInstance(DataContainerBase p_Instance) => InstanceMap.TryAdd(p_Instance.InstanceId, p_Instance);

    public override bool RemoveInstance(DataContainerId p_Id) => InstanceMap.Remove(p_Id);
        
    // [JsonIgnore]
    // public DataContainerBase PrimaryInstanceCtr => InstanceMap[new DataContainerId.Guid(PrimaryInstanceGuid)];

    public override string ToJsonString(Formatting p_Formatting = Formatting.None)
    {
        return JsonConvert.SerializeObject(this, p_Formatting, new CtrRefJsonConverter(), new StringEnumConverter());
    }

    public override void ToJsonStream(TextWriter p_Writer, Formatting p_Formatting = Formatting.None)
    {
        var s_Serializer = new JsonSerializer();
        s_Serializer.Converters.Add(new CtrRefJsonConverter());
        s_Serializer.Converters.Add(new StringEnumConverter());
        s_Serializer.NullValueHandling = NullValueHandling.Include;
        s_Serializer.MissingMemberHandling = MissingMemberHandling.Error;
        s_Serializer.TypeNameHandling = TypeNameHandling.None;
        s_Serializer.Formatting = p_Formatting;

        s_Serializer.Serialize(p_Writer, this);
    }

    public static DatabasePartition FromJsonString(string p_Json)
    {
        using var s_Reader = new StringReader(p_Json);
        return FromJsonStream(s_Reader);
    }

    public static DatabasePartition FromJsonFile(string p_FilePath)
    {
        using var s_Reader = File.OpenText(p_FilePath);
        return FromJsonStream(s_Reader);
    }

    public static DatabasePartition FromJsonStream(TextReader p_Reader) => FromJsonStream(p_Reader, DataContainerTypeRegistry.Default);

    /// <summary>Reads a partition from JSON, finding types through one game's resolver.</summary>
    public static DatabasePartition FromJsonStream(TextReader p_Reader, IContainerTypeResolver p_Types)
    {
        var s_Serializer = new JsonSerializer();
        s_Serializer.Converters.Add(new DataContainerJsonConverter(p_Types));
        s_Serializer.Converters.Add(new StringEnumConverter());
        s_Serializer.Converters.Add(new CtrRefJsonConverter());
        s_Serializer.NullValueHandling = NullValueHandling.Include;
        s_Serializer.MissingMemberHandling = MissingMemberHandling.Error;
        s_Serializer.TypeNameHandling = TypeNameHandling.None;
        
        var s_Partition = s_Serializer.Deserialize(p_Reader, typeof(DatabasePartition));
        
        if (s_Partition == null)
            throw new Exception("Failed to deserialize partition.");

        // Instances are keyed by their id in the JSON and don't carry it themselves: give each its id (and its
        // partition), as the EBX reader does, so references, edits and change entries can name them.
        var s_Read = (DatabasePartition) s_Partition;
        foreach (var (s_Id, s_Instance) in s_Read.InstanceMap)
        {
            s_Instance.InstanceId = s_Id;
            s_Instance.Partition = s_Read;
        }

        return s_Read;
    }
}
