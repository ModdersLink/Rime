using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using Xunit;

namespace RimeLib.Tests.CodeGen;

/// <summary>
/// The enums the resource projects decode from binary resource data are hand-written in each, in the
/// engine's numbering (PLAN_MULTIGAME.md, phase 5): the shared enums number members their own way, and
/// Hardline's schema lacks some of them. Each must match a game of its engine member for member: BF3's
/// for Frostbite 2.0, BF4's for 2013.2.
/// </summary>
public class ResourceEnumsTest
{
    public static TheoryData<string, string> Enums()
    {
        var s_Data = new TheoryData<string, string>();
        foreach (var (s_Assembly, s_Game) in s_Projects)
        {
            foreach (var s_Enum in ResourceEnums(s_Assembly))
                s_Data.Add(s_Enum.AssemblyQualifiedName!, s_Game);
        }

        return s_Data;
    }

    private static readonly (Assembly Assembly, string Game)[] s_Projects =
    [
        (typeof(RimeLib.Mesh.Frostbite2_0.MeshType).Assembly, "Venice"),
        (typeof(RimeLib.Shader.Frostbite2_0.ShaderValueType).Assembly, "Venice"),
        (typeof(RimeLib.Animation.Frostbite2_0.AntPackagingType).Assembly, "Venice"),
        (typeof(RimeLib.Mesh.Frostbite2013_2.MeshType).Assembly, "Warsaw"),
    ];

    /// <summary>A project's resource enums: those in its root namespace, where they're kept.</summary>
    private static IEnumerable<Type> ResourceEnums(Assembly p_Assembly) =>
        p_Assembly.GetTypes().Where(p_T => p_T.IsEnum && p_T.IsPublic && p_T.Namespace == p_Assembly.GetName().Name);

    [Fact]
    public void EveryResourceProjectHasItsEnums()
    {
        foreach (var (s_Assembly, _) in s_Projects)
            Assert.NotEmpty(ResourceEnums(s_Assembly));
    }

    [Theory]
    [MemberData(nameof(Enums))]
    public void AResourceEnum_NumbersItsMembersAsItsEnginesGameDoes(string p_Enum, string p_Game)
    {
        var s_Enum = Type.GetType(p_Enum, throwOnError: true)!;
        var s_Schema = SchemaMembers(p_Game, s_Enum.Name);

        var s_Own = Enum.GetNames(s_Enum).ToDictionary(p_N => p_N, p_N => Convert.ToInt64(Enum.Parse(s_Enum, p_N)));
        Assert.Equal(s_Schema.OrderBy(p_M => p_M.Key), s_Own.OrderBy(p_M => p_M.Key));
    }

    private static Dictionary<string, long> SchemaMembers(string p_Game, string p_Enum)
    {
        using var s_Document = JsonDocument.Parse(File.ReadAllText(Path.Combine(RepositoryRoot(), "schemas", p_Game + ".json")));
        var s_Type = s_Document.RootElement.GetProperty("types").EnumerateArray()
            .FirstOrDefault(p_T => p_T.GetProperty("name").GetString() == p_Enum);
        Assert.True(s_Type.ValueKind == JsonValueKind.Object, $"{p_Game}'s schema has no enum {p_Enum}.");

        return s_Type.GetProperty("members").EnumerateArray()
            .ToDictionary(p_M => p_M.GetProperty("name").GetString()!, p_M => p_M.GetProperty("value").GetInt64());
    }

    private static string RepositoryRoot()
    {
        for (var s_Directory = new DirectoryInfo(AppContext.BaseDirectory); s_Directory != null; s_Directory = s_Directory.Parent)
        {
            if (File.Exists(Path.Combine(s_Directory.FullName, "RimeLibLite.sln")))
                return s_Directory.FullName;
        }

        throw new DirectoryNotFoundException("Could not find the repository root (RimeLibLite.sln) above the test binaries.");
    }
}
