using System.IO;
using Rime.Serialization.Types;
using RimeLib.Serialization;

namespace RimeLib.Shader.Frostbite2013_2;

/// <summary><see cref="PixelShaderTranslation"/>, with what it made of each pair of solutions kept across runs.</summary>
internal static class KeptTranslations
{
    private static readonly KeptResults s_Kept = new("translations", typeof(PixelShaderTranslation));

    public static TranslatedPixelShader? Translate(IContainerTypeResolver p_Types, ShaderSolutionPixel p_Source, ShaderSolutionPixel p_Target, out string? p_Failure)
    {
        var s_Inputs = KeptResults.Inputs(p_Writer =>
        {
            p_Writer.Write(KeptResults.TypesOf(p_Types.GetType(nameof(ShaderLightingModel)).Assembly));
            p_Source.WriteShaders(p_Writer);
            p_Target.WriteShaders(p_Writer);
        });
        var s_Result = s_Kept.Get(s_Inputs, () => KeptResults.Inputs(p_Writer =>
        {
            var s_Translation = PixelShaderTranslation.Translate(p_Types, p_Source, p_Target, out var s_Failure);
            p_Writer.Write(s_Translation != null);
            if (s_Translation != null)
                s_Translation.Write(p_Writer);
            else
                p_Writer.Write(s_Failure ?? "");
        }));

        using var s_Reader = new BinaryReader(new MemoryStream(s_Result));
        if (!s_Reader.ReadBoolean())
        {
            p_Failure = s_Reader.ReadString() is { Length: > 0 } s_Reason ? s_Reason : null;
            return null;
        }

        p_Failure = null;
        return TranslatedPixelShader.Read(s_Reader);
    }
}
