// See https://aka.ms/new-console-template for more information

using System.Text;
using System.Text.Json;
using CommandLine;
using RimeLib;
using RimeLib.Content.Mounting;
using RimeLib.Serialization.Generation;
using RimeLib.Utils;
using TypeGenerator.Options;

namespace TypeGenerator;

internal partial class Program
{
    static Task Main(string[] p_Args)
    {
        try
        {
            Parser.Default.ParseArguments<ParseGameOptions, CreateInterfacesOptions, CreateGameBindings>(p_Args).WithParsed<ParseGameOptions>(p_Options =>
            {
                try
                {
                    // Block until done: an async void handler would let Main return (and the process exit) mid-write,
                    // leaving a truncated json.
                    LoadAndParseGame(p_Options).GetAwaiter().GetResult();
                    Console.WriteLine("dumping complete.");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Environment.Exit(1);
                }
            }).WithParsed<CreateInterfacesOptions>(p_Options =>
            {
                try
                {
                    // Block until done: an async void handler would let Main return (and the process exit) mid-generation.
                    if (!LoadAndGenerateInterfaces(p_Options).GetAwaiter().GetResult())
                    {
                        Console.WriteLine("interface generation stopped, nothing was written.");
                        Environment.Exit(1);
                    }

                    Console.WriteLine("interface generation complete.");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Environment.Exit(1);
                }
            }).WithParsed<CreateGameBindings>(p_Options =>
            {
                try
                {
                    // Block until done: an async void handler would let Main return (and the process exit) mid-generation.
                    if (!LoadAndGenerateBindings(p_Options).GetAwaiter().GetResult())
                    {
                        Console.WriteLine("binding generation failed.");
                        Environment.Exit(1);
                    }

                    Console.WriteLine("binding generation complete.");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Environment.Exit(1);
                }
            }).WithNotParsed(p_Error =>
            {
                Environment.Exit(1);
            });
            return Task.CompletedTask;
        }
        catch (Exception exception)
        {
            return Task.FromException(exception);
        }
    }

    static async Task LoadAndParseGame(ParseGameOptions p_Options)
    {
        // Load the base libraries
        if (!AssemblyUtils.LoadSupportAssembly(AssemblyType.Content, p_Options.EngineType) ||
            !AssemblyUtils.LoadSupportAssembly(AssemblyType.Serialization, p_Options.EngineType))
        {
            Console.WriteLine("Could not load support assemblies.");
            return;
        }

        var s_Mounter = EngineInterfaceRegistry.Create<IEngineMounter>(p_Options.EngineType);
        
        Console.WriteLine($"Mounting game with engine '{p_Options.EngineType}' at path '{p_Options.GamePath}'. Please wait, this could take a while.");
        
        await s_Mounter.Mount(p_Options.GamePath, true, p_Options.EngineType);
        
        var s_Generator = EngineInterfaceRegistry.Create<IEbxTypesGenerator>(p_Options.EngineType);
        
#if DEBUG
        foreach (var (s_Name, s_MountedPartition) in s_Mounter.GetPartitions())
        {
            if (!p_Options.Quiet)
                Console.WriteLine($"Parsing {s_Name}.");

            s_Generator.ParseEbx(s_Name, s_MountedPartition);
        }
#else
        // ParseEbx is thread-safe, so partitions are parsed concurrently; reading each
        // partition's descriptors is the expensive part.
        Parallel.ForEach(s_Mounter.GetPartitions(), p_Partition =>
        {
            if (!p_Options.Quiet)
                Console.WriteLine($"Parsing {p_Partition.Key}.");

            s_Generator.ParseEbx(p_Partition.Key, p_Partition.Value);
        });
#endif
        
        var s_Game = s_Generator.ParseGame(p_Options.GameName);
        
        var s_Data = JsonSerializer.Serialize<Game>(s_Game, new  JsonSerializerOptions { WriteIndented = true });
        
        if (!Directory.Exists(p_Options.OutputDirectory))
            Directory.CreateDirectory(p_Options.OutputDirectory);
        
        await File.WriteAllTextAsync(Path.Combine(p_Options.OutputDirectory, $"{p_Options.GameName}.json"), s_Data);
    }

    /// <summary>
    /// Merges every game json in the input directory and writes an interface per class.
    /// </summary>
    /// <returns>false when the user chose to stop, in which case nothing is written</returns>
    static async Task<bool> LoadAndGenerateInterfaces(CreateInterfacesOptions p_Options)
    {
        // Hold all of the loaded games
        var s_GamesList = new List<Game>();

        if (!Directory.Exists(p_Options.InputDirectory))
        {
            Console.WriteLine($"Input directory '{p_Options.InputDirectory}' does not exist.");
            return false;
        }

        // Get a list of .json files in the input directory, sorted so the output (and "first seen" choices) are stable
        var s_GameJsonList = Directory.GetFiles(p_Options.InputDirectory, "*.json");
        Array.Sort(s_GameJsonList, StringComparer.Ordinal);

        var s_GameNames = new HashSet<string>(StringComparer.Ordinal);

        // Iterate all of the json files
        foreach (var s_GameJson in s_GameJsonList)
        {
            var s_Game = await LoadGame(s_GameJson);

            if (s_Game is null)
                continue;

            if (!s_GameNames.Add(s_Game.Name))
            {
                Report("Game", $"'{s_GameJson}' is a second copy of game '{s_Game.Name}', skipping it.");
                continue;
            }

            if (!p_Options.Quiet)
                Console.WriteLine($"Loaded {s_Game.Name} ({s_Game.Classes.Count} classes, {s_Game.Enums.Count} enums) from {s_GameJson}.");

            // Add to our final list
            s_GamesList.Add(s_Game);
        }

        if (s_GamesList.Count == 0)
        {
            Console.WriteLine($"No game jsons could be loaded from '{p_Options.InputDirectory}'.");
            return false;
        }

        // Merge every game's classes and enums by name
        var s_Classes = new SortedDictionary<string, MergedClass>(StringComparer.Ordinal);
        var s_Enums = new SortedDictionary<string, MergedEnum>(StringComparer.Ordinal);

        foreach (var s_Game in s_GamesList)
        {
            var s_SeenClasses = new HashSet<string>(StringComparer.Ordinal);

            foreach (var s_Class in s_Game.Classes)
            {
                if (string.IsNullOrEmpty(s_Class.Name))
                {
                    Report("Class", $"{s_Game.Name} has a class without a name, skipping it.");
                    continue;
                }

                if (!s_SeenClasses.Add(s_Class.Name))
                {
                    Report("Class", $"{s_Game.Name} declares class '{s_Class.Name}' more than once, keeping the first.");
                    continue;
                }

                if (!s_Classes.TryGetValue(s_Class.Name, out var s_Merged))
                    s_Classes[s_Class.Name] = s_Merged = new MergedClass { Name = s_Class.Name };

                s_Merged.Sources.Add((s_Game.Name, s_Class));

                var s_SeenFields = new HashSet<string>(StringComparer.Ordinal);

                foreach (var s_Field in s_Class.Fields)
                {
                    if (!s_SeenFields.Add(s_Field.Name))
                    {
                        Report("Field", $"{s_Game.Name}: '{s_Class.Name}.{s_Field.Name}' is declared more than once, keeping the first.");
                        continue;
                    }

                    if (!s_Merged.FieldsByName.TryGetValue(s_Field.Name, out var s_MergedField))
                    {
                        s_MergedField = new MergedField { Name = s_Field.Name };
                        s_Merged.FieldsByName[s_Field.Name] = s_MergedField;
                        s_Merged.Fields.Add(s_MergedField);
                    }

                    s_MergedField.Sources.Add((s_Game.Name, s_Field));
                }
            }

            var s_SeenEnums = new HashSet<string>(StringComparer.Ordinal);

            foreach (var s_Enum in s_Game.Enums)
            {
                if (string.IsNullOrEmpty(s_Enum.Name))
                {
                    Report("Enum", $"{s_Game.Name} has an enum without a name, skipping it.");
                    continue;
                }

                if (!s_SeenEnums.Add(s_Enum.Name))
                {
                    Report("Enum", $"{s_Game.Name} declares enum '{s_Enum.Name}' more than once, keeping the first.");
                    continue;
                }

                if (!s_Enums.TryGetValue(s_Enum.Name, out var s_Merged))
                    s_Enums[s_Enum.Name] = s_Merged = new MergedEnum { Name = s_Enum.Name };

                s_Merged.Sources.Add((s_Game.Name, s_Enum));
            }
        }

        // A name used as both a class and an enum makes field types ambiguous; fields resolve to the class
        foreach (var s_Name in s_Classes.Keys.Where(s_Enums.ContainsKey))
        {
            Report("Name", $"'{s_Name}' is a class in {JoinGames(s_Classes[s_Name].Sources.Select(p_Source => p_Source.Game))} " +
                           $"and an enum in {JoinGames(s_Enums[s_Name].Sources.Select(p_Source => p_Source.Game))}; fields of that type use the interface.");
        }

        // Every game's own types, to describe its default values with
        var s_GameTypes = s_GamesList.ToDictionary(p_Game => p_Game.Name, p_Game => new GameTypes(p_Game), StringComparer.Ordinal);

        // Resolve the base interfaces of every class
        foreach (var s_Class in s_Classes.Values)
        {
            var s_Categories = s_Class.Sources
                .GroupBy(p_Source => p_Source.Class.Flags is { Count: > 0 } ? p_Source.Class.Flags[0] : "Unknown")
                .ToList();

            if (s_Categories.Count > 1)
                Report("Category", $"'{s_Class.Name}' is {string.Join(", ", s_Categories.Select(p_Group => $"{p_Group.Key} in {JoinGames(p_Group.Select(p_Source => p_Source.Game))}"))}.");

            // The category is reported above
            ReportDifferences("Flags", $"'{s_Class.Name}' has different flags",
                s_Class.Sources.Select(p_Source => (p_Source.Game, DescribeFlags(p_Source.Class.Flags?.Skip(1)))));

            var s_Bases = s_Class.Sources
                .GroupBy(p_Source => string.IsNullOrEmpty(p_Source.Class.Base) ? string.Empty : p_Source.Class.Base, StringComparer.Ordinal)
                .ToList();

            if (s_Bases.Count > 1)
            {
                Report("Base", $"'{s_Class.Name}' has different bases: " +
                               string.Join(", ", s_Bases.Select(p_Group => $"{(p_Group.Key.Length == 0 ? "no base" : $"'{p_Group.Key}'")} in {JoinGames(p_Group.Select(p_Source => p_Source.Game))}")) +
                               ". The interface inherits all of them.");
            }

            foreach (var s_Base in s_Bases.Select(p_Group => p_Group.Key).Where(p_Base => p_Base.Length > 0))
            {
                if (s_Classes.ContainsKey(s_Base))
                    s_Class.Bases.Add(s_Base);
                else
                    Report("Base", $"'{s_Class.Name}' inherits '{s_Base}', which no game declares; the interface leaves it out.");
            }
        }

        // Merging different bases across games can make a cycle, which interfaces cannot have: drop the edge that closes it
        var s_VisitState = new Dictionary<string, int>(StringComparer.Ordinal);

        void Visit(MergedClass p_Class)
        {
            s_VisitState[p_Class.Name] = 1;

            for (var i = p_Class.Bases.Count - 1; i >= 0; --i)
            {
                var s_Base = p_Class.Bases[i];
                s_VisitState.TryGetValue(s_Base, out var s_State);

                if (s_State == 1)
                {
                    Report("Base", $"'{p_Class.Name}' inheriting '{s_Base}' makes an inheritance cycle across games; the interface leaves that base out.");
                    p_Class.Bases.RemoveAt(i);
                }
                else if (s_State == 0)
                {
                    Visit(s_Classes[s_Base]);
                }
            }

            s_VisitState[p_Class.Name] = 2;
        }

        foreach (var s_Class in s_Classes.Values)
        {
            if (!s_VisitState.ContainsKey(s_Class.Name))
                Visit(s_Class);
        }

        // Every field name declared by any ancestor, to spot properties that hide an inherited one
        var s_InheritedFields = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);

        HashSet<string> GetInheritedFields(MergedClass p_Class)
        {
            if (s_InheritedFields.TryGetValue(p_Class.Name, out var s_Cached))
                return s_Cached;

            var s_Fields = new HashSet<string>(StringComparer.Ordinal);

            foreach (var s_Base in p_Class.Bases.Select(p_Base => s_Classes[p_Base]))
            {
                s_Fields.UnionWith(s_Base.FieldsByName.Keys);
                s_Fields.UnionWith(GetInheritedFields(s_Base));
            }

            return s_InheritedFields[p_Class.Name] = s_Fields;
        }

        // Files are only written once every conflict is resolved, so stopping leaves no partial output
        var s_Files = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        var s_Identifiers = new HashSet<string>(StringComparer.Ordinal);

        void AddFile(string p_TypeName, string p_Identifier, string p_Contents)
        {
            if (!s_Identifiers.Add(p_Identifier))
            {
                Report("Name", $"'{p_TypeName}' would be named '{p_Identifier}', which another type already uses; skipping it.");
                return;
            }

            AddTypeFile(s_Files, p_Identifier, p_Contents);
        }

        // Write an interface per class
        foreach (var s_Class in s_Classes.Values)
        {
            var s_ClassGames = s_Class.Sources.Select(p_Source => p_Source.Game).ToList();
            var s_Inherited = GetInheritedFields(s_Class);
            var s_InterfaceName = InterfaceName(s_Class.Name);

            var s_Builder = new StringBuilder();
            AppendFileHeader(s_Builder);
            s_Builder.AppendLine("\t/// <summary>");
            s_Builder.AppendLine($"\t/// {s_Class.Name}, declared in {JoinGames(s_ClassGames)}.");
            s_Builder.AppendLine("\t/// </summary>");
            AppendClassRemarks(s_Builder, s_Class, s_GameTypes);
            s_Builder.Append($"\tpublic interface {s_InterfaceName}");

            if (s_Class.Bases.Count > 0)
                s_Builder.Append(" :\n\t\t" + string.Join(",\n\t\t", s_Class.Bases.Select(InterfaceName)));

            s_Builder.AppendLine();
            s_Builder.AppendLine("\t{");

            // Unions are nested in the interface ahead of its properties, so they're written apart and joined at the end
            var s_Unions = new StringBuilder();
            var s_Properties = new StringBuilder();
            var s_First = true;

            foreach (var s_Field in s_Class.Fields)
            {
                var s_FieldGames = s_Field.Sources.Select(p_Source => p_Source.Game).ToList();

                var s_Types = s_Field.Sources
                    .GroupBy(p_Source => (p_Source.Field.Type, p_Source.Field.Array))
                    .ToList();

                var s_TypesDescription = string.Join(", ", s_Types.Select(p_Group =>
                    $"{DescribeType(p_Group.Key.Type, p_Group.Key.Array)} in {JoinGames(p_Group.Select(p_Source => p_Source.Game))}"));

                string? s_PropertyType;

                if (s_Types.Count == 1)
                {
                    s_PropertyType = PropertyType(s_Class.Name, s_Field.Name, s_Types[0].Key.Type, s_Types[0].Key.Array, s_Classes, s_Enums);
                }
                else
                {
                    // Type differences between games: the user decides, unless --yes accepts the default (a union)
                    Report("Type", $"'{s_Class.Name}.{s_Field.Name}' has different types: {s_TypesDescription}.");

                    var s_Choices = s_Types
                        .Select(p_Group => (
                            Description: $"{DescribeType(p_Group.Key.Type, p_Group.Key.Array)} from {JoinGames(p_Group.Select(p_Source => p_Source.Game))}",
                            PropertyType: PropertyType(s_Class.Name, s_Field.Name, p_Group.Key.Type, p_Group.Key.Array, s_Classes, s_Enums)))
                        .ToList();

                    var (s_Resolution, s_ChosenType) = p_Options.Yes
                        ? (ConflictResolution.Union, null)
                        : AskTypeConflict($"{s_Class.Name}.{s_Field.Name}", s_Choices);

                    if (s_Resolution == ConflictResolution.Stop)
                        return false;

                    if (s_Resolution == ConflictResolution.Omit)
                        continue;

                    if (s_Resolution == ConflictResolution.Union)
                    {
                        s_PropertyType = CleanIdentifier(s_Field.Name, $"field '{s_Class.Name}.{s_Field.Name}'") + "Union";

                        if (s_Unions.Length > 0)
                            s_Unions.AppendLine();

                        AppendUnion(s_Unions, s_PropertyType, $"{s_Class.Name}.{s_Field.Name}", s_Choices);
                    }
                    else
                    {
                        s_PropertyType = s_ChosenType;
                    }
                }

                // Fields only some games have
                if (s_FieldGames.Count < s_ClassGames.Count)
                {
                    Report("Missing", $"'{s_Class.Name}.{s_Field.Name}' is in {JoinGames(s_FieldGames)} " +
                                      $"but not in {JoinGames(s_ClassGames.Except(s_FieldGames))}.");
                }

                var s_FieldFlags = s_Field.Sources.Select(p_Source => (p_Source.Game, Text: DescribeFlags(p_Source.Field.Flags))).ToList();
                ReportDifferences("Flags", $"'{s_Class.Name}.{s_Field.Name}' has different flags", s_FieldFlags);

                // Games that do not know the default are left out
                var s_Defaults = s_Field.Sources
                    .Where(p_Source => HasDefault(p_Source.Field.DefaultValue, p_Source.Field.Type, p_Source.Field.Array))
                    .Select(p_Source => (p_Source.Game, Text: DescribeDefault(p_Source.Field.DefaultValue!.Value, p_Source.Field.Type, s_GameTypes[p_Source.Game])))
                    .ToList();

                // Values of different types always differ, and the types are already reported
                if (s_Types.Count == 1)
                    ReportDifferences("Default", $"'{s_Class.Name}.{s_Field.Name}' has different default values", s_Defaults);

                var s_Hides = s_Inherited.Contains(s_Field.Name);

                if (s_Hides)
                    Report("Hides", $"'{s_Class.Name}.{s_Field.Name}' is also declared by a base of '{s_Class.Name}'; the property is marked 'new'.");

                var s_PropertyName = Identifier(s_Field.Name, $"field '{s_Class.Name}.{s_Field.Name}'");

                if (!s_First)
                    s_Properties.AppendLine();

                s_First = false;

                s_Properties.AppendLine("\t\t/// <remarks>");
                s_Properties.AppendLine($"\t\t/// {s_Field.Name}: {s_TypesDescription}.<br/>");
                s_Properties.AppendLine($"\t\t/// Flags: {XmlText(DescribeByGame(s_FieldFlags))}.<br/>");
                if (s_Defaults.Count > 0)
                    s_Properties.AppendLine($"\t\t/// Default: {XmlText(DescribeByGame(s_Defaults))}.<br/>");
                s_Properties.AppendLine("\t\t/// </remarks>");
                s_Properties.AppendLine($"\t\t{(s_Hides ? "new " : string.Empty)}{s_PropertyType} {s_PropertyName}");
                s_Properties.AppendLine("\t\t{");
                s_Properties.AppendLine("\t\t\tget => throw new NotImplementedException();");
                s_Properties.AppendLine("\t\t\tset => throw new NotImplementedException();");
                s_Properties.AppendLine("\t\t}");
            }

            s_Builder.Append(s_Unions);

            if (s_Unions.Length > 0 && s_Properties.Length > 0)
                s_Builder.AppendLine();

            s_Builder.Append(s_Properties);
            s_Builder.AppendLine("\t}");
            s_Builder.AppendLine("}");

            AddFile(s_Class.Name, s_InterfaceName, s_Builder.ToString());
        }

        // Write a general enum per enum: every member name from every game. Games disagree on values,
        // so the general enum's values are its own; each game's enum is mapped to it by member name later.
        foreach (var s_Enum in s_Enums.Values)
        {
            var s_EnumGames = s_Enum.Sources.Select(p_Source => p_Source.Game).ToList();

            // Member name -> each game's value for it, in first-seen order
            var s_Members = new List<(string Name, List<(string Game, long Value)> Values)>();
            var s_MembersByName = new Dictionary<string, List<(string Game, long Value)>>(StringComparer.Ordinal);

            foreach (var (s_GameName, s_GameEnum) in s_Enum.Sources)
            {
                foreach (var s_GameMember in s_GameEnum.Members)
                {
                    if (!s_MembersByName.TryGetValue(s_GameMember.Name, out var s_Values))
                    {
                        s_MembersByName[s_GameMember.Name] = s_Values = [];
                        s_Members.Add((s_GameMember.Name, s_Values));
                    }

                    s_Values.Add((s_GameName, s_GameMember.Value));
                }
            }

            foreach (var (s_MemberName, s_Values) in s_Members)
            {
                // The same member with different values in different games
                var s_DistinctValues = s_Values.GroupBy(p_Value => p_Value.Value).ToList();

                if (s_DistinctValues.Count > 1)
                {
                    Report("EnumValue", $"'{s_Enum.Name}.{s_MemberName}' is " +
                                        string.Join(", ", s_DistinctValues.Select(p_Group => $"{p_Group.Key} in {JoinGames(p_Group.Select(p_Value => p_Value.Game))}")) + ".");
                }

                // Members only some games have
                if (s_Values.Count < s_EnumGames.Count)
                {
                    Report("EnumMissing", $"'{s_Enum.Name}.{s_MemberName}' is in {JoinGames(s_Values.Select(p_Value => p_Value.Game))} " +
                                          $"but not in {JoinGames(s_EnumGames.Except(s_Values.Select(p_Value => p_Value.Game)))}.");
                }
            }

            // The same value under different names in different games
            foreach (var s_Group in s_Members
                         .SelectMany(p_Member => p_Member.Values.Select(p_Value => (Member: p_Member.Name, p_Value.Game, p_Value.Value)))
                         .GroupBy(p_Entry => p_Entry.Value))
            {
                var s_Names = s_Group.GroupBy(p_Entry => p_Entry.Member, StringComparer.Ordinal).ToList();

                if (s_Names.Count < 2 || s_Names.All(p_Name => p_Name.Count() == s_EnumGames.Count))
                    continue;

                Report("EnumName", $"'{s_Enum.Name}' value {s_Group.Key} is named " +
                                   string.Join(", ", s_Names.Select(p_Name => $"'{p_Name.Key}' in {JoinGames(p_Name.Select(p_Entry => p_Entry.Game))}")) + ".");
            }

            var s_EnumName = Identifier(s_Enum.Name, $"enum '{s_Enum.Name}'");

            var s_Builder = new StringBuilder();
            AppendFileHeader(s_Builder);
            s_Builder.AppendLine("\t/// <summary>");
            s_Builder.AppendLine($"\t/// {s_Enum.Name}, declared in {JoinGames(s_EnumGames)}.");
            s_Builder.AppendLine("\t/// General enum: its values are not any game's values, each game's enum maps to it by member name.");
            s_Builder.AppendLine("\t/// </summary>");
            s_Builder.AppendLine($"\tpublic enum {s_EnumName}");
            s_Builder.AppendLine("\t{");

            for (var i = 0; i < s_Members.Count; ++i)
            {
                var (s_MemberName, s_Values) = s_Members[i];

                if (i > 0)
                    s_Builder.AppendLine();

                s_Builder.AppendLine($"\t\t/// <remarks>{string.Join(", ", s_Values.Select(p_Value => $"{p_Value.Game}: {p_Value.Value}"))}.</remarks>");
                s_Builder.AppendLine($"\t\t{Identifier(s_MemberName, $"enum member '{s_Enum.Name}.{s_MemberName}'")}{(i < s_Members.Count - 1 ? "," : string.Empty)}");
            }

            s_Builder.AppendLine("\t}");
            s_Builder.AppendLine("}");

            AddFile(s_Enum.Name, s_EnumName.TrimStart('@'), s_Builder.ToString());
        }

        // Runtime types that fields use but no json describes: an empty interface each, so the fields still have a type
        foreach (var s_Type in s_UndeclaredTypes)
        {
            var s_Builder = new StringBuilder();
            AppendFileHeader(s_Builder);
            s_Builder.AppendLine("\t/// <summary>");
            s_Builder.AppendLine($"\t/// {XmlText(s_Type)}, which fields use but no game declares.");
            s_Builder.AppendLine("\t/// </summary>");
            s_Builder.AppendLine($"\tpublic interface {InterfaceName(s_Type)}");
            s_Builder.AppendLine("\t{");
            s_Builder.AppendLine("\t}");
            s_Builder.AppendLine("}");

            AddFile(s_Type, InterfaceName(s_Type), s_Builder.ToString());
        }

        if (!Directory.Exists(p_Options.OutputDirectory))
            Directory.CreateDirectory(p_Options.OutputDirectory);

        foreach (var (s_FileName, s_Contents) in s_Files)
            await File.WriteAllTextAsync(Path.Combine(p_Options.OutputDirectory, s_FileName), s_Contents);

        if (!p_Options.Quiet)
        {
            Console.WriteLine($"Wrote {s_Classes.Count} interfaces and {s_Enums.Count} enums from {s_GamesList.Count} games to '{p_Options.OutputDirectory}'.");
            Console.WriteLine($"Reported {s_ReportCount} conflicts.");
        }

        return true;
    }

    /// <summary>
    /// Reads a game json.
    /// </summary>
    /// <returns>null when it could not be read, which is printed</returns>
    private static async Task<Game?> LoadGame(string p_Path)
    {
        Game? s_Game = null;
        var s_Error = string.Empty;

        try
        {
            s_Game = JsonSerializer.Deserialize<Game>(await File.ReadAllTextAsync(p_Path));
        }
        catch (JsonException s_Exception)
        {
            s_Error = $": {s_Exception.Message}";
        }

        if (s_Game is null)
        {
            Console.WriteLine($"Could not load json {p_Path}{s_Error}.");
            return null;
        }

        if (string.IsNullOrEmpty(s_Game.Name))
        {
            s_Game.Name = Path.GetFileNameWithoutExtension(p_Path);
            Report("Game", $"'{p_Path}' has no game name, using '{s_Game.Name}'.");
        }

        return s_Game;
    }

    private static int s_ReportCount;

    /// <summary>
    /// Prints a conflict between (or inside) the game jsons.
    /// </summary>
    private static void Report(string p_Category, string p_Message)
    {
        ++s_ReportCount;
        Console.WriteLine($"[{p_Category}] {p_Message}");
    }

    /// <summary>
    /// Reports a property that is not the same in every game.
    /// </summary>
    private static void ReportDifferences(string p_Category, string p_Message, IEnumerable<(string Game, string Text)> p_Values)
    {
        var s_Values = p_Values.ToList();

        if (s_Values.Select(p_Value => p_Value.Text).Distinct(StringComparer.Ordinal).Count() > 1)
            Report(p_Category, $"{p_Message}: {DescribeByGame(s_Values)}.");
    }

    /// <summary>
    /// The distinct texts, each with the games that have it.
    /// </summary>
    private static string DescribeByGame(IEnumerable<(string Game, string Text)> p_Values) =>
        string.Join(", ", p_Values
            .GroupBy(p_Value => p_Value.Text, StringComparer.Ordinal)
            .Select(p_Group => $"{p_Group.Key} in {JoinGames(p_Group.Select(p_Value => p_Value.Game))}"));

    private static string DescribeFlags(IEnumerable<string>? p_Flags)
    {
        // The order has no meaning
        var s_Flags = string.Join(" | ", (p_Flags ?? []).Order(StringComparer.Ordinal));
        return s_Flags.Length > 0 ? s_Flags : "none";
    }

    /// <summary>
    /// Whether a default value is known. Older jsons have an empty string for every field, which only a string can really have.
    /// </summary>
    private static bool HasDefault(JsonElement? p_Value, string p_Type, bool p_Array)
    {
        if (p_Value is not { } s_Value || s_Value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
            return false;

        return s_Value.ValueKind != JsonValueKind.String || s_Value.GetString()!.Length > 0 || (!p_Array && p_Type is "CString" or "String");
    }

    /// <summary>
    /// A default value as text. Enum values are named by the game's own enum, since games disagree on the numbers.
    /// </summary>
    private static string DescribeDefault(JsonElement p_Value, string p_Type, GameTypes p_Types)
    {
        if (p_Value.ValueKind == JsonValueKind.Number && p_Types.Enums.TryGetValue(p_Type, out var s_Enum)
            && p_Value.TryGetInt64(out var s_Number) && s_Enum.Members.FirstOrDefault(p_Member => p_Member.Value == s_Number) is { } s_EnumMember)
            return s_EnumMember.Name;

        if (p_Value.ValueKind == JsonValueKind.Object)
        {
            p_Types.Classes.TryGetValue(p_Type, out var s_Class);

            return "{ " + string.Join(", ", p_Value.EnumerateObject().Select(p_Member =>
            {
                var s_MemberType = s_Class?.Fields.Find(p_Field => p_Field.Name == p_Member.Name)?.Type ?? string.Empty;
                return $"{p_Member.Name}: {DescribeDefault(p_Member.Value, s_MemberType, p_Types)}";
            })) + " }";
        }

        return p_Value.GetRawText();
    }

    /// <summary>
    /// Appends the flags of a class, and the inherited defaults it changes, per game.
    /// </summary>
    private static void AppendClassRemarks(StringBuilder p_Builder, MergedClass p_Class, IReadOnlyDictionary<string, GameTypes> p_GameTypes)
    {
        p_Builder.AppendLine("\t/// <remarks>");
        p_Builder.AppendLine($"\t/// Flags: {XmlText(DescribeByGame(p_Class.Sources.Select(p_Source => (p_Source.Game, DescribeFlags(p_Source.Class.Flags)))))}.<br/>");

        var s_Overrides = p_Class.Sources
            .SelectMany(p_Source => p_Source.Class.DefaultOverrides.Select(p_Override => (p_Source.Game, Override: p_Override)))
            .GroupBy(p_Entry => $"{p_Entry.Override.Class}.{p_Entry.Override.Name}", StringComparer.Ordinal);

        foreach (var s_Override in s_Overrides)
        {
            var s_Values = new List<(string Game, string Text)>();

            foreach (var (s_Game, s_Entry) in s_Override)
            {
                var s_Types = p_GameTypes[s_Game];
                s_Types.Classes.TryGetValue(s_Entry.Class, out var s_Declaring);
                var s_Field = s_Declaring?.Fields.Find(p_Field => p_Field.Name == s_Entry.Name);
                var s_Type = s_Field?.Type ?? string.Empty;

                if (HasDefault(s_Entry.DefaultValue, s_Type, s_Field?.Array ?? false))
                    s_Values.Add((s_Game, DescribeDefault(s_Entry.DefaultValue!.Value, s_Type, s_Types)));
            }

            if (s_Values.Count == 0)
                continue;

            ReportDifferences("Default", $"'{p_Class.Name}' overrides the default value of '{s_Override.Key}' differently", s_Values);
            p_Builder.AppendLine($"\t/// Default of {s_Override.Key}: {XmlText(DescribeByGame(s_Values))}.<br/>");
        }

        p_Builder.AppendLine("\t/// </remarks>");
    }

    private static string JoinGames(IEnumerable<string> p_Games) => string.Join(", ", p_Games);

    private static string DescribeType(string p_Type, bool p_Array) => p_Array ? $"'{p_Type}[]'" : $"'{p_Type}'";

    /// <summary>
    /// Adds a type's file. Types whose names differ only by case would share a file on Windows, so later ones
    /// get a number: Name.cs, Name.2.cs and so on.
    /// </summary>
    private static void AddTypeFile(Dictionary<string, string> p_Files, string p_Identifier, string p_Contents)
    {
        for (var i = 1; !p_Files.TryAdd(TypeFileName(p_Identifier, i), p_Contents); ++i)
        {
        }
    }

    private static string TypeFileName(string p_Identifier, int p_Number) => p_Number == 1 ? $"{p_Identifier}.cs" : $"{p_Identifier}.{p_Number}.cs";

    private static void AppendFileHeader(StringBuilder p_Builder)
    {
        AppendBanner(p_Builder);
        p_Builder.AppendLine("using System;");
        p_Builder.AppendLine("using System.Collections.Generic;");
        p_Builder.AppendLine("using RimeLib.Frostbite.Core;");
        p_Builder.AppendLine();
        p_Builder.AppendLine("namespace Rime.Serialization.Types");
        p_Builder.AppendLine("{");
    }

    private static void AppendBanner(StringBuilder p_Builder)
    {
        p_Builder.AppendLine("///////////////////////////////////////////////////////////////");
        p_Builder.AppendLine("//                                                           //");
        p_Builder.AppendLine("// This is an automatically generated file.                  //");
        p_Builder.AppendLine("// Do *NOT* modify unless you really know what you're doing. //");
        p_Builder.AppendLine("//                                                           //");
        p_Builder.AppendLine("///////////////////////////////////////////////////////////////");
        p_Builder.AppendLine();
    }

    /// <summary>
    /// Ebx primitive type names and the C# type a property uses for them.
    /// </summary>
    private static readonly Dictionary<string, string> s_PrimitiveTypes = new(StringComparer.Ordinal)
    {
        ["Boolean"] = "bool",
        ["Int8"] = "sbyte",
        ["UInt8"] = "byte",
        ["Int16"] = "short",
        ["UInt16"] = "ushort",
        ["Int32"] = "int",
        ["UInt32"] = "uint",
        ["Int64"] = "long",
        ["UInt64"] = "ulong",
        ["Float32"] = "float",
        ["Float64"] = "double",
        ["String"] = "string",
        ["CString"] = "string",
        ["Guid"] = "Guid",
        ["FileRef"] = "string",
        ["ResourceRef"] = "ResourceRef",
        ["Sha1"] = "Sha1",
        ["SHA1"] = "Sha1",
    };

    /// <summary>
    /// Types that fields use but that are no primitive, class or enum: runtime types such as delegates.
    /// </summary>
    private static readonly SortedSet<string> s_UndeclaredTypes = new(StringComparer.Ordinal);

    private enum ConflictResolution
    {
        Union,
        UseType,
        Omit,
        Stop,
    }

    /// <summary>
    /// Asks the user how to resolve a field whose type differs between games: a union of the games' types
    /// (the default, taken on an empty answer), one of the games' types, leave the property out, stop
    /// generating, or a type they enter. Asks again until the answer is valid.
    /// </summary>
    private static (ConflictResolution Resolution, string? Type) AskTypeConflict(string p_Field,
        IReadOnlyList<(string Description, string PropertyType)> p_Choices)
    {
        const char c_UnionKey = 'A';
        const char c_FirstChoiceKey = 'B';
        var s_OmitKey = (char)(c_FirstChoiceKey + p_Choices.Count);
        var s_StopKey = (char)(s_OmitKey + 1);
        var s_EnterKey = (char)(s_OmitKey + 2);

        Console.WriteLine($"What should the type of '{p_Field}' be?");
        Console.WriteLine($"  {c_UnionKey}) Union of {string.Join(", ", UnionCases(p_Choices))} (default)");

        for (var i = 0; i < p_Choices.Count; ++i)
            Console.WriteLine($"  {(char)(c_FirstChoiceKey + i)}) {p_Choices[i].PropertyType} ({p_Choices[i].Description})");

        Console.WriteLine($"  {s_OmitKey}) Omit the property");
        Console.WriteLine($"  {s_StopKey}) Stop, writing nothing");
        Console.WriteLine($"  {s_EnterKey}) Enter the type");

        while (true)
        {
            Console.Write($"Choice [{c_UnionKey}]: ");
            var s_Line = Console.ReadLine();

            if (s_Line is null)
            {
                Console.WriteLine("No more input; stopping.");
                return (ConflictResolution.Stop, null);
            }

            s_Line = s_Line.Trim();

            if (s_Line.Length == 0)
                return (ConflictResolution.Union, null);

            if (s_Line.Length != 1)
            {
                Console.WriteLine($"Enter a letter from A to {s_EnterKey}.");
                continue;
            }

            var s_Key = char.ToUpperInvariant(s_Line[0]);

            if (s_Key == c_UnionKey)
                return (ConflictResolution.Union, null);

            if (s_Key >= c_FirstChoiceKey && s_Key < s_OmitKey)
                return (ConflictResolution.UseType, p_Choices[s_Key - c_FirstChoiceKey].PropertyType);

            if (s_Key == s_OmitKey)
                return (ConflictResolution.Omit, null);

            if (s_Key == s_StopKey)
                return (ConflictResolution.Stop, null);

            if (s_Key == s_EnterKey)
            {
                while (true)
                {
                    Console.Write("Type: ");
                    var s_Type = Console.ReadLine();

                    if (s_Type is null)
                    {
                        Console.WriteLine("No more input; stopping.");
                        return (ConflictResolution.Stop, null);
                    }

                    if (!string.IsNullOrWhiteSpace(s_Type))
                        return (ConflictResolution.UseType, s_Type.Trim());

                    Console.WriteLine("The type cannot be empty.");
                }
            }

            Console.WriteLine($"Enter a letter from A to {s_EnterKey}.");
        }
    }

    /// <summary>
    /// The distinct C# types of a conflict's choices, in first-seen order: games whose ebx types map to the
    /// same C# type (String and CString, say) share a case, since a union cannot list a type twice.
    /// </summary>
    private static List<string> UnionCases(IReadOnlyList<(string Description, string PropertyType)> p_Choices) =>
        p_Choices.Select(p_Choice => p_Choice.PropertyType).Distinct(StringComparer.Ordinal).ToList();

    /// <summary>
    /// Text escaped for an xml doc comment.
    /// </summary>
    private static string XmlText(string p_Text) => p_Text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");

    /// <summary>
    /// Appends a C# 15 union declaration, nested in the field's interface, holding any of the types the games give the field.
    /// </summary>
    private static void AppendUnion(StringBuilder p_Builder, string p_UnionName, string p_Field, IReadOnlyList<(string Description, string PropertyType)> p_Choices)
    {
        p_Builder.AppendLine("\t\t/// <summary>");
        p_Builder.AppendLine($"\t\t/// The type of {p_Field}, which differs between games.");
        p_Builder.AppendLine("\t\t/// </summary>");
        p_Builder.AppendLine("\t\t/// <remarks>");

        foreach (var (s_Description, s_PropertyType) in p_Choices)
            p_Builder.AppendLine($"\t\t/// {XmlText(s_PropertyType)}: {XmlText(s_Description)}.<br/>");

        p_Builder.AppendLine("\t\t/// </remarks>");
        p_Builder.AppendLine($"\t\tpublic union {p_UnionName}({string.Join(", ", UnionCases(p_Choices))});");
    }

    /// <summary>
    /// The C# type of a field's property: a primitive, an enum, or the interface of a class; arrays become IList.
    /// </summary>
    private static string PropertyType(string p_ClassName, string p_FieldName, string p_Type, bool p_Array,
        IReadOnlyDictionary<string, MergedClass> p_Classes, IReadOnlyDictionary<string, MergedEnum> p_Enums)
    {
        string s_Type;

        if (p_Classes.TryGetValue(p_Type, out var s_Class))
        {
            // References to classes may be null; value types are always present
            var s_IsValueType = s_Class.Sources[0].Class.Flags is { Count: > 0 } s_Flags && s_Flags[0] == "ValueType";
            s_Type = InterfaceName(p_Type) + (s_IsValueType ? string.Empty : "?");
        }
        else if (p_Enums.ContainsKey(p_Type))
        {
            s_Type = Identifier(p_Type, $"enum '{p_Type}'");
        }
        else if (s_PrimitiveTypes.TryGetValue(p_Type, out var s_Primitive))
        {
            s_Type = s_Primitive;
        }
        else
        {
            Report("Type", $"'{p_ClassName}.{p_FieldName}' has type '{p_Type}', which is not a primitive, class or enum; using an empty interface.");
            s_UndeclaredTypes.Add(p_Type);
            s_Type = InterfaceName(p_Type) + "?";
        }

        return p_Array ? $"IList<{s_Type}>" : s_Type;
    }

    private static string InterfaceName(string p_ClassName) => "I" + CleanIdentifier(p_ClassName, $"class '{p_ClassName}'");

    private static readonly HashSet<string> s_ReportedIdentifiers = new(StringComparer.Ordinal);

    /// <summary>
    /// A C# identifier for an ebx name: invalid characters become '_', and a leading digit gets a '_' prefix.
    /// </summary>
    private static string CleanIdentifier(string p_Name, string p_What)
    {
        var s_Builder = new StringBuilder(p_Name.Length + 1);

        foreach (var s_Char in p_Name)
            s_Builder.Append(char.IsLetterOrDigit(s_Char) || s_Char == '_' ? s_Char : '_');

        if (s_Builder.Length == 0 || char.IsDigit(s_Builder[0]))
            s_Builder.Insert(0, '_');

        var s_Clean = s_Builder.ToString();

        if (s_Clean != p_Name && s_ReportedIdentifiers.Add(p_What))
            Report("Name", $"{p_What} is not a valid C# identifier; using '{s_Clean}'.");

        return s_Clean;
    }

    /// <summary>
    /// <see cref="CleanIdentifier"/>, with C# keywords escaped by '@'.
    /// </summary>
    private static string Identifier(string p_Name, string p_What)
    {
        var s_Clean = CleanIdentifier(p_Name, p_What);
        return s_CSharpKeywords.Contains(s_Clean) ? "@" + s_Clean : s_Clean;
    }

    private static readonly HashSet<string> s_CSharpKeywords = new(StringComparer.Ordinal)
    {
        "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked", "class", "const",
        "continue", "decimal", "default", "delegate", "do", "double", "else", "enum", "event", "explicit", "extern",
        "false", "finally", "fixed", "float", "for", "foreach", "goto", "if", "implicit", "in", "int", "interface",
        "internal", "is", "lock", "long", "namespace", "new", "null", "object", "operator", "out", "override",
        "params", "private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed", "short",
        "sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw", "true", "try", "typeof",
        "uint", "ulong", "unchecked", "unsafe", "ushort", "using", "virtual", "void", "volatile", "while",
    };

    /// <summary>
    /// The types of a single game by name, keeping the first when it declares one more than once.
    /// </summary>
    private sealed class GameTypes(Game p_Game)
    {
        public Dictionary<string, ClassType> Classes { get; } = p_Game.Classes
            .Where(p_Class => !string.IsNullOrEmpty(p_Class.Name)).DistinctBy(p_Class => p_Class.Name).ToDictionary(p_Class => p_Class.Name, StringComparer.Ordinal);

        public Dictionary<string, EnumType> Enums { get; } = p_Game.Enums
            .Where(p_Enum => !string.IsNullOrEmpty(p_Enum.Name)).DistinctBy(p_Enum => p_Enum.Name).ToDictionary(p_Enum => p_Enum.Name, StringComparer.Ordinal);
    }

    /// <summary>
    /// A field merged across games: one source per game that declares it.
    /// </summary>
    private sealed class MergedField
    {
        public required string Name { get; init; }
        public List<(string Game, FieldType Field)> Sources { get; } = [];
    }

    /// <summary>
    /// A class merged across games: the union of every game's fields, in first-seen order.
    /// </summary>
    private sealed class MergedClass
    {
        public required string Name { get; init; }
        public List<(string Game, ClassType Class)> Sources { get; } = [];
        public List<MergedField> Fields { get; } = [];
        public Dictionary<string, MergedField> FieldsByName { get; } = new(StringComparer.Ordinal);

        /// <summary>
        /// Every base any game gives this class, as long as some game declares it.
        /// </summary>
        public List<string> Bases { get; } = [];
    }

    /// <summary>
    /// An enum merged across games.
    /// </summary>
    private sealed class MergedEnum
    {
        public required string Name { get; init; }
        public List<(string Game, EnumType Enum)> Sources { get; } = [];
    }
}