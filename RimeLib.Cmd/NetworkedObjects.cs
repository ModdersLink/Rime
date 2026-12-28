using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Cmd.Contexts;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Cmd
{
    /// <summary>
    /// What a sub-world's registry has to list for the game to give it a network id, by the engine's
    /// <see cref="IRegistryRules"/>. A server gives an object that no registry lists the id 0, which no client
    /// resolves: it stops at the first one it is sent.
    /// </summary>
    internal static class NetworkedObjects
    {
        public const string ContainerType = "RegistryContainer";
        private const string c_EntityList = "RegistryContainer.EntityRegistry";

        public static string Key(CtrRefBase p_Ref) => $"{p_Ref.PartitionGuid}/{p_Ref.InstanceId}";

        /// <summary>The lists of a registry container, by name.</summary>
        public static IEnumerable<(string Name, IList Entries)> Lists(DataContainerBase p_Container) =>
            p_Container.GetType().GetProperties().Where(p_P => p_P.Name.EndsWith("Registry", StringComparison.Ordinal))
                .Select(p_P => (p_P.Name, p_P.GetValue(p_Container) as IList)).Where(p_L => p_L.Item2 != null).Select(p_L => (p_L.Name, p_L.Item2!));

        /// <summary>Finds an instance in the partitions given, those converted into the level's bundle or the target game.</summary>
        public static Func<CtrRefBase, DataContainerBase?> Loaded(SbBuildingContext p_Sb, IEnumerable<DatabasePartitionBase> p_Partitions)
        {
            var s_Partitions = new Dictionary<GUID, DatabasePartitionBase?>();
            foreach (var s_Partition in p_Partitions.Concat(p_Sb.ConvertedPartitions.Values))
                s_Partitions.TryAdd(s_Partition.PartitionGuid, s_Partition);

            return p_Ref =>
            {
                if (p_Ref.IsNull())
                    return null;
                if (!s_Partitions.TryGetValue(p_Ref.PartitionGuid, out var s_Partition))
                    s_Partitions[p_Ref.PartitionGuid] = s_Partition = p_Sb.Target?.Game.TryGetPartitionByGuid(p_Ref.PartitionGuid, out var s_Name, out var s_Mounted) == true
                        ? PartitionCache.Parse(p_Sb.Partitions.Reader, s_Name.ToLowerInvariant(), s_Mounted.FirstVariant) : null;
                return s_Partition?.FindInstance(p_Ref.InstanceId);
            };
        }

        /// <summary>
        /// What the rules list of the bundle's partitions, by the name of its list. Placing an object of another
        /// partition can make the one that places it networked, so the ones a loaded bundle holds are looked at too.
        /// </summary>
        /// <param name="p_Around">The partitions of the bundles loaded before, whose own registries list what is theirs.</param>
        /// <param name="p_Resolve">An instance of any partition that is loaded with the bundle.</param>
        /// <param name="p_IsConverted">Whether a partition is not the game's own, which it lists where it needs to.</param>
        public static IEnumerable<(string List, CtrRefBase Entry)> Of(IRegistryRules p_Rules, IReadOnlyCollection<DatabasePartitionBase> p_Bundle, IEnumerable<DatabasePartitionBase> p_Around,
            Func<CtrRefBase, DataContainerBase?> p_Resolve, Func<DatabasePartitionBase, bool>? p_IsConverted = null)
        {
            var s_Own = p_Bundle.Select(p_P => p_P.PartitionGuid).ToHashSet();
            var s_Instances = p_Bundle.Concat(p_Around.Where(p_P => !s_Own.Contains(p_P.PartitionGuid))).SelectMany(p_P => p_P.Instances).Where(p_I => p_I?.Partition != null).ToList();
            // What breaking objects spawn: a server ghosts these with their entity network id.
            var s_Spawned = p_Bundle.Where(p_P => p_P.PrimaryInstance?.GetType().Name == "ObjectBlueprint" && p_IsConverted?.Invoke(p_P) != false)
                .SelectMany(p_P => p_P.Instances.Where(p_I => p_I?.GetType().Name == "ReferenceObjectData").Select(p_I => (c_EntityList, new CtrRefBase(p_P.PartitionGuid, p_I.InstanceId))));
            return p_Rules.GetEntries(s_Instances, p_Resolve).Concat(s_Spawned).Where(p_E => s_Own.Contains(p_E.Item2.PartitionGuid))
                .Select(p_E => (p_E.Item1[(p_E.Item1.LastIndexOf('.') + 1)..], p_E.Item2));
        }

        /// <summary>Adds what the container does not list yet. How many, by list.</summary>
        public static SortedDictionary<string, int> Add(DataContainerBase p_Container, IEnumerable<(string List, CtrRefBase Entry)> p_Entries)
        {
            var s_Added = new SortedDictionary<string, int>(StringComparer.Ordinal);
            var s_Lists = Lists(p_Container).ToDictionary(p_L => p_L.Name, p_L => (p_L.Entries, Listed: p_L.Entries.OfType<CtrRefBase>().Select(Key).ToHashSet()));
            foreach (var (s_Name, s_Entry) in p_Entries)
            {
                if (!s_Lists.TryGetValue(s_Name, out var s_List) || !s_List.Listed.Add(Key(s_Entry)))
                    continue;

                var s_Element = s_List.Entries.GetType().GetInterfaces().First(p_I => p_I.IsGenericType && p_I.GetGenericTypeDefinition() == typeof(IList<>)).GetGenericArguments()[0];
                var s_Ref = (CtrRefBase)Activator.CreateInstance(s_Element)!;
                s_Ref.SetValue(s_Entry.PartitionGuid, s_Entry.InstanceId);
                s_List.Entries.Add(s_Ref);
                s_Added[s_Name] = s_Added.GetValueOrDefault(s_Name) + 1;
            }

            return s_Added;
        }
    }
}
