using System.Text;

namespace RimeLib.Editor.Assets;

/// <summary>The kinds of asset the asset browser lists.</summary>
[Flags]
public enum AssetKinds
{
    None = 0,
    Partition = 1,
    Resource = 2,
    Chunk = 4,
    All = Partition | Resource | Chunk,
}

/// <summary>
/// An asset browser search: plain words plus optional <c>key:value</c> filters, e.g.
/// <c>wall type:MeshSet path:levels/mp_subway game:bf4</c>.
/// <list type="bullet">
/// <item>Plain words must all appear in the asset's full name (path included), ignoring case.</item>
/// <item><c>kind:</c> partition (p, ebx), resource (res, r) or chunk (c).</item>
/// <item><c>type:</c> part of the resource type, e.g. <c>type:mesh</c> matches MeshSet.</item>
/// <item><c>path:</c> the start of the full name; a leading <c>/</c> is ignored.</item>
/// <item><c>game:</c> part of the game's name or alias. Searches every open game, not just the current one.</item>
/// <item><c>bundle:</c> part of the name of a bundle (or superbundle) that holds the asset.</item>
/// </list>
/// Several values of one key match any of them; different keys must all match. A leading <c>-</c>
/// excludes (<c>-wall</c>, <c>-type:texture</c>). Values with spaces go in quotes.
/// </summary>
public sealed class AssetQuery
{
    public static readonly IReadOnlyList<string> Keys = ["kind", "type", "path", "game", "bundle"];

    private AssetQuery()
    {
    }

    public IReadOnlyList<string> Words { get; private init; } = [];
    public IReadOnlyList<string> ExcludedWords { get; private init; } = [];

    /// <summary>The kinds the query allows: <see cref="AssetKinds.All"/> when it names none.</summary>
    public AssetKinds Kinds { get; private init; } = AssetKinds.All;

    public IReadOnlyList<string> Types { get; private init; } = [];
    public IReadOnlyList<string> ExcludedTypes { get; private init; } = [];
    public IReadOnlyList<string> Paths { get; private init; } = [];
    public IReadOnlyList<string> ExcludedPaths { get; private init; } = [];
    public IReadOnlyList<string> Games { get; private init; } = [];
    public IReadOnlyList<string> ExcludedGames { get; private init; } = [];
    public IReadOnlyList<string> Bundles { get; private init; } = [];
    public IReadOnlyList<string> ExcludedBundles { get; private init; } = [];

    /// <summary>Filters with an unknown key or kind; they are ignored, and shown to the user.</summary>
    public IReadOnlyList<string> Problems { get; private init; } = [];

    /// <summary>Whether the query names games, so it searches all of them.</summary>
    public bool HasGameFilter => Games.Count > 0 || ExcludedGames.Count > 0;

    /// <summary>Whether matching needs the asset's bundles (slower: it enumerates variants).</summary>
    public bool NeedsBundles => Bundles.Count > 0 || ExcludedBundles.Count > 0;

    public bool IsEmpty => Words.Count == 0 && ExcludedWords.Count == 0 && Kinds == AssetKinds.All &&
                           Types.Count == 0 && ExcludedTypes.Count == 0 && Paths.Count == 0 && ExcludedPaths.Count == 0 &&
                           !HasGameFilter && !NeedsBundles;

    public static AssetQuery Parse(string? p_Text)
    {
        List<string> s_Words = [], s_NotWords = [], s_Types = [], s_NotTypes = [], s_Paths = [], s_NotPaths = [];
        List<string> s_Games = [], s_NotGames = [], s_Bundles = [], s_NotBundles = [], s_Problems = [];
        var s_Kinds = AssetKinds.None;
        var s_NotKinds = AssetKinds.None;

        foreach (var s_Token in Tokenize(p_Text ?? ""))
        {
            if (s_Token.Key is null)
            {
                (s_Token.Negated ? s_NotWords : s_Words).Add(s_Token.Value);
                continue;
            }

            if (s_Token.Value.Length == 0)
                continue; // "type:" still being typed

            switch (s_Token.Key.ToLowerInvariant())
            {
                case "kind" when ParseKind(s_Token.Value) is { } s_Kind:
                    if (s_Token.Negated)
                        s_NotKinds |= s_Kind;
                    else
                        s_Kinds |= s_Kind;
                    break;
                case "kind":
                    s_Problems.Add($"{s_Token.Text}: kind is partition, resource or chunk");
                    break;
                case "type":
                    (s_Token.Negated ? s_NotTypes : s_Types).Add(s_Token.Value);
                    break;
                case "path":
                    (s_Token.Negated ? s_NotPaths : s_Paths).Add(s_Token.Value.TrimStart('/'));
                    break;
                case "game":
                    (s_Token.Negated ? s_NotGames : s_Games).Add(s_Token.Value);
                    break;
                case "bundle":
                    (s_Token.Negated ? s_NotBundles : s_Bundles).Add(s_Token.Value);
                    break;
                default:
                    s_Problems.Add($"{s_Token.Text}: unknown filter (use {string.Join(", ", Keys.Select(p_K => p_K + ":"))})");
                    break;
            }
        }

        return new AssetQuery
        {
            Words = s_Words,
            ExcludedWords = s_NotWords,
            Kinds = (s_Kinds == AssetKinds.None ? AssetKinds.All : s_Kinds) & ~s_NotKinds,
            Types = s_Types,
            ExcludedTypes = s_NotTypes,
            Paths = s_Paths,
            ExcludedPaths = s_NotPaths,
            Games = s_Games,
            ExcludedGames = s_NotGames,
            Bundles = s_Bundles,
            ExcludedBundles = s_NotBundles,
            Problems = s_Problems,
        };
    }

    /// <summary>Whether a game takes part, by its display name and alias.</summary>
    public bool MatchesGame(string p_Name, string p_Alias)
    {
        bool Hit(string p_Value) => Contains(p_Name, p_Value) || Contains(p_Alias, p_Value);
        return (Games.Count == 0 || Games.Any(Hit)) && !ExcludedGames.Any(Hit);
    }

    /// <summary>
    /// Whether an asset matches everything but its game and bundles (see <see cref="MatchesGame"/>
    /// and <see cref="MatchesBundles"/>).
    /// </summary>
    /// <param name="p_Type">The resource type's name; none for partitions (until their types are known) and chunks.</param>
    public bool Matches(AssetKinds p_Kind, string p_Name, string? p_Type)
    {
        if ((Kinds & p_Kind) == 0)
            return false;

        foreach (var s_Word in Words)
            if (!Contains(p_Name, s_Word))
                return false;
        foreach (var s_Word in ExcludedWords)
            if (Contains(p_Name, s_Word))
                return false;

        if (Types.Count > 0 && (p_Type is null || !Types.Any(p_T => Contains(p_Type, p_T))))
            return false;
        if (p_Type is not null && ExcludedTypes.Any(p_T => Contains(p_Type, p_T)))
            return false;

        if (Paths.Count > 0 && !Paths.Any(p_P => p_Name.StartsWith(p_P, StringComparison.OrdinalIgnoreCase)))
            return false;
        if (ExcludedPaths.Any(p_P => p_Name.StartsWith(p_P, StringComparison.OrdinalIgnoreCase)))
            return false;

        return true;
    }

    /// <summary>Whether the bundles (or superbundles) holding an asset pass the <c>bundle:</c> filters.</summary>
    public bool MatchesBundles(IEnumerable<string> p_Bundles)
    {
        if (!NeedsBundles)
            return true;

        var s_Any = Bundles.Count == 0;
        foreach (var s_Bundle in p_Bundles)
        {
            if (ExcludedBundles.Any(p_B => Contains(s_Bundle, p_B)))
                return false;
            s_Any |= Bundles.Any(p_B => Contains(s_Bundle, p_B));
        }

        return s_Any;
    }

    /// <summary>
    /// Rewrites a search so it allows exactly <paramref name="p_Kinds"/>: its <c>kind:</c> filters are
    /// replaced, the rest kept as typed. All kinds means no <c>kind:</c> filter at all.
    /// </summary>
    public static string WithKinds(string? p_Text, AssetKinds p_Kinds)
    {
        var s_Parts = Tokenize(p_Text ?? "")
            .Where(p_T => !string.Equals(p_T.Key, "kind", StringComparison.OrdinalIgnoreCase))
            .Select(p_T => p_T.Text)
            .ToList();

        if ((p_Kinds & AssetKinds.All) != AssetKinds.All)
        {
            if (p_Kinds.HasFlag(AssetKinds.Partition))
                s_Parts.Add("kind:partition");
            if (p_Kinds.HasFlag(AssetKinds.Resource))
                s_Parts.Add("kind:resource");
            if (p_Kinds.HasFlag(AssetKinds.Chunk))
                s_Parts.Add("kind:chunk");
            if ((p_Kinds & AssetKinds.All) == AssetKinds.None)
                s_Parts.Add("-kind:partition -kind:resource -kind:chunk");
        }

        return string.Join(' ', s_Parts);
    }

    private static AssetKinds? ParseKind(string p_Value) => p_Value.ToLowerInvariant() switch
    {
        "partition" or "partitions" or "p" or "ebx" => AssetKinds.Partition,
        "resource" or "resources" or "res" or "r" => AssetKinds.Resource,
        "chunk" or "chunks" or "c" => AssetKinds.Chunk,
        _ => null,
    };

    private static bool Contains(string p_Text, string p_Value) => p_Text.Contains(p_Value, StringComparison.OrdinalIgnoreCase);

    private readonly record struct Token(string Text, string? Key, string Value, bool Negated);

    /// <summary>
    /// Splits on spaces outside quotes. <c>-key:"a b"</c> → negated, key, value <c>a b</c>.
    /// A word whose colon isn't followed by anything that looks like a key (e.g. a lone <c>:</c>) is a plain word.
    /// </summary>
    private static IEnumerable<Token> Tokenize(string p_Text)
    {
        var i = 0;
        while (i < p_Text.Length)
        {
            if (char.IsWhiteSpace(p_Text[i]))
            {
                i++;
                continue;
            }

            var s_Start = i;
            var s_Raw = new StringBuilder();
            var s_Quoted = false;
            while (i < p_Text.Length && (s_Quoted || !char.IsWhiteSpace(p_Text[i])))
            {
                if (p_Text[i] == '"')
                    s_Quoted = !s_Quoted;
                else
                    s_Raw.Append(p_Text[i]);
                i++;
            }

            var s_Text = p_Text[s_Start..i];
            var s_Body = s_Raw.ToString();
            var s_Negated = s_Body.Length > 1 && s_Body[0] == '-';
            if (s_Negated)
                s_Body = s_Body[1..];

            // A key is letters before the first colon, outside quotes.
            var s_Colon = s_Text.IndexOf(':');
            var s_Quote = s_Text.IndexOf('"');
            if (s_Colon > 0 && (s_Quote < 0 || s_Colon < s_Quote))
            {
                var s_Key = s_Text[(s_Text[0] == '-' ? 1 : 0)..s_Colon];
                if (s_Key.Length > 0 && s_Key.All(char.IsLetter))
                {
                    yield return new Token(s_Text, s_Key, s_Body[(s_Key.Length + 1)..], s_Negated);
                    continue;
                }
            }

            if (s_Body.Length > 0)
                yield return new Token(s_Text, null, s_Body, s_Negated);
        }
    }
}
