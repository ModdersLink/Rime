using System.Collections.Generic;
using System.Linq;
using RimeLib.Frostbite;
using RimeLib.Shader.Frostbite2_0;
using RimeLib.Shader.Frostbite2013_2.Frostbite;

namespace RimeLib.Shader.Frostbite2013_2;

/// <summary>The solutions of this engine's shader databases.</summary>
public class ShaderSolutionReader : IShaderSolutionReader
{
    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public IReadOnlyList<ShaderSolutionPixel> GetPixelShaders(byte[] p_Database, uint p_Key)
    {
        var s_Container = new ShaderDatabaseContainer();
        s_Container.Deserialize(p_Database);

        var s_Result = new List<ShaderSolutionPixel>();
        foreach (var (s_Path, s_Database) in s_Container.Databases)
        {
            var s_Info = s_Database.ShaderInfos.FirstOrDefault(p_I => p_I.Key == p_Key);
            if (s_Info == null)
                continue;

            for (var i = 0; i < s_Info.Solutions.Length; i++)
            {
                if (s_Info.Solutions[i].PixelPermutation?.ShaderBytecode is { Length: > 0 } s_Bytecode)
                    s_Result.Add(new ShaderSolutionPixel(s_Path.ToString(), i, s_Bytecode, s_Info.Solutions[i].VertexPermutation?.ShaderBytecode is { Length: > 0 } s_Vertex ? s_Vertex : null,
                        VertexShaderInputs.Read<fb.Render.VertexElementUsage>(s_Info.Solutions[i])));
            }
        }

        return s_Result;
    }

    public IReadOnlySet<uint> GetShadersReading(byte[] p_Database, string p_Parameter)
    {
        var s_Container = new ShaderDatabaseContainer();
        s_Container.Deserialize(p_Database);
        return s_Container.Databases.SelectMany(p_D => p_D.Value.ShaderInfos)
            .Where(p_I => p_I.Solutions.Any(p_S => p_S.PixelConstants?.ExternalTextures.Any(p_T => p_T.Name == p_Parameter) == true))
            .Select(p_I => p_I.Key).ToHashSet();
    }
}
