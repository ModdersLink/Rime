using System;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Serialization.Ebx;

public static class EbxPrimitive
{
    /// <summary>Reads a field type whose encoding is the same in every engine version.</summary>
    public static object Read(RimeReader p_Reader, FieldType p_Type)
    {
        switch (p_Type)
        {
            case FieldType.Boolean:
                return p_Reader.ReadBool();
            case FieldType.Int8:
                return p_Reader.ReadSByte();
            case FieldType.UInt8:
                return p_Reader.ReadUByte();
            case FieldType.Int16:
                return p_Reader.ReadInt16();
            case FieldType.UInt16:
                return p_Reader.ReadUInt16();
            case FieldType.Int32:
                return p_Reader.ReadInt32();
            case FieldType.UInt32:
                return p_Reader.ReadUInt32();
            case FieldType.Int64:
                return p_Reader.ReadInt64();
            case FieldType.UInt64:
                return p_Reader.ReadUInt64();
            case FieldType.Float32:
                return p_Reader.ReadSingle();
            case FieldType.Float64:
                return p_Reader.ReadDouble();
            case FieldType.Guid:
                return new GUID(p_Reader);
            default:
                throw new Exception($"Unsupported field type {p_Type}.");
        }
    }
}
