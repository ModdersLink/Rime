using System.Diagnostics.CodeAnalysis;
using RimeLib.Content.Frostbite2_0.Frostbite.Cas;
using RimeLib.Content.Frostbite2013_2.Frostbite.Bundles;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2014_4.Frostbite.Cas;

/// <summary>What a catalog says about a payload that is stored as the changes to another one.</summary>
public sealed record CatalogPatch(Sha1 BaseHash, Sha1 DeltaHash) : IPatchableEntry
{
    public int? CasPatchType => 2;
    public long? DeltaIndex => null;
}

/// <summary>
/// The catalogs of a game that has one per install package, as a single one: bundles name a payload by its hash and not
/// by the package it is in.
/// </summary>
public class InstallCatalog : Catalog
{
    private readonly Dictionary<Sha1, CatalogPatch> m_Patches = new();
    private readonly Dictionary<string, bool> m_OnDisk = new();

    /// <summary>Merges catalogs. Of payloads in several of them, one whose cas file is there is taken.</summary>
    public InstallCatalog(IEnumerable<string> p_Paths)
    {
        foreach (var s_Path in p_Paths)
        {
            var s_Package = new PackageCatalog(s_Path);

            foreach (var (s_Hash, s_Entry) in s_Package.Entries)
            {
                if (!Entries.TryGetValue(s_Hash, out var s_Known) || (!IsOnDisk(s_Known) && IsOnDisk(s_Entry)))
                    Entries[s_Hash] = s_Entry;
            }

            foreach (var (s_Hash, s_Patch) in s_Package.Patches)
                m_Patches.TryAdd(s_Hash, s_Patch);
        }
    }

    /// <summary>The changes a payload is stored as, where no catalog has all of it.</summary>
    public bool TryGetPatch(Sha1 p_Hash, [NotNullWhen(true)] out CatalogPatch? p_Patch)
    {
        p_Patch = null;
        return !ContainsEntry(p_Hash) && m_Patches.TryGetValue(p_Hash, out p_Patch);
    }

    private bool IsOnDisk(CatalogEntry p_Entry)
    {
        var s_Path = System.IO.Path.Join(System.IO.Path.GetDirectoryName(p_Entry.ContainedCatalog.Path), $"cas_{p_Entry.FileNumber:D2}.cas");

        if (!m_OnDisk.TryGetValue(s_Path, out var s_OnDisk))
            m_OnDisk[s_Path] = s_OnDisk = File.Exists(s_Path);

        return s_OnDisk;
    }

    /// <summary>The catalog of one install package.</summary>
    private sealed class PackageCatalog(string p_Path) : Catalog(p_Path)
    {
        private const int c_OldEntrySize = 32;
        private const int c_MoreCountsSize = 16;
        private const int c_EntrySize = 36;
        private const int c_PatchSize = 60;
        private const int c_EncryptedSize = 80;

        public Dictionary<Sha1, CatalogPatch> Patches { get; } = new();

        protected override void ParseEntries(RimeReader p_Reader)
        {
            var s_Start = p_Reader.Position;
            var s_EntryCount = p_Reader.ReadUInt32();
            var s_PatchCount = p_Reader.ReadUInt32();

            var s_KnownSize = (long)s_EntryCount * c_EntrySize + (long)s_PatchCount * c_PatchSize;

            // Since 2015.4 there can also be encrypted payloads, listed in front of the patches. They are not read.
            var s_EncryptedSize = 0L;

            if (p_Reader.Length - p_Reader.Position >= c_MoreCountsSize)
            {
                s_EncryptedSize = (long)p_Reader.ReadUInt32() * c_EncryptedSize;
                p_Reader.Seek(c_MoreCountsSize - sizeof(uint), SeekOrigin.Current);

                // Need for Speed Payback has anything at all for the count where there are none.
                if (p_Reader.Length - p_Reader.Position == s_KnownSize)
                    s_EncryptedSize = 0;

                if (p_Reader.Length - p_Reader.Position != s_KnownSize + s_EncryptedSize)
                {
                    p_Reader.Seek(-c_MoreCountsSize, SeekOrigin.Current);
                    s_EncryptedSize = 0;
                }

                s_KnownSize += s_EncryptedSize;
            }

            if (p_Reader.Length - p_Reader.Position != s_KnownSize)
            {
                if ((p_Reader.Length - s_Start) % c_OldEntrySize != 0)
                    throw new InvalidDataException($"The catalog '{Path}' is not in the format of Frostbite 2015.4 or an older one.");

                // Need for Speed (2015) still has the catalogs of 2013.2, which are only entries.
                p_Reader.Seek(s_Start, SeekOrigin.Begin);
                base.ParseEntries(p_Reader);
                return;
            }

            for (var i = 0; i < s_EntryCount; i++)
            {
                var s_Hash = new Sha1(p_Reader);
                var s_Offset = p_Reader.ReadUInt32();
                var s_Size = p_Reader.ReadUInt32();
                var s_LogicalOffset = p_Reader.ReadUInt32();
                var s_FileNumber = p_Reader.ReadUInt32();

                // The end of a chunk that another package has all of, under the hash of all of it.
                if (s_LogicalOffset != 0)
                    continue;

                Entries.TryAdd(s_Hash, new CatalogEntry(this) { Hash = s_Hash, FileOffset = s_Offset, FileSize = s_Size, FileNumber = s_FileNumber });
            }

            p_Reader.Seek(s_EncryptedSize, SeekOrigin.Current);

            for (var i = 0; i < s_PatchCount; i++)
                Patches.TryAdd(new Sha1(p_Reader), new CatalogPatch(new Sha1(p_Reader), new Sha1(p_Reader)));
        }
    }
}
