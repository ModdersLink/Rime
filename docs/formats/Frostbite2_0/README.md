# Frostbite 2.0 formats (Battlefield 3, Windows)

[All formats](../README.md) · [Resource types by hexadecimal value](#resource-types)

## Files and records

- [Package manifests (`package.mft`)](content.md#select-the-package-and-revision)
- [Content layout (`layout.toc`)](content.md#select-the-package-and-revision)
- [Superbundle tables of contents (`.toc`) and data files (`.sb`)](content.md#select-a-range-in-the-superbundle)
- [Content catalogs (`cas.cat`) and archives (`.cas`)](content.md#resolve-a-catalog-hash)
- [Embedded bundle manifests](bundles.md#decode-the-embedded-manifest)
- [Content-addressable storage bundles](bundles.md#read-a-cas-bundle)
- [Chunk records and resource metadata](bundles.md#connect-records-to-payloads)
- [Bundle deltas and patch instructions](content.md#reconstruct-an-embedded-delta)
- [Typed manifest fields (`DbObject`)](../shared/records.md#read-a-field)
- [Compressed blocks](../shared/records.md#frostbite-20-zlib-segments)
- [EBX partitions](ebx.md)
- [EBX field descriptors and type codes](../shared/ebx-fields.md)
- [Levels, sub-worlds and game modes](levels.md)
- [Network registries](levels.md#read-the-network-registries)
- [Materials and mesh variation databases](materials.md)
- [Sound waves, variations, segments and subtitles](audio.md)
- [Heightfields and terrain tiles](terrain.md#decode-a-heightfield)
- [Animation banks and clips](animation.md)
- [Bone collision and ragdoll constraints](ragdolls.md)
- [Scaleform movies](../shared/movies.md)
- [Movie texture assets](../shared/movie-textures.md)

## Resource types

| Type value | Native name | Format guide |
| --- | --- | --- |
| `0x10F0E5A1` | `DxShaderProgramDatabase` | [Shaders](shaders.md#built-in-programs) |
| `0x15E1F32E` | `TerrainDecals` | [Terrain](terrain.md) |
| `0x1CA38E06` | `VisualTerrain` | [Terrain](terrain.md) |
| `0x22FE8AC8` | `TerrainStreamingTree` | [Terrain](terrain.md#find-the-streaming-tree-root) |
| `0x2D47A5FF` | `SwfMovie` | [Movies](../shared/movies.md) |
| `0x30B4A553` | `OccluderMesh` | [Meshes](meshes.md#occlusion-geometry) |
| `0x319D8CD0` | `RagdollResource` | [Ragdolls](ragdolls.md#select-the-standalone-packfile) |
| `0x3568E2B7` | `RawFileData` | Undocumented |
| `0x36F3F2C0` | `IShaderDatabase` | [Shaders](shaders.md) |
| `0x41D57E10` | `RenderTexture` | Undocumented |
| `0x4864737B` | `HavokDestructionPhysicsData` | [Destruction](destruction.md) |
| `0x49B156D4` | `MeshSet` | [Meshes](meshes.md) |
| `0x51A3C853` | `AssetBank` | [Animation](animation.md) |
| `0x59CEEB57` | `EnlightenShaderDatabase` | [Lighting](lighting.md) |
| `0x5BDFDEFE` | `EnlightenSystem` | [Lighting](lighting.md) |
| `0x5C4954A6` | `DxTexture` | [Textures](textures.md) |
| `0x6BB6D7D2` | `Terrain` | [Terrain](terrain.md) |
| `0x70C5CB3E` | `EnlightenDatabase` | [Lighting](lighting.md) |
| `0x7AEFC446` | `StaticEnlightenDatabase` | [Lighting](lighting.md) |
| `0x91043F65` | `HavokPhysicsData` | [Physics](physics.md) |
| `0xC417BBD3` | `ITexture` | Undocumented |
| `0xC6DBEE07` | `AnimatedPointCloud` | Undocumented |
| `0xC78B9D9D` | `ImpulseResponse` | Undocumented |
| `0xD070EED1` | `AnimTrackData` | [Animation](animation.md#separate-animation-tracks) |
| `0xE156AF73` | `EnlightenProbeSet` | [Lighting](lighting.md) |
| `0xE565EB15` | `DxShaderDatabase` | [Shaders](shaders.md) |
