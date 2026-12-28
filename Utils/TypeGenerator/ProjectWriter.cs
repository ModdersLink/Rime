namespace TypeGenerator;

/// <summary>
/// Writes generated files as a C# project in its own folder.
/// </summary>
internal static class ProjectWriter
{
    /// <param name="p_Reference">Project next to it that it uses</param>
    public static async Task Write(string p_Directory, string p_Name, string p_Reference, GeneratedFiles p_Files)
    {
        var s_Project = Path.Combine(p_Directory, p_Name);
        var s_Generated = Path.Combine(s_Project, "Generated");

        // Types the game jsons no longer have must not stay behind
        if (Directory.Exists(s_Generated))
            Directory.Delete(s_Generated, true);

        await p_Files.Write(s_Generated);

        // CS0108: a game's field can be named like one it inherits; CS1591: generated members have no comments
        await File.WriteAllTextAsync(Path.Combine(s_Project, p_Name + ".csproj"), $"""
            <Project Sdk="Microsoft.NET.Sdk">

                <PropertyGroup>
                    <TargetFramework>net11.0</TargetFramework>
                    <Nullable>enable</Nullable>
                    <NoWarn>$(NoWarn);CS0108;CS1591</NoWarn>
                    <OutputPath>$(SolutionDir)\bin\$(Configuration)</OutputPath>
                    <AppendTargetFrameworkToOutputPath>false</AppendTargetFrameworkToOutputPath>
                    <AppendRuntimeIdentifierToOutputPath>false</AppendRuntimeIdentifierToOutputPath>
                    <Platforms>AnyCPU</Platforms>
                    <Configurations>Release;Debug</Configurations>
                </PropertyGroup>

                <ItemGroup>
                    <ProjectReference Include="..\{p_Reference}\{p_Reference}.csproj" />
                </ItemGroup>

            </Project>

            """);
    }
}
