using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace RimeLib.Serialization.Types;

/// <summary>
/// Reads a value whose declared type is a generated interface (a struct field or array element of a game
/// class) as the game's own class, created by the game's factory and then populated. Reading only.
/// </summary>
public sealed class InterfaceJsonConverter(ITypeFactory p_Factory) : JsonConverter
{
    public override bool CanWrite => false;

    public override bool CanConvert(Type p_ObjectType) =>
        p_ObjectType.IsInterface && typeof(IEbxSerializable).IsAssignableFrom(p_ObjectType) && p_ObjectType != typeof(IEbxSerializable);

    public override object? ReadJson(JsonReader p_Reader, Type p_ObjectType, object? p_ExistingValue, JsonSerializer p_Serializer)
    {
        if (p_Reader.TokenType == JsonToken.Null)
            return null;

        var s_Object = JObject.Load(p_Reader);
        var s_Value = p_ExistingValue ?? p_Factory.TryCreate(p_ObjectType)
            ?? throw new TypeNotInGameException(p_Factory.Game, p_ObjectType);

        using var s_Reader = s_Object.CreateReader();
        p_Serializer.Populate(s_Reader, s_Value);
        return s_Value;
    }

    public override void WriteJson(JsonWriter p_Writer, object? p_Value, JsonSerializer p_Serializer) =>
        throw new NotSupportedException("InterfaceJsonConverter only reads.");
}
