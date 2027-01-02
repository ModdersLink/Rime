using System;
using System.IO;
using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Building
{
    /// <summary>
    /// A folder with cas files and a catalog of its own, where superbundles keep the data that the game does not have. Equal
    /// data is there once, and the results of conversions are found again. One process at a time writes to it.
    /// </summary>
    public interface IContentStore : IEngineInterface, IDisposable
    {
        /// <summary>Opens or creates the store. What a stopped run left behind is deleted.</summary>
        void Open(string p_Folder);

        /// <summary>Stores the data, compressed as the engine stores it or as it is.</summary>
        StoredData Add(Stream p_Data, bool p_Compress);

        /// <summary>The result that an earlier conversion with the same inputs stored, or the one stored now.</summary>
        StoredData Convert(Sha1 p_Inputs, Func<StoredData> p_Convert);

        /// <summary>The stored bytes.</summary>
        byte[] Read(Sha1 p_Hash);

        /// <summary>Makes what was added since the last time part of the store.</summary>
        void Commit();
    }

    /// <summary>Data in a store. The hash and the size are those of the stored bytes.</summary>
    public readonly record struct StoredData(Sha1 Hash, long Size, long OriginalSize);
}
