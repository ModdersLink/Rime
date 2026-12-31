using System;
using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using RimeLib.IO;

// Testing

namespace RimeLib.Frostbite.Core
{
    /// <summary>
    /// Implementation of fb::Sha1
    /// </summary>
    [Serializable]
    public class Sha1 : ISerializable, IFbSerializable, IEquatable<Sha1>
    {
        // Not an array: a mounted game holds millions of hashes.
        private ulong m_Start;
        private ulong m_Middle;
        private uint m_End;

        /// <summary>
        /// Sha1 hash in byte array
        /// </summary>
        public byte[] Hash
        {
            get
            {
                var s_Hash = new byte[20];
                BinaryPrimitives.WriteUInt64LittleEndian(s_Hash, m_Start);
                BinaryPrimitives.WriteUInt64LittleEndian(s_Hash.AsSpan(8), m_Middle);
                BinaryPrimitives.WriteUInt32LittleEndian(s_Hash.AsSpan(16), m_End);
                return s_Hash;
            }
            private set
            {
                m_Start = BinaryPrimitives.ReadUInt64LittleEndian(value);
                m_Middle = BinaryPrimitives.ReadUInt64LittleEndian(value.AsSpan(8));
                m_End = BinaryPrimitives.ReadUInt32LittleEndian(value.AsSpan(16));
            }
        }

        /// <summary>
        /// Default constructor
        /// </summary>
        public Sha1()
        {
        }

        /// <summary>
        /// Constructor that reads a sha1 object from an opened reader
        /// </summary>
        /// <param name="p_Reader">Reader opened to the position of a sha1 object</param>
        public Sha1(RimeReader p_Reader)
        {
            Deserialize(p_Reader);
        }

        /// <summary>
        /// Constructor to create a sha1 from a hex string (no dashes or spaces)
        /// </summary>
        /// <param name="p_ParseString">Hex string of a sha1</param>
        public Sha1(string p_ParseString)
        {
            if (p_ParseString.Length != 40)
                return;

            Hash = Enumerable.Range(0, p_ParseString.Length)
                .Where(p_X => p_X % 2 == 0)
                .Select(p_X => Convert.ToByte(p_ParseString.Substring(p_X, 2), 16))
                .ToArray();
        }

        /// <summary>
        /// Constructor by passing a sha1 byte array
        /// </summary>
        /// <param name="p_Sha">Byte array with a length of 20 representing a sha1 object</param>
        public Sha1(byte[] p_Sha)
        {
            if (p_Sha.Length != 20)
                throw new ArgumentException("Data is not the correct length of a SHA1 hash.");

            Hash = p_Sha;
        }

        /// <summary>
        /// Constructor for what GetObjectData wrote
        /// </summary>
        protected Sha1(SerializationInfo p_Info, StreamingContext p_Context) : this(p_Info.GetString("fb::Sha1") ?? "")
        {
        }

        /// <summary>
        /// ToString
        /// </summary>
        /// <returns>Hex string of the hash</returns>
        public override string ToString()
        {
            return Regex.Replace(BitConverter.ToString(Hash), @"[\0\-]", "", RegexOptions.None);
        }
        
        /// <summary>
        /// Sha1 equals
        /// </summary>
        /// <param name="p_Obj">Object to compare to this hash</param>
        /// <returns>True if equal, false otherwise</returns>
        public override bool Equals(object? p_Obj)
        {
            return p_Obj is Sha1 s_Sha1 && Equals(s_Sha1);
        }

        /// <summary>
        /// Sha1 equals
        /// </summary>
        /// <param name="p_Other">Hash to compare to this hash</param>
        /// <returns>True if equal, false otherwise</returns>
        public bool Equals(Sha1? p_Other)
        {
            if (p_Other is null)
                return false;

            return m_Start == p_Other.m_Start && m_Middle == p_Other.m_Middle && m_End == p_Other.m_End;
        }

        /// <summary>
        /// Gets the hash code
        /// </summary>
        /// <returns>Hash code</returns>
        public override int GetHashCode()
        {
            // A SHA1 is already uniformly distributed, so its first four bytes make a good hash code for
            // the catalog lookups (hundreds of thousands of entries keyed by Sha1).
            return (int)m_Start;
        }

        /// <summary>
        /// Gets the object data
        /// </summary>
        /// <param name="p_Info">Serialization information</param>
        /// <param name="p_Context">Streaming context</param>
        public virtual void GetObjectData(SerializationInfo p_Info, StreamingContext p_Context)
        {
            p_Info.AddValue("fb::Sha1", ToString(), typeof(string));
        }

        /// <summary>
        /// Writes the sha1 hash to an opened writer
        /// </summary>
        /// <param name="p_Writer">Writer opened to the position to where the hash is going to be written</param>
        /// <returns>True on success, false otherwise</returns>
        public bool Serialize(RimeWriter p_Writer)
        {
            p_Writer.Write(Hash);
            return true;
        }

        /// <summary>
        /// Serializes the hash to a byte array
        /// </summary>
        /// <returns>Byte array containing the sha1 hash</returns>
        public bool Serialize([NotNullWhen(true)] out byte[]? p_Data)
        {
            p_Data = null;

            using (var s_Writer = new RimeWriter(new MemoryStream()))
            {
                if (!Serialize(s_Writer))
                    return false;

                s_Writer.Flush();
                p_Data = ((MemoryStream) s_Writer.BaseStream).ToArray();
            }

            return true;
        }

        public void Deserialize(RimeReader p_Reader)
        {
            Hash = p_Reader.ReadBytes(20);
        }

        public void Deserialize(byte[] p_Data)
        {
            throw new NotImplementedException();
        }

        public static Sha1 FromData(byte[] p_Data)
        {
            using (System.Security.Cryptography.SHA1 s_Sha1Hash = System.Security.Cryptography.SHA1.Create())
            {
                return new Sha1
                {
                    Hash = s_Sha1Hash.ComputeHash(p_Data)
                };
            }
        }
    }
}
