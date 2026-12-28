using System.Collections.Generic;
using System.Linq;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Cmd
{
    /// <summary>What a level of another engine has to come with, and what would make it unplayable.</summary>
    internal static class ImportedLevelCheck
    {
        /// <summary>What is wrong with a level, a line for each fault.</summary>
        public static IEnumerable<string> Faults(ImportedLevel p_Level)
        {
            if (p_Level.Environment == null)
                yield return "WEATHER: none was found in the source, so the level has the light of the template";
            else if (p_Level.Environment.IsShared)
                yield return "WEATHER: it is one that all levels of the source have, and not that of this level";

            var s_Setup = p_Level.Setup;
            var s_Places = s_Setup.Bases.SelectMany((p_B, i) => Named($"spawn of the base of team {i + 1}", p_B.Spawns))
                .Concat(s_Setup.Flags.SelectMany((p_F, i) => Named($"flag {i + 1}", [p_F.At]).Concat(Named($"spawn of flag {i + 1}", p_F.Spawns))))
                .Concat(s_Setup.Zones.SelectMany((p_Z, i) => Named($"spawn of zone {i + 1}", p_Z.Spawns)))
                .Concat(s_Setup.Stages.SelectMany((p_S, i) => Named($"station of stage {i + 1}", p_S.Stations)
                    .Concat(Named($"spawn of the attackers at base {i + 1}", p_S.Attackers)).Concat(Named($"spawn of the defenders at base {i + 1}", p_S.Defenders))));
            foreach (var (s_Name, s_At) in s_Places)
            {
                if (s_Setup.DeathAreas.Any(p_A => p_A.Has(s_At[0], s_At.Length > 3 ? s_At[3] : p_Level.Ground.Height(s_At[0], s_At[1]), s_At[1])))
                    yield return $"DEATH AREA: the {s_Name} at {s_At[0]:0.0} {s_At[1]:0.0} is in one";
            }
        }

        private static IEnumerable<(string Name, double[] At)> Named(string p_Name, IEnumerable<double[]> p_Places) => p_Places.Select(p_At => (p_Name, p_At));
    }
}
