using System.Diagnostics.CodeAnalysis;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Building
{
    /// <summary>A resource to build from bytes in memory, with the meta it is shipped with, if any.</summary>
    public sealed class MemoryResource : MemoryObject, IResourceObject
    {
        private readonly string m_Name;
        private readonly ResourceType m_Type;
        private readonly byte[]? m_Meta;

        public MemoryResource(string p_Name, byte[] p_Data, ResourceType p_Type, byte[]? p_Meta) : base(p_Data)
        {
            m_Name = p_Name;
            m_Type = p_Type;
            m_Meta = p_Meta;
        }

        public ResourceType GetResourceType() => m_Type;

        public ResourceRef GetId(string? p_Name = null) => new(p_Name ?? m_Name, this);

        public bool TryGetMeta([NotNullWhen(true)] out byte[]? p_Meta)
        {
            p_Meta = m_Meta;
            return p_Meta != null;
        }
    }
}
