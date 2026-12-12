using System;

namespace RimeLib.Content.Mounting
{
    public enum MountKind
    {
        Superbundle,
        Bundle,
    }

    /// <summary>A superbundle or bundle finished mounting; see <see cref="IEngineMounter.Mounted"/>.</summary>
    public sealed class MountedEventArgs : EventArgs
    {
        public MountKind Kind { get; }

        /// <summary>The superbundle or bundle name, in lower case.</summary>
        public string Name { get; }

        public MountedEventArgs(MountKind p_Kind, string p_Name)
        {
            Kind = p_Kind;
            Name = p_Name;
        }
    }

    /// <summary>What a bundle holds, for display without listing it.</summary>
    public readonly record struct BundleCounts(int Partitions, int DbxPartitions, int Resources, int Chunks);

    /// <summary>What a superbundle holds directly: its bundles and its own chunks (not its bundles' contents).</summary>
    public readonly record struct SuperbundleCounts(int Bundles, int Chunks);
}
