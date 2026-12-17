using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;
using System;
using System.IO;
using System.Linq;

namespace RimeLib.Cmd.Commands.SbBuilding
{
    [CommandDescription("Adds an existing chunk to this superbundle.")]
    public class AddExistingChunkCommand : Command
    {
        [CommandArgument(Description = "The GUID of the chunk.")]
        public GUID? Guid { get; set; }

        [CommandArgument(Description = "Id returned by mount_game.")]
        public int Id { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_BuildingContext = ((SbBuildingContext)p_Context);

            var s_ContextEngineType = s_BuildingContext.EngineType;
            // Get the base context
            var s_BaseContext = s_BuildingContext.Base;
            if (s_BaseContext is null)
            {
                p_Writer.WriteLine("Parent is not base context, contact a dev.");
                return false;
            }

            // Get the list of mounters
            var s_Mounters = s_BaseContext.GetMounters();
            if (!s_Mounters.TryGetValue(Id, out var s_EngineMounter))
            {
                p_Writer.WriteLine($"Id ({Id}) is not valid, ensure you mounted a game first");
                return false;
            }

            // TODO: Once we have cross-engine support, remove this check
            if (s_EngineMounter.GetEngineType() != s_ContextEngineType)
            {
                p_Writer.WriteLine($"Cross-engine support has not been added, ({s_EngineMounter.GetEngineType()} != {s_ContextEngineType})");
                return false;
            }

            if (!s_EngineMounter.TryGetChunk(Guid!, out var s_Chunk))
            {
                p_Writer.WriteLine($"Could not find chunk ({Guid}).");
                return false;
            }

            IChunkVariant? s_Variant;
            if (s_BuildingContext.Cas())
            {
                s_Variant = s_Chunk.Variants.FirstOrDefault(p_Chunk => p_Chunk.Cas);
                if (s_Variant == null)
                {
                    p_Writer.Write($"Could not find a Cas variant of ({Guid}).");
                    return false;
                }
            }
            else
                s_Variant = s_Chunk.FirstVariant;

            s_BuildingContext.AddChunk(Guid!, s_Variant);

            return true;
        }
    }
}
