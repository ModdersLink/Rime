using System;
using System.Linq;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Mounting
{
    public static class MountedChunks
    {
        /// <summary>The variant that holds the whole chunk: the one at logical offset 0, else the first. The others can hold a range of it.</summary>
        public static IChunkVariant Whole(this IMountedObject<IChunkVariant> p_Chunk) =>
            p_Chunk.Variants.FirstOrDefault(p_Variant => p_Variant.GetLogicalOffset() == 0) ?? p_Chunk.FirstVariant;

        /// <summary>The bytes of a whole mounted chunk, or null when it is not mounted.</summary>
        public static byte[]? ReadChunk(this IEngineMounter p_Mounter, GUID p_Id) =>
            p_Mounter.TryGetChunk(p_Id, out var s_Chunk) ? s_Chunk.Whole().ReadAll() : null;

        /// <summary>
        /// Mounts the superbundles that hold only chunks (win32/chunks0, win32/xp1chunks). They have data that is not in the
        /// bundles of a level, such as the ground of Wake Island and the first LODs of soldiers.
        /// </summary>
        public static void MountChunkSuperbundles(this IEngineMounter p_Mounter)
        {
            var s_Chunks = p_Mounter.GetAvailableSuperbundles()
                .Where(p_Name => p_Name.Split('/')[^1].Contains("chunks", StringComparison.OrdinalIgnoreCase))
                .Except(p_Mounter.GetMountedSuperbundles(), StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var s_Name in s_Chunks)
                p_Mounter.MountSuperbundle(s_Name, false).GetAwaiter().GetResult();
        }
    }
}
