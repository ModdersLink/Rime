using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.SbBuilding
{
    /// <summary>Has converted textures leave out the mips that are larger than a size: another game's can have four times the texels that this one's have.</summary>
    [CommandDescription("Has converted closures leave out the mips of textures that are larger than this.")]
    public class LimitTexturesCommand : Command
    {
        [CommandArgument(Description = "The most texels a side of a texture may have; 0 for no limit.")]
        public int Size { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            ((SbBuildingContext)p_Context).LargestTexture = Size;
            p_Writer.WriteLine(Size == 0 ? "Converted textures keep all their mips." : $"Converted textures have at most {Size} texels a side.");
            return true;
        }
    }
}
