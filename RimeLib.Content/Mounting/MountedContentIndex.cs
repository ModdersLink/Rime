using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Mounting
{
    /// <summary>
    /// The mounted content of an engine mounter, by name, name hash, resource id and chunk id. The mounter
    /// decodes its own archives and adds each variant here. A name mounted from several bundles keeps its
    /// variants in the order they were added.
    /// </summary>
    public sealed class MountedContentIndex
    {
        private readonly ConcurrentDictionary<string, IMountedObject<IResourceVariant>> m_Resources = new();
        private readonly ConcurrentDictionary<uint, string> m_ResourceLowerNameHashes = new();
        private readonly ConcurrentDictionary<ResourceRef, MountedObject<IResourceVariant>> m_ResourceRefs = new();

        private readonly ConcurrentDictionary<string, IMountedObject> m_EbxPartitions = new();
        private readonly ConcurrentDictionary<uint, string> m_EbxPartitionLowerNameHashes = new();

        private readonly ConcurrentDictionary<string, IMountedObject> m_DbxPartitions = new();
        private readonly ConcurrentDictionary<uint, string> m_DbxPartitionLowerNameHashes = new();

        private readonly ConcurrentDictionary<GUID, IMountedObject<IChunkVariant>> m_Chunks = new();

        private readonly HashSet<string> m_MountedSuperbundles = new();
        private readonly HashSet<string> m_MountedBundles = new();

        public IReadOnlyDictionary<string, IMountedObject<IResourceVariant>> Resources => m_Resources;
        public IReadOnlyDictionary<GUID, IMountedObject<IChunkVariant>> Chunks => m_Chunks;
        public IReadOnlyDictionary<string, IMountedObject> EbxPartitions => m_EbxPartitions;
        public IReadOnlyDictionary<string, IMountedObject> DbxPartitions => m_DbxPartitions;

        /// <summary>Adds a resource variant. A resource without an id passes null: id 0 would join every id-less resource under one key.</summary>
        public void AddResource(string p_Name, IResourceVariant p_Variant, ResourceRef? p_Id)
        {
            var s_NameLower = Shared.Name(p_Name.ToLowerInvariant());
            var s_MountedObject = new MountedObject<IResourceVariant>(p_Variant, p_Name);

            var s_NamedObject = m_Resources.AddOrUpdate(s_NameLower, s_MountedObject, (_, p_Existing) =>
            {
                p_Existing.Own().AddVariant(p_Variant, p_Name);
                return p_Existing;
            });

            if (p_Id != null)
            {
                m_ResourceRefs.AddOrUpdate(p_Id, s_MountedObject, (_, p_Existing) =>
                {
                    // Both maps usually hold the same mounted object, which the name map already
                    // gave this variant; adding it again would list every bundle twice.
                    if (!ReferenceEquals(p_Existing, s_NamedObject))
                        p_Existing.AddVariant(p_Variant, p_Name);
                    return p_Existing;
                });
            }

            m_ResourceLowerNameHashes[RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Name)] = s_NameLower;
        }

        public void AddChunk(GUID p_Id, IChunkVariant p_Variant)
        {
            m_Chunks.AddOrUpdate(p_Id, new MountedObject<IChunkVariant>(p_Variant, p_Id.ToString()), (_, p_Existing) =>
            {
                p_Existing.Own().AddVariant(p_Variant, p_Id.ToString());
                return p_Existing;
            });
        }

        /// <summary>Adds a chunk a superbundle lists outside its bundles, replacing the one it listed before (a patch toc lists it again).</summary>
        public void SetSuperbundleChunk(GUID p_Id, IChunkVariant p_Variant, string p_Superbundle)
        {
            m_Chunks.AddOrUpdate(p_Id, new MountedObject<IChunkVariant>(p_Variant, p_Id.ToString()), (_, p_Existing) =>
            {
                p_Existing.Own().AddOrUpdateVariant(p_Other => p_Other.GetContainedSuperbundle() == p_Superbundle && p_Other.GetContainedBundle() == null, p_Variant);
                return p_Existing;
            });
        }

        public void AddEbxPartition(string p_Name, IObjectVariant p_Variant) =>
            AddPartition(m_EbxPartitions, m_EbxPartitionLowerNameHashes, p_Name, p_Variant);

        public void AddDbxPartition(string p_Name, IObjectVariant p_Variant) =>
            AddPartition(m_DbxPartitions, m_DbxPartitionLowerNameHashes, p_Name, p_Variant);

        private static void AddPartition(ConcurrentDictionary<string, IMountedObject> p_Partitions, ConcurrentDictionary<uint, string> p_Hashes,
            string p_Name, IObjectVariant p_Variant)
        {
            var s_NameLower = Shared.Name(p_Name.ToLowerInvariant());

            p_Partitions.AddOrUpdate(s_NameLower, new MountedObject(p_Variant, p_Name), (_, p_Existing) =>
            {
                p_Existing.Own().AddVariant(p_Variant, p_Name);
                return p_Existing;
            });

            p_Hashes[RimeLib.Frostbite.Utils.HashQuickLowerCase(p_Name)] = s_NameLower;
        }

        /// <summary>Puts every object's variants in key order, keeping the mount order of those with the same key.</summary>
        public void SortVariants(Func<IObjectVariant, int> p_Key)
        {
            foreach (var s_Object in m_EbxPartitions.Values.Concat(m_DbxPartitions.Values))
                s_Object.Own().SortVariants(p_Key);
            foreach (var s_Object in m_Resources.Values.Concat(m_ResourceRefs.Values))
                s_Object.Own().SortVariants(p_Key);
            foreach (var s_Object in m_Chunks.Values)
                s_Object.Own().SortVariants(p_Key);

            // The same for what finds an object by a hash, which two names can have.
            foreach (var s_Name in m_EbxPartitions.Keys.Order(StringComparer.Ordinal))
                m_EbxPartitionLowerNameHashes[RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Name)] = s_Name;
            foreach (var s_Name in m_Resources.Keys.Order(StringComparer.Ordinal))
                m_ResourceLowerNameHashes[RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Name)] = s_Name;
        }

        public bool TryGetResource(string p_Path, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource) =>
            m_Resources.TryGetValue(p_Path.ToLowerInvariant(), out p_Resource);

        public bool TryGetResource(ResourceRef p_Ref, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource)
        {
            var s_Found = m_ResourceRefs.TryGetValue(p_Ref, out var s_Resource);
            p_Resource = s_Resource;
            return s_Found;
        }

        public bool TryGetResourceByHashLower(uint p_Hash, [NotNullWhen(true)] out IMountedObject<IResourceVariant>? p_Resource)
        {
            if (m_ResourceLowerNameHashes.TryGetValue(p_Hash, out var s_Name))
                return TryGetResource(s_Name, out p_Resource);

            p_Resource = null;
            return false;
        }

        public bool TryGetChunk(GUID p_Id, [NotNullWhen(true)] out IMountedObject<IChunkVariant>? p_Chunk) =>
            m_Chunks.TryGetValue(p_Id, out p_Chunk);

        public bool TryGetPartition(string p_Path, [NotNullWhen(true)] out IMountedObject? p_Partition) =>
            m_EbxPartitions.TryGetValue(p_Path.ToLowerInvariant(), out p_Partition);

        public bool TryGetPartitionByHashLower(uint p_Hash, [NotNullWhen(true)] out IMountedObject? p_Partition)
        {
            if (m_EbxPartitionLowerNameHashes.TryGetValue(p_Hash, out var s_Name))
                return TryGetPartition(s_Name, out p_Partition);

            p_Partition = null;
            return false;
        }

        /// <summary>Records a mounted superbundle and returns its name in lower case.</summary>
        public string MarkSuperbundleMounted(string p_Superbundle) => Mark(m_MountedSuperbundles, p_Superbundle);

        /// <summary>Records a mounted bundle and returns its name in lower case.</summary>
        public string MarkBundleMounted(string p_Bundle) => Mark(m_MountedBundles, p_Bundle);

        private static string Mark(HashSet<string> p_Mounted, string p_Name)
        {
            var s_Name = p_Name.ToLowerInvariant();

            lock (p_Mounted)
                p_Mounted.Add(s_Name);

            return s_Name;
        }

        public string[] GetMountedSuperbundles()
        {
            lock (m_MountedSuperbundles)
                return m_MountedSuperbundles.ToArray();
        }

        public string[] GetMountedBundles()
        {
            lock (m_MountedBundles)
                return m_MountedBundles.ToArray();
        }

        /// <summary>Lists the mounted superbundles in the given order, for superbundles that finished mounting in any order.</summary>
        public void OrderMountedSuperbundles(IEnumerable<string> p_Order)
        {
            lock (m_MountedSuperbundles)
            {
                var s_Mounted = p_Order.Select(p_Name => p_Name.ToLowerInvariant()).Where(m_MountedSuperbundles.Contains).ToList();
                m_MountedSuperbundles.Clear();
                m_MountedSuperbundles.UnionWith(s_Mounted);
            }
        }
    }
}
