using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;

namespace RimeLib.Cmd.Commands.SbBuilding
{
    /// <summary>
    /// Carries over the lights a source's effects have as entities of their own, such as a fire's or an explosion's.
    /// Frostbite 2's effects have emitters that act as lights: each light becomes a copy of one that is nothing else.
    /// </summary>
    [CommandDescription("Has converted effects' lights made into emitters like one of the target's own that is only a light.")]
    public class SetLightEmitterCommand : Command
    {
        [CommandArgument(Description = "The target's emitter, e.g. fx/weapons/muzzleflashes/generic/em_rifle/em_muzz_generic_rifle_1p_light_02.")]
        public string? Partition { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            ((SbBuildingContext)p_Context).LightEmitter = Partition!.ToLowerInvariant();
            p_Writer.WriteLine($"Lights of effects are made into emitters like {Partition}.");
            return true;
        }
    }
}
