using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Content.Mounting;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Cmd
{
    /// <summary>A mounted game's surface shaders, as stand-ins for another engine's.</summary>
    internal static class MountedShaders
    {
        public const string c_Skinned = "SkinnedMeshAsset";
        public const string c_Composite = "CompositeMeshAsset";
        public const string c_Rigid = "RigidMeshAsset";

        /// <summary>
        /// The shaders of the game's own mesh materials, with the textures its mesh variation
        /// databases bind; only its skinned meshes' where <paramref name="p_Skinned"/>.
        /// </summary>
        public static ShaderStandIns StandIns(IEngineMounter p_Game, IPartitionConverter p_Reader, IShaderBindings p_Bindings, bool p_Skinned = false) =>
            ByMesh(p_Game, p_Reader, p_Bindings)[p_Skinned ? c_Skinned : ""];

        /// <summary>
        /// The shaders of the game's own mesh materials by the kind of mesh they draw, as a shader
        /// has a skinned or composite permutation only where the game draws such a mesh with it:
        /// a skinned mesh's, a composite mesh's, a rigid or composite mesh's (under the rigid mesh
        /// asset's type) and any mesh's (under ""). Each with the textures the databases bind.
        /// </summary>
        public static IReadOnlyDictionary<string, ShaderStandIns> ByMesh(IEngineMounter p_Game, IPartitionConverter p_Reader, IShaderBindings p_Bindings)
        {
            var s_Primary = EngineInterfaceRegistry.Create<IPartitionImportReader>(p_Game.GetEngineType());
            var s_Pools = new[] { "", c_Skinned, c_Composite, c_Rigid }.ToDictionary(p_K => p_K, _ => new MaterialShaders());

            // Read a few at a time, and added in the order of their names.
            string[] Into(IObjectVariant p_Variant)
            {
                return s_Primary.ReadPrimaryTypeName(p_Variant) switch
                {
                    "MeshVariationDatabase" => [.. s_Pools.Keys],
                    c_Skinned => ["", c_Skinned],
                    c_Composite => ["", c_Composite, c_Rigid],
                    c_Rigid => ["", c_Rigid],
                    { } s_Type when s_Type.EndsWith("MeshAsset", StringComparison.Ordinal) => [""],
                    _ => [],
                };
            }

            var s_Meshes = p_Game.GetPartitions().OrderBy(p_P => p_P.Key, StringComparer.Ordinal).ToList()
                .AsParallel().AsOrdered().WithDegreeOfParallelism(System.Math.Min(8, Environment.ProcessorCount))
                .Select(p_P => (Name: p_P.Key, Variant: p_P.Value.FirstVariant, Into: Into(p_P.Value.FirstVariant)))
                .Where(p_P => p_P.Into.Length > 0)
                .Select(p_P => (p_P.Into, Parsed: p_Reader.FromPartitionObject(p_P.Name, p_P.Variant)));
            foreach (var (s_Into, s_Parsed) in s_Meshes)
            {
                foreach (var s_Pool in s_Into)
                    s_Pools[s_Pool].Add(p_Bindings, s_Parsed);
            }

            // The raw content an expansion shipped beside its levels is not drawn by them: its textures need not stream
            // (traincargo_01's create a level of one texel the device refuses).
            bool Drawn(InstanceRef p_Shader) =>
                !p_Game.TryGetPartitionByGuid(p_Shader.Partition, out var s_Name, out _) || !s_Name.StartsWith("xp_raw/", StringComparison.OrdinalIgnoreCase);
            return s_Pools.ToDictionary(p_P => p_P.Key, p_P => new ShaderStandIns(p_P.Value.ByShader().Where(p_S => Drawn(p_S.Key)).ToDictionary(p_S => p_S.Key, p_S => p_S.Value)));
        }
    }
}
