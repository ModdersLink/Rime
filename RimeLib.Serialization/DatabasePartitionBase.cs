using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;

namespace RimeLib.Serialization;

public abstract class DatabasePartitionBase
{
    // Written first whatever order the runtime lists inherited members in.
    [JsonProperty(Order = -3)]
    public string Name { get; set; } = string.Empty;

    [JsonProperty(Order = -2)]
    public GUID PartitionGuid { get; set; } = GUID.Empty;

    [JsonIgnore]
    public abstract IEnumerable<DataContainerBase> Instances { get; }
    
    [JsonIgnore]
    public abstract DataContainerBase PrimaryInstance { get; }

    [JsonIgnore]
    public IObjectVariant? AssociatedVariant { get; set; } = null;

    /// <summary>The instance with this id; none when the partition has no such instance.</summary>
    public virtual DataContainerBase? FindInstance(DataContainerId p_Id)
    {
        foreach (var s_Instance in Instances)
            if (s_Instance.InstanceId.Equals(p_Id))
                return s_Instance;
        return null;
    }

    /// <summary>Adds an instance under its own id; false when the partition has one with that id already.</summary>
    public virtual bool AddInstance(DataContainerBase p_Instance) =>
        throw new NotSupportedException($"{GetType().Name} can't add instances.");

    /// <summary>Removes the instance with this id; false when there is none.</summary>
    public virtual bool RemoveInstance(DataContainerId p_Id) =>
        throw new NotSupportedException($"{GetType().Name} can't remove instances.");

    public abstract string ToJsonString(Formatting p_Formatting = Formatting.None);
    public abstract void ToJsonStream(TextWriter p_Writer, Formatting p_Formatting = Formatting.None);

    public void ToJsonFile(string p_FilePath, Formatting p_Formatting = Formatting.None)
    {
        using var s_Writer = new StreamWriter(p_FilePath);
        ToJsonStream(s_Writer, p_Formatting);
    }
}
