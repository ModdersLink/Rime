using System.Text.Json;

namespace RimeLib.Serialization.Generation;

public class DefaultOverride
{
    /// <summary>
    /// Name of the base class that declares the field
    /// </summary>
    public string Class { get; set; } = string.Empty;

    /// <summary>
    /// Name of the field
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Value of the field, see <see cref="FieldType.DefaultValue"/>
    /// </summary>
    public JsonElement? DefaultValue { get; set; }

    public override string ToString() => $"Override {Class}.{Name}";
}
