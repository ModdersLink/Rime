using System;
using System.Collections.Generic;
using System.IO;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace RimeLib.Serialization.Frostbite2_0;

public class EbxTypeLibrary : IEbxTypeLibrary
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public Type? FindType(string p_Name) => GameTypes.Default(EngineType.Frostbite2_0).FindType(p_Name);

    public DatabasePartitionBase CreatePartition(string p_Name, GUID p_PartitionGuid, GUID p_PrimaryInstanceGuid, IReadOnlyList<DataContainerBase> p_Instances)
    {
        var s_Partition = new DatabasePartition { Name = p_Name, PartitionGuid = p_PartitionGuid, PrimaryInstanceGuid = p_PrimaryInstanceGuid };
        foreach (var s_Instance in p_Instances)
        {
            if (s_Instance.InstanceId is not DataContainerId.Guid s_Id)
                throw new InvalidDataException($"a {s_Instance.GetType().Name} without a GUID");

            s_Instance.Partition = s_Partition;
            s_Partition.InstanceMap.Add(s_Id, s_Instance);
        }

        if (!s_Partition.InstanceMap.ContainsKey(new DataContainerId.Guid(p_PrimaryInstanceGuid)))
            throw new InvalidDataException($"a primary instance {p_PrimaryInstanceGuid} the partition does not hold");
        return s_Partition;
    }
}
