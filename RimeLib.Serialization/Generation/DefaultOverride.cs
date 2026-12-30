using System.Text.Json;

namespace RimeLib.Serialization.Generation;

/// <summary>
/// Another default a class gives a field it inherits
/// </summary>
public class DefaultOverride
{
    /// <summary>
    /// Class that declares the field
    /// </summary>
    public string Class { get; set; } = string.Empty;

    /// <summary>
    /// Name of the field
    /// </summary>
    public string Name { get; set; } = string.Empty;

    public JsonElement? DefaultValue { get; set; }
}
