using System.Collections;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Cmd
{
    /// <summary>
    /// Finds the objects that work on another one they are linked to, and are linked to none: the source never had the
    /// link, or it went with an object that was left out. Frostbite 2 uses what the link leads to unchecked.
    /// </summary>
    public static class UnlinkedObjects
    {
        /// <summary>The link an object is nothing without, by the object's type: the area whose distance is measured.</summary>
        private static readonly Dictionary<string, string> s_EssentialLinks = new() { ["AreaProximityEntityData"] = "Geometry" };

        /// <summary>What Frostbite 2's have the distance out of, and nothing else.</summary>
        private const string c_Out = "Out";

        /// <summary>The key of an instance, the same for each reference to it.</summary>
        public static string Key(GUID p_Partition, DataContainerId p_Id) => $"{p_Partition}/{PartitionConversion.InstanceGuid(p_Partition, p_Id)}";

        /// <summary>
        /// Has the unlinked objects among the partitions never start. They stay, as what they feed takes their first
        /// value: a visual environment faded in by the distance to an area is at zero then, and in full without it.
        /// What takes a value Frostbite 2's objects have none of, by which the source needs no area, takes that one too.
        /// </summary>
        /// <returns>Their types.</returns>
        public static IReadOnlyCollection<string> Rest(IReadOnlyCollection<DatabasePartitionBase> p_Partitions)
        {
            var s_Found = Find(p_Partitions);
            if (s_Found.Count == 0)
                return s_Found.Values;

            foreach (var s_Partition in p_Partitions)
            {
                foreach (var s_Instance in s_Partition.Instances)
                {
                    if (s_Found.ContainsKey(Key(s_Partition.PartitionGuid, s_Instance.InstanceId)))
                        s_Instance.GetType().GetProperty("AutoStart")!.SetValue(s_Instance, false);

                    foreach (var s_Property in s_Instance.GetType().GetProperty("PropertyConnections")?.GetValue(s_Instance) as IList ?? new List<object>())
                    {
                        if (Value<CtrRefBase>(s_Property!, "Source") is { } s_Source && !s_Source.IsNull() && s_Found.ContainsKey(Key(s_Source.PartitionGuid, s_Source.InstanceId)))
                            s_Property!.GetType().GetProperty("SourceFieldId")!.SetValue(s_Property, unchecked((int)RimeLib.Frostbite.Utils.HashQuick(c_Out)));
                    }

                    if (s_Instance.GetType().GetProperty("EventConnections")?.GetValue(s_Instance) is not IList s_Events)
                        continue;

                    for (var i = s_Events.Count - 1; i >= 0; --i)
                    {
                        if (Value<CtrRefBase>(s_Events[i]!, "Target") is { } s_Target && !s_Target.IsNull() && s_Found.ContainsKey(Key(s_Target.PartitionGuid, s_Target.InstanceId)))
                            s_Events.RemoveAt(i);
                    }
                }
            }

            return s_Found.Values;
        }

        /// <summary>The types of the unlinked objects among the partitions, by <see cref="Key"/>.</summary>
        public static Dictionary<string, string> Find(IReadOnlyCollection<DatabasePartitionBase> p_Partitions)
        {
            var s_Found = new Dictionary<string, string>();
            var s_Objects = p_Partitions.SelectMany(p_P => p_P.Instances.Where(p_I => s_EssentialLinks.ContainsKey(p_I.GetType().Name)).Select(p_I => (Partition: p_P, Object: p_I))).ToList();
            if (s_Objects.Count == 0)
                return s_Found;

            var s_Links = p_Partitions.SelectMany(p_P => p_P.Instances)
                .SelectMany(p_I => p_I.GetType().GetProperty("LinkConnections")?.GetValue(p_I) is IList s_List ? s_List.Cast<object>() : [])
                .Select(p_L => (Source: Value<CtrRefBase>(p_L, "Source"), Target: Value<CtrRefBase>(p_L, "Target"), From: Value<int>(p_L, "SourceFieldId"), To: Value<int>(p_L, "TargetFieldId")))
                .Where(p_L => !p_L.Source!.IsNull() && !p_L.Target!.IsNull())
                .ToLookup(p_L => (Key(p_L.Source!.PartitionGuid, p_L.Source.InstanceId), p_L.From), p_L => (Target: p_L.Target!, p_L.To));
            var s_Interfaces = p_Partitions.SelectMany(p_P => p_P.Instances.Where(p_I => p_I.GetType().Name == "InterfaceDescriptorData").Select(p_I => Key(p_P.PartitionGuid, p_I.InstanceId))).ToHashSet();
            var s_Placed = p_Partitions.SelectMany(p_P => p_P.Instances.Select(p_I => (Blueprint: p_I.GetType().GetProperty("Blueprint")?.GetValue(p_I) as CtrRefBase, Partition: p_P, Object: p_I)))
                .Where(p_R => p_R.Blueprint?.IsNull() == false)
                .ToLookup(p_R => p_R.Blueprint!.PartitionGuid, p_R => Key(p_R.Partition.PartitionGuid, p_R.Object.InstanceId));

            // A link to the interface of the own prefab leads to what each object placing the prefab links there.
            bool Linked(string p_Object, int p_Field, int p_Depth) => s_Links[(p_Object, p_Field)].Any(p_L =>
                !s_Interfaces.Contains(Key(p_L.Target.PartitionGuid, p_L.Target.InstanceId))
                || p_Depth < c_Nested && s_Placed[p_L.Target.PartitionGuid].All(p_P => Linked(p_P, p_L.To, p_Depth + 1)));

            foreach (var (s_Partition, s_Object) in s_Objects)
            {
                var s_Key = Key(s_Partition.PartitionGuid, s_Object.InstanceId);
                if (!Linked(s_Key, (int)Frostbite.Utils.HashQuick(s_EssentialLinks[s_Object.GetType().Name]), 0))
                    s_Found[s_Key] = s_Object.GetType().Name;
            }

            return s_Found;
        }

        /// <summary>How deep prefabs that hand a link on are followed into each other.</summary>
        private const int c_Nested = 16;

        private static T? Value<T>(object p_Object, string p_Property) => (T?)p_Object.GetType().GetProperty(p_Property)!.GetValue(p_Object);
    }
}
