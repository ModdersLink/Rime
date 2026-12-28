using System.Text.Json;
using System.Text.Json.Serialization;

namespace RimeLib.Json
{
    /// <summary>
    /// The JSON form of command requests and reports: web names, enums by name, nulls written. Non-finite floats are
    /// written by name, because shipped data can hold them.
    /// </summary>
    public static class CommandJson
    {
        public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
        {
            WriteIndented = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.AllowNamedFloatingPointLiterals,
            Converters = { new JsonStringEnumConverter() },
        };

        /// <summary>The same form with nulls left out, for reports whose readers take a missing member as null.</summary>
        public static readonly JsonSerializerOptions WithoutNulls = new(Options)
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        };
    }
}
