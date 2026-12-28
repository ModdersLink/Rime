using System.Linq;
using RimeLib.Serialization.Frostbite2013_2;
using Xunit;

namespace RimeLib.Tests.Serialization;

public class PlaceNamesTest
{
    /// <summary>A name goes into a level between quotes, and a level of each part of the game has some.</summary>
    [Fact]
    public void HasTheFlagsOfEachPartOfTheGame()
    {
        Assert.All(PlaceNames.All, p_N => Assert.True(p_N.Key.StartsWith("ID_") && p_N.Value.Length > 0 && p_N.Value == p_N.Value.Trim() && p_N.Value.All(p_C => char.IsAscii(p_C) && p_C != '"'), p_N.Key));
        Assert.Equal(288, PlaceNames.All.Count);
        foreach (var (s_Id, s_Name) in new[] { ("ID_CAP_MESS_HALL", "MESS HALL"), ("ID_H_DAMAGE_CQL_A", "DATA CENTRAL"), ("ID_XP1_LEVEL_XP1_002_G", "VILLAGE"), ("ID_XP2_001_CQ_A", "WATERFALL"), ("ID_CAP_XP4_SUBBASE_DEPOT", "SHIPPING DEPOT") })
            Assert.Equal(s_Name, new PlaceNames().Name(s_Id));
    }

    [Fact]
    public void HasNoNameForAnotherText() => Assert.Null(new PlaceNames().Name("ID_H_US_A"));
}
