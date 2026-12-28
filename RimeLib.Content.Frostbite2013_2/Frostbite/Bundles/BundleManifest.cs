using RimeLib.Content.Frostbite;
using RimeLib.Content.Frostbite.Bundles;
using RimeLib.Content.Frostbite2013_2.Frostbite.Chunks;
using RimeLib.Content.Frostbite2013_2.Frostbite.Sb;
using RimeLib.Content.Frostbite2013_2.IO;
using RimeLib.Content.Frostbite2013_2.Mounting;
using RimeLib.Frostbite.Codec;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using IBundleContents = RimeLib.Content.Mounting.IBundleContents;
using Shared = RimeLib.Content.Mounting.Shared;

namespace RimeLib.Content.Frostbite2013_2.Frostbite.Bundles;

/// <summary>
/// The entries of patched bundles. Where a patch puts what is only known after going through the whole bundle, which is done
/// once: each entry is then read from the game's two files.
/// </summary>
internal static class PatchedBundles
{
    // What is larger is read as it is asked for.
    private const long c_ReadWhole = 8L << 20;

    // One reader at a time goes through a bundle, and the others wait for what it finds.
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, Lazy<RimePatchReader.Index>> s_Indexes = new();

    /// <summary>A part of a patched bundle.</summary>
    /// <param name="p_FileEndianness">Of the bundle and its patch.</param>
    /// <param name="p_Endianness">Of what is read.</param>
    public static RimeReader Open(SuperbundleEntry p_Sb, BundleManifest p_Bundle, Endianness p_FileEndianness, Endianness p_Endianness, long p_Seek, long p_Length)
    {
        var s_Bundle = Open(p_Sb, p_Bundle, p_FileEndianness, p_Endianness);
        s_Bundle.Seek(p_Seek, SeekOrigin.Begin);
        var s_Entry = new LimitedRimeReader(s_Bundle, p_Length);
        if (p_Length > c_ReadWhole)
            return s_Entry;

        using (s_Entry)
            return new RimeReader(new MemoryStream(s_Entry.ReadBytes((int)p_Length), false), p_Endianness);
    }

    /// <summary>The whole of a patched bundle.</summary>
    public static RimePatchReader Open(SuperbundleEntry p_Sb, BundleManifest p_Bundle, Endianness p_FileEndianness, Endianness p_Endianness)
    {
        var s_Key = $"{p_Sb.Path}|{p_Bundle.ContainedBundle.Offset}|{p_Bundle.PatchBundle!.Offset}|{p_Endianness}";
        RimePatchReader.Index s_Index;
        try
        {
            s_Index = s_Indexes.GetOrAdd(s_Key, _ => new Lazy<RimePatchReader.Index>(() =>
            {
                using var s_Reader = Create(null);
                return s_Reader.GetIndex();
            })).Value;
        }
        catch
        {
            // It would be thrown again each time, though a file that is in use now may not be later.
            s_Indexes.TryRemove(s_Key, out _);
            throw;
        }

        return Create(s_Index);

        RimePatchReader Create(RimePatchReader.Index? p_Index) =>
            new(Part(p_Sb.Path, p_Bundle.ContainedBundle.Offset, p_Bundle.ContainedBundle.Size), Part(p_Sb.PatchPath!, p_Bundle.PatchBundle.Offset, p_Bundle.PatchBundle.Size), p_Endianness, p_Index);

        LimitedRimeReader Part(string p_Path, long p_Offset, long p_Size)
        {
            var s_File = new RimeReader(File.Open(p_Path + ".sb", FileMode.Open, FileAccess.Read, FileShare.Read), p_FileEndianness);
            s_File.Seek(p_Offset, SeekOrigin.Begin);
            return new LimitedRimeReader(s_File, p_Size);
        }
    }
}

 public class EbxEntry : IReadableObjectWithHash
{
    public string Name { get; set => field = Shared.Name(value); }

    public SuperbundleEntry ContainedSuperbundle { get; set; }
    public BundleManifest ContainedBundle { get; set; }

    public Sha1 Hash { get; set; }

    private long m_SeekOffset;

    private long m_OriginalSize;

    /// <summary>Where this entry is in its bundle rebuilt from the patch (a patched entry's bytes as stored there).</summary>
    internal (long Offset, long Length) PatchedRange => (m_SeekOffset, m_OriginalSize);

    internal EbxEntry(string p_Name, Sha1 p_Hash, BundleManifest.EntryRecord p_Record, long p_SeekOffset,
        SuperbundleEntry p_Superbundle, BundleManifest p_Bundle)
    {
        Name = p_Name;
        Hash = p_Hash;
        ContainedSuperbundle = p_Superbundle;
        ContainedBundle = p_Bundle;

        m_SeekOffset = p_SeekOffset;
        m_OriginalSize = p_Record.OriginalSize;
    }

    /// <summary>
    /// Whether this entry is read out of its bundle rebuilt from the bundle's patch.
    /// </summary>
    internal bool IsPatched => ContainedBundle.PatchBundle != null && !ContainedBundle.InUpdate;

    /// <summary>
    /// Opens the bundle this patched entry is in, rebuilt from its patch. Open it once to read several of its entries
    /// with <see cref="GetReader(RimePatchReader)"/>.
    /// </summary>
    internal RimePatchReader OpenPatchedBundle()
    {
        // Figure out which endianness our readers should have.
        var s_Endianness = (ContainedSuperbundle.Toc.Layout.Cas.HasValue && ContainedSuperbundle.Toc.Layout.Cas.Value) ? Endianness.LittleEndian : Endianness.BigEndian;

        //TODO: confirm if bigendian is needed
        return PatchedBundles.Open(ContainedSuperbundle, ContainedBundle, s_Endianness, Endianness.BigEndian);
    }

    /// <summary>
    /// Reads this patched entry out of its bundle opened with <see cref="OpenPatchedBundle"/>, leaving the bundle open.
    /// </summary>
    internal RimeReader GetReader(RimePatchReader p_Bundle)
    {
        p_Bundle.Seek(m_SeekOffset, SeekOrigin.Begin);
        return new LimitedRimeReader(p_Bundle, m_OriginalSize, false);
    }

    public RimeReader GetReader()
    {
        // If this is patched we'll need to make a multiplexed reader.
        if (IsPatched)
        {
            var s_FileEndianness = (ContainedSuperbundle.Toc.Layout.Cas.HasValue && ContainedSuperbundle.Toc.Layout.Cas.Value) ? Endianness.LittleEndian : Endianness.BigEndian;
            return PatchedBundles.Open(ContainedSuperbundle, ContainedBundle, s_FileEndianness, Endianness.BigEndian, m_SeekOffset, m_OriginalSize);
        }

        // Figure out which endianness our readers should have.
        var s_Endianness = (ContainedSuperbundle.Toc.Layout.Cas.HasValue && ContainedSuperbundle.Toc.Layout.Cas.Value) ? Endianness.LittleEndian : Endianness.BigEndian;

        var s_SbPath = ContainedSuperbundle.Path + ".sb";

        if (ContainedBundle.InUpdate && ContainedSuperbundle.PatchPath != null)
            s_SbPath = ContainedSuperbundle.PatchPath + ".sb";

        var s_Reader = new RimeReader(File.Open(s_SbPath, FileMode.Open, FileAccess.Read, FileShare.Read), s_Endianness);
        s_Reader.Seek(ContainedBundle.ContainedBundle.Offset, SeekOrigin.Begin);
        s_Reader = new LimitedRimeReader(s_Reader, ContainedBundle.ContainedBundle.Size);

        // Seek to this entry.
        s_Reader.Seek(m_SeekOffset, SeekOrigin.Current);

        // Wrap into a codec reader
        s_Reader = new CodecRimeReader(s_Reader, p_OriginalSize: m_OriginalSize);

        return s_Reader;
    }

    public long GetSize()
    {
        return m_OriginalSize;
    }

    public Sha1? GetSha1()
    {
        return Hash;
    }
}

public class ResourceEntry : IReadableObjectWithHash
{
    public string Name { get; set => field = Shared.Name(value); }

    public Sha1 Hash { get; set; }

    public uint ResourceType { get; set; }

    public byte[] ResourceMeta { get; set; }
    
    public ResourceRef ResourceId { get; set; }

    public SuperbundleEntry ContainedSuperbundle { get; set; }
    
    public BundleManifest ContainedBundle { get; set; }

    private long m_SeekOffset;

    private long m_OriginalSize;

    /// <summary>Where this entry is in its bundle rebuilt from the patch (a patched entry's bytes as stored there).</summary>
    internal (long Offset, long Length) PatchedRange => (m_SeekOffset, m_OriginalSize);

    internal ResourceEntry(string p_Name, 
                           Sha1 p_Hash, 
                           uint p_Type, 
                           byte[] p_Meta, 
                           ResourceRef p_Id,
                           BundleManifest.EntryRecord p_Record, 
                           long p_SeekOffset, 
                           SuperbundleEntry p_Superbundle, 
                           BundleManifest p_Bundle)
    {
        Name = p_Name;
        Hash = p_Hash;
        ResourceType = p_Type;
        ResourceMeta = p_Meta;
        ResourceId = p_Id;
        ContainedSuperbundle = p_Superbundle;
        ContainedBundle = p_Bundle;

        m_SeekOffset = p_SeekOffset;
        m_OriginalSize = p_Record.OriginalSize;
    }

    public RimeReader GetReader()
    {
        // Figure out which endianness our readers should have.
        var s_Endianness = (ContainedSuperbundle.Toc.Layout.Cas.HasValue && ContainedSuperbundle.Toc.Layout.Cas.Value) ? Endianness.LittleEndian : Endianness.BigEndian;

        if (ContainedBundle.PatchBundle != null && !ContainedBundle.InUpdate)
            return PatchedBundles.Open(ContainedSuperbundle, ContainedBundle, s_Endianness, Endianness.BigEndian, m_SeekOffset, m_OriginalSize);
        
        var s_SbPath = ContainedSuperbundle.Path + ".sb";

        if (ContainedBundle.InUpdate && ContainedSuperbundle.PatchPath != null)
            s_SbPath = ContainedSuperbundle.PatchPath + ".sb";

        var s_Reader = new RimeReader(File.Open(s_SbPath, FileMode.Open, FileAccess.Read, FileShare.Read), s_Endianness);
        s_Reader.Seek(ContainedBundle.ContainedBundle.Offset, SeekOrigin.Begin);
        s_Reader = new LimitedRimeReader(s_Reader, ContainedBundle.ContainedBundle.Size);

        // Seek to this entry.
        s_Reader.Seek(m_SeekOffset, SeekOrigin.Current);

        // Wrap into a codec reader
        s_Reader = new CodecRimeReader(s_Reader, p_OriginalSize: m_OriginalSize);

        // Wrap this inside a limited reader as well.
        //s_Reader = new LimitedRimeReader(s_Reader, m_OriginalSize);

        return s_Reader;
    }

    public long GetSize()
    {
        return m_OriginalSize;
    }

    public Sha1? GetSha1()
    {
        return Hash;
    }
}

public class BundleChunkEntry : ChunkEntry
{
    public Sha1 Hash { get; set; }

    public SuperbundleEntry ContainedSuperbundle { get; set; }
    
    public BundleManifest ContainedBundle { get; set; }

    public ChunkMetaEntry Meta { get; set; }

    public uint LogicalOffset { get; set; }
    public uint LogicalSize { get; set; }

    private long m_SeekOffset;
    private long m_Size;

    /// <summary>Where this chunk is in its bundle rebuilt from the patch (a patched chunk's bytes as stored there).</summary>
    internal (long Offset, long Length) PatchedRange => (m_SeekOffset, m_Size);

    internal BundleChunkEntry(Sha1 p_Hash, BundleManifest.ChunkEntry p_Entry, long p_SeekOffset, SuperbundleEntry p_Superbundle, BundleManifest p_Bundle, ChunkMetaEntry p_Meta) :
        base(p_Entry.Id)
    {
        Hash = p_Hash;

        ContainedSuperbundle = p_Superbundle;
        ContainedBundle = p_Bundle;
        
        Meta = p_Meta;

        m_SeekOffset = p_SeekOffset;
        m_Size = p_Entry.StoredSize;

        // TODO: Range and logical range have something to do with textures and mip-maps.
        // I still have no idea what, need to investigate. We also need to pull firstMip
        // info from meta as that's somehow relevant.
        LogicalOffset = p_Entry.LogicalOffset;
        LogicalSize = p_Entry.LogicalSize;
    }

    public override RimeReader GetReader()
    {
        // Figure out which endianness our readers should have.
        var s_Endianness = (ContainedSuperbundle.Toc.Layout.Cas.HasValue && ContainedSuperbundle.Toc.Layout.Cas.Value) ? Endianness.LittleEndian : Endianness.BigEndian;

        if (ContainedBundle.PatchBundle != null && !ContainedBundle.InUpdate)
            return PatchedBundles.Open(ContainedSuperbundle, ContainedBundle, s_Endianness, s_Endianness, m_SeekOffset, m_Size);

        var s_SbPath = ContainedSuperbundle.Path + ".sb";

        if (ContainedBundle.InUpdate && ContainedSuperbundle.PatchPath != null)
            s_SbPath = ContainedSuperbundle.PatchPath + ".sb";

        var s_Reader = new RimeReader(File.Open(s_SbPath, FileMode.Open, FileAccess.Read, FileShare.Read), s_Endianness);
        s_Reader.Seek(ContainedBundle.ContainedBundle.Offset, SeekOrigin.Begin);
        s_Reader = new LimitedRimeReader(s_Reader, ContainedBundle.ContainedBundle.Size);

        // Seek to this entry.
        s_Reader.Seek(m_SeekOffset, SeekOrigin.Current);

        // Wrap into a zlib reader if this is compressed.
        if (Compressed)
        {
            s_Reader = new CodecRimeReader(s_Reader, p_OriginalSize: m_Size);

            // Wrap inside a limited reader.
            s_Reader = new LimitedRimeReader(s_Reader, s_Reader.Length);
        }
        else
        {
            // Wrap inside a limited reader.
            s_Reader = new LimitedRimeReader(s_Reader, m_Size);
        }

        return s_Reader;
    }

    public override long GetSize()
    {
        if (!Compressed)
            return m_Size;

        using var s_Reader = GetReader();
        return s_Reader.Length;
    }

    public override Sha1? GetSha1()
    {
        if (Compressed)
            return null;

        return Hash;
    }
}

public class BundleManifest : IBundleContents
{
    // Size = 32
    public class Header
    {
        public ManifestType Magic { get; set; } = ManifestType.PecmEbx; // 0
        public int EntryCount { get; set; } // 4
        public int EbxCount { get; set; } // 8
        public int ResourceCount { get; set; } // 12
        public int ChunkCount { get; set; } // 16
        public int StringBlockOffset { get; set; } // 20
        public int ChunkMetaOffset { get; set; } // 24
        public int ChunkMetaSize { get; set; } // 28


        public bool IsDbx => Magic == ManifestType.PecmDbx;
        public bool IsEbx => Magic == ManifestType.PecmEbx;
        
        public Header(RimeReader p_Reader)
        {
            Magic = (ManifestType)p_Reader.ReadUInt32();
            EntryCount = p_Reader.ReadInt32();
            EbxCount = p_Reader.ReadInt32();
            ResourceCount = p_Reader.ReadInt32();
            ChunkCount = p_Reader.ReadInt32();
            StringBlockOffset = p_Reader.ReadInt32();
            ChunkMetaOffset = p_Reader.ReadInt32();
            ChunkMetaSize = p_Reader.ReadInt32();
        }

        public Header(bool p_IsDbx = false)
        {
            this.Magic = p_IsDbx ? ManifestType.PecmDbx : ManifestType.PecmEbx;
        }

        public void Serialize(RimeWriter p_Writer)
        {
            p_Writer.Write((uint)Magic);
            p_Writer.Write(EntryCount);
            p_Writer.Write(EbxCount);
            p_Writer.Write(ResourceCount);
            p_Writer.Write(ChunkCount);
            p_Writer.Write(StringBlockOffset);
            p_Writer.Write(ChunkMetaOffset);
            p_Writer.Write(ChunkMetaSize);
        }
    }

    // Size = 0x8
    public class EntryRecord
    {
        public uint NameOffset { get; set; }
        public uint OriginalSize { get; set; }

        public EntryRecord(RimeReader p_Reader)
        {
            NameOffset = p_Reader.ReadUInt32();
            OriginalSize = p_Reader.ReadUInt32();
        }

        public EntryRecord()
        {
        }

        public void Serialize(RimeWriter p_Writer)
        {
            p_Writer.Write(NameOffset);
            p_Writer.Write(OriginalSize);
        }
    }

    // Size = 28
    public class ChunkEntry
    {
        public GUID Id { get; set; } // 0

        public uint LogicalOffset { get; set; } = 0;// 0x0008
        public uint LogicalSize { get; set; } = 0;// 0x0008

        /// <summary>
        /// How many bytes of chunk data the bundle stores for this entry. A chunk whose logical
        /// range starts inside a 64 KiB block (a texture streaming from a later mip, for example)
        /// stores that partial block too: (LogicalOffset &amp; 0xFFFF) + LogicalSize. Stepping over
        /// only LogicalSize put every entry after such a chunk at the wrong offset.
        /// </summary>
        public uint StoredSize => (LogicalOffset & 0xFFFF) + LogicalSize;
        

        public ChunkEntry(RimeReader p_Reader)
        {
            Id = new GUID(p_Reader);
            LogicalOffset = p_Reader.ReadUInt32();
            LogicalSize = p_Reader.ReadUInt32();
        }

        public ChunkEntry(GUID p_Id)
        {
            Id = p_Id;
        }

        public void Serialize(RimeWriter p_Writer)
        {
            Id.Serialize(p_Writer);
            p_Writer.Write(LogicalOffset);
            p_Writer.Write(LogicalSize);
        }
    }

  

    private readonly Header m_Header;
    private readonly uint m_ManifestSize;
    private List<Sha1> m_Hashes = new ();
    private List<EntryRecord> m_Records = new ();
    private List<uint> m_ResourceTypeHashes = new ();
    private List<byte[]> m_ResourceMeta = new ();
    private readonly List<ResourceRef> m_ResourceIds = new ();
    private List<ChunkEntry> m_Chunks = new ();
    private readonly Chunks.ChunkEntry.ChunkMetaEntry[] m_ChunkMeta = new Chunks.ChunkEntry.ChunkMetaEntry[0];
    private readonly byte[] m_TextBlock;
    private readonly long m_StartPosition;

    public List<EbxEntry> Ebx { get; set; } = new ();
    public List<ResourceEntry> Resources { get; set; } = new ();
    public List<BundleChunkEntry> Chunks { get; set; } = new ();

    public SuperbundleEntry ContainedSuperbundle { get; set; }
    public BundleInfo ContainedBundle { get; set; }
    public BundleInfo? PatchBundle { get; set; }
    public bool InUpdate { get; set; }

    public bool IsDbx => m_Header.IsDbx;

    IEnumerable<(string Name, ResourceType ResourceType)> IBundleContents.ResourceNames =>
        Resources.Select(p_Resource => (p_Resource.Name, (ResourceType)p_Resource.ResourceType));

    IEnumerable<GUID> IBundleContents.ChunkIds => Chunks.Select(p_Chunk => p_Chunk.Id);

    IEnumerable<(GUID Guid, int AssetNameHash)> IBundleContents.ChunkNameHashes => Chunks.Select(p_Chunk => (p_Chunk.Id, p_Chunk.Meta.AssetNameHash));

    IEnumerable<string> IBundleContents.PartitionNames => Ebx.Select(p_Partition => p_Partition.Name);

    /// <summary>The bundle's chunk meta table as stored: entries keyed by asset name hash, in no relation to the
    /// order of the chunks.</summary>
    public IReadOnlyList<Chunks.ChunkEntry.ChunkMetaEntry> ChunkMetaEntries => m_ChunkMeta;

    public BundleManifest(RimeReader p_Reader, SuperbundleEntry p_Superbundle, BundleInfo p_Bundle, bool p_InUpdate, BundleInfo? p_PatchBundle = null)
    {
        ContainedSuperbundle = p_Superbundle;
        ContainedBundle = p_Bundle;
        PatchBundle = p_PatchBundle;
        InUpdate = p_InUpdate;

        m_StartPosition = p_Reader.Position;

        m_ManifestSize = p_Reader.ReadUInt32();
        
        // Parse the header.
        m_Header = new Header(p_Reader);

        
        if (m_Header.IsDbx)
            throw new Exception($"Tried to load a dbx BundleManifest ({m_Header.Magic}).");
        
        if (!m_Header.IsEbx)
            throw new Exception($"Tried to load an unsupported BundleManifest ({m_Header.Magic}).");

        if (m_Header.IsEbx)
        {
            // Read the contained entry SHA1s
            for (var i = 0; i < m_Header.EntryCount; ++i)
                m_Hashes.Add(Shared.Hash(new Sha1(p_Reader)));
        }

        // Read all the entry records
        for (var i = 0; i < m_Header.EbxCount + m_Header.ResourceCount; ++i)
            m_Records.Add(new EntryRecord(p_Reader));

        // Read all the resource type hashes
        for (var i = 0; i < m_Header.ResourceCount; ++i)
            m_ResourceTypeHashes.Add(p_Reader.ReadUInt32());

        // Read all the resource metas
        // turbo bulk headers | useful for later fb formats..
        for (var i = 0; i < m_Header.ResourceCount; ++i)
            m_ResourceMeta.Add(p_Reader.ReadBytes(0x10));
        
        // Read all the resource refs
        for (var i = 0; i < m_Header.ResourceCount; ++i)
            m_ResourceIds.Add(new ResourceRef(p_Reader));
        
        // Read all the chunk info
        for (var i = 0; i < m_Header.ChunkCount; ++i)
            m_Chunks.Add(new ChunkEntry(p_Reader));

        // Read the chunk meta
        if (m_Header.ChunkMetaSize > 0)
        {
            using var s_ChunkMetaReader = new LimitedRimeReader(p_Reader, m_Header.ChunkMetaSize, false);
            var (s_ChunkMeta, _) = DbObjectConverter.FromDbObjectReader<Chunks.ChunkEntry.ChunkMetaContainer>(s_ChunkMetaReader);

            if (s_ChunkMeta.ChunkMeta.Length != m_Header.ChunkCount)
                throw new Exception($"Bundle missing chunk meta. Expected {m_Header.ChunkCount}, found {s_ChunkMeta.ChunkMeta.Length}.");
            
            m_ChunkMeta = s_ChunkMeta.ChunkMeta;
        }

        // Read the text block (can be used later to associate EntryRecords).
        m_TextBlock = p_Reader.ReadBytes((int) (m_ManifestSize - (p_Reader.Position - (m_StartPosition + 4))));

        // Prepare entries for reading.
        ParseEntries(p_Reader);

        // Clean up.
        m_TextBlock = new byte[0];
        m_Hashes = [];
        m_Records = [];
        m_ResourceTypeHashes = [];
        m_ResourceMeta = [];
        m_Chunks = [];
    }

    private void ParseEntries(RimeReader p_Reader)
    {
        // Create a reader for our text block.
        using var s_TextBlockReader = new RimeReader(new MemoryStream(m_TextBlock), Endianness.BigEndian);

        // Align reader to 16 bytes.
        //p_Reader.Align(16);
        
#if DEBUG
        var s_TotalEbxSize = m_Records.Take(m_Header.EbxCount).Sum(x => x.OriginalSize);

        var s_TotalResourceSize =
            m_Records.Skip(m_Header.EbxCount).Take(m_Header.ResourceCount).Sum(x => x.OriginalSize);

        var s_TotalChunkSize = m_Chunks.Sum(x => x.LogicalSize);
#endif
        // Parse ebx entries.
        for (var i = 0; i < m_Header.EbxCount; ++i)
        {
            var s_Entry = m_Records[i];
            var s_Hash = m_Hashes[i];

            // Read the name of the entry.
            s_TextBlockReader.Seek(s_Entry.NameOffset, SeekOrigin.Begin);
            var s_Name = s_TextBlockReader.ReadNullTerminatedString();

            // Get the data offset for this entry.
            var s_Offset = p_Reader.Position;

            // Create the entry.
            var s_RealEntry = new EbxEntry(s_Name, s_Hash, s_Entry, s_Offset - m_StartPosition,
                ContainedSuperbundle, this);
            Ebx.Add(s_RealEntry);
            
            
            // Skip the data, we don't need to read it right now.
            // CodecHeader skip
            
            // ok
            // so with patched reader data is alraedy unpacked
            // while normal reader you have decompress.
            
            if (PatchBundle != null && !InUpdate)
            {
                p_Reader.Seek(s_Entry.OriginalSize, SeekOrigin.Current);
            }
            else
            {
                long s_CurrentSize = 0;
                while (s_CurrentSize < s_Entry.OriginalSize)
                {
                    var s_Codec = new CodecHeader(p_Reader);
                    p_Reader.Seek(s_Codec.PackedSize, SeekOrigin.Current);
                
                    s_CurrentSize += s_Codec.UnpackedSize;
                }    
            }

            
        }

        // Parse resource entries.
        for (var i = 0; i < m_Header.ResourceCount; ++i)
        {
            var s_EntryIndex = i + m_Header.EbxCount;
            var s_Entry = m_Records[s_EntryIndex];
            var s_Hash = m_Hashes[s_EntryIndex];

            // Read the name of the entry.
            s_TextBlockReader.Seek(s_Entry.NameOffset, SeekOrigin.Begin);
            var s_Name = s_TextBlockReader.ReadNullTerminatedString();

            // Get the resource type and meta.
            var s_ResourceType = m_ResourceTypeHashes[i];
            var s_ResourceMeta = m_ResourceMeta[i];
            var s_ResourceId = m_ResourceIds[i];

            // Get the data offset for this entry.
            var s_Offset = p_Reader.Position;
            
            // Create the entry.
            var s_RealEntry = new ResourceEntry(s_Name, s_Hash, s_ResourceType, s_ResourceMeta, s_ResourceId, s_Entry,
                s_Offset - m_StartPosition, ContainedSuperbundle, this);
            Resources.Add(s_RealEntry);

            // Skip the data, we don't need to read it right now.
            // CodecHeader skip
            
            if (PatchBundle != null && !InUpdate)
            {
                p_Reader.Seek(s_Entry.OriginalSize, SeekOrigin.Current);
            }
            else
            {
                long s_CurrentSize = 0;
                while (s_CurrentSize < s_Entry.OriginalSize)
                {
                    var s_Codec = new CodecHeader(p_Reader);
                    p_Reader.Seek(s_Codec.PackedSize, SeekOrigin.Current);
                
                    s_CurrentSize += s_Codec.UnpackedSize;
                }    
            }

        }

        // Parse chunk entries.
        for (var i = 0; i < m_Header.ChunkCount; ++i)
        {
            var s_EntryIndex = i + m_Header.EbxCount + m_Header.ResourceCount;
            var s_Hash = m_Hashes[s_EntryIndex];

            // Get the chunk info.
            var s_ChunkEntry = m_Chunks[i];
            
            // Get the chunk meta. 
            var s_ChunkMeta = m_ChunkMeta[i];

            // Get the data offset for this entry.
            var s_Offset = p_Reader.Position;

            var s_RealEntry = new BundleChunkEntry(s_Hash, s_ChunkEntry, s_Offset - m_StartPosition, 
                ContainedSuperbundle, this, s_ChunkMeta);
            Chunks.Add(s_RealEntry);

            // Skip the data, we don't need to read it right now.
            // TODO: What do do here?
            if (PatchBundle != null && !InUpdate)
            {
                p_Reader.Seek(s_ChunkEntry.StoredSize, SeekOrigin.Current);
            }
            else
            {
                long s_CurrentSize = 0;
                while (s_CurrentSize < s_ChunkEntry.StoredSize)
                {
                    var s_Codec = new CodecHeader(p_Reader);
                    p_Reader.Seek(s_Codec.PackedSize, SeekOrigin.Current);

                    s_CurrentSize += s_Codec.UnpackedSize;
                }                   
            }
        }
    }
}