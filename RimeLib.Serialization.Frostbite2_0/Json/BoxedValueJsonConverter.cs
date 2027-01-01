using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Shared;

namespace RimeLib.Serialization.Frostbite2_0.Json;

/// <summary>Reads a boxed value as the type that stands next to it.</summary>
public class BoxedValueJsonConverter(IContainerTypeResolver p_Types) : JsonConverter<BoxedValueRef>
{
    public override bool CanWrite => false;

    public override void WriteJson(JsonWriter p_Writer, BoxedValueRef? p_Value, JsonSerializer p_Serializer) => throw new NotSupportedException();

    public override BoxedValueRef? ReadJson(JsonReader p_Reader, Type p_ObjectType, BoxedValueRef? p_ExistingValue, bool p_HasExistingValue, JsonSerializer p_Serializer)
    {
        if (p_Reader.TokenType == JsonToken.Null)
            return null;

        var s_Object = JObject.Load(p_Reader);
        var s_Type = s_Object[nameof(BoxedValueRef.Type)]?.ToObject<TypeRef>(p_Serializer) ?? new TypeRef();
        var s_Result = new BoxedValueRef { Type = s_Type };
        if (s_Type.BasicType is { } s_Kind && s_Object[nameof(BoxedValueRef.Value)] is { Type: not JTokenType.Null } s_Value)
        {
            var s_ValueType = ValueType(s_Kind, s_Type);
            s_Result.Value = s_Value.ToObject(s_Type.IsArray ? typeof(List<>).MakeGenericType(s_ValueType) : s_ValueType, p_Serializer);
        }

        return s_Result;
    }

    private Type ValueType(FieldType p_Kind, TypeRef p_Type) => p_Kind switch
    {
        FieldType.Boolean => typeof(bool),
        FieldType.Int8 => typeof(sbyte),
        FieldType.UInt8 => typeof(byte),
        FieldType.Int16 => typeof(short),
        FieldType.UInt16 => typeof(ushort),
        FieldType.Int32 => typeof(int),
        FieldType.UInt32 => typeof(uint),
        FieldType.Int64 => typeof(long),
        FieldType.UInt64 => typeof(ulong),
        FieldType.Float32 => typeof(float),
        FieldType.Float64 => typeof(double),
        FieldType.CString or FieldType.FileRef => typeof(string),
        FieldType.Guid => typeof(GUID),
        FieldType.Sha1 => typeof(Sha1),
        FieldType.ResourceRef => typeof(ResourceRef),
        FieldType.TypeRef => typeof(TypeRef),
        FieldType.Class => typeof(CtrRefBase),
        FieldType.ValueType or FieldType.Enum when p_Type.TypeName != null => p_Types.GetType(p_Type.TypeName),
        _ => throw new NotSupportedException($"A boxed value can't be a {p_Kind}."),
    };
}
