using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RimeLib.CodeGen.Schema;

/// <summary>Reads and writes <see cref="GameSchema"/> files: indented JSON, LF line endings, types sorted by name.</summary>
public static class SchemaStore
{
    private static readonly JsonSerializerOptions s_Options = new()
    {
        WriteIndented = true,
        IndentSize = 2,
        NewLine = "\n",
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() },
    };

    public static string Serialize(GameSchema p_Schema)
    {
        p_Schema.Types.Sort((p_A, p_B) => string.CompareOrdinal(p_A.Name, p_B.Name));
        return JsonSerializer.Serialize(p_Schema, s_Options) + "\n";
    }

    public static GameSchema Deserialize(string p_Json)
    {
        var s_Schema = JsonSerializer.Deserialize<GameSchema>(p_Json, s_Options)
                       ?? throw new InvalidDataException("The schema file is empty.");

        if (s_Schema.FormatVersion > GameSchema.CurrentFormatVersion)
            throw new InvalidDataException($"Schema format {s_Schema.FormatVersion} is newer than this Rime supports ({GameSchema.CurrentFormatVersion}).");

        return s_Schema;
    }

    public static void Save(GameSchema p_Schema, string p_Path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(p_Path))!);
        File.WriteAllText(p_Path, Serialize(p_Schema), new UTF8Encoding(false));
    }

    public static GameSchema Load(string p_Path) => Deserialize(File.ReadAllText(p_Path));
}
