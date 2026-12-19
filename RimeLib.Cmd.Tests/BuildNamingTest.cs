using RimeLib.Cmd;
using RimeLib.Content.Building;
using Xunit;

namespace RimeLib.Cmd.Tests
{
    public class BuildNamingTest
    {
        [Theory]
        [InlineData("Win32/levels/mp_001/mp_001", true)]
        [InlineData("win32/usdpatch/patchab", true)]
        [InlineData("Win32\\levels\\mp_001\\mp_001", true)]
        [InlineData("usdpatch/patchab", false)]      // builds, then the toc id never resolves: a level load hangs
        [InlineData("mysb", false)]
        [InlineData("Win32/", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void PlatformFolderIsRequired(string? p_Name, bool p_Ok)
        {
            Assert.Equal(p_Ok, PlatformNames.HasPlatform(p_Name));
        }

        [Fact]
        public void ProblemSaysWhatToType()
        {
            Assert.Contains("'Win32/usdpatch/patchab'", PlatformNames.Problem("bundle", "usdpatch/patchab"));
        }

        [Fact]
        public void TocTagIsTheNamesUuid5()
        {
            // uuid.uuid5(UUID('9e0c5f2a-7b41-4d38-a6f0-2c8d1e5b7a93'), 'win32/test/mysb') in Python
            Assert.Equal(new System.Guid("a368fc2c-932d-551c-8d96-9898f8d8468d"), TocTag.ForName("Win32/test/mysb"));
            Assert.Equal(TocTag.ForName("Win32/Test/MySb"), TocTag.ForName("win32/test/mysb"));
            Assert.NotEqual(TocTag.ForName("Win32/a"), TocTag.ForName("Win32/b"));
        }
    }
}
