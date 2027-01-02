using System;
using System.Collections.Generic;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Frostbite2_0.Ebx;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>
/// A level's visual environments for an engine that shows each of their components as a whole. Here a component names the
/// values it sets, and the environments below it show through the rest.
/// </summary>
internal static class Environments
{
    /// <summary>
    /// The partitions of the environments that change: each value a component does not set is that of the lowest environment
    /// placed below it that sets it, and a component that sets none is left out.
    /// </summary>
    /// <param name="p_Earlier">What the level has already, whose environments may be below these.</param>
    public static IEnumerable<DatabasePartitionBase> Fill(IReadOnlyCollection<DatabasePartitionBase> p_Partitions, IReadOnlyCollection<DatabasePartitionBase> p_Earlier)
    {
        var s_All = p_Earlier.Concat(p_Partitions).ToList();
        var s_Priorities = s_All.SelectMany(p_P => p_P.Instances).OfType<IVisualEnvironmentReferenceObjectData>().Where(p_R => !p_R.Blueprint.IsNull())
            .GroupBy(p_R => p_R.Blueprint.PartitionGuid).ToDictionary(p_G => p_G.Key, p_G => p_G.Min(p_R => p_R.Priority));
        var s_Placed = s_All.Where(p_P => s_Priorities.ContainsKey(p_P.PartitionGuid)).OrderBy(p_P => s_Priorities[p_P.PartitionGuid]).ToList();

        foreach (var s_Partition in p_Partitions)
        {
            // What logic or an effect shows is above all that is placed.
            var s_Below = s_Placed.TakeWhile(p_P => !ReferenceEquals(p_P, s_Partition)).SelectMany(p_P => p_P.Instances).OfType<IVisualEnvironmentComponentData>().ToList();
            var s_Changed = new Dictionary<DataContainerId, DataContainerBase>();
            var s_LeftOut = new HashSet<DataContainerId>();
            foreach (var s_Component in s_Partition.Instances.OfType<IVisualEnvironmentComponentData>())
            {
                var s_Id = ((DataContainerBase)s_Component).InstanceId;
                if (s_Component.PropertyOverrides.Count == 0)
                    s_LeftOut.Add(s_Id);
                else if (s_Component is not IShaderParamsComponentData && Filled(s_Component, s_Below) is { } s_Filled)
                    s_Changed.Add(s_Id, (DataContainerBase)s_Filled);
            }

            if (s_Changed.Count == 0 && s_LeftOut.Count == 0)
                continue;

            foreach (var s_Entity in s_Partition.Instances.OfType<IVisualEnvironmentEntityData>())
            {
                var s_Copy = (IGameEntityData)Glides.Copy(s_Entity);
                s_Copy.Components = s_Copy.Components.Where(p_C => !s_LeftOut.Contains(p_C.InstanceId)).ToList();
                s_Changed.Add(((DataContainerBase)s_Entity).InstanceId, (DataContainerBase)s_Copy);
            }

            var s_Result = new DatabasePartition { Name = s_Partition.Name, PartitionGuid = s_Partition.PartitionGuid, PrimaryInstanceGuid = ((DatabasePartition)s_Partition).PrimaryInstanceGuid };
            foreach (var s_Instance in s_Partition.Instances.Where(p_I => !s_LeftOut.Contains(p_I.InstanceId)))
                s_Result.InstanceMap.Add(s_Instance.InstanceId, s_Changed.GetValueOrDefault(s_Instance.InstanceId, s_Instance));
            yield return s_Result;
        }
    }

    /// <summary>The component with the values it does not set taken from those below, the lowest first; null where none has any.</summary>
    private static IVisualEnvironmentComponentData? Filled(IVisualEnvironmentComponentData p_Component, IEnumerable<IVisualEnvironmentComponentData> p_Below)
    {
        var s_Set = p_Component.PropertyOverrides.ToHashSet();
        IVisualEnvironmentComponentData? s_Filled = null;
        foreach (var s_Below in p_Below.Where(p_B => p_B.GetType() == p_Component.GetType()))
        {
            foreach (var s_Name in s_Below.PropertyOverrides.Where(s_Set.Add))
            {
                s_Filled ??= Glides.Copy(p_Component);
                var s_Field = s_Below.GetType().GetProperty(s_Name)!;
                s_Field.SetValue(s_Filled, s_Field.GetValue(s_Below));
            }
        }

        return s_Filled;
    }
}
