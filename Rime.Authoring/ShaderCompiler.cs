using System.Diagnostics;
using System.Security.Cryptography;
using fb;
using RimeLib.Content.Frostbite2_0.Frostbite.Bundles;
using RimeLib.Content.Frostbite2_0.Frostbite.Cas;
using RimeLib.Content.Frostbite2_0.Frostbite.Sb;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Db;
using RimeLib.IO;
using RimeLib.Shader.Frostbite2_0.Frostbite;
using RimeLib.Shader.Frostbite2_0.Frostbite.Solutions;

namespace Rime.Authoring;

internal sealed class ShaderCompiler
{
    const uint c_Rigid = 0xc83353e0;
    const uint c_RigidShader = 0x79a7b4cb;
    const uint c_SkinnedShader = 0xf9c069e6;
    const uint c_CompositeShader = 0xdddf648f;

    readonly string m_Data;
    readonly ProcessStartInfo m_Command;
    readonly Dictionary<uint, string> m_Materials = new();
    readonly Dictionary<(string, string), string> m_Programs = new();

    internal ShaderCompiler(string p_Directory, string p_Game, string p_Compiler)
    {
        m_Data = Path.GetFullPath(Path.Combine(p_Game, "Data"));
        var s_DLL = Path.GetFullPath(Path.Combine(p_Game, "vubin", "d3dcompiler_47.dll"));
        var s_Wine = !OperatingSystem.IsWindows();
        m_Command = new ProcessStartInfo(s_Wine ? "wine" : Path.GetFullPath(p_Compiler))
        {
            UseShellExecute = false,
            WorkingDirectory = p_Directory,
            RedirectStandardError = true
        };
        if (s_Wine)
        {
            m_Command.ArgumentList.Add(Path.GetFullPath(p_Compiler));
            m_Command.Environment["WINEDEBUG"] = "-all";
            m_Command.Environment["WINEDLLOVERRIDES"] = "d3dcompiler_47=n,b";
        }
        m_Command.ArgumentList.Add(s_Wine ? "Z:" + s_DLL : s_DLL);
    }

    string Queue(string p_Profile, byte[] p_Input)
    {
        var s_Name = m_Command.ArgumentList.Count.ToString();
        File.WriteAllBytes(Path.Combine(m_Command.WorkingDirectory, s_Name), p_Input);
        m_Command.ArgumentList.Add(p_Profile);
        m_Command.ArgumentList.Add(s_Name);
        m_Command.ArgumentList.Add(s_Name + ".bin");
        return Path.Combine(m_Command.WorkingDirectory, s_Name + ".bin");
    }

    internal string Texture(string p_Data)
    {
        const string c_Prefix = "data:image/png;base64,";
        if (!p_Data.StartsWith(c_Prefix, StringComparison.Ordinal))
            throw new InvalidDataException("A material texture must be an embedded PNG.");
        return Queue("png", Convert.FromBase64String(p_Data[c_Prefix.Length..]));
    }

    internal void Surface(string p_Name, string? p_Source) =>
        m_Materials.Add(Utils.HashQuickLowerCase(p_Name), p_Source ?? "float4 MaterialColor(float2 UV) { return 1.0; }");

    ShaderDatabaseContainer ReadTemplates()
    {
        var s_Path = Path.Combine(m_Data, "Win32", "Levels", "MP_Subway", "MP_Subway");
        using var s_Reader = new RimeReader(File.OpenRead(s_Path + ".toc"));
        var s_Toc = new TableOfContents<SuperbundleLayout>(s_Reader);
        var s_Level = s_Toc.Layout.Bundles.Single(b => b.Id.Equals("win32/levels/mp_subway/mp_subway", StringComparison.OrdinalIgnoreCase));
        using var s_Stream = new RimeReader(File.OpenRead(s_Path + ".sb"));
        s_Stream.Seek(s_Level.Offset, SeekOrigin.Begin);
        var (s_Bundle, _) = DbObjectConverter.FromDbObjectReader<CasBundle>(s_Stream, s_Level.Size);
        var s_Resource = s_Bundle.ResourceEntries.Single(r => r.Name.Equals("levels/mp_subway/mp_subway/shaderdb", StringComparison.OrdinalIgnoreCase));
        var s_Catalog = new Catalog(Path.Combine(m_Data, "cas.cat"));
        using var s_Database = new ZlibRimeReader(s_Catalog.ReadEntry(s_Resource.Hash));
        return new ShaderDatabaseContainer(s_Database);
    }

    internal byte[] Compile(Asset p_Asset)
    {
        var s_Container = ReadTemplates();
        var (s_Shader, s_Declaration) = p_Asset.Bones is { Length: > 0 }
            ? (c_SkinnedShader, Geometry.SkinHash)
            : PhysicsAssets.IsBreakable(p_Asset)
                ? (c_CompositeShader, Geometry.CompositeHash)
                : (c_RigidShader, c_Rigid);

        var s_Finish = new List<Action>();
        foreach (var s_Db in s_Container.Databases.Values)
        {
            var s_Rigid = s_Db.ShaderInfos.Single(i => i.Key == c_RigidShader);
            var s_Template = s_Db.ShaderInfos.Single(i => i.Key == s_Shader);
            var s_Rows = s_Template.Solutions.Where(s => s.State.GeometryDeclarationHash == s_Declaration).ToArray();
            if (s_Rows.Length == 0)
                throw new InvalidDataException($"Missing shader for declaration {s_Declaration:x8}.");

            foreach (var (s_Key, s_Source) in m_Materials)
            {
                var s_Info = ShaderDatabase.Clone(s_Rigid);
                s_Info.Key = s_Key;
                s_Info.SolutionIndices.Clear();
                s_Info.StreamableExternalTextures = [s_Info.StreamableExternalTextures.Single(t => t.ParameterName == "Diffuse")];
                foreach (var s_Row in s_Rows)
                {
                    var s_Copy = ShaderDatabase.Clone(s_Row);
                    s_Copy.State = ShaderDatabase.Clone(s_Row.State);
                    s_Copy.State.SurfaceShaderNameHash = s_Key;
                    s_Copy.StateHash = s_Copy.State.Hash;
                    if (s_Copy.State.Mode == ShaderRenderMode.ShaderRenderMode_DeferredShadingGBufferLayout0)
                    {
                        var s_Pixel = s_Rigid.Solutions.Single(s => s.State.GeometryDeclarationHash == c_Rigid &&
                            s.State.Mode == s_Copy.State.Mode && s.State.ObjectLighting == s_Copy.State.ObjectLighting &&
                            s.State.InstancingMethod == s_Copy.State.InstancingMethod);
                        s_Finish.Add(CompilePixel(s_Db, s_Pixel, s_Copy, s_Source));
                    }
                    s_Info.SolutionIndices.Add(checked((ushort)s_Db.Solutions.Count));
                    s_Db.Solutions.Add(s_Copy);
                }
                s_Db.ShaderInfos.Add(s_Info);
            }
        }

        using var s_Process = Process.Start(m_Command)!;
        var s_Errors = s_Process.StandardError.ReadToEnd();
        s_Process.WaitForExit();
        if (s_Process.ExitCode != 0)
            throw new InvalidDataException($"Material compilation failed. {s_Errors.Trim()}");
        foreach (var s_Complete in s_Finish)
            s_Complete();

        // Copy only the new surfaces and the records that they reference.
        var s_Merger = new ShaderDatabaseMerger(m_Materials.Keys, false);
        s_Merger.Add(s_Container);
        var s_Result = s_Merger.Result(new ShaderDatabaseContainer());
        if (!s_Result.Serialize(out var s_Data))
            throw new InvalidDataException("Could not write shader database.");
        var s_Check = new ShaderDatabaseContainer();
        s_Check.Deserialize(s_Data!);
        if (s_Check.Databases.Values.Any(d => d.ShaderInfos.Count != m_Materials.Count ||
            d.Solutions.Any(s => s.StateHash != s.State.Hash)))
            throw new InvalidDataException("Shader database readback failed.");
        return s_Data!;
    }

    Action CompilePixel(ShaderDatabase p_Db, ShaderSolution p_Template, ShaderSolution p_Row, string p_Source)
    {
        var s_Profile = p_Db.RenderPath == ShaderRenderPath.ShaderRenderPath_Dx11 ? "ps_5_0" : "ps_4_1";
        var s_Hlsl = SurfaceSource(p_Row.State, p_Source);
        if (!m_Programs.TryGetValue((s_Profile, s_Hlsl), out var s_Output))
        {
            s_Output = Queue(s_Profile, System.Text.Encoding.UTF8.GetBytes(s_Hlsl));
            m_Programs.Add((s_Profile, s_Hlsl), s_Output);
        }

        // Preserve the probe constants and sampler slots from the original pass.
        var s_Constants = ShaderDatabase.Clone(p_Template.PixelConstants!);
        var s_Color = s_Constants.ExternalValues.Single();
        s_Color.Name = "Color";
        s_Color.Handle = Utils.HashQuickLowerCase(s_Color.Name);
        s_Color.Required = false;
        s_Color.DefaultValue = new Vec4 { x = 1, y = 1, z = 1, w = 1 };
        var s_Diffuse = s_Constants.ExternalTextures.Single(t => t.Name == "Diffuse");
        s_Diffuse.Required = false;
        s_Constants.ExternalTextures = [s_Diffuse];
        p_Row.PixelConstantsIndex = p_Db.Constants.Count;
        p_Db.Constants.Add(s_Constants);

        var s_Pixel = ShaderDatabase.Clone(p_Template.PixelPermutation!);
        p_Row.PixelPermutationIndex = p_Db.PixelPermutations.Count;
        p_Db.PixelPermutations.Add(s_Pixel);
        return () =>
        {
            var s_Code = File.ReadAllBytes(s_Output);
            s_Pixel.Guid = new Guid(SHA256.HashData(s_Code).AsSpan(0, 16));
            s_Pixel.ShaderBytecode = s_Code;
            // Look up STAT in the DXBC chunk table. A user string can also contain "STAT".
            var s_Count = BitConverter.ToInt32(s_Code, 28);
            var s_Statistics = Enumerable.Range(0, s_Count).Select(i => BitConverter.ToInt32(s_Code, 32 + i * 4))
                .Single(offset => s_Code.AsSpan(offset, 4).SequenceEqual("STAT"u8));
            s_Pixel.InstructionCount = BitConverter.ToUInt32(s_Code, s_Statistics + 8);
        };
    }

    static string SurfaceSource(ShaderSolutionState p_State, string p_Source)
    {
        var s_Probe = p_State.ObjectLighting == ShaderObjectLighting.ShaderObjectLighting_LightProbe;
        var s_Buffer = p_State.InstancingMethod == ShaderInstancingMethod.ShaderInstancingMethod_DxBuffer;
        var s_Rigid = p_State.GeometryDeclarationHash == c_Rigid;
        var s_Inputs = new List<string>();
        void Input(string p_Name) => s_Inputs.Add($"float4 {p_Name} : TEXCOORD{s_Inputs.Count};");

        if (p_State.GeometryDeclarationHash == Geometry.SkinHash)
            Input("vertexColor");
        if (s_Probe && s_Buffer)
        {
            Input("probeR");
            Input("probeG");
            Input("probeB");
            Input("probeO");
        }
        if (s_Rigid)
            Input("normal");
        else
        {
            Input("world");
            Input("rowX");
            Input("rowY");
            Input("rowZ");
        }
        Input("uv");
        var s_Normal = s_Rigid ? "input.normal.xyz" : "float3(input.rowX.z, input.rowY.z, input.rowZ.z)";
        return $$"""
            #define PROBE {{(s_Probe ? 1 : 0)}}
            #define BUFFER_INSTANCES {{(s_Buffer ? 1 : 0)}}

            cbuffer Material : register(b1)
            {
                float4 Tint;
            };

            Texture2D Pattern : register(t1);
            SamplerState SurfaceSampler : register(s0);

            #if PROBE && !BUFFER_INSTANCES
            cbuffer Lighting : register(b0)
            {
                float4 shR;
                float4 shG;
                float4 shB;
                float4 shO;
            };
            #endif

            #line 1 "MaterialGraph"
            {{p_Source}}
            #line 1 "Surface"

            struct PixelInput
            {
                float4 position : SV_Position;
                {{string.Join("\n", s_Inputs)}}
            };

            struct PixelOutput
            {
                float4 target0 : SV_Target0;
                float4 target1 : SV_Target1;
                float4 target2 : SV_Target2;
                float4 target3 : SV_Target3;
            };

            PixelOutput Main(PixelInput input)
            {
                float2 uv = input.uv.xy;
                float3 color = Pattern.Sample(SurfaceSampler, uv).rgb * Tint.rgb * MaterialColor(uv).rgb;
                float3 normal = normalize({{s_Normal}});
                PixelOutput output;
                output.target0 = float4(normal * 0.5 + 0.5, 0.5);
                output.target1 = sqrt(max(float4(color, 0.16), 0.0));
                output.target2 = float4(0.0, 0.0, 0.0117647, 0.0);
                output.target3 = float4(0.0, 0.0, 0.0, 1.0 / 255.0);
            #if PROBE
                float4 direction = float4(normal, 1.0);
            #if BUFFER_INSTANCES
                float3 light = float3(dot(direction, input.probeR),
                                      dot(direction, input.probeG),
                                      dot(direction, input.probeB));
                output.target2.x = dot(direction, input.probeO);
            #else
                float3 light = float3(dot(direction, shR),
                                      dot(direction, shG),
                                      dot(direction, shB));
                output.target2.x = dot(direction, shO);
            #endif
                light = max(light, 0.0) * 0.125;
                float peak = max(max(light.r, light.g), max(light.b, 0.000001));
                float scale = ceil(min(peak, 1.0) * 255.0) / 255.0;
                output.target3 = float4(light / scale, scale);
            #endif
                return output;
            }
            """;
    }
}
