using System.Globalization;
using System.Text;
using System.Text.Json;
using RimeLib.Serialization.Generation;

namespace TypeGenerator;

/// <summary>
/// Writes a game's own classes and enums. Classes implement the shared interfaces: a property whose type is the same in both
/// does so by itself, any other gets an explicit implementation that converts.
/// </summary>
internal sealed class GameClassGenerator(GameModel p_Game, SharedModel p_Shared)
{
    private readonly GeneratedFiles m_Files = new();

    public GeneratedFiles Generate()
    {
        var s_Namespace = $"Rime.Serialization.{Naming.Clean(p_Game.Name)}";

        foreach (var s_Class in p_Game.Classes.Values)
        {
            var s_Builder = new StringBuilder();
            GeneratedFiles.AppendHeader(s_Builder, s_Namespace);
            AppendClass(s_Builder, s_Class);
            m_Files.Add(s_Class.Name, Naming.Clean(s_Class.Name), s_Builder.ToString());
        }

        foreach (var s_Enum in p_Game.Enums.Values)
        {
            var s_Builder = new StringBuilder();
            GeneratedFiles.AppendHeader(s_Builder, s_Namespace);
            AppendEnum(s_Builder, s_Enum);
            m_Files.Add(s_Enum.Name, Naming.Clean(s_Enum.Name), s_Builder.ToString());
        }

        return m_Files;
    }

    private static void AppendTypeAttributes(StringBuilder p_Builder, uint p_NameHash, string? p_TypeGuid, uint p_Signature)
    {
        if (p_NameHash != 0)
            p_Builder.AppendLine($"[Attr::NameHash(0x{p_NameHash:x8})]");

        if (!string.IsNullOrEmpty(p_TypeGuid))
            p_Builder.AppendLine($"[Attr::ContainerId(\"{p_TypeGuid}\"{(p_Signature != 0 ? $", 0x{p_Signature:x8}" : string.Empty)})]");
    }

    private static void AppendEnum(StringBuilder p_Builder, EnumType p_Enum)
    {
        AppendTypeAttributes(p_Builder, p_Enum.NameHash, p_Enum.TypeGuid, p_Enum.Signature);
        p_Builder.AppendLine($"public enum {Naming.Identifier(p_Enum.Name)} : {EnumBase(p_Enum.Values.Select(p_Value => p_Value.Value))}");
        p_Builder.AppendLine("{");

        foreach (var s_Value in p_Enum.Values)
            p_Builder.AppendLine($"\t{Naming.Identifier(s_Value.Name)} = {s_Value.Value},");

        p_Builder.AppendLine("}");
    }

    public static string EnumBase(IEnumerable<long> p_Values)
    {
        var s_Values = p_Values.ToList();
        return s_Values.All(p_Value => p_Value is >= int.MinValue and <= int.MaxValue) ? "int"
            : s_Values.All(p_Value => p_Value is >= 0 and <= uint.MaxValue) ? "uint" : "long";
    }

    /// <summary>Files have these with more in front of their fields than their interfaces, so the number of those would be misleading.</summary>
    private bool IsEntityComponent(ClassType p_Class) => p_Game.Chain(p_Class).Any(p_Base => p_Base.Name == "EcsComponent");

    private void AppendClass(StringBuilder p_Builder, ClassType p_Class)
    {
        var s_Identifier = Naming.Identifier(p_Class.Name);
        var s_Shared = p_Shared.Find(p_Class);
        var s_Base = p_Game.BaseOf(p_Class);

        if (s_Base == null && !string.IsNullOrEmpty(p_Class.Base))
            Report.Add("Base", $"{p_Game.Name}: '{p_Class.Name}' inherits '{p_Class.Base}', which the game's json doesn't have; the class leaves it out.");

        var s_Bases = s_Base != null ? Naming.Identifier(s_Base.Name)
            : GameModel.IsValueType(p_Class) ? "global::RimeLib.Serialization.EbxSerializable" : "global::RimeLib.Serialization.DataContainerBase";

        if (s_Shared != null)
            s_Bases += $",\n\tShared::{s_Shared.InterfaceName}";

        AppendTypeAttributes(p_Builder, p_Class.NameHash, p_Class.TypeGuid, p_Class.Signature);
        var s_Interfaces = p_Game.HasInterfaces && !GameModel.IsValueType(p_Class) && !IsEntityComponent(p_Class) ? $", Interfaces = {p_Class.Interfaces}" : string.Empty;
        p_Builder.AppendLine($"[Attr::ContainerType({p_Class.Alignment}, {p_Class.Size}, 0x{DescriptorFlags.Of(p_Class):x4}{s_Interfaces})]");
        p_Builder.AppendLine($"public class {s_Identifier} :\n\t{s_Bases}");
        p_Builder.AppendLine("{");

        // Names the type in a partition's JSON
        if (s_Base == null && !GameModel.IsValueType(p_Class))
        {
            p_Builder.AppendLine("\t[global::Newtonsoft.Json.JsonProperty(\"$type\", Order = -2)]");
            p_Builder.AppendLine("\tpublic string JsonTypeName => GetType().Name;");
            p_Builder.AppendLine();
        }

        foreach (var s_Field in p_Class.Fields)
        {
            p_Builder.AppendLine($"\t[Attr::ContainerField(0x{s_Field.Offset:x}, {Literal(s_Field.Name)}, 0x{DescriptorFlags.Of(p_Game, s_Field):x4}){(s_Field.NameHash != 0 ? $", Attr::NameHash(0x{s_Field.NameHash:x8})" : string.Empty)}]");
            var s_Type = PropertyType(s_Field);
            var s_Default = s_Field.Array ? "new()" : DefaultValue(s_Field.Type, s_Field.DefaultValue, $"{p_Class.Name}.{s_Field.Name}");
            p_Builder.AppendLine($"\tpublic {s_Type} {Naming.Property(s_Field.Name, s_Identifier)} {{ get; set; }}{(s_Default == null ? string.Empty : $" = {s_Default};")}");
            p_Builder.AppendLine();
        }

        AppendOverrides(p_Builder, p_Class, s_Identifier);

        if (s_Shared != null)
            AppendImplementations(p_Builder, p_Class, s_Shared);

        p_Builder.AppendLine("}");
    }

    /// <summary>Sets the inherited fields the class gives another default.</summary>
    private void AppendOverrides(StringBuilder p_Builder, ClassType p_Class, string p_Identifier)
    {
        var s_Lines = new List<string>();

        foreach (var s_Override in p_Class.DefaultOverrides)
        {
            var s_Name = $"{p_Class.Name}: {s_Override.Class}.{s_Override.Name}";

            if (!p_Game.Classes.TryGetValue(s_Override.Class, out var s_Owner) || s_Owner.Fields.FirstOrDefault(p_Field => p_Field.Name == s_Override.Name) is not { } s_Field)
            {
                Report.Add("Default", $"{p_Game.Name}: '{s_Name}' overrides a field the json doesn't have; skipping it.");
                continue;
            }

            if (!s_Field.Array)
            {
                // The inherited default can be anything, so zero has to be written out here
                var s_Default = DefaultValue(s_Field.Type, s_Override.DefaultValue, s_Name) ?? "default";

                // Through the declaring class, since a class in between can hide the field
                var s_OwnerName = Naming.Identifier(s_Owner.Name);
                s_Lines.Add($"\t\t(({s_OwnerName})this).{Naming.Property(s_Field.Name, s_OwnerName)} = {s_Default};");
            }
        }

        if (s_Lines.Count == 0)
            return;

        p_Builder.AppendLine($"\tpublic {p_Identifier}()");
        p_Builder.AppendLine("\t{");
        s_Lines.ForEach(p_Line => p_Builder.AppendLine(p_Line));
        p_Builder.AppendLine("\t}");
        p_Builder.AppendLine();
    }

    /// <summary>
    /// Explicitly implements every interface property the class can't implement by itself. Interfaces a base class already has are
    /// only looked at for the class's own fields.
    /// </summary>
    private void AppendImplementations(StringBuilder p_Builder, ClassType p_Class, MergedClass p_Interface)
    {
        var s_Chain = p_Game.Chain(p_Class).ToList();
        var s_Known = s_Chain.Skip(1).Select(p_Shared.Find).Where(p_Merged => p_Merged != null).SelectMany(p_Merged => p_Shared.Closure(p_Merged!)).ToHashSet();

        foreach (var s_Interface in p_Shared.Closure(p_Interface).OrderBy(p_Merged => p_Merged.Name, StringComparer.Ordinal))
        {
            foreach (var s_SharedField in s_Interface.Fields)
            {
                if (s_SharedField.Property is not { } s_Property)
                    continue;

                var (s_Owner, s_Field) = (s_Known.Contains(s_Interface) ? s_Chain.Take(1) : s_Chain)
                    .Select(p_Owner => (Owner: p_Owner, Field: p_Owner.Fields.FirstOrDefault(p_Field => p_Field.Name.Equals(s_SharedField.Name, StringComparison.OrdinalIgnoreCase))))
                    .FirstOrDefault(p_Match => p_Match.Field != null);

                if (s_Field == null || p_Shared.Resolve(p_Game, s_Field) is not { } s_Type)
                    continue;

                if (!p_Shared.Fits(s_Property, s_Type))
                    continue;

                AppendImplementation(p_Builder, s_Interface, s_Property, s_Owner, s_Field, s_Type);
            }
        }
    }

    private void AppendImplementation(StringBuilder p_Builder, MergedClass p_Interface, SharedProperty p_Property, ClassType p_Owner, FieldType p_Field, SharedType p_Type)
    {
        var s_OwnerName = Naming.Identifier(p_Owner.Name);
        var s_Name = Naming.Property(p_Field.Name, s_OwnerName);

        var s_Item = ItemType(p_Field);
        var s_Widened = p_Property.Common != null && p_Property.Common.Item != p_Type.Item;

        if (p_Property.Common != null)
            p_Type = p_Property.Common;

        if (p_Property.UnionCases == null && !s_Widened && p_Type is { Kind: SharedKind.Primitive, Array: false } && s_Name == p_Property.Name)
            return;

        var s_SharedItem = Qualify(p_Type.Item);
        var s_Access = $"(({s_OwnerName})this).{s_Name}";

        var (s_ToShared, s_ToGame) = p_Type.Kind switch
        {
            SharedKind.Primitive => ("{0}", s_Widened ? $"checked(({s_Item}){{0}})" : "{0}"),
            SharedKind.Enum => ($"Rime::SharedEnum<{s_Item}, {s_SharedItem}>.ToShared({{0}})", $"Rime::SharedEnum<{s_Item}, {s_SharedItem}>.ToGame({{0}})"),
            SharedKind.Value => ("{0}", $"Rime::SharedValue.ToGame<{s_Item}>({{0}})"),
            SharedKind.Reference => ("{0}", $"Rime::SharedValue.ToRef<{Naming.Identifier(p_Field.Type)}>({{0}})"),
            _ => throw new InvalidOperationException(),
        };

        string s_Get;
        string s_Set;

        if (p_Type.Array)
        {
            s_Get = p_Type.Kind == SharedKind.Primitive && !s_Widened
                ? s_Access
                : $"new Rime::SharedList<{s_Item}, {s_SharedItem}>({s_Access}, p_Item => {string.Format(s_ToShared, "p_Item")}, p_Item => {string.Format(s_ToGame, "p_Item")})";
            s_Set = $"{s_Access} = Rime::SharedValue.ToList<{PropertyType(p_Field)}, {s_Item}, {s_SharedItem}>({{0}}, p_Item => {string.Format(s_ToGame, "p_Item")})";
        }
        else
        {
            s_Get = string.Format(s_ToShared, s_Access);
            s_Set = $"{s_Access} = {s_ToGame}";
        }

        var s_Interface = $"Shared::{p_Interface.InterfaceName}";
        var s_PropertyType = p_Property.UnionCases == null ? Qualify(p_Type.Type) : $"{s_Interface}.{p_Property.Type}";
        p_Builder.AppendLine($"\t{s_PropertyType} {s_Interface}.{p_Property.Name}");
        p_Builder.AppendLine("\t{");

        if (p_Property.UnionCases == null)
        {
            p_Builder.AppendLine($"\t\tget => {s_Get};");
            p_Builder.AppendLine($"\t\tset => {string.Format(s_Set, "value")};");
        }
        else
        {
            // The cast tells which case it is where the value fits another one, too
            p_Builder.AppendLine($"\t\tget => new {s_PropertyType}(({Qualify(p_Type.Type)}){s_Get});");
            p_Builder.AppendLine("\t\tset");
            p_Builder.AppendLine("\t\t{");
            p_Builder.AppendLine($"\t\t\tif (value.Value is not {Qualify(p_Type.Type)} s_Value)");
            p_Builder.AppendLine($"\t\t\t\tthrow Rime::SharedValue.WrongType({Literal($"{p_Interface.Name}.{p_Property.Name}")}, value.Value);");
            p_Builder.AppendLine();
            p_Builder.AppendLine($"\t\t\t{string.Format(s_Set, "s_Value")};");
            p_Builder.AppendLine("\t\t}");
        }

        p_Builder.AppendLine("\t}");
        p_Builder.AppendLine();
    }

    /// <summary>A shared type as the game's namespace has to write it.</summary>
    private static string Qualify(string p_Type)
    {
        if (p_Type.StartsWith("IList<", StringComparison.Ordinal))
            return $"IList<{Qualify(p_Type[6..^1])}>";

        if (p_Type.StartsWith("ICtrRef<", StringComparison.Ordinal))
            return $"ICtrRef<Shared::{p_Type[8..^1]}>";

        return Primitives.Types.ContainsValue(p_Type) ? p_Type : $"Shared::{p_Type}";
    }

    private string PropertyType(FieldType p_Field)
    {
        if (!p_Field.Array)
            return ItemType(p_Field);

        return p_Game.Classes.TryGetValue(p_Field.Type, out var s_Class) && !GameModel.IsValueType(s_Class)
            ? $"RefArray<{Naming.Identifier(p_Field.Type)}>"
            : $"List<{ItemType(p_Field)}>";
    }

    private string ItemType(FieldType p_Field)
    {
        if (p_Game.Classes.TryGetValue(p_Field.Type, out var s_Class))
            return GameModel.IsValueType(s_Class) ? Naming.Identifier(p_Field.Type) : $"CtrRef<{Naming.Identifier(p_Field.Type)}>";

        if (p_Game.Enums.ContainsKey(p_Field.Type))
            return Naming.Identifier(p_Field.Type);

        if (Primitives.Types.TryGetValue(p_Field.Type, out var s_Primitive))
            return s_Primitive;

        Report.Add("Undeclared", $"{p_Game.Name} has no type '{p_Field.Type}', which '{p_Field.Name}' uses; the property is an object.");
        return "object?";
    }

    /// <summary>The initializer for a default value; null when C#'s own default is right.</summary>
    private string? DefaultValue(string p_Type, JsonElement? p_Value, string p_Field)
    {
        var s_Value = p_Value ?? default;

        if (p_Game.Classes.TryGetValue(p_Type, out var s_Class))
        {
            if (GameModel.IsValueType(s_Class) && s_Value.ValueKind == JsonValueKind.Object)
                return StructValue(s_Class, s_Value, p_Field);

            return "new()";
        }

        if (p_Game.Enums.TryGetValue(p_Type, out var s_Enum))
            return s_Value.ValueKind == JsonValueKind.Number && s_Value.GetInt64() != 0 ? $"({Naming.Identifier(s_Enum.Name)})({s_Value.GetRawText()})" : null;

        if (!Primitives.Types.TryGetValue(p_Type, out var s_Primitive))
            return null;

        switch (s_Primitive)
        {
            case "bool":
                return s_Value.ValueKind == JsonValueKind.True ? "true" : null;
            case "string":
                return s_Value.ValueKind == JsonValueKind.String ? Literal(s_Value.GetString()!) : "\"\"";
            case "Core::GUID":
            case "Core::Sha1":
                return s_Value.ValueKind == JsonValueKind.String && s_Value.GetString()!.Any(p_Char => p_Char is not ('0' or '-'))
                    ? $"new({Literal(s_Value.GetString()!)})"
                    : s_Primitive == "Core::GUID" ? "Core::GUID.Empty" : "new()";
            case "float":
                return s_Value.ValueKind == JsonValueKind.Number && s_Value.GetDouble() != 0 ? Real((float)s_Value.GetDouble(), "f") : null;
            case "double":
                return s_Value.ValueKind == JsonValueKind.Number && s_Value.GetDouble() != 0 ? Real(s_Value.GetDouble(), "d") : null;
        }

        if (s_Primitive.Contains("::"))
            return "new()";

        return s_Value.ValueKind == JsonValueKind.Number && s_Value.GetRawText() != "0" ? s_Value.GetRawText() : null;
    }

    private string StructValue(ClassType p_Class, JsonElement p_Value, string p_Field)
    {
        var s_Members = new List<string>();

        foreach (var s_Member in p_Value.EnumerateObject())
        {
            var s_Match = p_Game.Chain(p_Class)
                .Select(p_Owner => (Owner: p_Owner, Field: p_Owner.Fields.FirstOrDefault(p_Candidate => p_Candidate.Name == s_Member.Name)))
                .FirstOrDefault(p_Candidate => p_Candidate.Field != null);

            if (s_Match.Field == null)
            {
                Report.Add("Default", $"{p_Game.Name}: the default of '{p_Field}' has '{s_Member.Name}', which '{p_Class.Name}' doesn't; skipping it.");
                continue;
            }

            if (s_Match.Field.Array)
                continue;

            // The struct's own default can differ, so zero has to be written out here
            var s_Value = DefaultValue(s_Match.Field.Type, s_Member.Value, p_Field) ?? "default";
            s_Members.Add($"{Naming.Property(s_Match.Field.Name, Naming.Identifier(s_Match.Owner.Name))} = {s_Value}");
        }

        return s_Members.Count == 0 ? "new()" : $"new() {{ {string.Join(", ", s_Members)} }}";
    }

    private static string Real(double p_Value, string p_Suffix)
    {
        var s_Type = p_Suffix == "f" ? "float" : "double";

        if (double.IsInfinity(p_Value))
            return $"{s_Type}.{(p_Value > 0 ? "PositiveInfinity" : "NegativeInfinity")}";

        return (p_Suffix == "f" ? ((float)p_Value).ToString("R", CultureInfo.InvariantCulture) : p_Value.ToString("R", CultureInfo.InvariantCulture)) + p_Suffix;
    }

    internal static string Literal(string p_Text)
    {
        var s_Builder = new StringBuilder("\"");

        foreach (var s_Char in p_Text)
            s_Builder.Append(s_Char is '"' or '\\' ? $"\\{s_Char}" : char.IsControl(s_Char) ? $"\\u{(int)s_Char:x4}" : s_Char);

        return s_Builder.Append('"').ToString();
    }
}
