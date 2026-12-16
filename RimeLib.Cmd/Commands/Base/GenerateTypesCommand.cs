using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.CodeGen.Emit;
using RimeLib.CodeGen.Schema;
using RimeLib.CodeGen.Shared;

namespace RimeLib.Cmd.Commands.Base
{
    /// <summary>
    /// Generates every game's types from the schemas in a folder: the shared interfaces and enums
    /// (<c>RimeLib.Serialization.Types/Generated</c>), and per game the project
    /// <c>RimeLib.Serialization.&lt;Game&gt;</c> next to the solution, one file per type in the style of the game's
    /// engine, implementing the interfaces. The interfaces are the union of all games, so every game is generated
    /// together. Projects are added to the solution and built, so the assemblies are in
    /// <c>bin/&lt;Configuration&gt;</c> with the rest of Rime. Hand-written members are read from
    /// <c>&lt;schemas&gt;/members/&lt;Game&gt;/&lt;Type&gt;.cs</c>, overrides from <c>&lt;schemas&gt;/overrides.json</c>;
    /// <c>&lt;schemas&gt;/conflicts.md</c> is written. See PLAN_MULTIGAME.md.
    /// </summary>
    [CommandDescription("Generates the shared interfaces and every game's types assembly from a schemas folder, adds them to the solution and builds them.")]
    public class GenerateTypesCommand : Command
    {
#if DEBUG
        private const string c_Configuration = "Debug";
#else
        private const string c_Configuration = "Release";
#endif

        [CommandArgument(Description = "The schemas folder, e.g. schemas (or one schema in it: all of the folder's are generated).")]
        public string? Schemas { get; set; }

        [CommandArgument(Description = "The folder holding the solution. Defaults to the nearest one above the schemas.", Optional = true)]
        public DirectoryInfo? Solution { get; set; }

        [CommandArgument(Description = "Whether to add the projects to the solution and build them. Defaults to true.", Optional = true)]
        public bool Build { get; set; } = true;

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Folder = Schemas == null ? null
                : Directory.Exists(Schemas) ? new DirectoryInfo(Schemas)
                : File.Exists(Schemas) ? new FileInfo(Schemas).Directory
                : null;

            if (s_Folder == null)
            {
                p_Writer.WriteLine("Usage: generate_types <schemas folder> [solution folder] [build]");
                return false;
            }

            var s_Solution = Solution ?? FindSolutionFolder(s_Folder);
            var s_SolutionFile = s_Solution?.GetFiles("*.sln").OrderBy(p_F => p_F.Name, StringComparer.Ordinal).FirstOrDefault();
            if (s_Solution == null || s_SolutionFile == null)
            {
                p_Writer.WriteLine("Could not find the solution: give its folder.");
                return false;
            }

            var s_Projects = new List<string>();
            try
            {
                var s_Schemas = s_Folder.GetFiles("*.json")
                    .Where(p_F => p_F.Name != SchemaOverrides.FileName)
                    .OrderBy(p_F => p_F.Name, StringComparer.Ordinal)
                    .Select(p_F => SchemaStore.Load(p_F.FullName))
                    .ToList();
                if (s_Schemas.Count == 0)
                {
                    p_Writer.WriteLine($"No schemas in {s_Folder.FullName}.");
                    return false;
                }

                var s_Model = SharedModel.Build(s_Schemas, SchemaOverrides.Load(Path.Combine(s_Folder.FullName, SchemaOverrides.FileName)));
                var s_Shared = GameProject.WriteShared(s_Model, s_Solution.FullName);
                p_Writer.WriteLine($"Generated {s_Model.Interfaces.Count} interfaces and {s_Model.Enums.Count} enums ({s_Shared} files) into {GameProject.TypesProject}.");

                foreach (var s_Schema in s_Schemas)
                {
                    var s_Members = TypeGenerator.LoadMembers(Path.Combine(s_Folder.FullName, "members", s_Schema.Game));
                    var s_Project = GameProject.Write(s_Schema, s_Model.For(s_Schema.Game), s_Solution.FullName, s_Members);
                    s_Projects.Add(s_Project);
                    p_Writer.WriteLine($"Generated {s_Schema.Types.Count} {s_Schema.Game} types ({s_Schema.Engine}) into {Path.GetDirectoryName(s_Project)}.");
                }

                var s_Report = Path.Combine(s_Folder.FullName, "conflicts.md");
                File.WriteAllText(s_Report, s_Model.ConflictsMarkdown());
                p_Writer.WriteLine($"{s_Model.Conflicts.Values.Sum(p_L => p_L.Count)} conflicts and notes written to {s_Report}.");
            }
            catch (Exception s_Exception) when (s_Exception is IOException or System.Text.Json.JsonException or InvalidDataException or NotSupportedException or InvalidOperationException)
            {
                p_Writer.WriteLine($"Could not generate the types: {s_Exception.Message}");
                return false;
            }

            if (!Build)
                return true;

            var s_Listed = File.ReadAllText(s_SolutionFile.FullName);
            foreach (var s_Project in s_Projects.Prepend(Path.Combine(s_Solution.FullName, GameProject.TypesProject, GameProject.TypesProject + ".csproj")))
            {
                var s_Relative = Path.GetRelativePath(s_Solution.FullName, s_Project);
                if (!s_Listed.Contains(Path.GetFileName(s_Project), StringComparison.Ordinal)
                    && !Run(p_Writer, s_Solution.FullName, "sln", s_SolutionFile.Name, "add", s_Relative))
                    return false;
            }

            foreach (var s_Project in s_Projects)
            {
                p_Writer.WriteLine($"Building {Path.GetFileNameWithoutExtension(s_Project)} ({c_Configuration})...");
                p_Writer.Flush();
                if (!Run(p_Writer, s_Solution.FullName, "build", Path.GetRelativePath(s_Solution.FullName, s_Project), "-c", c_Configuration,
                        $"-p:SolutionDir={s_Solution.FullName.TrimEnd(Path.DirectorySeparatorChar)}{Path.DirectorySeparatorChar}", "-v:q", "-nologo"))
                    return false;
            }

            return true;
        }

        private static DirectoryInfo? FindSolutionFolder(DirectoryInfo? p_From)
        {
            for (var s_Folder = p_From; s_Folder != null; s_Folder = s_Folder.Parent)
                if (s_Folder.GetFiles("*.sln").Length > 0)
                    return s_Folder;
            return null;
        }

        /// <summary>Runs the dotnet CLI; its output is shown when it fails.</summary>
        private static bool Run(TextWriter p_Writer, string p_Folder, params string[] p_Arguments)
        {
            var s_Start = new ProcessStartInfo("dotnet") { WorkingDirectory = p_Folder, RedirectStandardOutput = true, RedirectStandardError = true };
            foreach (var s_Argument in p_Arguments)
                s_Start.ArgumentList.Add(s_Argument);

            try
            {
                using var s_Process = Process.Start(s_Start)!;
                var s_Error = s_Process.StandardError.ReadToEndAsync();
                var s_Output = s_Process.StandardOutput.ReadToEnd();
                s_Process.WaitForExit();

                if (s_Process.ExitCode == 0)
                    return true;

                p_Writer.WriteLine($"dotnet {string.Join(' ', p_Arguments)} failed:");
                p_Writer.WriteLine(string.Join('\n', (s_Output + s_Error.Result).Split('\n').Where(p_L => p_L.Contains("error", StringComparison.OrdinalIgnoreCase)).Distinct().Take(30)));
                return false;
            }
            catch (System.ComponentModel.Win32Exception s_Exception)
            {
                p_Writer.WriteLine($"Could not run dotnet: {s_Exception.Message}");
                return false;
            }
        }
    }
}
