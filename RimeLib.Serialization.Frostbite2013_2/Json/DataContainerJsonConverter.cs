using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;

namespace RimeLib.Serialization.Frostbite2013_2.Json;

public class DataContainerJsonConverter : JsonConverter<DataContainerBase>
{
    private readonly IContainerTypeResolver m_Types;

    private readonly RimeLib.Serialization.Types.ITypeFactory? m_Factory;

    public DataContainerJsonConverter() : this(DataContainerTypeRegistry.Default)
    {
    }

    /// <param name="p_Types">
    /// The game's types. For a game types assembly (<see cref="RimeLib.Serialization.Types.GameTypes"/>), a
    /// struct field or array element held as its interface is read as the game's class, through its factory.
    /// </param>
    public DataContainerJsonConverter(IContainerTypeResolver p_Types)
    {
        m_Types = p_Types;
        m_Factory = (p_Types as RimeLib.Serialization.Types.GameTypes)?.Factory;
    }

    public override bool CanWrite => false;

    public override void WriteJson(JsonWriter p_Writer, DataContainerBase? p_Value, JsonSerializer p_Serializer)
    {
        throw new Exception(
            "Tried serializing DataContainer with the custom converter. This isn't supported. The converter should only be used for reading."
        );
    }

    public override DataContainerBase ReadJson(
        JsonReader p_Reader,
        Type p_ObjectType,
        DataContainerBase? p_ExistingValue,
        bool p_HasExistingValue,
        JsonSerializer p_Serializer
    )
    {
        var s_Object = JObject.Load(p_Reader);

        if (!s_Object.ContainsKey("$type"))
            throw new Exception("DataContainer doesn't have a '$type' property.");

        var s_Type = s_Object["$type"]?.Value<string>();
        
        if (s_Type == null)
            throw new Exception("DataContainer doesn't have a '$type' property.");

        var s_ContainerType = m_Types.GetType(s_Type);

        if (s_ContainerType == null)
            throw new Exception($"Could not find container type '{s_Type}'.");

        var s_Serializer = new JsonSerializer();
        s_Serializer.Converters.Add(new StringEnumConverter());
        s_Serializer.Converters.Add(new CtrRefJsonConverter());
        if (m_Factory != null)
            s_Serializer.Converters.Add(new RimeLib.Serialization.Types.InterfaceJsonConverter(m_Factory));
        s_Serializer.NullValueHandling = NullValueHandling.Include;
        s_Serializer.MissingMemberHandling = MissingMemberHandling.Error;
        s_Serializer.TypeNameHandling = TypeNameHandling.None;

        return (s_Object.ToObject(s_ContainerType, s_Serializer) as DataContainerBase)!;
    }
}
