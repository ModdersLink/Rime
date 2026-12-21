# Frostbite 2013.2 formats (Battlefield 4, Windows)

[All formats](../README.md) · [Resource types by hexadecimal value](#resource-types)

## Files and records

- [Package manifests (`package.mft`)](content.md#locate-a-superbundle)
- [Content layout (`layout.toc`)](content.md#locate-a-superbundle)
- [Superbundle tables of contents (`.toc`) and data files (`.sb`)](content.md#locate-a-superbundle)
- [Content catalogs (`cas.cat`) and archives (`.cas`)](content.md#resolve-a-catalog-hash)
- [Embedded bundle manifests](bundles.md#decode-the-embedded-manifest)
- [Content-addressable storage bundles](bundles.md#read-the-cas-alternative)
- [Chunk records and resource metadata](bundles.md#trace-a-resource-identifier)
- [Bundle deltas and patch instructions](content.md#reconstruct-an-embedded-delta)
- [Typed manifest fields (`DbObject`)](../shared/records.md#read-a-field)
- [Compressed blocks](../shared/records.md#frostbite-20132-packed-blocks)
- [EBX partitions](ebx.md)
- [EBX field descriptors and type codes](../shared/ebx-fields.md)
- [Levels, sub-worlds and game modes](levels.md)
- [Network registries](levels.md#find-the-owning-network-registry)
- [Materials and mesh variation databases](materials.md)
- [Sound waves, variations, segments and subtitles](audio.md)
- [Heightfields and terrain tiles](terrain.md#decode-a-heightfield)
- [Animation banks and clips](animation.md)
- [Animation state chunks](animation.md#animation-state-chunks)
- [Bone collision and ragdoll constraints](ragdolls.md)
- [Scaleform movies](../shared/movies.md)
- [Movie texture assets](../shared/movie-textures.md)

## Resource types

| Type value | Native name | Format guide |
| --- | --- | --- |
| `0x15E1F32E` | `TerrainDecals` | [Terrain](terrain.md) |
| `0x1CA38E06` | `VisualTerrain` | [Terrain](terrain.md) |
| `0x22FE8AC8` | `TerrainStreamingTree` | [Terrain](terrain.md#find-the-streaming-tree-root) |
| `0x2D47A5FF` | `SwfMovie` | [Movies](../shared/movies.md) |
| `0x319D8CD0` | `RagdollResource` | [Ragdolls](ragdolls.md#select-the-havok-image) |
| `0x31E779A2` | `MovieTexture` | Undocumented |
| `0x36F3F2C0` | `IShaderDatabase` | [Shaders](shaders.md) |
| `0x4864737B` | `HavokDestructionPhysicsData` | [Destruction](destruction.md) |
| `0x49B156D4` | `MeshSet` | [Meshes](meshes.md) |
| `0x51A3C853` | `AssetBank` | [Animation](animation.md) |
| `0x59CEEB57` | `EnlightenShaderDatabase` | [Lighting](lighting.md) |
| `0x5C4954A6` | `DxTexture` | [Textures](textures.md) |
| `0x70C5CB3E` | `EnlightenDatabase` | [Lighting](lighting.md) |
| `0x91043F65` | `HavokPhysicsData` | [Physics](physics.md) |
| `0x957C32B1` | `AtlasTexture` | [Textures](textures.md#read-an-atlas) |
| `0xA23E75DB` | `TerrainLayerCombinations` | [Terrain](terrain.md) |
| `0xAFECB022` | `CompiledLuaResource` | [Lua](lua.md) |
| `0xBCC7FB86` | `Dx11Texture` | Undocumented |
| `0xC6CD3286` | `EnlightenStaticDatabase` | [Lighting](lighting.md) |
| `0xD070EED1` | `AnimTrackData` | [Animation](animation.md#separate-animation-tracks) |
| `0xE36F0D59` | `HavokClothPhysicsData` | [Physics](physics.md#destruction-ragdolls-and-cloth) |
| `0xF04F0C81` | `Dx11ShaderProgramDatabase` | Undocumented |
