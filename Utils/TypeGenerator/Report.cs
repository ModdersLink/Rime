namespace TypeGenerator;

/// <summary>
/// Conflicts between (or inside) the game jsons.
/// </summary>
internal static class Report
{
    private static readonly SortedDictionary<string, int> s_Counts = new(StringComparer.Ordinal);

    public static bool Quiet { get; set; }

    public static void Add(string p_Category, string p_Message)
    {
        s_Counts[p_Category] = s_Counts.GetValueOrDefault(p_Category) + 1;

        if (!Quiet)
            Console.WriteLine($"[{p_Category}] {p_Message}");
    }

    public static void PrintSummary() =>
        Console.WriteLine($"Reported conflicts: {(s_Counts.Count == 0 ? "none" : string.Join(", ", s_Counts.Select(p_Count => $"{p_Count.Key} {p_Count.Value}")))}.");
}
