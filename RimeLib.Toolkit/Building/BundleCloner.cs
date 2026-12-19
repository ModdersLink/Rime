using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Db;

namespace RimeLib.Toolkit.Building;

/// <summary>
/// Copies a mounted bundle into a <see cref="BundleBuilder"/> exactly as the game ships it: each chunk, resource,
/// partition and dbx entry as <i>this</i> bundle has it (not as the first bundle that has it does), in the bundle's
/// order. Cloning every bundle of a retail level this way reproduces its manifests byte for byte (see
/// docs/level-builder-plan.md). Used by <c>clone_bundle</c> and by level generation (phase 8).
/// </summary>
public static class BundleCloner
{
    /// <summary>
    /// Adds the bundle's content to <paramref name="p_Target"/>. Something the mounter lists but can't give is skipped
    /// and reported in <paramref name="p_Problems"/>; returns false when anything was.
    /// </summary>
    /// <param name="p_Replace">
    /// Partitions (by name, any case) to write differently: a replacement takes the original's place (same name and
    /// position); null leaves the partition out (its dbx entry too).
    /// </param>
    /// <param name="p_IncludeDbx">
    /// Also copy the bundle's dbx entries (the editor's text form of the EBX). The engine never fetches them, so a
    /// bundle built to be loaded leaves them out; keep them only for a clone that must list what retail lists.
    /// </param>
    public static bool CloneInto(IEngineMounter p_Mounter, string p_Bundle, BundleBuilder p_Target, ICollection<string> p_Problems,
        IReadOnlyDictionary<string, IReadableObject?>? p_Replace = null, bool p_IncludeDbx = false)
    {
        var s_Complete = true;
        var s_Unpaired = new Queue<DbObject>(p_Mounter.GetUnpairedChunkMeta(p_Bundle));

        foreach (var (s_Guid, s_Hash) in p_Mounter.GetChunksWithHashInBundle(p_Bundle))
        {
            if (!p_Mounter.TryGetChunk(s_Guid, out var s_Chunk))
            {
                p_Problems.Add($"Could not find chunk {s_Guid.ToString("D")}.");
                s_Complete = false;
                continue;
            }

            var s_Variant = s_Chunk.Variants.FirstOrDefault(p_V => (p_V.GetAssetNameHash() ?? 0) == s_Hash && p_V.IsInBundle(p_Bundle))
                            ?? s_Chunk.Variants.FirstOrDefault(p_V => p_V.GetAssetNameHash() == s_Hash);
            if (s_Variant is null)
            {
                p_Problems.Add($"Could not find a variant of chunk {s_Guid.ToString("D")} with h32 {s_Hash}; using the first.");
                s_Variant = s_Chunk.FirstVariant;
            }

            // The engine reads the rows as a table, so a row whose chunk is not known can stand at any chunk without one.
            if (s_Hash == 0 && s_Unpaired.TryDequeue(out var s_Meta))
                s_Variant = s_Variant.WithMeta(s_Meta);

            p_Target.WithChunk(s_Guid, s_Variant);
        }

        foreach (var (s_Name, _) in p_Mounter.GetResourcesInBundle(p_Bundle))
        {
            if (!p_Mounter.TryGetResource(s_Name, out var s_Resource))
            {
                p_Problems.Add($"Could not get resource {s_Name}.");
                s_Complete = false;
                continue;
            }

            p_Target.WithResource(s_Name, s_Resource.VariantIn(p_Bundle));
        }

        foreach (var s_Name in p_Mounter.GetPartitionsInBundle(p_Bundle))
        {
            if (!p_Mounter.TryGetPartition(s_Name, out var s_Partition))
            {
                p_Problems.Add($"Could not get partition {s_Name}.");
                s_Complete = false;
                continue;
            }

            if (p_Replace is not null && p_Replace.TryGetValue(s_Name, out var s_Replacement))
            {
                if (s_Replacement is not null)
                    p_Target.WithPartition(s_Partition.OriginalName, s_Replacement);
                continue;
            }

            p_Target.WithPartition(s_Partition.OriginalName, s_Partition.VariantIn(p_Bundle));
        }

        if (!p_IncludeDbx)
            return s_Complete;

        // Dbx entries, where the engine mounts them, in the bundle's order.
        var s_Dbx = p_Mounter.GetDbxPartitions();
        foreach (var s_Name in p_Mounter.GetDbxPartitionsInBundle(p_Bundle))
        {
            if (p_Replace is not null && p_Replace.TryGetValue(s_Name, out var s_Replaced) && s_Replaced is null)
                continue;
            if (s_Dbx.TryGetValue(s_Name.ToLowerInvariant(), out var s_DbxObject))
                p_Target.WithDbx(s_Name, s_DbxObject.VariantIn(p_Bundle));
        }

        return s_Complete;
    }
}
