using System.Diagnostics.CodeAnalysis;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Frostbite2016_4.Frostbite.Bundles;
using RimeLib.Content.Frostbite2016_4.Frostbite.Cas;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2016_4.Mounting;

/// <summary>An entry as one bundle, or a superbundle itself, has it. There can be millions of these.</summary>
internal class ObjectVariant(StoredEntry p_Entry, string p_Superbundle, string? p_Bundle) : IObjectVariant
{
    protected StoredEntry Entry { get; } = p_Entry;

    /// <summary>The entry this is, with the place it is stored at.</summary>
    internal StoredEntry Stored => Entry;

    public bool Cas => true;

    public RimeReader GetReader()
    {
        if (Entry.Location.Size == 0)
            return new RimeReader(new MemoryStream([], false));

        var s_Reader = new CodecRimeReader(CasStorage.Open(Entry.Location));
        return new LimitedRimeReader(s_Reader, s_Reader.Length);
    }

    public long GetSize()
    {
        if (Entry.Size != null)
            return Entry.Size.Value;

        using var s_Reader = GetReader();
        return s_Reader.Length;
    }

    public Sha1? GetSha1() => Entry.Hash;
    public string GetContainedSuperbundle() => p_Superbundle;
    public string? GetContainedBundle() => p_Bundle;
}

internal sealed class ResourceVariant(ResourceEntry p_Entry, string p_Superbundle, string p_Bundle) : ObjectVariant(p_Entry, p_Superbundle, p_Bundle), IResourceVariant
{
    private new ResourceEntry Entry => (ResourceEntry)base.Entry;

    public ResourceType GetResourceType() => Entry.Type;
    public ResourceRef GetId(string? p_Name = null) => Entry.Id;

    public bool TryGetMeta([NotNullWhen(true)] out byte[]? p_Meta)
    {
        p_Meta = Entry.Meta;
        return true;
    }
}

/// <summary>A chunk of a bundle, or one a superbundle lists itself, which has no chunk entry.</summary>
internal sealed class ChunkVariant(StoredEntry p_Entry, string p_Superbundle, string? p_Bundle) : ObjectVariant(p_Entry, p_Superbundle, p_Bundle), IChunkVariant
{
    private new ChunkEntry? Entry => base.Entry as ChunkEntry;

    public bool TryGetMeta([NotNullWhen(true)] out DbObject? p_Meta)
    {
        p_Meta = Entry?.Meta.ToDbObject();
        return p_Meta != null;
    }

    // A bundle's entry holds just the part it needs, so there is no range to take out of it
    public uint GetRangeStart() => 0;
    public uint GetRangeEnd() => 0;
    public uint GetLogicalOffset() => Entry?.LogicalOffset ?? 0;
    public uint GetLogicalSize() => Entry?.Size ?? (uint)GetSize();
    public int? GetAssetNameHash() => Entry?.Meta.AssetNameHash;
}
