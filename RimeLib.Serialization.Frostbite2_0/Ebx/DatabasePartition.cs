using System;
using System.Collections.Frozen;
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

    /// <summary>The format of the partition's file; none for a partition that wasn't read from one.</summary>
    [JsonIgnore]
    public EbxFormat? FileFormat { get; internal set; }

    /// <summary>The layouts of the partition's file; none for a partition that wasn't read from one.</summary>
    [JsonIgnore]
    internal IReadOnlyDictionary<string, EbxTypeLayout> OwnLayouts { get; set; } = FrozenDictionary<string, EbxTypeLayout>.Empty;

    /// <summary>
    /// The texts that the partition's file has as an empty string, where others have none: both read as "". By the object
    /// with the field, or the list with the element. Not for Frostbite 2, where every text has a string.
    /// </summary>
    private readonly Dictionary<object, HashSet<string>> m_EmptyStrings = new(ReferenceEqualityComparer.Instance);

    internal void AddEmptyString(object p_Owner, string p_Field)
    {
        if (!m_EmptyStrings.TryGetValue(p_Owner, out var s_Fields))
            m_EmptyStrings.Add(p_Owner, s_Fields = new());
        s_Fields.Add(p_Field);
    }

    internal bool HasEmptyString(object p_Owner, string p_Field) => m_EmptyStrings.TryGetValue(p_Owner, out var s_Fields) && s_Fields.Contains(p_Field);

    [JsonProperty("Instances")]
    public Dictionary<DataContainerId, DataContainerBase> InstanceMap { get; set; } = new();

    [JsonIgnore]
    public override IEnumerable<DataContainerBase> Instances => InstanceMap.Values;

    [JsonIgnore]
    public override DataContainerBase PrimaryInstance => InstanceMap[new DataContainerId.Guid(PrimaryInstanceGuid)];

    public override DataContainerBase? FindInstance(DataContainerId p_Id) => InstanceMap.GetValueOrDefault(p_Id);

    public override bool AddInstance(DataContainerBase p_Instance) => InstanceMap.TryAdd(p_Instance.InstanceId, p_Instance);

    public override bool RemoveInstance(DataContainerId p_Id) => InstanceMap.Remove(p_Id);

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

    /// <summary>Reads a partition from JSON, finding types through one game's resolver.</summary>
    public static DatabasePartition FromJsonStream(TextReader p_Reader, IContainerTypeResolver p_Types) => FromJsonStream<DatabasePartition>(p_Reader, p_Types);

    internal static T FromJsonStream<T>(TextReader p_Reader, IContainerTypeResolver p_Types) where T : DatabasePartition
    {
        var s_Serializer = new JsonSerializer();
        s_Serializer.Converters.Add(new DataContainerJsonConverter(p_Types));
        s_Serializer.Converters.Add(new StringEnumConverter());
        s_Serializer.Converters.Add(new CtrRefJsonConverter());
        s_Serializer.NullValueHandling = NullValueHandling.Include;
        s_Serializer.MissingMemberHandling = MissingMemberHandling.Error;
        s_Serializer.TypeNameHandling = TypeNameHandling.None;
        s_Serializer.DateParseHandling = DateParseHandling.None; // A text that looks like a date is still a text.
        
        if (s_Serializer.Deserialize(p_Reader, typeof(T)) is not T s_Read)
            throw new Exception("Failed to deserialize partition.");

        // Instances are keyed by their id in the JSON and don't carry it themselves: give each its id (and its
        // partition), as the EBX reader does, so references, edits and change entries can name them.
        foreach (var (s_Id, s_Instance) in s_Read.InstanceMap)
        {
            s_Instance.InstanceId = s_Id;
            s_Instance.Partition = s_Read;
        }

        return s_Read;
    }
}
