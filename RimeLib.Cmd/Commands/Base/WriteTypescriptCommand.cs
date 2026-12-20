using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using RimeLib.Animation;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Commands.Game;
using RimeLib.Json;
using RimeLib.Shader.Generation;
using RimeLib.Shader.Inspection;

namespace RimeLib.Cmd.Commands.Base
{
    /// <summary>
    /// Writes the TypeScript interfaces of the requests MapEditor's WebUI sends to Rime and of the reports it reads, and of
    /// every record they hold, from the records by reflection. Members are in the JSON form of <see cref="CommandJson"/>:
    /// web names, enums by name, [JsonIgnore] members left out. A request member is optional when it may be null or its
    /// constructor parameter has a default. A report member is always written, as null when it may be null, unless the
    /// report's command leaves nulls out. A request record that a report holds is written inline in the report form.
    /// </summary>
    [CommandDescription("Writes the TypeScript interfaces of the requests MapEditor sends to Rime (inspect_shader, generate_surface, " +
                        "inspect_animation, catalog_assets) and of the reports it reads (inspect_animation) to a .ts file. MapEditor " +
                        "keeps it as WebUI/src/script/modules/RimeRequests.ts.")]
    public class WriteTypescriptCommand : Command
    {
        static readonly Type[] s_Requests =
        [
            typeof(ShaderInspectionRequest),
            typeof(SurfaceGenerationRequest),
            typeof(AnimationInspectionRequest),
            typeof(CatalogRequest),
        ];

        // Each report with the options its command writes it with.
        static readonly (Type Report, JsonSerializerOptions Options)[] s_Reports =
        [
            (typeof(AnimationInspection), CommandJson.Options),
        ];

        [CommandArgument(Description = "The .ts file to write.")]
        public string? Output { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(Output))
            {
                Error = new BuildError(BuildError.InvalidInput, "Usage: write_typescript <RimeRequests.ts>", Field: "output");
                p_Writer.WriteLine(Error.Message);
                return false;
            }

            ReportPath = Path.GetFullPath(Output);
            File.WriteAllText(ReportPath, Write());
            p_Writer.WriteLine(ReportPath);
            return true;
        }

        static string Write()
        {
            var s_Text = new StringBuilder("// Written by Rime: write_typescript WebUI/src/script/modules/RimeRequests.ts. Do not edit.\n");
            var s_Nullability = new NullabilityInfoContext();

            var s_RequestTypes = new HashSet<Type>();
            var s_Pending = new Queue<Type>(s_Requests);
            while (s_Pending.TryDequeue(out var s_Type))
            {
                if (s_RequestTypes.Add(s_Type))
                    s_Text.Append($"\nexport interface {s_Type.Name} {{\n{RequestMembers(s_Type, s_Nullability, s_Pending)}}}\n");
            }

            var s_ReportTypes = new HashSet<Type>();
            foreach (var (s_Report, s_Options) in s_Reports)
            {
                s_Pending.Enqueue(s_Report);
                while (s_Pending.TryDequeue(out var s_Type))
                {
                    if (!s_ReportTypes.Add(s_Type))
                        continue;

                    var s_Members = ReportMembers(s_Type, s_Options, s_Nullability, s_RequestTypes, s_Pending, "\t");
                    s_Text.Append($"\nexport interface {s_Type.Name} {{\n{s_Members}}}\n");
                }
            }

            return s_Text.ToString();
        }

        static string RequestMembers(Type p_Type, NullabilityInfoContext p_Nullability, Queue<Type> p_Pending)
        {
            var s_Defaults = p_Type.GetConstructors().SelectMany(p_C => p_C.GetParameters())
                .Where(p_P => p_P.HasDefaultValue).Select(p_P => p_P.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var s_Settable = p_Type.GetConstructors().All(p_C => p_C.GetParameters().Length == 0);

            string Record(Type p_Record)
            {
                p_Pending.Enqueue(p_Record);
                return p_Record.Name;
            }

            var s_Text = new StringBuilder();
            foreach (var (s_Property, s_Name, _) in Members(p_Type))
            {
                var s_Info = p_Nullability.Create(s_Property);
                var s_Optional = s_Settable || s_Defaults.Contains(s_Property.Name) || s_Info.ReadState == NullabilityState.Nullable;
                s_Text.Append($"\t{s_Name}{(s_Optional ? "?" : "")}: {TypeName(s_Property.PropertyType, s_Info, Record)};\n");
            }
            return s_Text.ToString();
        }

        static string ReportMembers(Type p_Type, JsonSerializerOptions p_Options, NullabilityInfoContext p_Nullability,
            HashSet<Type> p_RequestTypes, Queue<Type> p_Pending, string p_Indent)
        {
            // A request record keeps its request interface, whose members are optional, so a report spells out its own form.
            string Record(Type p_Record)
            {
                if (p_RequestTypes.Contains(p_Record))
                    return $"{{\n{ReportMembers(p_Record, p_Options, p_Nullability, p_RequestTypes, p_Pending, p_Indent + "\t")}{p_Indent}}}";

                p_Pending.Enqueue(p_Record);
                return p_Record.Name;
            }

            var s_Text = new StringBuilder();
            foreach (var (s_Property, s_Name, s_Ignore) in Members(p_Type))
            {
                var s_Info = p_Nullability.Create(s_Property);
                var s_Nullable = s_Info.ReadState == NullabilityState.Nullable;
                var s_Condition = s_Ignore ?? p_Options.DefaultIgnoreCondition;
                var s_Optional = s_Condition == JsonIgnoreCondition.WhenWritingDefault ||
                                 (s_Nullable && s_Condition == JsonIgnoreCondition.WhenWritingNull);

                var s_TypeName = TypeName(s_Property.PropertyType, s_Info, Record);
                if (s_Nullable && !s_Optional)
                    s_TypeName += " | null";

                s_Text.Append($"{p_Indent}{s_Name}{(s_Optional ? "?" : "")}: {s_TypeName};\n");
            }
            return s_Text.ToString();
        }

        // The members JSON reads and writes, by their JSON name, with their own ignore condition.
        static IEnumerable<(PropertyInfo Property, string Name, JsonIgnoreCondition? Ignore)> Members(Type p_Type)
        {
            foreach (var s_Property in p_Type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (s_Property.Name == "EqualityContract")
                    continue;

                var s_Ignore = s_Property.GetCustomAttribute<JsonIgnoreAttribute>()?.Condition;
                if (s_Ignore == JsonIgnoreCondition.Always)
                    continue;

                var s_Name = s_Property.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? JsonNamingPolicy.CamelCase.ConvertName(s_Property.Name);
                yield return (s_Property, s_Name, s_Ignore);
            }
        }

        // p_Info describes p_Type where it is known, for the nullability of its elements.
        static string TypeName(Type p_Type, NullabilityInfo? p_Info, Func<Type, string> p_Record)
        {
            var s_Type = Nullable.GetUnderlyingType(p_Type) ?? p_Type;
            if (s_Type == typeof(string))
                return "string";
            if (s_Type == typeof(bool))
                return "boolean";
            if (s_Type.IsPrimitive || s_Type == typeof(decimal))
                return "number";
            if (s_Type.IsEnum)
                return string.Join(" | ", Enum.GetNames(s_Type).Select(p_Name => $"'{p_Name}'"));
            if (s_Type.IsArray)
                return ArrayOf(ElementName(s_Type.GetElementType()!, p_Info?.ElementType, p_Record));

            var s_Arguments = p_Info?.GenericTypeArguments ?? Array.Empty<NullabilityInfo>();

            var s_Dictionary = s_Type.GetInterfaces().Append(s_Type)
                .FirstOrDefault(p_I => p_I.IsGenericType && p_I.GetGenericTypeDefinition() == typeof(IReadOnlyDictionary<,>));
            if (s_Dictionary != null)
            {
                var s_Value = ElementName(s_Dictionary.GetGenericArguments()[1], s_Arguments.Length == 2 ? s_Arguments[1] : null, p_Record);
                return $"Record<string, {s_Value}>";
            }

            var s_List = s_Type.GetInterfaces().Append(s_Type)
                .FirstOrDefault(p_I => p_I.IsGenericType && p_I.GetGenericTypeDefinition() == typeof(IEnumerable<>));
            if (s_List != null)
                return ArrayOf(ElementName(s_List.GetGenericArguments()[0], s_Arguments.Length == 1 ? s_Arguments[0] : null, p_Record));

            return p_Record(s_Type);
        }

        static string ElementName(Type p_Type, NullabilityInfo? p_Info, Func<Type, string> p_Record)
        {
            var s_Name = TypeName(p_Type, p_Info, p_Record);
            return p_Info?.ReadState == NullabilityState.Nullable ? s_Name + " | null" : s_Name;
        }

        static string ArrayOf(string p_Element) => p_Element.Contains(' ') ? $"({p_Element})[]" : $"{p_Element}[]";
    }
}
