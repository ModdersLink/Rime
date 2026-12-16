using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using RimeLib.CodeGen.Emit;
using RimeLib.CodeGen.Extraction;
using RimeLib.CodeGen.Schema;
using Xunit;

namespace RimeLib.Tests.CodeGen;

/// <summary>
/// The phase 1 acceptance check of PLAN_MULTIGAME.md: a schema reflected from the compiled engine types
/// regenerates today's <c>fb/</c> folders, so the emitters reproduce fbc's output. The checked-in schemas
/// no longer describe those types: they carry the file layout (phase 2). Remove with the <c>fb/</c> folders (phase 4).
/// </summary>
public partial class GeneratedTypesRoundTripTest
{
    /// <summary>
    /// Warsaw files whose only difference is blank lines: fbc's output for these two Core math types was
    /// adjusted by hand.
    /// </summary>
    private static readonly HashSet<string> s_BlankLineOnly = ["AxisAlignedBox.cs", "LinearTransform.cs"];

    [Theory]
    [InlineData("Venice", "Frostbite2_0", false)]
    [InlineData("Warsaw", "Frostbite2013_2", true)]
    public void ReflectedSchemaRegeneratesTheGeneratedFolder(string p_Game, string p_Engine, bool p_Warsaw)
    {
        var s_Root = RepositoryRoot();
        var s_Project = "RimeLib.Serialization." + p_Engine;
        var s_Schema = ReflectionSchemaExtractor.Extract(Assembly.Load(s_Project), p_Game, p_Engine, p_RecordDefaults: p_Warsaw);
        var s_Members = TypeGenerator.LoadMembers(Path.Combine(s_Root, "schemas", "members", p_Game));
        var s_Folder = Path.Combine(s_Root, s_Project, "fb");

        var s_Generated = TypeGenerator.EmitAll(s_Schema, s_Members).ToDictionary(p_F => p_F.Path, p_F => p_F.Text);
        var s_Existing = Directory.GetFiles(s_Folder, "*.cs").Select(Path.GetFileName).ToHashSet();

        Assert.Equal(s_Existing.Order(), s_Generated.Keys.Order());

        var s_Different = new List<string>();
        foreach (var (s_File, s_Text) in s_Generated)
        {
            var s_Original = File.ReadAllText(Path.Combine(s_Folder, s_File));
            if (s_Original == s_Text)
                continue;

            // fbc ordered a Warsaw file's `using fb.*` lines by the executable's field order, which the
            // compiled types don't keep, and some files carry usings nothing in them needs. Neither changes
            // the code; what's generated must still be a subset.
            if (p_Warsaw)
            {
                var (s_OriginalBody, s_OriginalUsings) = SplitUsings(s_Original);
                var (s_Body, s_Usings) = SplitUsings(s_Text);

                if (s_Usings.IsSubsetOf(s_OriginalUsings) && (s_OriginalBody == s_Body ||
                    (s_BlankLineOnly.Contains(s_File) && BlankLines().Replace(s_OriginalBody, "") == BlankLines().Replace(s_Body, ""))))
                    continue;
            }

            s_Different.Add(s_File);
        }

        Assert.True(s_Different.Count == 0, $"{s_Different.Count} files differ, e.g. {string.Join(", ", s_Different.Take(10))}");
    }

    private static (string Body, HashSet<string> Usings) SplitUsings(string p_Text) =>
        (FbUsing().Replace(p_Text, ""), FbUsing().Matches(p_Text).Select(p_M => p_M.Value).ToHashSet());

    private static string RepositoryRoot()
    {
        for (var s_Directory = new DirectoryInfo(AppContext.BaseDirectory); s_Directory != null; s_Directory = s_Directory.Parent)
        {
            if (File.Exists(Path.Combine(s_Directory.FullName, "RimeLibLite.sln")))
                return s_Directory.FullName;
        }

        throw new DirectoryNotFoundException("Could not find the repository root (RimeLibLite.sln) above the test binaries.");
    }

    [GeneratedRegex(@"^using fb\.\w+;\n", RegexOptions.Multiline)]
    private static partial Regex FbUsing();

    [GeneratedRegex(@"^[ \t]*\n", RegexOptions.Multiline)]
    private static partial Regex BlankLines();
}
