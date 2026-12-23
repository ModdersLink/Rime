using RimeLib.Shader.Frostbite2013_2;
using Xunit;

namespace RimeLib.Tests.Shader;

public class MovieScreenShaderTest
{
    private const string c_Head = """
        Texture2D<float4> texture_g_yChannel : register(t1); Texture2D<float4> texture_g_crChannel : register(t2); Texture2D<float4> texture_g_cbChannel : register(t3);
        SamplerState sampler0 : register(s0);
        float4 main(float4 pos : SV_Position, float2 uv : TEXCOORD0) : SV_Target0
        {
            float y = texture_g_yChannel.Sample(sampler0, uv).x, cr = texture_g_crChannel.Sample(sampler0, uv).x, cb = texture_g_cbChannel.Sample(sampler0, uv).x;
        """;
    private const string c_Tail = " return float4(y + 1.5 * (cr - 0.5), y - 0.8 * (cr - 0.5) - 0.4 * (cb - 0.5), y + 2.0 * (cb - 0.5), 1); }";

    [Fact]
    public void AScreenWithoutAMovieIsBlack()
    {
        var s_Off = PixelGraphEdit.Compile(PixelShaderTranslation.OffWithoutMovie(PixelGraphEdit.Recover(PixelPrograms.Compile(c_Head + c_Tail))), out var s_Failure);

        Assert.Null(s_Failure);
        PixelPrograms.AssertComputesAs(PixelPrograms.Compile(c_Head + " if (!(min(y, min(cr, cb)) < 0.999)) { y = 0; cr = 0.5; cb = 0.5; }" + c_Tail), s_Off!);
    }

    [Fact]
    public void AShaderWithoutAMovieStaysAsItIs()
    {
        var s_Program = PixelGraphEdit.Recover(PixelPrograms.Compile("float4 main(float4 pos : SV_Position, float2 uv : TEXCOORD0) : SV_Target0 { return uv.xyxy; }"));
        Assert.Same(s_Program, PixelShaderTranslation.OffWithoutMovie(s_Program));
    }
}
