using System.IO;
using RimeLib.Content.Mounting;
using System.Reflection;
using RimeLib.Frostbite;

namespace RimeLib.Cmd
{
    /// <summary>
    /// Execution context command class
    /// 
    /// All commands must inherit from this class in order to be used with an execution context for the REPL
    /// </summary>
    public abstract class Command
    {
        /// <summary>
        /// Execute this command.
        /// </summary>
        /// <param name="p_Context">A reference to the current context. This command can replace this context by re-assigning it.</param>
        /// <param name="p_Writer">A text writer that can be used to write textual command output.</param>
        /// <returns>Returns `true` if the command execution succeeded, `false` otherwise.</returns>
        public abstract bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer);

        /// <summary>
        /// The path of the report the command wrote, also when it refused the request.
        /// </summary>
        public string? ReportPath { get; protected set; }

        /// <summary>
        /// Why the command failed, set by commands whose callers need more than the text output.
        /// </summary>
        public BuildError? Error { get; protected set; }

        /// <summary>
        /// The engine's implementation of <typeparamref name="T"/>, or null after writing that this
        /// command is not supported on the engine.
        /// </summary>
        /// <param name="p_Types">The types of the game it is for, or none for the engine's default game.</param>
        protected T? Require<T>(EngineType p_Engine, TextWriter p_Writer, Assembly? p_Types = null) where T : class, IEngineInterface
        {
            if (EngineInterfaceRegistry.IsSupported<T>(p_Engine))
                return MountedGame.For<T>(p_Engine, p_Types);

            p_Writer.WriteLine($"{CommandUtils.GetCommandName(GetType())}: not supported on {p_Engine}.");
            return null;
        }
    }
}
