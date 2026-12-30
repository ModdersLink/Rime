# Rime intermediate formats

Use this reference before you convert, edit or rebuild an asset. Each entry describes the intermediate record, which engine formats Rime can read or write, where engine-specific data survives and what the conversion can lose. Related records share an entry. The inventory includes editor views and files exchanged with other tools. It excludes individual generated game classes, parser internals and diagnostic logs.

Start with the source engine and the operation you need. **FB2** means `Frostbite2_0` (Battlefield 3). **2013.2** means `Frostbite2013_2` (Battlefield 4). “Both engines” refers to this pair. **2014.4** means `Frostbite2014_4`. Rime can mount its content but has no corresponding asset conversion projects.

1. Check the direction of conversion. For example, FB2 and 2013.2 can each read and write EBX partitions, but only the 2013.2 to FB2 path maps partition types between engines.
2. Keep the source files until you have checked the result. A reader can expose editable fields while leaving other data in a template, external chunk or source partition. For example, writing a 2013.2 mesh without its template replaces each subset's trailing bytes with defaults.
3. Check what the target actually received. A writer can succeed after dropping fields, selecting a substitute or filling missing values with zeros. Compare the result with the source and inspect conversion reports for losses.

Use the [read–evaluate–print loop (REPL) commands](repl-commands.md) for these checks. `round_trip_resources` compares supported native resource structures. `check_resource_cookies` checks resource metadata separately. For target conversions, use `check_partition_conversion`, `check_mesh_conversion` or `check_texture_conversion`. The [format notes](formats/README.md) describe game layouts.

## Contents

- [Content archives and RimeLibLite](#content-archives-and-rimeliblite)
- [Resource metadata](#resource-metadata)
- [EBX partitions and cross-version mapping](#ebx-partitions-and-cross-version-mapping)
- [Level conversion records](#level-conversion-records)
- [Meshes and geometry](#meshes-and-geometry)
- [Textures](#textures)
- [Shaders](#shaders)
- [Terrain and scattering](#terrain-and-scattering)
- [Havok collision and destruction](#havok-collision-and-destruction)
- [Animation banks and ANT generic data](#animation-banks-and-ant-generic-data)
- [Enlighten, audio, UI movies and other resources](#enlighten-audio-ui-movies-and-other-resources)
- [Assets, levels and patches](#assets-levels-and-patches)
- [Editor views and build files](#editor-views-and-build-files)

## Content archives and RimeLibLite

[EngineInterfaceRegistry](../RimeLibLite/EngineInterfaceRegistry.cs) selects an implementation for each requested engine interface. Mounting reads the content index. Building needs a serializer for the target engine. A content-addressable storage (CAS) build can refer to stored data by hash.

### Superbundle files and table of contents

[SuperbundleDescriptor](../RimeLib.Content/Building/SuperbundleDescriptor.cs) assembles `SuperbundleName`, `Cas`, `Chunks`, `CasTocChunks`, `Bundles`, `TocIds`, `Tag` and `CatalogProbe`. The `CasTocChunks` map associates each globally unique identifier (GUID) with a `Sha1` hash.

**Engine support**. The [FB2](../RimeLib.Content.Frostbite2_0/Building/SuperbundleSerializer.cs) and [2013.2](../RimeLib.Content.Frostbite2013_2/Building/SuperbundleSerializer.cs) writers produce `.sb` and `.toc` files for CAS and non-CAS builds. 2014.4 has no writer.

**Native data**. The descriptor's objects keep the chunk and resource bytes.

**Conversion limits**. 2013.2 generates a new GUID on each build and ignores `Tag`, `TocIds` and `CatalogProbe`.

### Bundle manifests

[BundleDescriptor](../RimeLib.Content/Building/BundleDescriptor.cs) groups `Resources`, `Chunks`, `Partitions`, `Dbx`, `DependencyBundles` and `DependencySuperbundles`.

**Engine support**. FB2 and 2013.2 write manifests through `BundleManifestBuilder` and `CasBundleManifestBuilder`.

**Native data**. Resource metadata stays in raw bytes. Chunk metadata stays in a `DbObject`.

**Conversion limits**. Neither engine writes the dependency lists. Only [FB2 CAS](../RimeLib.Content.Frostbite2_0/Building/CasBundleManifestBuilder.cs) writes `Dbx`, and only for entries mounted from a CAS bundle.

For non-CAS builds, supply exactly 16 bytes of resource metadata. If a chunk lacks an asset name hash, FB2 takes it from the texture in the bundle that names the chunk. For other chunks it writes zero, and the non-CAS builder warns. The 2013.2 non-CAS builder throws an exception for every chunk without a hash.

For CAS builds, both engines use zero for a missing hash. The 2013.2 CAS builder also clears duplicate hashes on chunks with a first mip level.

### In-memory build objects

[MemoryResource](../RimeLib.Content/Building/MemoryResource.cs), [ReplacedResource](../RimeLib.Content/Building/ReplacedResource.cs), [MemoryChunk](../RimeLib.Content/Building/MemoryChunk.cs) and [MemoryPartition](../RimeLib.Content/Building/MemoryPartition.cs) supply content to the writers.

**Engine support**. The objects are engine independent.

**Native data**. `ReplacedResource` retains the original resource type, metadata and identifier.

**Conversion limits**. If the original lacks an identifier, Rime derives one from its name and data.

### Mounted content index

[MountedContentIndex](../RimeLib.Content/Mounting/MountedContentIndex.cs) tracks the variants of each `IMountedObject` that [IEngineMounter](../RimeLib.Content/Mounting/IEngineMounter.cs) exposes.

**Engine support**. The FB2, 2013.2 and 2014.4 implementations of `EngineMounter` read the index.

**Native data**. Each variant retains its superbundle, bundle, CAS flag and `Sha1`.

**Conversion limits**. FB2 cannot look up a `ResourceRef`. Only FB2 and 2013.2 read delta patches. A request for an authoritative package catalog on 2014.4 throws `NotImplementedException`.

### CAS catalogs

Use [ICasCatalogWriter](../RimeLib.Content/Mounting/ICasCatalogWriter.cs) to write a catalog.

**Engine support**. All three engines read catalogs. Only FB2 writes them.

**Native data**. The catalog identifies stored frames by `Sha1`.

**Conversion limits**. Rime cannot generate a catalog for 2013.2 or 2014.4.

### Names in resource payloads

[ResourcePayloadNames](../RimeLib.Content/Mounting/IResourcePayloadReader.cs) extracts names from selected resources.

**Engine support**. FB2 reads Terrain, VisualTerrain, TerrainStreamingTree and EnlightenDatabase. 2013.2 reads VisualTerrain, TerrainLayerCombinations, TerrainDecals and TerrainStreamingTree.

**Native data**. The `Error` field records a failed traversal.

**Conversion limits**. This operation is read-only. No reader covers other resource types or 2014.4.

### Package manifests

Each engine has its own `PackageManifest`.

**Engine support**. The implementations read and write text manifests.

**Native data**. The model stores only recognized keys.

**Conversion limits**. An unknown key raises an exception. [FB2](../RimeLib.Content.Frostbite2_0/Frostbite/PackageManifest.cs) drops `Signature`, `RequireBits`, `Executable`, `Location`, `Flag` and `KeyValue`.

### Binary DbObject trees

[DbObject](../RimeLibLite/Frostbite/Db/DbObject.cs) represents typed values in a tree.

**Engine support**. Rime reads and writes binary objects. [DbObjectJsonConverter](../RimeLibLite/Frostbite/Db/DbObjectJsonConverter.cs) exports JavaScript Object Notation (JSON).

**Native data**. The binary tree holds typed `DbObjectElement` values. The [object mapper](../RimeLibLite/Frostbite/Db/DbObjectConverter.cs) transfers only declared fields.

**Conversion limits**. Rebuilding from the mapped class loses extra keys. JSON export is one-way because `ReadJson` throws `NotImplementedException`.

### Compressed blocks

[CodecHeader](../RimeLibLite/Frostbite/Codec/CodecHeader.cs) identifies the compression method for each block.

**Engine support**. [CodecRimeReader](../RimeLibLite/IO/CodecRimeReader.cs) accepts `None`, `Zlib` and `LZ4`. [CodecRimeWriter](../RimeLibLite/IO/CodecRimeWriter.cs) supports `None` and `Zlib`.

**Native data**. The block contains the packed bytes.

**Conversion limits**. The reader throws for any other `CodecMethod`. The writer cannot produce LZ4 blocks.

### File headers and containers

[FileObfuscation](../RimeLibLite/Frostbite/Fs/FileObfuscation.cs) and [FileContainer](../RimeLibLite/Frostbite/Fs/FileContainer.cs) handle protected files.

**Engine support**. Rime reads and writes obfuscated or signed files and encrypted containers.

**Native data**. The header and signature carry the file-specific data.

**Conversion limits**. Signing requires the RSA key.

## Resource metadata

A [resource cookie](../RimeLibLite/Frostbite/ResourceCookie.cs) is the typed form of a resource's 16 metadata bytes. A cookie can describe the size of an opaque payload even when Rime cannot translate the payload.

### Mesh layout metadata

[`MeshLayoutCookie`](../RimeLib.Mesh/Sets/MeshLayoutCookie.cs) describes the sizes of the parts of a MeshSet.

**Engine support**. FB2 and 2013.2 read and write MeshSet metadata.

**Native data**. The cookie records the sizes of cells, embedded geometry, relocations, meshes and subsets.

**Conversion limits**. The subset size varies by engine. Update the metadata when changing the layout.

### Physics and ragdoll metadata

[`HavokResourceCookie`](../RimeLib.Havok.Frostbite2_0/HavokResourceCookie.cs) and [`RagdollResourceCookie`](../RimeLib.Havok.Frostbite2_0/RagdollResourceCookie.cs) describe the packfiles that hold physics data.

**Engine support**. FB2 and 2013.2 read and write both cookies.

**Native data**. Both store packfile sizes. The physics cookie adds header and fixup sizes. The ragdoll cookie retains `Padding`.

**Conversion limits**. Neither cookie contains the shapes, bodies or constraints.

### Enlighten metadata

Use [`EnlightenProbeSetCookie`](../RimeLib.Enlighten.Frostbite2_0/EnlightenProbeSetCookie.cs) for probe sets and [`EnlightenDatabaseCookie`, `EnlightenStaticDatabaseCookie`, `EnlightenShaderDatabaseCookie`](../RimeLib.Enlighten.Frostbite2013_2/Frostbite/EnlightenCookies.cs) for databases.

**Engine support**. FB2 reads and writes probe set metadata. 2013.2 reads and writes database metadata.

**Native data**. The cookies store sizes, flags or counts and retain `Pad` or `Padding`.

**Conversion limits**. The cookies describe different resources and have no direct mapping.

## EBX partitions and cross-version mapping

An EBX partition stores a graph of typed instances. FB2 and 2013.2 read and write partitions. 2014.4 only mounts content through [EngineMounter.cs](../RimeLib.Content.Frostbite2014_4/Mounting/EngineMounter.cs). It lacks EBX readers, writers, types and conversion rules.

### Partition object model

`DatabasePartitionBase` exposes `Name`, `PartitionGuid`, `Instances`, `PrimaryInstance` and `AssociatedVariant`. Use `FindInstance`, `AddInstance` and `RemoveInstance` to access the collection. Each `DataContainerBase` has an `InstanceId` and a `Partition`. Generated `fb.*` classes hold field values in properties marked with `[ContainerField]`. See [DatabasePartitionBase.cs](../RimeLib.Serialization/DatabasePartitionBase.cs) and [DataContainerBase.cs](../RimeLib.Serialization/DataContainerBase.cs).

**Engine support**. FB2 reads and writes through `EbxReader` and `EbxWriter` behind `PartitionConverter` and `PartitionGenerator`. Its [`DatabasePartition`](../RimeLib.Serialization.Frostbite2_0/Ebx/DatabasePartition.cs) uses a `SortedDictionary<GUID, DataContainer>`. The 2013.2 [partition](../RimeLib.Serialization.Frostbite2013_2/Ebx/DatabasePartition.cs) uses a `Dictionary<DataContainerId, DataContainerBase>` and a per-game `DataContainerTypeRegistry`.

**Native data**. Neither reader stores raw fields. If the bound type lacks a field, FB2 silently skips it. 2013.2 reports it once per type and field. Both readers reject unbound types, nested arrays and values absent from the bound enum. FB2 also rejects instance entries with internal data.

**Conversion limits**. The model loses instance order, padding and the original string table. FB2 regroups instances by type name and then GUID. It builds descriptors from C# attributes. See [PartitionHeaderRoundTrip.cs](../RimeLib.Serialization.Frostbite2_0/Ebx/PartitionHeaderRoundTrip.cs) for the FB2 header byte comparison.

### Instance references

`CtrRef<T>` and `RefArray<T>` store `PartitionGuid` and a `DataContainerId`, either `Guid(GUID)` or `Index(long)`. See [CtrRef.cs](../RimeLib.Serialization/CtrRef.cs) and [DataContainerId.cs](../RimeLib.Serialization/DataContainerId.cs).

**Engine support**. FB2 identifies instances by GUID. In 2013.2, `EbxReader.ProcessPayloads` assigns GUIDs to exported instances and indices to the rest. Import table entries become external references.

**Native data**. The global `PartitionRegistry` resolves references.

**Conversion limits**. An index identifies an instance only within its partition. `PartitionConversion.InstanceGuid` derives a GUID from the partition GUID and index.

### Partition JSON

The top-level object contains `Name`, `PartitionGuid`, `PrimaryInstanceGuid` and `Instances`. Each instance has an identifier as its key, a `$type` and its fields. References take the form `{PartitionGuid, InstanceGuid}` or `{PartitionGuid, InstanceIndex}`. See [CtrRefJsonConverter.cs](../RimeLib.Serialization.Frostbite2013_2/Json/CtrRefJsonConverter.cs).

**Engine support**. FB2 and 2013.2 read and write JSON. For a non-null reference, FB2 requires the key `InstanceGuid` even for an integer index. A string denotes a GUID. FB2 rejects the key `InstanceIndex`.

**Native data**. JSON carries only the bound fields. `MissingMemberHandling.Error` rejects unknown fields.

**Conversion limits**. The same losses apply as for the partition object model.

### Type layouts learned from partitions

`EbxLayoutLibrary` collects type and field descriptors. See [EbxLayout.cs](../RimeLib.Serialization.Frostbite2013_2/Ebx/EbxLayout.cs).

**Engine support**. The 2013.2 reader learns descriptors from each partition. The [2013.2 writer](../RimeLib.Serialization.Frostbite2013_2/Ebx/EbxWriter.cs) takes every descriptor from this library.

**Native data**. Each game registry holds its library in memory. A partition keeps the layouts of its own file. A new partition gets those of the game classes, and only for a class that does not tell enough the first layout read for its key. `EbxTypeLayout` stores `Key`, `Name`, `NameHash`, `Alignment`, `Flags`, `Size`, `SecondarySize` and `Fields`. `EbxFieldLayout` stores `Name`, `NameHash`, `Flags`, `Offset`, `SecondaryOffset` and `TypeKey`.

**Conversion limits**. The writer throws for a type that neither its class nor a partition read before describes. Restarting Rime clears the learned layouts.

### Partition conversion rules

`PartitionConversion` matches names of types, fields and enum values. `ConversionRules` includes `Types`, `Fields`, `Primary` and `Added`. `IDerivedFields` supplies derived fields and `ConversionReport` records losses. See [PartitionConversion.cs](../RimeLib.Serialization/Conversion/PartitionConversion.cs) and [ConversionRules.cs](../RimeLib.Serialization.Frostbite2013_2/ConversionRules.cs).

**Engine support**. Only 2013.2 to FB2 conversion is available. FB2 supplies `EbxTypeLibrary`, `DerivedFields` and `LevelComposer`. `ConversionRules.For` returns null for other targets.

**Native data**. The callbacks `Strings`, `ResourceNames`, `Values`, `PartScales` and `LetsGo` supply data from outside the partition.

**Conversion limits**. The report counts losses without saving the lost data. Check for unsupported types and fields, unreferenced indexed instances, unshipped or dropped references, unnamed resources and fields Rime could not derive.

### Header and import scan

Use `IPartitionImportReader` to identify a partition and its dependencies without a full parse. See [IPartitionImportReader.cs](../RimeLib.Serialization/IPartitionImportReader.cs).

**Engine support**. FB2 and 2013.2 support this read-only operation.

**Native data**. The scan returns the partition GUID, imported GUIDs and primary type name.

**Conversion limits**. The result contains no instance data.

## Level conversion records

These records transfer selected fields between readers, conversion rules and builders. Keep the source partitions if you need to repeat a conversion with different rules.

### Registry entries

[`RegistryContainerModel`](../RimeLib.Serialization/IRegistryContainerBuilder.cs) collects typed [registry entries](../RimeLib.Serialization/IRegistryRules.cs) for level content.

**Engine support**. Both engines derive lists of references. FB2 reads embedded registries and can emit a sub-world with a registry. 2013.2 uses a separate network registry partition.

**Native data**. The model holds entities, assets, blueprints and reference objects. Other fields remain in the source partition.

**Conversion limits**. Only FB2 implements the container builder. The result depends on the loaded partition and its dependencies, together called its closure, and the game's registration rules.

### Mesh variation materials

[`MeshVariationMaterial` and `ShaderInstanceModel`](../RimeLib.Serialization/IMeshVariationRules.cs) expose references and parameters for lookup.

**Engine support**. Both engines read mesh variation databases, redirects and material bindings.

**Native data**. The rules pass native entries as `object`. Reusing an entry in the same engine preserves more than the fields in the shared records.

**Conversion limits**. This interface cannot translate arbitrary native entries between engines.

### Material grid relations

[`PropertyRelation` and `DamageRelation`](../RimeLib.Serialization/IMaterialGridRules.cs) and [`MaterialMapping`](../RimeLib.Serialization/Conversion/MaterialMapping.cs) describe material matches, damage and penetration.

**Engine support**. Both engines unpack material indices and read grid relations. FB2 can add materials and set relations.

**Native data**. The grid partition keeps the native rows. `Unnamed` tracks unresolved source identifiers.

**Conversion limits**. Matching by name or keyword can substitute a different material. The [2013.2 implementation](../RimeLib.Serialization.Frostbite2013_2/MaterialGridRules.cs) rejects both operations that modify the grid.

### Shader substitutions

[`ShaderParameters`, `MaterialBinding`, `InstanceRef` and `ShaderStandIn`](../RimeLib.Serialization/Conversion/ShaderStandIns.cs) help select a replacement shader.

**Engine support**. [FB2 bindings](../RimeLib.Serialization.Frostbite2_0/ShaderBindings.cs) read mesh and shader references and rebind converted materials to target shaders.

**Native data**. Parameter names and reference pairs determine similarity. Programs stay in shader databases.

**Conversion limits**. A substitute with similar inputs can shade a surface differently. Rebinding does not translate the program.

### Emitter systems and texture atlases

[`EmitterSystemModel` and `EmitterAtlasEntry`](../RimeLib.Serialization/Conversion/IEmitterSystemRules.cs) locate textures in an atlas.

**Engine support**. FB2 reads and builds emitter systems, texture assets and atlas coordinates.

**Native data**. The records carry atlas references, names and texture coordinate ranges. Separate resources hold the texture data.

**Conversion limits**. The system requires a target template. There is no general 2013.2 system writer.

### Minimap placement

[`MinimapFrame`](../RimeLib.Serialization/Conversion/Minimaps.cs) describes how to position the minimap.

**Engine support**. Rime uses 2013.2 level and minimap references and an FB2 template to build target references and placement.

**Native data**. The frame holds the center, size and axis signs. Texture and partition data stay separate.

**Conversion limits**. Keep the source texture and a compatible target template. The frame alone cannot reconstruct either.

### Collision boxes and effect lights

[`CollisionBox`](../RimeLib.Serialization/Conversion/CollisionBox.cs) and [`EffectLight`](../RimeLib.Serialization/Conversion/EffectLight.cs) describe selected geometry and lighting.

**Engine support**. Rime maps 2013.2 level collision and effect data onto FB2 object and emitter templates.

**Native data**. The records contain box transforms, extents and selected light properties. They store no opaque payload.

**Conversion limits**. Only the represented shapes and properties transfer. The template supplies target behavior.

### Group members, parts and world hinges

[`GroupMember`, `PartPlacement` and `PartSpan`](../RimeLib.Serialization/Conversion/GroupMembers.cs) and [`WorldHinge`](../RimeLib.Serialization/Conversion/WorldHinge.cs) describe part placement and connections to the world.

**Engine support**. 2013.2 group and part references supply [FB2 derived fields](../RimeLib.Serialization.Frostbite2_0/DerivedFields.cs). World hinges move into target physics data.

**Native data**. The records store member identifiers, transforms, part ranges, hinge frame, limits and friction. Other values stay on source instances.

**Conversion limits**. Conversion needs matching parts and physics assets. The hinge record covers only connections to the world.

## Meshes and geometry

Use the MeshSet payload to preserve original bytes, the model to inspect layouts and the geometry records to edit vertices. FB2 and 2013.2 read and write MeshSet resources. 2014.4 has no mesh reader or writer. Only FB2 defines an OccluderMesh structure. See [ResourceStructs.cs](../RimeLib.Mesh.Frostbite2_0/ResourceStructs.cs) and [OccluderMeshData.cs](../RimeLib.Mesh.Frostbite2_0/Frostbite/OccluderMeshData.cs).

### MeshSet payload

[`MeshSetPayload`](../RimeLib.Mesh/Sets/IMeshSetCodec.cs) carries the native resource and its metadata.

**Engine support**. The FB2 and 2013.2 codecs accept and return this payload.

**Native data**. `Data` and `Meta` retain the original bytes. The encoder can use the payload as a template.

**Conversion limits**. Decoding requires metadata. Retrieve external geometry chunks separately.

### MeshSet model and levels of detail

`MeshSetModel` stores the name, name hash, `MeshKind`, `MeshFlags`, bounds, levels of detail (LODs) and `EmbeddedData`. See [MeshSetModel.cs](../RimeLib.Mesh/Sets/MeshSetModel.cs).

**Engine support**. `IMeshSetCodec.Decode` and `Encode` read and write the model. See [IMeshSetCodec.cs](../RimeLib.Mesh/Sets/IMeshSetCodec.cs). [FB2](../RimeLib.Mesh.Frostbite2_0/MeshSetCodec.cs) supports five LODs and [2013.2](../RimeLib.Mesh.Frostbite2013_2/MeshSetCodec.cs) supports six.

**Native data**. Vertex and index bytes remain in the LOD chunk or `EmbeddedData`. The model leaves them encoded. FB2 represents every field. For 2013.2, keep the template payload. Without it, the writer uses defaults for each subset's 44 trailing bytes and unused declaration slots.

**Conversion limits**. `MeshSetConversion.ToEngine` drops excess LODs and vertex elements whose usage the target does not name. It reports each loss by name. The dropped elements' bytes remain in the chunk. See [MeshSetConversion.cs](../RimeLib.Mesh/Sets/MeshSetConversion.cs).

Each `MeshLodModel` holds subsets, category subset indices, index size, data sizes, `ChunkId`, bones, part bounds, transforms and masks. Each `MeshSubsetModel` holds material, counts, offsets, primitive, bone palette, `VertexElement` and `VertexStream` lists and six texture coordinate ratios.

### Vertex layouts

`VertexLayout` describes the elements and stride of one per-vertex stream. See [VertexRepacking.cs](../RimeLib.Mesh/Sets/VertexRepacking.cs).

**Engine support**. `VertexRepacking.Repack` and `RepackEmbedded` rewrite vertices for another layout. `ConvertedClosure` uses them to match shaders when moving meshes between engines. See [ConvertedClosure.cs](../RimeLib.Cmd/ConvertedClosure.cs).

**Native data**. Repacking preserves indices and keeps shared vertices shared between subsets.

**Conversion limits**. If the source lacks a target usage, Rime reports it and writes zeros for the element. `VertexFormats.CanConvert` determines which format changes are possible.

### Decoded geometry

`MeshLodData` and `MeshSubsetData` hold four floats per vertex for each usage, `uint` indices, bone indices resolved against the LOD's bones and `IsDepthOnly`. See [MeshGeometry.cs](../RimeLib.Mesh/Sets/MeshGeometry.cs).

**Engine support**. `MeshGeometry.Decode` accepts a model from any codec and its LOD data. `MeshGeometry.Encode` writes the LOD using its subsets' layouts.

**Native data**. The records hold decoded values only. Reproducing the native bit layout requires the original model layout.

**Conversion limits**. Missing or short vertex or index data sets `IsMissing` and triggers a warning. Rime reads only the first element for each usage. Encoding rejects values outside the format's range and rounds normalized weights to preserve their sum.

### Blender mesh input

`MeshInput` and `MeshPart` supply positions, normals, texture coordinates (UVs), indices, per-triangle slots and optional joints and weights. See [MeshInput.cs](../RimeLib.Mesh/Authoring/MeshInput.cs).

**Engine support**. `MeshBuilder.Build` writes one LOD of triangle lists. FB2 uses a 32-byte vertex layout or 48 bytes for skinned meshes, with a 60-bone palette. See [MeshBuilder.cs](../RimeLib.Mesh/Authoring/MeshBuilder.cs). `AssetBuild` reads back and compares the result. See [AssetBuild.cs](../RimeLib.Toolkit/Authoring/AssetBuild.cs).

**Native data**. Rime calculates tangents and binormal sign. Skinned meshes get `Color0` set to one. Rigid and skinned meshes copy UV0 into `TexCoord1`. Composite meshes store part indices in `BoneIndices`.

**Conversion limits**. The input cannot supply vertex colors, a second UV set or custom tangents. Composite meshes support at most 192 parts in a 24-byte mask. In 2013.2, `AuthoredFormat` returns null and the build throws `NotSupportedException`.

### Mesh export for inspection

SharpGLTF exports glTF, GLB and Wavefront OBJ. See [MeshExporter.cs](../RimeLib.Mesh/MeshExporter.cs) and [MeshConverterType.cs](../RimeLib.Mesh/MeshConverterType.cs).

**Engine support**. [`dump_mesh`](../RimeLib.Cmd/Commands/Game/DumpMeshCommand.cs) exports meshes from any engine with a codec. Rime has no glTF or OBJ importer.

**Native data**. The output is a debug view. Each material receives a random color. No native payload survives.

**Conversion limits**. Only opaque subsets of LOD 0, positions and UV0 transfer. The export omits normals, skinning, other LODs and other categories. Subsets that use anything other than triangle lists raise an exception.

## Textures

Use the texture codec to validate a header and write an image. Use the pixel converter for inspection or DirectDraw Surface (DDS) export. FB2 and 2013.2 support these operations. There is no `RimeLib.Texture.Frostbite2014_4` project or corresponding reader or writer.

### Texture image and header

[`TextureImage`](../RimeLib.Texture/Images/TextureImage.cs) stores `Kind` ([`TextureKind`](../RimeLib.Texture/Images/TextureKind.cs)), `Format` ([`TexturePixelFormat`](../RimeLib.Texture/Images/TexturePixelFormat.cs), 43 values), `Options` ([`TextureOptions`](../RimeLib.Texture/Images/TextureOptions.cs) flags), `Width`, `Height`, `Depth`, `SliceCount`, `MipCount`, `MipBaseIndex`, `Group`, `ChunkId` and tightly packed texels in `Data`.

**Engine support**. The FB2 [`TextureCodec`](../RimeLib.Texture.Frostbite2_0/TextureCodec.cs) reads and writes the 128-byte `DxTexture` header and supports 31 formats. Chunk rows use 4-byte alignment. The 2013.2 [`TextureCodec`](../RimeLib.Texture.Frostbite2013_2/TextureCodec.cs) supports all 43 formats without row padding. Both use [`TextureHeaderCodec`](../RimeLib.Texture/Images/TextureHeaderCodec.cs) to check flags, mip sizes, chain size and name hash. Neither reads PS3 textures.

**Native data**. FB2 requires `Unused0` to be zero. In 2013.2, `MipOffsets` stores offsets of mips 1 and 2 in the compressed chunk. The image omits these offsets. `Encode` copies them from a template header or writes zeros without one.

**Conversion limits**. [`TextureConversion.ToFormats`](../RimeLib.Texture/Images/TextureConversion.cs) supports two lossless changes, `Dxt1A` to `Dxt1` and `R9G9B9E5F` to `Abgr16F`. FB2 rejects other 2013.2-only formats, including `Bc7`, `R11G11B10F`, `D32FS8`, `S8`, `L32`, SNORM and UINT.

`ToGroups` selects the longest matching target prefix or `Default`. [`MountedTextures.Fit`](../RimeLib.Cmd/MountedTextures.cs) clears `OnDemandLoaded`. [`ConvertedClosure`](../RimeLib.Cmd/ConvertedClosure.cs) encodes without a template, so a 2013.2 target gets zero `MipOffsets`.

### Encoded texture resources

[`TextureResource`](../RimeLib.Texture/Images/ITextureCodec.cs) combines `Header`, `Chunk` and `Meta`.

**Engine support**. `ITextureCodec.Encode` produces this record on FB2 and 2013.2.

**Native data**. FB2 fills `Meta` with 16 zero bytes. 2013.2 leaves `Meta` null because the metadata is unknown. `ConvertedClosure.Chunk` takes `firstMip` from the source chunk through `IChunkMetaWriter` on [both engines](../RimeLib.Content.Frostbite2_0/Mounting/ChunkMetaWriter.cs).

**Conversion limits**. 2014.4 has no resource or chunk metadata writer.

### Atlas textures

[`AtlasTextureImage`](../RimeLib.Texture/Images/IAtlasTextureCodec.cs) holds `Image`, `IsNormalMap`, `BorderWidth` and `BorderHeight`.

**Engine support**. Only the 2013.2 [`AtlasTextureCodec`](../RimeLib.Texture.Frostbite2013_2/AtlasTextureCodec.cs) reads this format. It reads BC3 as `Dxt5` and follows mip levels until the shorter side reaches four texels.

**Native data**. The reader rejects flags other than the normal map flag and rejects nonzero `Unused`.

**Conversion limits**. There is no atlas writer. [`TextureAtlas`](../RimeLib.Texture/Images/TextureAtlas.cs) packs textures into an expanded BC3 `TextureImage` and drops top mip levels to fit. [`Bc3.Encode`](../RimeLib.Texture/Images/Bc3.cs) applies lossy compression to filtered levels.

### Decoded pixels and DDS export

[`RawTextureData`](../RimeLib.Texture/ITextureConverter.cs) holds `Width`, `Height`, `Pixels` in BGRA8888 and `FormatName`.

**Engine support**. The FB2 and 2013.2 [`TextureConverter`](../RimeLib.Texture.Frostbite2_0/TextureConverter.cs) implementations read `DxTexture` and `Ps3Texture` without codec checks. Neither writes the native format.

**Native data**. `FormatName` retains the engine format name. The converter copies the PS3 chunk as stored.

**Conversion limits**. [`TextureConverterBase`](../RimeLib.Texture/TextureConverterBase.cs) decodes only `Dxt1`, `NormalDxt1`, `Dxt3`, `Dxt5`, `Dxt5A`, `NormalDxn`, `Argb8888` and `L8` to pixels. `ConvertToDDS` writes an empty pixel format outside its DDS map. It maps `R32F` to `D32_Float`.

### PNG and DDS import

[`ImageImport`](../RimeLib.Texture/Images/ImageImport.cs) imports PNG and DDS files into `TextureImage`.

**Engine support**. The FB2 toolkit uses [`AssetPartitions.Texture`](../RimeLib.Toolkit.Frostbite2_0/Authoring/AssetPartitions.cs) to import a PNG, encode it with the FB2 codec and read it back. [`AddDdsTextureCommand`](../RimeLib.Cmd/Commands/BundleBuilding/AddDdsTextureCommand.cs) imports DDS for the bundle's engine.

**Native data**. The caller supplies `Options`, `Group` and `ChunkId`.

**Conversion limits**. PNG import rejects dimensions above 8192 texels and produces one `Argb8888` level. It ignores gamma and color profiles and keeps only the high byte of 16-bit channels. `GenerateMips` replaces levels using a box filter.

`ImageImport.Compress` turns `Argb8888` levels into `Dxt1` when every alpha value of the first level is 255, and into `Dxt5` otherwise. It keeps all mip levels down to 1×1, as the game's own diffuse textures have them. Color blocks come from [`BlockCompressor`](../RimeLib.Texture/Images/BlockCompressor.cs), which the terrain color writer also uses, and alpha blocks from `Bc3`. The two sides of the image must be multiples of 4 (`CanCompress`). `AssetPartitions.Texture` compresses each image of an imported asset. An image with other sides stays `Argb8888`, and `build_asset` adds a warning when it has at least 256×256 texels.

DDS import discards the sRGB bit on sRGB DXGI variants and rejects unknown FourCC or DXGI formats.

## Shaders

Choose the representation by the change you need to make. Inspect solutions through the render path entries. Keep the template database for surface edits. To compare a database with its original bytes, use `RoundTrip`. A build that does not refer to the game replaces pixel programs and changes their identifiers.

FB2 uses shader database version 182 and 2013.2 uses version 194. Both use Direct3D bytecode (DXBC). There is no `RimeLib.Shader.Frostbite2014_4` project or 2014.4 shader reader or writer.

### Shader database pools

`ShaderDatabaseContainer` groups the `ShaderDatabase` pools described in [ShaderDatabase.cs](../RimeLib.Shader.Frostbite2_0/Frostbite/ShaderDatabase.cs). The pools contain `ShaderConstant`, `ShaderConstantFunctionData`, `ShaderTextureFunctionData`, vertex, pixel and geometry `ShaderPermutation`, `ShaderSolution`, `ShaderSolutionState`, `ShaderGeometryDeclaration`, `SurfaceShaderInfo`.

**Engine support**. FB2 reads and writes the database. For 2013.2, Rime reads and writes through subclasses that add `QualityLevel`, hull and domain pools and a packed state [ShaderDatabase.cs](../RimeLib.Shader.Frostbite2013_2/Frostbite/ShaderDatabase.cs). 2014.4 has no shader codec.

**Native data**. The record classes hold every decoded field. `ExternalValueConstant.Reserved` is kept. The state's last 5 bytes (FB2) or 3 bytes (2013.2) and the solution's state pointer area are skipped on read and written as zero [ShaderSolutionState.cs](../RimeLib.Shader.Frostbite2_0/Frostbite/Solutions/ShaderSolutionState.cs). 2013.2 keeps `PackedState` and `PackedFlags` whole.

**Conversion limits**. A database in a superbundle that refers to the game keeps the pixel programs of the game, because they stay in the files of the game ([pieces](formats/Frostbite2_0/bundles.md#resources-that-are-put-together-from-pieces)). For other superbundles and for `generate_surface`, `ShaderDatabaseBuilder.ReplacePrograms` runs `PixelRegeneration.Run`. The converter always runs it. It skips empty programs and programs that Rime compiled. For each replacement it sets a GUID from the first 16 bytes of the SHA-256 hash of the new bytecode and recomputes the instruction count, so original GUIDs and game bytecode are lost [PixelRegeneration.cs](../RimeLib.Shader.Frostbite2_0/PixelRegeneration.cs). `RoundTrip` does not regenerate. The programs of a reticle come from Rime's own HLSL and need no regeneration.

### Render paths and mesh solution checks

Use the read-only entries in [IShaderDatabaseBuilder.cs](../RimeLib.Shader/IShaderDatabaseBuilder.cs) to inspect shader solutions. These include `ShaderRenderPathEntry`, `ShaderEntry`, `ShaderSolutionEntry`, `ShaderStateEntry`, `ShaderConstantsEntry`, `ShaderDeclarations`.

**Engine support**. FB2 and 2013.2 expose read-only entries through `IShaderDatabaseBuilder.ReadShaders` and `GetDeclarations`.

**Native data**. `ShaderStateEntry.Packed` carries the 2013.2 packed word, flags and quality.

**Conversion limits**. 2013.2 reports `Technique` and `ColorScale` as null and skinning and instancing methods as null [ShaderDatabaseBuilder.cs](../RimeLib.Shader.Frostbite2013_2/ShaderDatabaseBuilder.cs), so mesh solution checks cannot match those methods there.

### Surface inspection and pixel edits

[ShaderInspection.cs](../RimeLib.Shader/Inspection/ShaderInspection.cs) describes a surface through `SurfaceModel`, `SurfaceVariant`, `StageModel` and `ShaderBinding`. Submit changes as `SurfaceEdit` and `VariantEdit` through [ISurfaceCodec.cs](../RimeLib.Shader/Authoring/ISurfaceCodec.cs).

**Engine support**. FB2 only. `SurfaceCodec.Decode` reads, `Encode` and `Build` write [SurfaceCodec.cs](../RimeLib.Shader.Frostbite2_0/SurfaceCodec.cs). 2013.2 and 2014.4 have no `ISurfaceCodec`.

**Native data**. `Properties` and `ShaderBinding.Fields` hold table and record fields as strings. `SurfaceVariantSource` names the native solution. `Encode` copies that solution from the template database, so the native records stay the source of truth.

**Conversion limits**. `SurfaceModel` is a report. A writer cannot rebuild a database from it alone. `VariantEdit` can change only the pixel program and pixel solution bindings. Vertex, geometry and state stay as the source has them.

### Bytecode instructions and program interfaces

Use [`DxbcProgram`, `DxbcChunk`, `DxbcInstruction`, `DxbcOperand`](../RimeLib.Shader/Inspection/DxbcInstructions.cs) for individual instructions and [`ShaderProgram`](../RimeLib.Shader/Compilation/ShaderProgram.cs) for the program interface.

**Engine support**. Both models read Direct3D bytecode from either engine. The first model decodes instructions. The second describes the program interface, resource bindings and signatures.

**Native data**. `Tokens` keeps instruction words outside the operands, `Values` holds immediate words and chunk offsets point into the bytecode.

**Conversion limits**. The interface alone cannot reconstruct the program. Keep the original bytecode for unedited stages and unsupported instructions.

### Private surface requests

[`SurfaceRequest`, `SurfaceDatabaseRequest` and `SurfaceDatabase`](../RimeLib.Shader/Authoring/ISurfaceCodec.cs) describe what to build and which database supplies the template.

**Engine support**. FB2 checks `SubsetDeclaration` values against mounted databases and builds private surfaces from `PrivateSurface` requests.

**Native data**. `ShaderDatabaseSource.Data` holds native input. Output `Data` contains the built database. `SurfaceTemplate` records the selections.

**Conversion limits**. Requires compatible mounted templates and mesh declarations. A reticle needs no template. No corresponding 2013.2 surface builder.

### Expression lowering and pixel regeneration

Follow an edit through [`LoweredExpression`](../RimeLib.Shader/Authoring/MaterialExpressionLowering.cs), [`AnchoredProgram`](../RimeLib.Shader/Generation/ShaderGraphAnchors.cs), [`ChangedGraph`](../RimeLib.Shader/Generation/ShaderGraphChanges.cs) and [`RegeneratedProgram`](../RimeLib.Shader/Generation/GraphRegeneration.cs) to identify where compilation or verification failed.

**Engine support**. For FB2 surfaces, material edits supply node additions and replacements. Graph edits use the original interface and bindings. Regeneration produces pixel shader source and compiled bytecode.

**Native data**. The records keep the graph, interface, edit problems and, where available, original and regenerated instruction models.

**Conversion limits**. No reverse conversion to the editor expression. Replacement requires matching evaluation on the test inputs and the same interface.

### Recovered shader graphs

[ShaderGraphRecovery.cs](../RimeLib.Shader/Inspection/ShaderGraphRecovery.cs) represents a program as a `ShaderGraph` with `GraphNode`, `GraphOutput`, `GraphGroup` and `GraphDeclarations`. Apply edits with `ShaderEdit` and `ShaderNodeAddition` in [ShaderGraphChanges.cs](../RimeLib.Shader/Generation/ShaderGraphChanges.cs).

**Engine support**. Rime can recover a graph from any DXBC program. Only pixel programs can be written back through `GraphShaderSource` and the High-Level Shading Language (HLSL) compiler [GraphRegeneration.cs](../RimeLib.Shader/Generation/GraphRegeneration.cs).

**Native data**. Loops, switches, calls and indirect writes stay `region` nodes with their bytes. `GraphCoverage` counts exact against read-only bytes.

**Conversion limits**. A graph with a read-only node does not regenerate. The build then throws `BuildException` `shader_regeneration` and writes nothing, so data is refused instead of lost. The build check accepts a result only when it evaluates equal on its test inputs and keeps the same interface.

### Material expressions

[MaterialExpression.cs](../RimeLib.Shader/Authoring/MaterialExpression.cs) defines `MaterialExpression` as a graph of `ExpressionNode` and `ExpressionLink` records.

**Engine support**. FB2 supports writing only. `SurfaceCodec.Build` lowers it into the template's color pass pixel programs [SurfaceCodec.Build.cs](../RimeLib.Shader.Frostbite2_0/SurfaceCodec.Build.cs).

**Native data**. Unlinked editor nodes stay in the expression and are not compiled (`Reached`).

**Conversion limits**. No reader from game shaders. Operations in `MaterialExpressionSource.Unavailable` do not compile. Other template material textures read a fixed texel.

### Shader conversion from 2013.2 to FB2

[IShaderDatabaseConverter.cs](../RimeLib.Shader/IShaderDatabaseConverter.cs) distinguishes `ConvertedShader`, `TranslatedShader`, `TranslatedPixelShader`, `CarriedShader`, `CarriedShaders`.

**Engine support**. Rime converts 2013.2 shaders to FB2 [ShaderDatabaseConverter.cs](../RimeLib.Shader.Frostbite2013_2/ShaderDatabaseConverter.cs). Any other target is refused.

**Native data**. States, vertex shaders and engine functions come from the FB2 template. Source constants and textures are kept.

**Conversion limits**. Hull and domain stages are dropped with their solutions. Constant function numbers and two external value names are remapped. G-buffer translation rescales specular and smoothness [PixelShaderTranslation.cs](../RimeLib.Shader.Frostbite2013_2/PixelShaderTranslation.cs). Unpaired solutions are logged and left out.

### Compiled shader program database

Use `ShaderProgramDatabaseContainer` in [ShaderProgramDatabaseContainer.cs](../RimeLib.Shader.Frostbite2_0/Frostbite/ShaderProgramDatabaseContainer.cs) to extract compiled programs.

**Engine support**. FB2 reads `DxShaderProgramDatabase` through [dump_shader_bytecode](../RimeLib.Cmd/Commands/Game/DumpShaderBytecodeCommand.cs).

**Native data**. The reader stops at individual programs.

**Conversion limits**. No writer.

## Terrain and scattering

For a local edit, first check whether the samples live inside an existing node. A same-size edit can use `TerrainHeightfield`. Rebuilding `TerrainLayers` changes the chunk layout. Keep the original streaming tree and its chunks if that layout matters.

Rime reads full layers from FB2 and 2013.2 and writes them only to FB2. A 2013.2 resource can still support specific edits. For example, visual terrain edits read Ultra settings, while conversion to FB2 uses High. There is no terrain project or interface implementation for 2014.4.

### Full terrain layers

[`TerrainLayers`](../RimeLib.Terrain/Resources/TerrainLayers.cs) groups the decoded terrain into `Height` (`TerrainHeightmap`), `Holes` (`bool[]`), `Disabled` (`TerrainNodeId` list), `Material` (`TerrainImage`), `Masks` (`TerrainMaskLayers`), `Color` (`TerrainColorLayer`), `Destruction` (`TerrainDestructionLayer`), `Settings` (`TerrainSettings`).

**Engine support**. `ITerrainCodec` reads the streaming tree on FB2 ([TerrainCodec](../RimeLib.Terrain.Frostbite2_0/TerrainCodec.cs)) and 2013.2 ([TerrainCodec](../RimeLib.Terrain.Frostbite2013_2/TerrainCodec.cs)). `ITerrainWriter` exists on FB2 only ([TerrainWriter](../RimeLib.Terrain.Frostbite2_0/TerrainWriter.cs)).

**Native data**. Masks, colour and destruction nodes keep their native tiles (BC1 colour, RLE destruction, mask subtiles with coverage bits). The writer rebuilds heights and the material tree and writes the other trees as decoded.

**Conversion limits**. Heights are flattened to one grid at the finest level, so the stock chunk layout, lod1 chunks and persistence are lost. Each node gets one lod0 chunk. FB2 has no holes, so a 2013.2 hole becomes ground at zero with flat occluder grids. Material indices pass through a caller map.

### Heightmaps and layer images

[`TerrainHeightmap`](../RimeLib.Terrain/Resources/TerrainHeightmap.cs) and [`TerrainImage`](../RimeLib.Terrain/Resources/TerrainImage.cs) store `.r16` or `.r8` samples with a JSON sidecar (`format`, `samples`, `width`, `height`, `minX`, `minZ`, `spacing`). Heights also carry `heightScale`, `minHeight`, `maxHeight`, `terrain` and `resampled`. Images can include `palette` and `backgroundMaterial`.

**Engine support**. The files are engine neutral. Heightmap `Read` accepts only `r16` sidecars. `Write` emits the samples and metadata. `TerrainImage` has `Write` only.

**Native data**. `Resampled` records interpolation, subsampling and uncovered samples.

**Conversion limits**. Mask layers export as `TerrainImage`. [`TerrainMaskPainter`](../RimeLib.Terrain/Resources/TerrainMaskPainter.cs) writes paint strokes into the mask tree with the rule of the editor. A layer stays hidden where the terrain has no combination of it and the other layers. The material palette holds at most 16 entries ([TerrainStrokes](../RimeLib.Terrain/Resources/TerrainStrokes.cs)).

### Surface tiles and layer masks

[`TerrainSurface`](../RimeLib.Terrain/Resources/TerrainSurface.cs) exposes `TerrainSurfaceTile` (level, index, box, `Heights`), `TerrainMaskNode` and `TerrainLayerMask` (`Samples`, `CoverageGridStack`).

**Engine support**. Only FB2 implements `ITerrainSurface` ([TerrainSurfaceReader](../RimeLib.Terrain.Frostbite2_0/TerrainSurfaceReader.cs)). The 2013.2 codec builds one internally.

**Native data**. `MissingChunks` and `Warnings` report what was not read.

**Conversion limits**. The reader skips color bytes. No 2013.2 `ITerrainSurface`, so [LevelTerrain](../RimeLib.Toolkit/Authoring/LevelTerrain.cs) surface reads fail on a 2013.2 mount.

### Stream nodes and material samples

Use [`TerrainStreamNode`](../RimeLib.Terrain/Resources/TerrainStreamNode.cs) and [`TerrainMaterialSamples`](../RimeLib.Terrain/Resources/TerrainMaterialSamples.cs) to inspect the streaming tree without rebuilding it.

**Engine support**. [Heightfield reader](../RimeLib.Terrain.Frostbite2_0/TerrainHeightfieldReader.cs) for FB2 and its 2013.2 subclass. The nodes describe the streaming tree, material, destruction and mask samples.

**Native data**. Stream nodes retain both chunk IDs and sizes. Samples keep run-length encoded bytes in `Rle` and per-line sizes in `LineSizes`. The enclosing heightfield keeps `MaskRaw`.

**Conversion limits**. Chunk IDs do not contain the streamed samples. These records alone cannot reconstruct the full tree.

### Embedded heightfield edits

Use [`TerrainHeightfield`](../RimeLib.Terrain/Resources/TerrainHeightfield.cs) with [`TerrainNodeEdit`](../RimeLib.Terrain/Resources/TerrainNodeEdit.cs) to change samples in an existing node.

**Engine support**. `ITerrainHeightfield` reads and writes on FB2 ([reader](../RimeLib.Terrain.Frostbite2_0/TerrainHeightfieldReader.cs)) and 2013.2 (subclass).

**Native data**. Everything but the edited node is reserialized from the read tree. The `*RewritesExactly` fields report round trip checks.

**Conversion limits**. An edit must match the embedded byte length of an existing node. Bounds, min/max and occluder grids are not rebuilt. Streamed tiles cannot be edited.

### Visual terrain edits

[`VisualTerrainInfo`](../RimeLib.Terrain/Resources/VisualTerrainInfo.cs) describes the original resource through [`VisualTerrainScattering`](../RimeLib.Terrain/Resources/VisualTerrainScattering.cs), [`VisualTerrainDraw`](../RimeLib.Terrain/Resources/VisualTerrainDraw.cs) and `VisualTerrainCombination`.

**Engine support**. `IVisualTerrain` reads and writes on FB2 ([reader](../RimeLib.Terrain.Frostbite2_0/VisualTerrainReader.cs)) and 2013.2 ([reader](../RimeLib.Terrain.Frostbite2013_2/VisualTerrainReader.cs)). 2013.2 also gives `Draws` through `ITerrainLayerCombinations`, read only.

**Native data**. Writes patch the shipped resource. Fields the record does not carry stay as shipped. EBX `TerrainMeshScatteringType` has no fields, so scattering lives only in `.Visual`.

**Conversion limits**. For quality-specific settings, the 2013.2 reader selects Ultra. Writing the edited value sets all four quality levels. 2013.2 `InstanceType` holds the raw `InstanceDataMode`. 2013.2 refuses layer flag and draw edits.

### Scattering conversion to FB2

Use [`VisualTerrainConversion`](../RimeLib.Terrain/Resources/VisualTerrainConversion.cs) when adapting scattering to the target engine. Keep the original visual terrain for later edits.

**Engine support**. The 2013.2 reader extracts scattering ([MeshScatteringConverter](../RimeLib.Terrain.Frostbite2013_2/MeshScatteringConverter.cs)). FB2 [TemplateVisualTerrain](../RimeLib.Terrain.Frostbite2_0/TemplateVisualTerrain.cs) consumes it.

**Native data**. `Warnings` names what is dropped.

**Conversion limits**. The converter selects High. `VisualTerrainInfo.Scattering` uses Ultra. The converter drops types disabled at High, texture atlas tiles and per-instance wind. `InstanceType` is remapped to 0, 1 or 2. `LockDensity` is forced true. Meshes absent from the bundle are left out. Enable `Scattering` to include scattered meshes.

### Terrain decals

[`TerrainDecalsResource`](../RimeLib.Terrain/Resources/TerrainDecalsResource.cs) describes two-dimensional, three-dimensional and water geometry through `DecalGeometry`, `DecalBlock`, `DecalVertex` and `DecalWaterVertex`.

**Engine support**. `ITerrainDecalsConverter` reads and writes on FB2 ([converter](../RimeLib.Terrain.Frostbite2_0/TerrainDecalsConverter.cs)) and 2013.2 ([converter](../RimeLib.Terrain.Frostbite2013_2/TerrainDecalsConverter.cs)).

**Native data**. 2013.2 keeps vertices as raw `VertexData` bytes. Its extra mask scattering shader and tangent flag are block fields.

**Conversion limits**. Conversion to FB2 drops tangent space blocks and all water blocks, and swaps in template decal shaders.

### Template terrain resources

[`TemplateVisualTerrainRequest`](../RimeLib.Terrain/Resources/ITemplateVisualTerrain.cs) selects the template. `GeneratedResource` and [`ConvertedTerrainResource`](../RimeLib.Terrain/Resources/ITerrainConverter.cs) carry the output.

**Engine support**. Rime converts only from 2013.2 to FB2 ([TerrainConverter](../RimeLib.Terrain.Frostbite2013_2/TerrainConverter.cs)). Any other target throws.

**Native data**. The FB2 `Terrain` root is rewritten as the streaming tree name. The template game supplies shaders and decals.

**Conversion limits**. Without `Keep3d` the 3d draws are dropped. Layers are remapped to the closest template combination.

[TerrainMaskTreeBuilder](../RimeLib.Terrain.Frostbite2013_2/TerrainMaskTreeBuilder.cs), [TerrainColorTreeBuilder](../RimeLib.Terrain.Frostbite2013_2/TerrainColorTreeBuilder.cs) and [HeightfieldBuildResultWriter](../RimeLib.Terrain.Frostbite2013_2/HeightfieldBuildResultWriter.cs) have no callers in the solution. [TerrainDecalBuilder](../RimeLib.Terrain.Frostbite2013_2/TerrainDecalBuilder.cs) is used by tests only.

## Havok collision and destruction

Check for unread shapes before rebuilding physics. A successful write can omit collision geometry. Use `dump_collision_shapes` to inspect decoded leaves, `convert_havok_physics` to check conversion and `round_trip_havok_objects` to check object rewrites.

Rime has Havok code for two engines. FB2 (BF3, Havok 2010.2) has readers and writers. The [2013.2 reader](../RimeLib.Havok.Frostbite2013_2/HavokConverter.cs) handles Havok 2012.2 collision. FB2 rebuilds packfiles from the shapes it reads. Destruction uses a separate `HavokDestructionConverter`. 2014.4 has no Havok project, so it has no reader and no writer. New physics objects target Havok 2010. The packfile wrappers can also preserve existing 2013.2 bytes.

### Collision shapes and placements

[`HavokCollision`](../RimeLib.Havok/HavokCollision.cs) contains a `Wrapper` and a list of [`hkpCollisionShape`](../RimeLib.Havok/hkpCollisionShape.cs) leaves. Each leaf describes a box, convex shape, cylinder, sphere, capsule or mesh.

- `Kind`, `Centre`, `Placement` and `LocalPlacement` identify and position the shape. [`hkpPlacement`](../RimeLib.Havok/hkpPlacement.cs) holds three columns, a translation and optional QsTransform rotation and scale.
- `Radius`, `HalfExtents`, `VertexA`, `VertexB`, `CylinderRadius`, `Vertices`, `Indices`, `Triangles` (part and material), `Planes` and `HasConnectivity` describe the geometry.
- The leaf also carries `Root`, `UserData`, `Material`, `CollisionFilterInfo`, `Instance` ([`hkpShapeInstance`](../RimeLib.Havok/hkpShapeInstance.cs)) and offsets.

**Engine support**. The FB2 [`ShapeReader`](../RimeLib.Havok.Frostbite2_0/Frostbite/ShapeReader.cs) and 2013.2 [`ShapeReader`](../RimeLib.Havok.Frostbite2013_2/Frostbite/ShapeReader.cs) expose shapes through [`HavokConverter.ReadCollision`](../RimeLib.Havok.Frostbite2_0/Converters/HavokConverter.cs). 2013.2 adds `hkpStaticCompoundShape`, `hkpBvCompressedMeshShape` and QsTransform placements. Only FB2 writes shapes, through [`HavokObjectModel`](../RimeLib.Havok.Frostbite2_0/Packfile/HavokObjectModel.cs) and [`HkPhysicsBuilder`](../RimeLib.Havok.Frostbite2_0/Packfile/HkPhysicsBuilder.cs). `Leaves` reads the output of `Write`.

**Native data**. The walk in [`HavokPhysicsData.GetShapes`](../RimeLib.Havok.Frostbite2_0/Frostbite/HavokPhysicsData.cs) counts each class it cannot read in `p_Unread`, for example `hkpMoppCode` and compressed meshes. `ReadCollision` discards these counts. `Rewrite` rebuilds from the leaves it received, so unread shapes can disappear silently. [HavokRoundTrip](../Utils/HavokRoundTrip/Program.cs) exposes the counts.

**Conversion limits**. The builder makes a new MOPP, lists and wrappers in BF3 layout. It keeps no source object identity. The fourth Havok triangle index is dropped. Connectivity is a flag only. Scale is baked into the shape. Sphere, capsule and cylinder radii use the largest axis scale. [`HkShapeLeaves`](../RimeLib.Havok.Frostbite2_0/Packfile/HkShapeLeaves.cs) rejects constraints, unsupported classes, compressed mesh convex pieces, chunk transforms or references, named materials, nonzero default filters and chunk material types other than 1.

### Physics wrapper and material indices

[`hkpPhysicsWrapper`](../RimeLib.Havok/hkpPhysicsWrapper.cs) stores `PartCount`, `Scale`, `MaterialCountUsed`, `HighestMaterialIndex`, `PartTranslations`, `LocalAabbs`, `MaterialIndices`, `MaterialFlagsAndIndices`.

**Engine support**. `HavokConverter` reads FB2 and 2013.2 wrappers. Edit materials through [`IHavokMaterials`](../RimeLib.Havok/IHavokMaterials.cs) for both. `WithoutParts` and `WithShapes` are FB2 only.

**Native data**. `HavokPhysicsData` keeps array offsets, the fifth water slot and relocations. The wrapper does not.

**Conversion limits**. A rewrite needs the original resource bytes. A non-empty fifth array throws.

### Authored colliders and breakable parts

The Blender contract supplies [`Collider`](../RimeLib.Havok/Authoring/CollisionInput.cs). The breakable path uses [`BreakableInput`](../RimeLib.Havok/Authoring/BreakableInput.cs), `BreakableModel` and `BreakableReadback`.

**Engine support**. Only FB2 writes breakables through [`BreakableBuilder`](../RimeLib.Havok.Frostbite2_0/BreakableBuilder.cs). Readback checks the 32-bit and 64-bit packfiles against each other.

**Native data**. All data comes from the authoring input.

**Conversion limits**. The builder rejects skinned breakables and colliders attached to bones. Breakable models need a support connection and allow up to 126 parts. Use primitives or convex hulls. A part without a collider gets a fitted box. Ordinary mesh colliders outside this path discard degenerate triangles.

### Authored ragdolls

[`RigPhysicsInput`](../RimeLib.Havok/Authoring/RigPhysicsInput.cs) describes rig physics through `Ragdoll`, `RagdollBody`, `RagdollConstraint` and `BoneCapsule`.

**Engine support**. FB2 builds rig physics through [`RigPhysicsBuilder`](../RimeLib.Havok.Frostbite2_0/RigPhysicsBuilder.cs). `ReadRagdoll` reads only resources this builder wrote.

**Native data**. Game ragdolls are not imported.

**Conversion limits**. Every body becomes a capsule or sphere. Ragdoll actions and phantoms throw in [`HkRagdoll`](../RimeLib.Havok.Frostbite2_0/Packfile/HkRagdoll.cs). Requires an unscaled armature, at most 15 bodies and a capsule at the root.

### Destruction object graphs

The `HkObject` graph contains `HkRootLevelContainer`, `HavokPhysicsContainer` and the destruction classes `HkdBreakableBody`, `HkdBreakableShape`, `HkdCompoundBreakableShape`, connections, actions, fractures.

**Engine support**. On FB2, `HkClasses` reads and writes the graph. See [`HkObject`](../RimeLib.Havok.Frostbite2_0/Packfile/HkObject.cs) and [`HkDestruction`](../RimeLib.Havok.Frostbite2_0/Packfile/HkDestruction.cs). `Rewrite(byte[])` round trips. For 2013.2, `HkClasses2012` reads the graph in [`HkDestruction`](../RimeLib.Havok.Frostbite2013_2/Packfile/HkDestruction.cs), then [`DestructionConversion`](../RimeLib.Havok.Frostbite2013_2/Packfile/DestructionConversion.cs) builds FB2.

**Native data**. FB2 throws on a class it does not model. 2012 keeps an `HkUnreadObject` with class name and offset only, and its `Write` throws.

**Conversion limits**. The conversion drops unmodelled classes and `hkdDebrisFracture.m_controlShapes` and reports them in `p_Dropped`. Two property keys are renumbered. Conversion generates the FB2 shape key to child map. Physics is rebuilt from leaves.

### World hinges

[`hkpHinge`](../RimeLib.Havok/hkpHinge.cs) describes a hinge through `Pivot`, `Axis`, `Up`, `Limits`, `Friction`.

**Engine support**. FB2 `Rewrite` writes a hinge together with shapes.

**Native data**. Other constraints stay in the source resource.

**Conversion limits**. Only a hinge to the world. Ordinary readback refuses constraints.

### Packfile pairs and cloth

Use [`HavokPackfilePair`](../RimeLib.Havok.Frostbite2_0/Frostbite/HavokPackfilePair.cs) and the 2013.2 [`HavokClothPhysicsData`](../RimeLib.Havok.Frostbite2013_2/Frostbite/HavokClothPhysicsData.cs) to preserve packfile bytes without rebuilding the objects.

**Engine support**. Byte round trip through FB2 [`ResourceStructs`](../RimeLib.Havok.Frostbite2_0/ResourceStructs.cs) for HavokPhysicsData, HavokDestructionPhysicsData and RagdollResource on FB2 and 2013.2. Cloth through the 2013.2 `ResourceStructs` only.

**Native data**. Bytes after each packfile inside its size are kept.

**Conversion limits**. Cloth has no object model and no conversion.

## Animation banks and ANT generic data

Choose `AnimationInput` for new animations, `ImportedAnimationBank` for 2013.2 to FB2 conversion and the clip codec for edits that fit the existing FB2 bank.

Rime has animation code for Frostbite 2 (FB2) and Frostbite 2013.2 only. No animation reader or writer exists for 2014.4. In an ANT GenericData stream, an `AnimationSetBank` holds a big-endian `PackagingType` and then an `Archive` of `Instance` objects. Each object has a `LayoutHeader`, `Values` in field order and a `Data` header. A bool is stored as its raw byte.

### Authored skeletons and animation clips

`AnimationInput` in [AnimationInput.cs](../RimeLib.Animation/Authoring/AnimationInput.cs) describes joints as `Joint(Name, Parent, Bind[16])` and clips as `Clip(Id, Name, Frames, Rate, Samples)`. Each bone uses eight floats per frame for quaternion rotation (xyzw), translation (xyz) and uniform scale. An optional `AnimationGraph(Initial, States, Transitions)` connects the clips.

**Engine support**. On FB2, [AnimationBuilder.cs](../RimeLib.Animation.Frostbite2_0/Authoring/AnimationBuilder.cs) and [AnimationBankWriter.cs](../RimeLib.Animation.Frostbite2_0/Authoring/AnimationBankWriter.cs) write packaging type 3. [AnimationBankReader.cs](../RimeLib.Animation.Frostbite2_0/Authoring/AnimationBankReader.cs) reads the bank back for the build check only. 2013.2 and 2014.4 have no builder. [AssetBuild.Animation.cs](../RimeLib.Toolkit/Authoring/AssetBuild.Animation.cs) calls the builder.

**Native data**. Nothing native is kept. Graph node layout stays with the editor.

**Conversion limits**. Write only. No game bank becomes an `AnimationInput`. Clips are written as RAW clips behind looping controllers. States only loop one clip. Transitions only compare one input with `>` or `<` and blend linearly. Scale is uniform. A rig gets the two helper joints `Reference` and `AITrajectory`, and the rig has at most 253 user bones.

### Animation builder output

`AnimationBuild` in `AnimationInput.cs` carries `NativeSkeleton(Name, Parents, ModelPose, LocalPose)`, `Bank` bytes, `JointMap(Names, Native, Reference, Trajectory)`, `AnimationCondition` list, `AnimationSelectors`, `AnimationSlots`.

**Engine support**. FB2 output of the builder. The engine's `IAssetPartitions.Animation` consumes it.

**Native data**. The `Bank` byte array holds the native bank.

**Conversion limits**. FB2 only.

### Imported animation controllers

`ImportedAnimationBank` in [ImportedAnimationBank.cs](../RimeLib.Animation/Frostbite/ImportedAnimationBank.cs) keeps objects in bank order as `ClipController`, `LoopingController`, `ControllerUpdate`, `ControllerFeature` or `SourceObject(Instance)`.

**Engine support**. For 2013.2 input, [AnimationBankImporter.cs](../RimeLib.Animation.Frostbite2013_2/AnimationBankImporter.cs) needs packaging type 2. For FB2 output, [ImportedAnimationBankWriter.cs](../RimeLib.Animation.Frostbite2_0/ImportedAnimationBankWriter.cs) uses [AntLayouts.cs](../RimeLib.Animation.Frostbite2_0/AntLayouts.cs). The only direction is 2013.2 to FB2. The `convert_animation_bank` command and `ConvertedClosure` in RimeLib.Cmd call it.

**Native data**. `SourceObject` keeps every uninterpreted object in its source layout.

**Conversion limits**. The writer drops a nonzero `TickOffset` or `TrimOffset` and logs it. A looping controller always covers the whole clip. The 2013.2 `Modes` byte becomes FB2 `DeltaTrajectory`. A `SourceObject` whose layout has other fields, offsets or size in FB2 throws `NotSupportedException`. True becomes 0xFF and empty strings become null. The writer adds new init param objects after the bank's own objects.

### GenericData archives

`AnimationSetBank` and `Archive` describe the bank structure. See [AnimationSetBank.cs](../RimeLib.Animation/Frostbite/AnimationSetBank.cs), [Archive.cs](../RimeLib.Animation/EA/GenericData/Archive.cs) and [Instance.cs](../RimeLib.Animation/EA/GenericData/Instance.cs).

**Engine support**. Rime reads and writes the bank in both engines. For the FB2 round trip, see [AssetBankStructs.cs](../RimeLib.Animation.Frostbite2_0/AssetBankStructs.cs). For 2013.2 static banks, [StaticBankMerge.cs](../RimeLib.Animation.Frostbite2013_2/StaticBankMerge.cs) merges raw bytes, but nothing in the repository calls it.

**Native data**. Values that no field interprets stay in `Instance.Values`. The reflection blob holds the layouts.

**Conversion limits**. FB2 `round_trip_resources` refuses packaging types other than AnimationSet because the writer omits their package metadata.

### Animation track keys

`AnimTrackData` in [AnimTrackData.cs](../RimeLib.Animation.Frostbite2_0/Frostbite/AnimTrackData.cs) stores keys as `AnimKey(Time, Value, InTanX, InTanY, OutTanX, OutTanY)`.

**Engine support**. Read and write for FB2 and 2013.2 through [ResourceStructs.cs](../RimeLib.Animation.Frostbite2_0/ResourceStructs.cs). The layout is the same in both.

**Native data**. No unknown fields.

**Conversion limits**. 2014.4 has no corresponding codec.

### Clip inspection and patches

`IAnimationBankCodec` in [IAnimationBankCodec.cs](../RimeLib.Animation/IAnimationBankCodec.cs) exposes decoded clips and accepts edit JSON with `index`, `frames`, `constants`, `palette`, `data` and `keys`.

**Engine support**. On FB2 only, [AnimationBankCodec.cs](../RimeLib.Animation.Frostbite2_0/Frostbite/AnimationBankCodec.cs) dumps, checks and patches banks. Raw, Frame, DCT, VBR and CURV clips decode. Raw, Frame, DCT and VBR clips encode from new keys. CURV clips encode at their original key times only.

**Native data**. The unchanged bytes of the shipped bank. Use `dump_animation_bank` to find clip indices for `patch_animation_bank`.

**Conversion limits**. Only an edit with `keys` can change the size of a clip, and a static bank does not take one. DCT and VBR are lossy, and decoding normalises quaternions, so their values do not round-trip exactly. All vectors of a VBR clip share one range, and the game places them wrong by up to 1/8192 of it. A joint that is 100 m away moves the others by 1.2 cm, and children in a chain add up their errors. `patch_animation_bank` warns above 1 mm. `AnimationInspector` produces a read-only report for FB2.

## Enlighten, audio, UI movies and other resources

Frostbite 2014.4 has no reader or writer for any format in this section. [RimeLib.Content.Frostbite2014_4](../RimeLib.Content.Frostbite2014_4/) only mounts its content. [RimeLib.UI](../RimeLib.UI/) is the viewer application. It has no file format of its own.

### Enlighten database inspection

[IEnlightenCodec.cs](../RimeLib.Enlighten/IEnlightenCodec.cs) defines `EnlightenResourceDump(Fields, ReEncodesExactly)`. Each resource type supplies an anonymous JSON object for `Fields`.

**Engine support**. FB2 reads and writes `EnlightenDatabase`, `EnlightenProbeSet`, `EnlightenShaderDatabase`, `StaticEnlightenDatabase` and `EnlightenSystem` in [EnlightenCodec.cs](../RimeLib.Enlighten.Frostbite2_0/EnlightenCodec.cs). Each dump checks a byte-exact rewrite. 2013.2 has no codec. 2014.4 has no corresponding codec.

**Native data**. `EnlightenDatabase.TrailingData` holds the bytes after the known fields. `EnlightenSystem` keeps `MetaData`, `Radiosity`, `InputWorkspace`, `Visibility` and `Materials` as opaque byte arrays ([EnlightenSystem.cs](../RimeLib.Enlighten.Frostbite2_0/EnlightenSystem.cs)).

**Conversion limits**. The static database dump gives only the probe count. Opaque system data cannot be edited. A lightmap instance holds a GUID and transform, so the bake is stale after the object moves. Only `dump_enlighten` and `dump_level_enlighten` use this codec. FB2 Enlighten types are outside `round_trip_resources` ([DumpLevelEnlightenCommand.cs](../RimeLib.Cmd/Commands/Game/DumpLevelEnlightenCommand.cs)).

### Probe lighting and radiosity conversion

[IEnlightenConverter.cs](../RimeLib.Enlighten/IEnlightenConverter.cs) defines `ConvertedEnlightenResource(Name, Type, Data, Meta)`. Supply the source bytes and `p_Light` (16 floats per probe for red, green, blue and sky visibility). Optional inputs are `p_Lightmaps` and `p_Live`.

**Engine support**. 2013.2 to FB2 only, in [EnlightenConverter.cs](../RimeLib.Enlighten.Frostbite2013_2/EnlightenConverter.cs). The 2013.2 database becomes an FB2 database plus one `EnlightenProbeSet` per set. With `p_Live` it also gives one `EnlightenSystem` per system ([RadiosityConverter.cs](../RimeLib.Enlighten.Frostbite2013_2/RadiosityConverter.cs)) and converts the shader database. With `p_Live` the static database is disabled and empty. Otherwise `p_Light` supplies its probes. Any other target throws. 2013.2 round trips only `EnlightenStaticDatabase` and `EnlightenShaderDatabase` ([ResourceStructs.cs](../RimeLib.Enlighten.Frostbite2013_2/ResourceStructs.cs)).

**Native data**. Rime does not compute probe light. The caller supplies it as a file through `SetLightProbesCommand` and the lightmap placements through `SetLightmapsCommand` ([SbBuilding](../RimeLib.Cmd/Commands/SbBuilding/)). [ConvertedClosure.cs](../RimeLib.Cmd/ConvertedClosure.cs) leaves out the Enlighten assets when no probe light is set.

**Conversion limits**. Probe sets get extra grids that reach past their box to fill in for the source lightmaps. These grids are approximations. The source lightmap instances are not carried over. FB2 instances come only from `p_Lightmaps`, and in live mode a mesh is placed only when the source has a hash for it. Terrain lightmaps in live radiosity throw `NotSupportedException`.

### Scaleform movies

In [RimeLib.Content/Scaleform](../RimeLib.Content/Scaleform/SwfFile.cs), `SwfFile` records the signature, version, frame rectangle with `RectBits`, frame rate, frame count and tags as a list of `SwfTagSection` records.

**Engine support**. `SwfMovie` reads and writes on FB2 and 2013.2 through one `IResourceStructs` ([ResourceStructs.cs](../RimeLib.Content.Frostbite2_0/Resources/ResourceStructs.cs)). It handles FWS, CWS, GFX and CFX.

**Native data**. Each tag body is raw bytes in `SwfTagSection.Data`. `LongHeader` and `RectBits` are kept so the rewrite is exact.

**Conversion limits**. Tag bodies are not decoded. `DumpSwfJsonCommand` prints raw hex. Editing needs an outside tool, and `ReplaceResourceCommand` then swaps the data in. The converted closure does not convert movies. `UITtfFontFile` has no reader.

### Compiled Lua scripts

`CompiledLuaResource` in [CompiledLuaResource.cs](../RimeLib.Content.Frostbite2013_2/Resources/CompiledLuaResource.cs) stores `Version`, `IsByteCode`, `SignatureArgCount`, `SignatureName`, `SignatureArgs` and `Payload`.

**Engine support**. 2013.2 reads and writes it. FB2 has no such resource.

**Native data**. The Lua bytecode stays opaque in `Payload`.

**Conversion limits**. Rime cannot decompile the bytecode or convert the script to FB2.

### Audio extraction

[RimeLib.Audio](../RimeLib.Audio/EA/Audio/SndPlayerAssetHeader.cs) defines `SndPlayerAssetHeader`, the Format1 `ChunkHeader`, `EALayer3Header`, `EaLayer32Block`, the `Xas1` decoder and the `WaveFile` writer. [Recording](../RimeLib.Audio/Recording.cs) holds the 16-bit samples of a WAV file and its loop. [SoundSegment](../RimeLib.Audio/EA/Audio/SoundSegment.cs) reads and writes one 16-bit PCM segment of a sound chunk.

**Engine support**. FB2 only. [Utils/AudioExtractor](../Utils/AudioExtractor/Program.cs) mounts BF3 superbundles, reads `SoundWaveAsset` chunks and decodes XAS1 to WAV. [SoundPatches](../RimeLib.Toolkit.Frostbite2_0/Authoring/SoundPatches.cs) copies weapon sounds with new recordings for [`build_sound`](repl-commands.md). No 2013.2 or 2014.4 path.

**Native data**. The header bits for codec, play type and loop are decoded. Sample data stays in the chunk.

**Conversion limits**. New recordings are written as 16-bit PCM, which the engine plays. There is no encoder for the game's compressed formats: `Xas1.EncodeBlock` is private and has no callers. EA Layer 3, Speex and XMA are not decoded. [SoundClosure](../RimeLib.Cmd/SoundClosure.cs) copies compatible audio chunks unchanged during partition conversion and filters incomplete sounds.

### Resources without dedicated decoders

A resource type name can identify an opaque payload even when Rime has no model for its contents.

**Engine support**. Of the types in [ResourceType.cs](../RimeLib.Content/Frostbite/ResourceType.cs), no dedicated resource decoder was found for `AnimatedPointCloud`, `ImpulseResponse`, `RawFileData`, `UITtfFontFile`, `MeshEmitterResource`, `HeightfieldDecal`, `ZoneStreamerGrid`, `IesResource`, `MorphTargetsResource`, `BundleRefTableResource`, `LinearMediaAsset`, `PamReplayResource`, `PSDResource`, `NewWaveResource`, `FifaPhysicsResourceData`, `Dx11ShaderProgramDatabase`, `EAClothData`, `EAClothEntityData` or `EAClothAssetData`. `HavokClothPhysicsData` is round trip only on 2013.2.

**Native data**. The whole payload is opaque.

**Conversion limits**. The [conversion log](../RimeLib.Cmd/ConvertedClosure.cs) groups omitted types under `Resources not converted yet`. A bundle can carry them only verbatim, for example with `AddExistingResourceWithChunksCommand`.

## Assets, levels and patches

Only FB2 has authored asset and world writers, a full terrain writer and a level mesh exporter. Frostbite 2013.2 has partition JSON and superbundle support, so project changes, patches and JSON partition bundles work there. Frostbite 2014.4 has only a mounter ([EngineMounter.cs](../RimeLib.Content.Frostbite2014_4/Mounting/EngineMounter.cs)), with no partition reader and no superbundle serializer, so no format in this section reads or writes it.

Keep the project directory and the patch archive separate. For example, a project can use `.added.json` to record an addition. A patch must carry the new partition itself.

### Blender asset documents and build requests

`AssetRequest` identifies an `AssetDocument` by its `Asset` path. It also carries `Editor`, `Library`, `Preview`, `Target`, `Declarations` and `Import`. The request target overrides the document target. See [AssetDocument.cs](../RimeLib.Toolkit/Authoring/AssetDocument.cs) and [AssetEditor.cs](../RimeLib.Toolkit/Authoring/AssetEditor.cs).

The Blender JSON document contains `Id`, `Name`, `Parts`, `Materials`, `Target`, `Colliders`, `Bones`, `Clips`, `Animation` and the derived fields `Connections` and `Fixed`. Each `AssetMaterial` has an `Id`, `Name`, `Color`, `Texture` (PNG data URI) and `Expression` of type `MaterialExpression`. An `AssetTarget` specifies `Level`, `Mode`, `Bundles`, `Overrides` and `Superbundles`.

**Engine support**. On FB2, `AssetBuild.Asset` writes MeshSet, physics, animation bank, ragdoll, textures, shader database and model partitions into a CAS superbundle `win32/rime_<guid>`, then reads it back and verifies it ([AssetBuild.cs](../RimeLib.Toolkit/Authoring/AssetBuild.cs), [AssetPartitions.cs](../RimeLib.Toolkit.Frostbite2_0/Authoring/AssetPartitions.cs)). On 2013.2 and 2014.4, the build fails with “This engine has no asset writer”.

**Native data**. Unknown fields in parts, materials, expressions, colliders, ragdolls, bones, clips and animation graphs become `Unsupported` paths such as `animation/states/<id>/x`. Only paths survive. Extra root fields are ignored. `build_asset` rejects all recorded paths and `build_shaders` checks `materials/`. MapEditor editor state merges in through `AssetEditor.Apply`. Output is a [`BuildReport`](../RimeLib.Toolkit/Authoring/BuildReport.cs).

**Conversion limits**. Graph node layout (`x`, `y`) and graph nodes the output does not use stay in the editor and are dropped from the build. No import back from native assets.

### Level bundle requests

`LevelRequest` names a `Superbundle` and can supply `Partitions` as a JSON array file. See [LevelBundle.cs](../RimeLib.Toolkit/Authoring/LevelBundle.cs), [LevelWorld.cs](../RimeLib.Toolkit/Authoring/LevelWorld.cs) and [LevelTerrain.cs](../RimeLib.Toolkit/Authoring/LevelTerrain.cs).

- `World` uses `LevelWorldRequest.Placements`. Each `LevelPlacement` carries an `Id`, a `LevelBlueprint` (Partition, Instance, Type), a `Transform` of 12 doubles and `Excluded`. `World.Mode` uses `LevelModeRequest` for what refers to content of a game mode: its own `Placements`, the names of `Partitions` and the indices of `Bundles`. It goes into the bundle `<superbundle>_mode`.
- `Terrain` uses `TerrainRequest` with Level, StreamingTree, Folder and `Edits.Strokes`. Each `TerrainStrokeRequest` specifies Id, Op, Dabs, Layer, Material and Source for a stored heightmap.

**Engine support**. Rime writes CAS bundles on FB2 and non-CAS bundles on 2013.2. Both accept JSON partitions. Only FB2 writes a world partition (`WorldPartData` of placed objects) ([LevelWorld.cs](../RimeLib.Toolkit.Frostbite2_0/Authoring/LevelWorld.cs)). Only FB2 writes the terrain streaming tree and chunks ([TerrainWriter.cs](../RimeLib.Terrain.Frostbite2_0/TerrainWriter.cs)).

**Native data**. The stock terrain tree is decoded, strokes apply, and the whole tree is encoded again in `<superbundle>_terrain`. Placement identifiers come back in `LevelWorldReport`, those of the game mode in its `Mode`.

**Conversion limits**. A painted layer stays hidden where the terrain has no layer combination of it and the other layers. `Warnings` gives the area. The `LevelPlacement.Transform` comment says "left", but the FB2 writer fills `right`.

### Project changes and partition files

A project groups changes by alias. Store changes under `changes/<alias>/<partition>.changes.json`, with `.removed.json` and `.added.json` for removals and additions. Whole partitions use `assets/<alias>/<partition>.partition.json`.

`ChangeEntry` records Operation, Group, Instance, Path, Index, To, Old, New, Element, Value, Before and After. See [ChangeEntry.cs](../RimeLib.Modding/ChangeEntry.cs), [ChangeStore.cs](../RimeLib.Modding/ChangeStore.cs) and [ChangeValues.cs](../RimeLib.Modding/ChangeValues.cs).

**Engine support**. Read and write on FB2 and 2013.2 through each engine's partition converter. Values use one engine-neutral JSON form. References are `PartitionGuid`/`InstanceGuid`, or `InstanceIndex` for 2013.2 instances without a GUID.

**Native data**. Entries record expected old values and list neighbours. They apply only to a fresh parse of the game file. `GameFingerprint` hashes every `layout.toc`.

**Conversion limits**. A 2013.2 index id is only valid for the game build it was recorded on. A changed build is a warning, and each failed check becomes a conflict.

### Rime patch archives

A `RimePatch` ZIP archive omits project aliases. Project `.added.json` files are invalid in patches. See [RimePatch.cs](../RimeLib.Modding/RimePatch.cs), [PatchApplier.cs](../RimeLib.Modding/PatchApplier.cs) and [LevelGenerator.cs](../RimeLib.Modding/LevelGenerator.cs).

- `manifest.json` stores the `RimePatchManifest` fields Format, Id, Name, Version, Author, Engine, Fingerprint, Groups, Requires and CopyOutsideChanges.
- Use `changes/<partition>.changes.json` and `changes/<partition>.removed.json` for changes and removals.
- Added partitions use `assets/<partition>.partition.json`. The optional `bundles.json` maps them to level bundles.

**Engine support**. Read and write. `LevelGenerator` clones every level bundle ([BundleCloner.cs](../RimeLib.Toolkit/Building/BundleCloner.cs)) and writes a CAS or non-CAS superbundle. FB2 and 2013.2.

**Native data**. Holds no game bytes. Native data comes from the vanilla game at apply time.

**Conversion limits**. Unknown files are refused. A patch for another engine is refused. Changes outside the level superbundle are refused unless `CopyOutsideChanges` is set. Removal outside it is always refused.

### Level layout and editable placements

`LevelLayout` contains `LevelSubWorld` and `LevelPlacement` records. A placement identifies Mesh, World, Parent, Source, Links and Root. See [LevelLayout.cs](../RimeLib.Editor/Levels/LevelLayout.cs) and [LevelWalker.cs](../RimeLib.Editor/Levels/LevelWalker.cs).

**Engine support**. Read only. Walks parsed partitions by reflection, so it works wherever a partition reader exists (FB2, 2013.2).

**Native data**. `FieldPlacementSource` identifies a transform field. `StaticModelGroupSource` specifies a member, index and whether the transform comes from physics.

**Conversion limits**. Static model group transforms from Havok physics data are not editable (`IsEditable` false). Skipped blueprints are summarised in `Warnings`.

### Level mesh export

`IToolKit` represents the level with a glTF `SceneBuilder` and placements of 12 floats each (right, up, forward, trans). See [IToolKit.cs](../RimeLib.Toolkit/IToolKit.cs) and [LevelMeshConverter.cs](../RimeLib.Toolkit.Frostbite2_0/LevelMeshConverter.cs).

**Engine support**. Read and export only, FB2.

**Native data**. MeshSets are decoded through `IMeshSetCodec`.

**Conversion limits**. Excluded world parts, unsupported references and missing MeshSets are skipped with a log line. No import.

## Editor views and build files

Keep the source assets and external files alongside the report. An inspection shows what Rime found. A recipe tells Rime how to build from mounted content. A build report identifies the files the build produced.

### Mesh and texture views

Use [`MeshData`](../RimeLib.Editor/AssetData/MeshData.cs) and [`TextureData`](../RimeLib.Editor/AssetData/TextureData.cs) to inspect geometry and texture surfaces.

**Engine support**. [Codec readers](../RimeLib.Editor/AssetData/CodecReaders.cs) project FB2 and 2013.2 MeshSet and texture resources into levels of detail and texture surfaces.

**Native data**. `Source` retains the decoded `MeshSetModel` or `TextureImage`. `Warnings` records omissions.

**Conversion limits**. Read-only views. The source model has the same template requirements as its codec. [`ShaderData`, `AnimationData` and `ParticleData`](../RimeLib.Editor/AssetData/AssetData.cs) are placeholders without readers.

### Animation dependency reports

Use [`AnimationInspection`](../RimeLib.Animation/AnimationInspection.cs) to trace which animation assets a subject references.

**Engine support**. [FB2 inspector](../RimeLib.Animation.Frostbite2_0/Frostbite/AnimationInspector.cs) reads animation projects, references, packages, graph nodes, actors, weapons and clips.

**Native data**. Reports retain source identities and links. Original objects remain in the game.

**Conversion limits**. Static dependencies only. No playback decision or bank writer from this report.

### Level recipes

[`LevelRecipe`](../RimeLib.Cmd/Commands/Base/BuildLevelCommand.cs) combines `BundleRecipe`, `TemplateRecipe`, `HoistRecipe` and `MaterialGridRecipe` to describe a build.

**Engine support**. `build_level` reads from mounted `Game` (default 1). Use a single matching mount because the recipe passes no explicit target ID. The recipe’s `Engine`, `Output` and `Cas` (true when absent) go to `build_sb`. Each `BundleRecipe` drives a `build_bundle` sequence.

**Native data**. Names and selections refer to mounted content. Native bytes remain in that content.

**Conversion limits**. No reverse recipe extraction. Missing dependencies and unavailable engine services limit the build.

### Asset and shader build reports

[`BuildReport`](../RimeLib.Toolkit/Authoring/BuildReport.cs) identifies outputs and dependencies through `ReportEntry`, `ReportDependency` and `RuntimeSummary`.

**Engine support**. FB2 `build_asset` and `build_shaders` both produce `build.json`. Asset reports include mesh, material, physics, animation and runtime references.

**Native data**. Paths are relative to the report. Asset entries point `Data` at the `.sb` file and leave `Meta` null. Shader builds reference `shaderdb.data` and `shaderdb.meta`. Dependencies identify content provided by the target.

**Conversion limits**. The report alone cannot recreate the asset, the external files or uncopied dependencies.
