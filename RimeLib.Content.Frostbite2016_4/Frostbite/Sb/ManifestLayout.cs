using System.Collections.Concurrent;
using RimeLib.Content.Frostbite2014_4.Frostbite.Cas;
using RimeLib.Content.Frostbite2016_4.Frostbite.Bundles;
using RimeLib.Content.Frostbite2016_4.Frostbite.Cas;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2016_4.Frostbite.Sb;

/// <summary>
/// The list of all bundles and chunks some games have instead of tocs, like Battlefront II. It doesn't say which superbundle one
/// is of, and names a bundle by the hash of its name. What is in a bundle is found through the catalogs.
/// </summary>
internal sealed class ManifestLayout : SuperbundleLayout
{
    private const string c_Prefix = "win32/";

    private sealed class CatalogBundle(string p_Name, CasLocation p_Manifest, InstallCatalog p_Catalog) : BundleInfo(p_Name)
    {
        internal override bool IsInstalled => File.Exists(p_Manifest.Path);

        internal override RimeReader OpenManifest() => CasStorage.Open(p_Manifest);

        internal override CasLocation[] Locate(Sha1[] p_Hashes) => Array.ConvertAll(p_Hashes, p_Hash =>
        {
            if (!p_Catalog.ContainsEntry(p_Hash))
                return new CasLocation("", 0, 0);

            var s_Entry = p_Catalog[p_Hash];
            return new CasLocation(Path.Join(Path.GetDirectoryName(s_Entry.ContainedCatalog.Path), $"cas_{s_Entry.FileNumber:D2}.cas"), s_Entry.FileOffset, s_Entry.FileSize);
        });
    }

    public ManifestLayout(ContentManifest p_Content, CasStorage p_Storage, InstallCatalog p_Catalog)
    {
        var s_Location = p_Content.Manifest!;
        using var s_Reader = CasStorage.Open(new CasLocation(p_Storage.GetManifestFile((uint)s_Location.File), (uint)s_Location.Offset, (uint)s_Location.Size));

        var s_Ranges = new CasLocation[s_Reader.ReadInt32()];
        var s_Bundles = new (uint Name, int First)[s_Reader.ReadInt32()];
        var s_Chunks = new (GUID, CasLocation)[s_Reader.ReadInt32()];

        for (var i = 0; i < s_Ranges.Length; ++i)
            s_Ranges[i] = new CasLocation(p_Storage.GetManifestFile(s_Reader.ReadUInt32()), s_Reader.ReadUInt32(), (uint)s_Reader.ReadInt64());

        for (var i = 0; i < s_Bundles.Length; ++i)
        {
            s_Bundles[i] = (s_Reader.ReadUInt32(), s_Reader.ReadInt32());
            s_Reader.Seek(12, SeekOrigin.Current); // How many ranges it has, which its entries are in one after the other, and two zeros
        }

        for (var i = 0; i < s_Chunks.Length; ++i)
            s_Chunks[i] = (new GUID(s_Reader), s_Ranges[s_Reader.ReadInt32()]);

        Chunks = s_Chunks;

        var s_Names = FindNames(p_Content, s_Bundles.Select(p_Bundle => p_Bundle.Name).ToHashSet(),
            s_Bundles.Select(p_Bundle => new CatalogBundle($"{p_Bundle.Name:x8}", s_Ranges[p_Bundle.First], p_Catalog)));
        Bundles = Array.ConvertAll(s_Bundles, p_Bundle =>
            new CatalogBundle(s_Names.GetValueOrDefault(p_Bundle.Name) ?? $"{c_Prefix}{p_Bundle.Name:x8}", s_Ranges[p_Bundle.First], p_Catalog));
    }

    /// <summary>
    /// The names of bundles by their hash. A bundle is named after a partition, mostly a level or a blueprint, a superbundle or
    /// an install package.
    /// </summary>
    private static ConcurrentDictionary<uint, string> FindNames(ContentManifest p_Content, HashSet<uint> p_Hashes, IEnumerable<BundleInfo> p_Bundles)
    {
        var s_Names = new ConcurrentDictionary<uint, string>();

        void Try(string p_Name)
        {
            foreach (var s_Name in new[] { p_Name, p_Name + "_bundle" })
            {
                var s_Hash = RimeLib.Frostbite.Utils.HashQuickLowerCase(s_Name);
                if (p_Hashes.Contains(s_Hash))
                    s_Names.TryAdd(s_Hash, s_Name);
            }
        }

        foreach (var s_Name in p_Content.Superbundles.Select(p_Superbundle => p_Superbundle.Name).Concat(p_Content.Install.Chunks.Select(p_Chunk => p_Chunk.InstallBundle ?? "")))
            Try(s_Name);

        Parallel.ForEach(p_Bundles.Where(p_Bundle => p_Bundle.IsInstalled), p_Bundle =>
        {
            foreach (var s_Partition in new BundleManifest(p_Bundle, "").Partitions)
                Try(c_Prefix + s_Partition.Name);
        });

        return s_Names;
    }
}
