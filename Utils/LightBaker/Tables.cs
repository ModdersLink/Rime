using System.Globalization;

namespace LightBaker;

/// <summary>Reads the files of the folder Tables, which are inside the program.</summary>
public static class Tables
{
    public static IEnumerable<float[]> ReadNumbers(string p_Name) =>
        ReadLines(p_Name).Select(p_Line => Array.ConvertAll(p_Line.Split(' ', StringSplitOptions.RemoveEmptyEntries), p_Number => float.Parse(p_Number, CultureInfo.InvariantCulture)));

    /// <summary>The lines without the comments.</summary>
    public static IEnumerable<string> ReadLines(string p_Name)
    {
        using var s_In = new StreamReader(typeof(Tables).Assembly.GetManifestResourceStream(p_Name)!);
        while (s_In.ReadLine() is { } s_Line)
        {
            if (!s_Line.StartsWith('#'))
                yield return s_Line;
        }
    }
}
