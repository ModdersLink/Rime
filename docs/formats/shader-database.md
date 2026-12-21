# Win32 surface shader database writer

Write compiled mesh surfaces to the target bundle’s `IShaderDatabase` resource (`0x36F3F2C0`). The same surface loader accepts `DxShaderDatabase` (`0xE565EB15`). Preserve the mounted resource type. The core program loader uses `DxShaderProgramDatabase` (`0x10F0E5A1`) for a different purpose.

A **permutation** contains a compiled stage and its binding data. A **solution** selects permutations and per-pass constants for an exact draw state. Pool records can serve many solutions. When editing a solution, append changed dependencies and replace only its indices. For a new shader, append solutions and attach their indices to a new surface.

Start with [shader and material editing](shaders-and-materials.md) for the compiler inputs. Use [the edit procedure](#implement-the-rime-edit) to update a parsed resource or follow the [worked addition](#worked-addition) to check one pass. The layout below describes Rime’s Frostbite 2.0 record writers.

Rime paths are relative to `RimeLib.Shader.Frostbite2_0` unless stated otherwise. The byte counts and comparisons come from the installed base Win32 `Levels/MP_Subway/MP_Subway` bundle. The authoring steps are a proposed implementation. They have not been run on a graphics device.

## Container and record order

Read and write little-endian fields. In this chapter `u8`, `u16`, `u32` and `u64` mean unsigned integers of that many bits. `f32` is a single-precision float.

A variable string ends at a zero byte and has no length prefix. Use single-byte names compatible with the engine and reject embedded zeros. A fixed string has room for its terminator and zero fill.

No implicit record alignment applies. A count is an element count unless specified as a byte size.

### Select the correct loader input

For mounted content, including preview and finished mods, submit the entire `ShaderDatabaseContainer`. A direct call to `BaseShaderSystem::loadDatabase` expects only the active inner database. Passing the outer count to that function shifts every field.

Preserve metadata on replacement. The resource loader ignores the metadata cookie. For a new resource, use sixteen zero bytes as in the sample. This layout has no separate bytecode chunk.

`DxShaderDatabaseLoader::seekBufferToPath` reads a u32 path count. Each path is a u32 render-path number, a u32 byte length and that many bytes of inner database. Length starts **after** the length field. Repeat in order.

The loader skips by length and stops at the requested path. Its local path array has seven slots. Keep one entry per supported path, preserve the original order and do not emit duplicate paths.

In the sample, 1 means `Dx10Plus` and 3 means `Dx11` in the `RenderEnums` schema. Each has independently compiled programs and indices.

### Write a separate set of pools for each path

Each inner database starts with u32 version 182 and u32 path equal to the enclosing path. The engine reads the version and compares the path. Rime's Frostbite 2.0 reader requires 182. Treat other versions as unsupported for edits.

Then write ten pools in the order below. Each begins with u32 count, even an empty pool. All indices start at zero and refer to this path only. There is no directory of offsets.

| Pool | Record | Sample path 1 count | Sample path 3 count |
|---|---|---:|---:|
| Constants | Size-prefixed block | 1333 | 1333 |
| Constant functions | Register writes | 10 | 10 |
| Texture functions | Runtime texture bindings | 9 | 9 |
| Vertex permutations | Program, bindings, input layout | 1488 | 1488 |
| Pixel permutations | Program and bindings | 2549 | 2573 |
| Geometry permutations | Program only | 0 | 0 |
| Solutions | 64 bytes | 6923 | 8211 |
| Solution states | 32 bytes in matching order | 6923 | 8211 |
| Geometry declarations | 80 bytes | 96 | 96 |
| Surface entries | Variable | 640 | 640 |

### Check boundaries against MP_Subway

The uncompressed `levels/mp_subway/mp_subway/shaderdb` resource occupies 28821062 bytes. Its path headers start at 4 and 13615425 and specify lengths of 13615413 and 15205629 respectively. The next block lists the absolute positions of the ten count fields for each path.

```text
1   20        725080    725428    725568    5525835   12843023  12843027  13286103  13507643  13515327
3   13615441  14340501  14340849  14340989  19711340  27922436  27922440  28447948  28710704  28718388
```

Both sequential reads reached the declared path boundaries. Some counts begin at odd addresses. Adding alignment after a stage payload or string would shift the next record.

## Constant blocks

`DxShaderDatabase::loadShaderConstants` reads the size, allocates a block aligned to 16, stores the size and reads the remaining bytes. `postLoad` adds the **block base** to each relative array pointer.

Build a fresh block using `Frostbite/ShaderConstant.cs`. Never save the in-memory pointers or sampler objects.

| Byte | Field |
|---:|---|
| 0 | u32 total block size including this field and final padding |
| 4 | u32 zero |
| 8, 16, 24, 32, 40 | Five u64 relative array offsets, high words zero on Win32 |
| 48, 50 | u16 constant count in vector registers, u16 first literal register |
| 52 through 56 | Five u8 array counts in offset order |
| 57 through 63 | Zero fill |

Start the cursor at 64. Record its position for each array, including empty arrays. Advance by the element count times the stride. Pack the arrays consecutively. Round only the final block size up to a multiple of 16 and zero the tail.

### Write the five arrays in order

#### Literal vectors

Write four f32 components per vector (stride 16). Assign consecutive registers starting at `valueConstantStart` in the stage’s function constant buffer.

#### Fixed textures

For each 152-byte record, write a u8 resource slot, a u8 engine `TextureType`, six zero bytes, the 128-byte texture name and sixteen zero bytes for runtime fields.

The loader registers the name with the texture manager. Keep the trailing `NameHash` in Rime’s shared record at zero for this format.

#### External values

The 60-byte record contains the following fields in order.

1. Write the 32-byte parameter name and u32 handle.
2. Write the u16 index and u16 array size.
3. Write the u8 component count, u8 required flag and u16 reserved field.
4. Write four f32 defaults.

Preserve imported indices and reserved fields. For new entries, zero the reserved field, use one to four components and a positive vector count, and allocate consecutive registers for arrays. Even a scalar needs its own four-float register. Zero its unused lanes.

#### External textures

For each 40-byte record, write the 32-byte parameter name, u32 handle, u16 texture slot, u8 engine texture type and u8 required flag. Match the name and handle to the actual surface parameter.

A missing optional texture falls back to white in the declared type. A missing required texture skips the bind. Report it before preview.

#### Samplers

Each 64-byte sampler starts with a u32 slot. Append the Direct3D 11 sampler descriptor in field order.

1. Write the filter and address modes U, V and W as u32 values.
2. Write the f32 mip bias, u32 maximum anisotropy and u32 comparison function.
3. Write four f32 border color components, then the minimum and maximum levels of detail as f32 values.
4. Append eight zero bytes.

`DxShaderConstants::createStates` replaces anisotropy and mip bias with the active settings. Preview those effective values.

### Check the offsets

Use these two blocks to check cursor arithmetic. Neither uses function registers.

| Contents | Five offsets | Five counts | Total bytes |
| --- | --- | --- | --- |
| Empty | All 64 | All zero | 64 |
| One external vector | `64, 64, 64, 124, 124` | `0, 0, 1, 0, 0` | 128 |

Zero both register fields for the empty block.

### Functions and binding ownership

`ShaderDatabase` uses different headers and entries for its function blocks.

| Block | Header | Entry in storage order |
| --- | --- | --- |
| Constant function | u16 entry count, u16 register count | Eight bytes. A u32 `ShaderConstantFunction` followed by u8 destination register, parameter, array size and vector count |
| Texture function | u32 entry count | Four u8 fields for function, value type, resource slot and parameter |

Choose enum values from `ShaderImplTypes`. Check the expected inputs in `copyFunctionConstant` or `applyTextureFunctions`. An empty block of either kind occupies four zero bytes. Both permutations still need indices pointing to actual records.

For example, the installed path 1 constant function block 1 contains `01 00 04 00 09 00 00 00 00 FF 01 04`. It requests one world matrix (function 9), destination 0, parameter 255, one array element, four registers. The same block occurs at index 2 on path 3.

For an authored function list place writes without overlap, set register count to the end of the function range and set the constant block's count to cover the last function or literal register plus one. Place literal vectors after function writes. The runtime writes functions first and copies literals next.

Do not assign arbitrary bytecode operations to these enums. New arithmetic belongs in the compiled program.

The DirectX shader dispatcher binds function and literal registers at `b0`, external values at `b1` and the engine's view buffer at `b2` for both vertex and pixel stages.

Check the stage limits from `DxVsFunctionConstantBufferSize`, `DxPsFunctionConstantBufferSize`, `DxVsExternalConstantBufferSize` and `DxPsExternalConstantBufferSize`. Count vectors including every array element. Treat the compiled register assignment as part of the serialized interface.

### Resolve permutation and pass bindings

Keep four references separate. The vertex and pixel stages each select a permutation constant block. The solution selects a pass block for each stage. Only 48 sampled path 1 solutions used matching permutation and pass indices for both stages.

#### Literal registers

`applyConstants` takes the greater constant count for each stage. If the pass contains literals, it supplies the entire literal range for the call. Otherwise the permutation supplies it.

#### External value registers

`applyExternalValueConstants` reads the vertex permutation and pixel pass blocks. A vector stored only in the pixel permutation will not reach this call.

Write records in `b1` order. The runtime starts at register zero and advances by each record’s array size. It ignores the stored index in this loop. Assign new indices to match the sequence, but keep imported metadata even if an index differs. Resolve overrides by handle. When no override matches, repeat the default for each element.

#### Texture slots

`applyStates` binds samplers, fixed textures and external textures from the vertex permutation, pixel permutation and pixel pass in that order. The last two write pixel slots. A vertex pass texture alone cannot supply the binding.

Texture functions run after these writes. Check for later writes to a slot before relying on an earlier binding.

## Write a compiled stage

Keep the original Direct3D bytecode container (`DXBC`) and internal headers from [shader compilation](shaders-and-materials.md). Use compiler reflection for the input layout. The runtime passes this buffer directly to the shader creation method. An additional database wrapper would corrupt the input.

Start every stage with a 16-byte globally unique identifier (GUID), u32 bytecode length and the exact bytecode bytes.

For a new record allocate a persistent GUID in the editor and use Rime's `GUID.Serialize`. Preserve the source GUID for a byte-identical record. The loader reads it but the solution points to the program by pool index.

No derivation from bytecode was established. The first path 1 pixel GUID bytes are `000557ac4312a5479009676ae89a4b9e`, while the bytecode checksum bytes are `e30df3c169540b6d419d1fdac4030392`.

### Append the stage-specific data

Vertex and pixel records require three u32 pool indices in this order.

1. Constants
2. Constant functions
3. Texture functions

Geometry records have neither binding indices nor a vertex layout. Only a vertex record needs the following input data.

1. Write the u32 input signature byte count and compiler signature bytes. For example, obtain the blob with `D3DGetInputSignatureBlob`.
2. Write the u32 element count. Each 24-byte element contains six u32 fields in order. Write semantic index, `DXGI_FORMAT`, input slot, aligned byte offset, input classification and instance step rate.
3. Write the u32 semantic name count and one zero-terminated name per element in the same order. Keep `TEXCOORD` separate from its numeric index.

Append a u32 instruction count from compiler statistics to **every stage**. Exclude this field from the bytecode length.

### Check the vertex layout before loading

Keep the existing layout for an unchanged input signature. For a new signature, match reflected inputs against the packed formats, offsets, classifications and step rates of both mesh and instance streams. Verify the arguments to `CreateInputLayout`. The loader creates the layout before the first draw.

The first sample path 1 vertex program has 3352 bytecode bytes, indices `66, 0, 0`, a 244-byte signature, six elements and instruction count 69. Its first element has numeric fields `0, 10, 0, 0, 0, 0` and name `TEXCOORD`.

The geometry pool is empty on both sample paths. The geometry layout above follows `loadGeometryShaderPermutations`.

## Solutions and state hashes

Write equal solution and state counts. Check each stored hash against the state at the same index before loading. A mismatch can leave two different lookup results.

1. `DxShaderDatabase::loadSolutions` reads the contiguous array of 64-byte solutions, converts indices to runtime pointers and inserts stored hashes into `m_solutionMap`.
2. It reads a separately counted state array, links each solution to its state and recomputes its hash. The existing map still contains the original hashes.

| Byte | Solution field |
|---:|---|
| 0 | u64 state hash |
| 8 | u8 flags, bit value 1 disables face culling, 2 enables texture gamma correction subject to settings |
| 9, 10, 11 | u8 surface type, u8 blend mode, u8 alpha reference |
| 12 through 23 | Twelve zero bytes for the runtime state pointer and reserved words |
| 24, 32, 40 | u64 vertex, pixel and geometry permutation indices |
| 48, 56 | u64 vertex and pixel pass constant block indices |

Reserve `0xFFFFFFFFFFFFFFFF` for an absent geometry permutation. The loader always dereferences the vertex and pixel permutations and both pass constant indices. Even a depth variant needs a pixel record. Reference a valid empty constant block when a pass has no data.

### Build the draw state

Build the state exactly as `ShaderDispatchPrepareJob::buildShaderSolutionState` does. For a replacement capture the existing 32 bytes.

For a newly supported draw use the same engine state builder to capture a representative draw with its actual mesh and pass, then substitute the intended surface and vertex fragment keys.

Start from zero when constructing from scratch. Use the engine enum values directly.

| Byte | State field |
|---:|---|
| 0, 4, 8 | u32 surface key, vertex fragment key or zero, geometry declaration hash |
| 12 through 15 | u8 render mode, geometry space, skinning method, instancing method |
| 16 through 19 | u8 object lighting, colour scale, technique, Boolean permutation mask |
| 20, 21 | u8 PlayStation 3 clip plane count, heightfield tessellation |
| 22 through 25 | u8 outdoor light enabled, shadow map method, shadow quality, transparency shadow enabled |
| 26 | u8 multisample count, normally 1 |
| 27 through 31 | Unknown byte, two padding bytes and two alignment bytes, all zero in both sample paths |

Generate a solution for every reachable state. `findShaderSolution` matches the entire hash and returns null on a miss. A forward preview covers only part of the state space.

- The builder maps deferred unlit to default mode. Several instances can trigger buffer instancing.
- Start with the surface Boolean defaults. For each bit, take the first matching parameter from the draw dynamic block, draw surface block or base dynamic block, in that order.
- Check lighting with probes, light maps and neither. Alpha-tested deferred geometry passes may require a separate multisample count.

### Check names, state and declaration hashes

Use the serialized bytes when checking checksums. The byte order of the input words differs from the stored state hash.

#### Hash a name

Use the surface asset’s name in both the state and surface entry. For parameter handles, hash the external parameter name. `BaseShaderSystem::createSurfaceShader` and `createVertexShaderFragment` call `HashStringNoCase`. `RenderTypes::getShaderParameterHandle` uses the same arithmetic.

Start at 5381. For each nonzero unsigned byte of the engine name, convert uppercase A through Z to lowercase. Update `h = ((h * 33) XOR byte) & 0xFFFFFFFF`. For example, `PatternScale` yields 3822145109, matching the first sampled external value. A case-sensitive hash gives 2152010325.

#### Compute the Fletcher checksum

For these even lengths, use the procedure in `Fletcher`.

1. Set A and B to zero.
2. Read consecutive pairs of serialized bytes as **big-endian** u16 words.
3. For each word, add it to A, then add A to B.
4. After the last word, fold each accumulator twice with `x = (x & 65535) + (x >> 16)`.
5. Return `(A << 16) | B`.

#### Combine the state halves

Checksum bytes 0 through 15 and 16 through 31 independently. Put the first result in the low word and the second in the high word of the u64 hash. Write the hash little-endian. Exclude solution indices, path, bytecode, flags and blend settings.

#### Hash a declaration

Use the [mesh declaration](meshes-and-collisions.md) presented to the draw, including any additional instance streams. The 76-byte descriptor consists of the following fields in order.

1. Sixteen four-byte element slots with usage, format, offset and stream. Default unused elements are `00 00 FF 00`.
2. Four two-byte stream slots with stride and classification.
3. One byte each for element count and stream count, then two zero bytes. Preserve imported padding exactly.

Compute one Fletcher checksum over the complete descriptor. Write the u32 result followed by the descriptor. Reuse an existing declaration if its bytes match. Reject distinct declarations with the same hash.

All 15134 sampled states matched both their stored hash and their owner’s surface key. Both paths contained every referenced declaration hash. Every descriptor checksum matched. Repeat the checks for each new database.

## Surface entries and lookup precedence

Write a u32 key and a 40-byte fixed record. Begin the record with a u32 surface type, then four u8 fields in order. These hold flags, Boolean parameter count, default mask and required mask. Append eight u32 Boolean parameter handles. Zero unused handles.

Keep handle order stable. Position i defines bit i in both masks and in state byte 19. If a handle moves, rebuild the affected masks and state hashes.

Surface flags and solution flags have different meanings. Preserve unrelated bits and copy the full flag set for equivalent passes. In `findBlockSolutions`, the pass requirements are as follows.

| Pass | Surface flag test |
| --- | --- |
| Ordinary | At least one of the low two bits |
| Deferred geometry | Bit value 2 selects this pass and excludes deferred unlit |
| Deferred emissive | 4 |
| Distortion | 8 |

Append the following variable lists in order.

1. u32 streamable fixed texture count. Each entry has a terminated resource name, u32 coordinate type, u32 vertex usage and f32 tiling factor.
2. u32 streamable external texture count. Each entry has a terminated parameter name, u32 parameter handle, u32 coordinate type, u32 vertex usage and f32 tiling factor.
3. u32 solution count followed by that many **u16** indices into the solution pool. Check the index against 65535 before narrowing. A new stage or state that no surface references cannot be selected through this list.

The texture lists describe streaming. The constant blocks supply the actual draw bindings. Keep the two in agreement when changing a texture name, external handle or mapping.

`ShaderDatabase::internalPostLoad` registers streamable fixed textures. `DxShaderDatabase::postLoad` binds names inside the constants separately.

### Check which database wins

After loading, `BaseShaderSystem::updateSurfaceShader` visits databases in reverse registration order.

1. The first matching entry supplies type, flags, Boolean definitions and streaming lists. A higher-priority bundle therefore needs complete surface metadata even for a single changed solution.
2. Every matching entry contributes solution pairs. The first pair with a given hash wins. The runtime cannot distinguish two colliding states for one surface.

For a persistent edit, replace the intended mounted variant. Check for later databases that shadow it. Compare the full states before treating a duplicate hash as an intentional replacement.

## Implement the Rime edit

Edit the parsed database before serialization. `ShaderDatabaseBuilder.Build` and `ShaderDatabaseMerger` select and merge existing solutions. The merger keeps the first matching shader state and reports metadata conflicts. If the original database comes first, the merger can discard an edit supplied by a second database.

The following procedure uses the existing native format. Call `ShaderDatabaseContainer.Deserialize` on the uncompressed resource and edit `Databases[path]`.

### Identify the affected draws

Resolve the requested surface by key, then its `SolutionIndices` and exact state bytes. Record the original declaration, stage and constant indices. Identify every selected pass explicitly. Editing one material that shares a surface should use a new surface identity when other materials must retain the old shader. Duplicate the required solutions under the new key and update the intended asset references.

### Build dependencies for each path

For each target path generate or reuse compatible bytecode. Build the constant and function blocks first. Reuse an exact serialized match or append and retain the new index. Build new permutation records with those numeric indices. Append a changed stage instead of modifying a shared stage in place.

Preserve unchanged declarations and vertex layouts. Rebuild both if the vertex interface changed.

### Update the solution and its state

For an identical state and owner replace the selected solution record at its existing index. For a distinct state append a solution, attach its state, set `StateHash` from the final bytes and append its u16 index to the owner.

If changing a state's identity while retaining the old draw, keep both.

If removing a draw, remove its old reference and resolve any duplicate hash before output.

When cloning via `ShaderDatabase.Clone`, clone `solution.State` explicitly. State is serialized in a separate pool.

### Link the surface to its solutions

For a new surface use a new `SurfaceShaderInfo` with its metadata and complete list. Insert it into `ShaderInfos`.

Check for a name collision in mounted dependencies. Update numeric `ConstantIndex`, function indices, the five solution indices and `SolutionIndices` directly. Editing only `Solutions` on the surface, resolved object references, or `SolutionMap` will not survive serialization. Run `ShaderDatabase.Resolve()` after the numeric links and hashes are final.

### Validate hashes and reserved fields

Use case-insensitive hashes for surface and vertex fragment names. The authoring branch corrects two case-sensitive `Utils.HashQuick` calls in Rime. `ShaderDatabase.ResolveNames` and the `ShaderSolutionState` constructor now use `Utils.HashQuickLowerCase`. Rime's `Utils.Fletcher64` matches the two equal halves used here. The serialized state field named `OutdoorLightMultisampleCount` is the state's multisample count.

Rime zeroes the final five bytes and the reserved solution area.

Preserve imported nonzero unknown bytes explicitly or decline rewriting that unsupported record.

Rime also accepts −1 as null for several resolved indices where the loader requires an object.

### Serialize and remount the resource

Serialize each inner database to a separate buffer, letting `ShaderDatabase.Serialize` emit states in solution order. `ShaderDatabaseContainer.Serialize` measures each buffer and emits the path wrapper.

To keep an untouched path byte-identical on a single-path edit, copy its original inner bytes with its original path header.

Reopen the result and check every reference, hash, input element count and path boundary. Register the resource via `AddGeneratedResource` when building the bundle.

Keep this generated payload through final bundling. Running the stock merge command again from original sources can replace it.

## Worked addition

This example starts with solution 0 in path 1. Its surface entry is 481, key `0xC6B68498`. The solution hash is `0x02000B0078F00DD1`. Its declaration is pool entry 39, hash `0x4F5652D0`.

| Stage | Path 1 permutation | Blocks | Pass |
| --- | --- | --- | --- |
| Vertex | 621 | `1225, 1, 0` | 1030 |
| Pixel | 9 | `875, 6, 0` | 359 |
| Geometry | Absent | None | None |

Do not copy pool indices across paths. The corresponding path 3 record uses vertex 497 and pixel 1610.

For a concrete new pass assume the same vertex interface, lighting and output contract, a newly compiled pixel program using only the engine view data and one external `Tint` vector, and no new textures.

This illustrates database construction for one draw. Supply the rest of the intended passes before shipping.

1. Create `Shaders/Author/Banner` with key `0x88B8E97E`. Reuse vertex 621, declaration 39 and empty pass 1030.
2. Append the single-vector block at 1333. Set `Tint` handle `0x7C73C1C2`, index 0, array size 1, component count 4 and the chosen four-float default. This supplies pixel register `b1` at vector zero.
3. Append pixel program 2549 with its own GUID, compiled bytes, indices `1030, 4, 0` and instruction count. These indices select empty constants and empty function blocks on path 1. Set the solution’s pixel pass slot to 1333.
4. Copy state 0 and replace only its first word. Preserve the pass flags and blend fields.

The resulting 32-byte state and 64-byte solution follow. The low and high checksums are `0x61174D46` and `0x02000B00`.

```text
7ee9b888 00000000 d052564f 03010002 01000000 00000000 00000100 00000000

464d1761 000b0002 02000000 00000000 00000000 00000000 6d020000 00000000
f5090000 00000000 ffffffff ffffffff 06040000 00000000 35050000 00000000
```

Append this solution and state at index 6923. Add the surface with type 0, flags 2, no Boolean parameters, no streamed textures and solution list `[6923]`.

Repeat from the corresponding draw on path 3 with its own program and pool indices. Its empty constant function block is 1.

For a replacement under the old identity with unchanged state, instead keep solution index 0, the original state hash and original owner. Change just the selected stage and pass block references.

Check the staged database against an actual draw before accepting the result.
