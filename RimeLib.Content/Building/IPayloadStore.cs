using System;
using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Building
{
    /// <summary>Takes the payloads of cas bundles, which then only refer to them.</summary>
    public interface IPayloadStore : IDisposable
    {
        /// <summary>Keeps the payload, whose sha1 this is, unless it is there already.</summary>
        void Add(Sha1 p_Hash, byte[] p_Data);

        /// <summary>Makes what was added findable. Until then a reader sees the store as it was.</summary>
        void Save();
    }
}
