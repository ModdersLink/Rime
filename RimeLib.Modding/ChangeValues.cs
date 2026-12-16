using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Modding;

/// <summary>
/// The engine-neutral JSON encoding of field values in change entries (R5, settled 2026-12-14). It is the
/// encoding partition JSON already uses for both engines (property names and order from the <c>fb.*</c> types,
/// enums as names, GUIDs as strings), with one shared form for references, so an entry recorded on one engine
/// reads the same way on another and a mod manager needs no engine code to read entries.
/// </summary>
/// <remarks>
/// Values are always encoded through JSON text and parsed back (<see cref="Encode"/>), never kept as the tokens
/// the serializer builds from the live objects. A <c>float</c> held in memory becomes a different double than the
/// same number read back from text (0.1f is 0.10000000149… in memory, 0.1 from "0.1"), so comparing a live
/// value with an old value read from a file would report a false conflict. Going through text on both sides
/// makes the comparison exact.
/// </remarks>
public static class ChangeValues
{
    private static readonly JsonSerializer s_Serializer = CreateSerializer();

    private static readonly JsonSerializerSettings s_TextSettings = new()
    {
        Converters = { new StringEnumConverter(), new ReferenceJsonConverter() },
        NullValueHandling = NullValueHandling.Include,
        TypeNameHandling = TypeNameHandling.None,
        Formatting = Formatting.None,
    };

    private static JsonSerializer CreateSerializer()
    {
        var s_Serializer = new JsonSerializer
        {
            NullValueHandling = NullValueHandling.Include,
            // An unknown property means the entry was written for a type with fields this game doesn't have:
            // fail instead of silently dropping that part of the value.
            MissingMemberHandling = MissingMemberHandling.Error,
            TypeNameHandling = TypeNameHandling.None,
        };
        s_Serializer.Converters.Add(new StringEnumConverter());
        s_Serializer.Converters.Add(new ReferenceJsonConverter());
        return s_Serializer;
    }

    /// <summary>A field value (number, string, enum, GUID, struct, reference or list) as JSON.</summary>
    public static JToken Encode(object? p_Value)
    {
        if (p_Value is null)
            return JValue.CreateNull();
        if (p_Value is DataContainerBase)
            throw new ArgumentException("Instances are encoded with EncodeInstance; fields hold references to them.", nameof(p_Value));
        return Parse(JsonConvert.SerializeObject(p_Value, s_TextSettings));
    }

    /// <summary>A value of <paramref name="p_Type"/> read from its JSON (a new object, not shared with the token).</summary>
    public static object? Decode(JToken p_Token, Type p_Type)
    {
        // A null reference is an empty reference object, as the EBX readers make it, not a C# null.
        if (p_Token.Type == JTokenType.Null && typeof(CtrRefBase).IsAssignableFrom(p_Type))
            return ReferenceJsonConverter.Empty(p_Type);
        return p_Token.ToObject(p_Type, s_Serializer);
    }

    /// <summary>A whole instance as JSON, with its <c>$type</c> (its id isn't part of it: entries carry it).</summary>
    public static JObject EncodeInstance(DataContainerBase p_Instance) =>
        (JObject)Parse(JsonConvert.SerializeObject(p_Instance, s_TextSettings));

    /// <summary>An instance read from its JSON, its type found through the game's resolver, given its id.</summary>
    public static DataContainerBase DecodeInstance(JObject p_Json, DataContainerId p_Id, IContainerTypeResolver p_Types)
    {
        var s_TypeName = p_Json["$type"]?.Value<string>() ?? throw new FormatException("An instance has no '$type'.");
        var s_Type = p_Types.GetType(s_TypeName);
        var s_Instance = (DataContainerBase)(p_Json.ToObject(s_Type, s_Serializer)
                                             ?? throw new FormatException($"Couldn't read a {s_TypeName}."));
        s_Instance.InstanceId = p_Id;
        return s_Instance;
    }

    /// <summary>Whether two encoded values are the same (exact; both must come from <see cref="Encode"/> or from entry files).</summary>
    public static bool Same(JToken? p_A, JToken? p_B) => JToken.DeepEquals(p_A, p_B);

    /// <summary>
    /// Parses JSON text with the settings entry files are read with, so tokens from <see cref="Encode"/> and
    /// tokens read from a file are of the same kinds (floats as doubles, dates left as strings).
    /// </summary>
    public static JToken Parse(string p_Json)
    {
        using var s_Reader = new JsonTextReader(new StringReader(p_Json))
        {
            FloatParseHandling = FloatParseHandling.Double,
            DateParseHandling = DateParseHandling.None,
        };
        return JToken.ReadFrom(s_Reader);
    }

    /// <summary>
    /// References in one form for both engines: <c>{"PartitionGuid": "…", "InstanceGuid": "…"}</c>, or
    /// <c>"InstanceIndex": n</c> for an instance without a GUID (Frostbite 2013.2), and <c>null</c> for an empty
    /// reference. This is the Frostbite 2013.2 partition JSON form; Frostbite 2.0's writes an index under
    /// "InstanceGuid" as a number, which is also read here.
    /// </summary>
    private sealed class ReferenceJsonConverter : JsonConverter
    {
        public override bool CanConvert(Type p_ObjectType) => typeof(CtrRefBase).IsAssignableFrom(p_ObjectType);

        public override void WriteJson(JsonWriter p_Writer, object? p_Value, JsonSerializer p_Serializer)
        {
            if (p_Value is not CtrRefBase s_Ref || s_Ref.IsNull())
            {
                p_Writer.WriteNull();
                return;
            }

            p_Writer.WriteStartObject();
            p_Writer.WritePropertyName("PartitionGuid");
            p_Writer.WriteValue(s_Ref.PartitionGuid.ToString());
            switch (s_Ref.InstanceId)
            {
                case DataContainerId.Guid s_Guid:
                    p_Writer.WritePropertyName("InstanceGuid");
                    p_Writer.WriteValue(s_Guid.Id.ToString());
                    break;
                case DataContainerId.Index s_Index:
                    p_Writer.WritePropertyName("InstanceIndex");
                    p_Writer.WriteValue(s_Index.Id);
                    break;
            }

            p_Writer.WriteEndObject();
        }

        public override object? ReadJson(JsonReader p_Reader, Type p_ObjectType, object? p_ExistingValue, JsonSerializer p_Serializer)
        {
            if (p_Reader.TokenType == JsonToken.Null)
                return Empty(p_ObjectType);

            var s_Object = JObject.Load(p_Reader);
            var s_Partition = new GUID(s_Object["PartitionGuid"]?.Value<string>() ?? throw new FormatException("A reference has no PartitionGuid."));
            DataContainerId s_Id = s_Object["InstanceIndex"] is { } s_Index
                ? new DataContainerId.Index(s_Index.Value<long>())
                : s_Object["InstanceGuid"] switch
                {
                    { Type: JTokenType.Integer } s_Number => new DataContainerId.Index(s_Number.Value<long>()),
                    { Type: JTokenType.String } s_Text => new DataContainerId.Guid(new GUID(s_Text.Value<string>()!)),
                    _ => throw new FormatException("A reference has no InstanceGuid or InstanceIndex."),
                };
            return Activator.CreateInstance(p_ObjectType, s_Partition, s_Id);
        }

        public static object Empty(Type p_Type) =>
            Activator.CreateInstance(p_Type, GUID.Empty, new DataContainerId.Guid(GUID.Empty))!;
    }
}
