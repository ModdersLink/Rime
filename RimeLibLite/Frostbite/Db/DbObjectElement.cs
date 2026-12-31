using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.IO.Conversion;

namespace RimeLib.Frostbite.Db
{
    public class DbObjectElement<T>
    {
        public string FieldName => m_Element.FieldName;

        public T Value => (T) m_Element.Value;

        private readonly DbObjectElement m_Element;

        internal DbObjectElement(DbObjectElement p_Element)
        {
            m_Element = p_Element;
            // TODO: Add type checks!
        }

        public static implicit operator DbObjectElement(DbObjectElement<T> p_Element)
        {
            return p_Element.m_Element;
        }

        public static implicit operator T(DbObjectElement<T> p_Element)
        {
            return (T) p_Element.m_Element.Value;
        }
    }

    /// <summary>
    /// Implementation of fb::DbObjectElement
    /// </summary>
    [JsonConverter(typeof(DbObjectJsonConverter))]
    public class DbObjectElement : IFbSerializable
    {
        /// <summary>
        /// Field name
        /// </summary>
        public string FieldName { get; set; } = string.Empty;

        /// <summary>
        /// Object type
        /// </summary>
        public DbObjectType Type { get; set; } = DbObjectType.Eoo;

        public bool IsNull => Type == DbObjectType.Null;

        private object? m_ObjectValue;
        private byte m_Int8Value;
        private int m_Int32Value;
        private long m_Int64Value;
        private float m_FloatValue;
        private double m_DoubleValue;
        private string m_StringValue = "";

        public object Value
        {
            get
            {
                switch (Type)
                {
                    case DbObjectType.Null:
                        return 0;

                    case DbObjectType.Bool:
                        return m_Int8Value != 0;

                    case DbObjectType.String:
                        return m_StringValue;

                    case DbObjectType.Integer:
                        return m_Int32Value;

                    case DbObjectType.Long:
                    case DbObjectType.VarInt:
                        return m_Int64Value;

                    case DbObjectType.Float:
                        return m_FloatValue;

                    case DbObjectType.Double:
                        return m_DoubleValue;

                    case DbObjectType.Object | DbObjectType.Anonymous:
                    case DbObjectType.Array:
                    case DbObjectType.Object:
                    case DbObjectType.HomoArray:
                    case DbObjectType.ObjectId:
                    case DbObjectType.Timestamp:
                    case DbObjectType.RecordId:
                    case DbObjectType.Sha1:
                    case DbObjectType.Guid:
                    case DbObjectType.Blob:
                    case DbObjectType.Attachment:
                    case DbObjectType.Timespan:
                        return m_ObjectValue!;

                    default:
                        throw new NotImplementedException();
                }
            }
        }

        /// <summary>
        /// Default constructor
        /// </summary>
        public DbObjectElement()
        {
        }

        public DbObjectElement(string p_FieldName)
        {
            Type = DbObjectType.Null;
            FieldName = p_FieldName;
        }

        public DbObjectElement(string p_FieldName, DbObject p_Object, bool p_Array = false)
        {
            m_ObjectValue = p_Object;
            Type = p_Array ? DbObjectType.Array : DbObjectType.Object;
            FieldName = p_FieldName;
        }

        /// <summary>
        /// Create an Anonymous Object or Array.
        /// </summary>
        public DbObjectElement(DbObject p_Object, bool p_Array = false)
        {
            m_ObjectValue = p_Object;
            Type = p_Array ? DbObjectType.Array : DbObjectType.Object;
            Type |= DbObjectType.Anonymous;
        }

        public DbObjectElement(string p_FieldName, byte[] p_Data)
        {
            m_ObjectValue = p_Data;
            Type = DbObjectType.Blob;
            FieldName = p_FieldName;
        }

        public DbObjectElement(string p_FieldName, int p_Value)
        {
            m_Int32Value = p_Value;
            Type = DbObjectType.Integer;
            FieldName = p_FieldName;
        }

        public DbObjectElement(string p_FieldName, float p_Value)
        {
            m_FloatValue = p_Value;
            Type = DbObjectType.Float;
            FieldName = p_FieldName;
        }

        public DbObjectElement(string p_FieldName, double p_Value)
        {
            m_DoubleValue = p_Value;
            Type = DbObjectType.Double;
            FieldName = p_FieldName;
        }

        public DbObjectElement(string p_FieldName, long p_Value, bool p_VariableLength = false)
        {
            m_Int64Value = p_Value;
            Type = p_VariableLength ? DbObjectType.VarInt : DbObjectType.Long;
            FieldName = p_FieldName;
        }

        public DbObjectElement(string p_FieldName, Sha1 p_Hash)
        {
            m_ObjectValue = p_Hash;
            Type = DbObjectType.Sha1;
            FieldName = p_FieldName;
        }

        /// <summary>
        /// Create new DbObjectElement from Guid
        /// </summary>
        /// <param name="p_FieldName">Field name</param>
        /// <param name="p_Id">Id</param>
        public DbObjectElement(string p_FieldName, GUID p_Id)
        {
            m_ObjectValue = p_Id;
            Type = DbObjectType.Guid;
            FieldName = p_FieldName;
        }

        public DbObjectElement(string p_FieldName, ObjectId p_Value)
        {
            m_ObjectValue = p_Value;
            Type = DbObjectType.ObjectId;
            FieldName = p_FieldName;
        }

        public DbObjectElement(string p_FieldName, DbObjectTimestamp p_Value)
        {
            m_ObjectValue = p_Value;
            Type = DbObjectType.Timestamp;
            FieldName = p_FieldName;
        }

        public DbObjectElement(string p_FieldName, DbObjectTimespan p_Value)
        {
            m_ObjectValue = p_Value;
            Type = DbObjectType.Timespan;
            FieldName = p_FieldName;
        }

        public DbObjectElement(string p_FieldName, RecordId p_Value)
        {
            m_ObjectValue = p_Value;
            Type = DbObjectType.RecordId;
            FieldName = p_FieldName;
        }

        /// <summary>
        /// Create a new DbObjectElement from string value
        /// </summary>
        /// <param name="p_FieldName">Field name</param>
        /// <param name="p_Value">Value</param>
        public DbObjectElement(string p_FieldName, string p_Value)
        {
            m_StringValue = p_Value;
            Type = DbObjectType.String;
            FieldName = p_FieldName;
        }

        /// <summary>
        /// Create a new DbObjectElement from bool value
        /// </summary>
        /// <param name="p_FieldName">Field name</param>
        /// <param name="p_Value">Value</param>
        public DbObjectElement(string p_FieldName, bool p_Value)
        {
            m_Int8Value = p_Value ? (byte) 1 : (byte) 0;
            Type = DbObjectType.Bool;
            FieldName = p_FieldName;
        }

        /// <summary>
        /// Constructor to read a object element from an opened reader
        /// </summary>
        /// <param name="p_Reader">Reader opened to the position of a object element</param>
        public DbObjectElement(RimeReader p_Reader)
        {
            FieldName = "";
            Deserialize(p_Reader);
        }

        /// <summary>
        /// Parses a 4x4 matrix
        /// </summary>
        /// <param name="p_Reader">Reader opened to the position of a matrix4x4 object</param>
        private void ParseMatrix44(RimeReader p_Reader)
        {
            m_ObjectValue = new Matrix44(p_Reader);
        }

        // Parsing
        private void ParseString(RimeReader p_Reader)
        {
            var s_StringLen = (int) p_Reader.Decode7Bit(out _);
            m_StringValue = Encoding.UTF8.GetString(p_Reader.ReadBytes(s_StringLen)).Replace("\0", "");
        }

        private void ParseObject(RimeReader p_Reader)
        {
            var s_ObjectSize = (int) p_Reader.Decode7Bit(out _);

            // The outermost object is read whole, those in it from its data.
            var s_Reader = p_Reader.BaseStream is MemoryStream ? p_Reader : new RimeReader(new MemoryStream(p_Reader.ReadBytes(s_ObjectSize)));
            var s_End = s_Reader.Position + s_ObjectSize;
            m_ObjectValue = new DbObject(s_Reader, s_ObjectSize);
            s_Reader.Seek(s_End, SeekOrigin.Begin);
        }

        private void ParseHomoArray(RimeReader p_Reader)
        {
            ParseUnknown();
        }

        private void ParseObjectId(RimeReader p_Reader)
        {
            m_ObjectValue = new ObjectId(p_Reader);
        }

        private void ParseBool(RimeReader p_Reader)
        {
            m_Int8Value = p_Reader.ReadUByte();
        }

        private void ParseInteger(RimeReader p_Reader)
        {
            m_Int32Value = p_Reader.ReadInt32();
        }

        private void ParseLong(RimeReader p_Reader)
        {
            m_Int64Value = p_Reader.ReadInt64();
        }

        private void ParseVarInt(RimeReader p_Reader)
        {
            var s_Value = p_Reader.DecodeZigZag64(out _);
            m_Int64Value = s_Value;
        }

        private void ParseFloat(RimeReader p_Reader)
        {
            m_FloatValue = p_Reader.ReadSingle();
        }

        private void ParseDouble(RimeReader p_Reader)
        {
            m_DoubleValue = p_Reader.ReadDouble();
        }

        private void ParseTimestamp(RimeReader p_Reader)
        {
            m_ObjectValue = new DbObjectTimestamp(p_Reader);
        }

        private void ParseRecordId(RimeReader p_Reader)
        {
            m_ObjectValue = new RecordId(p_Reader);
        }

        private void ParseGuid(RimeReader p_Reader)
        {
            m_ObjectValue = new GUID(p_Reader);
        }

        private void ParseSha1(RimeReader p_Reader)
        {
            m_ObjectValue = new Sha1(p_Reader);
        }

        private void ParseBlob(RimeReader p_Reader)
        {
            var s_BlobLen = (int) p_Reader.Decode7Bit(out _);
            m_ObjectValue = p_Reader.ReadBytes(s_BlobLen);
        }

        private void ParseAttachment(RimeReader p_Reader)
        {
            // TODO: Do we need to handle this differently?
            m_ObjectValue = new Sha1(p_Reader);
        }

        private void ParseTimespan(RimeReader p_Reader)
        {
            m_ObjectValue = new DbObjectTimespan(p_Reader.DecodeZigZag64(out _));
        }

        private void ParseUnknown()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// ToString
        /// </summary>
        /// <returns>Fieldname and object element</returns>
        public override string ToString()
        {
            if (string.IsNullOrWhiteSpace(FieldName))
                return JsonConvert.SerializeObject(this);
            
            return FieldName + " = " + JsonConvert.SerializeObject(this);
        }

        #region Serialization
        /// <summary>
        /// Writes a DbObjectElement to an opened writer
        /// </summary>
        /// <param name="p_Writer">Writer opened to the position of this object element</param>
        /// <returns>True on success, false otherwise</returns>
        public bool Serialize(RimeWriter p_Writer)
        {
            if (Type == DbObjectType.Eoo)
                return true;

            var s_Type = Type;

            var s_HasName = !string.IsNullOrWhiteSpace(FieldName);

            if (!s_HasName)
                s_Type |= DbObjectType.Anonymous;

            //s_Type |= DbObjectType.Mask;

            p_Writer.Write((byte) s_Type);

            if (s_HasName)
                p_Writer.WriteNullTerminatedString(FieldName);

            switch (Type)
            {
                case DbObjectType.Null:
                    return true;

                case DbObjectType.Array:
                case DbObjectType.Object:
                case DbObjectType.Object | DbObjectType.Anonymous:
                    return SerializeObject(p_Writer);

                case DbObjectType.HomoArray:
                    return SerializeObject(p_Writer);

                case DbObjectType.ObjectId:
                    return SerializeObjectId(p_Writer);

                case DbObjectType.Bool:
                    return SerializeBool(p_Writer);

                case DbObjectType.String:
                    return SerializeString(p_Writer);

                case DbObjectType.Integer:
                    return SerializeInteger(p_Writer);

                case DbObjectType.Long:
                    return SerializeLong(p_Writer);

                case DbObjectType.VarInt:
                    return SerializeVarInt(p_Writer);

                case DbObjectType.Float:
                    return SerializeFloat(p_Writer);

                case DbObjectType.Double:
                    return SerializeDouble(p_Writer);

                case DbObjectType.Timestamp:
                    return SerializeTimestamp(p_Writer);

                case DbObjectType.RecordId:
                    return SerializeRecordId(p_Writer);

                case DbObjectType.Guid:
                    return SerializeGuid(p_Writer);

                case DbObjectType.Sha1:
                    return SerializeSha1(p_Writer);

                case DbObjectType.Blob:
                    return SerializeBlob(p_Writer);

                case DbObjectType.Attachment:
                    return SerializeAttachment(p_Writer);

                case DbObjectType.Timespan:
                    return SerializeTimespan(p_Writer);

                default:
                    throw new NotImplementedException();
            }
        }

        /// <summary>
        /// Serializes this object element to a byte array
        /// </summary>
        /// <returns>byte array containing the serialized data</returns>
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
            var s_Type = ReadHeader(p_Reader, out var s_FieldName);
            DeserializeValue(p_Reader, s_Type, s_FieldName);
        }

        /// <summary>Reads an element's type and name, and leaves the reader at its value.</summary>
        internal static DbObjectType ReadHeader(RimeReader p_Reader, out string p_FieldName)
        {
            var s_Type = (DbObjectType) p_Reader.ReadUByte();
            var s_IsNamed = (s_Type & DbObjectType.Mask) != DbObjectType.Eoo && (s_Type & DbObjectType.Anonymous) == 0;
            p_FieldName = s_IsNamed ? p_Reader.ReadNullTerminatedString() : "";

            return s_Type & DbObjectType.Mask;
        }

        internal void DeserializeValue(RimeReader p_Reader, DbObjectType p_Type, string p_FieldName)
        {
            Type = p_Type;
            FieldName = p_FieldName;

            // Parse the rest of the data.
            switch (Type)
            {
                case DbObjectType.Eoo:
                case DbObjectType.InternalMax:
                case DbObjectType.Null:
                    break;

                case DbObjectType.Array:
                case DbObjectType.Object:
                    ParseObject(p_Reader);
                    break;

                case DbObjectType.HomoArray:
                    ParseObject(p_Reader);
                    break;

                case DbObjectType.ObjectId:
                    ParseObjectId(p_Reader);
                    break;

                case DbObjectType.Bool:
                    ParseBool(p_Reader);
                    break;

                case DbObjectType.String:
                    ParseString(p_Reader);
                    break;

                case DbObjectType.Integer:
                    ParseInteger(p_Reader);
                    break;

                case DbObjectType.Long:
                    ParseLong(p_Reader);
                    break;

                case DbObjectType.VarInt:
                    ParseVarInt(p_Reader);
                    break;

                case DbObjectType.Float:
                    ParseFloat(p_Reader);
                    break;

                case DbObjectType.Double:
                    ParseDouble(p_Reader);
                    break;

                case DbObjectType.Timestamp:
                    ParseTimestamp(p_Reader);
                    break;

                case DbObjectType.RecordId:
                    ParseRecordId(p_Reader);
                    break;

                case DbObjectType.Guid:
                    ParseGuid(p_Reader);
                    break;

                case DbObjectType.Sha1:
                    ParseSha1(p_Reader);
                    break;

                case DbObjectType.Blob:
                    ParseBlob(p_Reader);
                    break;

                case DbObjectType.Attachment:
                    ParseAttachment(p_Reader);
                    break;

                case DbObjectType.Timespan:
                    ParseTimespan(p_Reader);
                    break;

                case DbObjectType.Matrix44:
                    ParseMatrix44(p_Reader);
                    break;

                default:
                    // TODO: Exception error message.
                    throw new NotImplementedException();
            }
        }

        public void Deserialize(byte[] p_Data)
        {
            using (var s_Reader = new RimeReader(new MemoryStream(p_Data)))
                Deserialize(s_Reader);
        }

        private bool SerializeString(RimeWriter p_Writer)
        {
            p_Writer.Encode7Bit((uint) (m_StringValue.Length + 1));

            p_Writer.Write(Encoding.ASCII.GetBytes(m_StringValue));
            p_Writer.Write((byte) 0);

            return true;
        }

        // the sizes of the objects being serialized (one top-level serialization; per thread)
        [ThreadStatic] private static Dictionary<DbObject, long>? t_Sizes;

        private static int VarIntSize(uint p_Value)
        {
            var s_Size = 1;
            while ((p_Value >>= 7) != 0) ++s_Size;
            return s_Size;
        }

        /// <summary>The bytes <see cref="Serialize(RimeWriter)"/> writes for this element (to a little-endian
        /// <see cref="RimeWriter"/>, as nested objects are written).</summary>
        internal long SerializedSize(Dictionary<DbObject, long> p_Sizes)
        {
            if (Type == DbObjectType.Eoo)
                return 0;

            var s_HasName = !string.IsNullOrWhiteSpace(FieldName);
            long s_Head = 1 + (s_HasName ? Encoding.UTF8.GetByteCount(FieldName) + 1 : 0);
            switch (Type)
            {
                case DbObjectType.Array:
                case DbObjectType.Object:
                case DbObjectType.Object | DbObjectType.Anonymous:
                case DbObjectType.HomoArray:
                    var s_Child = ((DbObject) m_ObjectValue!).SerializedSize(p_Sizes);
                    return s_Head + VarIntSize((uint) s_Child + 1) + s_Child + 1;
                case DbObjectType.Blob:
                    var s_Length = ((byte[]) m_ObjectValue!).Length;
                    return s_Head + VarIntSize((uint) s_Length) + s_Length;
                default:
                    // a small leaf: measured by writing it
                    using (var s_Scratch = new RimeWriter(new MemoryStream()))
                    {
                        Serialize(s_Scratch);
                        s_Scratch.Flush();
                        return s_Scratch.BaseStream.Length;
                    }
            }
        }

        private bool SerializeObject(RimeWriter p_Writer)
        {
            var s_Value = (DbObject) m_ObjectValue!;

            // Into a plain little-endian writer (what the nested objects were always written with), straight: the size
            // first, then the elements. Serializing each nested object into its own buffer copied a bundle's inline
            // payloads once per nesting level, the buffers regrowing all the way.
            if (p_Writer.GetType() == typeof(RimeWriter) && p_Writer.Endianness == Endianness.LittleEndian)
            {
                var s_Outer = t_Sizes == null;
                if (s_Outer)
                    t_Sizes = new Dictionary<DbObject, long>(ReferenceEqualityComparer.Instance);
                try
                {
                    var s_Size = s_Value.SerializedSize(t_Sizes!);
                    p_Writer.Encode7Bit((uint) s_Size + 1);
                    var s_Start = p_Writer.BaseStream.CanSeek ? p_Writer.BaseStream.Position : -1;
                    s_Value.Serialize(p_Writer);
                    if (s_Start >= 0 && p_Writer.BaseStream.Position - s_Start != s_Size)
                        throw new InvalidOperationException($"DbObject wrote {p_Writer.BaseStream.Position - s_Start} bytes, sized {s_Size}.");
                    p_Writer.Write((byte) 0x00);
                    return true;
                }
                finally
                {
                    if (s_Outer)
                        t_Sizes = null;
                }
            }

            var s_SerializedObject = s_Value.Serialize();

            p_Writer.Encode7Bit((uint) s_SerializedObject.Length + 1);
            p_Writer.Write(s_SerializedObject);

            p_Writer.Write((byte) 0x00);

            return true;
        }

        private bool SerializeHomoArray(RimeWriter p_Writer)
        {
            SerializeUnknown();
            return false;
        }

        private bool SerializeObjectId(RimeWriter p_Writer)
        {
            var s_Value = (ObjectId) m_ObjectValue!;
            return s_Value.Serialize(p_Writer);
        }

        private bool SerializeBool(RimeWriter p_Writer)
        {
            p_Writer.Write(m_Int8Value);
            return true;
        }

        private bool SerializeInteger(RimeWriter p_Writer)
        {
            p_Writer.Write(m_Int32Value);
            return true;
        }

        private bool SerializeLong(RimeWriter p_Writer)
        {
            p_Writer.Write(m_Int64Value);
            return true;
        }

        private bool SerializeVarInt(RimeWriter p_Writer)
        {
            p_Writer.EncodeZigZag(m_Int64Value);
            return true;
        }

        private bool SerializeFloat(RimeWriter p_Writer)
        {
            p_Writer.Write(m_FloatValue);
            return true;
        }

        private bool SerializeDouble(RimeWriter p_Writer)
        {
            p_Writer.Write(m_DoubleValue);
            return true;
        }

        private bool SerializeTimestamp(RimeWriter p_Writer)
        {
            var s_Value = (DbObjectTimestamp) m_ObjectValue!;
            return s_Value.Serialize(p_Writer);
        }

        private bool SerializeRecordId(RimeWriter p_Writer)
        {
            var s_Value = (RecordId) m_ObjectValue!;
            return s_Value.Serialize(p_Writer);
        }

        private bool SerializeGuid(RimeWriter p_Writer)
        {
            var s_Value = (GUID) m_ObjectValue!;
            return s_Value.Serialize(p_Writer);
        }

        private bool SerializeSha1(RimeWriter p_Writer)
        {
            var s_Value = (Sha1) m_ObjectValue!;
            return s_Value.Serialize(p_Writer);
        }

        private bool SerializeBlob(RimeWriter p_Writer)
        {
            var s_Value = (byte[]) m_ObjectValue!;

            p_Writer.Encode7Bit((uint) s_Value.Length);
            p_Writer.Write(s_Value);

            return true;
        }

        private bool SerializeAttachment(RimeWriter p_Writer)
        {
            // TODO: Do we need to handle this differently.
            var s_Value = (Sha1) m_ObjectValue!;
            return s_Value.Serialize(p_Writer);
        }

        private bool SerializeTimespan(RimeWriter p_Writer)
        {
            var s_Value = (DbObjectTimespan) m_ObjectValue!;
            return s_Value.Serialize(p_Writer);
        }

        private bool SerializeUnknown()
        {
            throw new NotImplementedException();
        }

        #endregion

        public bool TryGetSpecialization<T>(out DbObjectElement<T> p_Element)
        {
            // TODO: Add type validation.
            p_Element = new DbObjectElement<T>(this);
            return true;
        }
    }
}
