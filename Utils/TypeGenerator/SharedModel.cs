using RimeLib.Serialization.Generation;

namespace TypeGenerator;

/// <summary>A field merged across games: one source per game that declares it.</summary>
internal sealed class MergedField
{
    public required string Name { get; init; }
    public List<(GameModel Game, FieldType Field)> Sources { get; } = [];

    /// <summary>The interface's property for it; null when the interface leaves it out.</summary>
    public SharedProperty? Property { get; set; }
}

/// <param name="Type">The C# type, or the union's name</param>
/// <param name="UnionCases">The types the union holds; null when the property isn't a union</param>
internal sealed record SharedProperty(string Name, string Type, IReadOnlyList<string>? UnionCases)
{
    /// <summary>The type chosen because it holds the types of all games; null when they agree or it's a union.</summary>
    public SharedType? Common { get; init; }
}

/// <summary>A class merged across games: every game's fields, in first-seen order.</summary>
internal sealed class MergedClass
{
    public required string Name { get; init; }
    public string InterfaceName => Naming.Interface(Name);

    /// <summary>The games whose class implements the interface.</summary>
    public List<(GameModel Game, ClassType Class)> Sources { get; } = [];

    /// <summary>Every game with a class of this name.</summary>
    public List<(GameModel Game, ClassType Class)> AllSources { get; } = [];

    public List<MergedField> Fields { get; } = [];
    public Dictionary<string, MergedField> FieldsByName { get; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The nearest bases that every game with both classes agrees on.</summary>
    public List<MergedClass> Bases { get; } = [];
}

/// <summary>An enum merged across games.</summary>
internal sealed class MergedEnum
{
    public required string Name { get; init; }
    public List<(GameModel Game, EnumType Enum)> Sources { get; } = [];
}

internal enum SharedKind
{
    Primitive,
    Enum,
    Value,
    Reference,
}

/// <summary>What a game's field type is in the shared interfaces.</summary>
/// <param name="Item">The C# type of the value, or of an array's items</param>
internal sealed record SharedType(SharedKind Kind, string Item, bool Array)
{
    public string Type => Array ? $"IList<{Item}>" : Item;

    /// <summary>The interface a value or reference is of.</summary>
    public MergedClass? Class { get; init; }
}

/// <summary>
/// The types enough games have to share, merged by name. Names are matched ignoring case, as the games' own hashes do;
/// types and fields only known by their hash are never shared.
///
/// "Later" games are of newer engines than Rime has code for. They share what fits the other games and never decide
/// anything these have as well, so that adding one doesn't change the types that code uses.
/// </summary>
internal sealed class SharedModel
{
    private readonly Dictionary<ClassType, MergedClass> m_ClassOf = new();
    private readonly Dictionary<EnumType, MergedEnum> m_EnumOf = new();
    private readonly Dictionary<MergedClass, HashSet<MergedClass>> m_Closures = new();

    public List<MergedClass> Classes { get; }
    public List<MergedEnum> Enums { get; }

    public SharedModel(IReadOnlyList<GameModel> p_Games, int p_MinGames)
    {
        p_Games = p_Games.OrderBy(p_Game => p_Game.IsLater).ToList();

        var s_Classes = new SortedDictionary<string, MergedClass>(StringComparer.OrdinalIgnoreCase);
        var s_Enums = new SortedDictionary<string, MergedEnum>(StringComparer.OrdinalIgnoreCase);

        foreach (var s_Game in p_Games)
        {
            foreach (var s_Class in s_Game.Classes.Values.Where(p_Class => !Naming.IsPlaceholder(p_Class.Name)))
            {
                if (!s_Classes.TryGetValue(s_Class.Name, out var s_Merged))
                    s_Classes[s_Class.Name] = s_Merged = new MergedClass { Name = s_Class.Name };

                var s_Known = s_Merged.Sources.FindIndex(p_Source => p_Source.Game == s_Game);

                // Two of a game's names can differ only in case: the one with the shared name is the shared one.
                if (s_Known >= 0)
                {
                    Report.Add("Class", $"{s_Game.Name} has classes '{s_Class.Name}' and '{s_Merged.Sources[s_Known].Class.Name}'; only '{s_Merged.Name}' is shared.");
                    if (s_Class.Name == s_Merged.Name)
                        s_Merged.Sources[s_Known] = (s_Game, s_Class);
                }
                else
                {
                    s_Merged.Sources.Add((s_Game, s_Class));
                }
            }

            foreach (var s_Enum in s_Game.Enums.Values.Where(p_Enum => !Naming.IsPlaceholder(p_Enum.Name)))
            {
                if (!s_Enums.TryGetValue(s_Enum.Name, out var s_Merged))
                    s_Enums[s_Enum.Name] = s_Merged = new MergedEnum { Name = s_Enum.Name };

                var s_Known = s_Merged.Sources.FindIndex(p_Source => p_Source.Game == s_Game);

                // Two of a game's names can differ only in case: the one with the shared name is the shared one.
                if (s_Known >= 0)
                {
                    Report.Add("Enum", $"{s_Game.Name} has enums '{s_Enum.Name}' and '{s_Merged.Sources[s_Known].Enum.Name}'; only '{s_Merged.Name}' is shared.");
                    if (s_Enum.Name == s_Merged.Name)
                        s_Merged.Sources[s_Known] = (s_Game, s_Enum);
                }
                else
                {
                    s_Merged.Sources.Add((s_Game, s_Enum));
                }
            }
        }

        Classes = s_Classes.Values.Where(p_Class => IsShared(p_Class.Sources.Select(p_Source => p_Source.Game).ToList(), p_MinGames)).ToList();
        Enums = s_Enums.Values.Where(p_Enum => !c_RimeNames.Contains(p_Enum.Name) && IsShared(p_Enum.Sources.Select(p_Source => p_Source.Game).ToList(), p_MinGames)).ToList();

        foreach (var s_Merged in Classes)
        {
            s_Merged.AllSources.AddRange(s_Merged.Sources);

            foreach (var (_, s_Class) in s_Merged.Sources)
                m_ClassOf[s_Class] = s_Merged;
        }

        foreach (var s_Merged in Enums)
        {
            foreach (var (_, s_Enum) in s_Merged.Sources)
                m_EnumOf[s_Enum] = s_Merged;
        }

        var s_Merging = new HashSet<MergedClass>();

        foreach (var s_Class in Classes)
            MergeBases(s_Class, s_Merging);

        foreach (var s_Class in Classes)
            LeaveOutMisfits(s_Class);

        foreach (var s_Class in Classes)
            MergeFields(s_Class);
    }

    /// <summary>The games that decide about something: all that have it, but later games only where no other does.</summary>
    public static List<T> Deciding<T>(IReadOnlyCollection<T> p_Sources, Func<T, GameModel> p_Game)
    {
        var s_Settled = p_Sources.Where(p_Source => !p_Game(p_Source).IsLater).ToList();
        return s_Settled.Count > 0 ? s_Settled : p_Sources.ToList();
    }

    /// <summary>Enums some games have that would be ambiguous next to Rime's own type of the name; each game keeps its own.</summary>
    private static readonly string[] c_RimeNames = ["EngineType"];

    /// <summary>What only a single later game has stays its own.</summary>
    private static bool IsShared(IReadOnlyCollection<GameModel> p_Games, int p_MinGames) =>
        p_Games.Count >= (p_Games.All(p_Game => p_Game.IsLater) ? Math.Max(p_MinGames, 2) : p_MinGames);

    /// <summary>A later game's class only has the interface if it is all that the interface says it is.</summary>
    private void LeaveOutMisfits(MergedClass p_Class)
    {
        var s_IsValue = GameModel.IsValueType(p_Class.Sources[0].Class);

        foreach (var s_Source in p_Class.Sources.Where(p_Source => p_Source.Game.IsLater).ToList())
        {
            if (GameModel.IsValueType(s_Source.Class) == s_IsValue && Closure(p_Class).All(p_Base => IsBase([s_Source], p_Base)))
                continue;

            p_Class.Sources.Remove(s_Source);
            m_ClassOf.Remove(s_Source.Class);
            Report.Add("Later", $"'{p_Class.Name}' has other bases in {s_Source.Game.Name} and doesn't have the interface there.");
        }
    }

    public MergedClass? Find(ClassType p_Class) => m_ClassOf.GetValueOrDefault(p_Class);

    /// <summary>An interface and every interface it inherits.</summary>
    public HashSet<MergedClass> Closure(MergedClass p_Class)
    {
        if (m_Closures.TryGetValue(p_Class, out var s_Closure))
            return s_Closure;

        s_Closure = [p_Class];

        foreach (var s_Base in p_Class.Bases)
            s_Closure.UnionWith(Closure(s_Base));

        return m_Closures[p_Class] = s_Closure;
    }

    /// <summary>
    /// What a field's type is in the interfaces: a class only one game has becomes its nearest shared base.
    /// Null when there is no shared type for it.
    /// </summary>
    public SharedType? Resolve(GameModel p_Game, FieldType p_Field)
    {
        if (p_Game.Classes.TryGetValue(p_Field.Type, out var s_Class))
        {
            var s_Shared = p_Game.Chain(s_Class).Select(Find).FirstOrDefault(p_Merged => p_Merged != null);

            if (s_Shared == null)
                return null;

            return GameModel.IsValueType(s_Class)
                ? new SharedType(SharedKind.Value, s_Shared.InterfaceName, p_Field.Array) { Class = s_Shared }
                : new SharedType(SharedKind.Reference, $"ICtrRef<{s_Shared.InterfaceName}>", p_Field.Array) { Class = s_Shared };
        }

        if (p_Game.Enums.TryGetValue(p_Field.Type, out var s_Enum))
        {
            return m_EnumOf.TryGetValue(s_Enum, out var s_Shared)
                ? new SharedType(SharedKind.Enum, Naming.Identifier(s_Shared.Name), p_Field.Array)
                : null;
        }

        return Primitives.Types.TryGetValue(p_Field.Type, out var s_Primitive)
            ? new SharedType(SharedKind.Primitive, s_Primitive, p_Field.Array)
            : null;
    }

    /// <summary>
    /// The one type that holds the values of all of these: a number type large enough, or the interface the others inherit.
    /// Null when only a union can.
    /// </summary>
    public SharedType? Common(IReadOnlyCollection<SharedType> p_Types)
    {
        var s_First = p_Types.First();

        if (p_Types.Any(p_Type => p_Type.Kind != s_First.Kind || p_Type.Array != s_First.Array))
            return null;

        return s_First.Kind switch
        {
            SharedKind.Primitive => Primitives.Widest(p_Types.Select(p_Type => p_Type.Item).ToHashSet()) is { } s_Item ? s_First with { Item = s_Item } : null,
            SharedKind.Value or SharedKind.Reference => p_Types.FirstOrDefault(p_Base => p_Types.All(p_Type => Closure(p_Type.Class!).Contains(p_Base.Class!))),
            _ => null,
        };
    }

    /// <summary>Whether a property can hold a field's type.</summary>
    public bool Fits(SharedProperty p_Property, SharedType p_Type)
    {
        if (p_Property.UnionCases != null)
            return p_Property.UnionCases.Contains(p_Type.Type);

        if (p_Property.Common is not { } s_Common)
            return p_Type.Type == p_Property.Type;

        return p_Type.Kind == s_Common.Kind && p_Type.Array == s_Common.Array && (p_Type.Class == null
            ? p_Type.Item == s_Common.Item || Primitives.Widest([p_Type.Item, s_Common.Item]) == s_Common.Item
            : Closure(p_Type.Class).Contains(s_Common.Class!));
    }

    private static void MergeFields(MergedClass p_Class)
    {
        foreach (var (s_Game, s_Class) in p_Class.Sources)
        {
            foreach (var s_Field in s_Class.Fields.Where(p_Field => !Naming.IsPlaceholder(p_Field.Name)))
            {
                if (!p_Class.FieldsByName.TryGetValue(s_Field.Name, out var s_Merged))
                {
                    p_Class.FieldsByName[s_Field.Name] = s_Merged = new MergedField { Name = s_Field.Name };
                    p_Class.Fields.Add(s_Merged);
                }

                if (s_Merged.Sources.Any(p_Source => p_Source.Game == s_Game))
                    Report.Add("Field", $"{s_Game.Name}: '{s_Class.Name}' has fields '{s_Field.Name}' and '{s_Merged.Name}'; only the first is shared.");
                else
                    s_Merged.Sources.Add((s_Game, s_Field));
            }
        }
    }

    /// <summary>
    /// Gives an interface the nearest base from each game that is a base in every game with both classes. Otherwise an
    /// object of a game would pass for something it isn't there, like Battlefield 3's RigidBodyData for a GameObjectData.
    /// </summary>
    /// <param name="p_Merging">Every class this was called for: one without a closure yet is still being merged</param>
    private void MergeBases(MergedClass p_Class, HashSet<MergedClass> p_Merging)
    {
        if (!p_Merging.Add(p_Class))
            return;

        var s_Categories = p_Class.Sources.GroupBy(p_Source => GameModel.IsValueType(p_Source.Class) ? "a value type" : "a class").ToList();

        if (s_Categories.Count > 1)
        {
            Report.Add("Category", $"'{p_Class.Name}' is " +
                                   string.Join(", ", s_Categories.Select(p_Group => $"{p_Group.Key} in {Naming.JoinGames(p_Group.Select(p_Source => p_Source.Game.Name))}")) + ".");
        }

        var s_Deciding = Deciding(p_Class.AllSources, p_Source => p_Source.Game);

        foreach (var (s_Game, s_Class) in s_Deciding)
        {
            foreach (var s_Base in s_Game.Chain(s_Class).Skip(1).Select(Find).OfType<MergedClass>())
            {
                if (p_Class.Bases.Contains(s_Base))
                    break;

                MergeBases(s_Base, p_Merging);

                // Merging different bases across games can make a cycle, which interfaces cannot have
                if (!m_Closures.TryGetValue(s_Base, out var s_Inherited))
                    Report.Add("Base", $"'{p_Class.Name}' inheriting '{s_Base.Name}' makes an inheritance cycle across games; the interface leaves that base out.");
                else if (s_Inherited.FirstOrDefault(p_Base => !IsBase(s_Deciding, p_Base)) is { } s_Disputed)
                    Report.Add("Base", $"'{p_Class.Name}' has the base '{s_Disputed.Name}' only in some of the games with both; the interface leaves '{s_Base.Name}' out.");
                else
                {
                    p_Class.Bases.Add(s_Base);
                    break;
                }
            }
        }

        Closure(p_Class);
    }

    /// <summary>Whether these games' classes have the base, in every game with one of its name.</summary>
    private static bool IsBase(IReadOnlyCollection<(GameModel Game, ClassType Class)> p_Classes, MergedClass p_Base) => p_Classes.All(p_Source =>
        p_Base.AllSources.All(p_Other => p_Other.Game != p_Source.Game) || p_Source.Game.Chain(p_Source.Class).Any(p_Own => p_Base.AllSources.Any(p_Other => p_Other.Class == p_Own)));
}
