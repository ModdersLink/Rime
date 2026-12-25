using System;
using System.Security.Cryptography;
using System.Text;

namespace RimeLib.Content.Building
{
    /// <summary>
    /// A superbundle toc's tag derived from the superbundle's name, so two builds of the same input are
    /// byte-identical files. The tag only identifies a toc: the engine derives nothing from its value.
    /// It is an RFC 4122 version-5 UUID of the lowercase name in <see cref="Namespace"/>, the value
    /// LevelLoaderGen's toc.py derives; written through Frostbite's GUID, whose lowest bit (the compression
    /// flag) Rime always clears, so the toc holds that UUID with its last byte's low bit at 0.
    /// </summary>
    public static class TocTag
    {
        public static readonly Guid Namespace = new("9e0c5f2a-7b41-4d38-a6f0-2c8d1e5b7a93");

        public static Guid ForName(string p_SuperbundleName)
        {
            var s_Name = Encoding.UTF8.GetBytes(p_SuperbundleName.ToLowerInvariant());
            var s_Input = new byte[16 + s_Name.Length];
            Namespace.ToByteArray(true).CopyTo(s_Input, 0);
            s_Name.CopyTo(s_Input, 16);

            var s_Hash = SHA1.HashData(s_Input);
            var s_Bytes = new byte[16];
            Array.Copy(s_Hash, s_Bytes, 16);
            s_Bytes[6] = (byte)((s_Bytes[6] & 0x0F) | 0x50);   // version 5
            s_Bytes[8] = (byte)((s_Bytes[8] & 0x3F) | 0x80);   // RFC 4122 variant
            return new Guid(s_Bytes, true);
        }
    }
}
