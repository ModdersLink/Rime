using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Content.Mounting;
using RimeLib.Serialization;
using RimeLib.Shader;

namespace RimeLib.Cmd
{
    /// <summary>
    /// Which texture partitions a shader streams itself, read from the shader databases of the
    /// levels that ship it.
    ///
    /// A material with no texture parameters in its MeshVariationDatabase entry is painted by its
    /// shader, and the only record of what that shader binds is its StreamableTextures list in a
    /// level's shader database. Nothing in EBX names those textures, and they ship with the
    /// shader's users, so content carried onto a level that does not use the shader arrives
    /// without them and the client binds a null texture as soon as it draws the material (BF3:
    /// the A-10's cockpit, every jet's frame and glass).
    ///
    /// A level's database is `levels/&lt;level&gt;/&lt;level&gt;/shaderdb`, next to the ShaderGraph
    /// partitions it compiled. Databases are parsed on first use and kept, so a closure parses
    /// only the levels its shaders come from.
    /// </summary>
    public static class ShaderTextureIndex
    {
        private static readonly object m_Lock = new();

        // Shader database resource -> (shader name -> texture names), or null when it is not mounted
        // or cannot be read.
        private static readonly Dictionary<string, Dictionary<string, HashSet<string>>?> m_Databases = new(StringComparer.OrdinalIgnoreCase);

        private static IEngineMounter? m_BuiltFor;

        /// <summary>
        /// The texture partition names the shader in <paramref name="p_ShaderPartition"/> streams, over
        /// every mounted level that ships it. Slots the material fills (`external:Diffuse`) are not
        /// partitions and are left out: the MeshVariationDatabase binds those.
        /// </summary>
        public static IReadOnlyCollection<string> TexturesOf(IEngineMounter p_Mounter, string p_ShaderPartition, TextWriter p_Log)
        {
            lock (m_Lock)
            {
                if (!ReferenceEquals(m_BuiltFor, p_Mounter))
                {
                    m_Databases.Clear();
                    m_BuiltFor = p_Mounter;
                }

                var s_Result = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
                if (!p_Mounter.TryGetPartition(p_ShaderPartition, out var s_Partition))
                    return s_Result;

                var s_Superbundles = s_Partition.Variants.Select(p_V => p_V.GetContainedSuperbundle())
                    .Where(p_S => !string.IsNullOrEmpty(p_S)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(p_S => p_S, StringComparer.Ordinal);

                foreach (var s_Superbundle in s_Superbundles)
                {
                    var s_Database = Database(p_Mounter, DatabaseOf(s_Superbundle), p_Log);
                    if (s_Database == null || !s_Database.TryGetValue(p_ShaderPartition, out var s_Textures))
                        continue;

                    foreach (var s_Texture in s_Textures)
                    {
                        if (s_Texture.Contains(':'))
                            continue;
                        s_Result.Add(s_Texture.ToLowerInvariant());
                    }
                }

                return s_Result;
            }
        }

        /// <summary>`win32/levels/mp_007/mp_007` -> `levels/mp_007/mp_007/shaderdb`.</summary>
        private static string DatabaseOf(string p_Superbundle)
        {
            var s_Name = p_Superbundle.Replace('\\', '/');
            var s_Slash = s_Name.IndexOf('/');
            if (s_Slash > 0 && s_Name[..s_Slash].Equals("win32", StringComparison.OrdinalIgnoreCase))
                s_Name = s_Name[(s_Slash + 1)..];
            return (s_Name + "/shaderdb").ToLowerInvariant();
        }

        private static Dictionary<string, HashSet<string>>? Database(IEngineMounter p_Mounter, string p_Name, TextWriter p_Log)
        {
            if (m_Databases.TryGetValue(p_Name, out var s_Cached))
                return s_Cached;

            Dictionary<string, HashSet<string>>? s_Result = null;
            if (p_Mounter.TryGetResource(p_Name, out var s_Resource))
            {
                try
                {
                    var s_Resolver = EngineInterfaceRegistry.Create<IShaderResolver>(p_Mounter.GetEngineType());
                    s_Resolver.Initialize(s_Resource.FirstVariant, p_Mounter);

                    // Keys are shader names as the database spells them, sometimes prefixed with the
                    // render path (`ShaderRenderPath_Dx11:Vehicles/...`); the partition is the rest.
                    s_Result = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
                    foreach (var (s_Shader, s_Textures) in s_Resolver.GetTexturesByShader())
                    {
                        var s_Key = s_Shader[(s_Shader.LastIndexOf(':') + 1)..];
                        if (!s_Result.TryGetValue(s_Key, out var s_Set))
                            s_Result[s_Key] = s_Set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        s_Set.UnionWith(s_Textures);
                    }
                }
                catch (Exception s_Ex)
                {
                    p_Log.WriteLine($"WARN: could not read shader database '{p_Name}': {s_Ex.Message}");
                    s_Result = null;
                }
            }

            m_Databases[p_Name] = s_Result;
            return s_Result;
        }
    }
}
