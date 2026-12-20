# Mesh materials and object variations

Open a material by mesh, object variation and material slot. The mesh contains the base parameters. The object variation can replace the shader and override values. A level's `MeshVariationDatabase` pairs them and supplies the texture bindings. Save edits to the records that supply the result. A new named material in the editor is an authoring preset. Exporting it writes a `MeshMaterial` instance for each assigned mesh and updates the database entries that draw it.

This chapter specifies the partition side of [the shader and material editor](shaders-and-materials.md). See runtime lookup and preview for the live renderer and [shader database](shader-database.md) for compiled records. A `ShaderGraph` partition gives the shader a name and settings. The shipped partition does not contain its original node graph or executable programs. Use the compiled records to decide what an existing material can edit.

The installed examples come from the base Windows `Data/Win32/Levels/MP_Subway/MP_Subway.sb` and its referenced content. Rime's `bin/bf3-ebx-json` is a separate sample. The export and preview procedures are implementation specifications.

## Current authoring writer

`AssetBuild.Materials` in Rime's `RimeLib.Toolkit/Authoring` resolves one binding per slot. `AssetPartitions.Materials` in `RimeLib.Toolkit.Frostbite2_0/Authoring` writes the partitions. Every slot without a `surface/<slot>` target override gets a private surface under `<asset name>/materials/<slot identifier>`, converted to lowercase. This includes plain colors, so a build has no fixed reference to an installed shader. A slot with an override uses that existing surface after Rime checks it against the mesh declarations. `AssetIds.For` derives identifiers from the asset and slot keys. The mesh instance and its database row reference the same material identifier. All authored slots on a mesh use a single base variation database entry. Its variation hash is zero.

The new surface uses an external vector named `Color` (handle `0x0a8c06d8`) at pixel constant buffer `b1`. Its three active components multiply the sampled color. The optional two-dimensional texture named `Diffuse` (handle `0xa6c6f28b`) uses the template's texture register for that parameter and the template's sampler state. The loader maps these through the compiled constant records. HLSL variable names can differ. The writer puts the same texture reference in the mesh shader instance and the variation row.

The texture name ends in `_d`. The texture partition, resource and chunk have distinct roles. The `TextureAsset` names the `DxTexture` resource. Its header names the chunk containing all resolutions. The configured format is `Argb8888`. Decoded bytes in memory run red, green, blue, alpha on this renderer. The writer generates a complete mipmap chain, averaging color in linear light and alpha directly. It then encodes each color back to standard RGB. It sets base index zero and the gamma and no-skip flags. It uses `TextureCodec` to read back the bytes and chunk identifier before bundling.

## Find the material that draws a subset

1. Capture the selected model's `MeshAsset`, active object variation hash, subset material index and resource compartment. Resolve the matching mounted bundle variant. Keep the partition and instance globally unique identifiers (GUIDs) for every reference. Do not select the first variant with the same path.
2. Resolve `MeshAsset.Materials[slot]` and the database entry with the key below. Read `entry.Materials[slot]`. Follow its `Material` reference even if it differs from the mesh's list. Report the difference. Database order supplies the runtime instances. Keep the slot number stable across all [mesh levels and subsets](meshes-and-collisions.md).
3. Read the base material, optional `MaterialVariation` and the database row's own `TextureParameters`. Resolve the effective shader and parameters as specified below. Retain the source arrays and references separately from the result.
4. Match the resolved shader name to the current compiled solution. Collect external value handles, array lengths and defaults, external texture handles, required flags and texture types, and boolean identifiers and default mask. Show which passes use each control. A compiled constant or texture with no external binding needs a shader edit. A texture streaming list alone does not establish a writable binding.
5. For each value display the effective value and its source. Mark overrides hidden by a higher-priority parameter block. Keep unused source fields in the saved partition. Identify an unresolved compiled handle numerically until a matching name is known. A hexadecimal label hashed as text produces a different handle.

`MeshModel` uses `ObjectVariation.NameHash` or zero when no variation is selected. `ClientStaticModelGroupMember` reads `InstanceObjectVariation` by instance. `MeshVariationManager` builds the following unsigned 64-bit key and returns null for an absent key. There is no automatic lookup of the zero variation on a miss.

```text
key = (uint64(mesh.NameHash) << 32) | entry.VariationAssetNameHash
```

For new assets compute `MeshAsset.NameHash` from the full mesh asset name and `ObjectVariation.NameHash` from its own full name. Copy the latter to the database entry. Use zero only for an unvaried draw. Use the stored values for existing assets. `BaseShaderSystem` uses the resolved shader's full `Name` to find the surface shader. Its partition GUID is for asset resolution. It does not participate in this hash.

`StringUtil`, `HashStringNoCase` and `RenderTypes`, `getShaderParameterHandle` use the same arithmetic on bytes. Parameter names are the bare external names. Omit the terminating zero. Rime `Utils.HashQuickLowerCase` agrees for names in the ASCII character set. For other names use the actual encoded bytes and this case rule.

```text
h = 5381
for byte in name:
    if 65 <= byte <= 90:
        byte += 32
    h = ((h * 33) XOR byte) & 0xffffffff
return h
```

Check collisions on creation. Two names that differ only by letter case have the same handle. Reject distinct shader names with the same hash in the target set. Check material names within each parameter category. A vector and a vector array also share the same final lookup table.

## Write the partitions

Use `RimeLib.Serialization.Frostbite2_0`, its `fb` classes and `Ebx/EbxWriter.cs`. The table gives Rime's generated output layout for the Windows binary partitions (EBX). Sizes and offsets are bytes from the start of the named record. The inherited `Asset.Name` is a string offset at 8. References, array indices, string offsets, hashes and enums each occupy four bytes. Booleans occupy one. Write zero padding. Use the native serializer to generate descriptors.

| Record | Size | Fields and offsets |
|---|---:|---|
| `ShaderGraph` | 20 | `MaxSubMaterialCount` 12, `GammaCorrectionEnable` 16. Set explicitly to 8 and true for the default profile |
| `TextureAsset` | 12 | Inherited asset name |
| `ObjectVariation` | 16 | `NameHash` 12 |
| `MeshAsset` | 40 | `NameHash` 24, `Materials` reference array 32. Preserve the remaining mesh fields |
| `MeshMaterial` | 32 | `ShaderInstance` reference 8, inline `Shader` 12 |
| `MeshMaterialVariation` | 28 | Inline `Shader` 8 |
| `SurfaceShaderInstanceData` | 12 | `Shader` reference 8 |
| `SurfaceShaderInstanceDataStruct` | 20 | `Shader` reference 0, `BoolParameters` 4, `VectorParameters` 8, `VectorArrayParameters` 12, `TextureParameters` 16 |
| `BoolShaderParameter` | 8 | `ParameterName` 0, `Value` 4 |
| `VectorShaderParameter` | 32 | `Value` 0, `ParameterType` 16, `ParameterName` 20. Alignment 16 |
| `VectorArrayShaderParameter` | 12 | `ParameterName` 0, `ParameterType` 4, `Values` array 8. Each value is four floats |
| `TextureShaderParameter` | 8 | `ParameterName` 0, `Value` asset reference 4 |
| `MeshVariationDatabase` | 20 | `Entries` reference array 12, `RedirectEntries` reference array 16 |
| `MeshVariationDatabaseEntry` | 20 | `Mesh` reference 8, `VariationAssetNameHash` 12, `Materials` array of inline rows 16 |
| `MeshVariationDatabaseMaterial` | 12 | `Material` reference 0, `MaterialVariation` reference 4, `TextureParameters` array 8 |

**Read the descriptors on import.** In the installed parasol mesh, `MeshAsset.NameHash` is at 36 and the flags start at 24. `VectorShaderParameter` stores name at 0, type at 4 and value at 16. Rime writes the layouts above. This difference is valid when the writer supplies matching descriptors. `StreamingPartitionReader::mapLayout` maps field hashes to runtime offsets. The marshaller reads each source `fieldOffset` and writes the mapped `secondaryOffset`. Keep the field names and types intact. Never patch an installed vector at the generated offset. Rime's `EbxReader.ParseTypeInstance` also seeks by the source descriptor.

In a saved partition null references are zero, local references are one plus the instance index and external references are `0x80000000 | importIndex`. An import identifies both partition and instance. Rime sorts instances by type and GUID on output. Resolve references by identity and regenerate indices. Array indices address descriptors with byte offset, element count and type descriptor index. The array payload starts at `metaSize + stringTableSize + arrayOffset`. Strings use offsets within the string block. An index of zero can denote an actual array or string. Use empty lists for unused arrays. Preserve `PrimaryInstanceGuid` explicitly even when the primary object is not serialized first.

### Choose the scope of a save

- **Base material.** Change the inline material in the mesh partition. List each variation inheriting the value. For texture changes find the affected database rows explicitly. The baked database list does not record whether an identical binding was originally inherited. Offer a choice of affected rows.
- **Existing variation.** Edit the row's `MeshMaterialVariation` in its owning partition. If another row references the same instance and should stay unchanged, create a new local variation instance in that partition and repoint only the selected row. Remove an override by removing that category's entry so the base can supply it. For a texture restore the selected source binding in the database row.
- **New look on one placement.** Create an `ObjectVariation` as the primary asset and one `MeshMaterialVariation` for each changed slot in its partition. Leave the variation's shader reference null to inherit. Create a full ordinary database entry, referencing every base material, using null variation references on unchanged slots. Copy all effective texture lists and apply the edits. Set `ReferenceObjectData.ObjectVariation` or the corresponding grouped instance's `InstanceObjectVariation` hash. Include entries for every other mesh reached by this placement. An unchanged mesh can use a redirect if its zero entry exists.
- **New mesh.** Create its base material instances in the mesh partition, set `ShaderInstance` null, set the inline shader reference, fill all arrays and append local references to `MeshAsset.Materials`. Add a zero entry for plain draws. Create any other required keys from the placements. A mesh used exclusively through named variations may have no zero entry in installed data.

Create new database entries as local instances of the database partition and append their references to the appropriate list. Preserve unrelated entries, redirects and partition identities on replacement. For an additional database containing new keys give its partition, primary asset and entries new persistent GUIDs. Use the database as the primary instance of its partition. In the engine, `Compartment::beginInternalPostBundleFixup` queues each newly loaded partition's primary instance for `ResourceSystemOp_Register`. `MeshVariationManager::update` receives this operation and calls `onDatabaseLoading`. Wait for this registration before creating the model.

Rime's `RegistryContainerBuilder` also adds the database to `RegistryContainer.AssetRegistry`. Its comment attributes material indexing to `Level:RegisterEntityResources`. In the engine that hook fires after `NetworkDataRegistry::add` assigns network identifiers. Mesh material registration follows the resource system path above. Preserve existing network registries when editing a level. The authoring writer does not need to modify one to register a new mesh variation database.

Rime `MeshVariationRules.ReadEntries` and `ReadRedirectEntries` enumerate the two lists separately. `AddEntries` skips instances already present in the map. Edit existing instances in place and pass only new instances for insertion. `SetEntries` removes all non-primary instances and clears both lists. `MeshVariationDbAddEntryCommand` copies the first match unless asked for all, scans ordinary entries only and serializes the stripped source under another bundle key. It does not assign a fresh partition identity. Use it as a reference for extracting dependencies. For authoring, build a distinct database or replace the original deliberately. `GetShaderInstance` omits boolean and array values, parameter types and the legacy branch. `GetDrawnMaterials` selects the variation instead of tracing inherited base values. Read both actual records for the editor and dependency scan.

## Add or replace a two-dimensional texture

A material references a `TextureAsset` partition. The texture loader needs a same-name `DxTexture` resource of type `0x5c4954a6` with 16 zero metadata bytes, plus a chunk whose identifier matches its header. A resource and chunk alone cannot satisfy an external asset reference. For a replacement preserve the original partition and instance GUIDs. To change only the selected material, create a new asset and update its database binding. Overwriting a shared texture changes every consumer.

`Texture` defines `TextureHeader`. `DxTextureLoader` loads 128 bytes and derives the initial width, height and level count from the base index. Use this little-endian layout for Windows.

| Offset | Type | Contents |
|---|---|---|
| 0, 4 | Unsigned 32-bit | Version 10, `TextureType_2d` 0 |
| 8, 12 | Unsigned 32-bit | Format and flags |
| 16, 18, 20, 22, 24 | Unsigned 16-bit | Width, height, depth 1, slice count 1, unused zero |
| 26, 27 | Bytes | Mipmap count and base index |
| 28 | GUID | Streaming chunk identifier, same bytes as the chunk reference |
| 44 | 15 unsigned 32-bit words | Mipmap sizes from largest to smallest. Zero unused entries |
| 104, 108 | Unsigned 32-bit | Sum of level sizes, lowercase hash of full texture resource name |
| 112 | 16 bytes | Texture group, zero-padded |

A mipmap is one image in a sequence of resolutions. For the simplest new asset store the full sequence from the original resolution to one pixel in a single chunk. Use base index zero and disable streaming. Set `SrgbGamma` (2) for color encoded in standard red, green and blue space when the shader expects gamma correction. Leave it clear for linear data and normal maps. Preserve existing `Streaming` (1), `CpuResource` (4), `OnDemandLoaded` (8), `Mutable` (16) and `NoSkipmip` (32) settings only when retaining the corresponding loading behavior.

Use the `RenderEnums` schema. Choose `DXT1` (0) for opaque block-compressed color, `DXT5` (2) when a separate alpha channel is needed. Normal textures may use `NormalDXN` (17), `NormalDXT1` (18), `NormalDXT5` (19) or `NormalDXT5RGA` (20). Match the program's channel decoding. A format number alone cannot convert the pixel channels. Generate color mipmaps in linear space before re-encoding. Average and renormalize normal vectors before packing them. Accept a precomputed DirectDraw Surface (DDS) file with matching encoding as a simple input.

For level `i` compute `w = max(1,width >> i)` and `h = max(1,height >> i)`. For these compressed formats use `ceil(w/4) * ceil(h/4) * blockBytes`, with 8 bytes for DXT1 and NormalDXT1 and 16 for the other listed formats. Concatenate the image data in level order without the DDS header. An 8 by 8 DXT1 image has level sizes `32, 8, 8, 8` and a 56-byte chunk. Keep the chain within 15 entries. For a new chunk persist its GUID and use Rime's compression flag convention consistently in both references.

Use `RimeLib.Texture.Frostbite2_0/TextureCodec.cs` and `RimeLib.Texture/Images/TextureImage.cs` for the native output. Set `Kind`, `Format`, `Options`, dimensions, `SliceCount`, `MipCount`, `MipBaseIndex`, `ChunkId`, `Group` and tightly packed `Data`. Verify the input length against `DataSize()`. `TextureHeaderCodec.Encode` computes sizes for each resolution, realigns rows and emits the header and chunk. Submit those with the texture partition. Give the chunk metadata `h32` the same 32 bits as `resourceNameHash`. In `TextureManager_getForceLoadedMips`, push-based loading with chunks present returns no forced levels if the hash has no metadata match. A single match takes `meta.firstMip` if present and otherwise uses the header base. For a full new chain use zero. Preserve existing partial chunk ranges only when retaining the underlying stream.

There are several differences in the alternate Rime import path.

- `BundleBuildingContext.AddDDSTexture` adds a resource and chunk. Write the texture partition separately. `TextureGenerator` selects a two-dimensional type, takes depth from the file and generates a new chunk GUID each time. Supply depth 1 and retain the generated identifier with the authoring record or use the codec with a persisted identifier.
- `TextureGenerator` and `ChunkMemoryReader.GetAssetNameHash` use case-sensitive `HashQuick`. Supply a lowercase resource path to both. The codec uses `HashQuickLowerCase`. Preserve the case of the original asset name when replacing it.
- `DDSUtils.CalculateDXTSizeFromHeader` divides the previous byte count by four down to a single block. At level one of a 16 by 4 DXT1 image it returns 8 bytes. The 8 by 2 image needs 16. Its uncompressed path also assumes four components. Use the per-level format calculation above.
- The command comments treat the group `Default` as unusable. The installed `objects/metaldoor_01/metaldoor_01_ao_d` header uses `Default`. `TextureStreamingManager` selects persistent and on-demand pools from flags. Preserve the original group where available. Nothing observed establishes a general requirement to change that name.

## Trace installed examples

In `levels/mp_subway/mp_subway/meshvariationdb_win32` the base game has 1023 ordinary entries and one redirect. The parasol example uses the path stem `props/streetprops/parasol_01/parasol_01a`.

1. `_mesh` has hash `0xfc60c226` and two materials. The first inline material has `Color = (0.592,0.496,0.282,0.282)` and `Color2 = (0.106,0.251,0.284,0.284)`, both type 6. The fourth components show why treating every color as opaque and forcing the last component to one loses data.
2. `_v4` has hash `0x61ca02b7`. The entry at byte 163292 of the decompressed database partition has key `0xfc60c22661ca02b7`. Its inline rows begin at 213980. The first row references a variation with shader `_v4_shader`, hash `0x44fa47e1`. It replaces both colors with `(1,1,1,1)` and `(0.782,0.288,0.047,0.047)`. The handles are `0x0a8c06d8` and `0x5c0ce1ea`. The second row keeps its original material. Both texture lists are empty.
3. The installed entry GUID is `a12bc397-3ca1-2817-d3f4-2bfe3e019bb2`. Rime's sample at the same database path assigns this parasol binding to `e519734d-6254-2f85-e569-95c624c15ada`. The former identifier names a different mesh in that sample. This is a data difference. It does not establish a parser defect. Resolve the active mesh and variation before retaining the active entry's identity.

For a textured case, `objects/metaldoor_01/metaldoor_01_frame_mesh` uses a zero entry. Its row binds `Diffuse`, handle `0xa6c6f28b`, to `metaldoor_01_d` and `Normal`, handle `0x623e3436`, to `metaldoor_01_n` in the same directory. The resources are 512 by 1024 with 11 levels, base 2 and chain size 349544 bytes. Diffuse uses format 0 and flags 3. Normal uses format 18 and flags 1. The diffuse chunk metadata has `h32 = 989031032` and `firstMip = 2`. Its logical offset is 327680. This is an existing partially loaded stream. Do not copy its offsets to a new full image.

## Build the banner material

Use the opaque mesh in [mesh authoring](meshes-and-collisions.md) and the `models/banner/ink` program in [shader authoring](shaders-and-materials.md). The following names stand for references to the generated partition and instance identities. Emit the GUID pairs through Rime.

1. Create a `ShaderGraph` named `models/banner/ink`. Its surface hash is `0x80cd2ca1`. Install the matching compiled surface and solutions for the banner declaration and passes. They need external vector `Tint`, handle `0x7c73c1c2`, and a two-dimensional external texture `Pattern`, handle `0x959dcc2d`. The shader samples the first texture coordinates.
2. Create `TextureAsset` named `models/banner/pattern_d` and its resource and chunk as above. Header hash and chunk `h32` are `0x2869ab1e`. This hash identifies the texture resource. The parameter handle still comes from `Pattern`.
3. In `models/banner/banner_Mesh` create slot zero with the inline graph reference and one `VectorShaderParameter` named `Tint`, type `ShaderParameterType_Vec3`, value `(1,1,1,0)` for a three-component graph input with a zero padding lane. Leave the other inline arrays empty. Reference that instance from the mesh's `Materials` array.
4. Add a database entry for key `0x812623b500000000`. Its only row references the mesh material and has a null variation. Set its `TextureParameters` to one record with `ParameterName = Pattern` and `Value` referencing the new texture asset. This yields a 52-byte block with one vector and one texture.
5. For a blue version create `models/banner/blue` with `NameHash = 0x9a79a0d3`. Add a `MeshMaterialVariation` to it with a null shader reference and `Tint = (0.1,0.3,1,0)`. Create key `0x812623b59a79a0d3` using the same mesh and material, the new variation instance and the same complete texture row. Assign the object variation to one placement. The plain placement remains white before texture multiplication.

After packing, remount the staged bundle and resolve both placements through their actual registry and database references. Compare the effective vectors, texture names, selected shader hash, declaration, booleans and pass bindings with the preview. Check the texture chunk identifier, hash and sizes independently. In game, switch placements and reload the bundle to check persistence and release. The installed examples and arithmetic were checked here. The proposed writes and game preview remain to be verified during implementation.
