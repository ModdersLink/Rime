using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.Toolkit.Building;

namespace RimeLib.Cmd.Commands.SbBuilding
{
    [CommandDescription("Builds the superbundle and exits this context.")]
    public class BuildCommand : Command
    {
        [CommandArgument(Description = "For a cas superbundle: embed every payload instead of ref'ing catalogued ones (a diagnostic for builds that will not load).", Optional = true)]
        public bool NoCasRefs { get; set; }

        [CommandArgument(Description = "Write the chunks into superbundles of this name of their own, such as Win32/Chunks/MyLevel, with the large mips of new textures, and " +
                                       "split them and the bundles over as many as the limit takes. Without it all goes into one.", Optional = true)]
        public string? Chunks { get; set; }

        [CommandArgument(Description = "The most megabytes a file may have then; 200 by default, which a stock Venice Unleashed client can download.", Optional = true)]
        public int Limit { get; set; }

        [CommandArgument(Description = "For a cas superbundle: add the payloads that the game does not have to this catalog, the path of a .cat file with its .cas files beside it, which is made if it is not there, " +
                                       "and only refer to them. Several levels can share it.", Optional = true)]
        public string? Catalog { get; set; }

        /// <summary>With a catalog: chunks for a superbundle of their own of this name.</summary>
        internal (string Name, IReadOnlyDictionary<GUID, IChunkObject> Chunks)? Beside { get; init; }

        /// <summary>The superbundles that the last run wrote.</summary>
        public IReadOnlyList<string> Written { get; private set; } = [];

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            //try
            {
                p_Writer.WriteLine("Building superbundle. Please wait...");

                var s_Context = (SbBuildingContext)p_Context;
                var s_Built = s_Context.GetBundles().Keys.Select(p_B => p_B[(p_B.IndexOf('/') + 1)..]).ToHashSet(StringComparer.OrdinalIgnoreCase);
                Written = s_Context.Build(p_Writer, NoCasRefs, Chunks, Limit == 0 ? SplitOutput.c_Limit : (long)Limit << 20, Catalog, Beside);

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