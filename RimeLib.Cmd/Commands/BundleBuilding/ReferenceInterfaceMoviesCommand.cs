using System;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Frostbite;

namespace RimeLib.Cmd.Commands.BundleBuilding
{
    /// <summary>
    /// The interface opens its movies from the bundles loaded for it alone, not from the level's: the movies of the
    /// screens the other bundles hold, those of their vehicles say, go into the level's bundle for the interface too.
    /// </summary>
    [CommandDescription("Adds the movies of the interface which the superbundle's other bundles hold, with their pictures, for a level's bundle that is loaded for the interface.")]
    public class ReferenceInterfaceMoviesCommand : Command
    {
        [CommandArgument(Description = "Id returned by mount_game.", Optional = true)]
        public int Id { get; set; } = 1;

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Context = (BundleBuildingContext)p_Context;
            if (PartitionClosure.Create(s_Context, Id, [], p_Writer) is not { } s_Closure)
                return false;

            var s_Movies = ((SbBuildingContext)s_Context.Parent!).GetBundles().Values.SelectMany(p_B => p_B.Resources)
                .Where(p_R => p_R.Value.GetResourceType() == ResourceType.SwfMovie).Select(p_R => p_R.Key.ToLowerInvariant())
                .Distinct().Where(p_N => !s_Context.GetResources().Keys.Contains(p_N, StringComparer.OrdinalIgnoreCase)).Order(StringComparer.Ordinal).ToList();
            var s_Added = s_Closure.AddResources(s_Movies);
            p_Writer.WriteLine($"{s_Movies.Count} movie(s) of the interface, {s_Added.Resources} resource(s) and {s_Added.Chunks} chunk(s) in all.");
            foreach (var s_Line in s_Added.Unresolved)
                p_Writer.WriteLine($"  unresolved: {s_Line}");
            return s_Added.Unresolved.Count == 0;
        }
    }
}
