using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Toolkit.Building;
using Xunit;

namespace RimeLib.Tests.Building;

public class PortedLevelNameTest
{
    private const string c_Conquest = "ConquestSmall0", c_Rush = "RushLarge0", c_SquadRush = "SquadRush0", c_Deathmatch = "SquadDeathMatch0";

    private static readonly string[] s_Stock =
    [
        "COOP_002", "COOP_003", "COOP_006", "COOP_007", "COOP_009", "COOP_010", "FrontEnd", "MP_001", "MP_003", "MP_007", "MP_011", "MP_012", "MP_013", "MP_017", "MP_018", "MP_Subway",
        "SP_Bank", "SP_Earthquake", "SP_Earthquake2", "SP_Finale", "SP_Jet", "SP_New_York", "SP_Paris", "SP_Sniper", "SP_Tank", "SP_Tank_b", "SP_Valley", "SP_Villa", "Web_Loading",
        "XP1_001", "XP1_002", "XP1_003", "XP1_004", "XP2_Factory", "XP2_Office", "XP2_Palace", "XP2_Skybar", "XP3_Alborz", "XP3_Desert", "XP3_Shield", "XP3_Valley",
        "XP4_FD", "XP4_Parl", "XP4_Quake", "XP4_Rubble", "XP5_001", "XP5_002", "XP5_003", "XP5_004"
    ];

    /// <summary>The multiplayer levels of Bad Company 2 with the mode that each is for.</summary>
    private static readonly (string Level, string Mode)[] s_BadCompany =
    [
        .. new[] { "mp_001", "mp_003", "mp_005", "mp_007", "mp_006cq", "mp_008cq", "mp_009cq", "mp_012cq", "mp_sp_005cq", "bc1_harvest_day_cq", "bc1_oasis_cq",
            "nam_mp_002cq", "nam_mp_003cq", "nam_mp_005cq", "nam_mp_006cq", "nam_mp_007cq" }.Select(p_L => (p_L, c_Conquest)),
        .. new[] { "mp_002", "mp_004", "mp_006", "mp_008", "mp_005gr", "mp_007gr", "mp_009gr", "mp_012gr", "mp_sp_002gr", "bc1_harvest_day_gr", "bc1_oasis_gr",
            "nam_mp_002r", "nam_mp_003r", "nam_mp_005r", "nam_mp_006r", "nam_mp_007r" }.Select(p_L => (p_L, c_Rush)),
        .. new[] { "mp_001sr", "mp_002sr", "mp_003sr", "mp_005sr", "mp_009sr", "mp_012sr", "mp_sp_002sr", "bc1_harvest_day_sr", "bc1_oasis_sr",
            "nam_mp_002sr", "nam_mp_003sr", "nam_mp_005sr", "nam_mp_006sr", "nam_mp_007sr" }.Select(p_L => (p_L, c_SquadRush)),
        .. new[] { "mp_001sdm", "mp_004sdm", "mp_006sdm", "mp_007sdm", "mp_008sdm", "mp_009sdm", "mp_sp_002sdm", "mp_sp_005sdm", "bc1_harvest_day_sdm", "bc1_oasis_sdm",
            "nam_mp_002sdm", "nam_mp_003sdm", "nam_mp_005sdm", "nam_mp_006sdm", "nam_mp_007sdm" }.Select(p_L => (p_L, c_Deathmatch)),
    ];

    /// <summary>Those of Battlefield 4, each of which has all modes.</summary>
    private static readonly string[] s_Battlefield4 =
    [
        "MP_Abandoned", "MP_Damage", "MP_Flooded", "MP_Journey", "MP_Naval", "MP_Playground", "MP_Prison", "MP_Resort", "MP_Siege", "MP_TheDish", "MP_Tremors",
        "XP0_Caspian", "XP0_Firestorm", "XP0_Metro", "XP0_Oman", "XP1_001", "XP1_002", "XP1_003", "XP1_004", "XP2_001", "XP2_002", "XP2_003", "XP2_004",
        "XP3_MarketPl", "XP3_Prpganda", "XP3_UrbanGdn", "XP3_WtrFront", "XP4_Arctic", "XP4_SubBase", "XP4_Titan", "XP4_WlkrFtry", "XP5_Night_01", "XP6_CMP", "XP7_Valley"
    ];

    [Theory]
    [InlineData("levels/mp_001", c_Conquest, c_Conquest, "BC2_001_CQ")]
    [InlineData("MP_005GR", c_Rush, c_Rush, "BC2_005_RU")]
    [InlineData("NAM_MP_005CQ", c_Conquest, c_Conquest, "BC2_NAM005_CQ")]
    [InlineData("MP_SP_005CQ", c_Conquest, c_Conquest, "BC2_SP005_CQ")]
    [InlineData("BC1_OASIS_SDM", c_Deathmatch, c_Deathmatch, "BC2_BC1OASIS_SD")]
    [InlineData("MP_006", c_Conquest, c_Rush, "BC2_006RU_CQ")]
    public void ALevelHasItsGameAndModeInItsName(string p_Level, string p_Mode, string p_Own, string p_Name) => Assert.Equal(p_Name, PortedLevelName.For("BC2", p_Level, p_Mode, p_Own));

    [Fact]
    public void NoNameIsAPartOfAnother()
    {
        var s_Ported = PortedLevelName.Modes.SelectMany(p_M => s_BadCompany.Select(p_L => PortedLevelName.For("BC2", p_L.Level, p_M, p_L.Mode)).Concat(s_Battlefield4.Select(p_L => PortedLevelName.For("BF4", p_L, p_M)))).ToList();
        Assert.Equal(s_Ported.Count, s_Ported.Distinct(StringComparer.OrdinalIgnoreCase).Count());

        // The game looks in the whole path of a level.
        var s_All = s_Ported.Concat(s_Stock).ToList();
        var s_Paths = s_All.Select(p_N => (Name: p_N, Path: $"Levels/{p_N}/{p_N}")).ToList();
        var s_Mistaken = s_All.SelectMany(p_N => s_Paths.Where(p_P => p_P.Name != p_N && p_P.Path.Contains(p_N, StringComparison.OrdinalIgnoreCase)).Select(p_P => (p_N, p_P.Name)))
            // The game's own.
            .Where(p_M => !(s_Stock.Contains(p_M.p_N) && s_Stock.Contains(p_M.Name))).ToList();
        Assert.Empty(s_Mistaken);
    }

    [Fact]
    public void AnUnknownModeHasNoName() => Assert.Throws<BuildException>(() => PortedLevelName.For("BF4", "MP_Prison", "Elimination0"));
}
