using System;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RimeLib.Json
{
    /// <summary>
    /// Reads floats or ints from a list of numbers, or from the Base64 text of a zlib stream of their little-endian bytes,
    /// which is much shorter and faster to read.
    /// </summary>
    public sealed class NumberArrayJsonConverter<T> : JsonConverter<T[]>
        where T : unmanaged
    {
        public override T[]? Read(ref Utf8JsonReader p_Reader, Type p_Type, JsonSerializerOptions p_Options)
        {
            if (p_Reader.TokenType != JsonTokenType.String)
                return JsonSerializer.Deserialize<T[]>(ref p_Reader, JsonSerializerOptions.Web);

            using var s_Bytes = new MemoryStream();
            try
            {
                using var s_Stream = new ZLibStream(new MemoryStream(p_Reader.GetBytesFromBase64()), CompressionMode.Decompress);
                s_Stream.CopyTo(s_Bytes);
            }
            catch (InvalidDataException s_Error)
            {
                throw new JsonException("The numbers are not a zlib stream.", s_Error);
            }

            var s_Values = MemoryMarshal.Cast<byte, T>(s_Bytes.GetBuffer().AsSpan(0, (int)s_Bytes.Length)).ToArray();
            if (MemoryMarshal.AsBytes<T>(s_Values).Length != s_Bytes.Length)
                throw new JsonException($"{s_Bytes.Length} bytes are not a whole number of values.");

            return s_Values;
        }

        public override void Write(Utf8JsonWriter p_Writer, T[] p_Value, JsonSerializerOptions p_Options) =>
            JsonSerializer.Serialize(p_Writer, p_Value, JsonSerializerOptions.Web);
    }
}
