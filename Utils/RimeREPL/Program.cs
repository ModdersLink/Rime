using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using CommandLine;
using RimeLib.Cmd;
using RimeLib.Cmd.Contexts;

namespace Rime.Utils.RimeREPL
{
    class Program
    {
        public class Options
        {
            [Option('q', "quiet", Required = false, Default = false, HelpText = "Suppress console output.")]
            public bool Quiet { get; set; } = false;

            [Value(0, MetaName = "commands file", Required = false, HelpText = "A text file containing commands to be executed, one in each line.")]
            public string? CommandsFile { get; set; }

            [Value(1, MetaName = "values", Required = false, HelpText = "What %NAME% stands for in the commands file, as NAME=value. A name not given here is taken from the environment.")]
            public IEnumerable<string> Values { get; set; } = Array.Empty<string>();
        }

        public static bool Quiet { get; private set; }

        static void Main(string[] p_Args)
        {
            // EngineInterfaceRegistry finds the support assemblies by scanning the AppDomain, but
            // nothing references them, so without loading them here they never appear and their
            // commands go missing.
            foreach (var s_Dll in Directory.GetFiles(AppContext.BaseDirectory, "RimeLib.*.dll"))
            {
                try
                {
                    Assembly.LoadFrom(s_Dll);
                }
                catch (Exception s_Exception)
                {
                    Console.Error.WriteLine($"Could not load {Path.GetFileName(s_Dll)}: {s_Exception.Message}");
                }
            }

            Parser.Default.ParseArguments<Options>(p_Args).WithParsed(p_Options =>
            {
                Quiet = p_Options.Quiet;

                if (p_Options.CommandsFile != null)
                {
                    Environment.ExitCode = ProcessCommandsFromFile(p_Options.CommandsFile, p_Options.Values) ? 0 : 1;
                    return;
                }

                // Piped stdin (scripts, tools, a FIFO for a long-lived session): the interactive
                // REPL needs a real console for ReadKey, so read plain lines instead.
                if (Console.IsInputRedirected)
                {
                    ProcessCommands(ReadStdinLines(), false);
                    return;
                }

                var s_REPL = new REPL();
                s_REPL.Process();
            }).WithNotParsed(p_Err => { Environment.Exit(1); });
        }

        /// <summary>
        /// Runs a commands file: a build someone starts and walks away from, so the first command that fails
        /// stops it. Going on would write a level that is missing what the command was to add.
        /// </summary>
        private static bool ProcessCommandsFromFile(string p_CommandsFile, IEnumerable<string> p_Values)
        {
            if (!File.Exists(p_CommandsFile))
            {
                Console.WriteLine($"There is no commands file '{p_CommandsFile}'.");
                return false;
            }

            var s_Values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var s_Value in p_Values)
            {
                var s_Split = s_Value.IndexOf('=');
                if (s_Split <= 0)
                {
                    Console.WriteLine($"'{s_Value}' is not NAME=value.");
                    return false;
                }

                s_Values[s_Value[..s_Split]] = s_Value[(s_Split + 1)..];
            }

            // All of them before the first command: a build that stops at its last line for a name is an hour lost.
            var s_Lines = File.ReadAllLines(p_CommandsFile);
            var s_Missing = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < s_Lines.Length; i++)
            {
                if (IsCommand(s_Lines[i].Trim()))
                    s_Lines[i] = Fill(s_Lines[i], s_Values, s_Missing);
            }

            if (s_Missing.Count > 0)
            {
                Console.WriteLine($"{p_CommandsFile} needs values for: {string.Join(", ", s_Missing)}. Give them as NAME=value after the file's name.");
                return false;
            }

            return ProcessCommands(s_Lines, true);
        }

        /// <summary>A line with each %NAME% replaced by its value; the names without one are added to the missing.</summary>
        private static string Fill(string p_Line, IReadOnlyDictionary<string, string> p_Values, ISet<string> p_Missing) =>
            Regex.Replace(p_Line, "%([A-Za-z_][A-Za-z0-9_]*)%", p_Match =>
            {
                var s_Name = p_Match.Groups[1].Value;
                if ((p_Values.GetValueOrDefault(s_Name) ?? Environment.GetEnvironmentVariable(s_Name)) is { Length: > 0 } s_Value)
                    return s_Value;

                p_Missing.Add(s_Name);
                return p_Match.Value;
            });

        private static IEnumerable<string> ReadStdinLines()
        {
            string? s_Line;
            while ((s_Line = Console.In.ReadLine()) != null)
                yield return s_Line;
        }

        private static bool IsCommand(string p_Line) => p_Line.Length > 0 && !p_Line.StartsWith('#');

        /// <summary>
        /// Runs commands one after another, with what a reader of the output needs to tell them apart. False
        /// when one failed and p_StopOnFailure ended the run there.
        /// </summary>
        private static bool ProcessCommands(IEnumerable<string> p_Lines, bool p_StopOnFailure)
        {
            var s_Output = Quiet ? TextWriter.Null : Console.Out;
            var s_StartingContext = new BaseContext();
            ExecutionContext? s_Context = s_StartingContext;
            var s_DropToRepl = false;

            foreach (var s_RawLine in p_Lines)
            {
                var s_Line = s_RawLine.Trim();

                if (!IsCommand(s_Line))
                    continue;

                if (p_StopOnFailure && s_Line == "DROP")
                {
                    s_DropToRepl = true;
                    continue;
                }

                // Echo the command and mark where its output ends, so a caller reading the
                // output stream can tell which output belongs to which command.
                s_Output.WriteLine($"> {s_Line}");
                var s_Started = System.Diagnostics.Stopwatch.StartNew();
                var s_Done = false;

                try
                {
                    s_Done = s_Context!.ProcessCommand(s_Line, s_Output, out s_Context);
                }
                catch (Exception s_Exception)
                {
                    s_Output.WriteLine($"[error] {s_Exception}");
                }

                if (!s_Done)
                    s_Output.WriteLine("[failed]");
                s_Output.WriteLine($"[time] {s_Started.Elapsed.TotalSeconds:0.0}s");
                s_Output.WriteLine("<<< done");
                s_Output.Flush();

                if (!s_Done && p_StopOnFailure)
                {
                    Console.Error.WriteLine($"Stopped: this command failed, see above: {s_Line}");
                    return false;
                }

                // A null context means the base context was asked to exit.
                if (s_Context == null)
                    return true;
            }

            if (s_DropToRepl)
                new REPL(s_StartingContext).Process();

            return true;
        }
    }
}
