# Mesh materials and object variations

To change a material, identify the mesh, object variation and material slot. The mesh supplies base parameters. The variation can replace the shader or override values. The level’s `MeshVariationDatabase` pairs the two and supplies texture bindings. Edit the record that supplies the value you want to change.

A named editor material is a preset. Export writes a `MeshMaterial` instance for each assigned mesh and updates the database entries that draw it. A shipped `ShaderGraph` contains a name and settings. To find editable parameters, inspect the compiled records in the [shader database](shader-database.md). See [shader and material editing](shaders-and-materials.md) for graph compilation.

Use the [current writer](#current-authoring-writer) for an authored asset. For installed content, [resolve the active subset](#find-the-material-that-draws-a-subset) before you [choose the scope of a save](#choose-the-scope-of-a-save). The [banner example](#build-the-banner-material) connects the partition and texture records.

The installed examples come from the base Windows `Data/Win32/Levels/MP_Subway/MP_Subway.sb` and its referenced content. Rime's `bin/bf3-ebx-json` is a separate sample. The export and preview procedures are implementation specifications.

## Current authoring writer

Rime resolves one binding per slot with `AssetBuild.Materials` in `RimeLib.Toolkit/Authoring`. `AssetPartitions.Materials` in `RimeLib.Toolkit.Frostbite2_0/Authoring` writes the partitions.

- By default, Rime creates a private surface named `<asset name>/materials/<slot identifier>` in lowercase. Even a plain color gets a private surface, so it needs no fixed reference to an installed shader.
- With a `surface/<slot>` target override, Rime checks the existing surface against the mesh declarations before using it.

`AssetIds.For` derives identifiers from asset and slot keys. The mesh instance and its database row reference the same material identifier. All authored slots on a mesh share one base database entry with variation hash zero.

The loader resolves bindings from compiled constant records. High-Level Shader Language (HLSL) variable names can differ.

| External parameter | Handle | Binding |
| --- | --- | --- |
| `Color` | `0x0a8c06d8` | The three active vector components in pixel constant buffer `b1` multiply the sampled color. |
| `Diffuse` | `0xa6c6f28b` | This optional two-dimensional texture uses the template’s texture register and sampler state. The writer copies the same reference to the mesh shader instance and the variation row. |

For a texture named with the `_d` suffix, the `TextureAsset` partition names the `DxTexture` resource. Its header identifies the chunk that contains every resolution. With `Argb8888`, this renderer decodes bytes in red, green, blue, alpha order.

The writer builds a complete mipmap chain. It averages color in linear light and alpha directly, then converts color back to standard RGB. It sets base index zero and the gamma and no-skip flags. Before bundling, it checks the bytes and chunk identifier with `TextureCodec`.

## Find the material that draws a subset

A valid mesh path can still identify several mounted variants. Resolve the instance that the renderer draws before editing anything.

1. Record the model’s `MeshAsset`, active object variation hash, subset material index and resource compartment. Resolve the matching mounted bundle variant. Retain the partition and instance globally unique identifiers (GUIDs) of every reference.
2. Look up `MeshAsset.Materials[slot]` and compute the [variation key](#compute-the-variation-key). Compare the mesh material with the `Material` reference at `entry.Materials[slot]`. If they disagree, report the difference and follow the database row. Runtime instances follow database order. Preserve the slot across all [mesh levels and subsets](meshes-and-collisions.md).
3. Read the base material, optional `MaterialVariation` and row’s `TextureParameters`. Preserve the source arrays and references separately from the effective values.
4. Match the effective shader name to the current compiled solution. Record external value handles, array lengths and defaults. For external textures, record handles, required flags and texture types. For booleans, record identifiers and the default mask.
5. Show which passes use each control, where each value comes from and which overrides a higher-priority block hides. Preserve unused source fields on save.

A streaming list alone cannot establish that the shader accepts a texture override. If a compiled constant or texture lacks an external binding, edit the shader. Keep unresolved handles numeric. Hashing a hexadecimal display label as text produces a different handle.

### Compute the variation key

For ordinary draws, `MeshModel` takes `ObjectVariation.NameHash` or zero if the placement has no variation. For grouped draws, `ClientStaticModelGroupMember` reads each instance’s `InstanceObjectVariation`.

`MeshVariationManager` combines the two hashes into an unsigned 64-bit key. A missing key returns null. The engine does not retry the lookup with a zero variation.

```text
key = (uint64(mesh.NameHash) << 32) | entry.VariationAssetNameHash
```

### Hash new names and check collisions

Keep stored hashes on existing assets. For a new asset, hash each full asset name separately. Store the results in `MeshAsset.NameHash` and `ObjectVariation.NameHash`. Copy the variation hash to the database entry. Reserve zero for a plain draw.

`BaseShaderSystem` finds a surface by the resolved shader’s full `Name`. Its partition GUID resolves the asset but contributes no bytes to this hash.

Use the same byte arithmetic as `StringUtil`’s `HashStringNoCase` and `RenderTypes`’ `getShaderParameterHandle`. Hash the bare external parameter name without the terminating zero. Rime’s `Utils.HashQuickLowerCase` agrees for ASCII names. For other names, apply this case rule to the actual encoded bytes.

```text
h = 5381
for byte in name:
    if 65 <= byte <= 90:
        byte += 32
    h = ((h * 33) XOR byte) & 0xffffffff
return h
```

Check for collisions before creating records. Case-only differences produce identical handles. Reject colliding shader names in the target set. Check material parameters within each category, treating vectors and vector arrays as one category because they share a lookup table.

## Write the partitions

**Read the descriptors before patching installed data.** Rime can write a valid layout with different offsets from the original.

Generate matching descriptors with the native serializer in `RimeLib.Serialization.Frostbite2_0`. Use the `fb` classes and `Ebx/EbxWriter.cs`.

The table describes generated Windows binary partitions (EBX). Count bytes from the start of each named record. The inherited `Asset.Name` string offset starts at 8. References, array indices, string offsets, hashes and enums take four bytes each. A boolean takes one byte. Zero the padding.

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

### Read imported offsets from descriptors

The installed parasol mesh places `MeshAsset.NameHash` at 36 and starts its flags at 24. Its `VectorShaderParameter` places the name at 0, type at 4 and value at 16. Never patch that vector at the generated offset in the table.

Both layouts work when the field names and types remain intact. `StreamingPartitionReader::mapLayout` maps field hashes to runtime offsets. The marshaller reads each source `fieldOffset` and writes the mapped `secondaryOffset`. Rime’s `EbxReader.ParseTypeInstance` also follows the source descriptor.

### Rebuild references after sorting

Rime sorts instances by type and GUID on output. Resolve by identity, regenerate indices and preserve `PrimaryInstanceGuid` even if the primary object moves.

- Encode null references as zero and local references as the instance index plus one.
- Encode external references as `0x80000000 | importIndex`. Each import identifies a partition and instance.
- Resolve array indices through descriptors containing a byte offset, element count and type descriptor index. The payload begins at `metaSize + stringTableSize + arrayOffset`.
- Resolve strings relative to the string block. Zero can identify a real array or string. Use empty lists for unused arrays.

### Choose the scope of a save

Identify other placements that share the selected records. Decide whether those placements should change before you modify the material.

#### Change the base material

Edit the inline material in the mesh partition. List every variation that inherits the value. For textures, let the author select affected database rows. The baked list cannot distinguish an inherited binding from an identical explicit binding.

#### Change an existing variation

Edit the row’s `MeshMaterialVariation` in its owning partition. To protect other rows sharing that instance, create a local copy and redirect only the selected row.

Remove a category’s override entry to restore the inherited value. For a texture, restore the selected source binding in the database row.

#### Change one placement

1. Create a primary `ObjectVariation` asset. Add one `MeshMaterialVariation` per changed slot to its partition. Leave the variation’s shader reference null to inherit.
2. Create a full ordinary database entry. Reference every base material, leave variation references null on unchanged slots and copy every effective texture list before applying edits.
3. Set `ReferenceObjectData.ObjectVariation` or the grouped instance’s `InstanceObjectVariation` hash.
4. Include entries for every other mesh reached by this placement. An unchanged mesh can redirect to its zero entry if one exists.

#### Add a mesh

Create base material instances in the mesh partition. Set `ShaderInstance` to null, set the inline shader reference, fill all arrays and append local references to `MeshAsset.Materials`.

Add a zero entry for plain draws and generate other keys from the placements. An installed mesh used only through named variations may have no zero entry.

### Register the database

Create entries locally in the database partition and append references to the appropriate list. Preserve unrelated entries, redirects and partition identities on replacement. For an additional database with new keys, assign new persistent GUIDs to its partition, primary asset and entries.

Make the database the primary instance. `Compartment::beginInternalPostBundleFixup` queues each new partition’s primary instance for `ResourceSystemOp_Register`. `MeshVariationManager::update` receives the operation and calls `onDatabaseLoading`. Wait for registration before creating the model.

Preserve the level’s network registries. Rime’s `RegistryContainerBuilder` adds the database to `RegistryContainer.AssetRegistry` and attributes material indexing to `Level:RegisterEntityResources`. That hook runs after `NetworkDataRegistry::add` assigns network identifiers. The resource system registers mesh materials independently, so the authoring writer can register a database without changing the network registry.

### Preserve entries outside the edit

Read ordinary and redirect entries separately with `MeshVariationRules.ReadEntries` and `ReadRedirectEntries`. Edit existing instances in place and pass only new instances to `AddEntries`, which skips instances already in the map. **`SetEntries` removes every non-primary instance and clears both lists.**

`MeshVariationDbAddEntryCommand` illustrates how to extract dependencies. It scans ordinary entries, copies the first match unless asked for all, and serializes the stripped source under another bundle key. It keeps the original partition identity. For authoring, build a distinct database or deliberately replace the original.

Read both source records for the editor and dependency scan. `GetShaderInstance` omits booleans, arrays, parameter types and the legacy branch. `GetDrawnMaterials` selects the variation without tracing inherited base values.

## Add or replace a two-dimensional texture

**Replacing a shared texture changes every consumer.** Preserve partition and instance GUIDs for a replacement. For an edit limited to one material, create a new asset and update its database binding.

The loader needs all three records.

1. The material references a `TextureAsset` partition.
2. The asset names a `DxTexture` resource of type `0x5c4954a6` with 16 zero metadata bytes.
3. The header identifies the chunk containing the image data.

A resource and chunk alone leave the external asset reference unresolved.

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

### Compute mip sizes and loading flags

A mipmap is one image in a sequence of resolutions. For the simplest new asset store the full sequence from the original resolution to one pixel in a single chunk. Use base index zero and disable streaming.

Set `SrgbGamma` (2) for color encoded in standard red, green and blue space when the shader expects gamma correction. Leave it clear for linear data and normal maps. Preserve existing `Streaming` (1), `CpuResource` (4), `OnDemandLoaded` (8), `Mutable` (16) and `NoSkipmip` (32) settings only when retaining the corresponding loading behavior.

Use the `RenderEnums` schema. Choose `DXT1` (0) for opaque block-compressed color, `DXT5` (2) when a separate alpha channel is needed. Normal textures may use `NormalDXN` (17), `NormalDXT1` (18), `NormalDXT5` (19) or `NormalDXT5RGA` (20). Match the program's channel decoding. A format number alone cannot convert the pixel channels.

Generate color mipmaps in linear space before re-encoding. Average and renormalize normal vectors before packing them. Accept a precomputed DirectDraw Surface (DDS) file with matching encoding as a simple input.

For level `i` compute `w = max(1,width >> i)` and `h = max(1,height >> i)`. For these compressed formats use `ceil(w/4) * ceil(h/4) * blockBytes`, with 8 bytes for DXT1 and NormalDXT1 and 16 for the other listed formats. Concatenate the image data in level order without the DDS header.

An 8 by 8 DXT1 image has level sizes `32, 8, 8, 8` and a 56-byte chunk. Keep the chain within 15 entries. For a new chunk persist its GUID and use Rime's compression flag convention consistently in both references.

### Encode and verify the chunk

Use `RimeLib.Texture.Frostbite2_0/TextureCodec.cs` and `RimeLib.Texture/Images/TextureImage.cs` for the native output. Set `Kind`, `Format`, `Options`, dimensions, `SliceCount`, `MipCount`, `MipBaseIndex`, `ChunkId`, `Group` and tightly packed `Data`. Verify the input length against `DataSize()`. `TextureHeaderCodec.Encode` computes sizes for each resolution, realigns rows and emits the header and chunk. Submit those with the texture partition.

Give the chunk metadata `h32` the same 32 bits as `resourceNameHash`. In `TextureManager_getForceLoadedMips`, push-based loading with chunks present returns no forced levels if the hash has no metadata match. A single match takes `meta.firstMip` if present and otherwise uses the header base. For a full new chain use zero. Preserve existing partial chunk ranges only when retaining the underlying stream.

### Check alternate import paths

Check these differences before using the alternate importer.

#### Create a complete asset

`BundleBuildingContext.AddDDSTexture` adds the resource and chunk. Write the texture partition separately. `TextureGenerator` selects a two-dimensional type but takes depth from the file. Supply depth 1. Each run produces a fresh chunk GUID. Retain it with the authoring record or supply a persistent identifier to the codec.

#### Match the resource name

Pass a lowercase resource path to `TextureGenerator` and `ChunkMemoryReader.GetAssetNameHash`. Both use case-sensitive `HashQuick`. The codec uses `HashQuickLowerCase`. Preserve the original asset name’s case on replacement.

#### Recompute each mip size

`DDSUtils.CalculateDXTSizeFromHeader` divides the previous byte count by four down to one block. For a 16 by 4 DXT1 image it returns 8 bytes at level one. The 8 by 2 image needs 16 bytes. Its uncompressed path assumes four components. Use the per-level format calculation above.

#### Preserve the original group

The command comments question `Default`, but the installed `objects/metaldoor_01/metaldoor_01_ao_d` header uses it. `TextureStreamingManager` selects persistent and on-demand pools from flags. The sample gives no reason to rename the group.

## Trace installed examples

### Compare the parasol variations

The base game’s `levels/mp_subway/mp_subway/meshvariationdb_win32` contains 1023 ordinary entries and one redirect. Append the suffixes below to `props/streetprops/parasol_01/parasol_01a`.

The `_mesh` asset has hash `0xfc60c226` and two materials. The `_v4` variation has hash `0x61ca02b7`. Look up `0xfc60c22661ca02b7` at byte 163292 in the decompressed database partition. The inline rows start at 213980.

The first row selects `_v4_shader` (hash `0x44fa47e1`) and overrides both type 6 colors. Preserve the fourth components. Forcing opacity would lose data.

| Parameter | Handle | First inline material | Variation |
| --- | --- | --- | --- |
| `Color` | `0x0a8c06d8` | `Color = (0.592,0.496,0.282,0.282)` | `(1,1,1,1)` |
| `Color2` | `0x5c0ce1ea` | `Color2 = (0.106,0.251,0.284,0.284)` | `(0.782,0.288,0.047,0.047)` |

The second row retains its original material. Both texture lists are empty.

Resolve the active mesh and variation before keeping an entry GUID. The installed binding uses `a12bc397-3ca1-2817-d3f4-2bfe3e019bb2`. Rime’s sample at the same path uses `e519734d-6254-2f85-e569-95c624c15ada`. In that sample the installed GUID names another mesh. This difference alone cannot establish a parser defect.

### Inspect a partially loaded texture

The zero entry for `objects/metaldoor_01/metaldoor_01_frame_mesh` binds two textures in the same directory. Both resources measure 512 by 1024 with 11 levels, base 2 and a 349544-byte chain.

| Parameter | Handle | Texture | Format | Flags |
| --- | --- | --- | --- | --- |
| `Diffuse` | `0xa6c6f28b` | `metaldoor_01_d` | 0 | 3 |
| `Normal` | `0x623e3436` | `metaldoor_01_n` | 18 | 1 |

The diffuse chunk has `h32 = 989031032`, `firstMip = 2` and logical offset 327680. These offsets describe a partial stream. Recompute them for a new full image.

## Build the banner material

Use the opaque mesh in [mesh authoring](meshes-and-collisions.md) and the `models/banner/ink` program in [shader authoring](shaders-and-materials.md). The following names stand for references to the generated partition and instance identities. Emit the GUID pairs through Rime.

### Install the compiled surface

Create a `ShaderGraph` named `models/banner/ink`. Its surface hash is `0x80cd2ca1`. Install the matching compiled surface and solutions for the banner declaration and passes.

They need external vector `Tint`, handle `0x7c73c1c2`, and a two-dimensional external texture `Pattern`, handle `0x959dcc2d`. The shader samples the first texture coordinates.

### Bind the pattern texture

Create `TextureAsset` named `models/banner/pattern_d` and its resource and chunk as above. Header hash and chunk `h32` are `0x2869ab1e`.

This hash identifies the texture resource. The parameter handle still comes from `Pattern`.

### Set the base tint

In `models/banner/banner_Mesh` create slot zero with the inline graph reference and one `VectorShaderParameter` named `Tint`, type `ShaderParameterType_Vec3`, value `(1,1,1,0)` for a three-component graph input with a zero padding lane.

Leave the other inline arrays empty. Reference that instance from the mesh's `Materials` array.

### Write the ordinary entry

Add a database entry for key `0x812623b500000000`. Its only row references the mesh material and has a null variation.

Set its `TextureParameters` to one record with `ParameterName = Pattern` and `Value` referencing the new texture asset. This yields a 52-byte block with one vector and one texture.

### Assign blue to one placement

For a blue version create `models/banner/blue` with `NameHash = 0x9a79a0d3`. Add a `MeshMaterialVariation` to it with a null shader reference and `Tint = (0.1,0.3,1,0)`.

Create key `0x812623b59a79a0d3` using the same mesh and material, the new variation instance and the same complete texture row. Assign the object variation to one placement. The plain placement remains white before texture multiplication.

After packing, remount the staged bundle and resolve both placements through their actual registry and database references. Compare the effective vectors, texture names, selected shader hash, declaration, booleans and pass bindings with the preview. Check the texture chunk identifier, hash and sizes independently.

In game, switch placements and reload the bundle to check persistence and release.

The installed examples and arithmetic were checked here. The proposed writes and game preview remain to be verified during implementation.
