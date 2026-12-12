using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RimeLib.Editor.Projects;

/// <summary>
/// How project and settings files are written: indented, camelCase, enums as names, nulls kept,
/// and a trailing newline, so saving unchanged data gives an identical file.
/// </summary>
internal static class ProjectJson
{
    public static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DictionaryKeyPolicy = null,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() },
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    public static T Read<T>(string p_Path) where T : new()
    {
        using var s_Stream = File.OpenRead(p_Path);
        return JsonSerializer.Deserialize<T>(s_Stream, Options) ?? new T();
    }

    /// <summary>Writes through a temporary file, so a failed write never leaves half a file.</summary>
    public static void Write<T>(string p_Path, T p_Value)
    {
        var s_Text = JsonSerializer.Serialize(p_Value, Options).ReplaceLineEndings("\n") + "\n";

        if (File.Exists(p_Path) && File.ReadAllText(p_Path) == s_Text)
            return;

        var s_Temp = p_Path + ".tmp";
        File.WriteAllText(s_Temp, s_Text);
        File.Move(s_Temp, p_Path, overwrite: true);
    }
}
