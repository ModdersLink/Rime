using System;
using System.Diagnostics.CodeAnalysis;
using RimeLib.Content.Frostbite2_0.Frostbite.Chunks;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Db;

namespace RimeLib.Content.Frostbite2_0.Mounting
{
    internal class ChunkVariant : ObjectVariant, IChunkVariant
    {
        protected ChunkEntry.ChunkMetaEntry? m_Meta;
        protected uint m_RangeStart;
        // Null until asked for when the caller did not know it: working it out means decompressing
        // the whole chunk.
        protected uint? m_RangeEnd;
        protected uint m_LogicalOffset;

        public ChunkVariant(IReadableObjectWithHash p_Readable, uint p_RangeStart, uint? p_RangeEnd, uint p_LogicalOffset, ChunkEntry.ChunkMetaEntry? p_Meta, string p_ContainedSuperbundle, string? p_ContainedBundle) :
            base(p_Readable, p_ContainedSuperbundle, p_ContainedBundle)
        {
            m_Meta = p_Meta;
            m_RangeStart = p_RangeStart;
            m_RangeEnd = p_RangeEnd;
            m_LogicalOffset = p_LogicalOffset;
        }

        public virtual IChunkVariant WithMeta(DbObject p_Meta) =>
            new ChunkVariant(m_Readable, m_RangeStart, m_RangeEnd, m_LogicalOffset, DbObjectConverter.FromDbObject<ChunkEntry.ChunkMetaEntry>(p_Meta),
                m_ContainedSuperbundle, m_ContainedBundle);

        public IChunkVariant WithPayload(IChunkVariant p_Copy) =>
            new ChunkVariant(((ChunkVariant)p_Copy).m_Readable, m_RangeStart, m_RangeEnd, m_LogicalOffset, m_Meta, m_ContainedSuperbundle, m_ContainedBundle);

        public bool TryGetMeta([NotNullWhen(true)] out DbObject? p_Meta)
        {
            p_Meta = m_Meta == null ? null : DbObjectConverter.ToDbObject(m_Meta);
            return p_Meta != null;
        }

        public virtual uint GetRangeStart()
        {
            return m_RangeStart;
        }

        public virtual uint GetRangeEnd()
        {
            return m_RangeEnd ??= (uint)m_Readable.GetSize();
        }

        public uint GetLogicalOffset()
        {
            return m_LogicalOffset;
        }

        public virtual uint GetLogicalSize()
        {
            throw new NotImplementedException();
            return 0;
        }

        public int? GetAssetNameHash()
        {
            return m_Meta?.AssetNameHash;
        }
    }
}