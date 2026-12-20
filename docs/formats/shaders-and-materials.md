# Surface shaders and materials

Rime builds the surface shaders of an authored asset from a template surface of the target level. A material graph from MapEditor changes the template's color pixel programs, and Rime regenerates every pixel program it ships. The game plays these assets without the editor.

This specification targets Windows Battlefield 3 on the Direct3D renderer. It covers the surface shaders used by meshes. Global screen, compute and post-process programs in `systems/shaderprogramdb` use another loader and binding model. Keep them out of the mesh material picker.

- [Materials and textures](materials.md) specifies how to find the actual editable values, build a new material, create a texture and save the object partitions.
- Runtime and preview specifies solution lookup, draw state, instance substitution, ownership and when to swap render resources.
- [Shader database](shader-database.md) specifies the byte layout, record construction, references, hashes and Rime writer.
- This chapter describes how Rime writes a graph into a template's programs, and gives a complete example that connects these writers to [the mesh exporter](meshes-and-collisions.md).

## What the authoring tools implement

MapEditor keeps each slot's graph in `editor.graphs[materialId]`. The slot identifier survives a rename. Select a slot and choose an edit scope before changing the graph. The graph is typed and ends in one Surface node. Saved material graphs (MapEditor `docs/workspace/materials.md#saved-material-graphs`) describes the saved form and the conversion of slots saved before typed graphs. Rime's `AssetEditor.Apply` turns the nodes that Surface depends on into the slot's expression (`MaterialExpression.Reached`). `MaterialExpressionSource` in `RimeLib.Shader/Authoring` holds the node catalog. MapEditor generates no shader code.

The palette has the operations that `list_material_nodes` writes. Surface takes only `diffuse`. Parameter, VertexColor, Time and the other Surface inputs are listed as unavailable with Rime's reason. A Custom node receives `float4 Color` and `float2 UV` and must return a `float4`. Its code cannot use branches, loops or resource reads. For example, this function body darkens alternate stripes along the first texture axis.

```hlsl
float stripe = step(0.5, frac(UV.x * 8.0));
return float4(Color.rgb * lerp(0.35, 1.0, stripe), Color.a);
```

The output is an opaque diffuse surface in the deferred geometry pass. Alpha does not cut holes. Every slot without a surface override gets a private surface named `<asset name>/materials/<slot identifier>` in lowercase, where the identifier comes from the asset and slot keys. A plain slot draws its instance color. A textured slot without a graph samples its Blender texture through the `Diffuse` parameter. A slot with a graph gets a white instance multiplier so the color applies once. The live preview therefore has a program for every private slot, and later graph edits replace it without recreating the mesh. A slot can instead name an existing surface through the target override `surface/<slot>`. Rime then checks that surface against the mesh declarations and refuses a texture or a graph on that slot. Normal and roughness inputs and translucent surfaces remain design targets below. `generate_surface` edits the programs of an installed surface with the same regeneration.

### Build and inspect a surface

Rime builds surfaces inside the persistent RimeREPL session. `build_shaders` writes only the complete shader database of the private surfaces. It is used for live shader edits. `build_asset` builds the whole asset, with the material partitions and textures. Each command takes an input document and an output directory and writes `build.json` beside its outputs. The command contract lists the inputs. Run the same commands offline with the Linux or Windows RimeREPL with RimeREPL after mounting the target.

```text
mount_game "<game root>" Frostbite2_0 false
select_game <id that mount_game printed>
mount_sb win32/globals false
mount_sb win32/levels/mp_subway/mp_subway false
mount_bundle win32/levels/mp_subway/mp_subway
build_shaders request.json out
```

The `target` in the asset document names the level, game mode and bundles. A `build_shaders` request adds the mesh declarations, which the caller takes from the loaded base mesh.

`SurfaceCodec.Build` in `RimeLib.Shader.Frostbite2_0` copies the states of a template surface in the target bundles. `AssetPartitions.cs` in `RimeLib.Toolkit.Frostbite2_0` names one template per mesh kind as a BF3 profile. The build report records the template, the bundle that supplied it and the reason. The row counts below are for the listed declaration on MP_Subway and on MP_001, per render path.

| Geometry | Template surface | Surface key | Declaration | Rows per path |
|---|---|---|---|---|
| Rigid | `Weapons/Shaders/WeaponPresetNoCamo3P` | `0x79a7b4cb` | `0xc83353e0` | 6 |
| Skinned | `shaders/Root/CharacterRoot` | `0xf9c069e6` | `0x56576ebb` | 12 |
| Composite | `Objects/Shaders/PropPreset_Metal` | `0xdddf648f` | `0xa839d484` | 12 |

The codec selects the template states for each declaration of the mesh on both render paths. It refuses a declaration whose bone elements do not fit its skinning, and a template that cannot draw every state. Each copied state keeps the template's vertex permutation, geometry declaration, skinning, instancing and lighting state. It gets the new surface key and a recomputed state hash. Depth states keep their programs.

In each color pixel program, `MaterialExpressionLowering` in `RimeLib.Shader/Authoring` writes the expression as program nodes. The expression times a new `Color` parameter replaces the color channels of the program's diffuse sample. `Color` is a new element after the last element of the constant buffer that holds the stage's other parameters. The template's other material textures read a fixed texel: a flat normal for the normal map, none for the specular map and white for the others. The code of a Custom node is compiled in process by `HlslCompiler` (vkd3d-shader 2.2), recovered and written as nodes. `GraphRegeneration` then compiles the changed program graph back to bytecode, and `PixelRegeneration` regenerates every other pixel program of the database.

A Custom node that does not compile returns `shader_compile` with its node and line. An expression the program cannot take returns `invalid_expression` or `shader_generation`. A missing, ambiguous or unusable template returns `template_missing`, `template_ambiguous` or `template_invalid`. Each stops the build before anything is published. `ShaderDatabaseMerger` copies the new surface records and the pools they reference into a new database. The codec reads the result again and checks the surfaces and every solution's state hash (`readback_failed`). The [material writer](materials.md#current-authoring-writer) supplies the bindings. Rime decodes embedded Portable Network Graphics (PNG) images with the managed `ImageImport` in `RimeLib.Texture/Images`.

`inspect_shader` reads the solutions, bindings and programs of an existing surface in the mounted databases. It never writes a database. `list_material_nodes` writes the palette described in the graph editor (MapEditor `docs/workspace/materials.md#palette`). These build checks do not verify final pixels. Confirm lighting, skinning and depth in a running game before accepting a new template.

The following sections are format research for the same surfaces. Their database examples come from decoding the same installed base level. The worked example uses `Tint` and `Pattern` as example parameter names. The current writer exposes `Color` and `Diffuse` in the native material records.

## What the editor can recover

The `ShaderGraph` schema defines `ShaderGraph` as a `SurfaceShaderBaseAsset` with `MaxSubMaterialCount` and `GammaCorrectionEnable`. The inherited name selects the compiled surface. The file also defines enums for authoring concepts. This partition has no list of operations, edges or original source code. The shader database stores compiled stage permutations, which are versions of a program for specific draw conditions. A solution connects a draw state to its stage permutations and constants.

When opening a material, identify the originating partition, instance, mesh slot, variation, shader path and the mounted database that supplies each solution. Show where the visible value came from. For an existing shader, require complete reconstruction (MapEditor `docs/workspace/materials.md#complete-reconstruction`) before enabling shader or parameter edits.

| Operation | Editable data | Saved change |
|---|---|---|
| Edit material | Existing exposed values and supported textures | Material and affected variation records |
| Make independent | A private copy assigned to the selected scope | New identifiers and changed incoming references |
| Edit compiled shader | Fully recovered graph, bindings and state | Rebuild affected programs and binding records for the selected uses |
| Edit graph | Nodes and code with matching saved source | Recompile affected programs and bindings |
| Create shader | New graph with a compatible pass and vertex interface | New named surface, database entries and material |

For a compiled-only surface recover the program and show its actual inputs, bindings, defaults, signatures, active state and known consumers. A missing parameter name can be displayed as a hexadecimal handle. A material parameter serialized by name needs a name that hashes to the handle. Never infer the program from a list of constants.

A failed import shows the diagnostic and preserves the active program. **Create shader** starts a separate asset. It never silently substitutes a neutral surface for an existing material.

## Worked shader from graph to game

Take a graph that multiplies a `Pattern` texture sample by a `Tint` color and sets a constant specular of 0.16, with a new `ShaderGraph.Name=models/banner/ink` and the rigid declaration `0xc83353e0` from the [mesh example](meshes-and-collisions.md). Use an opaque, object-scaled draw with no skinning, no vertex fragment and no light map. A light probe is allowed. The following example retains the renderer's vertex processing and depth pass. All material calculations in the color pass are authored by the new graph.

### Derive the interface from installed data

Look up surface key `0x79a7b4cb` in each installed database path. Filter its solutions by the declaration and compare the entire state. The selected records have surface type 0, flags 2, no Boolean parameters and no geometry shader. The original streaming entries are `Diffuse` and `Specular`, both with coordinate type 1, vertex usage 33 and factor 1. This is a source of compatible vertex, depth and lighting interfaces. Leave the source records unchanged.

The stage containers were read by checking the `DXBC` signature, the chunk count at byte 28 and the array of 32-bit chunk offsets at 32. Each chunk has a four-byte tag, a payload length and payload. The inspected `ISGN` and `OSGN` input and output signatures start with a count and header size, then 24-byte entries. Each entry has a chunk-payload-relative semantic string offset, semantic index, system value, component type, register, mask byte, read/write mask byte and padding. Stop at the count, since the remaining payload includes strings. `RDEF` describes resources. `SHDR` or `SHEX` contains the program. Prefer reflection in the implementation. Other signature variants need their own entry sizes.

The declaration holds six logical attributes. The actual input elements on vertex permutation 1190 in path 1 are four `TEXCOORD` elements with format 10, input slot zero, byte offsets 0, 8, 16 and 24. They read four groups of four half floats. Position and sign share the first group. Both texture coordinates share the last. The vertex program transforms position, transforms and normalizes the normal and passes the first texture coordinates through. The pixel shader consumes the **output** of that program. Writing one vertex semantic per logical attribute would give the wrong input layout here.

Choose the following rows by state. The numbers in the two path columns are source solution, vertex permutation and pixel permutation, in that order. The last column gives the computed new state hash for `models/banner/ink`. Path 1 is `Dx10Plus` and path 3 is `Dx11`. The inspected color pixel programs use shader models 4.1 and 5.0 respectively. Compile `ps_4_1` and `ps_5_0`. Determine the target from each original stage on other paths.

| Draw | Path 1 | Path 3 | New hash |
|---|---|---|---|
| Geometry buffer, single, probe | 345 / 1190 / 1238 | 410 / 973 / 1619 | `02000b0085caca94` |
| Geometry buffer, single, no probe | 1523 / 1190 / 527 | 1803 / 973 / 1775 | `0100030085caca94` |
| Depth, buffer instances | 2145 / 154 / 1472 | 2560 / 533 / 421 | `0100030084d3c89d` |
| Geometry buffer, buffer instances, probe | 5565 / 636 / 2183 | 6600 / 541 / 775 | `02000b0085d3ca9d` |
| Geometry buffer, buffer instances, no probe | 5935 / 720 / 1398 | 7039 / 1294 / 340 | `0100030085d3ca9d` |
| Depth, single | 6521 / 507 / 913 | 7732 / 690 / 1156 | `0100030084cac894` |

For example, the original single draw without a probe hashes to `010003008a4b14a4`. The new surface key is `0x80cd2ca1`. The changed state bytes are

```text
a12ccd80 00000000 e05333c8 03010000 00000000 00000000 00000100 00000000
```

All 6,923 and 8,211 original state hashes in these paths were recalculated, and none of the worked new hashes already occurs. The same key can occur on different paths. Never use a pool index from one path in the other.

These rows cover this declaration, technique zero, mode 3 (deferred layout 0) or 2 (depth), geometry space 1, skinning 0, instancing 0 or 9, lighting 0 or 1 and sample count 1. They do not cover a different depth-only vertex declaration. If the mesh supplies one, include its separate surface and solutions. Recheck the state list when changing lighting, level of detail, pass, instancing or render path. Checking a single non-instanced draw would miss the probe inputs below.

### Generate the pixel program

The following HLSL gives the output packing of the inspected programs for this graph. Use preprocessor definitions `PROBE` and `BUFFER_INSTANCES` from the row, each 0 or 1. A geometry buffer stores intermediate surface attributes for deferred lighting. Its four targets have different meanings. Sending a final display color straight to the first target would change the normal.

```hlsl
cbuffer Material : register(b1)
{
    float4 Tint;
};

Texture2D Pattern : register(t1);
SamplerState SurfaceSampler : register(s0);

#if PROBE && !BUFFER_INSTANCES
cbuffer Lighting : register(b0)
{
    float4 shR;
    float4 shG;
    float4 shB;
    float4 shO;
};
#endif

struct PixelInput
{
    float4 position : SV_Position;
#if PROBE && BUFFER_INSTANCES
    float4 probeR : TEXCOORD0;
    float4 probeG : TEXCOORD1;
    float4 probeB : TEXCOORD2;
    float4 probeO : TEXCOORD3;
    float4 normal : TEXCOORD4;
    float4 uv : TEXCOORD5;
#else
    float4 normal : TEXCOORD0;
    float4 uv : TEXCOORD1;
#endif
};

struct PixelOutput
{
    float4 target0 : SV_Target0;
    float4 target1 : SV_Target1;
    float4 target2 : SV_Target2;
    float4 target3 : SV_Target3;
};

PixelOutput Main(PixelInput input)
{
    float2 n1 = input.uv.xy;
    float4 n2 = Pattern.Sample(SurfaceSampler, n1);
    float3 n3 = n2.rgb;
    float3 n4 = Tint.rgb;
    float3 n5 = n3 * n4;
    float n6 = 0.16;

    float3 normal = input.normal.xyz;
    PixelOutput output;
    output.target0 = float4(normal * 0.5 + 0.5, 0.5);
    output.target1 = sqrt(max(float4(n5, n6), 0.0));
    output.target2 = float4(0.0, 0.0, 0.0117647, 0.0);
    output.target3 = float4(0.0, 0.0, 0.0, 1.0 / 255.0);
#if PROBE
    float4 direction = float4(normal, 1.0);
#if BUFFER_INSTANCES
    float3 light = float3(dot(direction, input.probeR),
                          dot(direction, input.probeG),
                          dot(direction, input.probeB));
    output.target2.x = dot(direction, input.probeO);
#else
    float3 light = float3(dot(direction, shR),
                          dot(direction, shG),
                          dot(direction, shB));
    output.target2.x = dot(direction, shO);
#endif
    light = max(light, 0.0) * 0.125;
    float peak = max(max(light.r, light.g), max(light.b, 0.000001));
    float scale = ceil(min(peak, 1.0) * 255.0) / 255.0;
    output.target3 = float4(light / scale, scale);
#endif
    return output;
}
```

The input adapters and output packing follow the observed arithmetic. The output masks, dot products and immediate values were decoded in path 1, and the input signatures and instruction sequences compared on path 3. The original program takes the square root of the tinted diffuse and of the sampled specular texture's green channel. The graph replaces that source with a scalar and guards the square root against negative values. Target 0 alpha and the constant lanes of target 2 belong to this particular profile. No general relationship between these lanes and arbitrary metallic, skin or translucent shaders follows from this example.

With no probe, input normal (0,0,1), unit tint and a linear white sample, expect target 0 equal to (0.5,0.5,1,0.5) and target 1 approximately (1,1,1,0.4) before render target quantization. Compare all four targets and the lit result. In the probe case, use the same probe coefficients for a single and an instanced draw. Their lighting should agree.

### Construct the stage and material records

1. Compile the color rows. Copy each original vertex permutation reference, its input layout and its vertex constants. Keep depth programs intact for this fully opaque surface. Copy the corresponding solution flags, blend mode, alpha reference and geometry sentinel. For the new pixel permutation use a fresh globally unique identifier (GUID), the compiled bytes and instruction count from reflection. Preserve the identifier across unchanged rebuilds. For changed shared content allocate a new record.
2. Keep resource slot `t0` free. `DxShaderDispatcher` binds its instancing buffer there for both vertex and pixel stages. The state cache holds 32 resource views and 16 samplers per stage. Assign the first external texture `t1` and sampler `s0`. Exclude any additional reserved texture-function slots before assigning more. Reuse sampler descriptor zero from the original pass, including its wrap and filter choices. `DxShaderConstants::createStates` applies the user's anisotropy and mip bias.
3. For single draws with a probe, use the permutation constants of the selected source row (94 in the inspected paths) and its constant functions (6 in path 1, 5 in path 3). The four functions 13, 14, 15, 16 write the probe's red, green, blue and occlusion vectors to `b0` registers 0 through 3. `ShaderFunctionConstant` shows the source fields. For the other color rows use permutation constants 1269 with an empty function block, 4 in path 1 or 1 in path 3. All use texture function block zero. Resolve these by contents on another database.
4. Build a **new pixel pass constant block** from 418 for the single probe draw or 889 for the other color draws. Both originally hold `DiffuseDarkening` at `b1`, two external textures and a sampler. Replace their external arrays. Set `Tint` handle `0x7c73c1c2`, array size 1, size 3, required false, default (1,1,1,0). Preserve the single probe block's `ConstantCount=5`, `ValueConstantsStart=4` and external index 5. For the other block use 1, 0 and 1. The dispatcher writes external values sequentially to `b1`, regardless of those index values. The first vector starts at byte zero in each case.
5. Set the external texture array to `Pattern`, handle `0x959dcc2d`, index 1, type 0 for a two-dimensional texture, required false. Keep the sampler at index zero. With no literal vectors or internal textures, the five array offsets are 64, 64, 64, 124 and 164. The arrays end at 228 and the padded block size is 240. Recalculate this even when editing an existing block. A missing optional texture falls back to white. A missing required texture skips the bind and could leave an earlier texture in the slot. Report that error before preview.
6. For more parameters, emit one `float4` at `b1` per exposed vector in array order. A scalar uses x, vectors use consecutive components, and arrays consume consecutive whole vectors. `applyExternalValueConstants` advances by `arraySize`. Check the sum of array sizes against the current settings. The defaults in the `ShaderSystemSettings` schema are 64 pixel and 32 vertex external vectors, and 92 pixel and 256 vertex function vectors. Do not write to `b2`, which carries the view. `applyConstants` chooses pass literals when present and otherwise permutation literals. Do not allocate a literal interval over a function's output.
7. For each new state set the surface hash, compute both checksums and append the solution and its state together. Install their new indices in one surface entry per path. Use type 0, flags 2, no Boolean parameters, no internal streaming textures and one external streaming entry (`Pattern`, `0x959dcc2d`, 1, 33, 1.0). This last record tells the streamer to use the first texture coordinate set and its mesh ratio. A tiled coordinate graph needs a corresponding factor. Keep the same interface across paths.
8. Build the `ShaderGraph` partition, `MeshMaterial` and database row using [materials](materials.md). Reference the actual texture asset from `Pattern` and set `Tint` in the vector list. Put the complete effective texture list on the variation row. The database row can replace the inline list. The depth records must share the new surface key even though their bytecode is unchanged. Record the graph, selected profile, new identities, target variant and stable mappings in the local project.


## Adapting the graph to other draws

The expression is written onto a template's recovered pixel programs, so a different draw needs a template whose programs have that interface (`AssetPartitions`). To choose one, start with a working surface for that mesh, record its visible and depth state tuples and inspect the stages of each. Compare the vertex program's actual operations on the source attributes with its output signature. A semantic such as `TEXCOORD0` can carry a normal, a texture coordinate or lighting data. The signature alone gives the register type and number.

### Skinned cutout with a normal texture

Installed surface `0x894b741b` uses declaration `0x56576ebb` and linear four-bone skinning. Its solution header starts `03 01 00 00` and its surface type is `OpaqueAlphaTest`. The rigid banner pixel interface reads the wrong channels for it.

- In path 1 the single draws are 30 and 4963, the buffer draws 119 and 1752, and the depth draws 1294 and 6050. The second member of each color pair uses a probe. Path 3 has color states with sample counts 1, 2 and 4, even where they share bytecode: 39, 7085 and 3985 all use vertex 702 and pixel 248. Each reachable state is a separate state.
- In the color pass the first three `TEXCOORD` vectors are the rows of a tangent-to-world basis, and the next vector's xy is the texture coordinate. In the instanced probe pass the four probe vectors come first, which puts the rows at 4, 5 and 6 and the coordinate at 7. Single draws with probes keep the coefficients in `b0`.
- The color program reads `Color` at `t1` with `s0` and discards when alpha is below 0.4. The depth program reads `TEXCOORD0.xy`, samples the same texture and returns the alpha in all four lanes of `SV_Target0`.
- `Normal` is at `t3`. For sampled value q the program recovers `xy = 2 * float2(q.r * q.a, q.g) - 1` and `z = sqrt(max(1 - dot(xy,xy), 0))`, dots the vector with each row and normalizes the result. Target 0 is packed as in the rigid example. Target 1 holds the square root of the color's red, green and blue, and the square root of `Specular` red from `t2` multiplied by the external scalar. Target 2 is zero in all lanes, and only the probe writes x. Target 3 holds the lighting encoding. The two profiles differ.

A transparent or decal surface follows its forward or decal solution's target signature and blend state, and its own mesh subset category. Changing only the surface type of an opaque geometry-buffer template does not make one.

## Build and verification sequence

1. Read the selected original database into Rime, expand the material and variation records, and show the actual state selected by the renderer. Resolve once with no edits. A mismatch in handles, variant or active solution must be explained before saving.
2. Change a single existing vector. Rebuild the private parameter block and compare the selected and unselected variations. Change one texture and verify streaming and color space. Confirm the old block becomes active again on cancel.
3. Build the banner graph for both paths. Associate the candidate with a compatible live surface for preview. The live lookup still uses the preview surface's original key. Apply the new surface key when emitting the package. A fresh asset with no matching visible mesh needs a placed preview model using the same interface. Do not silently preview with another declaration.
4. Save the graph, generated bytecode and binding records, include the two path payloads in the native shader database and mount the staged bundle. Verify every expected state in the staged data, each external handle, the material and variation references and all texture chunks. Reopen the project from source and compare the bindings. The game bundle alone does not reconstruct the graph.
5. In game compare single and instanced draws, no probe and probe, near and far levels, depth and shadows, and both banner variations. Check that changing one slot leaves the source surface intact. Repeat with a skinned cutout, including a transparent texel in the shadow pass. Confirm that invalid custom code leaves the last working shader active and that cancellation, level unload and device recreation release the preview. Finally load the built content with the editor closed.
