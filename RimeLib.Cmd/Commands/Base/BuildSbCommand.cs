using System;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Utils;

namespace RimeLib.Cmd.Commands.Base
{
    [CommandDescription("Enters the superbundle building context.")]
    public class BuildSbCommand : Command
    {
        [CommandArgument(Description = "The name of the superbundle to build.")]
        public string? Name { get; set; }

        [CommandArgument(Description = "The target engine type for the built superbundle.")]
        public EngineType Engine { get; set; }

        [CommandArgument(Description = "The folder to put the built superbundle in. Will be created if it doesn't exist.")]
        public DirectoryInfo? OutputPath { get; set; }

        [CommandArgument(Description = "Build this as a content addressable storage superbundle.", Optional = true)]
        public bool Cas { get; set; }

        [CommandArgument(Description = "The id of the mounted game the superbundle is built for, whose content converted content uses. " +
                                       "Needed only when several games of the engine are mounted.", Optional = true)]
        public int Target { get; set; }

        [CommandArgument(Description = "The folder is a store: superbundles there share the data that the game does not have, in cas files with a catalog of their own.", Optional = true)]
        public bool Store { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Base = (BaseContext)p_Context;
            if (!TryGetTarget(s_Base, p_Writer, out var s_Target))
                return false;

            try
            {
                OutputPath!.Create();
            }
            catch
            {
                p_Writer.WriteLine("Could not create the output directory. Please verify that your path is correct and that you have the required access.");
                return false;
            }

            // TODO: Make sure that the Sb name is valid.

            // Load the required support assemblies.
            if (!AssemblyUtils.LoadSupportAssembly(AssemblyType.Content, Engine))
            {
                p_Writer.WriteLine($"Failed to load supporting content assembly for engine '{Engine}'. This means that the engine is not supported or that you are missing required files.");
                return false;
            }
            
            if (!AssemblyUtils.LoadSupportAssembly(AssemblyType.Serialization, Engine))
            {
                p_Writer.WriteLine($"Failed to load supporting serialization assembly for engine '{Engine}'. This means that the engine is not supported or that you are missing required files.");
                return false;
            }

            IContentStore? s_Store = null;
            if (Store)
            {
                s_Store = EngineInterfaceRegistry.Create<IContentStore>(Engine);
                try
                {
                    s_Store.Open(OutputPath!.FullName);
                }
                catch (Exception s_Exception)
                {
                    s_Store.Dispose();
                    p_Writer.WriteLine($"The store cannot be opened: {s_Exception.Message}");
                    return false;
                }
            }

            // Create a new sb building context and replace our current one with it.
            p_Context = new SbBuildingContext(s_Base, Engine, OutputPath!.FullName, Name!, Cas, s_Target, s_Store);
            return true;
        }

        /// <summary>The mounted game given as the target, or the only one of the engine; none where no game of the engine is mounted.</summary>
        private bool TryGetTarget(BaseContext p_Base, TextWriter p_Writer, out (int Id, IEngineMounter Game)? p_Target)
        {
            p_Target = null;
            if (Target != 0)
            {
                if (!p_Base.TryGetMounterById(Target, out var s_Game) || s_Game!.GetEngineType() != Engine)
                {
                    p_Writer.WriteLine($"No game of engine '{Engine}' is mounted as {Target}.");
                    return false;
                }

                p_Target = (Target, s_Game!);
                return true;
            }

            var s_Games = p_Base.GetMounters().Where(p_M => p_M.Value.GetEngineType() == Engine).ToList();
            if (s_Games.Count > 1)
            {
                p_Writer.WriteLine($"Games {string.Join(", ", s_Games.Select(p_M => p_M.Key))} are of engine '{Engine}': give the id of the one the superbundle is built for.");
                return false;
            }

            if (s_Games.Count == 1)
                p_Target = (s_Games[0].Key, s_Games[0].Value);
            return true;
        }
    }
}
