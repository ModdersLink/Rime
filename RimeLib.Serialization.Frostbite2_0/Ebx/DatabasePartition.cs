using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Frostbite2_0.Json;

namespace RimeLib.Serialization.Frostbite2_0.Ebx;

public class DatabasePartition : DatabasePartitionBase
{
    public GUID PrimaryInstanceGuid { get; set; } = GUID.Empty;

    /// <summary>
    /// The instances by GUID. Of the engine's own types or one game's (PLAN_MULTIGAME.md), so held as
    /// <see cref="DataContainerBase"/>: each is a <c>DataContainer</c> of its types.
    /// </summary>
    [JsonProperty("Instances")]
    public SortedDictionary<GUID, DataContainerBase> InstanceMap { get; set; } = new();

    [JsonIgnore]
    public override IEnumerable<DataContainerBase> Instances => InstanceMap.Values;

    [JsonIgnore]
    public override DataContainerBase PrimaryInstance => InstanceMap[PrimaryInstanceGuid];

    /// <summary>Instances here have GUID ids.</summary>
    public override bool AddInstance(DataContainerBase p_Instance)
    {
        if (p_Instance.InstanceId is not DataContainerId.Guid s_Id)
            throw new ArgumentException($"Frostbite 2 partitions hold DataContainers with GUID ids, not {p_Instance.GetType().Name} {p_Instance.InstanceId}.", nameof(p_Instance));
        return InstanceMap.TryAdd(s_Id.Id, p_Instance);
    }

    public override bool RemoveInstance(DataContainerId p_Id) => p_Id is DataContainerId.Guid s_Id && InstanceMap.Remove(s_Id.Id);
        
    [JsonIgnore]
    public DataContainerBase PrimaryInstanceCtr => InstanceMap[PrimaryInstanceGuid];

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

    public static DatabasePartition FromJsonStream(TextReader p_Reader) => FromJsonStream(p_Reader, ContainerTypeResolver.Instance);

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

        // Instances are keyed by their GUID in the JSON and don't carry it themselves: give each its id (and its
        // partition), as the EBX reader does, so references, edits and change entries can name them.
        var s_Read = (DatabasePartition) s_Partition;
        foreach (var (s_Guid, s_Instance) in s_Read.InstanceMap)
        {
            s_Instance.InstanceId = new DataContainerId.Guid(s_Guid);
            s_Instance.Partition = s_Read;
        }

        return s_Read;
    }
}
