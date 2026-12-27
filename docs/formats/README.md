# Native Frostbite formats

## Windows games

- [Frostbite 2.0 (Battlefield 3)](Frostbite2_0/README.md)
- [Frostbite 2013.2 (Battlefield 4)](Frostbite2013_2/README.md)

## Files and records

| Format | Battlefield 3 | Battlefield 4 |
| --- | --- | --- |
| Package manifests (`package.mft`) | [2.0](Frostbite2_0/content.md#select-the-package-and-revision) | [2013.2](Frostbite2013_2/content.md#locate-a-superbundle) |
| Content layout (`layout.toc`) | [2.0](Frostbite2_0/content.md#select-the-package-and-revision) | [2013.2](Frostbite2013_2/content.md#locate-a-superbundle) |
| Superbundle tables of contents (`.toc`) and data files (`.sb`) | [2.0](Frostbite2_0/content.md#select-a-range-in-the-superbundle) | [2013.2](Frostbite2013_2/content.md#locate-a-superbundle) |
| Content catalogs (`cas.cat`) and archives (`.cas`) | [2.0](Frostbite2_0/content.md#resolve-a-catalog-hash) | [2013.2](Frostbite2013_2/content.md#resolve-a-catalog-hash) |
| Embedded bundle manifests | [2.0](Frostbite2_0/bundles.md#decode-the-embedded-manifest) | [2013.2](Frostbite2013_2/bundles.md#decode-the-embedded-manifest) |
| Content-addressable storage bundles | [2.0](Frostbite2_0/bundles.md#read-a-cas-bundle) | [2013.2](Frostbite2013_2/bundles.md#read-the-cas-alternative) |
| Chunk records and resource metadata | [2.0](Frostbite2_0/bundles.md#connect-records-to-payloads) | [2013.2](Frostbite2013_2/bundles.md#trace-a-resource-identifier) |
| Bundle deltas and patch instructions | [2.0](Frostbite2_0/content.md#reconstruct-an-embedded-delta) | [2013.2](Frostbite2013_2/content.md#reconstruct-an-embedded-delta) |
| Typed manifest fields (`DbObject`) | [2.0](shared/records.md#read-a-field) | [2013.2](shared/records.md#read-a-field) |
| Compressed blocks | [2.0](shared/records.md#frostbite-20-zlib-segments) | [2013.2](shared/records.md#frostbite-20132-packed-blocks) |
| EBX partitions | [2.0](Frostbite2_0/ebx.md) | [2013.2](Frostbite2013_2/ebx.md) |
| EBX field descriptors and type codes | [2.0](shared/ebx-fields.md) | [2013.2](shared/ebx-fields.md) |
| Levels, sub-worlds and game modes | [2.0](Frostbite2_0/levels.md) | [2013.2](Frostbite2013_2/levels.md) |
| Network registries | [2.0](Frostbite2_0/levels.md#read-the-network-registries) | [2013.2](Frostbite2013_2/levels.md#find-the-owning-network-registry) |
| Materials and mesh variation databases | [2.0](Frostbite2_0/materials.md) | [2013.2](Frostbite2013_2/materials.md) |
| Sound waves, variations, segments and subtitles | [2.0](Frostbite2_0/audio.md) | [2013.2](Frostbite2013_2/audio.md) |
| Heightfields and terrain tiles | [2.0](Frostbite2_0/terrain.md#decode-a-heightfield) | [2013.2](Frostbite2013_2/terrain.md#decode-a-heightfield) |
| Animation banks and clips | [2.0](Frostbite2_0/animation.md) | [2013.2](Frostbite2013_2/animation.md) |
| Animation state chunks | – | [2013.2](Frostbite2013_2/animation.md#animation-state-chunks) |
| Bone collision and ragdoll constraints | [2.0](Frostbite2_0/ragdolls.md) | [2013.2](Frostbite2013_2/ragdolls.md) |
| Light grid of VU (`lightgrid.bin`) | [Light grid](light-grid.md) | – |
| Scaleform movies | [2.0](shared/movies.md) | [2013.2](shared/movies.md) |
| Movie texture assets | [2.0](shared/movie-textures.md) | [2013.2](shared/movie-textures.md) |

## Resource types

The type value identifies the payload format in a bundle. “Undocumented” means the type has a known name and value but no layout guide. A dash means the available records do not establish use in that game.

| Native name | Type value | Battlefield 3 | Battlefield 4 |
| --- | --- | --- | --- |
| `AnimatedPointCloud` | `0xC6DBEE07` | Undocumented | – |
| `AnimTrackData` | `0xD070EED1` | [Animation](Frostbite2_0/animation.md#separate-animation-tracks) | [Animation](Frostbite2013_2/animation.md#separate-animation-tracks) |
| `AssetBank` | `0x51A3C853` | [Animation](Frostbite2_0/animation.md) | [Animation](Frostbite2013_2/animation.md) |
| `AtlasTexture` | `0x957C32B1` | – | [Textures](Frostbite2013_2/textures.md#read-an-atlas) |
| `CompiledLuaResource` | `0xAFECB022` | – | [Lua](Frostbite2013_2/lua.md) |
| `Dx11ShaderProgramDatabase` | `0xF04F0C81` | – | Undocumented |
| `Dx11Texture` | `0xBCC7FB86` | – | Undocumented |
| `DxShaderDatabase` | `0xE565EB15` | [Shaders](Frostbite2_0/shaders.md) | – |
| `DxShaderProgramDatabase` | `0x10F0E5A1` | [Shaders](Frostbite2_0/shaders.md#built-in-programs) | – |
| `DxTexture` | `0x5C4954A6` | [Textures](Frostbite2_0/textures.md) | [Textures](Frostbite2013_2/textures.md) |
| `EnlightenDatabase` | `0x70C5CB3E` | [Lighting](Frostbite2_0/lighting.md) | [Lighting](Frostbite2013_2/lighting.md) |
| `EnlightenProbeSet` | `0xE156AF73` | [Lighting](Frostbite2_0/lighting.md) | – |
| `EnlightenShaderDatabase` | `0x59CEEB57` | [Lighting](Frostbite2_0/lighting.md) | [Lighting](Frostbite2013_2/lighting.md) |
| `EnlightenStaticDatabase` | `0xC6CD3286` | – | [Lighting](Frostbite2013_2/lighting.md) |
| `EnlightenSystem` | `0x5BDFDEFE` | [Lighting](Frostbite2_0/lighting.md) | – |
| `HavokClothPhysicsData` | `0xE36F0D59` | – | [Physics](Frostbite2013_2/physics.md#destruction-ragdolls-and-cloth) |
| `HavokDestructionPhysicsData` | `0x4864737B` | [Destruction](Frostbite2_0/destruction.md) | [Destruction](Frostbite2013_2/destruction.md) |
| `HavokPhysicsData` | `0x91043F65` | [Physics](Frostbite2_0/physics.md) | [Physics](Frostbite2013_2/physics.md) |
| `ImpulseResponse` | `0xC78B9D9D` | Undocumented | – |
| `IShaderDatabase` | `0x36F3F2C0` | [Shaders](Frostbite2_0/shaders.md) | [Shaders](Frostbite2013_2/shaders.md) |
| `ITexture` | `0xC417BBD3` | Undocumented | – |
| `MeshSet` | `0x49B156D4` | [Meshes](Frostbite2_0/meshes.md) | [Meshes](Frostbite2013_2/meshes.md) |
| `MovieTexture` | `0x31E779A2` | – | Undocumented |
| `OccluderMesh` | `0x30B4A553` | [Meshes](Frostbite2_0/meshes.md#occlusion-geometry) | – |
| `RagdollResource` | `0x319D8CD0` | [Ragdolls](Frostbite2_0/ragdolls.md#select-the-standalone-packfile) | [Ragdolls](Frostbite2013_2/ragdolls.md#select-the-havok-image) |
| `RawFileData` | `0x3568E2B7` | Undocumented | – |
| `RenderTexture` | `0x41D57E10` | Undocumented | – |
| `StaticEnlightenDatabase` | `0x7AEFC446` | [Lighting](Frostbite2_0/lighting.md) | – |
| `SwfMovie` | `0x2D47A5FF` | [Movies](shared/movies.md) | [Movies](shared/movies.md) |
| `Terrain` | `0x6BB6D7D2` | [Terrain](Frostbite2_0/terrain.md) | – |
| `TerrainDecals` | `0x15E1F32E` | [Terrain](Frostbite2_0/terrain.md) | [Terrain](Frostbite2013_2/terrain.md) |
| `TerrainLayerCombinations` | `0xA23E75DB` | – | [Terrain](Frostbite2013_2/terrain.md) |
| `TerrainStreamingTree` | `0x22FE8AC8` | [Terrain](Frostbite2_0/terrain.md#find-the-streaming-tree-root) | [Terrain](Frostbite2013_2/terrain.md#find-the-streaming-tree-root) |
| `VisualTerrain` | `0x1CA38E06` | [Terrain](Frostbite2_0/terrain.md) | [Terrain](Frostbite2013_2/terrain.md) |

## Related guides

- [Asset authoring in Battlefield 3](authoring.md)
