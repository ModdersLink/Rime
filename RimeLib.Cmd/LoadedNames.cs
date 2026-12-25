using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Cmd
{
    /// <summary>
    /// The game keeps the first partition of a name it loads and skips a later one. A converted partition can have the name
    /// of one of the target game's and a GUID of its own, and what is taken over from the target refers to the target's by
    /// GUID. With the converted one loaded that reference is null, which a mesh without its LOD group crashes with, so it
    /// is pointed at the one that is there.
    /// </summary>
    internal sealed class LoadedNames
    {
        /// <summary>The partition there is under a name.</summary>
        /// <param name="Primary">The primary instance of the partition left out, which the loaded one's stands for; null when unknown.</param>
        public sealed record Stand(string Name, DatabasePartitionBase Loaded, DataContainerId? Primary);

        private readonly IEngineMounter m_Game;
        private readonly IPartitionConverter m_Reader;
        private readonly Func<string, IReadableObject?> m_Held;
        private readonly Dictionary<GUID, Stand> m_Stands = new();

        /// <param name="p_Held">The partition of a name that the bundle, or one loaded before it, has.</param>
        public LoadedNames(IEngineMounter p_Game, IPartitionConverter p_Reader, Func<string, IReadableObject?> p_Held) => (m_Game, m_Reader, m_Held) = (p_Game, p_Reader, p_Held);

        /// <summary>What is loaded under the name of a partition of the game; null when that is the partition itself, or nothing.</summary>
        public Stand? For(GUID p_Partition)
        {
            if (m_Stands.TryGetValue(p_Partition, out var s_Known))
                return s_Known;
            if (!m_Game.TryGetPartitionByGuid(p_Partition, out var s_Name, out var s_Mounted) || m_Held(s_Name) is not { } s_Held || s_Mounted.Variants.Any(p_V => ReferenceEquals(p_V, s_Held)))
                return null;

            var s_Loaded = m_Reader.FromPartitionObject(s_Name, s_Held as IObjectVariant ?? new BundlePartitionVariant(s_Held, ""));
            if (s_Loaded.PartitionGuid.Equals(p_Partition))
                return null;
            return m_Stands[p_Partition] = new Stand(s_Name, s_Loaded, m_Reader.FromPartitionObject(s_Name, s_Mounted.FirstVariant).PrimaryInstance.InstanceId);
        }

        /// <summary>
        /// Points the references of a partition at what stands for the partitions they are to. One to an instance the other
        /// has not got stays as it is.
        /// </summary>
        /// <returns>How many now lead to the partition of each name, and how many do not.</returns>
        public static SortedDictionary<string, (int Pointed, int Left)> Point(DatabasePartitionBase p_Partition, Func<GUID, Stand?> p_For)
        {
            var s_Counts = new SortedDictionary<string, (int Pointed, int Left)>(StringComparer.Ordinal);
            foreach (var s_Ref in PartitionReferences.Of(p_Partition).Where(p_R => !p_R.PartitionGuid.Equals(p_Partition.PartitionGuid)))
            {
                if (p_For(s_Ref.PartitionGuid) is not var (s_Name, s_Loaded, s_Primary))
                    continue;

                var s_Id = s_Loaded.Instances.Any(p_I => Equals(p_I.InstanceId, s_Ref.InstanceId)) ? s_Ref.InstanceId
                    : s_Primary == null || Equals(s_Primary, s_Ref.InstanceId) ? s_Loaded.PrimaryInstance.InstanceId
                    : null;
                var (s_Pointed, s_Left) = s_Counts.GetValueOrDefault(s_Name);
                s_Counts[s_Name] = s_Id == null ? (s_Pointed, s_Left + 1) : (s_Pointed + 1, s_Left);
                if (s_Id != null)
                    s_Ref.SetValue(s_Loaded.PartitionGuid, s_Id);
            }

            return s_Counts;
        }

        /// <summary>The log lines for the counts of <see cref="Point"/>.</summary>
        public static IEnumerable<string> Lines(IEnumerable<KeyValuePair<string, (int Pointed, int Left)>> p_Counts) => p_Counts.Select(p_C =>
            $"POINTED {p_C.Value.Pointed} reference(s) to {p_C.Key} at the one loaded under its name" + (p_C.Value.Left > 0 ? $"; {p_C.Value.Left} to an instance it has not got" : ""));
    }
}
