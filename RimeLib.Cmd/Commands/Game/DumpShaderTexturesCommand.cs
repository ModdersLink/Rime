using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using RimeLib;
using RimeLib.Cmd.Attributes;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Frostbite;
using RimeLib.Frostbite;
using RimeLib.Shader;

namespace RimeLib.Cmd.Commands.Game
{
    /// <summary>
    /// Writes each shader's own textures out of a shaderdb, as JSON.
    ///
    /// A mesh whose MeshVariationDatabase entry carries no texture parameters is not untextured --
    /// its surface comes from the shader, which names the textures it streams in its StreamableTextures
    /// list. That list is the only place those bindings exist; nothing in EBX carries them.
    /// </summary>
    [CommandDescription("Dumps each shader's StreamableTextures from a shaderdb, as JSON.")]
    public class DumpShaderTexturesCommand : Command
    {
        [CommandArgument(Description = "The shaderdb resource name, e.g. levels/mp_001/mp_001/shaderdb")]
        public string? Name { get; set; }

        [CommandArgument(Description = "The output .json file")]
        public FileInfo? Destination { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (string.IsNullOrWhiteSpace(Name) || Destination is null)
            {
                p_Writer.WriteLine("Usage: dump_shader_textures <shaderdb-resource> <destination.json>");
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
                p_Writer.WriteLine("No render-path databases in shaderdb.");
                return false;
            }

            var s_Paths = EngineInterfaceRegistry.Create<IShaderDatabaseBuilder>(s_Mounter.GetEngineType()).ReadShaders(s_Resource.FirstVariant.ReadAll(), s_Mounter);
            var s_Shaders = new Dictionary<string, List<string>>();

            // register -> texture, per shader.
            //
            // A shader that bakes its own textures binds them to sampler registers, and the
            // register is the only thing in this format that says WHICH texture plays which role.
            // Emitted so the mapping can be VALIDATED against meshes whose diffuse is already
            // known from their material, instead of guessed at from filenames.
            var s_Registers = new Dictionary<string, Dictionary<string, string>>();

            foreach (var s_Path in s_Paths)
            {
                foreach (var s_Shader in s_Path.Shaders)
                {
                    // Per render path: a shader translated for one keeps its template's textures in the others.
                    var s_ShaderName = s_Paths.Count > 1 ? $"{s_Path.Name}:{s_Shader.Name}" : s_Shader.Name;

                    // The EXTERNAL slots too: a shader that streams nothing of its own can still
                    // declare parameters something else is expected to fill, and their names say
                    // what the surface actually wants ("external:Diffuse"). Without them a shader
                    // with no streamables looks like a shader with no textures.
                    var s_Names = s_Shader.StreamedTextures.Where(p_N => !string.IsNullOrWhiteSpace(p_N))
                        .Concat(s_Shader.StreamedParameters.Where(p_N => !string.IsNullOrWhiteSpace(p_N)).Select(p_N => "external:" + p_N)).ToList();

                    var s_ByRegister = new Dictionary<string, string>();
                    foreach (var s_Solution in s_Shader.Solutions)
                    foreach (var s_Constants in new[] { s_Solution.PixelConstants, s_Solution.VertexConstants })
                    foreach (var s_Texture in s_Constants?.Textures ?? [])
                    {
                        if (!string.IsNullOrWhiteSpace(s_Texture.Name))
                            s_ByRegister.TryAdd(s_Texture.Register.ToString(), s_Texture.Name);
                    }

                    if (s_ByRegister.Count > 0 && !s_Registers.ContainsKey(s_ShaderName))
                        s_Registers[s_ShaderName] = s_ByRegister;

                    // A render path can repeat a shader; the first list seen is enough.
                    if (s_Names.Count > 0 && !s_Shaders.ContainsKey(s_ShaderName))
                        s_Shaders[s_ShaderName] = s_Names;
                }
            }

            File.WriteAllText(Destination.FullName, JsonConvert.SerializeObject(new { shaders = s_Shaders, registers = s_Registers }));
            p_Writer.WriteLine($"Shader textures for {Name} written to {Destination.FullName} ({s_Shaders.Count} shaders).");

            return true;
        }
    }
}
