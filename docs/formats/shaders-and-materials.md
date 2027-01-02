# Surface shaders and materials

Rime builds Windows Battlefield 3 mesh surfaces from a template in the target level, except [reticles](#build-a-reticle). The Direct3D renderer can use the result without MapEditor. A graph changes the color pixel programs. Rime regenerates every pixel program that it ships. An unchanged program of the game stays in the files of the game when the superbundle [refers to it](Frostbite2_0/bundles.md#resources-that-are-put-together-from-pieces).

For a new asset, start with [supported inputs](#what-the-authoring-tools-implement), then [build and inspect the surface](#build-and-inspect-a-surface). For an installed asset, first check [what the editor can recover](#what-the-editor-can-recover). Global screen, compute and post-process programs in `systems/shaderprogramdb` use a different loader and binding model. Exclude them from the mesh material picker.

- [Materials and textures](materials.md) specifies how to find the actual editable values, build a new material, create a texture and save the object partitions.
- [Shader database](shader-database.md) specifies the byte layout, record construction, references, hashes and Rime writer.
- The [worked shader](#worked-shader-from-graph-to-game) connects these writers to [the mesh exporter](meshes-and-collisions.md).

## What the authoring tools implement

Choose a slot and an edit scope before changing the graph. MapEditor stores the graph under `editor.graphs[materialId]`. Renaming a slot preserves its identifier. The saved form and migration from earlier slots are documented in MapEditor’s `docs/workspace/materials.md#saved-material-graphs`.

A typed graph ends at one Surface node. Rime’s `AssetEditor.Apply` includes only the nodes that Surface depends on in the slot expression (`MaterialExpression.Reached`). `MaterialExpressionSource` in `RimeLib.Shader/Authoring` defines the node catalog. Rime generates the shader code.

The palette has the operations that `list_material_nodes` writes. Surface takes only `diffuse`. Parameter, VertexColor, Time and the other Surface inputs are listed as unavailable with Rime's reason. A Custom node receives `float4 Color` and `float2 UV` and must return a `float4`. Its code cannot use branches, loops or resource reads. For example, this function body darkens alternate stripes along the first texture axis.

```hlsl
float stripe = step(0.5, frac(UV.x * 8.0));
return float4(Color.rgb * lerp(0.35, 1.0, stripe), Color.a);
```

The current writer produces opaque diffuse output in the deferred geometry pass. Alpha cannot cut holes. Normal and roughness inputs and translucent surfaces are design targets.

| Slot choice | What Rime builds |
| --- | --- |
| Plain | A private surface that draws the instance color |
| Blender texture without a graph | A private surface that samples `Diffuse` |
| Graph | A private surface with a white instance multiplier so the graph applies color once |
| Existing surface via `surface/<slot>` | The named surface after checking the mesh declarations. This option rejects a texture or graph on the slot. |

A private surface uses the lowercase name `<asset name>/materials/<slot identifier>`. Asset and slot keys determine the identifier. Live preview can replace the program after a graph edit without recreating the mesh. Use `generate_surface` to edit installed programs through the same regeneration process.

### Build and inspect a surface

Mount the target in a persistent RimeREPL session on Linux or Windows. Choose `build_shaders` for live edits to the private surfaces’ complete shader database. Choose `build_asset` for the whole asset, including material partitions and textures. Both take an [input document](../asset-requests.md) and an output directory. Both write `build.json` beside their outputs.

In this example, replace the game root and use the ID printed by `mount_game`. Prepare `request.json` with the target level, game mode and bundles in `target`. Include the mesh declarations from the loaded base mesh for `build_shaders`.

```text
mount_game "<game root>" Frostbite2_0 false
select_game <id that mount_game printed>
mount_sb win32/globals false
mount_sb win32/levels/mp_subway/mp_subway false
mount_bundle win32/levels/mp_subway/mp_subway
build_shaders request.json out
```

### Check template selection

`SurfaceCodec.Build` in `RimeLib.Shader.Frostbite2_0` copies the states of a template surface in the target bundles. `AssetPartitions.cs` in `RimeLib.Toolkit.Frostbite2_0` names one template per mesh kind as a BF3 profile.

The build report records the template, the bundle that supplied it and the reason. The row counts below are for the listed declaration on MP_Subway and on MP_001, per render path.

| Geometry | Template surface | Surface key | Declaration | Rows per path |
|---|---|---|---|---|
| Rigid | `Weapons/Shaders/WeaponPresetNoCamo3P` | `0x79a7b4cb` | `0xc83353e0` | 6 |
| Skinned | `shaders/Root/CharacterRoot` | `0xf9c069e6` | `0x56576ebb` | 12 |
| Composite | `Objects/Shaders/PropPreset_Metal` | `0xdddf648f` | `0xa839d484` | 12 |

The codec selects the template states for each declaration of the mesh on both render paths. It refuses a declaration whose bone elements do not fit its skinning, and a template that cannot draw every state.

Each copied state keeps the template's vertex permutation, geometry declaration, skinning, instancing and lighting state. It gets the new surface key and a recomputed state hash. Depth states keep their programs.

### Build a reticle

A reticle needs no template. `SurfaceCodec.Reticle.cs` makes its database from new records and compiles its programs from HLSL, for Direct3D 10.1 (`4_1`) and 11 (`5_0`). It is transparent and has no light. Its color is five times `Color`, and the red channel of `Diffuse` is how solid a texel is. The texture has no `SrgbGamma` flag, so a value of 128 is half solid. In a thermal view (`FLIRData.w`) it is three times as solid and has the fixed color `0.1, 0, 0.1`, like the reticles of the game. The view shows that as bright yellow. It fades with distance like the other transparent surfaces of the level.

The game asks for four states of a reticle on each render path: with and without a light probe, for a single draw and for instances.

| Input | Register | Contents |
|---|---|---|
| Single draw | `b0` | The function `WorldMatrix`: four rows |
| Instances | `b0` | The function `DxVectorBufferOffsets`: `x` is the first vector of the draw, `y` is the number of vectors of each instance |
| Instances | `t0` | The vectors of the instances. The three rows of the world transform come last, after the four vectors of the light probe if the state has one |
| View | `b2` | `c15` to `c18`: rows of the view projection with the camera at the origin. `c20`: the place of the camera. `c21`: distance where the fade starts, distance where it ends, and how much it takes away at most |
| Material and view | `b1`, `t1`, `s0` | `Color`, `FLIRData`, `Diffuse` and its sampler |

### Take the reticle out of a scope

A scope of the game has its reticle in the mesh that it shows while the soldier aims, on two surfaces. `weapons/shaders/scope_hud_preset` draws only marks. `weapons/shaders/scope_hud` also draws the dark edge of the lens, from the vertex colors: it is as dark as `alpha * (1 - red)`. Marks in the same subset are white or have no alpha.

`AssetPartitions.ScopeWithoutReticle` copies the mesh asset with its name and gives it another `NameHash`. The game finds the geometry by the name and the materials by the hash, so the scope of one weapon can change while the others stay. The new asset and its row in a mesh variation database refer to the materials of the game, except for the two surfaces:

| Surface | Material of the copy |
|---|---|
| `scope_hud_preset` | The surface of the game with `OpacityMod` and `OpacityModENVG` at 0, so the marks are invisible |
| `scope_hud` | A surface of Rime's own, built like a reticle. It draws black by the vertex color and reads no texture. `FLIRData.w` hides it in a thermal view, as in the game |

### Regenerate the color programs

1. `MaterialExpressionLowering` in `RimeLib.Shader/Authoring` converts the expression to program nodes. For a Custom node, `HlslCompiler` (vkd3d-shader 2.2) compiles the code in process. Rime recovers the result as nodes.
2. Rime appends `Color` to the constant buffer that holds the stage’s other parameters. It replaces the diffuse sample’s color channels with the expression multiplied by `Color`.
3. The other material textures supply fixed values. The normal map supplies a flat normal, the specular map contributes nothing and the remaining textures supply white.
4. `GraphRegeneration` compiles the changed graph to bytecode. `PixelRegeneration` regenerates the remaining pixel programs of the database when the superbundle does not refer to the game.

`ShaderDatabaseMerger` copies the new surfaces and referenced pools into a new database. The codec rereads the result and checks the surfaces and every solution’s state hash. The [material writer](materials.md#current-authoring-writer) supplies the bindings. The managed `ImageImport` in `RimeLib.Texture/Images` decodes embedded Portable Network Graphics (PNG) images.

### Diagnose a failed build

A failure stops publication. Use the reported code to choose what to inspect.

| Code | Check |
| --- | --- |
| `shader_compile` | Read the Custom node and line in the compiler diagnostic. |
| `invalid_expression`, `shader_generation` | Check whether the program can accept the expression. |
| `template_missing`, `template_ambiguous`, `template_invalid` | Check that the selected bundles supply one usable template. |
| `readback_failed` | Inspect the serialized surfaces and solution state hashes. |

`inspect_shader` reads the solutions, bindings and programs of an existing surface in the mounted databases. It never writes a database. `list_material_nodes` writes the palette described in the graph editor (MapEditor `docs/workspace/materials.md#palette`). These build checks do not verify final pixels. Confirm lighting, skinning and depth in a running game before accepting a new template.

## What the editor can recover

The `ShaderGraph` schema defines `ShaderGraph` as a `SurfaceShaderBaseAsset` with `MaxSubMaterialCount` and `GammaCorrectionEnable`. The inherited name selects the compiled surface. The file also defines enums for authoring concepts.

This partition has no list of operations, edges or original source code. The shader database stores compiled stage permutations, which are versions of a program for specific draw conditions. A solution connects a draw state to its stage permutations and constants.

When opening a material, identify the originating partition, instance, mesh slot, variation, shader path and the mounted database that supplies each solution. Show where the visible value came from.

For an existing shader, require complete reconstruction (MapEditor `docs/workspace/materials.md#complete-reconstruction`) before enabling shader or parameter edits.

| Operation | Editable data | Saved change |
|---|---|---|
| Edit material | Existing exposed values and supported textures | Material and affected variation records |
| Make independent | A private copy assigned to the selected scope | New identifiers and changed incoming references |
| Edit compiled shader | Fully recovered graph, bindings and state | Rebuild affected programs and binding records for the selected uses |
| Edit graph | Nodes and code with matching saved source | Recompile affected programs and bindings |
| Create shader | New graph with a compatible pass and vertex interface | New named surface, database entries and material |

For a compiled-only surface recover the program and show its actual inputs, bindings, defaults, signatures, active state and known consumers.

A missing parameter name can be displayed as a hexadecimal handle. A material parameter serialized by name needs a name that hashes to the handle. Never infer the program from a list of constants.

A failed import shows the diagnostic and preserves the active program. **Create shader** starts a separate asset. It never silently substitutes a neutral surface for an existing material.

## Worked shader from graph to game

This worked example illustrates the layout recovered from installed base game data. It describes a proposed compiler output. The worked example uses `Tint` and `Pattern` as example parameter names. The current writer exposes `Color` and `Diffuse` in the native material records.

Take a graph that multiplies a `Pattern` texture sample by a `Tint` color and sets a constant specular of 0.16, with a new `ShaderGraph.Name=models/banner/ink` and the rigid declaration `0xc83353e0` from the [mesh example](meshes-and-collisions.md).

Use an opaque, object-scaled draw with no skinning, no vertex fragment and no light map. A light probe is allowed. The following example retains the renderer's vertex processing and depth pass. All material calculations in the color pass are authored by the new graph.

### Derive the interface from installed data

Look up surface key `0x79a7b4cb` in each installed database path. Filter its solutions by the declaration and compare the entire state.

The selected records have surface type 0, flags 2, no Boolean parameters and no geometry shader. The original streaming entries are `Diffuse` and `Specular`, both with coordinate type 1, vertex usage 33 and factor 1. This is a source of compatible vertex, depth and lighting interfaces. Leave the source records unchanged.

#### Inspect the stage container

Prefer compiler reflection. To reproduce the manual inspection of these Direct3D bytecode containers, follow the recorded offsets.

1. Check the `DXBC` signature. Read the chunk count at byte 28 and the array of 32-bit offsets at 32.
2. At each offset, read a four-byte tag, a payload length and the payload. `RDEF` describes resources. `SHDR` or `SHEX` contains the program.
3. For the sampled `ISGN` and `OSGN` signatures, read the count and header size. Each 24-byte entry stores the semantic string offset relative to the chunk payload, semantic index, system value, component type, register, mask byte, read/write mask byte and padding.
4. Stop at the entry count. The remaining bytes include strings. Check the entry size separately for other signature variants.

#### Match the packed inputs

The declaration holds six logical attributes. The actual input elements on vertex permutation 1190 in path 1 are four `TEXCOORD` elements with format 10, input slot zero, byte offsets 0, 8, 16 and 24. They read four groups of four half floats. Position and sign share the first group. Both texture coordinates share the last.

The vertex program transforms position, transforms and normalizes the normal and passes the first texture coordinates through. The pixel shader consumes the **output** of that program. Writing one vertex semantic per logical attribute would give the wrong input layout here.

Choose the following rows by state. The numbers in the two path columns are source solution, vertex permutation and pixel permutation, in that order. The last column gives the computed new state hash for `models/banner/ink`.

Path 1 is `Dx10Plus` and path 3 is `Dx11`. The inspected color pixel programs use shader models 4.1 and 5.0 respectively. Compile `ps_4_1` and `ps_5_0`. Determine the target from each original stage on other paths.

| Draw | Path 1 | Path 3 | New hash |
|---|---|---|---|
| Geometry buffer, single, probe | 345 / 1190 / 1238 | 410 / 973 / 1619 | `02000b0085caca94` |
| Geometry buffer, single, no probe | 1523 / 1190 / 527 | 1803 / 973 / 1775 | `0100030085caca94` |
| Depth, buffer instances | 2145 / 154 / 1472 | 2560 / 533 / 421 | `0100030084d3c89d` |
| Geometry buffer, buffer instances, probe | 5565 / 636 / 2183 | 6600 / 541 / 775 | `02000b0085d3ca9d` |
| Geometry buffer, buffer instances, no probe | 5935 / 720 / 1398 | 7039 / 1294 / 340 | `0100030085d3ca9d` |
| Depth, single | 6521 / 507 / 913 | 7732 / 690 / 1156 | `0100030084cac894` |

For the single draw without a probe, the original hash is `010003008a4b14a4`. Replacing the surface key with `0x80cd2ca1` produces the following state bytes.

```text
a12ccd80 00000000 e05333c8 03010000 00000000 00000000 00000100 00000000
```

The inspection recalculated 6,923 hashes on one path and 8,211 on the other. None of the new hashes in the example appeared in the original set. Surface keys can repeat across paths. Pool indices are local to one path.

These rows cover this declaration, technique zero, mode 3 (deferred layout 0) or 2 (depth), geometry space 1, skinning 0, instancing 0 or 9, lighting 0 or 1 and sample count 1.

They do not cover a different depth-only vertex declaration. If the mesh supplies one, include its separate surface and solutions. Recheck the state list when changing lighting, level of detail, pass, instancing or render path. Checking a single non-instanced draw would miss the probe inputs below.

### Generate the pixel program

Compile the following High-Level Shader Language (HLSL) program with `PROBE` and `BUFFER_INSTANCES` set to 0 or 1 for the chosen row. The four geometry buffer targets store intermediate attributes for deferred lighting. Writing display color to the first target would overwrite the normal.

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

The input adapters and output packing follow the observed arithmetic. The output masks, dot products and immediate values were decoded in path 1, and the input signatures and instruction sequences compared on path 3.

The original program takes the square root of the tinted diffuse and of the sampled specular texture's green channel. The graph replaces that source with a scalar and guards the square root against negative values.

Target 0 alpha and the constant lanes of target 2 belong to this particular profile. No general relationship between these lanes and arbitrary metallic, skin or translucent shaders follows from this example.

With no probe, input normal (0,0,1), unit tint and a linear white sample, expect target 0 equal to (0.5,0.5,1,0.5) and target 1 approximately (1,1,1,0.4) before render target quantization.

Compare all four targets and the lit result. In the probe case, use the same probe coefficients for a single and an instanced draw. Their lighting should agree.

### Construct the stage and material records

#### Preserve compatible stage records

Compile the color rows. Copy the original vertex permutation references, input layouts and vertex constants. Keep the opaque depth programs, solution flags, blend mode, alpha reference and geometry sentinel.

Give each new pixel permutation a fresh globally unique identifier (GUID), the compiled bytes and the instruction count from reflection. Preserve the identifier across unchanged rebuilds. Allocate a new record when shared content changes.

#### Reserve the texture slots

Leave `t0` free. `DxShaderDispatcher` binds the instancing buffer there for both vertex and pixel stages. Each stage has 32 resource views and 16 samplers in the state cache. Assign the first external texture to `t1` and sampler to `s0`. Exclude reserved texture-function slots before assigning more.

Copy sampler descriptor zero from the original pass to retain its wrap and filter choices. `DxShaderConstants::createStates` applies the user’s anisotropy and mip bias.

#### Select the source blocks

Resolve blocks by contents in another database. These indices apply to the inspected paths. Both use texture function block zero.

| Draw | Permutation constants | Constant functions on path 1 | Constant functions on path 3 | Source pixel pass |
| --- | --- | --- | --- | --- |
| Single with probe | 94 | 6 | 5 | 418 |
| Other color draws | 1269 | 4 (empty) | 1 (empty) | 889 |

For a single probe draw, functions 13, 14, 15, 16 write red, green, blue and occlusion vectors to `b0` registers 0 through 3. See `ShaderFunctionConstant` for the source fields.

#### Build a new pixel pass constant block

Both source blocks hold `DiffuseDarkening` at `b1`, two external textures and a sampler. Replace the external arrays.

1. Add `Tint` with handle `0x7c73c1c2`, array size 1, size 3, required false and default (1,1,1,0).
2. For the single probe draw, preserve `ConstantCount=5`, `ValueConstantsStart=4` and external index 5. For the other block use 1, 0 and 1 respectively. The dispatcher writes external values sequentially to `b1`, so both first vectors start at byte zero.
3. Add `Pattern` with handle `0x959dcc2d`, index 1, type 0 (two-dimensional) and required false. Keep the sampler at index zero.
4. Recalculate the offsets even for an edited block. Without literal vectors or internal textures, the five offsets are 64, 64, 64, 124 and 164. The arrays end at 228. The padded block occupies 240 bytes.

A missing optional texture falls back to white. A missing required texture skips the bind and can leave an earlier texture in the slot. Report this error before preview.

#### Check register limits

At `b1`, allocate one `float4` per exposed vector in array order. A scalar uses x. Vectors use consecutive components. Arrays occupy consecutive whole vectors. `applyExternalValueConstants` advances by `arraySize`.

Check the sum against current settings. The `ShaderSystemSettings` defaults allow 64 pixel and 32 vertex external vectors, plus 92 pixel and 256 vertex function vectors. Reserve `b2` for the view. Keep literal writes outside function outputs. `applyConstants` chooses pass literals when present and permutation literals otherwise.

#### Register the new surface

1. Set the surface hash on every state, including unchanged depth programs. Compute both checksums and append each solution with its state.
2. Install the new indices in one surface entry per path. Use type 0, flags 2, no Boolean parameters and no internal streaming textures.
3. Add one external streaming entry (`Pattern`, `0x959dcc2d`, 1, 33, 1.0). It selects the first texture coordinate set and its mesh ratio. Adjust the factor for tiled coordinates. Keep the same interface across paths.
4. Follow [materials](materials.md) to build the `ShaderGraph` partition, `MeshMaterial` and database row. Bind the actual texture asset to `Pattern` and set `Tint` in the vector list. Copy the full effective texture list to the variation row because it can replace the inline list.
5. Save the graph, selected profile, new identities, target variant and stable mappings in the local project.

## Adapting the graph to other draws

The expression is written onto a template's recovered pixel programs, so a different draw needs a template whose programs have that interface (`AssetPartitions`).

To choose one, start with a working surface for that mesh, record its visible and depth state tuples and inspect the stages of each. Compare the vertex program's actual operations on the source attributes with its output signature.

A semantic such as `TEXCOORD0` can carry a normal, a texture coordinate or lighting data. The signature alone gives the register type and number.

### Skinned cutout with a normal texture

Installed surface `0x894b741b` uses declaration `0x56576ebb` and linear four-bone skinning. Its solution header starts `03 01 00 00` and its surface type is `OpaqueAlphaTest`. The rigid banner pixel interface reads the wrong channels for it.

Check each reachable state even when several share program bytes.

| Path 1 draw | Solutions |
| --- | --- |
| Single | 30 and 4963 |
| Buffer | 119 and 1752 |
| Depth | 1294 and 6050 |

The second solution in each color pair uses a probe. On path 3, color states support sample counts 1, 2 and 4. Solutions 39, 7085 and 3985 all use vertex 702 and pixel 248.

In the color pass, the first three `TEXCOORD` vectors hold the tangent-to-world basis rows. The next vector’s xy holds the texture coordinate. Single probe draws keep coefficients in `b0`. Instanced probe draws prepend four probe vectors, moving the rows to 4, 5 and 6 and the coordinate to 7.

The color program samples `Color` at `t1` with `s0` and discards alpha below 0.4. The depth program samples the same texture at `TEXCOORD0.xy` and returns alpha in all four lanes of `SV_Target0`.

For sample q from `Normal` at `t3`, compute `xy = 2 * float2(q.r * q.a, q.g) - 1` and `z = sqrt(max(1 - dot(xy,xy), 0))`. Dot the resulting vector with each row and normalize it.

- Pack target 0 as in the rigid example.
- In target 1, store square roots of red, green and blue. Use the square root of `Specular` red from `t2` multiplied by the external scalar for the remaining channel.
- Initialize every lane of target 2 to zero. Only the probe writes x.
- Store encoded lighting in target 3.

For transparency or decals, use the mesh subset category, target signature and blend state of the corresponding forward or decal solution. Changing the type on an opaque geometry-buffer template leaves the wrong draw interface.

## Build and verification sequence

Use these checks for the proposed graph workflow. A successful readback alone cannot establish that the edited draw looks correct.

### Establish the baseline

Read the selected original database into Rime, expand the material and variation records, and show the actual state selected by the renderer. Resolve once with no edits. A mismatch in handles, variant or active solution must be explained before saving.

### Check isolated changes

Change a single existing vector. Rebuild the private parameter block and compare the selected and unselected variations. Change one texture and verify streaming and color space. Confirm the old block becomes active again on cancel.

### Preview both paths

Build the banner graph for both paths. Associate the candidate with a compatible live surface for preview. The live lookup still uses the preview surface's original key. Apply the new surface key when emitting the package.

A fresh asset with no matching visible mesh needs a placed preview model using the same interface. Do not silently preview with another declaration.

### Verify the saved package

Save the graph, generated bytecode and binding records, include the two path payloads in the native shader database and mount the staged bundle. Verify every expected state in the staged data, each external handle, the material and variation references and all texture chunks.

Reopen the project from source and compare the bindings. The game bundle alone does not reconstruct the graph.

### Check the rendered result

In game compare single and instanced draws, no probe and probe, near and far levels, depth and shadows, and both banner variations.

Check that changing one slot leaves the source surface intact.

Repeat with a skinned cutout, including a transparent texel in the shadow pass. Confirm that invalid custom code leaves the last working shader active and that cancellation, level unload and device recreation release the preview.

Finally load the built content with the editor closed.
