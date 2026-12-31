using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using RimeLib.Cmd.Commands.SbBuilding;
using RimeLib.Content.Building;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;
using RimeLib.Utils;

namespace RimeLib.Cmd.Contexts
{
    public class SbBuildingContext : ExecutionContext
    {
        internal class FileReader : IReadableObject
        {
            private readonly string m_Path;

            public FileReader(string p_Path)
            {
                m_Path = p_Path;
            }

            public RimeReader GetReader()
            {
                var s_FileStream = File.Open(m_Path, FileMode.Open, FileAccess.Read, FileShare.Read);
                return new RimeReader(s_FileStream);
            }

            public long GetSize()
            {
                return new FileInfo(m_Path).Length;
            }
        }

        internal class ChunkFileReader : FileReader, IChunkObject
        {
            private readonly string? m_AssetName;
            private readonly int? m_AssetHash;
            private readonly int? m_FirstMip;
            private readonly EngineType m_Engine;

            public ChunkFileReader(EngineType p_Engine, string p_Path, string? p_AssetName, int? p_FirstMip = null) :
                base(p_Path)
            {
                m_Engine = p_Engine;
                m_AssetName = p_AssetName;
                m_FirstMip = p_FirstMip;
            }

            public ChunkFileReader(EngineType p_Engine, string p_Path, int? p_AssetHash, int? p_FirstMip = null) :
                base(p_Path)
            {
                m_Engine = p_Engine;
                m_AssetHash = p_AssetHash;
                m_FirstMip = p_FirstMip;
            }

            /// <summary>
            /// A texture chunk's meta, when one was supplied.
            ///
            /// `firstMip` is how the engine slices a texture chunk into D3D subresources: it says
            /// which mip the chunk's data starts at. Returning nothing leaves the mip chain
            /// undescribed, and CreateTexture2D then rejects the subresource array outright with
            /// E_INVALIDARG -- which is a malformed descriptor, not an allocation failure, and is
            /// exactly the error a rebuilt DDS produces. Chunks pulled from an existing bundle keep
            /// their own meta because the closure passes the mounted variant through; this is the
            /// path for a chunk added from a FILE, which had no way to carry one.
            /// </summary>
            public bool TryGetMeta([NotNullWhen(true)] out DbObject? p_Meta)
            {
                p_Meta = null;

                if (m_FirstMip == null)
                    return false;

                p_Meta = EngineInterfaceRegistry.Create<IChunkMetaWriter>(m_Engine).Create(m_AssetHash, m_FirstMip);
                return true;
            }

            public uint GetRangeStart()
            {
                return 0;
            }

            public uint GetRangeEnd()
            {
                return (uint)GetSize();
            }

            public uint GetLogicalOffset()
            {
                return 0;
            }

            public uint GetLogicalSize()
            {
                return (uint)GetSize();
            }

            public int? GetAssetNameHash()
            {
                if (m_AssetHash != null)
                    return m_AssetHash;

                if (m_AssetName == null)
                    return null;

                return (int)Frostbite.Utils.HashQuick(m_AssetName);
            }
        }

        public EngineType EngineType;

        /// <summary>The mounted game this superbundle is built for, whose content converted content uses; none where no game of its engine is mounted.</summary>
        internal (int Id, IEngineMounter Game)? Target { get; }

        /// <summary>The partition reader and writer of <see cref="Target"/>, or the engine's own without one.</summary>
        internal GamePartitions Partitions { get; }

        /// <summary>The types of <see cref="Target"/>, or none for the engine's default game.</summary>
        internal Assembly? Types => Target?.Game.GetGameTypes();

        /// <summary>An engine interface for <see cref="Target"/>, or for the engine's default game without one.</summary>
        internal T Create<T>() where T : IEngineInterface => Target is var (_, s_Game) ? s_Game.Create<T>() : EngineInterfaceRegistry.Create<T>(EngineType);

        /// <summary>The partition reader and writer of mounted game <paramref name="p_Id"/> when it has this engine, otherwise <see cref="Partitions"/>.</summary>
        internal GamePartitions PartitionsOf(int p_Id)
        {
            var s_Base = (BaseContext)Parent!;
            return s_Base.GetMounters().TryGetValue(p_Id, out var s_Game) && s_Game.GetEngineType() == EngineType ? s_Base.PartitionsOf(s_Game) : Partitions;
        }

        /// <summary>Per level partition built so far, the meshes its mesh variation database's keys cover.</summary>
        internal Dictionary<string, IReadOnlyCollection<string>> DerivedMeshes { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>The shaders the bundles built so far draw with, for a shader database built after them.</summary>
        internal HashSet<string> DrawnShaders { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// The partitions converted from another engine into the bundles built so far, by name: a later
        /// bundle loads with them and so references them rather than adding them, and derives its
        /// fields from what they hold.
        /// </summary>
        internal Dictionary<string, RimeLib.Serialization.DatabasePartitionBase> ConvertedPartitions { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>What <see cref="ConvertedPartitions"/> were converted from.</summary>
        internal List<RimeLib.Serialization.DatabasePartitionBase> ConvertedSources { get; } = new();

        /// <summary>
        /// The bundle whose converted partitions the others share: the first to convert, the level's,
        /// which the game loads before its sub-worlds. Sub-world bundles load beside each other and do
        /// not see each other's partitions, so each converts its own.
        /// </summary>
        internal string? SharedConversionBundle { get; set; }

        /// <summary>
        /// The subsets of the MeshSets the shared bundle converted, by source name, in the layouts they are written in:
        /// a later bundle does not write the mesh again, so its material variations draw these subsets as they are.
        /// </summary>
        internal Dictionary<string, IReadOnlyList<RimeLib.Toolkit.Conversion.ConvertedSubset>> ConvertedMeshSubsets { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// How the converted partitions' materials map to this engine's, once a converted closure
        /// has made it: the bundles share it, so the grid can be built for every material they use.
        /// </summary>
        internal RimeLib.Serialization.Conversion.MaterialMapping? ConvertedMaterials { get; set; }

        /// <summary>
        /// This engine's shaders, to stand in for the converted mesh materials' shaders, once a
        /// converted closure has learned them from the game of this engine mounted beside the source,
        /// by the kind of mesh they draw (see <see cref="MountedShaders.ByMesh"/>).
        /// </summary>
        internal IReadOnlyDictionary<string, RimeLib.Serialization.Conversion.ShaderStandIns>? ShaderStandIns { get; set; }

        /// <summary>The streaming groups of the textures of <see cref="Target"/>, which converted ones are put in.</summary>
        internal Lazy<IReadOnlyCollection<string>> TextureGroups { get; }

        /// <summary>
        /// Whether converted shaders' g-buffer pixel shaders are translated onto their stand-ins'
        /// (translate_shaders) rather than only stood in for.
        /// </summary>
        internal bool TranslateShaders { get; set; }

        /// <summary>The light at each of the source level's light probes (set_light_probes); null to leave its lighting assets out unless its radiosity is live.</summary>
        internal byte[]? LightProbes { get; set; }

        /// <summary>The source partitions whose objects go with what breaks near them (let_go), in lower case.</summary>
        internal HashSet<string> LetGo { get; } = new();

        /// <summary>The source's meshes its terrain scatters (scatter_meshes), in lower case, with the target's instancing methods they are drawn with.</summary>
        internal Dictionary<string, HashSet<int>> ScatteredMeshes { get; } = new();

        /// <summary>Name prefixes of the source's partitions no converted closure takes (leave_out).</summary>
        internal HashSet<string> LeftOut { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>The bundles the converted sub-worlds have the game load on Windows, which waits for one that is not there forever.</summary>
        internal HashSet<string> LoadedSubWorlds { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>The source's meshes its effects throw (throw_meshes).</summary>
        internal HashSet<string> ThrownMeshes { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Those of <see cref="ScatteredMeshes"/> a converted closure carried the shaders over for, as the target names them, in lower case.</summary>
        internal HashSet<string> DrawnScatteredMeshes { get; } = new();

        /// <summary>The meshes lit by baked lightmaps (set_lightmaps); null for none, all lit by the probes.</summary>
        internal byte[]? Lightmaps { get; set; }

        /// <summary>Where the levels converted place the meshes a lightmap can light, and those of the meshes, by partition, whose shaders take one.</summary>
        internal List<RimeLib.Serialization.Conversion.MeshPlacement> LitPlacements { get; } = new();
        internal HashSet<GUID> LightmappedMeshes { get; } = new();

        /// <summary>The converted meshes a subset or variation of which has no lightmapped solution: given a lightmap, it would not be drawn.</summary>
        internal HashSet<GUID> UnlightmappedMeshes { get; } = new();

        /// <summary>The target's shaders, by key, that converted ones are drawn as and that have lightmapped solutions.</summary>
        internal HashSet<uint> LightmappedTemplates { get; } = new();

        /// <summary>Whether converted levels keep the radiosity their own game solves as it runs (set_live_radiosity) in place of baked light.</summary>
        internal bool LiveRadiosity { get; set; }

        /// <summary>
        /// The converted shaders whose pixel shaders were translated, with the source shader database each is in,
        /// for add_translated_shaders to give them their entries. Their materials keep their own shaders.
        /// </summary>
        internal List<(string SourceDatabase, RimeLib.Content.Mounting.IEngineMounter Source, string SourceName, (string From, string To)? Move, RimeLib.Shader.TranslatedShader Shader)> TranslatedShaders { get; } = new();

        /// <summary>Shaders of one source database carried over whole, for add_translated_shaders to add to the level's.</summary>
        internal sealed record CarriedPart(string SourceDatabase, RimeLib.Content.Mounting.IEngineMounter Source, (string From, string To)? Move,
            IReadOnlyList<(string SourceName, string Name)> Shaders, byte[] Database);

        internal List<CarriedPart> CarriedShaders { get; } = new();

        /// <summary>The states each shader carried over draws in, by its name in the target.</summary>
        internal Dictionary<string, IReadOnlySet<RimeLib.Shader.CarriedState>> CarriedStates { get; } = new();

        /// <summary>The vertex declarations of those states, by hash.</summary>
        internal Dictionary<uint, byte[]> CarriedDeclarations { get; } = new();

        /// <summary>The reflection of the source level, with its texture's name there; null where none was found, looked for once.</summary>
        internal Lazy<(RimeLib.Shader.SceneReflection Reflection, string SourceTexture)?>? Reflection { get; set; }

        /// <summary>The vertex declarations the converted meshes' subsets are drawn with, as written.</summary>
        internal HashSet<uint> UsedDeclarations { get; } = new();

        /// <summary>Those of them each converted shader's subsets are drawn with, by its name in the target.</summary>
        internal Dictionary<string, HashSet<uint>> DeclarationsByShader { get; } = new();

        /// <summary>
        /// The source resources the converted closures met of a type not converted, by their name in
        /// the source, for a command that builds what they hold in this engine's form (an emitter
        /// system's atlas from the atlas textures).
        /// </summary>
        internal Dictionary<string, RimeLib.Content.Frostbite.ResourceType> UnconvertedResources { get; } = new(StringComparer.OrdinalIgnoreCase);

        protected string m_OutPath;
        protected string m_SbName;

        protected SuperbundleBuilder m_Builder;

        /// <summary>Where the data goes that the game does not have, if not into the superbundle.</summary>
        internal IContentStore? Store { get; }

        /// <summary>A whole chunk with these bytes.</summary>
        internal IChunkObject MakeChunk(GUID p_Id, byte[] p_Data, DbObject? p_Meta, int? p_AssetNameHash)
        {
            if (Store == null)
                return new MemoryChunk(p_Data, p_Meta, p_AssetNameHash);

            var s_Compress = p_Id.HasCompressionFlag();
            return new StoredChunk(Store, Store.Add(new MemoryStream(p_Data), s_Compress), s_Compress, p_Meta, p_AssetNameHash);
        }

        /// <summary>A whole chunk with the bytes of one of another game. A store that has it already is not given it again.</summary>
        internal IChunkObject MakeChunk(GUID p_Id, IChunkVariant p_Source, DbObject? p_Meta, int? p_AssetNameHash)
        {
            if (Store == null)
            {
                using var s_Reader = p_Source.GetReader();
                return new MemoryChunk(new SpooledBytes(s_Reader, s_Reader.Length), p_Meta, p_AssetNameHash);
            }

            if (p_Source.GetCompressedHash() is not { } s_Hash)
                return MakeChunk(p_Id, p_Source.ReadAll(), p_Meta, p_AssetNameHash);

            var s_Compress = p_Id.HasCompressionFlag();
            var s_Inputs = Sha1.FromData(RimeLib.Shader.KeptResults.Inputs(p_Writer =>
            {
                p_Writer.Write("chunk");
                p_Writer.Write(StoredLevel.c_ConverterVersion);
                p_Writer.Write(s_Hash.Hash);
                p_Writer.Write(s_Compress);
            }));
            var s_Data = Store.Convert(s_Inputs, () =>
            {
                using var s_Reader = p_Source.GetReader();
                return Store.Add(s_Reader, s_Compress);
            });
            return new StoredChunk(Store, s_Data, s_Compress, p_Meta, p_AssetNameHash);
        }

        /// <param name="p_Target">The mounted game of the engine the superbundle is built for, when there is one.</param>
        public SbBuildingContext(BaseContext p_Parent, EngineType p_EngineType, string p_OutPath, string p_SbName, bool p_Cas,
            (int Id, IEngineMounter Game)? p_Target, IContentStore? p_Store = null)
        {
            Store = p_Store;
            Parent = p_Parent;
            EngineType = p_EngineType;
            Target = p_Target;
            Partitions = p_Target is var (_, s_Game) ? p_Parent.PartitionsOf(s_Game) : GamePartitions.Unbound(p_EngineType);
            TextureGroups = new(() => Target is var (_, s_Mounted) ? MountedTextures.Groups(s_Mounted, EngineInterfaceRegistry.Create<RimeLib.Texture.Images.ITextureCodec>(EngineType)) : []);
            m_OutPath = p_OutPath;
            m_SbName = p_SbName;

            m_Builder = SuperbundleBuilder.Create(p_EngineType, p_SbName, p_Cas || p_Store != null);

            RegisterCommand<AddChunkCommand>();
            RegisterCommand<AddExistingChunkCommand>();
            RegisterCommand<RemoveChunkCommand>();
            RegisterCommand<ListChunksCommand>();
            RegisterCommand<BuildBundleCommand>();
            RegisterCommand<CloneSbChunksCommand>();
            RegisterCommand<RemoveBundleCommand>();
            RegisterCommand<ListBundlesCommand>();
            RegisterCommand<BuildCommand>();
            RegisterCommand<TranslateShadersCommand>();
            RegisterCommand<SetLightProbesCommand>();
            RegisterCommand<SetLightmapsCommand>();
            RegisterCommand<SetLiveRadiosityCommand>();
            RegisterCommand<ThrowMeshesCommand>();
            RegisterCommand<LeaveOutCommand>();
            RegisterCommand<LetGoCommand>();
            RegisterCommand<ScatterMeshesCommand>();
            RegisterCommand<CloneBundlesCommand>();
            RegisterCommand<ConvertBundleCommand>();
        }

        public void AddCasTocChunk(GUID p_Id, Sha1 p_Sha1)
        {
            m_Builder.WithCasTocChunk(p_Id, p_Sha1);
        }

        public override string GetShortDescription()
        {
            var s_Chunks = m_Builder.GetChunks().Count;
            var s_Bundles = m_Builder.GetBundles().Count;

            return $"building sb - {m_SbName} - {s_Chunks} chunk{(s_Chunks == 1 ? "" : "s")} - {s_Bundles} bundle{(s_Bundles == 1 ? "" : "s")}";
        }

        public override string GetLongDescription()
        {
            var s_Chunks = m_Builder.GetChunks().Count;
            var s_Bundles = m_Builder.GetBundles().Count;

            var s_OutPath = Path.Join(m_OutPath, m_SbName);
            s_OutPath = s_OutPath.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar);

            var s_Text = "Superbundle Builder\n\n";

            s_Text += $"Superbundle name: {m_SbName}\n";
            s_Text += $"Output sb: {s_OutPath}.sb\n";
            s_Text += $"Output toc: {s_OutPath}.toc\n";
            s_Text += $"Chunks added: {s_Chunks}\n";
            s_Text += $"Bundles added: {s_Bundles}";

            return s_Text;
        }

        internal void AddChunk(GUID p_Guid, FileInfo p_File, string? p_AssetName)
        {
            m_Builder.WithChunk(p_Guid, new ChunkFileReader(EngineType, p_File.FullName, p_AssetName));
        }

        internal void AddChunk(GUID p_Guid, IChunkObject p_ChunkObject)
        {
            m_Builder.WithChunk(p_Guid, p_ChunkObject);
        }

        internal void RemoveChunk(GUID p_Guid)
        {
            m_Builder.RemoveChunk(p_Guid);
        }

        internal IReadOnlyDictionary<GUID, IChunkObject> GetChunks()
        {
            return m_Builder.GetChunks();
        }

        /// <summary>A bundle already built into this superbundle, by name in any case.</summary>
        internal BundleDescriptor? GetBuiltBundle(string p_Name)
        {
            foreach (var (s_Name, s_Bundle) in m_Builder.GetBundles())
                if (string.Equals(s_Name, p_Name, StringComparison.OrdinalIgnoreCase))
                    return s_Bundle;
            return null;
        }

        internal void AddBundle(BundleDescriptor p_BundleDescriptor)
        {
            m_Builder.WithBundle(p_BundleDescriptor);
        }

        internal void RemoveBundle(string p_Name)
        {
            m_Builder.RemoveBundle(p_Name);
        }

        internal IReadOnlyDictionary<string, BundleDescriptor> GetBundles()
        {
            return m_Builder.GetBundles();
        }

        /// <param name="p_NoCasRefs">
        /// For a cas superbundle: embed every payload instead of ref'ing catalogued ones. The output
        /// is as large as a noncas build, so it is a diagnostic, not a shipping mode: it separates
        /// "the cas manifest format is wrong" from "the sha1 refs do not resolve" when a cas build
        /// will not load. The output has pixel programs of the game.
        /// </param>
        internal void Build(TextWriter p_Writer, bool p_NoCasRefs = false)
        {
            if (m_Builder.Cas() && p_NoCasRefs)
            {
                p_Writer.WriteLine("Embedding every payload, emitting no refs.");
            }
            // A cas build refers to the data of the game.
            var s_Game = Cas() && !p_NoCasRefs ? Target?.Game : null;
            foreach (var s_Warning in RimeLib.Toolkit.Building.SuperbundleOutput.Write(m_Builder, m_OutPath, m_SbName, s_Game, Store))
                p_Writer.WriteLine($"Warning: {s_Warning}");
        }

        internal bool Cas()
        {
            return m_Builder.Cas();
        }

        /// <summary>Whether data of the game can stay in the game.</summary>
        internal bool RefersToGame => Cas() && Target?.Game is ICatalogProbe;
    }
}
