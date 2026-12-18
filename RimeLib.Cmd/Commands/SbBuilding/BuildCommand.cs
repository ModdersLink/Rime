using System;
using System.IO;
using System.Linq;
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

                var s_Context = (SbBuildingContext)p_Context;
                var s_Built = s_Context.GetBundles().Keys.Select(p_B => p_B[(p_B.IndexOf('/') + 1)..]).ToHashSet(StringComparer.OrdinalIgnoreCase);
                try
                {
                    s_Context.Build(p_Writer, NoCasRefs);
                }
                catch (GameContentEmbedException s_Refused)
                {
                    // Refs-only refused to embed game data; nothing was written. Stay in the context so
                    // the offending entries can be removed and the build retried.
                    p_Writer.WriteLine("Failed to build superbundle:");
                    p_Writer.WriteLine(s_Refused.Message);
                    return false;
                }

                foreach (var s_Missing in s_Context.LoadedSubWorlds.Where(p_B => !s_Built.Contains(p_B)).Order(StringComparer.Ordinal))
                    p_Writer.WriteLine($"WARNING: the level loads the bundle '{s_Missing}', which this superbundle does not have; unless another has it, the level never finishes loading.");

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