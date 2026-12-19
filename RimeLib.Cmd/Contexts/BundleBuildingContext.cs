using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using RimeLib.Cmd.Commands.BundleBuilding;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Mounting;
using RimeLib.Extensions;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;
using RimeLib.Shader;
using RimeLib.Terrain.Resources;
using RimeLib.Texture.Images;
using RimeLib.Utils;

namespace RimeLib.Cmd.Contexts
{
    public class BundleBuildingContext : ExecutionContext
    {
        /// <summary>
        /// TODO: Move this
        /// </summary>
        internal class ResourceFileReader : SbBuildingContext.FileReader, IResourceObject
        {
            private readonly ResourceType m_ResourceType;
            private readonly ResourceRef m_ResourceId;
            private readonly byte[]? m_Meta;

            public ResourceFileReader(string p_Path, ResourceType p_ResourceType, string p_Name, byte[]? p_Meta = null) : base(p_Path)
            {
                m_ResourceType = p_ResourceType;
                m_ResourceId = new ResourceRef(p_Name, this);
                m_Meta = p_Meta;
            }

            public ResourceType GetResourceType()
            {
                return m_ResourceType;
            }

            public bool TryGetMeta([NotNullWhen(true)] out byte[]? p_Meta)
            {
                // A MeshSet keeps the length of its relocation table in meta field f2. Returning
                // nothing here makes the engine relocate no pointers at all, which is a crash at
                // load rather than a missing detail.
                p_Meta = m_Meta;
                return m_Meta != null;
            }

            public ResourceRef GetId(string? p_Name = null)
            {
                return m_ResourceId;
            }
        }

        /// <summary>
        /// TODO: Move this
        /// </summary>
        protected readonly string m_BundleName;

        protected BundleBuilder m_Builder;

        protected DataContainerBase? m_GeneratedRegistry;

        /// <summary>
        /// Whether added meshes bring the textures that any mounted mesh variation database binds
        /// for them. Off when the bundle derives its own database, which adds what its entries bind.
        /// </summary>
        public bool BindMeshVariationTextures { get; set; } = true;

        public BundleBuildingContext(SbBuildingContext p_Parent, string p_BundleName)
        {
            Parent = p_Parent;
            m_BundleName = p_BundleName;

            // A bundle built before into the superbundle is added to, as a level's main bundle gets its
            // shader database once its sub-worlds have noted the shaders they draw.
            m_Builder = p_Parent.GetBuiltBundle(p_BundleName) is { } s_Built ? BundleBuilder.From(s_Built) : BundleBuilder.Create(m_BundleName);

            RegisterCommand<AddChunkCommand>();
            RegisterCommand<AddExistingChunkCommand>();
            RegisterCommand<AddCasChunkCommand>();
            RegisterCommand<RemoveChunkCommand>();
            RegisterCommand<ListChunksCommand>();
            RegisterCommand<AddResourceCommand>();
            RegisterCommand<AddExistingResourceCommand>();
            RegisterCommand<AddExistingResourceWithChunksCommand>();
            RegisterCommand<ReplaceResourceCommand>();
            RegisterCommand<ReplaceResourceAsCommand>();
            RegisterCommand<RemoveResourceCommand>();
            RegisterCommand<RemoveTerrainCommand>();

            if (EngineInterfaceRegistry.IsSupported<ITerrainDecalsConverter>(p_Parent.EngineType))
                RegisterCommand<ReplaceTerrainDecalsCommand>();
                RegisterCommand<ReplaceTerrainHeightsCommand>();

            RegisterCommand<ListResourcesCommand>();
            RegisterCommand<AddPartitionCommand>();
            RegisterCommand<AddRawPartitionCommand>();
            RegisterCommand<RaiseWaterPhysicsCommand>();
            RegisterCommand<SetReferenceCommand>();
            RegisterCommand<AddMinimapCommand>();
            RegisterCommand<AddSubWorldCommand>();
            RegisterCommand<BuildGameModeCommand>();
            RegisterCommand<BuildEmitterSystemCommand>();
            RegisterCommand<AddTemplateVisualTerrainCommand>();
            RegisterCommand<ClonePartitionFreshCommand>();
            RegisterCommand<MeshVariationDbAddEntryCommand>();
            RegisterCommand<MeshVariationDbAddAllCommand>();
            RegisterCommand<StripSbLevelChunksCommand>();
            RegisterCommand<CapTextureCommand>();

            var s_EngineType = p_Parent.EngineType;

            if (EngineInterfaceRegistry.IsSupported<IPartitionConverter>(s_EngineType) &&
                EngineInterfaceRegistry.IsSupported<IPartitionGenerator>(s_EngineType))
            {
                RegisterCommand<AddJsonPartitionCommand>();
                RegisterCommand<ConvertSoundConfigurationCommand>();
            }

            if (EngineInterfaceRegistry.IsSupported<IEbxTypeLibrary>(s_EngineType) &&
                EngineInterfaceRegistry.IsSupported<IPartitionGenerator>(s_EngineType))
            {
                RegisterCommand<ReferenceConvertedPartitionCommand>();
                RegisterCommand<AddConvertedShadersCommand>();
                RegisterCommand<AddTranslatedShadersCommand>();
            }

            if (EngineInterfaceRegistry.IsSupported<IPartitionConverter>(s_EngineType))
            {
                RegisterCommand<ReferenceExistingPartitionCommand>();
                RegisterCommand<ReferenceBundlePartitionsCommand>();
            }

            RegisterCommand<RemovePartitionCommand>();
            RegisterCommand<ListPartitionsCommand>();

            if (EngineInterfaceRegistry.IsSupported<ITextureCodec>(s_EngineType))
            {
                RegisterCommand<AddDdsTextureCommand>();
            }

            RegisterCommand<BuildCommand>();
            RegisterCommand<CloneBundleCommand>();
            RegisterCommand<AddDependencyBundleCommand>();
            RegisterCommand<AddLoadedContentCommand>();
            RegisterCommand<AddDependencySuperbundleCommand>();
            RegisterCommand<AddScenarioBundleCommand>();

            if (EngineInterfaceRegistry.IsSupported<IShaderResolver>(s_EngineType))
            {
                RegisterCommand<ResolveShaderTexturesCommand>();
            }

            RegisterCommand<ExportBundleContentsCommand>();
            RegisterCommand<GenerateRegistryContainerCommand>();
            RegisterCommand<DeriveRegistryContainerCommand>();
            RegisterCommand<BuildMeshVariationDbCommand>();
            RegisterCommand<AddShaderTexturesCommand>();
            RegisterCommand<HoistContentCommand>();
            RegisterCommand<AddVariationEntriesCommand>();
            RegisterCommand<BuildShaderDatabaseCommand>();
            RegisterCommand<BuildShaderSliceCommand>();
            RegisterCommand<CollectDrawnShadersCommand>();
            RegisterCommand<ShaderCoverageCommand>();
            RegisterCommand<BuildMaterialGridCommand>();
            RegisterCommand<CompareRegistryContainersCommand>();
            RegisterCommand<EmitSubworldRegistryCommand>();
            RegisterCommand<KeepOnlyPartitionCommand>();
        }

        public bool Cas()
        {
            var s_SbBuildingContext = Parent as SbBuildingContext;
            if (s_SbBuildingContext == null)
                throw new System.Exception();

            return s_SbBuildingContext.Cas();
        }

        public override string GetShortDescription()
        {
            var s_Chunks = m_Builder.GetChunks().Count;
            var s_Resources = m_Builder.GetResources().Count;
            var s_Partitions = m_Builder.GetPartitions().Count;

            return $"building bundle - {m_BundleName} - {s_Chunks} chunk{(s_Chunks == 1 ? "" : "s")} - {s_Resources} resource{(s_Resources == 1 ? "" : "s")} - {s_Partitions} partition{(s_Partitions == 1 ? "" : "s")}";
        }

        public override string GetLongDescription()
        {
            var s_Chunks = m_Builder.GetChunks().Count;
            var s_Resources = m_Builder.GetResources().Count;
            var s_Partitions = m_Builder.GetPartitions().Count;

            var s_Text = "Bundle Builder\n\n";
            s_Text += $"Bundle name: {m_BundleName}\n";
            s_Text += $"Chunks added: {s_Chunks}\n";
            s_Text += $"Resources added: {s_Resources}\n";
            s_Text += $"Partitions added: {s_Partitions}\n";

            return s_Text;
        }

        internal void AddChunk(GUID p_Guid, FileInfo p_File, string p_AssetName, int? p_FirstMip = null)
        {
            m_Builder.WithChunk(p_Guid, new SbBuildingContext.ChunkFileReader(((SbBuildingContext)Parent!).EngineType, p_File.FullName, p_AssetName, p_FirstMip));
        }

        internal void AddChunk(GUID p_Guid, FileInfo p_File, int p_AssetHash, int? p_FirstMip = null)
        {
            m_Builder.WithChunk(p_Guid, new SbBuildingContext.ChunkFileReader(((SbBuildingContext)Parent!).EngineType, p_File.FullName, p_AssetHash, p_FirstMip));
        }

        internal void AddChunk(GUID p_Guid, IChunkObject p_Object)
        {
            m_Builder.WithChunk(p_Guid, p_Object);
        }

        internal void RemoveChunk(GUID p_Guid)
        {
            m_Builder.RemoveChunk(p_Guid);
        }

        internal IReadOnlyDictionary<GUID, IChunkObject> GetChunks()
        {
            return m_Builder.GetChunks();
        }

        internal void AddResource(string p_Name, ResourceType p_Type, FileInfo p_File, byte[]? p_Meta = null)
        {
            m_Builder.WithResource(p_Name, new ResourceFileReader(p_File.FullName, p_Type, p_Name, p_Meta));
        }

        internal void AddResource(string p_Name, IResourceObject p_Object)
        {
            m_Builder.WithResource(p_Name, p_Object);
        }

        internal void RemoveResource(string p_Name)
        {
            m_Builder.RemoveResource(p_Name);
        }

        internal IReadOnlyDictionary<string, IResourceObject> GetResources()
        {
            return m_Builder.GetResources();
        }

        internal void AddPartition(string p_Name, FileInfo p_File)
        {
            m_Builder.WithPartition(p_Name, new SbBuildingContext.FileReader(p_File.FullName));
        }

        internal void AddPartition(string p_Name, IObjectVariant p_Partition)
        {
            m_Builder.WithPartition(p_Name, p_Partition);
        }

        internal void AddDbx(string p_Name, IObjectVariant p_Dbx)
        {
            m_Builder.WithDbx(p_Name, p_Dbx);
        }

        internal void AddJsonPartition(TextReader p_Reader, string? p_Name = null)
        {
            var s_Partitions = ((SbBuildingContext)Parent!).Partitions;
            var s_Converter = s_Partitions.Reader;
            var s_Generator = s_Partitions.Writer;

            var s_Partition = s_Converter.FromJsonStream(p_Reader);
            p_Name ??= s_Partition.Name.ToLowerInvariant();

            m_Builder.WithPartition(p_Name, new MemoryObject(s_Generator.ToBytes(s_Partition)));
        }

        // Injects a raw EBX partition binary byte for byte, bypassing the JSON converter, so the exact
        // structure the game built is preserved and the partition still realizes.
        internal void AddRawPartition(string p_Name, FileInfo p_File)
        {
            m_Builder.WithPartition(p_Name, new MemoryObject(File.ReadAllBytes(p_File.FullName)));
        }

        internal void AddRawPartitionBytes(string p_Name, byte[] p_Data)
        {
            m_Builder.WithPartition(p_Name, new MemoryObject(p_Data));
        }

        internal void RemovePartition(string p_Name)
        {
            m_Builder.RemovePartition(p_Name);
        }

        /// <summary>Puts the bytes in place of the partition of that name, or adds them when there is none.</summary>
        internal void ReplacePartition(string p_Name, byte[] p_Data)
        {
            RemovePartition(p_Name);
            AddRawPartitionBytes(p_Name, p_Data);
        }

        internal void SetGeneratedRegistry(DataContainerBase p_Registry)
        {
            m_GeneratedRegistry = p_Registry;
        }

        /// <summary>The generated or derived registry, as the engine's registry object.</summary>
        internal DataContainerBase? GetGeneratedRegistry()
        {
            return m_GeneratedRegistry ?? m_DerivedRegistry;
        }

        /// <summary>
        /// The registry derive_registry_container built, as the engine's own registry object (a
        /// RegistryContainer, or a NetworkRegistryAsset).
        /// </summary>
        private DataContainerBase? m_DerivedRegistry;

        internal string BundleName => m_BundleName;

        /// <summary>The bundle being built, for building blocks shared with the library (<c>RimeLib.Toolkit.Building</c>).</summary>
        internal BundleBuilder Builder => m_Builder;

        internal void SetDerivedRegistry(DataContainerBase p_Registry)
        {
            m_DerivedRegistry = p_Registry;
            m_GeneratedRegistry = null;
        }

        internal DataContainerBase? GetDerivedRegistry()
        {
            return m_DerivedRegistry;
        }

        /// <summary>
        /// TODO: Move this
        ///
        /// A mini MVDB goes in through AddRawPartitionBytes, and a MemoryObject is not an IObjectVariant,
        /// so generate_registry_container cannot parse it and never collects it. mvdb_add_all leaves the
        /// sliced MVDB's partition and primary instance guids here instead, for emit_subworld_registry to
        /// put in the SubWorld's AssetRegistry.
        /// </summary>
        private readonly List<(GUID Part, GUID Inst)> m_MeshVariationDbRegistryRefs = [];

        internal void AddMeshVariationDbRegistryRef(GUID p_Part, GUID p_Inst)
        {
            m_MeshVariationDbRegistryRefs.Add((p_Part, p_Inst));
        }

        internal IReadOnlyList<(GUID Part, GUID Inst)> GetMvdbRegistryRefs()
        {
            return m_MeshVariationDbRegistryRefs;
        }

        internal IReadOnlyDictionary<string, IReadableObject> GetPartitions()
        {
            return m_Builder.GetPartitions();
        }

        internal void AddDependencyBundle(string p_BundleName, bool p_Walked = false)
        {
            m_Builder.WithDependencyBundle(p_BundleName);
            if (p_Walked)
                m_WalkedDependencyBundles.Add(p_BundleName);
            Coverage = null;
        }

        /// <summary>
        /// Content already loaded where the bundle will be loaded that no mounted or built bundle names: a live
        /// patch bundle's target (a running game, its level built elsewhere). Left out like a dependency bundle's.
        /// </summary>
        internal void AddLoadedContent(IEnumerable<string> p_Partitions, IEnumerable<string> p_Resources)
        {
            m_LoadedPartitions.UnionWith(p_Partitions);
            m_LoadedResources.UnionWith(p_Resources);
            Coverage = null;
        }

        internal IReadOnlySet<string> GetLoadedPartitions() => m_LoadedPartitions;
        internal IReadOnlySet<string> GetLoadedResources() => m_LoadedResources;
        private readonly HashSet<string> m_LoadedPartitions = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> m_LoadedResources = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>What the dependency and scenario bundles carry; cleared when one is added.</summary>
        internal DependencyCoverage? Coverage { get; set; }

        /// <summary>
        /// Dependency bundles that are loaded but not self-contained: what they carry is left out,
        /// and what that content references is not, unless another dependency carries it.
        /// </summary>
        internal IReadOnlySet<string> GetWalkedDependencyBundles() => m_WalkedDependencyBundles;

        private readonly HashSet<string> m_WalkedDependencyBundles = new(StringComparer.OrdinalIgnoreCase);

        internal IEnumerable<string> GetDependencyBundles()
        {
            return m_Builder.Build().DependencyBundles;
        }

        // Scenarios never reach the builder. They only bound the closure, so they live here rather
        // than in the bundle being emitted.
        private readonly Dictionary<string, HashSet<string>> m_Scenarios = new(StringComparer.OrdinalIgnoreCase);

        internal void AddScenarioBundle(string p_Scenario, string p_BundleName)
        {
            if (!m_Scenarios.TryGetValue(p_Scenario, out var s_Bundles))
                m_Scenarios[p_Scenario] = s_Bundles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            s_Bundles.Add(p_BundleName);
            Coverage = null;
        }

        internal IReadOnlyDictionary<string, HashSet<string>> GetScenarios()
        {
            return m_Scenarios;
        }

        internal void AddDependencySuperbundle(string p_SuperbundleName)
        {
            m_Builder.WithDependencySuperbundle(p_SuperbundleName);
        }

        internal IEnumerable<string> GetDependencySuperbundles()
        {
            return m_Builder.Build().DependencySuperbundles;
        }

        /// <summary>
        /// Adds the image as a texture of the bundle's engine. A texture without a group takes the group
        /// of the target game's texture of the same name, or Default where the game has none: the
        /// engine's texture pools gate on the group, and the mesh texture bind path never uploads a
        /// texture whose group it cannot pool.
        /// </summary>
        internal void AddTexture(string p_Name, TextureImage p_Image, string? p_Group)
        {
            var s_SbContext = (SbBuildingContext)Parent!;
            var s_Codec = EngineInterfaceRegistry.Create<ITextureCodec>(s_SbContext.EngineType);

            p_Image.Group = p_Group ?? "Default";
            if (p_Group == null && s_SbContext.Target?.Game is { } s_Game && s_Game.TryGetResource(p_Name, out var s_Original))
            {
                try
                {
                    p_Image.Group = s_Codec.Decode(p_Name, s_Original.FirstVariant.ReadAll(), Array.Empty<byte>()).Group;
                }
                catch (InvalidDataException s_Error)
                {
                    throw new InvalidDataException($"The target game's texture {p_Name} has a header that gives no group: {s_Error.Message}", s_Error);
                }
            }

            var s_Resource = s_Codec.Encode(p_Image, p_Name);

            // Every original DxTexture entry carries 16 zero bytes of meta rather than none.
            m_Builder.WithResource(p_Name, new MemoryResource(p_Name, s_Resource.Header, ResourceType.DxTexture, s_Resource.Meta ?? new byte[16]));
            m_Builder.WithChunk(p_Image.ChunkId, new MemoryChunk(s_Resource.Chunk, null, unchecked((int)Frostbite.Utils.HashQuickLowerCase(p_Name))));
        }

        /// <param name="p_GameSource">Where the data came from, when it was built from game data (see IGameDerived).</param>
        internal void AddGeneratedResource(string p_Name, byte[] p_Data, ResourceType p_Type, byte[]? p_Meta, string? p_GameSource = null)
        {
            m_Builder.WithResource(p_Name, new MemoryResource(p_Name, p_Data, p_Type, p_Meta) { GameSource = p_GameSource });
        }

        internal BundleDescriptor Build()
        {
            return m_Builder.Build();
        }
    }
}
