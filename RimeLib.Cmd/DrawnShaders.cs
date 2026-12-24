using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Cmd.Commands.Game;
using RimeLib.Cmd.Contexts;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Cmd
{
    /// <summary>
    /// The shaders a bundle's content draws with. A mesh draws with what its mesh variation database
    /// entries bind (a material variation's shader, if it has one, replaces the material's), so the shaders mesh
    /// partitions reference count only through those entries, or where a mesh is drawn without them
    /// (mesh particles). A drawn material that names no shader draws with the engine's default mesh shader
    /// (Systems/Mesh/DefaultShader), so that one counts for it.
    /// </summary>
    internal sealed class DrawnShaders
    {
        private readonly IEngineMounter m_Mounter;
        private readonly Func<string, bool> m_IsShader;
        private readonly IPartitionConverter m_Converter;
        private readonly IMeshVariationRules m_Rules;
        private readonly Dictionary<GUID, DatabasePartitionBase?> m_Partitions = new();
        private readonly HashSet<string> m_Shaders = new(StringComparer.OrdinalIgnoreCase);
        private const string c_DefaultMeshShader = "systems/mesh/defaultshader";

        private DrawnShaders(IEngineMounter p_Mounter, IPartitionConverter p_Reader, Func<string, bool> p_IsShader)
        {
            m_Mounter = p_Mounter;
            m_IsShader = p_IsShader;
            m_Converter = p_Reader;
            m_Rules = EngineInterfaceRegistry.Create<IMeshVariationRules>(p_Mounter.GetEngineType());
        }

        public static HashSet<string> Of(BundleBuildingContext p_Bundle, IEngineMounter p_Mounter, IPartitionConverter p_Reader, Func<string, bool> p_IsShader)
        {
            var s_Walk = new DrawnShaders(p_Mounter, p_Reader, p_IsShader);
            var s_Own = new List<DatabasePartitionBase>();
            foreach (var s_Partition in BundlePartitionVariant.All(p_Bundle).ToList().AsParallel().AsOrdered().Select(p_P => Parsed(p_P.Key, p_P.Value)).OfType<DatabasePartitionBase>())
            {
                s_Walk.m_Partitions[s_Partition.PartitionGuid] = s_Partition;
                s_Own.Add(s_Partition);
            }

            DatabasePartitionBase? Parsed(string p_Name, IObjectVariant p_Variant)
            {
                try
                {
                    return PartitionCache.Parse(p_Reader, p_Name, p_Variant);
                }
                catch (Exception)
                {
                    // An unparsable partition draws nothing here.
                    return null;
                }
            }

            foreach (var s_Partition in s_Own)
                s_Walk.Walk(s_Partition);

            return s_Walk.m_Shaders;
        }

        private void Walk(DatabasePartitionBase p_Partition)
        {
            if (p_Partition.PrimaryInstance != null && m_Rules.IsMesh(p_Partition.PrimaryInstance))
                return;

            foreach (var s_Instance in p_Partition.Instances.Where(p_I => p_I != null))
            {
                AddShaders(s_Instance);

                if (!m_Rules.UsesMeshesUnvaried(s_Instance))
                    continue;

                foreach (var (_, s_Ref) in AnalyzeRegistryCommand.References(s_Instance, s_Instance.GetType().Name, 0))
                {
                    if (Get(s_Ref.PartitionGuid) is { PrimaryInstance: { } s_Primary } s_Mesh && m_Rules.IsMesh(s_Primary))
                    {
                        foreach (var s_MeshInstance in s_Mesh.Instances.Where(p_I => p_I != null))
                            AddShaders(s_MeshInstance);
                    }
                }
            }

            foreach (var (_, _, s_Entry) in m_Rules.ReadEntries(p_Partition))
            foreach (var s_Material in m_Rules.GetMaterials(s_Entry))
            {
                var s_Drawn = new[] { s_Material.MaterialVariation, s_Material.Material }.Select(GetInstance).OfType<DataContainerBase>().ToList();
                if (s_Drawn.Count > 0 && !s_Drawn.Any(AddShaders) && m_IsShader(c_DefaultMeshShader))
                    m_Shaders.Add(c_DefaultMeshShader);
            }
        }

        // the shaders the instance references; false when it references none
        private bool AddShaders(DataContainerBase p_Instance)
        {
            var s_Any = false;
            foreach (var (_, s_Ref) in AnalyzeRegistryCommand.References(p_Instance, p_Instance.GetType().Name, 0))
            {
                if (m_Mounter.TryGetPartitionByGuid(s_Ref.PartitionGuid, out var s_Target, out _) && m_IsShader(s_Target.ToLowerInvariant()))
                {
                    m_Shaders.Add(s_Target.ToLowerInvariant());
                    s_Any = true;
                }
            }
            return s_Any;
        }

        private DataContainerBase? GetInstance(CtrRefBase p_Ref) =>
            p_Ref.IsNull() ? null : Get(p_Ref.PartitionGuid)?.Instances.FirstOrDefault(p_I => p_I != null && p_I.InstanceId == p_Ref.InstanceId);

        /// <summary>A partition of the bundle, or else the mounted one.</summary>
        private DatabasePartitionBase? Get(GUID p_Guid)
        {
            if (m_Partitions.TryGetValue(p_Guid, out var s_Partition))
                return s_Partition;

            s_Partition = null;
            try
            {
                if (m_Mounter.TryGetPartitionByGuid(p_Guid, out var s_Name, out var s_Mounted))
                    s_Partition = PartitionCache.Parse(m_Converter, s_Name, s_Mounted.FirstVariant);
            }
            catch (Exception)
            {
                // Unparsable: nothing drawn through it.
            }

            m_Partitions[p_Guid] = s_Partition;
            return s_Partition;
        }
    }
}
