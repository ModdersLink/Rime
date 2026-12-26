using System;
using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;

namespace RimeLib.Cmd.Commands.Base
{
    [CommandDescription("Copies the small .cas files of a catalog that port_level or build made together into few large ones, as a catalog has room for 255 files.")]
    public class MergeCatalogCommand : Command
    {
        [CommandArgument(Description = "The path of the .cat file.")]
        public string? Catalog { get; set; }

        [CommandArgument(Description = "The most megabytes of a new file, 1000 by default.", Optional = true)]
        public int Limit { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            try
            {
                if (!File.Exists(Catalog))
                    throw new BuildException(BuildError.NotFound, $"There is no catalog '{Catalog}'.", Field: "catalog");
                // An offset in a file has 32 bits.
                if (Limit is < 0 or >= 4096)
                    throw new BuildException(BuildError.InvalidInput, "The limit has to be less than 4096 MB.", Field: "limit");

                p_Writer.WriteLine(EngineInterfaceRegistry.Create<ICasCatalogWriter>(EngineType.Frostbite2_0).MergeStore(Catalog, (long)Limit << 20));
                return true;
            }
            catch (Exception s_Ex) when (s_Ex is BuildException or IOException or UnauthorizedAccessException)
            {
                Error = (s_Ex as BuildException)?.Error ?? new BuildError(BuildError.Refused, s_Ex.Message);
                p_Writer.WriteLine(Error.Message);
                return false;
            }
        }
    }
}
