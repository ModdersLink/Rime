using System.Text;
using RimeLib.Serialization.Generation;
using TypeGenerator.Options;

namespace TypeGenerator;

/// <summary>
/// Merges every game json in a directory and writes an interface per class and a general enum per enum that enough
/// games have. Can also write the games' own classes, which implement the interfaces.
/// </summary>
internal static class InterfaceGenerator
{
    public const string c_TypesNamespace = "Rime.Serialization.Types";

    /// <returns>false when the user chose to stop, in which case nothing is written</returns>
    public static async Task<bool> Run(CreateInterfacesOptions p_Options)
    {
        Report.Quiet = p_Options.Quiet;

        if (!Directory.Exists(p_Options.InputDirectory))
        {
            Console.WriteLine($"Input directory '{p_Options.InputDirectory}' does not exist.");
            return false;
        }

        // "game", "game:classes" or "game:later"
        var s_GameOptions = p_Options.Games.Select(p_Game => p_Game.Split(':', 2)).ToList();
        var s_Later = s_GameOptions.Where(p_Parts => p_Parts.ElementAtOrDefault(1) == "later").Select(p_Parts => p_Parts[0]).ToHashSet();
        var s_ClassesOnly = s_GameOptions.Where(p_Parts => p_Parts.ElementAtOrDefault(1) == "classes").Select(p_Parts => p_Parts[0]).Concat(s_Later).ToHashSet();
        var s_ClassGames = s_GameOptions.Select(p_Parts => p_Parts[0]).ToList();

        if (s_GameOptions.FirstOrDefault(p_Parts => p_Parts.Length > 1 && p_Parts[1] is not ("classes" or "later")) is { } s_Wrong)
        {
            Console.WriteLine($"'{s_Wrong[1]}' of game '{s_Wrong[0]}' is neither 'classes' nor 'later'.");
            return false;
        }

        var s_Games = await GameModel.LoadAll(p_Options.InputDirectory, p_Options.Quiet, s_Later);

        if (s_Games.Count == 0)
        {
            Console.WriteLine($"No game jsons could be loaded from '{p_Options.InputDirectory}'.");
            return false;
        }

        if (s_ClassGames.Count > 0 && !p_Options.CreateProjects)
        {
            Console.WriteLine("--games needs --createProjects.");
            return false;
        }

        if (s_ClassGames.FirstOrDefault(p_Name => s_Games.All(p_Game => p_Game.Name != p_Name)) is { } s_Unknown)
        {
            Console.WriteLine($"There is no json for game '{s_Unknown}'. Loaded games: {Naming.JoinGames(s_Games.Select(p_Game => p_Game.Name))}.");
            return false;
        }

        if (s_ClassGames.Count > 0)
            s_Games = s_Games.Where(p_Game => s_ClassGames.Contains(p_Game.Name)).ToList();

        var s_Model = new SharedModel(s_Games, p_Options.MinGames);

        // Files are only written once every conflict is resolved, so stopping leaves no partial output
        foreach (var s_Class in s_Model.Classes)
        {
            foreach (var s_Field in s_Class.Fields)
            {
                if (!ResolveProperty(s_Model, s_Class, s_Field, p_Options.Unions))
                    return false;
            }
        }

        var s_Types = new GeneratedFiles();
        var s_EngineTypes = s_Games.Where(p_Game => s_ClassGames.Contains(p_Game.Name)).Select(p_Game => p_Game.Engine).Distinct().ToDictionary(p_Engine => p_Engine, _ => new GeneratedFiles());

        foreach (var s_Class in s_Model.Classes)
            s_Types.Add(s_Class.Name, s_Class.InterfaceName, WriteInterface(s_Model, s_Class));

        foreach (var s_Enum in s_Model.Enums)
        {
            s_Types.Add(s_Enum.Name, Naming.Clean(s_Enum.Name), WriteEnum(s_Enum.Name, s_Enum.Sources, null));

            if (HasSameValues(SharedModel.Deciding(s_Enum.Sources, p_Source => p_Source.Game)))
                continue;

            // Resources store an engine's values, so where games differ the enum also comes per engine
            foreach (var s_Engine in s_Enum.Sources.Where(p_Source => s_ClassGames.Contains(p_Source.Game.Name) && !s_ClassesOnly.Contains(p_Source.Game.Name)).GroupBy(p_Source => p_Source.Game.Engine))
                s_EngineTypes[s_Engine.Key].Add(s_Enum.Name, Naming.Clean(s_Enum.Name), WriteEnum(s_Enum.Name, s_Engine.ToList(), s_Engine.Key.ToString()));
        }

        if (p_Options.CreateProjects)
        {
            s_Types.Add("the list of games", "GameInfos", WriteGames(s_ClassGames.Select(p_Name => s_Games.First(p_Game => p_Game.Name == p_Name).Game)));
            await ProjectWriter.Write(p_Options.OutputDirectory, "RimeLib.Serialization.Types", s_Types);

            foreach (var (s_Engine, s_Files) in s_EngineTypes)
                await ProjectWriter.Write(p_Options.OutputDirectory, $"RimeLib.Serialization.{s_Engine}", s_Files);

            foreach (var s_Name in s_ClassGames)
            {
                var s_Game = s_Games.First(p_Game => p_Game.Name == s_Name);
                var s_Files = new GameClassGenerator(s_Game, s_Model).Generate();
                await ProjectWriter.Write(p_Options.OutputDirectory, $"RimeLib.Serialization.{s_Game.Engine}/Games/{Naming.Clean(s_Name)}", s_Files);
                Console.WriteLine($"Wrote {s_Game.Classes.Count + s_Game.Enums.Count} types of {s_Name}.");
            }
        }
        else
        {
            await s_Types.Write(p_Options.OutputDirectory);
        }

        Console.WriteLine($"Wrote {s_Model.Classes.Count} interfaces and {s_Model.Enums.Count} enums from {s_Games.Count} games to '{p_Options.OutputDirectory}'.");
        Report.PrintSummary();
        return true;
    }

    /// <summary>Writes what the jsons say about the games themselves, which finds a game without loading its types.</summary>
    private static string WriteGames(IEnumerable<Game> p_Games)
    {
        var s_Builder = new StringBuilder();

        foreach (var s_Game in p_Games)
        {
            var s_Values = new List<string>
            {
                GameClassGenerator.Literal(s_Game.Name),
                GameClassGenerator.Literal(s_Game.Title ?? s_Game.Name),
                $"global::RimeLib.Frostbite.EngineType.{s_Game.EngineType}",
            };
            s_Values.AddRange((s_Game.Executables ?? []).Select(GameClassGenerator.Literal));

            if (!string.IsNullOrEmpty(s_Game.GameVersion))
                s_Values.Add($"Version = {GameClassGenerator.Literal(s_Game.GameVersion)}");

            if (!string.IsNullOrEmpty(s_Game.BuildDate))
                s_Values.Add($"BuildDate = {GameClassGenerator.Literal(s_Game.BuildDate)}");

            s_Builder.AppendLine($"[assembly: global::RimeLib.Frostbite.GameInfo({string.Join(", ", s_Values)})]");
        }

        return s_Builder.ToString();
    }

    /// <summary>
    /// Decides the type of a field's property. Type differences between games are the user's choice, unless unions were asked for.
    /// </summary>
    private static bool ResolveProperty(SharedModel p_Model, MergedClass p_Class, MergedField p_Field, bool p_Unions)
    {
        var s_FullName = $"{p_Class.Name}.{p_Field.Name}";
        var s_Sources = p_Field.Sources.Select(p_Source => (p_Source.Game, p_Source.Field, Shared: p_Model.Resolve(p_Source.Game, p_Source.Field))).ToList();
        var s_Unshared = s_Sources.Where(p_Source => p_Source.Shared == null).ToList();

        if (s_Unshared.Count > 0)
        {
            Report.Add("Unshared", $"'{s_FullName}' has a type without a shared one in " +
                                   string.Join(", ", s_Unshared.Select(p_Source => $"{p_Source.Game.Name} ('{p_Source.Field.Type}')")) + "; use the game's own class there.");
        }

        var s_Shared = s_Sources.Where(p_Source => p_Source.Shared != null).ToList();
        var s_Types = SharedModel.Deciding(s_Shared, p_Source => p_Source.Game).GroupBy(p_Source => p_Source.Shared!.Type, StringComparer.Ordinal).ToList();

        if (s_Types.Count == 0)
            return true;

        if (!DecideProperty(p_Model, p_Class, p_Field, s_FullName, s_Types, p_Unions))
            return false;

        foreach (var s_Source in s_Shared.Where(p_Source => p_Source.Game.IsLater && p_Field.Property != null && !p_Model.Fits(p_Field.Property, p_Source.Shared!)))
        {
            p_Field.Sources.Remove((s_Source.Game, s_Source.Field));
            Report.Add("Later", $"'{s_FullName}' is {s_Source.Shared!.Type} in {s_Source.Game.Name}, which the interface's {p_Field.Property!.Type} doesn't hold; use the game's own class there.");
        }

        return true;
    }

    private static bool DecideProperty(SharedModel p_Model, MergedClass p_Class, MergedField p_Field, string p_FullName,
        List<IGrouping<string, (GameModel Game, FieldType Field, SharedType? Shared)>> p_Types, bool p_Unions)
    {
        var s_Types = p_Types;
        var s_FullName = p_FullName;

        var s_Name = Naming.Property(p_Field.Name, p_Class.InterfaceName);

        if (s_Types.Count == 1)
        {
            p_Field.Property = new SharedProperty(s_Name, s_Types[0].Key, null);
            return true;
        }

        if (p_Model.Common(s_Types.Select(p_Group => p_Group.First().Shared!).ToList()) is { } s_Common)
        {
            p_Field.Property = new SharedProperty(s_Name, s_Common.Type, null) { Common = s_Common };
            return true;
        }

        var s_Choices = s_Types.Select(p_Group => (Type: p_Group.Key, Games: Naming.JoinGames(p_Group.Select(p_Source => p_Source.Game.Name)))).ToList();
        Report.Add("Type", $"'{s_FullName}' has different types: {string.Join(", ", s_Choices.Select(p_Choice => $"{p_Choice.Type} in {p_Choice.Games}"))}.");

        var (s_Resolution, s_Type) = p_Unions ? (ConflictResolution.Union, null) : AskTypeConflict(s_FullName, s_Choices);

        switch (s_Resolution)
        {
            case ConflictResolution.Stop:
                return false;
            case ConflictResolution.Union:
                p_Field.Property = new SharedProperty(s_Name, Naming.Clean(p_Field.Name) + "Union", s_Choices.Select(p_Choice => p_Choice.Type).ToList());
                break;
            case ConflictResolution.UseType:
                p_Field.Property = new SharedProperty(s_Name, s_Type!, null);
                break;
        }

        return true;
    }

    private static string WriteInterface(SharedModel p_Model, MergedClass p_Class)
    {
        var s_ClassGames = p_Class.Sources.Select(p_Source => p_Source.Game.Name).ToList();

        // Names of every inherited property, to spot properties that hide one
        var s_Inherited = p_Model.Closure(p_Class).Where(p_Base => p_Base != p_Class)
            .SelectMany(p_Base => p_Base.Fields)
            .Where(p_Field => p_Field.Property != null)
            .SelectMany(p_Field => p_Field.Property!.UnionCases == null ? new[] { p_Field.Property.Name } : [p_Field.Property.Name, p_Field.Property.Type])
            .ToHashSet(StringComparer.Ordinal);

        var s_Builder = new StringBuilder();
        GeneratedFiles.AppendHeader(s_Builder, c_TypesNamespace);
        s_Builder.AppendLine("/// <summary>");
        s_Builder.AppendLine($"/// {Naming.Xml(p_Class.Name)}, declared in {Naming.JoinGames(s_ClassGames)}.");
        s_Builder.AppendLine("/// </summary>");
        s_Builder.AppendLine($"[{GamesAttribute(s_ClassGames)}]");
        s_Builder.Append($"public interface {p_Class.InterfaceName}");

        if (p_Class.Bases.Count > 0)
            s_Builder.Append(" :\n\t" + string.Join(",\n\t", p_Class.Bases.Select(p_Base => p_Base.InterfaceName)));

        s_Builder.AppendLine();
        s_Builder.AppendLine("{");

        var s_First = true;

        foreach (var s_Field in p_Class.Fields)
        {
            if (s_Field.Property is not { } s_Property)
                continue;

            if (!s_First)
                s_Builder.AppendLine();

            s_First = false;

            var s_New = s_Inherited.Contains(s_Property.Name) ? "new " : string.Empty;
            var s_FieldGames = s_Field.Sources.Select(p_Source => p_Source.Game.Name).ToList();
            var s_MissingGames = s_ClassGames.Except(s_FieldGames).ToList();

            if (s_New.Length > 0)
                Report.Add("Hides", $"'{p_Class.Name}.{s_Field.Name}' is also declared by a base of '{p_Class.Name}'; the property is marked 'new'.");

            if (s_MissingGames.Count > 0)
                Report.Add("Missing", $"'{p_Class.Name}.{s_Field.Name}' is in {Naming.JoinGames(s_FieldGames)} but not in {Naming.JoinGames(s_MissingGames)}.");

            if (s_Property.UnionCases != null)
            {
                s_Builder.AppendLine("\t/// <summary>");
                s_Builder.AppendLine($"\t/// The type of {s_Property.Name}, which differs between games.");
                s_Builder.AppendLine("\t/// </summary>");
                s_Builder.AppendLine($"\tpublic {(s_Inherited.Contains(s_Property.Type) ? "new " : string.Empty)}union {s_Property.Type}({string.Join(", ", s_Property.UnionCases)});");
                s_Builder.AppendLine();
            }

            var s_Types = s_Field.Sources
                .GroupBy(p_Source => p_Source.Field.Type + (p_Source.Field.Array ? "[]" : string.Empty), StringComparer.Ordinal)
                .Select(p_Group => $"{p_Group.Key} in {Naming.JoinGames(p_Group.Select(p_Source => p_Source.Game.Name))}");

            s_Builder.AppendLine($"\t/// <remarks>{Naming.Xml(s_Field.Name)}: {Naming.Xml(string.Join("; ", s_Types))}.</remarks>");

            if (s_MissingGames.Count > 0)
                s_Builder.AppendLine($"\t[{GamesAttribute(s_FieldGames)}]");

            s_Builder.AppendLine($"\t{s_New}{s_Property.Type} {s_Property.Name}");
            s_Builder.AppendLine("\t{");
            s_Builder.AppendLine("\t\tget => throw new System.NotImplementedException();");
            s_Builder.AppendLine("\t\tset => throw new System.NotImplementedException();");
            s_Builder.AppendLine("\t}");
        }

        s_Builder.AppendLine("}");
        return s_Builder.ToString();
    }

    /// <summary>Whether no game has another value for a name than the others, or another name for a value.</summary>
    private static bool HasSameValues(IReadOnlyList<(GameModel Game, EnumType Enum)> p_Sources) => Disputed(p_Sources).Count == 0;

    /// <summary>The names, in lower case, that games have other values for, or whose value has another name in some game.</summary>
    private static HashSet<string> Disputed(IReadOnlyList<(GameModel Game, EnumType Enum)> p_Sources)
    {
        var s_Members = p_Sources.SelectMany(p_Source => p_Source.Enum.Values.Where(p_Value => !Naming.IsPlaceholder(p_Value.Name) && !IsCount(p_Value.Name))
            .Select(p_Value => (p_Source.Game, Name: p_Value.Name.ToLowerInvariant(), p_Value.Value))).ToList();

        var s_ByName = s_Members.GroupBy(p_Member => p_Member.Name).Where(p_Group => p_Group.Select(p_Member => p_Member.Value).Distinct().Count() > 1);
        var s_ByValue = s_Members.GroupBy(p_Member => p_Member.Value).Where(p_Group =>
            p_Group.GroupBy(p_Member => p_Member.Game).Select(p_Names => string.Join(',', p_Names.Select(p_Member => p_Member.Name).Order())).Distinct().Count() > 1);
        return s_ByName.Concat<IEnumerable<(GameModel, string Name, long)>>(s_ByValue).SelectMany(p_Group => p_Group.Select(p_Member => p_Member.Name)).ToHashSet();
    }

    /// <summary>A count is one more than the last value, so games with more values have another one.</summary>
    private static bool IsCount(string p_Name) => p_Name.EndsWith("Count", StringComparison.Ordinal);

    /// <summary>
    /// Writes a general enum with every member name from every game. Games disagree on values, so the general enum's values
    /// are its own; each game's enum is mapped to it by member name.
    /// </summary>
    private static string WriteEnum(string p_Name, IReadOnlyList<(GameModel Game, EnumType Enum)> p_Sources, string? p_Engine)
    {
        var s_EnumGames = p_Sources.Select(p_Source => p_Source.Game.Name).ToList();

        // Member name -> each game's value for it, in first-seen order
        var s_Members = new List<(string Name, List<(string Game, long Value)> Values)>();
        var s_MembersByName = new Dictionary<string, List<(string Game, long Value)>>(StringComparer.OrdinalIgnoreCase);

        foreach (var (s_Game, s_GameEnum) in p_Sources)
        {
            foreach (var s_Value in s_GameEnum.Values.Where(p_Value => !Naming.IsPlaceholder(p_Value.Name)))
            {
                if (!s_MembersByName.TryGetValue(s_Value.Name, out var s_Values))
                {
                    s_MembersByName[s_Value.Name] = s_Values = [];
                    s_Members.Add((s_Value.Name, s_Values));
                }

                s_Values.Add((s_Game.Name, s_Value.Value));
            }
        }

        foreach (var (s_Name, s_Values) in s_Members)
        {
            if (s_Values.Select(p_Value => p_Value.Value).Distinct().Count() > 1)
                Report.Add("EnumValue", $"'{p_Name}.{s_Name}' is {string.Join(", ", s_Values.Select(p_Value => $"{p_Value.Value} in {p_Value.Game}"))}.");

            if (s_Values.Count < s_EnumGames.Count)
                Report.Add("EnumMissing", $"'{p_Name}.{s_Name}' is not in {Naming.JoinGames(s_EnumGames.Except(s_Values.Select(p_Value => p_Value.Game)))}.");
        }

        var s_Deciding = SharedModel.Deciding(p_Sources, p_Source => p_Source.Game);
        var s_Disputed = Disputed(s_Deciding);
        var s_SameValues = p_Engine != null || s_Disputed.Count == 0;

        if (p_Engine != null)
            s_Members.RemoveAll(p_Member => s_Disputed.Contains(p_Member.Name.ToLowerInvariant()));

        // Of a later game only the names the others don't have count, with a number that is still free
        var s_DecidingGames = s_Deciding.Select(p_Source => p_Source.Game.Name).ToHashSet();
        var s_Numbers = new Dictionary<string, long>();
        var s_Used = new HashSet<long>();

        foreach (var (s_Name, s_Values) in s_Members.Where(p_Member => p_Member.Values.Any(p_Value => s_DecidingGames.Contains(p_Value.Game))))
            s_Used.Add(s_Numbers[s_Name] = s_Values.Where(p_Value => s_DecidingGames.Contains(p_Value.Game)).Max(p_Value => p_Value.Value));

        if (s_SameValues)
        {
            foreach (var (s_Name, s_Values) in s_Members.Where(p_Member => !s_Numbers.ContainsKey(p_Member.Name)))
            {
                if (s_Used.Add(s_Values[0].Value))
                    s_Numbers[s_Name] = s_Values[0].Value;
            }

            s_Members.RemoveAll(p_Member => !s_Numbers.ContainsKey(p_Member.Name));
        }

        var s_Builder = new StringBuilder();
        GeneratedFiles.AppendHeader(s_Builder, p_Engine == null ? c_TypesNamespace : $"Rime.Serialization.{p_Engine}");
        s_Builder.AppendLine("/// <summary>");
        s_Builder.AppendLine($"/// {Naming.Xml(p_Name)}, declared in {Naming.JoinGames(s_EnumGames)}.");
        s_Builder.AppendLine($"/// {(s_SameValues ? p_Engine == null ? "The values are the same in every game that has them." : $"The values {p_Engine} has.{(s_Disputed.Count > 0 ? " Left out are names its games have different values for." : "")}" : "General enum: its values are not any game's values, each game's enum maps to it by member name.")}");
        s_Builder.AppendLine("/// </summary>");
        s_Builder.AppendLine($"[{GamesAttribute(s_EnumGames)}]");
        s_Builder.AppendLine($"public enum {Naming.Identifier(p_Name)}{(s_SameValues ? $" : {GameClassGenerator.EnumBase(s_Numbers.Values)}" : "")}");
        s_Builder.AppendLine("{");

        foreach (var (s_Name, s_Values) in s_Members)
        {
            s_Builder.AppendLine($"\t/// <remarks>{string.Join(", ", s_Values.Select(p_Value => $"{p_Value.Game}: {p_Value.Value}"))}.</remarks>");
            s_Builder.AppendLine($"\t{Naming.Identifier(s_Name)}{(s_SameValues ? $" = {s_Numbers[s_Name]}" : "")},");
        }

        s_Builder.AppendLine("}");
        return s_Builder.ToString();
    }

    private static string GamesAttribute(IEnumerable<string> p_Games) => $"Attr::Games({string.Join(", ", p_Games.Select(p_Game => $"\"{p_Game}\""))})";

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
    private static (ConflictResolution Resolution, string? Type) AskTypeConflict(string p_Field, IReadOnlyList<(string Type, string Games)> p_Choices)
    {
        const char c_UnionKey = 'A';
        const char c_FirstChoiceKey = 'B';
        var s_OmitKey = (char)(c_FirstChoiceKey + p_Choices.Count);
        var s_StopKey = (char)(s_OmitKey + 1);
        var s_EnterKey = (char)(s_OmitKey + 2);

        Console.WriteLine($"What should the type of '{p_Field}' be?");
        Console.WriteLine($"  {c_UnionKey}) Union of {string.Join(", ", p_Choices.Select(p_Choice => p_Choice.Type))} (default)");

        for (var i = 0; i < p_Choices.Count; ++i)
            Console.WriteLine($"  {(char)(c_FirstChoiceKey + i)}) {p_Choices[i].Type} (from {p_Choices[i].Games})");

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

            var s_Key = s_Line.Length == 1 ? char.ToUpperInvariant(s_Line[0]) : '\0';

            if (s_Key == c_UnionKey)
                return (ConflictResolution.Union, null);

            if (s_Key >= c_FirstChoiceKey && s_Key < s_OmitKey)
                return (ConflictResolution.UseType, p_Choices[s_Key - c_FirstChoiceKey].Type);

            if (s_Key == s_OmitKey)
                return (ConflictResolution.Omit, null);

            if (s_Key == s_StopKey)
                return (ConflictResolution.Stop, null);

            if (s_Key == s_EnterKey)
            {
                Console.Write("Type: ");
                var s_Type = Console.ReadLine()?.Trim();

                if (!string.IsNullOrEmpty(s_Type))
                    return (ConflictResolution.UseType, s_Type);

                Console.WriteLine("The type cannot be empty.");
                continue;
            }

            Console.WriteLine($"Enter a letter from A to {s_EnterKey}.");
        }
    }
}
