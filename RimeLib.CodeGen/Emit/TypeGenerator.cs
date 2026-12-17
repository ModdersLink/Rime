using System.Text;
using RimeLib.CodeGen.Schema;
using RimeLib.CodeGen.Shared;

namespace RimeLib.CodeGen.Emit;

/// <summary>Writes a game's <c>fb.*</c> classes from its schema, one file per type.</summary>
public static class TypeGenerator
{
    /// <param name="p_Shared">The game's side of the shared interfaces; null emits classes without them, as fbc did.</param>
    public static TypeEmitter CreateEmitter(GameSchema p_Schema, IReadOnlyDictionary<string, string>? p_Members = null, GameView? p_Shared = null) => p_Schema.Engine switch
    {
        "Frostbite2_0" => new Fb2_0Emitter(p_Schema, p_Members, p_Shared),
        "Frostbite2013_2" => new Fb2013_2Emitter(p_Schema, p_Members, p_Shared),
        _ => throw new NotSupportedException($"No type emitter for engine {p_Schema.Engine}."),
    };

    /// <summary>
    /// Hand-written members for a game's types: <c>&lt;directory&gt;/&lt;Type&gt;.cs</c>, each inserted
    /// verbatim at the end of that type's class body. Empty when the directory doesn't exist.
    /// </summary>
    public static Dictionary<string, string> LoadMembers(string? p_Directory)
    {
        var s_Members = new Dictionary<string, string>(StringComparer.Ordinal);
        if (p_Directory == null || !Directory.Exists(p_Directory))
            return s_Members;

        foreach (var s_File in Directory.EnumerateFiles(p_Directory, "*.cs"))
            s_Members[Path.GetFileNameWithoutExtension(s_File).Replace("__", "::")] = File.ReadAllText(s_File).ReplaceLineEndings("\n");

        return s_Members;
    }

    /// <summary>Every type's file, in schema order.</summary>
    public static IEnumerable<(string Path, string Text)> EmitAll(GameSchema p_Schema, IReadOnlyDictionary<string, string>? p_Members = null, GameView? p_Shared = null)
    {
        var s_Emitter = CreateEmitter(p_Schema, p_Members, p_Shared);
        // With interfaces, the math types are the Types project's shared classes, not the game's.
        return p_Schema.Types.Where(p_T => p_Shared == null || !SharedModel.MathTypes.Contains(p_T.Name)).Select(s_Emitter.Emit);
    }

    /// <summary>Writes every type's file into <paramref name="p_Directory"/>; returns how many.</summary>
    public static int Generate(GameSchema p_Schema, string p_Directory, IReadOnlyDictionary<string, string>? p_Members = null, GameView? p_Shared = null)
    {
        Directory.CreateDirectory(p_Directory);
        var s_Count = 0;

        foreach (var (s_Path, s_Text) in EmitAll(p_Schema, p_Members, p_Shared))
        {
            File.WriteAllText(Path.Combine(p_Directory, s_Path), s_Text, new UTF8Encoding(false));
            s_Count++;
        }

        return s_Count;
    }
}
