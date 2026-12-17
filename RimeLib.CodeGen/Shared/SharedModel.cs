using RimeLib.CodeGen.Extraction;
using RimeLib.CodeGen.Schema;

namespace RimeLib.CodeGen.Shared;

public enum ShapeKind
{
    Primitive,

    /// <summary>An enum array whose enum nothing names (<see cref="EbxSchemaExtractor.UnnamedType"/>): ints.</summary>
    UnnamedEnum,

    Reference,
    Struct,
    Enum,
}

/// <summary>What a field holds, independent of game: <see cref="Type"/> is the primitive, struct, enum or referenced class.</summary>
public sealed record Shape(ShapeKind Kind, string Type, bool Array)
{
    public override string ToString() => (Kind == ShapeKind.Reference ? "ref " : "") + Type + (Array ? "[]" : "");
}

/// <summary>A field of a shared interface.</summary>
public sealed class SharedMember
{
    public required string Owner { get; init; }
    public required string Name { get; init; }
    public required Shape Shape { get; init; }

    /// <summary>The games that declare it on <see cref="Owner"/>.</summary>
    public required List<string> Games { get; init; }

    /// <summary>A re-declaration (<c>new</c>) of a member the interface inherits from two bases.</summary>
    public bool Hides { get; init; }

    public override string ToString() => $"{Owner}.{Name}";
}

/// <summary>The interface of one type name, over every game that has the type.</summary>
public sealed class SharedInterface
{
    public required string Name { get; init; }

    /// <summary>Every base the type has in some game, in game order; none for a root type.</summary>
    public required List<string> Bases { get; init; }

    public List<SharedMember> Members { get; } = [];

    public required List<string> Games { get; init; }
}

/// <summary>A shared enum: every member name any game has (aliases applied), in Rime's own order.</summary>
public sealed class SharedEnum
{
    public required string Name { get; init; }
    public List<string> Members { get; } = [];
    public required List<string> Games { get; init; }
}

/// <summary>An interface member a game class implements explicitly.</summary>
/// <param name="Property">The class property that backs it, or null when the game doesn't have the field.</param>
/// <param name="PropertyShape">The backing property's shape, when there is one.</param>
public sealed record ExplicitMember(SharedMember Member, string? Property, Shape? PropertyShape);

/// <summary>
/// The shared interfaces and enums of a set of games (PLAN_MULTIGAME.md, phase 3), and for each game how its
/// classes implement them. Built from every game's schema and <see cref="SchemaOverrides"/>.
/// <list type="bullet">
/// <item>An interface per type name, inheriting every base the type has in any game.</item>
/// <item>A field becomes a member of the highest interface whose type declares it in some game; a type
/// below doesn't repeat it. Its shape must agree across the games that declare it there; references only
/// need to be references (their class is the common base of the named ones). Disagreement leaves the field
/// out and is reported (<see cref="Conflicts"/>); a rename override gives each game's field its own member.</item>
/// <item>A class implements a member implicitly when its property matches; explicitly when it holds the
/// field differently (an enum, a renamed or <c>_</c>-suffixed property), or doesn't have it.</item>
/// </list>
/// </summary>
public sealed class SharedModel
{
    public const string DataContainer = "DataContainer";

    private readonly Dictionary<string, Dictionary<string, TypeSchema>> m_Types = new(StringComparer.Ordinal);
    private readonly Dictionary<string, HashSet<string>> m_Ancestors = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Dictionary<string, List<SharedMember>>> m_Closure = new(StringComparer.Ordinal);
    private readonly Dictionary<string, GameView> m_Views = new(StringComparer.Ordinal);

    public IReadOnlyList<string> Games { get; }

    public SortedDictionary<string, SharedInterface> Interfaces { get; } = new(StringComparer.Ordinal);

    public SortedDictionary<string, SharedEnum> Enums { get; } = new(StringComparer.Ordinal);

    /// <summary>What the interfaces leave out or can't express, by section, for <c>schemas/conflicts.md</c>.</summary>
    public SortedDictionary<string, List<string>> Conflicts { get; } = new(StringComparer.Ordinal);

    public SchemaOverrides Overrides { get; }

    private SharedModel(IReadOnlyList<GameSchema> p_Games, SchemaOverrides p_Overrides)
    {
        Games = p_Games.Select(p_G => p_G.Game).ToList();
        Overrides = p_Overrides;
        foreach (var s_Game in p_Games)
            m_Types[s_Game.Game] = s_Game.Types.ToDictionary(p_T => p_T.Name, StringComparer.Ordinal);
    }

    /// <exception cref="InvalidDataException">A stale or contradictory override, a name that's an enum in one game and not in another, or inheritance that loops.</exception>
    public static SharedModel Build(IReadOnlyList<GameSchema> p_Games, SchemaOverrides? p_Overrides = null)
    {
        if (p_Games.Select(p_G => p_G.Game).Distinct().Count() != p_Games.Count)
            throw new InvalidDataException("Two schemas name the same game.");

        var s_Model = new SharedModel(p_Games, p_Overrides ?? new SchemaOverrides());
        s_Model.CheckOverrides();
        s_Model.BuildEnums();
        s_Model.CheckMathTypes();
        s_Model.BuildInterfaces();
        s_Model.PlaceMembers();
        foreach (var s_Game in s_Model.Games)
            s_Model.m_Views[s_Game] = new GameView(s_Model, s_Game);
        return s_Model;
    }

    /// <summary>How one game's classes implement the interfaces.</summary>
    public GameView For(string p_Game) => m_Views[p_Game];

    public static string InterfaceName(string p_Type) => "I" + p_Type.Replace("::", "_");

    /// <summary>
    /// The engine's math structs, which every game lays out alike: each is one hand-written class in
    /// RimeLib.Serialization (<c>Math/</c>, namespace RimeLib.Serialization.Types) that every game's fields hold, with no interface
    /// and no class of the game's own. Generation fails if a game lays one out differently.
    /// </summary>
    public static readonly IReadOnlySet<string> MathTypes = new HashSet<string>(StringComparer.Ordinal)
    {
        "Vec2", "Vec3", "Vec4", "LinearTransform", "AxisAlignedBox", "IndexRange",
    };

    /// <summary>What a field holding the struct is typed as: the shared math class, else the interface.</summary>
    public static string StructName(string p_Type) => MathTypes.Contains(p_Type) ? p_Type : InterfaceName(p_Type);

    public static string EnumName(string p_Type) => p_Type.Replace("::", "_");

    private void Report(string p_Section, string p_Line)
    {
        if (!Conflicts.TryGetValue(p_Section, out var s_Lines))
            Conflicts[p_Section] = s_Lines = [];
        s_Lines.Add(p_Line);
    }

    internal TypeSchema? Type(string p_Game, string p_Name) => m_Types[p_Game].GetValueOrDefault(p_Name);

    internal IEnumerable<TypeSchema> TypesOf(string p_Game) => m_Types[p_Game].Values;

    /// <summary>The name a game's field has in the interfaces.</summary>
    internal string InterfaceFieldName(string p_Game, string p_Type, string p_Field) =>
        Overrides.For(p_Game).FieldRenames.GetValueOrDefault($"{p_Type}.{p_Field}") ?? p_Field;

    /// <summary>The shared member name of a game's enum member.</summary>
    public string SharedEnumMember(string p_Game, string p_Enum, string p_Member) =>
        Overrides.For(p_Game).EnumAliases.GetValueOrDefault($"{p_Enum}.{p_Member}") ?? p_Member;

    private void CheckOverrides()
    {
        var s_Errors = new List<string>();

        foreach (var (s_Game, s_Overrides) in Overrides.Games)
        {
            if (!m_Types.TryGetValue(s_Game, out var s_Types))
            {
                s_Errors.Add($"{SchemaOverrides.FileName} names game {s_Game}, which has no schema.");
                continue;
            }

            foreach (var (s_Key, s_Target) in s_Overrides.EnumAliases)
            {
                var (s_Enum, s_Member) = Split(s_Key);
                if (s_Types.GetValueOrDefault(s_Enum) is not { Kind: TypeKind.Enum } s_Type || s_Type.Members?.Any(p_M => p_M.Name == s_Member) != true)
                    s_Errors.Add($"{s_Game}: enum alias {s_Key}: {s_Game} has no such enum member.");
                else if (!m_Types.Any(p_G => p_G.Key != s_Game && p_G.Value.GetValueOrDefault(s_Enum)?.Members?.Any(p_M => p_M.Name == s_Target) == true))
                    s_Errors.Add($"{s_Game}: enum alias {s_Key} → {s_Target}: no other game's {s_Enum} has {s_Target}.");
            }

            foreach (var (s_Key, s_Target) in s_Overrides.FieldRenames)
            {
                var (s_TypeName, s_Field) = Split(s_Key);
                var s_Type = s_Types.GetValueOrDefault(s_TypeName);
                if (s_Type?.Fields?.Any(p_F => p_F.Name == s_Field) != true)
                    s_Errors.Add($"{s_Game}: field rename {s_Key}: {s_Game} has no such field.");
                else if (s_Type.Fields.Any(p_F => p_F.Name == s_Target))
                    s_Errors.Add($"{s_Game}: field rename {s_Key} → {s_Target}: {s_TypeName} already has a field {s_Target}.");
            }
        }

        foreach (var s_Name in m_Types.Values.SelectMany(p_T => p_T.Keys).Distinct())
        {
            var s_Kinds = m_Types.Values.Select(p_T => p_T.GetValueOrDefault(s_Name)).OfType<TypeSchema>().Select(p_T => p_T.Kind == TypeKind.Enum).Distinct().Count();
            if (s_Kinds > 1)
                s_Errors.Add($"{s_Name} is an enum in one game and not in another.");
        }

        if (s_Errors.Count > 0)
            throw new InvalidDataException(string.Join("\n", s_Errors));
    }

    private static (string, string) Split(string p_Key)
    {
        var s_Dot = p_Key.LastIndexOf('.');
        return s_Dot < 0 ? (p_Key, "") : (p_Key[..s_Dot], p_Key[(s_Dot + 1)..]);
    }

    private void BuildEnums()
    {
        foreach (var s_Game in Games)
        {
            foreach (var s_Type in m_Types[s_Game].Values.Where(p_T => p_T.Kind == TypeKind.Enum))
            {
                if (!Enums.TryGetValue(s_Type.Name, out var s_Enum))
                    Enums[s_Type.Name] = s_Enum = new SharedEnum { Name = s_Type.Name, Games = [] };

                s_Enum.Games.Add(s_Game);
                foreach (var s_Member in s_Type.Members ?? [])
                {
                    var s_Shared = SharedEnumMember(s_Game, s_Type.Name, s_Member.Name);
                    if (!s_Enum.Members.Contains(s_Shared))
                        s_Enum.Members.Add(s_Shared);
                }
            }
        }

        foreach (var s_Enum in Enums.Values)
        {
            var s_Present = Games.Where(p_G => m_Types[p_G].ContainsKey(s_Enum.Name)).ToList();
            foreach (var s_Member in s_Enum.Members)
            {
                var s_Missing = s_Present.Where(p_G => !m_Types[p_G][s_Enum.Name].Members!.Any(p_M => SharedEnumMember(p_G, s_Enum.Name, p_M.Name) == s_Member)).ToList();
                if (s_Missing.Count > 0)
                    Report("Enum members some games don't have (setting one throws for those games; a rename is a candidate alias)",
                        $"`{s_Enum.Name}.{s_Member}`: not in {string.Join(", ", s_Missing)}");
            }
        }
    }

    /// <summary>Fails unless every game that has a math type lays it out alike: a struct of one size, alignment and fields.</summary>
    private void CheckMathTypes()
    {
        foreach (var s_Name in MathTypes)
        {
            var s_Layouts = Games.Where(p_G => m_Types[p_G].ContainsKey(s_Name))
                .Select(p_G => (Game: p_G, Layout: Layout(m_Types[p_G][s_Name])))
                .ToList();
            if (s_Layouts.Select(p_L => p_L.Layout).Distinct().Count() > 1)
                throw new InvalidDataException($"Math type {s_Name} is laid out differently between games, so it can't be one shared class: " +
                                               string.Join("; ", s_Layouts.Select(p_L => $"{p_L.Game} {p_L.Layout}")));
        }

        static string Layout(TypeSchema p_Type) =>
            $"{p_Type.Kind} size {p_Type.Size} align {p_Type.Alignment}: " +
            string.Join(", ", (p_Type.Fields ?? []).Select(p_F => $"{p_F.Name} {p_F.Type}{(p_F.Array ? "[]" : "")} @{p_F.Offset}"));
    }

    private void BuildInterfaces()
    {
        foreach (var s_Game in Games)
        {
            foreach (var s_Type in m_Types[s_Game].Values.Where(p_T => p_T.Kind != TypeKind.Enum && !MathTypes.Contains(p_T.Name)))
            {
                if (!Interfaces.TryGetValue(s_Type.Name, out var s_Interface))
                    Interfaces[s_Type.Name] = s_Interface = new SharedInterface { Name = s_Type.Name, Bases = [], Games = [] };

                s_Interface.Games.Add(s_Game);
            }
        }

        // Bases: only those every game with the type agrees on (Ancestors), so `x is IY` holds exactly where
        // x's class derives Y in its own game: a class gets the interfaces of its real bases from them.
        foreach (var s_Name in Interfaces.Keys)
            Ancestors(s_Name, []);

        foreach (var s_Interface in Interfaces.Values)
        {
            var s_Chains = s_Interface.Games.ToDictionary(p_G => p_G, p_G => GameChain(p_G, s_Interface.Name).Skip(1).ToList());
            var s_LeftOut = s_Chains.Values.SelectMany(p_C => p_C).Distinct().Where(p_A => !Ancestors(s_Interface.Name).Contains(p_A)).ToList();
            if (s_LeftOut.Count > 0)
                Report("Types whose bases differ between games (the interface inherits only those all its games agree on; `is` the others is false where a game's class doesn't derive them)",
                    $"`{s_Interface.Name}`: " + string.Join(", ", s_Interface.Games.Select(p_G => $"{p_G} {m_Types[p_G][s_Interface.Name].Base ?? "(none)"}")) +
                    $"; leaves out {string.Join(", ", s_LeftOut.Order(StringComparer.Ordinal).Select(p_A => $"`{p_A}`"))}");

            var s_Kinds = s_Interface.Games.Select(p_G => m_Types[p_G][s_Interface.Name].Kind).Distinct().ToList();
            if (s_Kinds.Count > 1)
                Report("Types that are a data container in one game and a struct in another",
                    $"`{s_Interface.Name}`: " + string.Join(", ", s_Interface.Games.Select(p_G => $"{p_G} {m_Types[p_G][s_Interface.Name].Kind}")));
        }
    }

    /// <summary>Whether a type is a data container (a class) in every game that has it.</summary>
    public bool IsClass(string p_Type) => Interfaces[p_Type].Games.All(p_G => m_Types[p_G][p_Type].Kind == TypeKind.Class);

    /// <summary>A game's type and its bases, nearest first.</summary>
    private IEnumerable<string> GameChain(string p_Game, string p_Type)
    {
        var s_Seen = new HashSet<string>(StringComparer.Ordinal);
        for (var s_Type = m_Types[p_Game].GetValueOrDefault(p_Type); s_Type != null; s_Type = s_Type.Base == null ? null : m_Types[p_Game].GetValueOrDefault(s_Type.Base))
        {
            if (!s_Seen.Add(s_Type.Name))
                throw new InvalidDataException($"{p_Game}: the inheritance of {p_Type} loops at {s_Type.Name}.");
            yield return s_Type.Name;
        }
    }

    /// <summary>The type's interface's proper ancestors: the types every game with it agrees are its bases.</summary>
    internal HashSet<string> Ancestors(string p_Type) => m_Ancestors[p_Type];

    private HashSet<string> Ancestors(string p_Type, HashSet<string> p_Visiting)
    {
        if (m_Ancestors.TryGetValue(p_Type, out var s_Known))
            return s_Known;

        if (!p_Visiting.Add(p_Type))
            throw new InvalidDataException($"The inheritance of {p_Type} loops across games: {string.Join(" → ", p_Visiting)}.");

        // The ancestors every game with the type has, nearest first (by the first game's chain). Each becomes
        // a base unless a nearer one's interface already inherits it. A base's own games include all of these,
        // so what it inherits is agreed here too.
        var s_Interface = Interfaces[p_Type];
        var s_Chains = s_Interface.Games.Select(p_G => GameChain(p_G, p_Type).Skip(1).ToList()).ToList();
        var s_Agreed = s_Chains[0].Where(p_A => s_Chains.All(p_C => p_C.Contains(p_A))).ToList();

        var s_Ancestors = new HashSet<string>(StringComparer.Ordinal);
        foreach (var s_Base in s_Agreed)
        {
            if (s_Ancestors.Contains(s_Base))
                continue;
            if (!Interfaces.ContainsKey(s_Base))
                throw new InvalidDataException($"{p_Type}'s base {s_Base} is no data container or struct.");
            s_Interface.Bases.Add(s_Base);
            s_Ancestors.Add(s_Base);
            s_Ancestors.UnionWith(Ancestors(s_Base, p_Visiting));
        }

        p_Visiting.Remove(p_Type);
        return m_Ancestors[p_Type] = s_Ancestors;
    }

    /// <summary>The shape of a game's field.</summary>
    internal Shape ShapeOf(string p_Game, FieldSchema p_Field)
    {
        if (p_Field.Type == EbxSchemaExtractor.UnnamedType)
            return new Shape(ShapeKind.UnnamedEnum, p_Field.Type, p_Field.Array);
        if (Primitives.IsPrimitive(p_Field.Type))
            return new Shape(ShapeKind.Primitive, p_Field.Type, p_Field.Array);

        var s_Type = m_Types[p_Game].GetValueOrDefault(p_Field.Type)
            ?? throw new InvalidDataException($"{p_Game}: a field holds {p_Field.Type}, which the schema doesn't have.");
        var s_Kind = s_Type.Kind switch
        {
            TypeKind.Class => ShapeKind.Reference,
            TypeKind.Struct => ShapeKind.Struct,
            _ => ShapeKind.Enum,
        };
        return new Shape(s_Kind, p_Field.Type, p_Field.Array);
    }

    /// <summary>Whether a field of shape <paramref name="p_Field"/> can back a member of shape <paramref name="p_Member"/>.</summary>
    internal static bool Compatible(Shape p_Field, Shape p_Member) =>
        p_Field.Kind == p_Member.Kind && p_Field.Array == p_Member.Array && (p_Field.Kind == ShapeKind.Reference || p_Field.Type == p_Member.Type);

    private void PlaceMembers()
    {
        // Every game's declarations, by type and interface field name.
        var s_Declared = new Dictionary<(string Type, string Name), List<(string Game, Shape Shape)>>();
        foreach (var s_Game in Games)
        {
            foreach (var s_Type in m_Types[s_Game].Values.Where(p_T => Interfaces.ContainsKey(p_T.Name)))
            {
                foreach (var s_Field in s_Type.Fields ?? [])
                {
                    var s_Key = (s_Type.Name, InterfaceFieldName(s_Game, s_Type.Name, s_Field.Name));
                    if (!s_Declared.TryGetValue(s_Key, out var s_List))
                        s_Declared[s_Key] = s_List = [];
                    s_List.Add((s_Game, ShapeOf(s_Game, s_Field)));
                }
            }
        }

        foreach (var ((s_Type, s_Name), s_Declarations) in s_Declared.OrderBy(p_P => p_P.Key.Type, StringComparer.Ordinal).ThenBy(p_P => p_P.Key.Name, StringComparer.Ordinal))
        {
            // A field an ancestor's interface has is that interface's member.
            if (Ancestors(s_Type).Any(p_A => s_Declared.ContainsKey((p_A, s_Name))))
                continue;

            var s_Shape = Resolve(s_Declarations.Select(p_D => p_D.Shape).ToList());
            if (s_Shape == null)
            {
                Report("Fields whose type differs between games (left out of the interface; a field rename gives each its own member)",
                    $"`{s_Type}.{s_Name}`: " + string.Join(", ", s_Declarations.Select(p_D => $"{p_D.Game} {p_D.Shape}")));
                continue;
            }

            if (s_Shape.Kind == ShapeKind.Reference && s_Declarations.Select(p_D => p_D.Shape.Type).Where(p_T => p_T != DataContainer).Distinct().Count() > 1)
                Report("References to different classes in different games (the member holds their common base)",
                    $"`{s_Type}.{s_Name}`: {s_Shape.Type} for " + string.Join(", ", s_Declarations.Select(p_D => $"{p_D.Game} {p_D.Shape.Type}")));

            Interfaces[s_Type].Members.Add(new SharedMember
            {
                Owner = s_Type, Name = s_Name, Shape = s_Shape, Games = s_Declarations.Select(p_D => p_D.Game).Distinct().ToList(),
            });
        }

        // A field a type's class has in some game through a base the games don't agree on isn't reached
        // through the interface's bases: the interface declares it. Ancestors first, so their additions count.
        foreach (var s_Type in Interfaces.Keys.OrderBy(p_T => Ancestors(p_T).Count).ThenBy(p_T => p_T, StringComparer.Ordinal))
        {
            var s_Reaching = new SortedDictionary<string, List<(string Game, Shape Shape)>>(StringComparer.Ordinal);
            foreach (var s_Game in Interfaces[s_Type].Games)
            {
                foreach (var s_Ancestor in GameChain(s_Game, s_Type).Skip(1).Where(p_A => !Ancestors(s_Type).Contains(p_A)))
                {
                    foreach (var s_Field in m_Types[s_Game][s_Ancestor].Fields ?? [])
                    {
                        var s_Name = InterfaceFieldName(s_Game, s_Ancestor, s_Field.Name);
                        if (!s_Reaching.TryGetValue(s_Name, out var s_List))
                            s_Reaching[s_Name] = s_List = [];
                        s_List.Add((s_Game, ShapeOf(s_Game, s_Field)));
                    }
                }
            }

            var s_Closure = Closure(s_Type);
            foreach (var (s_Name, s_Declarations) in s_Reaching)
            {
                if (s_Closure.ContainsKey(s_Name))
                {
                    // Declared here in other games: these games' classes have it too.
                    if (Interfaces[s_Type].Members.FirstOrDefault(p_M => p_M.Name == s_Name) is { } s_Own)
                        s_Own.Games.AddRange(s_Declarations.Select(p_D => p_D.Game).Distinct().Except(s_Own.Games).ToList());
                    continue;
                }

                var s_Shape = Resolve(s_Declarations.Select(p_D => p_D.Shape).ToList());
                if (s_Shape == null)
                {
                    Report("Fields whose type differs between games (left out of the interface; a field rename gives each its own member)",
                        $"`{s_Type}.{s_Name}` (through bases the games disagree on): " + string.Join(", ", s_Declarations.Select(p_D => $"{p_D.Game} {p_D.Shape}").Distinct()));
                    continue;
                }

                Interfaces[s_Type].Members.Add(new SharedMember
                {
                    Owner = s_Type, Name = s_Name, Shape = s_Shape, Games = s_Declarations.Select(p_D => p_D.Game).Distinct().ToList(),
                });
                Report("Members an interface declares because its classes reach them through bases the games disagree on",
                    $"`{InterfaceName(s_Type)}.{s_Name}`");
            }

            m_Closure.Remove(s_Type);
        }

        // A name inherited from two interfaces neither of which derives from the other is ambiguous in C#. Where that first happens, the interface re-declares it (`new`),
        // hiding both. Ancestors first, so a re-declaration is seen below it.
        foreach (var s_Type in Interfaces.Keys.OrderBy(p_T => Ancestors(p_T).Count).ThenBy(p_T => p_T, StringComparer.Ordinal))
        {
            foreach (var (s_Name, s_Members) in Closure(s_Type).ToList())
            {
                if (Visible(s_Members).Count < 2)
                    continue;

                var s_Visible = Visible(s_Members);
                var s_Shape = Resolve(s_Visible.Select(p_M => p_M.Shape).ToList());
                if (s_Shape == null)
                {
                    Report("Members an interface inherits twice with different types (reach them through the declaring interface)",
                        $"`{InterfaceName(s_Type)}`: " + string.Join(", ", s_Visible.Select(p_M => $"`{p_M}` ({p_M.Shape})")));
                    continue;
                }

                Interfaces[s_Type].Members.Add(new SharedMember
                {
                    Owner = s_Type, Name = s_Name, Shape = s_Shape, Hides = true,
                    Games = s_Visible.SelectMany(p_M => p_M.Games).Distinct().ToList(),
                });
                m_Closure.Clear();
                Report("Members an interface inherits from two bases (re-declared there with `new`)",
                    $"`{InterfaceName(s_Type)}.{s_Name}`: " + string.Join(", ", s_Visible.Select(p_M => $"`{p_M}`")));
            }
        }
    }

    /// <summary>The members of one name a lookup can't choose between: those no other of them hides.</summary>
    private List<SharedMember> Visible(List<SharedMember> p_Members) =>
        p_Members.Where(p_M => !p_Members.Any(p_O => p_O != p_M && Ancestors(p_O.Owner).Contains(p_M.Owner))).ToList();

    /// <summary>The members of a type's interface and every interface it inherits, by name.</summary>
    internal Dictionary<string, List<SharedMember>> Closure(string p_Type)
    {
        if (m_Closure.TryGetValue(p_Type, out var s_Known))
            return s_Known;

        var s_Members = new Dictionary<string, List<SharedMember>>(StringComparer.Ordinal);
        foreach (var s_Interface in Ancestors(p_Type).Append(p_Type).Select(p_T => Interfaces[p_T]).OrderBy(p_I => p_I.Name, StringComparer.Ordinal))
        {
            foreach (var s_Member in s_Interface.Members)
            {
                if (!s_Members.TryGetValue(s_Member.Name, out var s_List))
                    s_Members[s_Member.Name] = s_List = [];
                s_List.Add(s_Member);
            }
        }

        return m_Closure[p_Type] = s_Members;
    }

    /// <summary>The member shape for these declarations, or null when they disagree.</summary>
    private Shape? Resolve(List<Shape> p_Shapes)
    {
        var s_First = p_Shapes[0];
        if (p_Shapes.Any(p_S => p_S.Kind != s_First.Kind || p_S.Array != s_First.Array))
            return null;

        if (s_First.Kind != ShapeKind.Reference)
            return p_Shapes.All(p_S => p_S.Type == s_First.Type) ? s_First : null;

        // References: the named classes' deepest common base, else DataContainer.
        var s_Named = p_Shapes.Select(p_S => p_S.Type).Where(p_T => p_T != DataContainer).Distinct().ToList();
        if (s_Named.Count == 0)
            return s_First with { Type = DataContainer };
        if (s_Named.Count == 1)
            return s_First with { Type = s_Named[0] };

        var s_Common = new HashSet<string>(Ancestors(s_Named[0]).Append(s_Named[0]), StringComparer.Ordinal);
        foreach (var s_Other in s_Named.Skip(1))
            s_Common.IntersectWith(Ancestors(s_Other).Append(s_Other));

        var s_Deepest = s_Common.OrderByDescending(p_T => Ancestors(p_T).Count).ThenBy(p_T => p_T, StringComparer.Ordinal).FirstOrDefault();
        return s_First with { Type = s_Deepest ?? DataContainer };
    }

    internal void ReportFor(string p_Section, string p_Line) => Report(p_Section, p_Line);

    /// <summary><c>schemas/conflicts.md</c>: what the interfaces leave out or can't express.</summary>
    public string ConflictsMarkdown()
    {
        var s_Text = new System.Text.StringBuilder();
        s_Text.Append("# Shared interface conflicts\n\n");
        s_Text.Append($"Generated by `generate_types` from {string.Join(", ", Games)}: {Interfaces.Count} interfaces, " +
                      $"{Interfaces.Values.Sum(p_I => p_I.Members.Count)} members, {Enums.Count} enums. ");
        s_Text.Append($"Overrides: `{SchemaOverrides.FileName}`. Don't edit; regenerate.\n\n");

        foreach (var (s_Section, s_Lines) in Conflicts)
        {
            s_Text.Append($"## {s_Section} ({s_Lines.Count})\n\n");
            foreach (var s_Line in s_Lines.Distinct().OrderBy(p_L => p_L, StringComparer.Ordinal))
                s_Text.Append($"- {s_Line}\n");
            s_Text.Append('\n');
        }

        return s_Text.ToString();
    }
}

/// <summary>
/// One game's side of the <see cref="SharedModel"/>: for each of its classes, the type of each property
/// that backs a member, and the members it implements explicitly.
/// </summary>
public sealed class GameView
{
    private readonly SharedModel m_Model;
    private readonly Dictionary<(string Type, string Field), string> m_ReferenceTargets = [];
    private readonly Dictionary<string, List<ExplicitMember>> m_Explicit = new(StringComparer.Ordinal);
    private readonly Dictionary<string, HashSet<SharedMember>> m_Handled = new(StringComparer.Ordinal);

    public string Game { get; }

    internal GameView(SharedModel p_Model, string p_Game)
    {
        m_Model = p_Model;
        Game = p_Game;

        foreach (var s_Type in p_Model.TypesOf(p_Game).Where(p_T => p_Model.Interfaces.ContainsKey(p_T.Name)).OrderBy(p_T => p_T.Name, StringComparer.Ordinal))
            Handle(s_Type);
    }

    public SharedModel Model => m_Model;

    /// <summary>
    /// The class a reference property holds, as an interface: the member's class where the field backs a
    /// member, else the field's own.
    /// </summary>
    public string ReferenceTarget(string p_Type, string p_Field) => m_ReferenceTargets.TryGetValue((p_Type, p_Field), out var s_Target)
        ? s_Target
        : throw new KeyNotFoundException($"{Game} has no reference field {p_Type}.{p_Field}.");

    /// <summary>The members the type's class implements explicitly (the rest it, or its bases, implement implicitly).</summary>
    public IReadOnlyList<ExplicitMember> Explicit(string p_Type) => m_Explicit.GetValueOrDefault(p_Type) ?? [];

    /// <summary>The C# property name of a field: an underscore appended where a base in this game already has a field of that name.</summary>
    public string PropertyName(TypeSchema p_Type, FieldSchema p_Field) =>
        p_Type.Base != null && Chain(p_Type.Base).Any(p_T => p_T.Fields?.Any(p_F => p_F.Name == p_Field.Name) == true) ? p_Field.Name + "_" : p_Field.Name;

    /// <summary>The type and its bases in this game, nearest first.</summary>
    private IEnumerable<TypeSchema> Chain(string? p_Type)
    {
        for (var s_Type = p_Type == null ? null : m_Model.Type(Game, p_Type); s_Type != null; s_Type = s_Type.Base == null ? null : m_Model.Type(Game, s_Type.Base))
            yield return s_Type;
    }

    private HashSet<SharedMember> Handle(TypeSchema p_Type)
    {
        if (m_Handled.TryGetValue(p_Type.Name, out var s_Known))
            return s_Known;

        var s_Base = p_Type.Base != null && m_Model.Type(Game, p_Type.Base) is { } s_BaseType ? Handle(s_BaseType) : [];
        var s_Handled = new HashSet<SharedMember>(s_Base);
        var s_Closure = m_Model.Closure(p_Type.Name);

        // The class a reference property holds: the first member it can back.
        foreach (var s_Field in p_Type.Fields ?? [])
        {
            var s_Shape = m_Model.ShapeOf(Game, s_Field);
            if (s_Shape.Kind != ShapeKind.Reference)
                continue;

            // The most derived member decides: a re-declaration's class is its bases' common one.
            var s_Name = m_Model.InterfaceFieldName(Game, p_Type.Name, s_Field.Name);
            var s_Member = s_Closure.GetValueOrDefault(s_Name)?
                .Where(p_M => SharedModel.Compatible(s_Shape, p_M.Shape))
                .OrderByDescending(p_M => m_Model.Ancestors(p_M.Owner).Count)
                .FirstOrDefault();
            m_ReferenceTargets[(p_Type.Name, s_Field.Name)] = s_Member?.Shape.Type ?? s_Shape.Type;
        }

        FieldSchema? Backing(TypeSchema p_Of, SharedMember p_Member) =>
            p_Of.Fields?.FirstOrDefault(p_F => m_Model.InterfaceFieldName(Game, p_Of.Name, p_F.Name) == p_Member.Name);

        var s_Explicit = new List<ExplicitMember>();
        foreach (var s_Member in s_Closure.Values.SelectMany(p_M => p_M))
        {
            // The field that backs it: this class's, else the nearest base's.
            var s_Own = Backing(p_Type, s_Member);
            var (s_Declarer, s_Field) = s_Own != null
                ? (p_Type, s_Own)
                : Chain(p_Type.Base).Select(p_T => (Type: p_T, Field: Backing(p_T, s_Member))).FirstOrDefault(p_P => p_P.Field != null);

            // A base already implements it: with its own field (this class may repeat the name, as `Name_`),
            // or as missing when this class is the first to have the field.
            if (s_Base.Contains(s_Member) && (s_Own == null || Chain(p_Type.Base).Any(p_T => Backing(p_T, s_Member) != null)))
                continue;

            s_Handled.Add(s_Member);

            if (s_Field == null)
            {
                s_Explicit.Add(new ExplicitMember(s_Member, null, null));
                continue;
            }

            var s_Shape = m_Model.ShapeOf(Game, s_Field);
            var s_Property = PropertyName(s_Declarer!, s_Field);
            var s_Target = s_Shape.Kind == ShapeKind.Reference ? ReferenceTarget(s_Declarer!.Name, s_Field.Name) : null;

            if (!SharedModel.Compatible(s_Shape, s_Member.Shape) || (s_Target != null && s_Target != s_Member.Shape.Type))
            {
                m_Model.ReportFor("Fields a game holds differently from the interface member of that name (the member reads as missing for that game)",
                    $"{Game} `{s_Declarer!.Name}.{s_Field.Name}` ({s_Shape}) vs `{s_Member}` ({s_Member.Shape})");
                s_Explicit.Add(new ExplicitMember(s_Member, null, null));
                continue;
            }

            if (s_Property != s_Member.Name || s_Shape.Kind == ShapeKind.Enum)
                s_Explicit.Add(new ExplicitMember(s_Member, s_Property, s_Shape));
        }

        m_Explicit[p_Type.Name] = s_Explicit;
        return m_Handled[p_Type.Name] = s_Handled;
    }
}
