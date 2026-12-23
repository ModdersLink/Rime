using RimeLib.Cmd.Commands.Base;
using RimeLib.Content.Building;
using Xunit;

namespace RimeLib.Cmd.Tests
{
    public class BuildSbCommandTest
    {
        [Theory]
        [InlineData(null, GameContentMode.Embed, 0, GameContentMode.Embed)]
        [InlineData("2", GameContentMode.Embed, 2, GameContentMode.Embed)]
        [InlineData("0", GameContentMode.RefsOnly, 0, GameContentMode.RefsOnly)]
        [InlineData("refsonly", GameContentMode.Embed, 0, GameContentMode.RefsOnly)]
        [InlineData("RefsOnlyDrop", GameContentMode.Embed, 0, GameContentMode.RefsOnlyDrop)]
        public void ReadsATargetIdOrTheContentModeInItsPlace(string? p_Argument, GameContentMode p_Given, int p_Id, GameContentMode p_Mode)
        {
            Assert.True(BuildSbCommand.TryReadTarget(p_Argument, p_Given, out var s_Id, out var s_Mode));
            Assert.Equal((p_Id, p_Mode), (s_Id, s_Mode));
        }

        [Theory]
        [InlineData("refsonyl", GameContentMode.Embed)]
        [InlineData("refsonly", GameContentMode.RefsOnlyDrop)]
        public void RejectsAnythingElse(string p_Argument, GameContentMode p_Given)
        {
            Assert.False(BuildSbCommand.TryReadTarget(p_Argument, p_Given, out _, out _));
        }
    }
}
