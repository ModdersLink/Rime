using Xunit;

namespace RimeLib.Cmd.Tests
{
    public class ShaderTextureIndexTest
    {
        [Theory]
        [InlineData("win32/levels/mp_007/mp_007", "levels/mp_007/mp_007/shaderdb")]
        [InlineData("Win32/Levels/SP_Jet/SP_Jet", "levels/sp_jet/sp_jet/shaderdb")]
        [InlineData("win32\\levels\\xp3_valley\\xp3_valley", "levels/xp3_valley/xp3_valley/shaderdb")]
        [InlineData("levels/mp_subway/mp_subway", "levels/mp_subway/mp_subway/shaderdb")]
        public void A_level_superbundle_names_its_shader_database(string p_Superbundle, string p_Database)
        {
            Assert.Equal(p_Database, ShaderTextureIndex.DatabaseOf(p_Superbundle));
        }
    }
}
