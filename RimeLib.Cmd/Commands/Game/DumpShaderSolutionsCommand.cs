using System.IO;
using System.Linq;
using RimeLib;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Frostbite;
using RimeLib.Frostbite;
using RimeLib.Shader;

namespace RimeLib.Cmd.Commands.Game
{
    [CommandDescription("Dumps every solution of a shader in a shaderdb: its Technique, ColorScale, BoolPermutation, Mode and StateHash.")]
    public class DumpShaderSolutionsCommand : Command
    {
        // Use it to check which techniques a level's shaderdb actually compiled for a given shader,
        // camo against plain for instance.
        [CommandArgument(Description = "The shaderdb resource name, e.g. levels/mp_017/mp_017/shaderdb")]
        public string? Name { get; set; }

        [CommandArgument(Description = "Shader name (or substring), e.g. Vehicles/M1A2/M1A2_Frame_Main")]
        public string? Shader { get; set; }

        [CommandArgument(Description = "Optional directory to write the bytecode into", Optional = true)]
        public string? Destination { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Shader))
            {
                p_Writer.WriteLine("Usage: dump_shader_solutions <resource> <shader-name-or-substring>");
                return false;
            }

            var s_Mounter = ((GameContext)p_Context).GetMounter();
            if (!s_Mounter.TryGetResource(Name!, out var s_Resource) || s_Resource.FirstVariant == null)
            {
                p_Writer.WriteLine($"Could not find shaderdb resource ({Name}).");
                return false;
            }

            if (s_Resource.FirstVariant.GetResourceType() is not (ResourceType.DxShaderDatabase or ResourceType.IShaderDatabase))
            {
                p_Writer.WriteLine("Shaderdb parsed to null / no databases.");
                return false;
            }

            var s_Builder = EngineInterfaceRegistry.Create<IShaderDatabaseBuilder>(s_Mounter.GetEngineType());
            var s_Paths = s_Builder.ReadShaders(s_Resource.FirstVariant.ReadAll(), s_Mounter);
            var s_Needle = Shader!.ToLowerInvariant();
            var s_Matched = 0;

            foreach (var s_Path in s_Paths)
            {
                foreach (var s_Shader in s_Path.Shaders)
                {
                    if (!s_Shader.Name.ToLowerInvariant().Contains(s_Needle)) continue;
                    s_Matched++;

                    p_Writer.WriteLine($"SHSOL-SHADER: [{s_Path.Name}] {s_Shader.Name}  solutions={s_Shader.Solutions.Count}");

                    foreach (var s_Solution in s_Shader.Solutions)
                    {
                        var s_State = s_Solution.State;
                        static string Known(object? p_Value) => p_Value?.ToString() ?? "?";
                        p_Writer.WriteLine(
                            $"  SHSOL: tech={Known(s_State.Technique)} colorScale={Known(s_State.ColorScale)} " +
                            $"boolPerm={s_State.BoolPermutation} mode={Known(s_State.Mode)} " +
                            $"objLight={Known(s_State.ObjectLighting)} decl=0x{s_State.DeclarationHash:X} space={Known(s_State.GeometrySpace)} " +
                            $"skin={Known(s_State.Skinning)} inst={Known(s_State.Instancing)} outdoor={s_State.OutdoorLightEnable}/{s_State.OutdoorLightShadowmapMethod}/" +
                            $"{s_State.OutdoorLightShadowmapQuality}/{s_State.OutdoorLightTransparencyShadowmapEnable}/{s_State.OutdoorLightMultisampleCount} " +
                            $"vsf=0x{s_State.VertexFragmentHash:X} stateHash=0x{s_Solution.StateHash:X}" +
                            (s_State.Packed is { } s_Packed ? $" packed=0x{s_Packed.State:X}/0x{s_Packed.Flags:X} quality={s_Packed.Quality}" : ""));

                        // The COMPILED BYTECODE. It is not in systems/shaderprogramdb -- that
                        // holds only engine passes (Sky, deferred lighting, tonemap). Each surface
                        // shader carries its own compiled program here, inside its solution's
                        // permutation, which is why a search of the program database found nothing.
                        foreach (var (s_StageName, s_Stage) in new[] { ("PixelPermutation", s_Solution.Pixel), ("VertexPermutation", s_Solution.Vertex) })
                        {
                            if (s_Stage == null)
                                continue;

                            var s_Bytes = s_Stage.Bytecode;
                            var s_Magic = s_Bytes.Length >= 4 ? System.Text.Encoding.ASCII.GetString(s_Bytes, 0, 4) : "-";

                            p_Writer.WriteLine($"    {s_StageName}: {s_Bytes.Length} bytes, " +
                                $"magic='{s_Magic}', instructions={s_Stage.InstructionCount}" + (s_StageName == "PixelPermutation" ? $", outputs={s_Stage.Outputs}" : ""));

                            if (s_Bytes.Length > 0 && Destination != null)
                            {
                                // A folder per shader: the state hash alone is the same for shaders drawn alike.
                                var s_Folder = Path.Combine(Destination, s_Shader.Name.ToLowerInvariant().Replace('/', '+'));
                                Directory.CreateDirectory(s_Folder);

                                File.WriteAllBytes(Path.Combine(s_Folder,
                                    $"{s_StageName}.{s_Solution.StateHash:X}.bin"), s_Bytes);
                            }
                        }

                        // The baked float constants. A generated terrain shader's per-layer UV
                        // scale lives here and nowhere else. Printed with their register index,
                        // because the index is what the shader indexes them by.
                        foreach (var (s_Which, s_Constants) in new[] { ("PixelConstants", s_Solution.PixelConstants), ("VertexConstants", s_Solution.VertexConstants) })
                        {
                            if (s_Constants == null)
                                continue;

                            // What the engine sets by name: a parameter missing here is one the draw's own value never reaches.
                            if (s_Constants.ExternalTextures.Count > 0)
                                p_Writer.WriteLine($"    {s_Which} ExternalTextures: " + string.Join(" ", s_Constants.ExternalTextures.Select(p_T =>
                                    $"{p_T.Name}:{p_T.Handle}:{p_T.Slot}:{p_T.Required}")));
                            if (s_Constants.ExternalValues.Count > 0)
                                p_Writer.WriteLine($"    {s_Which} ExternalValues: " + string.Join(" ", s_Constants.ExternalValues.Select(p_V =>
                                    $"{p_V.Name}:{p_V.Handle}:{p_V.Slot}:{p_V.ArraySize}:{p_V.Size}:{p_V.Required}:{p_V.Reserved}={string.Join(",", p_V.Default)}")));

                            var s_Index = s_Constants.ValueStart;
                            foreach (var s_Value in s_Constants.Values)
                            {
                                p_Writer.WriteLine($"    {s_Which}[c{s_Index}] = " +
                                    $"{s_Value[0]}, {s_Value[1]}, {s_Value[2]}, {s_Value[3]}");
                                s_Index++;
                            }
                        }
                    }
                }
            }

            p_Writer.WriteLine($"SHSOL-DONE: {Name} '{Shader}' matched={s_Matched}");
            return true;
        }
    }
}
