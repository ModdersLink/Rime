using System;
using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Building;

namespace RimeLib.Cmd.Commands.SbBuilding
{
    [CommandDescription("Builds the superbundle and exits this context.")]
    public class BuildCommand : Command
    {
        [CommandArgument(Description = "For a cas superbundle: embed every payload instead of ref'ing catalogued ones (a diagnostic for builds that will not load).", Optional = true)]
        public bool NoCasRefs { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            //try
            {
                p_Writer.WriteLine("Building superbundle. Please wait...");

                try
                {
                    ((SbBuildingContext)p_Context).Build(p_Writer, NoCasRefs);
                }
                catch (GameContentEmbedException s_Refused)
                {
                    // Refs-only refused to embed game data; nothing was written. Stay in the context so
                    // the offending entries can be removed and the build retried.
                    p_Writer.WriteLine("Failed to build superbundle:");
                    p_Writer.WriteLine(s_Refused.Message);
                    return false;
                }

                p_Writer.WriteLine("Superbundle successfully built!");

                p_Context = p_Context.Parent!;

                return true;
            }
            //catch (Exception s_Exception)
            //{
            //    p_Writer.WriteLine("Failed to build superbundle with error:");
            //    p_Writer.WriteLine(s_Exception.Message);

            //    return false;
            //}
        }
    }
}