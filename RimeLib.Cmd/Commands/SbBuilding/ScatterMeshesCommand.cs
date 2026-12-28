using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Frostbite;
using RimeLib.Terrain.Resources;

namespace RimeLib.Cmd.Commands.SbBuilding
{
    /// <summary>
    /// Has the converted closures carry over the shaders of the meshes a source terrain scatters (stones, grass) with
    /// the solutions that draw them scattered, which no stand-in has for them. add_template_visual_terrain scatters them.
    /// </summary>
    [CommandDescription("Has converted closures carry over the shaders of the meshes a source's terrain scatters, for add_template_visual_terrain to scatter them. Needs translate_shaders; give it before the closures.")]
    public class ScatterMeshesCommand : Command
    {
        [CommandArgument(Description = "The source's visual terrain, e.g. levels/mp/mp_prison/mp_prison_terrain_8k/mp_prison_terrain_8k.")]
        public string? Visual { get; set; }

        [CommandArgument(Description = "Id returned by mount_game, of the game it is in.")]
        public int Id { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            var s_Context = (SbBuildingContext)p_Context;
            if (string.IsNullOrWhiteSpace(Visual) || !((BaseContext)s_Context.Parent!).GetMounters().TryGetValue(Id, out var s_Game) ||
                !s_Game.TryGetResource(Visual.ToLowerInvariant(), out var s_Visual))
            {
                p_Writer.WriteLine($"Game {Id} has no visual terrain '{Visual}'.");
                return false;
            }

            var s_Reader = Require<IVisualTerrain>(s_Game.GetEngineType(), p_Writer);
            var s_Target = Require<ITemplateVisualTerrain>(s_Context.EngineType, p_Writer);
            if (s_Reader == null || s_Target == null)
                return false;

            if (!s_Reader.ReadVisualTerrain(s_Visual.FirstVariant, s_Game, out var s_Info) || s_Info?.Conversion is null)
            {
                p_Writer.WriteLine($"Visual terrain of {s_Game.GetEngineType()} is not converted.");
                return false;
            }

            foreach (var (s_Name, s_Instancing) in s_Target.ScatteredMeshes(s_Info))
            {
                var s_Key = s_Name.ToLowerInvariant();
                if (!s_Context.ScatteredMeshes.TryGetValue(s_Key, out var s_Methods))
                    s_Context.ScatteredMeshes[s_Key] = s_Methods = new HashSet<int>();
                s_Methods.Add(s_Instancing);
            }

            foreach (var (s_Name, s_Methods) in s_Context.ScatteredMeshes.OrderBy(p_M => p_M.Key, System.StringComparer.Ordinal))
                p_Writer.WriteLine($"SCATTERED {s_Name}: instancing method(s) {string.Join(", ", s_Methods.Order())}");
            return true;
        }
    }
}
