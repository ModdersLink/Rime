using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using RimeLib.Serialization.Generation;
using TypeGenerator.Options;

namespace TypeGenerator;

internal partial class Program
{
    /// <summary>
    /// Writes a project of binding classes and enums per game, implementing the interfaces createInterfaces made.
    /// </summary>
    /// <returns>false when any game could not be generated</returns>
    static async Task<bool> LoadAndGenerateBindings(CreateGameBindings p_Options)
    {
        var s_HasSchemas = !string.IsNullOrEmpty(p_Options.SchemasPath);
        var s_HasGame = !string.IsNullOrEmpty(p_Options.GamePath);

        if (s_HasSchemas == s_HasGame)
        {
            Console.WriteLine("Give either a directory of game jsons (--schemasPath) or a single game json (--gamePath).");
            return false;
        }

        if (s_HasSchemas ? !Directory.Exists(p_Options.SchemasPath) : !File.Exists(p_Options.GamePath))
        {
            Console.WriteLine($"'{(s_HasSchemas ? p_Options.SchemasPath : p_Options.GamePath)}' does not exist.");
            return false;
        }

        var s_SerializationPath = FindSerializationProject(p_Options.SerializationPath);

        if (s_SerializationPath is null)
            return false;

        var s_Paths = s_HasSchemas ? Directory.GetFiles(p_Options.SchemasPath, "*.json") : [p_Options.GamePath];
        Array.Sort(s_Paths, StringComparer.Ordinal);

        if (s_Paths.Length == 0)
        {
            Console.WriteLine($"There are no game jsons in '{p_Options.SchemasPath}'.");
            return false;
        }

        var s_Interfaces = new InterfaceSource(Path.Combine(s_SerializationPath, "Types"));
        var s_GameNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var s_Success = true;

        foreach (var s_Path in s_Paths)
        {
            var s_Game = await LoadGame(s_Path);

            if (s_Game is null)
            {
                s_Success = false;
                continue;
            }

            // The name becomes a directory
            if (s_Game.Name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || s_Game.Name.Trim('.', ' ') != s_Game.Name)
            {
                Console.WriteLine($"'{s_Path}' has the game name '{s_Game.Name}', which cannot be a directory name.");
                s_Success = false;
                continue;
            }

            if (!s_GameNames.Add(s_Game.Name))
            {
                Report("Game", $"'{s_Path}' is a second copy of game '{s_Game.Name}', skipping it.");
                continue;
            }

            var s_ProjectName = $"RimeLib.Serialization.{s_Game.Name}";
            var s_Directory = Path.GetFullPath(Path.Combine(p_Options.OutputDirectory, s_Game.Name, s_ProjectName));
            var s_Files = new GameBindings(s_Game, s_Interfaces).Generate();

            Directory.CreateDirectory(s_Directory);
            RemoveStaleFiles(s_Directory, s_Files);

            Parallel.ForEach(s_Files, p_File => File.WriteAllText(Path.Combine(s_Directory, p_File.Key), p_File.Value));
            await File.WriteAllTextAsync(Path.Combine(s_Directory, $"{s_ProjectName}.csproj"), ProjectFile(s_Directory, s_SerializationPath));

            if (!p_Options.Quiet)
                Console.WriteLine($"Wrote {s_Files.Count} types of {s_Game.Name} to '{s_Directory}'.");
        }

        if (!p_Options.Quiet)
            Console.WriteLine($"Reported {s_ReportCount} conflicts.");

        return s_Success;
    }

    /// <summary>
    /// The directory of the RimeLib.Serialization project: the given one, or the first found going up from the
    /// working directory and then from this program.
    /// </summary>
    private static string? FindSerializationProject(string p_Path)
    {
        const string c_Name = "RimeLib.Serialization";

        if (!string.IsNullOrEmpty(p_Path))
        {
            if (File.Exists(Path.Combine(p_Path, $"{c_Name}.csproj")) && Directory.Exists(Path.Combine(p_Path, "Types")))
                return Path.GetFullPath(p_Path);

            Console.WriteLine($"'{p_Path}' is not the {c_Name} project, or has no Types directory; run createInterfaces first.");
            return null;
        }

        foreach (var s_Start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            for (var s_Directory = new DirectoryInfo(s_Start); s_Directory is not null; s_Directory = s_Directory.Parent)
            {
                var s_Candidate = Path.Combine(s_Directory.FullName, c_Name);

                if (File.Exists(Path.Combine(s_Candidate, $"{c_Name}.csproj")) && Directory.Exists(Path.Combine(s_Candidate, "Types")))
                    return s_Candidate;
            }
        }

        Console.WriteLine($"Could not find a {c_Name} project with a Types directory; run createInterfaces, or give its path with --serializationPath.");
        return null;
    }

    /// <summary>
    /// Deletes the types an earlier run wrote that this one does not. Only generated files are touched.
    /// </summary>
    private static void RemoveStaleFiles(string p_Directory, IReadOnlyDictionary<string, string> p_Files)
    {
        var s_Banner = new StringBuilder();
        AppendBanner(s_Banner);
        var s_BannerText = s_Banner.ToString();

        foreach (var s_Path in Directory.GetFiles(p_Directory, "*.cs"))
        {
            if (!p_Files.ContainsKey(Path.GetFileName(s_Path)) && File.ReadAllText(s_Path).StartsWith(s_BannerText, StringComparison.Ordinal))
                File.Delete(s_Path);
        }
    }

    private static string ProjectFile(string p_Directory, string p_SerializationPath)
    {
        var s_Reference = Path.Combine(Path.GetRelativePath(p_Directory, p_SerializationPath), "RimeLib.Serialization.csproj").Replace('/', '\\');

        // Outside the repository there is no SolutionDir, and the output path would end up at the drive's root
        return $"""
                <Project Sdk="Microsoft.NET.Sdk">

                  <PropertyGroup>
                    <TargetFramework>net11.0</TargetFramework>
                    <LangVersion>default</LangVersion>
                    <Nullable>enable</Nullable>
                    <Platforms>AnyCPU</Platforms>
                    <Configurations>Release;Debug</Configurations>
                  </PropertyGroup>

                  <PropertyGroup Condition="'$(SolutionDir)' != ''">
                    <OutputPath>$(SolutionDir)\bin\$(Configuration)</OutputPath>
                    <AppendTargetFrameworkToOutputPath>false</AppendTargetFrameworkToOutputPath>
                    <AppendRuntimeIdentifierToOutputPath>false</AppendRuntimeIdentifierToOutputPath>
                  </PropertyGroup>

                  <ItemGroup>
                    <ProjectReference Include="{XmlText(s_Reference)}" />
                  </ItemGroup>

                </Project>

                """;
    }

    /// <summary>
    /// The interfaces and general enums, read from the files createInterfaces wrote. They depend on every game and on
    /// the answers given to createInterfaces, so they cannot be derived from a single game's json.
    /// </summary>
    private sealed partial class InterfaceSource(string p_Directory)
    {
        private readonly ConcurrentDictionary<string, InterfaceType?> m_Interfaces = new(StringComparer.Ordinal);
        private readonly ConcurrentDictionary<string, HashSet<string>?> m_Enums = new(StringComparer.Ordinal);

        public InterfaceType? FindInterface(string p_Name)
        {
            if (m_Interfaces.TryGetValue(p_Name, out var s_Interface))
                return s_Interface;

            if (ReadType("interface", p_Name) is { } s_Lines)
            {
                s_Interface = new InterfaceType();

                for (var i = 0; i < s_Lines.Length; ++i)
                {
                    if (UnionLine().Match(s_Lines[i]) is { Success: true } s_Union)
                        s_Interface.Unions[s_Union.Groups[1].Value] = s_Union.Groups[2].Value.Split(", ");
                    else if (i + 1 < s_Lines.Length && s_Lines[i + 1] == "\t\t{" && PropertyLine().Match(s_Lines[i]) is { Success: true } s_Property)
                        s_Interface.Properties[s_Property.Groups[2].Value] = s_Property.Groups[1].Value;
                }
            }

            return m_Interfaces[p_Name] = s_Interface;
        }

        /// <summary>
        /// The member names of a general enum.
        /// </summary>
        public HashSet<string>? FindEnum(string p_Name)
        {
            if (m_Enums.TryGetValue(p_Name, out var s_Members))
                return s_Members;

            if (ReadType("enum", p_Name) is { } s_Lines)
            {
                s_Members = s_Lines.Select(p_Line => EnumMemberLine().Match(p_Line)).Where(p_Match => p_Match.Success)
                    .Select(p_Match => p_Match.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
            }

            return m_Enums[p_Name] = s_Members;
        }

        private string[]? ReadType(string p_Kind, string p_Name)
        {
            // Names that differ only by case have numbered files
            for (var i = 1; ; ++i)
            {
                var s_Path = Path.Combine(p_Directory, TypeFileName(p_Name.TrimStart('@'), i));

                if (!File.Exists(s_Path))
                    return null;

                var s_Lines = File.ReadAllLines(s_Path);
                var s_Declaration = $"\tpublic {p_Kind} {p_Name}";

                if (s_Lines.Any(p_Line => p_Line == s_Declaration || p_Line == s_Declaration + " :"))
                    return s_Lines;
            }
        }

        [GeneratedRegex(@"^\t\tpublic union (\w+)\((.*)\);$")]
        private static partial Regex UnionLine();

        [GeneratedRegex(@"^\t\t(?:new )?([^\s/]+) (@?\w+)$")]
        private static partial Regex PropertyLine();

        [GeneratedRegex(@"^\t\t(@?\w+),?$")]
        private static partial Regex EnumMemberLine();
    }

    private sealed class InterfaceType
    {
        /// <summary>
        /// Property name to type.
        /// </summary>
        public Dictionary<string, string> Properties { get; } = new(StringComparer.Ordinal);

        /// <summary>
        /// Union name to the types it can hold.
        /// </summary>
        public Dictionary<string, string[]> Unions { get; } = new(StringComparer.Ordinal);
    }

    private enum TypeKind
    {
        Primitive,
        Enum,
        ValueType,
        Class,
        Undeclared,
    }

    /// <summary>
    /// Generates the bindings of one game.
    /// </summary>
    private sealed partial class GameBindings
    {
        /// <summary>
        /// The offset of a field that the game gives no place in the layout.
        /// </summary>
        private const int c_NoOffset = ushort.MaxValue;

        /// <summary>
        /// Types and namespaces the generated code uses. One the game declares itself is written in full instead.
        /// </summary>
        private static readonly Dictionary<string, string> s_LibraryTypes = new(StringComparer.Ordinal)
        {
            ["NotSupportedException"] = "System",
            ["IList"] = "System.Collections.Generic",
            ["List"] = "System.Collections.Generic",
            ["JsonProperty"] = "Newtonsoft.Json",
            ["RimeWriter"] = "RimeLib.IO",
            ["GUID"] = "RimeLib.Frostbite.Core",
            ["ResourceRef"] = "RimeLib.Frostbite.Core",
            ["Sha1"] = "RimeLib.Frostbite.Core",
            ["ContainerType"] = "RimeLib.Serialization.Attributes",
            ["ContainerField"] = "RimeLib.Serialization.Attributes",
            ["Homogeneous"] = "RimeLib.Serialization.Attributes",
            ["LayoutImmutable"] = "RimeLib.Serialization.Attributes",
            ["Blittable"] = "RimeLib.Serialization.Attributes",
            ["BindingConversion"] = "RimeLib.Serialization",
            ["CtrRef"] = "RimeLib.Serialization",
            ["DataContainerBase"] = "RimeLib.Serialization",
            ["EbxSerializable"] = "RimeLib.Serialization",
            ["IEbxWriter"] = "RimeLib.Serialization",
            ["MappedList"] = "RimeLib.Serialization",
            ["RefArray"] = "RimeLib.Serialization",
        };

        private static readonly string[] s_LayoutFlags = ["Homogeneous", "LayoutImmutable", "Blittable"];

        /// <summary>
        /// Members every binding class has already, and those containers have on top.
        /// </summary>
        private static readonly HashSet<string> s_ObjectMembers = new(StringComparer.Ordinal)
        {
            "Equals", "Finalize", "GetHashCode", "GetType", "MemberwiseClone", "ReferenceEquals", "Serialize", "ToString",
        };

        private static readonly HashSet<string> s_ContainerMembers = new(StringComparer.Ordinal) { "InstanceId", "Partition", "TypeName" };

        private readonly Game m_Game;
        private readonly GameTypes m_Types;
        private readonly InterfaceSource m_Interfaces;
        private readonly string m_Namespace;
        private readonly HashSet<string> m_TypeNames;
        private readonly Dictionary<string, HashSet<string>> m_Members = new(StringComparer.Ordinal);

        public GameBindings(Game p_Game, InterfaceSource p_Interfaces)
        {
            m_Game = p_Game;
            m_Types = new GameTypes(p_Game);
            m_Interfaces = p_Interfaces;
            m_Namespace = $"RimeLib.Serialization.{Clean(p_Game.Name)}";
            m_TypeNames = m_Types.Classes.Keys.Concat(m_Types.Enums.Keys).Select(Clean).ToHashSet(StringComparer.Ordinal);
        }

        /// <summary>
        /// File name to contents, for every class and enum.
        /// </summary>
        public Dictionary<string, string> Generate()
        {
            // Thousands of small files: reading them is most of the work, so it is done up front and concurrently
            Parallel.ForEach(m_Types.Classes.Keys.Select(InterfaceName).ToList(), p_Name => m_Interfaces.FindInterface(p_Name));
            Parallel.ForEach(m_Types.Enums.Keys.Select(Escape).ToList(), p_Name => m_Interfaces.FindEnum(p_Name));

            var s_Files = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var s_Identifiers = new HashSet<string>(StringComparer.Ordinal);

            void AddFile(string p_Name, Func<string> p_Contents)
            {
                if (s_Identifiers.Add(Clean(p_Name)))
                    AddTypeFile(s_Files, Clean(p_Name), p_Contents());
                else
                    Report("Name", $"{m_Game.Name}: '{p_Name}' would be named '{Clean(p_Name)}', which another type already uses; skipping it.");
            }

            foreach (var s_Class in m_Types.Classes.Values.OrderBy(p_Class => p_Class.Name, StringComparer.Ordinal))
                AddFile(s_Class.Name, () => GenerateClass(s_Class));

            foreach (var s_Enum in m_Types.Enums.Values.OrderBy(p_Enum => p_Enum.Name, StringComparer.Ordinal))
                AddFile(s_Enum.Name, () => GenerateEnum(s_Enum));

            return s_Files;
        }

        private static string Clean(string p_Name) => CleanIdentifier(p_Name, $"'{p_Name}'");

        private static string Escape(string p_Name) => Identifier(p_Name, $"'{p_Name}'");

        /// <summary>
        /// A library type or namespace member, in full when the game has a type of that name.
        /// </summary>
        private string Library(string p_Name) => m_TypeNames.Contains(p_Name) || m_TypeNames.Contains(p_Name + "Attribute")
            ? $"global::{s_LibraryTypes[p_Name]}.{p_Name}"
            : p_Name;

        /// <summary>
        /// A type used as an expression, where a member of the class with that name would be found first.
        /// </summary>
        private string InExpression(string p_Type, string p_Namespace, ClassType p_Class) =>
            MembersOf(p_Class).Contains(p_Type.TrimStart('@')) ? $"global::{p_Namespace}.{p_Type}" : p_Type;

        private void AppendUsings(StringBuilder p_Builder)
        {
            AppendBanner(p_Builder);
            p_Builder.AppendLine("using System;");
            p_Builder.AppendLine("using System.Collections.Generic;");
            p_Builder.AppendLine("using Newtonsoft.Json;");
            p_Builder.AppendLine("using RimeLib.Frostbite.Core;");
            p_Builder.AppendLine("using RimeLib.IO;");
            p_Builder.AppendLine("using RimeLib.Serialization.Attributes;");
            p_Builder.AppendLine("using Types = Rime.Serialization.Types;");
            p_Builder.AppendLine();
            p_Builder.AppendLine($"namespace {m_Namespace};");
            p_Builder.AppendLine();
        }

        private string GenerateEnum(EnumType p_Enum)
        {
            var s_Name = Escape(p_Enum.Name);
            var s_Members = p_Enum.Members.ToList();

            if (m_Interfaces.FindEnum(s_Name) is not { } s_General)
            {
                Report("Enum", $"{m_Game.Name}: there is no general enum for '{p_Enum.Name}'; run createInterfaces with this game.");
            }
            else
            {
                var s_Missing = s_Members.Select(p_Member => Escape(p_Member.Name)).Where(p_Member => !s_General.Contains(p_Member)).ToList();

                if (s_Missing.Count > 0)
                    Report("Enum", $"{m_Game.Name}: the general enum '{p_Enum.Name}' has no {string.Join(", ", s_Missing)}; run createInterfaces with this game.");
            }

            var s_Builder = new StringBuilder();
            AppendUsings(s_Builder);
            var s_Type = s_Members.All(p_Member => p_Member.Value is >= int.MinValue and <= int.MaxValue) ? "int" : "long";
            s_Builder.AppendLine($"[{Library("ContainerType")}(4, 4)]");
            s_Builder.AppendLine($"public enum {s_Name} : {s_Type}");
            s_Builder.AppendLine("{");

            foreach (var s_Member in s_Members)
                s_Builder.AppendLine($"\t{Escape(s_Member.Name)} = {s_Member.Value},");

            s_Builder.AppendLine("}");
            return s_Builder.ToString();
        }

        private string GenerateClass(ClassType p_Class)
        {
            var s_IsValueType = IsValueType(p_Class);
            var s_Base = BaseOf(p_Class);
            var s_Interface = m_Interfaces.FindInterface(InterfaceName(p_Class.Name));

            if (s_Interface is null)
                Report("Class", $"{m_Game.Name}: there is no interface for '{p_Class.Name}'; run createInterfaces with this game.");

            string s_BaseName;

            if (s_Base is not null)
            {
                s_BaseName = Escape(s_Base.Name);
            }
            else
            {
                s_BaseName = Library(s_IsValueType ? "EbxSerializable" : "DataContainerBase");

                if (!string.IsNullOrEmpty(p_Class.Base))
                    Report("Base", $"{m_Game.Name}: '{p_Class.Name}' inherits '{p_Class.Base}', which the game does not declare; using '{s_BaseName}'.");
            }

            var s_Builder = new StringBuilder();
            AppendUsings(s_Builder);
            s_Builder.AppendLine($"[{Library("ContainerType")}({p_Class.Alignment}, {p_Class.Size}){Flags(p_Class.Flags)}]");
            s_Builder.AppendLine($"public {(p_Class.Name == "DataContainer" ? "abstract " : string.Empty)}class {Escape(p_Class.Name)} :");
            s_Builder.Append($"\t{s_BaseName}");

            if (s_Interface is not null)
                s_Builder.Append($",\n\tTypes::{InterfaceName(p_Class.Name)}");

            s_Builder.AppendLine();
            s_Builder.AppendLine("{");

            if (!s_IsValueType && s_Base is null)
            {
                s_Builder.AppendLine($"\t[{Library("JsonProperty")}(\"$type\", Order = -2)]");
                s_Builder.AppendLine("\tpublic string TypeName => GetType().Name;");
                s_Builder.AppendLine();
            }

            var s_Fields = p_Class.Fields.DistinctBy(p_Field => PropertyName(p_Class, p_Field)).OrderBy(p_Field => p_Field.Offset).ToList();
            var s_Inherited = s_Base is null ? [] : MembersOf(s_Base);

            foreach (var s_Field in s_Fields)
            {
                var s_Name = PropertyName(p_Class, s_Field);
                var s_Renamed = s_Name != s_Field.Name ? $"\"{s_Field.Name}\", " : string.Empty;
                var s_FieldName = s_Renamed.Length > 0 ? $", \"{s_Field.Name}\"" : string.Empty;

                s_Builder.AppendLine($"\t[{Library("ContainerField")}({s_Field.Offset}{s_FieldName}){Flags(s_Field.Flags)}, {Library("JsonProperty")}({s_Renamed}Order = {s_Field.Offset})]");
                s_Builder.AppendLine($"\tpublic {(s_Inherited.Contains(s_Name) ? "new " : string.Empty)}{BindingType(s_Field)} {EscapeKeyword(s_Name)} {{ get; set; }}{Initializer(p_Class, s_Field)}");
                s_Builder.AppendLine();
            }

            AppendConstructor(s_Builder, p_Class);

            if (s_Interface is not null)
            {
                foreach (var s_Field in s_Fields)
                    AppendInterfaceProperty(s_Builder, p_Class, s_Field, s_Interface);
            }

            AppendSerialize(s_Builder, p_Class, s_Base, s_Fields);
            s_Builder.AppendLine("}");
            return s_Builder.ToString();
        }

        /// <summary>
        /// Appends a constructor that sets the inherited fields this class gives another default.
        /// </summary>
        private void AppendConstructor(StringBuilder p_Builder, ClassType p_Class)
        {
            var s_Lines = new List<string>();

            foreach (var s_Override in p_Class.DefaultOverrides)
            {
                if (!m_Types.Classes.TryGetValue(s_Override.Class, out var s_Declaring) ||
                    s_Declaring.Fields.Find(p_Field => p_Field.Name == s_Override.Name) is not { } s_Field ||
                    Default(p_Class, s_Field, s_Override.DefaultValue) is not { } s_Default)
                    continue;

                var s_Name = PropertyName(s_Declaring, s_Field);
                var s_Hidden = false;

                // A class in between can declare a field of the same name
                for (var s_Current = p_Class; s_Current is not null && s_Current != s_Declaring; s_Current = BaseOf(s_Current))
                    s_Hidden |= s_Current.Fields.Exists(p_Field => PropertyName(s_Current, p_Field) == s_Name);

                var s_Target = s_Hidden ? $"(({Escape(s_Declaring.Name)}) this).{EscapeKeyword(s_Name)}" : EscapeKeyword(s_Name);
                s_Lines.Add($"\t\t{s_Target} = {s_Default};");
            }

            if (s_Lines.Count == 0)
                return;

            p_Builder.AppendLine($"\tpublic {Escape(p_Class.Name)}()");
            p_Builder.AppendLine("\t{");

            foreach (var s_Line in s_Lines)
                p_Builder.AppendLine(s_Line);

            p_Builder.AppendLine("\t}");
            p_Builder.AppendLine();
        }

        /// <summary>
        /// Appends the interface's version of a field, converting to and from the binding's property.
        /// </summary>
        private void AppendInterfaceProperty(StringBuilder p_Builder, ClassType p_Class, FieldType p_Field, InterfaceType p_Interface)
        {
            var s_InterfaceField = Escape(p_Field.Name);
            var s_What = $"{m_Game.Name}: '{p_Class.Name}.{p_Field.Name}'";

            if (!p_Interface.Properties.TryGetValue(s_InterfaceField, out var s_PropertyType))
            {
                Report("Field", $"{s_What} is not in the interface; leaving it out of the interface's implementation.");
                return;
            }

            // Nullability depends on the first game declaring the type, which is not necessarily this one
            var s_Expected = InterfaceTypeOf(p_Field);
            bool Matches(string p_Type) => p_Type.Replace("?", string.Empty) == s_Expected;

            var s_Union = p_Interface.Unions.GetValueOrDefault(s_PropertyType);
            var s_ValueType = s_Union is null ? s_PropertyType : s_Union.FirstOrDefault(Matches);

            if (s_ValueType is null || !Matches(s_ValueType))
            {
                Report("Type", $"{s_What} is '{s_Expected}', which the interface's '{s_PropertyType}' cannot hold; leaving it out of the interface's implementation.");
                return;
            }

            var s_Type = QualifyInterfaceType(s_ValueType);
            var s_Interface = $"Types::{InterfaceName(p_Class.Name)}";
            var s_Name = EscapeKeyword(PropertyName(p_Class, p_Field));

            // These mean something else in an accessor
            if (s_Name is "value" or "field")
                s_Name = "this." + s_Name;

            var (s_Get, s_Set) = Conversions(p_Class, p_Field, s_Name, s_Type, s_Union is null ? "value" : $"(({s_Type}) value.Value!)");

            p_Builder.AppendLine($"\t{(s_Union is null ? s_Type : $"{s_Interface}.{s_PropertyType}")} {s_Interface}.{s_InterfaceField}");
            p_Builder.AppendLine("\t{");
            p_Builder.AppendLine($"\t\tget => {(s_Union is null ? s_Get : $"new(({s_Type}) {s_Get})")};");
            p_Builder.AppendLine($"\t\tset => {s_Name} = {s_Set};");
            p_Builder.AppendLine("\t}");
            p_Builder.AppendLine();
        }

        /// <summary>
        /// The expressions that convert a binding's property to the interface's type, and a value of that type back.
        /// </summary>
        private (string Get, string Set) Conversions(ClassType p_Class, FieldType p_Field, string p_Name, string p_InterfaceType, string p_Value)
        {
            var s_Convert = InExpression(Library("BindingConversion"), "RimeLib.Serialization", p_Class);
            var s_Type = Escape(p_Field.Type);

            // The interface's type is not nullable when the first game declaring it has it as a value type
            var s_NotNull = p_InterfaceType.Contains('?') ? string.Empty : "!";

            // How one value converts, given an expression for it; null when both sides use the same type
            (Func<string, string> Get, Func<string, string> Set)? s_Item = KindOf(p_Field.Type) switch
            {
                TypeKind.Enum => (p_Item => $"{s_Convert}.ToEnum<{s_Type}, Types::{s_Type}>({p_Item})",
                    p_Item => $"{s_Convert}.ToEnum<Types::{s_Type}, {s_Type}>({p_Item})"),
                TypeKind.ValueType => (p_Item => p_Item, p_Item => $"{s_Convert}.ToValueType<{s_Type}>({p_Item})"),
                TypeKind.Class => (p_Item => $"{p_Item}.Get(){s_NotNull}", p_Item => $"{s_Convert}.ToRef<{s_Type}>({p_Item})"),
                TypeKind.Primitive when p_Field.Type == "Guid" => (p_Item => $"{s_Convert}.ToGuid({p_Item})", p_Item => p_Item),
                _ => null,
            };

            if (!p_Field.Array)
                return s_Item is null ? (p_Name, p_Value) : (s_Item.Value.Get(p_Name), s_Item.Value.Set(p_Value));

            if (s_Item is null)
                return (p_Name, $"{s_Convert}.ToList({p_Value})");

            var (s_GetItem, s_SetItem) = s_Item.Value;
            var s_InterfaceItem = p_InterfaceType[(p_InterfaceType.IndexOf('<') + 1)..^1];
            var s_BindingItem = ItemType(p_Field.Type);

            return ($"new {Library("MappedList")}<{s_BindingItem}, {s_InterfaceItem}>({p_Name}, p_Item => {s_GetItem("p_Item")}, p_Item => {s_SetItem("p_Item")})",
                KindOf(p_Field.Type) == TypeKind.Class
                    ? $"{s_Convert}.ToRefArray<{s_Type}>({p_Value})"
                    : $"{s_Convert}.ToList<{s_InterfaceItem}, {s_BindingItem}>({p_Value}, p_Item => {s_SetItem("p_Item")})");
        }

        private void AppendSerialize(StringBuilder p_Builder, ClassType p_Class, ClassType? p_Base, List<FieldType> p_Fields)
        {
            p_Builder.AppendLine($"\tpublic override void Serialize({Library("RimeWriter")} p_Writer, {Library("IEbxWriter")} p_EbxWriter)");
            p_Builder.AppendLine("\t{");

            if (WhyNotSerializable(p_Class, p_Base, p_Fields) is { } s_Reason)
            {
                Report("Layout", $"{m_Game.Name}: '{p_Class.Name}' cannot be serialized: {s_Reason}.");
                p_Builder.AppendLine($"\t\tthrow new {Library("NotSupportedException")}({Literal($"'{p_Class.Name}' cannot be serialized: {s_Reason}.")});");
                p_Builder.AppendLine("\t}");
                return;
            }

            p_Builder.AppendLine("\t\tbase.Serialize(p_Writer, p_EbxWriter);");
            var s_Position = p_Base?.Size ?? 0;

            void PadTo(int p_Offset)
            {
                if (p_Offset > s_Position)
                    p_Builder.AppendLine($"\t\tp_Writer.WriteNullBytes({p_Offset - s_Position});");

                s_Position = p_Offset;
            }

            foreach (var s_Field in p_Fields)
            {
                PadTo(s_Field.Offset);
                s_Position += WrittenSize(s_Field);

                var s_CleanName = PropertyName(p_Class, s_Field);
                var s_Name = EscapeKeyword(s_CleanName);

                if (!s_Field.Array)
                {
                    p_Builder.AppendLine($"\t\t{WriteValue(s_Field.Type, s_Name, "p_Writer")}");
                    continue;
                }

                // The loop variable is s_Entry
                var s_Local = s_CleanName == "Entry" ? "s_EntryArray" : $"s_{s_CleanName}";
                p_Builder.AppendLine($"\t\t({Library("RimeWriter")} Writer, uint ArrayIndex) {s_Local} = p_EbxWriter.GetArrayWriter({s_Name}.GetType(), {s_Name}.Count);");
                p_Builder.AppendLine($"\t\tp_Writer.Write({s_Local}.ArrayIndex);");
                p_Builder.AppendLine($"\t\tforeach (var s_Entry in {s_Name})");
                p_Builder.AppendLine("\t\t{");
                p_Builder.AppendLine($"\t\t\t{WriteValue(s_Field.Type, "s_Entry", $"{s_Local}.Writer")}");
                p_Builder.AppendLine("\t\t}");
            }

            PadTo(p_Class.Size);
            p_Builder.AppendLine("\t}");
        }

        private string? WhyNotSerializable(ClassType p_Class, ClassType? p_Base, List<FieldType> p_Fields)
        {
            if (p_Base is null && !string.IsNullOrEmpty(p_Class.Base))
                return $"its base '{p_Class.Base}' is not declared";

            var s_Position = p_Base?.Size ?? 0;

            foreach (var s_Field in p_Fields)
            {
                if (KindOf(s_Field.Type) == TypeKind.Undeclared)
                    return $"the type '{s_Field.Type}' of '{s_Field.Name}' is not declared";

                if (s_Field.Offset == c_NoOffset)
                    return $"'{s_Field.Name}' has no offset";

                if (s_Field.Offset < s_Position)
                    return $"'{s_Field.Name}' overlaps what is before it";

                s_Position = s_Field.Offset + WrittenSize(s_Field);
            }

            return s_Position > p_Class.Size ? "its fields are larger than it is" : null;
        }

        private string WriteValue(string p_Type, string p_Value, string p_Writer) => KindOf(p_Type) switch
        {
            TypeKind.Class => $"{p_Writer}.Write(p_EbxWriter.WriteImport({p_Value}));",
            TypeKind.Enum => $"{p_Writer}.Write((int) {p_Value});",
            TypeKind.ValueType => $"{p_Value}.Serialize({p_Writer}, p_EbxWriter);",
            _ when p_Type is "Guid" or "ResourceRef" or "Sha1" or "SHA1" => $"{p_Value}.Serialize({p_Writer});",
            _ when s_PrimitiveTypes[p_Type] == "string" => $"{p_Writer}.Write(p_EbxWriter.WriteString({p_Value}));",
            _ => $"{p_Writer}.Write({p_Value});",
        };

        /// <summary>
        /// How many bytes <see cref="WriteValue"/> writes. References, strings and arrays are an index.
        /// </summary>
        private int WrittenSize(FieldType p_Field)
        {
            if (p_Field.Array)
                return 4;

            return p_Field.Type switch
            {
                _ when KindOf(p_Field.Type) == TypeKind.ValueType => m_Types.Classes[p_Field.Type].Size,
                "Boolean" or "Int8" or "UInt8" => 1,
                "Int16" or "UInt16" => 2,
                "Int64" or "UInt64" or "Float64" or "ResourceRef" => 8,
                "Guid" => 16,
                "Sha1" or "SHA1" => 20,
                _ => 4,
            };
        }

        private static bool IsValueType(ClassType p_Class) => p_Class.Flags is { Count: > 0 } s_Flags && s_Flags[0] == "ValueType";

        private ClassType? BaseOf(ClassType p_Class) => string.IsNullOrEmpty(p_Class.Base) ? null : m_Types.Classes.GetValueOrDefault(p_Class.Base);

        // Classes come before enums, as in the interfaces
        private TypeKind KindOf(string p_Type) =>
            m_Types.Classes.TryGetValue(p_Type, out var s_Class) ? IsValueType(s_Class) ? TypeKind.ValueType : TypeKind.Class
            : m_Types.Enums.ContainsKey(p_Type) ? TypeKind.Enum
            : s_PrimitiveTypes.ContainsKey(p_Type) ? TypeKind.Primitive
            : TypeKind.Undeclared;

        private string Flags(IEnumerable<string>? p_Flags) =>
            string.Concat(s_LayoutFlags.Where(p_Flag => p_Flags?.Contains(p_Flag) ?? false).Select(p_Flag => $", {Library(p_Flag)}"));

        /// <summary>
        /// The name of a field's property, without '@'. Names the class cannot have get a '_'.
        /// </summary>
        private static string PropertyName(ClassType p_Class, FieldType p_Field)
        {
            var s_Name = Clean(p_Field.Name);

            return s_Name == Clean(p_Class.Name) || s_ObjectMembers.Contains(s_Name) || (!IsValueType(p_Class) && s_ContainerMembers.Contains(s_Name))
                ? s_Name + "_"
                : s_Name;
        }

        private static string EscapeKeyword(string p_Name) => s_CSharpKeywords.Contains(p_Name) ? "@" + p_Name : p_Name;

        /// <summary>
        /// The names of every property a class declares or inherits.
        /// </summary>
        private HashSet<string> MembersOf(ClassType p_Class)
        {
            if (m_Members.TryGetValue(p_Class.Name, out var s_Members))
                return s_Members;

            s_Members = p_Class.Fields.Select(p_Field => PropertyName(p_Class, p_Field)).ToHashSet(StringComparer.Ordinal);

            if (BaseOf(p_Class) is { } s_Base)
                s_Members.UnionWith(MembersOf(s_Base));

            return m_Members[p_Class.Name] = s_Members;
        }

        private string ItemType(string p_Type) => KindOf(p_Type) switch
        {
            TypeKind.Class => $"{Library("CtrRef")}<{Escape(p_Type)}>",
            TypeKind.Primitive when p_Type == "Guid" => Library("GUID"),
            TypeKind.Primitive when s_LibraryTypes.ContainsKey(s_PrimitiveTypes[p_Type]) => Library(s_PrimitiveTypes[p_Type]),
            TypeKind.Primitive => s_PrimitiveTypes[p_Type],
            TypeKind.Undeclared => $"Types::{InterfaceName(p_Type)}?",
            _ => Escape(p_Type),
        };

        private string BindingType(FieldType p_Field) => !p_Field.Array ? ItemType(p_Field.Type)
            : KindOf(p_Field.Type) == TypeKind.Class ? $"{Library("RefArray")}<{Escape(p_Field.Type)}>"
            : $"{Library("List")}<{ItemType(p_Field.Type)}>";

        /// <summary>
        /// The type the interfaces give a field like this, without nullability.
        /// </summary>
        private string InterfaceTypeOf(FieldType p_Field)
        {
            var s_Type = KindOf(p_Field.Type) switch
            {
                TypeKind.Enum => Escape(p_Field.Type),
                TypeKind.Primitive => s_PrimitiveTypes[p_Field.Type],
                _ => InterfaceName(p_Field.Type),
            };

            return p_Field.Array ? $"IList<{s_Type}>" : s_Type;
        }

        private string QualifyInterfaceType(string p_Type) => TypeName().Replace(p_Type, p_Match => p_Match.Value switch
        {
            "Guid" => "global::System.Guid",
            _ when s_LibraryTypes.ContainsKey(p_Match.Value) => Library(p_Match.Value),
            _ when s_PrimitiveTypes.ContainsValue(p_Match.Value) => p_Match.Value,
            _ => $"Types::{p_Match.Value}",
        });

        [GeneratedRegex(@"@?\w+")]
        private static partial Regex TypeName();

        private string Initializer(ClassType p_Class, FieldType p_Field)
        {
            var s_Default = Default(p_Class, p_Field, p_Field.DefaultValue);

            if (s_Default is null)
            {
                // Everything that is not a number, enum or undeclared needs an instance
                var s_Kind = KindOf(p_Field.Type);

                if (p_Field.Array || s_Kind is TypeKind.Class or TypeKind.ValueType)
                    s_Default = "new()";
                else if (s_Kind == TypeKind.Primitive)
                    s_Default = s_PrimitiveTypes[p_Field.Type] switch
                    {
                        "string" => "string.Empty",
                        "Guid" => $"{InExpression(Library("GUID"), "RimeLib.Frostbite.Core", p_Class)}.Empty",
                        "Sha1" or "ResourceRef" => "new()",
                        _ => null,
                    };
            }
            else if (IsZero(p_Field, p_Field.DefaultValue))
            {
                s_Default = null;
            }

            return s_Default is null ? string.Empty : $" = {s_Default};";
        }

        private static bool IsZero(FieldType p_Field, JsonElement? p_Value) => !HasDefault(p_Value, p_Field.Type, p_Field.Array) ||
            p_Value!.Value.ValueKind == JsonValueKind.False || (p_Value.Value.ValueKind == JsonValueKind.Number && p_Value.Value.GetDouble() == 0);

        /// <summary>
        /// A default value as an expression in a class, or null when it is not known.
        /// </summary>
        private string? Default(ClassType p_Class, FieldType p_Field, JsonElement? p_Value)
        {
            if (p_Field.Array || !HasDefault(p_Value, p_Field.Type, p_Field.Array))
                return null;

            var s_Value = p_Value!.Value;

            switch (KindOf(p_Field.Type))
            {
                case TypeKind.Enum when s_Value.ValueKind == JsonValueKind.Number:
                {
                    var s_Type = Escape(p_Field.Type);
                    var s_Number = s_Value.GetInt64();
                    var s_Member = m_Types.Enums[p_Field.Type].Members.FirstOrDefault(p_Member => p_Member.Value == s_Number);
                    return s_Member is null ? $"({s_Type}) ({s_Number})" : $"{InExpression(s_Type, m_Namespace, p_Class)}.{Escape(s_Member.Name)}";
                }
                case TypeKind.ValueType when s_Value.ValueKind == JsonValueKind.Object:
                {
                    // Only what differs from the value type's own defaults
                    var s_ValueType = m_Types.Classes[p_Field.Type];
                    var s_Members = new List<string>();

                    foreach (var s_Property in s_Value.EnumerateObject())
                    {
                        if (s_ValueType.Fields.Find(p_Member => p_Member.Name == s_Property.Name) is not { } s_Field)
                        {
                            Report("Default", $"{m_Game.Name}: a default of '{p_Class.Name}' sets '{p_Field.Type}.{s_Property.Name}', which does not exist.");
                            continue;
                        }

                        if (Default(p_Class, s_Field, s_Property.Value) is not { } s_Default || s_Default == Default(p_Class, s_Field, s_Field.DefaultValue) ||
                            (s_Default == "new()" || IsZero(s_Field, s_Property.Value)) && IsZero(s_Field, s_Field.DefaultValue))
                            continue;

                        s_Members.Add($"{EscapeKeyword(PropertyName(s_ValueType, s_Field))} = {s_Default}");
                    }

                    return s_Members.Count == 0 ? "new()" : $"new() {{ {string.Join(", ", s_Members)} }}";
                }
                case TypeKind.Primitive:
                    return PrimitiveDefault(p_Class, s_PrimitiveTypes[p_Field.Type], s_Value);
                default:
                    return null;
            }
        }

        private string? PrimitiveDefault(ClassType p_Class, string p_Type, JsonElement p_Value)
        {
            switch (p_Type)
            {
                case "bool":
                    return p_Value.ValueKind switch { JsonValueKind.True => "true", JsonValueKind.False => "false", _ => null };
                case "string" when p_Value.ValueKind == JsonValueKind.String:
                    return p_Value.GetString()!.Length == 0 ? "string.Empty" : Literal(p_Value.GetString()!);
                case "Guid" when p_Value.ValueKind == JsonValueKind.String && Guid.TryParse(p_Value.GetString(), out var s_Guid):
                    return s_Guid == Guid.Empty
                        ? $"{InExpression(Library("GUID"), "RimeLib.Frostbite.Core", p_Class)}.Empty"
                        : $"new(\"{s_Guid}\")";
                case "Sha1" when p_Value.ValueKind == JsonValueKind.String:
                    return p_Value.GetString()!.All(p_Char => p_Char == '0') ? "new()" : $"new({Literal(p_Value.GetString()!)})";
            }

            if (p_Value.ValueKind != JsonValueKind.Number)
                return null;

            var s_Text = p_Value.GetRawText();

            return p_Type switch
            {
                "float" => s_Text + "f",
                "double" => s_Text + "d",
                "sbyte" or "byte" or "short" or "ushort" or "int" or "uint" or "long" or "ulong" => s_Text,
                _ => null,
            };
        }

        /// <summary>
        /// A string literal.
        /// </summary>
        private static string Literal(string p_Text)
        {
            var s_Builder = new StringBuilder("\"");

            foreach (var s_Char in p_Text)
            {
                if (s_Char is '"' or '\\')
                    s_Builder.Append('\\').Append(s_Char);
                else if (s_Char is < ' ' or > '~')
                    s_Builder.Append($"\\u{(int) s_Char:x4}");
                else
                    s_Builder.Append(s_Char);
            }

            return s_Builder.Append('"').ToString();
        }
    }
}
