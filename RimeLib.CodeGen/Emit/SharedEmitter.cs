using System.Text;
using RimeLib.CodeGen.Schema;
using RimeLib.CodeGen.Shared;

namespace RimeLib.CodeGen.Emit;

/// <summary>
/// The generated C# around the per-game classes: the shared interfaces and enums
/// (<c>RimeLib.Serialization.Types/Generated</c>), and per game its enum mappings and type factory.
/// </summary>
public static class SharedEmitter
{
    public const string TypesNamespace = "RimeLib.Serialization.Types";

    private const string c_Header =
        "///////////////////////////////////////////////////////////////\n" +
        "//                                                           //\n" +
        "// This is an automatically generated file.                  //\n" +
        "// Do *NOT* modify unless you really know what you're doing. //\n" +
        "//                                                           //\n" +
        "///////////////////////////////////////////////////////////////\n" +
        "\n";

    /// <summary>The Types project's generated files: <c>Interfaces/IX.cs</c> and <c>Enums/X.cs</c>, relative to its Generated folder.</summary>
    /// <exception cref="InvalidDataException">An interface and an enum would have the same name.</exception>
    public static IEnumerable<(string Path, string Text)> EmitShared(SharedModel p_Model)
    {
        var s_Enums = p_Model.Enums.Keys.Select(SharedModel.EnumName).ToHashSet(StringComparer.Ordinal);
        var s_Clash = p_Model.Interfaces.Keys.Select(SharedModel.InterfaceName).FirstOrDefault(s_Enums.Contains);
        if (s_Clash != null)
            throw new InvalidDataException($"{s_Clash} is both an interface and an enum.");

        foreach (var s_Interface in p_Model.Interfaces.Values)
            yield return ($"Interfaces/{SharedModel.InterfaceName(s_Interface.Name)}.cs", Interface(p_Model, s_Interface));

        foreach (var s_Enum in p_Model.Enums.Values)
            yield return ($"Enums/{SharedModel.EnumName(s_Enum.Name)}.cs", Enum(s_Enum));
    }

    private static string Games(IEnumerable<string> p_Games) => string.Join(", ", p_Games);

    private static string Interface(SharedModel p_Model, SharedInterface p_Interface)
    {
        var s_Text = new StringBuilder(c_Header);
        s_Text.Append("using System.Collections.Generic;\nusing RimeLib.Frostbite.Core;\nusing RimeLib.Serialization;\n\n");
        s_Text.Append($"namespace {TypesNamespace};\n\n");

        // A root data container (DataContainer) extends IDataContainerBase, which DataContainerBase implements:
        // an object's id and partition, which no game declares as a field.
        var s_Root = p_Model.IsClass(p_Interface.Name) ? "IDataContainerBase" : "IEbxSerializable";
        var s_Bases = p_Interface.Bases.Count == 0 ? s_Root : string.Join(", ", p_Interface.Bases.Select(SharedModel.InterfaceName));
        s_Text.Append($"/// <summary>{p_Interface.Name}, in {Games(p_Interface.Games)}.</summary>\n");
        s_Text.Append($"public interface {SharedModel.InterfaceName(p_Interface.Name)} : {s_Bases}\n{{\n");

        foreach (var s_Member in p_Interface.Members.OrderBy(p_M => p_M.Name, StringComparer.Ordinal))
        {
            if (s_Member.Games.Count < p_Model.Games.Count)
                s_Text.Append($"\t/// <summary>In {Games(s_Member.Games)}.</summary>\n");
            if (s_Member.Hides)
                s_Text.Append("\t/// <summary>Inherited from two bases; this one name reaches both.</summary>\n");
            s_Text.Append($"\t{(s_Member.Hides ? "new " : "")}{SharedTypes.MemberType(s_Member.Shape, "")} {s_Member.Name} {{ get; set; }}\n");
        }

        return s_Text.Append("}\n").ToString();
    }

    private static string Enum(SharedEnum p_Enum)
    {
        var s_Text = new StringBuilder(c_Header);
        s_Text.Append($"namespace {TypesNamespace};\n\n");
        s_Text.Append($"/// <summary>{p_Enum.Name}, in {Games(p_Enum.Games)}: every game's members, numbered by Rime, never written to a file.</summary>\n");
        s_Text.Append($"public enum {SharedModel.EnumName(p_Enum.Name)}\n{{\n");
        foreach (var s_Member in p_Enum.Members)
            s_Text.Append($"\t{s_Member},\n");
        return s_Text.Append("}\n").ToString();
    }

    /// <summary>A game project's generated files besides its classes: <c>&lt;Game&gt;Enums.cs</c> and <c>&lt;Game&gt;TypeFactory.cs</c>.</summary>
    public static IEnumerable<(string Path, string Text)> EmitGame(GameSchema p_Schema, GameView p_View, TypeEmitter p_Emitter)
    {
        var s_Namespace = $"RimeLib.Serialization.{p_Schema.Game}";
        yield return ($"{p_Schema.Game}Enums.cs", Enums(p_Schema, p_View, p_Emitter, s_Namespace));
        yield return ($"{p_Schema.Game}TypeFactory.cs", Factory(p_Schema, p_Emitter, s_Namespace));
    }

    /// <summary>
    /// Between each of the game's enums and the shared one, by member name. A value the game's enum doesn't
    /// name (only possible in arrays) can't be mapped; a shared member the game doesn't have throws.
    /// </summary>
    private static string Enums(GameSchema p_Schema, GameView p_View, TypeEmitter p_Emitter, string p_Namespace)
    {
        var s_Text = new StringBuilder(c_Header);
        s_Text.Append($"using Types = {TypesNamespace};\n\nnamespace {p_Namespace};\n\n");
        s_Text.Append($"/// <summary>{p_Schema.Game}'s enums to the shared ones and back, by member name.</summary>\n");
        s_Text.Append($"internal static class {p_Schema.Game}Enums\n{{\n");

        foreach (var s_Enum in p_Schema.Types.Where(p_T => p_T.Kind == TypeKind.Enum))
        {
            var s_Game = p_Emitter.QualifiedClass(s_Enum.Name);
            var s_Shared = "Types." + SharedModel.EnumName(s_Enum.Name);
            var s_Members = s_Enum.Members ?? [];

            s_Text.Append($"\tpublic static {s_Shared} ToShared({s_Game} p_Value) => p_Value switch\n\t{{\n");
            // Members that share a value map as the first of them.
            foreach (var s_Member in s_Members.DistinctBy(p_M => p_M.Value))
                s_Text.Append($"\t\t{s_Game}.{s_Member.Name} => {s_Shared}.{p_View.Model.SharedEnumMember(p_Schema.Game, s_Enum.Name, s_Member.Name)},\n");
            s_Text.Append("\t\t_ => throw new ArgumentOutOfRangeException(nameof(p_Value), p_Value, null),\n\t};\n\n");

            s_Text.Append($"\tpublic static {s_Game} FromShared({s_Shared} p_Value) => p_Value switch\n\t{{\n");
            foreach (var s_Member in s_Members.DistinctBy(p_M => p_View.Model.SharedEnumMember(p_Schema.Game, s_Enum.Name, p_M.Name)))
                s_Text.Append($"\t\t{s_Shared}.{p_View.Model.SharedEnumMember(p_Schema.Game, s_Enum.Name, s_Member.Name)} => {s_Game}.{s_Member.Name},\n");
            s_Text.Append($"\t\t_ => throw new Types.EnumMemberNotInGameException(\"{p_Schema.Game}\", p_Value),\n\t}};\n\n");
        }

        return s_Text.Append("}\n").ToString();
    }

    private static string Factory(GameSchema p_Schema, TypeEmitter p_Emitter, string p_Namespace)
    {
        var s_Name = $"{p_Schema.Game}TypeFactory";
        var s_Types = p_Schema.Types.Where(p_T => p_T.Kind != TypeKind.Enum && !SharedModel.MathTypes.Contains(p_T.Name)).ToList();

        var s_Text = new StringBuilder(c_Header);
        s_Text.Append($"using System.Collections.Frozen;\nusing Types = {TypesNamespace};\n\n");
        s_Text.Append($"[assembly: Types.GameTypes(\"{p_Schema.Game}\", RimeLib.Frostbite.EngineType.{p_Schema.Engine}, typeof({p_Namespace}.{s_Name}))]\n\n");
        s_Text.Append($"namespace {p_Namespace};\n\n");
        s_Text.Append($"/// <summary>Creates {p_Schema.Game}'s objects by interface.</summary>\n");
        s_Text.Append($"public sealed class {s_Name} : Types.ITypeFactory\n{{\n");

        s_Text.Append("\tprivate static readonly FrozenDictionary<Type, Type> s_Classes = new Dictionary<Type, Type>\n\t{\n");
        foreach (var s_Type in s_Types)
            s_Text.Append($"\t\t[typeof(Types.{SharedModel.InterfaceName(s_Type.Name)})] = typeof({p_Emitter.QualifiedClass(s_Type.Name)}),\n");
        s_Text.Append("\t}.ToFrozenDictionary();\n\n");

        s_Text.Append("\tprivate static readonly FrozenDictionary<Type, Func<object>> s_Create = new Dictionary<Type, Func<object>>\n\t{\n");
        foreach (var s_Type in s_Types.Where(p_T => !p_T.Abstract))
            s_Text.Append($"\t\t[typeof(Types.{SharedModel.InterfaceName(s_Type.Name)})] = () => new {p_Emitter.QualifiedClass(s_Type.Name)}(),\n");
        s_Text.Append("\t}.ToFrozenDictionary();\n\n");

        s_Text.Append($"\tpublic string Game => \"{p_Schema.Game}\";\n\n");
        s_Text.Append("\tpublic T Create<T>() where T : class => TryCreate<T>() ?? throw new Types.TypeNotInGameException(Game, typeof(T));\n\n");
        s_Text.Append("\tpublic T? TryCreate<T>() where T : class => TryCreate(typeof(T)) as T;\n\n");
        s_Text.Append("\tpublic object? TryCreate(Type p_Interface) => s_Create.TryGetValue(p_Interface, out var s_Factory) ? s_Factory() : null;\n\n");
        s_Text.Append("\tpublic Type? ClassOf(Type p_Interface) => s_Classes.GetValueOrDefault(p_Interface);\n");
        return s_Text.Append("}\n").ToString();
    }
}
