using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Mounting;
using RimeLib.Json;

namespace RimeLib.Cmd
{
    /// <summary>
    /// A command on the mounted game that reads a JSON request and writes a JSON report into an output directory:
    /// <c>&lt;request.json&gt; &lt;output-dir&gt;</c>. A <see cref="BuildException"/> it throws becomes its <see cref="Command.Error"/>.
    /// </summary>
    public abstract class JsonCommand<TRequest> : Command where TRequest : notnull
    {
        [CommandArgument(Description = "The request JSON file.")]
        public string? Input { get; set; }

        [CommandArgument(Description = "The directory to write the report into.")]
        public string? Output { get; set; }

        /// <summary>Where the report goes, usually a file in the output directory.</summary>
        protected abstract string GetReportPath(string p_Output);

        /// <summary>Runs the command and returns the report to write.</summary>
        protected abstract object Run(GameContext p_Game, TRequest p_Request, string p_Output, TextWriter p_Writer);

        /// <summary>How the report is written.</summary>
        protected virtual JsonSerializerOptions ReportOptions => CommandJson.Options;

        /// <summary>Reads the request file.</summary>
        protected virtual TRequest Read(string p_Input) =>
            JsonSerializer.Deserialize<TRequest>(File.ReadAllText(p_Input), CommandJson.Options)
            ?? throw new BuildException(BuildError.InvalidInput, "The request is empty.", Field: "input");

        /// <summary>The engine's implementation of <typeparamref name="T"/>.</summary>
        protected T Require<T>(IEngineMounter p_Mounter) where T : class, IEngineInterface
        {
            if (!EngineInterfaceRegistry.IsSupported<T>(p_Mounter.GetEngineType()))
                throw new BuildException(BuildError.Unsupported, $"{CommandUtils.GetCommandName(GetType())} is not supported on {p_Mounter.GetEngineType()}.");

            return EngineInterfaceRegistry.Create<T>(p_Mounter.GetEngineType());
        }

        /// <summary>Writes the report, also one that says why the command refused the request before it throws.</summary>
        protected void WriteReport(string p_Output, object p_Report)
        {
            ReportPath = GetReportPath(p_Output);
            File.WriteAllText(ReportPath, JsonSerializer.Serialize(p_Report, ReportOptions));
        }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Name = CommandUtils.GetCommandName(GetType());

            try
            {
                if (string.IsNullOrWhiteSpace(Input) || string.IsNullOrWhiteSpace(Output))
                    throw new BuildException(BuildError.InvalidInput, $"Usage: {s_Name} <request.json> <output-dir>");

                TRequest s_Request;
                try
                {
                    s_Request = Read(Input);
                }
                catch (JsonException s_Error)
                {
                    throw new BuildException(BuildError.InvalidInput, $"The request could not be read: {s_Error.Message}", Field: "input");
                }

                var s_Output = Path.GetFullPath(Output);
                Directory.CreateDirectory(s_Output);

                WriteReport(s_Output, Run((GameContext)p_Context, s_Request, s_Output, p_Writer));
                p_Writer.WriteLine(ReportPath);
                return true;
            }
            catch (Exception s_Error) when (Cause(s_Error) is BuildException s_Cause)
            {
                Error = s_Cause.Error;
            }
            catch (Exception s_Error) when (Cause(s_Error) is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                Error = new BuildError(BuildError.InvalidInput, Cause(s_Error).Message);
            }

            p_Writer.WriteLine($"{s_Name}: {Error.Code}: {Error.Message}");
            return false;
        }

        /// <summary>What went wrong in parallel work, where all that failed in it failed with the same type of exception.</summary>
        private static Exception Cause(Exception p_Error) =>
            p_Error is AggregateException s_Parallel && s_Parallel.Flatten().InnerExceptions.DistinctBy(p_E => p_E.GetType()).ToList() is [var s_Cause] ? s_Cause : p_Error;
    }
}
