# Win32 surface shader database writer

Write the compiled surface programs into the target bundle's `IShaderDatabase` resource, type `0x36F3F2C0`. Use Rime's `ShaderDatabaseContainer` and the Frostbite 2.0 record writers. For an edit, keep all existing pool entries, append changed dependencies and replace only the selected solution's indices. For a new shader, append solutions and add their indices to a new surface entry. This avoids renumbering shared records.

[Shader and material editing](shaders-and-materials.md) covers the editor, shader compilation, material parameters and the surface asset. This chapter specifies the native database that consumes the compilation result. A **permutation** contains a single compiled stage and its binding data. A **solution** selects permutations and per-pass constants for one exact draw state. The separate `DxShaderProgramDatabase` resource (`0x10F0E5A1`) serves the core program loader. Do not send a surface graph to that writer. The same surface loader also registers `DxShaderDatabase` (`0xE565EB15`). Preserve the mounted resource's actual type.

Rime paths are relative to `RimeLib.Shader.Frostbite2_0` unless stated otherwise. The byte counts and comparisons come from the installed base Win32 `Levels/MP_Subway/MP_Subway` bundle. The authoring steps are a proposed implementation. They have not been run on a graphics device.

## Container and record order

Read and write little-endian fields. In this chapter `u8`, `u16`, `u32` and `u64` mean unsigned integers of that many bits. `f32` is a single-precision float. A variable string ends at a zero byte and has no length prefix. Use single-byte names compatible with the engine and reject embedded zeros. A fixed string has room for its terminator and zero fill. No implicit record alignment applies. A count is an element count unless specified as a byte size.

`DxShaderDatabaseLoader::seekBufferToPath` reads a u32 path count. Each path is a u32 render-path number, a u32 byte length and that many bytes of inner database. Length starts **after** the length field. Repeat in order. The loader skips by length and stops at the requested path. Its local path array has seven slots. Keep one entry per supported path, preserve the original order and do not emit duplicate paths. In the sample, 1 means `Dx10Plus` and 3 means `Dx11` in the `RenderEnums` schema. Each has independently compiled programs and indices.

For the mounted resource submit the entire container. The direct `BaseShaderSystem::loadDatabase` entry expects only the active inner database. Passing the outer count there shifts all fields. Use the mounted path for preview and the finished mod. See runtime and preview for private parameter overrides. The resource loader ignores the metadata cookie. The example uses sixteen zero bytes. Preserve existing metadata on replacement. For a new resource of this type use sixteen zero bytes. There is no separate bytecode chunk in this layout.

Each inner database starts with u32 version 182 and u32 path equal to the enclosing path. The engine reads the version and compares the path. Rime's Frostbite 2.0 reader requires 182. Treat other versions as unsupported for edits. Then write ten pools in the order below. Each begins with u32 count, even an empty pool. All indices start at zero and refer to this path only. There is no directory of offsets.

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

The installed resource `levels/mp_subway/mp_subway/shaderdb` is 28821062 bytes uncompressed. The outer path headers begin at 4 and 13615425. Their lengths are 13615413 and 15205629. The absolute positions of the ten **count fields** in order are

```text
1   20        725080    725428    725568    5525835   12843023  12843027  13286103  13507643  13515327
3   13615441  14340501  14340849  14340989  19711340  27922436  27922440  28447948  28710704  28718388
```

These positions follow from a sequential parse. Both reads ended at the declared path boundaries. Some positions are odd. Aligning stage payloads or strings would invalidate the file.

## Constant blocks

`DxShaderDatabase::loadShaderConstants` reads the size, allocates a block aligned to 16, stores the size and reads the remaining bytes. `postLoad` adds the **block base** to each relative array pointer. Build a fresh block using `Frostbite/ShaderConstant.cs`. Never save the in-memory pointers or sampler objects.

| Byte | Field |
|---:|---|
| 0 | u32 total block size including this field and final padding |
| 4 | u32 zero |
| 8, 16, 24, 32, 40 | Five u64 relative array offsets, high words zero on Win32 |
| 48, 50 | u16 constant count in vector registers, u16 first literal register |
| 52 through 56 | Five u8 array counts in offset order |
| 57 through 63 | Zero fill |

Start a cursor at 64. For each array record the current cursor even if empty, then advance by count times stride. Write the arrays consecutively. Round the final size up to 16 and zero the tail. Only the block size is rounded. The five arrays in order are

1. **Literal vectors, stride 16.** Write four f32 components. They occupy consecutive registers starting at `valueConstantStart` in the stage's function constant buffer.
2. **Fixed textures, stride 152.** Write u8 resource slot, u8 engine `TextureType`, six zero bytes, the 128-byte texture name and sixteen zero bytes for runtime fields. The loader registers that name with the texture manager. Rime's shared record exposes a trailing `NameHash`. Leave it zero in this format.
3. **External values, stride 60.** Write 32-byte parameter name, u32 handle, u16 index, u16 array size, u8 component count, u8 required, u16 reserved and four f32 defaults. Preserve imported indices and reserved fields. For new entries use zero reserved, one to four components and a positive vector count. A scalar uses its own four-float register with unused lanes zero. Allocate array elements consecutively.
4. **External textures, stride 40.** Write 32-byte parameter name, u32 handle, u16 texture slot, u8 engine texture type and u8 required. Resolve the name and handle against the actual surface parameter. Missing optional textures use a white texture of that type. A missing required texture skips the bind. Report it before preview.
5. **Samplers, stride 64.** Write u32 sampler slot, then the Direct3D 11 sampler descriptor in field order. Write filter and address U, V, W as u32, mip bias f32, maximum anisotropy and comparison function as u32, border colour as four f32, minimum and maximum level of detail as f32, then eight zero bytes. `DxShaderConstants::createStates` overwrites anisotropy and mip bias from settings. Show the effective settings in preview.

An empty constant block still occupies 64 bytes. All five offsets are 64. Set both register fields and all counts to zero. A block with **only** a single external vector has offsets `64, 64, 64, 124, 124`, counts `0, 0, 1, 0, 0` and size 128. It uses no function registers.

### Functions and binding ownership

`ShaderDatabase` reads a constant function block as u16 entry count, u16 register count, then eight bytes per entry. Each entry is u32 `ShaderConstantFunction`, u8 destination register, u8 parameter, u8 array size and u8 vector count. Texture function blocks use u32 entry count followed by four u8 fields per entry, function, value type, resource slot and parameter. Use the engine enum values in the `ShaderImplTypes` schema and the implementation of `copyFunctionConstant` or `applyTextureFunctions` for the expected inputs. An empty block of either kind is four zero bytes. Both permutations still need indices pointing to actual records.

For example, the installed path 1 constant function block 1 contains `01 00 04 00 09 00 00 00 00 FF 01 04`. It requests one world matrix (function 9), destination 0, parameter 255, one array element, four registers. The same block occurs at index 2 on path 3. For an authored function list place writes without overlap, set register count to the end of the function range and set the constant block's count to cover the last function or literal register plus one. Place literal vectors after function writes. The runtime writes functions first and copies literals next. Do not assign arbitrary bytecode operations to these enums. New arithmetic belongs in the compiled program.

The DirectX shader dispatcher binds function and literal registers at `b0`, external values at `b1` and the engine's view buffer at `b2` for both vertex and pixel stages. Check the stage limits from `DxVsFunctionConstantBufferSize`, `DxPsFunctionConstantBufferSize`, `DxVsExternalConstantBufferSize` and `DxPsExternalConstantBufferSize`. Count vectors including every array element. Treat the compiled register assignment as part of the serialized interface.

Each vertex and pixel stage references a **permutation** constant block. Each solution also references vertex and pixel **pass** blocks. Keep these four references separate. In path 1 only 48 solutions used matching permutation and pass indices for both stages. The runtime distinguishes them as follows.

- For each stage `applyConstants` uses the greater constant count. It copies literals from the pass if the pass has any, otherwise from the permutation. A pass with literals replaces the entire literal range used by that call.
- `applyExternalValueConstants` receives the vertex permutation block and the pixel pass block. It writes the vector array **in record order** starting at register zero and advances by each entry's array size. It ignores the stored index in this loop. Order records to match `b1` and assign new indices consistently with that sequential allocation. Resolve overrides by handle, else repeat the default for each element. Preserve imported metadata even when the stored index differs.
- `applyStates` processes samplers, fixed textures and external textures from the vertex permutation, pixel permutation and pixel pass, in that order. The last two target pixel slots. Texture functions run after these binds. Avoid an unintended later write to the same slot. A vertex pass texture or a pixel permutation external vector alone will not populate the intended binding.

## Write a compiled stage

Use the compiled Direct3D bytecode container (`DXBC`) and reflection output specified in [the editor chapter](shaders-and-materials.md). The runtime passes the stored bytecode to the corresponding Direct3D shader creation method. Retain the original buffer, including its internal headers. Do not wrap it in another native shader database.

Start every stage with a 16-byte globally unique identifier (GUID), u32 bytecode length and the exact bytecode bytes. For a new record allocate a persistent GUID in the editor and use Rime's `GUID.Serialize`. Preserve the source GUID for a byte-identical record. The loader reads it but the solution points to the program by pool index. No derivation from bytecode was established. The first path 1 pixel GUID bytes are `000557ac4312a5479009676ae89a4b9e`, while the bytecode checksum bytes are `e30df3c169540b6d419d1fdac4030392`.

- Vertex and pixel records continue with three u32 pool indices in order, constants, constant functions and texture functions. All three are mandatory.
- Only a vertex record adds u32 input signature byte count, signature bytes, u32 element count, element records, u32 semantic name count and the zero-terminated semantic names. Obtain the input signature blob from the compiler, for example with `D3DGetInputSignatureBlob`. Each element is six u32 fields, semantic index, `DXGI_FORMAT`, input slot, aligned byte offset, input classification and instance step rate. Stride is 24. One semantic name per element in the same order is mandatory. Store `TEXCOORD` and a numeric index separately. Preserve the existing layout for an unchanged input signature. For a new one match reflected inputs to the mesh and instance streams, including their packed formats, offsets, classification and step rates. Verify the resulting arguments to `CreateInputLayout`. The loader constructs that layout immediately, even before the first draw.
- A geometry record has no binding indices or vertex layout. All stages end with u32 instruction count from compiler statistics. This metric is outside the bytecode length.

The first sample path 1 vertex program has 3352 bytecode bytes, indices `66, 0, 0`, a 244-byte signature, six elements and instruction count 69. Its first element has numeric fields `0, 10, 0, 0, 0, 0` and name `TEXCOORD`. The geometry pool is empty on both sample paths. The geometry layout above follows `loadGeometryShaderPermutations`.

## Solutions and state hashes

`DxShaderDatabase::loadSolutions` reads a contiguous array of 64-byte solutions, converts indices to runtime pointers and inserts each stored hash into `m_solutionMap`. It next reads an independently counted state array, recomputes each solution's hash from the corresponding state and points to that state. It does not rebuild the earlier map in that loop. Write equal counts and matching hashes. A disagreement can leave two different lookup results.

| Byte | Solution field |
|---:|---|
| 0 | u64 state hash |
| 8 | u8 flags, bit value 1 disables face culling, 2 enables texture gamma correction subject to settings |
| 9, 10, 11 | u8 surface type, u8 blend mode, u8 alpha reference |
| 12 through 23 | Twelve zero bytes for the runtime state pointer and reserved words |
| 24, 32, 40 | u64 vertex, pixel and geometry permutation indices |
| 48, 56 | u64 vertex and pixel pass constant block indices |

Only an absent geometry permutation uses `0xFFFFFFFFFFFFFFFF`. The loader dereferences both other stage indices and both pass constant indices unconditionally. Use a valid empty constant block when a pass has no data. A depth variant still needs a valid pixel record for this loader.

Build the state exactly as `ShaderDispatchPrepareJob::buildShaderSolutionState` does. For a replacement capture the existing 32 bytes. For a newly supported draw use the same engine state builder to capture a representative draw with its actual mesh and pass, then substitute the intended surface and vertex fragment keys. Start from zero when constructing from scratch. Use the engine enum values directly.

| Byte | State field |
|---:|---|
| 0, 4, 8 | u32 surface key, vertex fragment key or zero, geometry declaration hash |
| 12 through 15 | u8 render mode, geometry space, skinning method, instancing method |
| 16 through 19 | u8 object lighting, colour scale, technique, Boolean permutation mask |
| 20, 21 | u8 PlayStation 3 clip plane count, heightfield tessellation |
| 22 through 25 | u8 outdoor light enabled, shadow map method, shadow quality, transparency shadow enabled |
| 26 | u8 multisample count, normally 1 |
| 27 through 31 | Unknown byte, two padding bytes and two alignment bytes, all zero in both sample paths |

The state builder maps deferred unlit to default mode. It can select buffer instancing when a draw has several instances. It applies the surface Boolean defaults, then resolves each bit from the first matching parameter in the draw dynamic block, draw surface block or base dynamic block, in that order. Lighting can change between probes, light maps and neither. The alpha-tested deferred geometry passes can require a distinct multisample count. Each distinct reachable state requires its own solution. `findShaderSolution` matches the whole hash and returns null on a miss. A forward preview alone cannot establish pass coverage.

Use the following hashes.

- **Names.** `BaseShaderSystem::createSurfaceShader` and `createVertexShaderFragment` both call `HashStringNoCase`. `RenderTypes::getShaderParameterHandle` uses the same arithmetic. Start at 5381. For each nonzero unsigned byte of the engine name change upper-case A through Z to lower case. Update `h = ((h * 33) XOR byte) & 0xFFFFFFFF`. Use the surface asset's name for the key in both the state and surface entry. Hash the external parameter name for its handle. For example `PatternScale` gives 3822145109, matching the first sampled external value. A case-sensitive hash gives 2152010325.
- **Fletcher checksum.** For the even lengths here start A and B at zero. Read consecutive pairs of bytes as **big-endian** u16 words from the actual serialized bytes. Add the word to A and then A to B. At the end fold each accumulator twice with `x = (x & 65535) + (x >> 16)`. Return `(A << 16) | B`. See `Fletcher`.
- **State.** Apply that checksum independently to bytes 0 through 15 and 16 through 31. Put the first result in the low word and the second in the high word of the u64 hash. Write the hash little-endian. Do not include the solution indices, path, bytecode, flags or blend settings.
- **Declaration.** Hash the entire 76-byte descriptor with the same Fletcher checksum once. Write the u32 result then the descriptor. Use sixteen four-byte element slots in order (usage, format, offset, stream), four two-byte stream slots (stride, classification), element and stream counts as bytes and two zero bytes. Default unused elements are `00 00 FF 00`. Keep exact imported padding. Use the descriptor presented to the draw, which may include additional instance streams. See [mesh declarations](meshes-and-collisions.md). Reuse an existing declaration if its bytes match. Reject distinct declarations with the same hash.

All 15134 sample states matched their stored hashes, and each state key matched its owning surface key. Both paths had all referenced declaration hashes and all descriptor checksums matched. These checks cover the sampled database only.

## Surface entries and lookup precedence

Each entry starts with u32 key and a 40-byte fixed record. Write u32 surface type, then u8 flags, Boolean parameter count, default mask and required mask, followed by **eight** u32 Boolean parameter handles. Fill unused handles with zeros. Keep a stable order for the used handles. Position i defines bit i in both masks and in state byte 19. Reordering the handles requires rebuilding all affected masks and state hashes. The surface flags differ from solution flags. In `findBlockSolutions` bit value 2 selects deferred geometry and excludes deferred unlit. Ordinary passes require a nonzero low two-bit mask. Deferred emissive requires 4 and distortion requires 8. Copy the full flag set for equivalent passes and preserve other bits on edit.

Append the following variable lists in order.

1. u32 streamable fixed texture count. Each entry has a terminated resource name, u32 coordinate type, u32 vertex usage and f32 tiling factor.
2. u32 streamable external texture count. Each entry has a terminated parameter name, u32 parameter handle, u32 coordinate type, u32 vertex usage and f32 tiling factor.
3. u32 solution count followed by that many **u16** indices into the solution pool. Check the index against 65535 before narrowing. A new stage or state that no surface references cannot be selected through this list.

The texture lists describe streaming. The constant blocks supply the actual draw bindings. Keep the two in agreement when changing a texture name, external handle or mapping. `ShaderDatabase::internalPostLoad` registers streamable fixed textures. `DxShaderDatabase::postLoad` binds names inside the constants separately.

`BaseShaderSystem::updateSurfaceShader` walks post-loaded databases in reverse registration order. The first matching entry supplies type, flags, Boolean definitions and the streaming lists. It inserts solution pairs from every match without replacing an earlier matching hash. If another bundle supplies a higher priority entry, it needs complete surface metadata even if only one solution changes. For a persistent edit replace the intended mounted variant and verify that no later database shadows it. Distinguish two different states with a colliding hash from an intentional replacement of an identical state. The runtime cannot distinguish colliding states for one surface.

## Implement the Rime edit

Use `ShaderDatabaseContainer.Deserialize` on the uncompressed resource and edit `Databases[path]`. Rime's existing `ShaderDatabaseBuilder.Build` and `ShaderDatabaseMerger` select and merge existing solutions. The merger keeps the first matching shader state and reports metadata conflicts. Passing a second database containing an edit after the original can therefore discard the change. Add an operation on the parsed database before serialization. It needs no new native format.

1. Resolve the requested surface by key, then its `SolutionIndices` and exact state bytes. Record the original declaration, stage and constant indices. Identify every selected pass explicitly. Editing one material that shares a surface should use a new surface identity when other materials must retain the old shader. Duplicate the required solutions under the new key and update the intended asset references.
2. For each target path generate or reuse compatible bytecode. Build the constant and function blocks first. Reuse an exact serialized match or append and retain the new index. Build new permutation records with those numeric indices. Append a changed stage instead of modifying a shared stage in place. Preserve unchanged declarations and vertex layouts. Rebuild both if the vertex interface changed.
3. For an identical state and owner replace the selected solution record at its existing index. For a distinct state append a solution, attach its state, set `StateHash` from the final bytes and append its u16 index to the owner. If changing a state's identity while retaining the old draw, keep both. If removing a draw, remove its old reference and resolve any duplicate hash before output. When cloning via `ShaderDatabase.Clone`, clone `solution.State` explicitly. State is serialized in a separate pool.
4. For a new surface use a new `SurfaceShaderInfo` with its metadata and complete list. Insert it into `ShaderInfos`. Check for a name collision in mounted dependencies. Update numeric `ConstantIndex`, function indices, the five solution indices and `SolutionIndices` directly. Editing only `Solutions` on the surface, resolved object references, or `SolutionMap` will not survive serialization. Run `ShaderDatabase.Resolve()` after the numeric links and hashes are final.
5. Use case-insensitive hashes for surface and vertex fragment names. The authoring branch corrects two case-sensitive `Utils.HashQuick` calls in Rime. `ShaderDatabase.ResolveNames` and the `ShaderSolutionState` constructor now use `Utils.HashQuickLowerCase`. Rime's `Utils.Fletcher64` matches the two equal halves used here. The serialized state field named `OutdoorLightMultisampleCount` is the state's multisample count. Rime zeroes the final five bytes and the reserved solution area. Preserve imported nonzero unknown bytes explicitly or decline rewriting that unsupported record. Rime also accepts −1 as null for several resolved indices where the loader requires an object.
6. Serialize each inner database to a separate buffer, letting `ShaderDatabase.Serialize` emit states in solution order. `ShaderDatabaseContainer.Serialize` measures each buffer and emits the path wrapper. To keep an untouched path byte-identical on a single-path edit, copy its original inner bytes with its original path header. Reopen the result and check every reference, hash, input element count and path boundary. Register the resource via `AddGeneratedResource` in the bundle workflow described in Blender export and Rime packaging. Keep this generated payload through final bundling. Running the stock merge command again from original sources can replace it.

## Worked addition

On path 1, solution 0 references vertex 621, pixel 9, no geometry, vertex pass 1030 and pixel pass 359. Vertex 621 uses blocks `1225, 1, 0`. Pixel 9 uses `875, 6, 0`. The declaration is pool entry 39, hash `0x4F5652D0`. Surface entry 481 has key `0xC6B68498`. Solution 0 has hash `0x02000B0078F00DD1`. The corresponding path 3 record uses vertex 497 and pixel 1610. Never copy those pool indices across paths.

For a concrete new pass assume the same vertex interface, lighting and output contract, a newly compiled pixel program using only the engine view data and one external `Tint` vector, and no new textures. This illustrates database construction for one draw. Supply the rest of the intended passes before shipping.

- Use name `Shaders/Author/Banner`, key `0x88B8E97E`. Reuse vertex 621, declaration 39 and empty pass 1030. Append the single-vector block above at 1333 with `Tint` handle `0x7C73C1C2`, index 0, array size 1, component count 4 and the chosen four-float default. This supplies pixel register `b1` at vector zero.
- Append pixel program 2549 with its own GUID, compiled bytes, indices `1030, 4, 0` and instruction count. These select empty constants and empty function blocks on path 1. Put 1333 in the solution's pixel pass slot.
- Copy state 0 and replace only its first word. The resulting 32 bytes and the resulting 64-byte solution using the original pass flags and blend fields are shown below. The low and high checksums are `0x61174D46` and `0x02000B00`.

```text
7ee9b888 00000000 d052564f 03010002 01000000 00000000 00000100 00000000

464d1761 000b0002 02000000 00000000 00000000 00000000 6d020000 00000000
f5090000 00000000 ffffffff ffffffff 06040000 00000000 35050000 00000000
```

Append this solution and state at index 6923. Add the surface with type 0, flags 2, no Boolean parameters, no streamed textures and solution list `[6923]`. Repeat from the corresponding draw on path 3 with its own program and pool indices. Its empty constant function block is 1. For a replacement under the old identity with unchanged state, instead keep solution index 0, the original state hash and original owner. Change just the selected stage and pass block references. Check the staged database against an actual draw before accepting the result.
