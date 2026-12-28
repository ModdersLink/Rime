using System.Text.RegularExpressions;
using RimeLib.Terrain.Frostbite1_5;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite1_5;

/// <param name="Mask">Which of the masks of the combination says where the layer is, or -1 when its shader finds that out.</param>
public sealed record GroundLayer(string Name, int Mask);

/// <summary>
/// The layers of the combinations that cover the ground, from the names of their shaders. A name has the names of its layers
/// with a '_' between them, and these can have one themselves. What belongs together and which layers have masks is found with
/// the counts of layers and masks that each combination has.
/// </summary>
public static partial class GroundLayers
{
    /// <summary>Most solutions that are compared.</summary>
    private const int c_SolutionsMax = 4096;

    /// <summary>The layers of each combination, from the lowest, without the craters of explosions.</summary>
    public static List<GroundLayer[]> Of(IReadOnlyList<GroundCombination> p_Combinations)
    {
        var s_Names = Split(p_Combinations);
        var s_All = s_Names.SelectMany(p_N => p_N).Distinct().ToList();
        // A layer that is alone needs no mask.
        var s_Rows = s_Names.Zip(p_Combinations).Where(p_P => p_P.First.Length > 1).Select(p_P => (p_P.First.Select(p_N => s_All.IndexOf(p_N)).ToArray(), (int)p_P.Second.MaskCount)).ToList();
        var s_Masked = Solve(new bool?[s_All.Count], s_Rows, _ => 0) ?? throw Unknown();

        return s_Names.Select(p_Layers =>
        {
            var s_Mask = 0;
            return p_Layers.Select(p_Name => new GroundLayer(p_Name, p_Layers.Length > 1 && s_Masked[s_All.IndexOf(p_Name)] ? s_Mask++ : -1)).Where(p_L => !Craters().IsMatch(p_L.Name)).ToArray();
        }).ToList();
    }

    /// <summary>
    /// What grows on each layer. A combination has lists only for those of its layers on which something grows, without saying
    /// which these are: the layer of a list is in the combinations that have the list, and in no others.
    /// </summary>
    public static Dictionary<string, IReadOnlyList<GroundGrowth>> Grown(IReadOnlyList<GroundCombination> p_Combinations, IReadOnlyList<string[]> p_Layers)
    {
        var s_Grown = new Dictionary<string, IReadOnlyList<GroundGrowth>>();
        var s_Names = p_Layers.SelectMany(p_L => p_L).Distinct().ToList();
        var s_Lists = new List<IReadOnlyList<GroundGrowth>>();
        foreach (var s_List in p_Combinations.SelectMany(p_C => p_C.Growth).Where(p_G => p_G.Count > 0 && !s_Lists.Any(p_G.SequenceEqual)))
            s_Lists.Add(s_List);

        foreach (var s_List in s_Lists)
        {
            var s_Has = p_Combinations.Select(p_C => p_C.Growth.Any(p_G => p_G.SequenceEqual(s_List))).ToList();
            var s_Fitting = s_Names.Where(p_N => p_Layers.Zip(s_Has).All(p_P => p_P.First.Contains(p_N) == p_P.Second)).ToList();
            if (s_Fitting.FirstOrDefault(p_N => !s_Grown.ContainsKey(p_N)) is not { } s_Layer)
                throw new BuildException(BuildError.Unsupported, $"The layer of the ground on which {s_List[0].Mesh} grows cannot be told.");

            s_Grown[s_Layer] = s_List;
        }

        return s_Grown;
    }

    private static List<string[]> Split(IReadOnlyList<GroundCombination> p_Combinations)
    {
        // Two words that follow each other are always of the same layer, or never.
        var s_Words = p_Combinations.Select(p_C => p_C.Shader[(p_C.Shader.LastIndexOf('/') + 1)..].Split('_')).ToList();
        var s_Spelled = s_Words.SelectMany(p_W => p_W).Distinct().GroupBy(p_W => p_W.ToLowerInvariant()).ToDictionary(p_G => p_G.Key, p_G => p_G.First());
        var s_Pairs = new List<(string, string)>();
        var s_Rows = s_Words.Select((p_W, i) => (p_W.Zip(p_W.Skip(1), (p_A, p_B) =>
        {
            var s_Pair = (p_A.ToLowerInvariant(), p_B.ToLowerInvariant());
            if (!s_Pairs.Contains(s_Pair))
                s_Pairs.Add(s_Pair);
            return s_Pairs.IndexOf(s_Pair);
        }).ToArray(), p_Combinations[i].LayerCount - 1)).ToList();

        // Many names begin with the number of their level, and some end with a letter for how they are drawn.
        var s_Known = s_Pairs.Select(p_P => LevelNumber().IsMatch(p_P.Item1) || p_P.Item2.Length == 1 ? false : LevelNumber().IsMatch(p_P.Item2) || p_P.Item1.Length == 1 ? true : (bool?)null).ToArray();
        // Of several ways the one with the fewest layers is right.
        var s_Ends = Solve(s_Known, s_Rows, p_Ends => Names(p_Ends).SelectMany(p_N => p_N).Distinct().Count()) ?? throw Unknown();
        return Names(s_Ends);

        List<string[]> Names(bool[] p_Ends) => s_Words.Select((p_W, i) =>
        {
            var s_Layers = new List<string> { s_Spelled[p_W[0].ToLowerInvariant()] };
            foreach (var (s_At, s_Pair) in s_Rows[i].Item1.Index())
            {
                var s_Word = s_Spelled[p_W[s_At + 1].ToLowerInvariant()];
                if (p_Ends[s_Pair])
                    s_Layers.Add(s_Word);
                else
                    s_Layers[^1] += "_" + s_Word;
            }

            return s_Layers.ToArray();
        }).ToList();
    }

    /// <summary>
    /// Which of a number of things are so, when it is known of how many of each row. The cheapest solution, and the first of
    /// these, in which the later things are so rather than the earlier ones.
    /// </summary>
    private static bool[]? Solve(bool?[] p_Known, List<(int[] Things, int Count)> p_Rows, Func<bool[], int> p_Cost)
    {
        bool[]? s_Best = null;
        var (s_Cost, s_Solutions) = (int.MaxValue, 0);
        Try(p_Known);
        return s_Best;

        void Try(bool?[] p_State)
        {
            if (s_Solutions >= c_SolutionsMax || !Follow(p_State))
                return;

            var s_Open = Array.IndexOf(p_State, null);
            if (s_Open >= 0)
            {
                foreach (var s_Value in new[] { false, true })
                {
                    var s_Next = (bool?[])p_State.Clone();
                    s_Next[s_Open] = s_Value;
                    Try(s_Next);
                }

                return;
            }

            s_Solutions++;
            var s_Solution = p_State.Select(p_V => p_V!.Value).ToArray();
            if (p_Cost(s_Solution) is var s_New && s_New < s_Cost)
                (s_Best, s_Cost) = (s_Solution, s_New);
        }

        // Fills in what the rows leave no choice for. False when they contradict.
        bool Follow(bool?[] p_State)
        {
            for (var s_Changed = true; s_Changed;)
            {
                s_Changed = false;
                foreach (var (s_Things, s_Count) in p_Rows)
                {
                    var s_Missing = s_Count - s_Things.Count(i => p_State[i] == true);
                    var s_Open = s_Things.Where(i => p_State[i] == null).ToList();
                    if (s_Missing < 0 || s_Missing > s_Open.Count)
                        return false;
                    if (s_Open.Count == 0 || s_Missing != 0 && s_Missing != s_Open.Count)
                        continue;

                    s_Open.ForEach(i => p_State[i] = s_Missing > 0);
                    s_Changed = true;
                }
            }

            return true;
        }
    }

    private static BuildException Unknown() => new(BuildError.Unsupported, "The layers of the ground cannot be told from the names of its shaders.");

    [GeneratedRegex(@"^(dlc)?mp\d+$", RegexOptions.IgnoreCase)]
    private static partial Regex LevelNumber();

    [GeneratedRegex(@"(^|_)(destr\w*|dest|dst)(_|$)", RegexOptions.IgnoreCase)]
    private static partial Regex Craters();
}
