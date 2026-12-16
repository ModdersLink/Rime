using System.Text;

namespace RimeLib.CodeGen.Schema;

/// <summary>One type's differences between two schemas.</summary>
public sealed record TypeDifference(string Type, IReadOnlyList<string> Changes);

/// <summary>The layout differences between two schemas: types, bases, sizes, fields and enum members. Defaults and modules are ignored.</summary>
public sealed class SchemaComparison
{
    public required string Left { get; init; }
    public required string Right { get; init; }
    public List<string> OnlyLeft { get; } = [];
    public List<string> OnlyRight { get; } = [];
    public List<TypeDifference> Changed { get; } = [];
    public int Same { get; set; }

    /// <summary>A Markdown report.</summary>
    public string ToMarkdown(int p_MaxTypes = int.MaxValue)
    {
        var s_Text = new StringBuilder();
        s_Text.Append($"# {Left} vs {Right}\n\n");
        s_Text.Append($"| | Types |\n|---|---|\n| Same layout | {Same} |\n| Different | {Changed.Count} |\n");
        s_Text.Append($"| Only in {Left} | {OnlyLeft.Count} |\n| Only in {Right} | {OnlyRight.Count} |\n\n");

        s_Text.Append($"## Different ({Changed.Count})\n\n");
        foreach (var s_Type in Changed.Take(p_MaxTypes))
        {
            s_Text.Append($"- **{s_Type.Type}**\n");
            foreach (var s_Change in s_Type.Changes)
                s_Text.Append($"  - {s_Change}\n");
        }

        if (Changed.Count > p_MaxTypes)
            s_Text.Append($"- ... {Changed.Count - p_MaxTypes} more\n");

        Section($"Only in {Left}", OnlyLeft);
        Section($"Only in {Right}", OnlyRight);
        return s_Text.ToString();

        void Section(string p_Title, List<string> p_Names)
        {
            s_Text.Append($"\n## {p_Title} ({p_Names.Count})\n\n");
            foreach (var s_Name in p_Names.Take(p_MaxTypes))
                s_Text.Append($"- {s_Name}\n");
            if (p_Names.Count > p_MaxTypes)
                s_Text.Append($"- ... {p_Names.Count - p_MaxTypes} more\n");
        }
    }
}

public static class SchemaComparer
{
    public static SchemaComparison Compare(GameSchema p_Left, GameSchema p_Right)
    {
        var s_Left = p_Left.Types.ToDictionary(p_T => p_T.Name, StringComparer.Ordinal);
        var s_Right = p_Right.Types.ToDictionary(p_T => p_T.Name, StringComparer.Ordinal);
        var s_Result = new SchemaComparison { Left = p_Left.Game, Right = p_Right.Game };

        foreach (var s_Name in s_Left.Keys.Order(StringComparer.Ordinal))
        {
            if (!s_Right.TryGetValue(s_Name, out var s_Other))
            {
                s_Result.OnlyLeft.Add(s_Name);
                continue;
            }

            var s_Changes = Differences(s_Left[s_Name], s_Other);
            if (s_Changes.Count == 0)
                s_Result.Same++;
            else
                s_Result.Changed.Add(new TypeDifference(s_Name, s_Changes));
        }

        s_Result.OnlyRight.AddRange(s_Right.Keys.Where(p_N => !s_Left.ContainsKey(p_N)).Order(StringComparer.Ordinal));
        return s_Result;
    }

    private static List<string> Differences(TypeSchema p_A, TypeSchema p_B)
    {
        var s_Changes = new List<string>();

        if (p_A.Kind != p_B.Kind)
            s_Changes.Add($"kind {p_A.Kind} → {p_B.Kind}");
        if (p_A.Base != p_B.Base)
            s_Changes.Add($"base {p_A.Base ?? "none"} → {p_B.Base ?? "none"}");
        if (p_A.Size != p_B.Size)
            s_Changes.Add($"size {p_A.Size} → {p_B.Size}");
        if (p_A.Alignment != p_B.Alignment)
            s_Changes.Add($"alignment {p_A.Alignment} → {p_B.Alignment}");

        var s_FieldsA = (p_A.Fields ?? []).ToDictionary(p_F => p_F.Name, StringComparer.Ordinal);
        var s_FieldsB = (p_B.Fields ?? []).ToDictionary(p_F => p_F.Name, StringComparer.Ordinal);

        foreach (var s_A in p_A.Fields ?? [])
        {
            if (!s_FieldsB.TryGetValue(s_A.Name, out var s_B))
            {
                s_Changes.Add($"field {s_A.Name} removed");
                continue;
            }

            var s_TypeA = s_A.Array ? $"{s_A.Type}[]" : s_A.Type;
            var s_TypeB = s_B.Array ? $"{s_B.Type}[]" : s_B.Type;
            if (s_TypeA != s_TypeB)
                s_Changes.Add($"field {s_A.Name}: type {s_TypeA} → {s_TypeB}");
            if (s_A.Offset != s_B.Offset)
                s_Changes.Add($"field {s_A.Name}: offset 0x{s_A.Offset:x} → 0x{s_B.Offset:x}");

            var s_FlagsA = string.Join(", ", s_A.Flags ?? []);
            var s_FlagsB = string.Join(", ", s_B.Flags ?? []);
            if (s_FlagsA != s_FlagsB)
                s_Changes.Add($"field {s_A.Name}: flags [{s_FlagsA}] → [{s_FlagsB}]");
        }

        foreach (var s_B in p_B.Fields ?? [])
            if (!s_FieldsA.ContainsKey(s_B.Name))
                s_Changes.Add($"field {s_B.Name} added ({(s_B.Array ? s_B.Type + "[]" : s_B.Type)} at 0x{s_B.Offset:x})");

        var s_MembersA = (p_A.Members ?? []).ToDictionary(p_M => p_M.Name, p_M => p_M.Value, StringComparer.Ordinal);
        var s_MembersB = (p_B.Members ?? []).ToDictionary(p_M => p_M.Name, p_M => p_M.Value, StringComparer.Ordinal);

        foreach (var (s_Name, s_Value) in s_MembersA)
        {
            if (!s_MembersB.TryGetValue(s_Name, out var s_Other))
                s_Changes.Add($"member {s_Name} removed");
            else if (s_Other != s_Value)
                s_Changes.Add($"member {s_Name}: {s_Value} → {s_Other}");
        }

        foreach (var (s_Name, s_Value) in s_MembersB)
            if (!s_MembersA.ContainsKey(s_Name))
                s_Changes.Add($"member {s_Name} added ({s_Value})");

        return s_Changes;
    }
}
