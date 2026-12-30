using System.Collections.Generic;
using RimeLib.Frostbite;
using RimeLib.Serialization.Conversion;
using Xunit;

namespace RimeLib.Tests.Serialization;

/// <summary>Which rules a conversion follows: the engines', and the ones for the two games' own content where there are any.</summary>
public class GameConversionRulesTest
{
    private static ConversionRules Rules(string? p_Source, string? p_Target) =>
        PartitionConversion.Between(EngineType.Frostbite2013_2, EngineType.Frostbite2_0, p_Source, p_Target).Rules;

    [Theory]
    [InlineData("Warsaw", "Venice")]
    [InlineData(null, null)]
    public void TakesTheGamesOwnRules(string? p_Source, string? p_Target)
    {
        var s_Rules = Rules(p_Source, p_Target);

        Assert.NotEmpty(s_Rules.MaterialKeywords);
        Assert.NotEmpty(s_Rules.MaterialProperties.Carried);
        Assert.NotEmpty(s_Rules.EquivalentReferences);
        Assert.Equal("EmitterParameter1", s_Rules.Fields[("EvaluatorData", "EmitterParameter")].Map!("SequenceDriven"));
    }

    [Theory]
    [InlineData("Havana", "Venice")]
    [InlineData("Warsaw", "NFS12")]
    public void KeepsOneGamesContentOutOfAnothers(string p_Source, string p_Target)
    {
        var s_Rules = Rules(p_Source, p_Target);

        Assert.Empty(s_Rules.MaterialKeywords);
        Assert.Empty(s_Rules.MaterialProperties.Same);
        Assert.Empty(s_Rules.EquivalentReferences);
        Assert.Equal("EmitterDocument", s_Rules.Types["ScalableEmitterDocument"]);
        Assert.Equal("TemplateDataHigh", s_Rules.Primary["ScalableEmitterDocument"]);
        Assert.NotNull(s_Rules.Added);
        Assert.NotNull(s_Rules.Replaced);
        Assert.Null(s_Rules.Fields[("EvaluatorData", "EmitterParameter")].Map);
    }

    [Fact]
    public void TakesTheLaterPartWhereTwoSayTheSame()
    {
        var s_Calls = "";
        var s_Rules = ConversionRules.Combine(
            new ConversionRules
            {
                Types = new Dictionary<string, string> { ["A"] = "First", ["B"] = "Kept" },
                NetworkRegistrySuffix = "_first",
                Replaced = p_P => { s_Calls += "1"; return p_P; },
            },
            new ConversionRules
            {
                Types = new Dictionary<string, string> { ["A"] = "Second" },
                Replaced = p_P => { s_Calls += "2"; return p_P; },
            });
        s_Rules.Replaced!(null!);

        Assert.Equal("Second", s_Rules.Types["A"]);
        Assert.Equal("Kept", s_Rules.Types["B"]);
        Assert.Equal("_first", s_Rules.NetworkRegistrySuffix);
        Assert.Equal("12", s_Calls);
        Assert.Null(s_Rules.Added);
    }
}
