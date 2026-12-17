using RimeLib.CodeGen.Schema;
using RimeLib.CodeGen.Shared;

namespace RimeLib.CodeGen.Emit;

/// <summary>
/// Generates every game's types from the schemas in a folder into an output folder: the shared interfaces and enums
/// (<c>RimeLib.Serialization.Types/Generated</c>) and per game the project <c>RimeLib.Serialization.&lt;Game&gt;</c>. The
/// interfaces are the union of all games, so every game is generated together. Hand-written members come from
/// <c>&lt;schemas&gt;/members/&lt;Game&gt;/&lt;Type&gt;.cs</c>, overrides from <c>&lt;schemas&gt;/overrides.json</c>; the report is written
/// to <c>&lt;schemas&gt;/conflicts.md</c>. Only files are written: nothing is built or added to a solution, and nothing
/// generated is needed to run it, so it is what makes the first <c>Generated/</c> folder (PLAN_MULTIGAME.md).
/// </summary>
public static class TypesGeneration
{
    /// <summary>Generates into <paramref name="p_Output"/>, reporting each step to <paramref name="p_Log"/>.</summary>
    /// <exception cref="InvalidDataException">The folder holds no schemas.</exception>
    public static void Run(string p_Schemas, string p_Output, TextWriter p_Log)
    {
        var s_Schemas = Directory.GetFiles(p_Schemas, "*.json")
            .Where(p_F => Path.GetFileName(p_F) != SchemaOverrides.FileName)
            .OrderBy(p_F => Path.GetFileName(p_F), StringComparer.Ordinal)
            .Select(SchemaStore.Load)
            .ToList();
        if (s_Schemas.Count == 0)
            throw new InvalidDataException($"No schemas in {p_Schemas}.");

        Directory.CreateDirectory(p_Output);
        var s_Model = SharedModel.Build(s_Schemas, SchemaOverrides.Load(Path.Combine(p_Schemas, SchemaOverrides.FileName)));
        var s_Shared = GameProject.WriteShared(s_Model, p_Output);
        p_Log.WriteLine($"Generated {s_Model.Interfaces.Count} interfaces and {s_Model.Enums.Count} enums ({s_Shared} files) into " +
                        $"{Path.Combine(p_Output, GameProject.TypesProject, "Generated")}.");

        foreach (var s_Schema in s_Schemas)
        {
            var s_Members = TypeGenerator.LoadMembers(Path.Combine(p_Schemas, "members", s_Schema.Game));
            var s_Project = GameProject.Write(s_Schema, s_Model.For(s_Schema.Game), p_Output, s_Members);
            p_Log.WriteLine($"Generated {s_Schema.Types.Count} {s_Schema.Game} types ({s_Schema.Engine}) into {Path.GetDirectoryName(s_Project)}.");
        }

        var s_Report = Path.Combine(p_Schemas, "conflicts.md");
        File.WriteAllText(s_Report, s_Model.ConflictsMarkdown());
        p_Log.WriteLine($"{s_Model.Conflicts.Values.Sum(p_L => p_L.Count)} conflicts and notes written to {s_Report}.");
        p_Log.WriteLine("Copy them next to the solution (Generated over RimeLib.Serialization.Types/Generated), then build there.");
    }
}
