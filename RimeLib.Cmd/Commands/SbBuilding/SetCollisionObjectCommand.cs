using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.SbBuilding
{
    /// <summary>
    /// Carries over the solid boxes a source level has without an object, such as walls around its edge. Frostbite 2 has no
    /// entity for them: each world part with any gets one undrawn object that has them all, made from one of the target's own.
    /// </summary>
    [CommandDescription("Has a converted level's collision boxes made into undrawn objects like one of the target's own.")]
    public class SetCollisionObjectCommand : Command
    {
        [CommandArgument(Description = "The target's object, e.g. levels/xp4_earthquake/collisionmeshes/xp4_invisiblecollision_01_scalable.")]
        public string? Partition { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            ((SbBuildingContext)p_Context).CollisionObject = Partition!.ToLowerInvariant();
            p_Writer.WriteLine($"Collision boxes are made into objects like {Partition}.");
            return true;
        }
    }
}
