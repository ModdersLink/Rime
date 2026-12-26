using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using CommandLine;
using RimeLib;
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

            [Option("json", Required = false, Default = false, HelpText = "Read one JSON request per line from standard input and write one JSON reply per line to standard output, after lines with its progress if the request has \"progress\": true.")]
            public bool Json { get; set; } = false;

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

            GarbageLimit.Start();

            Parser.Default.ParseArguments<Options>(p_Args).WithParsed(p_Options =>
            {
                Quiet = p_Options.Quiet;

                if (p_Options.Json)
                {
                    if (p_Options.CommandsFile != null)
                    {
                        Console.Error.WriteLine("--json reads requests from standard input and does not take a commands file.");
                        Environment.Exit(1);
                    }

                    ProcessJsonRequests();
                    return;
                }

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
                if (!IsCommand(s_Lines[i].Trim()))
                    continue;

                s_Lines[i] = Fill(s_Lines[i], s_Values, s_Missing);

                // "let NAME value" names a value for the lines below it; one given on the command line wins.
                if (Regex.Match(s_Lines[i].Trim(), "^let ([A-Za-z_][A-Za-z0-9_]*) (.+)$") is { Success: true } s_Let)
                {
                    s_Values.TryAdd(s_Let.Groups[1].Value, s_Let.Groups[2].Value);
                    s_Lines[i] = "";
                }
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

        // The replies never end up in HTML, so keep quotes, '<' and non-ASCII paths readable.
        private static readonly JsonSerializerOptions s_ReplyOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        private sealed class Reply
        {
            [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
            public JsonElement? Id { get; init; }

            public bool Ok { get; init; }

            public string? Report { get; init; }
            public BuildError? Error { get; init; }
        }

        /// <summary>A line before the reply of a request with "progress": true.</summary>
        private sealed record ProgressLine(JsonElement Id, ProgressState Progress);

        /// <param name="Percent">From 0 to 100, and never less than in the line before.</param>
        /// <param name="Step">What is being done, for a person to read.</param>
        private sealed record ProgressState(int Percent, string Step);

        private static void ProcessJsonRequests()
        {
            // Standard output carries only the replies. Command output and anything the libraries
            // write to the console go to standard error, so they cannot corrupt a reply.
            var s_Replies = Console.OpenStandardOutput();
            var s_Diagnostics = Quiet ? TextWriter.Null : Console.Error;
            Console.SetOut(s_Diagnostics);

            var s_Requests = new StreamReader(Console.OpenStandardInput(), new UTF8Encoding(false));
            var s_Base = new BaseContext();
            ExecutionContext? s_Context = s_Base;

            void Write<T>(T p_Value)
            {
                // Progress can come from any thread.
                lock (s_Replies)
                {
                    s_Replies.Write(JsonSerializer.SerializeToUtf8Bytes(p_Value, s_ReplyOptions));
                    s_Replies.WriteByte((byte)'\n');
                    s_Replies.Flush();
                }
            }

            string? s_Line;
            while (s_Context != null && (s_Line = s_Requests.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(s_Line))
                    continue;

                var s_Reply = ProcessJsonRequest(s_Line, s_Context, s_Diagnostics, p_Id =>
                {
                    var s_Last = new ProgressState(0, "");
                    s_Base.Progress = (p_Share, p_Step) =>
                    {
                        lock (s_Replies)
                        {
                            var s_State = new ProgressState(Math.Max(s_Last.Percent, (int)(100 * p_Share)), p_Step);
                            if (s_State != s_Last)
                                Write(new ProgressLine(p_Id, s_Last = s_State));
                        }
                    };
                });
                s_Base.Progress = null;
                s_Context = s_Reply.NextContext;
                Write(s_Reply.Reply);
            }
        }

        /// <param name="p_Follow">Called before the command of a request that asks for its progress, with the id of the request.</param>
        private static (Reply Reply, ExecutionContext? NextContext) ProcessJsonRequest(string p_Line, ExecutionContext p_Context, TextWriter p_Diagnostics, Action<JsonElement> p_Follow)
        {
            JsonElement s_Request;

            try
            {
                using var s_Document = JsonDocument.Parse(p_Line);
                s_Request = s_Document.RootElement.Clone();
            }
            catch (JsonException s_Exception)
            {
                return (ErrorReply(null, "invalid_request", $"The request is not valid JSON: {s_Exception.Message}"), p_Context);
            }

            if (s_Request.ValueKind != JsonValueKind.Object)
                return (ErrorReply(null, "invalid_request", "The request must be a JSON object."), p_Context);

            JsonElement? s_Id = null;

            if (s_Request.TryGetProperty("id", out var s_IdValue) && s_IdValue.ValueKind is JsonValueKind.Number or JsonValueKind.String)
                s_Id = s_IdValue;

            var s_Arguments = ReadCommandArguments(s_Request);

            if (s_Id == null || s_Arguments == null)
                return (ErrorReply(s_Id, "invalid_request", "The request needs a number or string 'id', a string 'command' and an optional 'args' array of strings."), p_Context);

            if (s_Request.TryGetProperty("progress", out var s_Progress) && s_Progress.ValueKind == JsonValueKind.True)
                p_Follow(s_Id.Value);

            var s_Output = new CapturingWriter(p_Diagnostics);
            ExecutionContext? s_NextContext;
            Command? s_Command;
            bool s_Success;

            try
            {
                s_Success = p_Context.ExecuteCommand(s_Arguments, s_Output, out s_NextContext, out s_Command);
            }
            catch (Exception s_Exception)
            {
                p_Diagnostics.WriteLine(s_Exception);
                return (ErrorReply(s_Id, "exception", s_Exception.Message), p_Context);
            }

            if (s_Success)
            {
                var s_Reply = new Reply
                {
                    Id = s_Id,
                    Ok = true,
                    Report = s_Command!.ReportPath,
                };

                return (s_Reply, s_NextContext);
            }

            // A refusal can still write a report that says why.
            if (s_Command?.Error != null)
                return (ErrorReply(s_Id, s_Command.Error, s_Command.ReportPath), s_NextContext);

            string s_Code;

            if (s_Command != null)
                s_Code = "command_failed";
            else if (p_Context.HasCommand(s_Arguments[0]))
                s_Code = "invalid_arguments";
            else
                s_Code = "unknown_command";

            var s_Message = s_Output.Text.Trim();

            if (s_Message.Length == 0)
                s_Message = $"'{s_Arguments[0]}' failed without output.";

            return (ErrorReply(s_Id, s_Code, s_Message), s_NextContext);
        }

        private static string[]? ReadCommandArguments(JsonElement p_Request)
        {
            if (!p_Request.TryGetProperty("command", out var s_Command) || s_Command.ValueKind != JsonValueKind.String)
                return null;

            var s_Arguments = new List<string> { s_Command.GetString()! };

            if (!p_Request.TryGetProperty("args", out var s_Args))
                return s_Arguments.ToArray();

            if (s_Args.ValueKind != JsonValueKind.Array)
                return null;

            foreach (var s_Arg in s_Args.EnumerateArray())
            {
                if (s_Arg.ValueKind != JsonValueKind.String)
                    return null;

                s_Arguments.Add(s_Arg.GetString()!);
            }

            return s_Arguments.ToArray();
        }

        private static Reply ErrorReply(JsonElement? p_Id, string p_Code, string p_Message)
        {
            return ErrorReply(p_Id, new BuildError(p_Code, p_Message));
        }

        private static Reply ErrorReply(JsonElement? p_Id, BuildError p_Error, string? p_Report = null)
        {
            return new Reply
            {
                Id = p_Id,
                Ok = false,
                Report = p_Report,
                Error = p_Error,
            };
        }

        /// <summary>
        /// Forwards command output to the diagnostics writer and keeps the most recent part of it
        /// for the error message of a failed reply.
        /// </summary>
        private sealed class CapturingWriter : TextWriter
        {
            // A failed command writes its error last, so a long command only needs its latest output.
            private const int c_MaxCapturedLength = 64 * 1024;

            private readonly TextWriter m_Forward;
            private readonly StringBuilder m_Text = new StringBuilder();

            public string Text => m_Text.ToString();

            public CapturingWriter(TextWriter p_Forward)
            {
                m_Forward = p_Forward;
            }

            public override Encoding Encoding => Encoding.UTF8;

            public override void Write(char p_Value)
            {
                m_Text.Append(p_Value);
                Trim();
                m_Forward.Write(p_Value);
            }

            public override void Write(string? p_Value)
            {
                m_Text.Append(p_Value);
                Trim();
                m_Forward.Write(p_Value);
            }

            private void Trim()
            {
                if (m_Text.Length > 2 * c_MaxCapturedLength)
                    m_Text.Remove(0, m_Text.Length - c_MaxCapturedLength);
            }
        }
    }
}
