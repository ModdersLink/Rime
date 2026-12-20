# Native terrain in Battlefield 3

Project and preview contract (MapEditor `docs/workspace/projects.md`) · Material editor (MapEditor `docs/workspace/materials.md`) · Shader recovery (MapEditor `docs/workspace/materials.md#complete-reconstruction`)

Treat terrain as a level resource. A level can have no terrain. The game paths examined here expect one active terrain when present. Its surface can have many painted layers. Build the edited native resources and chunks into the mod. Keep brush history in the editor for recovery and undo. Roads belong to a separate tool.

This chapter describes asset research, followed by proposed editing capabilities. It does not claim an edited level has loaded in game. Rime paths start in the Rime-dev checkout.

## What owns the ground

1. Resolve the loaded level's `TerrainEntityData.TerrainAsset` reference by partition and instance. The entity schema points to `TerrainData`. Use the actual asset name and effective resource variant in the current mount. A blanket search for files under a folder named Terrain will find unrelated meshes and miss real dependencies.
2. TerrainEntity binds the `Terrain` resource. TerrainLoader reads the name of its streaming tree. In the samples the root payload is just a terminated name. Replacing the root file alone would leave the terrain unchanged.
3. ClientTerrainEntity creates a visual entity from the same asset. VisualTerrainEntity appends `.Visual`. That resource supplies its own streaming tree and decal references. Compare the tree identities before presenting one editable surface. Follow references to the level shader database, texture and mesh resources as well.
4. Client and server install global world queries through their respective `s_singleton`. VisualTerrainWPR::update takes the first visual terrain. Creating another entity would leave rendering and queries able to select different ground. This is a runtime constraint. It does not prove a file cannot contain additional dormant entities.

Keep the terrain tool unavailable when the level has no resolved terrain. Distinguish a missing asset, an unsupported layout and a level with no terrain. Do not treat an ordinary mesh as sculptable ground. If a level resolves multiple candidates, inspect the active entity and report the conflict before writing.

### What the shipped data shows

RimeREPL read the installed game's base Data directory, without Update packages. It listed the resource entries in all 54 bundles identified by the three level superbundles. Each main bundle contained `Terrain`, `TerrainStreamingTree`, `VisualTerrain` and `TerrainDecals`. No other listed bundle contained another set. The entity reference was matched to the terrain partition, and the root payload, its tree and its visual resource were read. These are sample counts, not format limits.

| Level | Entity partition under level | Visual layers | Surface draw records | Scatter types | Height tiles inline / streamed | Color tree |
| --- | --- | ---: | ---: | ---: | ---: | --- |
| Caspian Border, MP_007 | `mp_007/layer2_terrain` | 10 | 184 | 23 | 1 / 420 | Yes |
| Operation Metro, MP_Subway | `mp_subway/layer0_default` | 9 | 154 | 26 | 1 / 98 | No |
| Grand Bazaar, MP_001 | `mp_001/layer0_default` | 7 | 128 | 5 | 30 / 0 | No |

Height counts include nodes carrying samples. Metro also has 10 disabled nodes and Bazaar has 11. The draw counts include texture generation and direct surface records. They are not counts of unique shaders or layer combinations.

A separate search covered the existing Rime `bf3-ebx-json-with-update/levels` export under `mp_*` and `xp*_*` directories. All 24 discovered terrain entities were in different level directories. All 24 resolved to distinct terrain assets by both identifiers. Some paths differ substantially from the level name. For example, `xp3_alborz` uses `levels/mp_whitepeak/terrain/terrain`. This export cannot establish that every shipped mode or patch was present.

**Implication for mode support.** Keep mode overrides for buildings, spawns and objectives. Treat terrain edits as level-wide while the level owns one terrain. A mode-dependent replacement would require a verified resource selection before both client and server load the level, plus correct selection after mode changes. The sampled bundles supply no such mechanism. Do not offer stacked mode terrains or serialize mode-specific brush playback.

## What a layer means

The streaming tree loader reads typed raster trees, then the node and chunk references that feed them. A raster is a spatial grid of samples. Each tree can have its own tile sizes, borders, coverage and subdivision. A quadtree divides a square into four children as detail increases. Only height, mask and color participate in the streamable tree group. A paint layer is one indexed visual layer whose coverage is stored in the mask tree.

| Data | Actual consumer | What an edit must preserve |
| --- | --- | --- |
| Heightfield | Terrain patches, Havok ground, world height queries and scatter placement | Elevation, neighboring borders, coarser levels, bounds, visibility data and physics sampling |
| Layer masks | Texture generation, direct terrain shading and scatter mask generation | Indexed layer, weighted coverage, full and partial subtiles, hierarchy and legal overlap combinations |
| Optional color tree | Terrain shading | Color tiles, format, coverage, borders and atlas coordinates. Preserve absence when absent |
| Material tree | Ground material queries and ray hits | Discrete indices into the level material pair table and its fallback |
| Destruction depth | Crater painting | Per-sample depth factor and its own resolution and coverage |
| Visual resource | Renderer and scattering system | Layer order, shader methods, levels, atlas settings and each layer's scattering rules |
| Decal resource | Projected and direct geometry, including visible water | Geometry groups and materials. Water physics has a separate owner |

### Height and collision

HeightfieldTree reads unsigned 16-bit heights and converts them to metres using `worldSizeY / 65535`. Derive the number of intervals on an axis as `nodeSamplesPerSide - 2 * borderWidth - 1`. Divide that by the node width in metres to obtain samples per metre. All sampled heights use 133 samples per side, a two-sample border and 128 interior intervals. Root width varies. The coarsest tile on Caspian spans 8192 m and the sampled Metro root spans 1024 m. Use the finest available tile at the cursor. Warn when the requested brush detail is finer than the stored grid.

HavokEntityFactory builds a sampled heightfield using the physics resolution and crop. HavokHeightField queries the terrain height tree. No separate cooked ground collision mesh was identified. Check ray hits between samples as well as direct height queries. The physics grid, triangle interpolation and rendered detail can differ. Disabled or pruned render patches do not establish holes in collision. A heightfield gives one elevation per horizontal point. Treat overhangs and tunnel interiors as separate geometry unless a distinct supported mechanism is established.

### Visual masks, surface shaders and color

VisualTerrainLoader loads the default surface, layer order, virtual texturing flags, scatter settings and combination draw database. TerrainMaskTree holds subtiles by layer index, bounds, coverage flags and high resolution occupancy. Full subtiles can use white without a stored per-sample payload. Partial subtiles upload one byte per sample. The sampled mask tiles have 66 samples per side. Painting the edge of a previously full layer can allocate data and change the chunk length.

TerrainLayerCombinationDrawDatabase walks records in order. The first entry containing every requested index wins. Preserve ordering, including when a larger combination matches first. A method selects passes by detail level. A pass has its own mask indices. The visual layer list, the combination's layer set and the masks consumed by a particular pass are different lists.

For example, Bazaar's `MP001_Terrain__0MD_1MD_2MD_3MD_5MD__3d__0` direct pass at level 6 declares masks 1, 2, 3 and 5. The shader name alone would suggest an extra mask. An existing DirectX 11 inspection resolved this shader in `levels/mp_001/mp_001/shaderdb` at solution 3282. Derive texture assignments and blend behavior from actual shader bindings. A layer may drive several inputs. There is no general basis for normalizing every painted channel to sum to one.

TerrainTextureGenerator renders texture passes and decals into cached surface tiles. TerrainBuildJob selects direct patch shaders. A missing combination can skip texture generation and leave the direct path without a valid record. Validate new overlaps at every affected detail level before applying the paint. Check scattering methods separately. VisualTerrain also supplies the optional global color texture with a neutral fallback. Preserve the native color data independently of painted layer weights.

The release MapEditor `WebUI/src/script/modules/TerrainMaterial.ts` preview uses physical material indices and assigns textures by order. Its own comment identifies that palette as a guess. Bazaar has eight physical table entries and seven visual layers. Use the engine renderer and the actual masks to preview and sample the surface.

### Scatter, physical surfaces and destruction

MeshScatteringTree generates mask and scale textures. Its output channel order maps back to layer types. Placement samples masks, heights and normals. Inspect mesh, variation, density and density lock, threshold range, jitter, scale, rotation, orientation, wind, shadows and spawn levels. A Caspian layer has several scatter types. Bazaar's layer 1 references `levels/mp_013/scattermeshes/mp013_scatterrocks01_fixed_Mesh` with density 0.2. A terrain paint change can therefore affect the visible rocks. This path does not establish a collidable object per rock. Use ordinary placements for individually selectable physical objects.

TerrainMaterialTree resolves table entries against the level material grid with a background fallback. Samples are discrete table indices. Several entries can target the same pair. Preserve the indices when another sample still refers to them. The sampled material tiles have 256 samples per side. Inspect the resolved material at a point and compare it with a ray hit. TerrainPhysicsEntity::finalizeRayCast uses X and Z. Its positional `partMaterial` overload passes components 0 and 1. Check both paths before relying on them to agree.

DestructionDepthTree supplies a separate raster. HeightfieldDecalPainter scales crater depth by the sample divided by 15. The sampled trees have 133 samples per side. Bazaar used 0 and 15. Caspian and Metro used every value from 0 through 15. Zero suppresses crater lowering. A value of 15 permits the full computed depth for that impact. The material interaction, damage and existing deformation also matter. The live sculpt brush bypasses this factor. Simulate an impact separately from editing the mask, and reset the impact before saving.

TerrainDecals includes texture, direct and water geometry. Water physics comes from a distinct water entity and shape. Lowering a bank can expose existing water. It does not create a lake. Display intersections and link to the responsible asset. Preserve unrelated decal and water geometry. Treat roads and their generation as separate even when their output touches the terrain.

## Native regeneration

Use a RimeREPL session. MapEditor owns project edits and undo. Rime's common terrain library should carry the editable samples, layer identities, coverage, scatter rules and references. `RimeLib.Terrain.Frostbite2_0` owns the binary representation and its derived data. Regenerate on the original tile layout first. A blank world or a resized heightfield would also require authoring tree coverage, subdivision, streaming budgets and physics limits.

### Existing evidence and gaps

- `round_trip_terrain` reported 3/3 byte-identical for each base main bundle. The command checks the visual, decal and streaming tree resources in these cases. It does not rebuild the root name or external tile payloads. `check_visual_terrain` changed a scatter density, re-read it and reported an isolated change on each map. These changes were not packaged or run.
- `TerrainHeightfieldReader.WriteHeightfield` accepts replacements matching the length of an existing node's embedded data. `HeightfieldTree.Serialize` retains its old bounds, min/max and occluder grids. This cannot generate the streamed tiles on Caspian or correctly rebuild derived data on Bazaar. `dump_terrain_nodes` calls the level `depth` while `ReplaceTerrainHeightsCommand` expects `level`. Translate explicitly.
- `HeightfieldTree.cs` derives `SamplesPerMeter` from `DensityMapNodeSamplesPerSidePot`. The dumps returned zero throughout the samples. The engine's root values are 0.015625 samples/m on Caspian and 0.125 on the other two maps. `PhysicsCropWidth` is a signed integer in the engine and a floating-point field in Rime. The observed -1 sentinel reads as a floating-point NaN. Correct the field type and the spacing calculation before exposing either as an editable property. Byte equality can hide both problems.
- `TerrainSurfaceReader.cs` reads inline and streamed heights and masks. It can substitute coarser coverage for missing tiles and account for color bytes without exposing color samples. Missing required input must stop regeneration. `dump_terrain_nodes` does not contain every streamed mask tile. Use the actual mounted chunks.
- `VisualTerrainReader.cs` can write existing layer flags, scattering records and shader references. Its exported draw list flattens the methods and contains masked indices. Expose the enclosing combination keys, method coverage, scatter channels and pass settings before editing combinations. The sampled game stores these in `.Visual`. A shader name only works when matching solutions and resources exist.
- The material and destruction rasters use run-length encoding with per-row sizes. All dumped material nodes in the samples reported exact sample re-encoding. This says nothing about a modified palette or a resized tree. Color sample editing, changing the set of mask subtiles and writing mixed streamed chunks need additional work.

### Build sequence

1. Resolve the saved level, source versions, resource variants and chunks. Verify that every required source tile can be decoded without fallback. Take the project revision's edited samples and rules. Keep independent snapshots of changed regions for undo. Existing recorded brush operations can be evaluated against the exact saved base during migration. Do not apply a brush twice to an already modified tile.
2. Apply height changes on the authoritative grid. The live editor sums radial deltas against a baseline and quantizes after accumulation. Match sample positions, falloff, clamping and rounding. Propagate affected borders across neighbors and derive coarser representations. Rebuild min/max stacks, bounding boxes and occluder grids. Runtime conservative expansion and lowering of old visibility data do not establish the original offline filtering or occluder construction algorithm. Test both raising and lowering at boundaries.
3. For painted weights, regenerate affected mask samples, borders, full flags, subtile presence, occupancy at coarser levels, layer sets and tile counts. Verify every combination and shader use. Preserve optional color tiles or recompress changed ones using the actual header format. Encode surface indices and depth rows independently. Preserve other rasters when their inputs did not change.
4. Serialize resident data and streamed payloads. Match TerrainStreamingTree::getRasterTreeNodesRecursive and the per-tree readers. The engine processes height data first, masks next and color last. A node may own its detailed chunk or share the next level of its parent. The stack visits children in reverse order. Honor the actual flags and traversal. Recompute sizes, affected chunk references, tree offsets and persistence metadata, including dedicated server requirements.
5. Write the related native resources into the mod and include any new shader, texture or mesh dependencies. Keep existing identities where required by the game and avoid changing unrelated uses of shared chunks. Reopen through the mounted result and check that all affected references select the new content. If the target cannot be rebuilt, identify the missing writer or data and keep the last successful output. Never substitute startup brush scripts.
6. Verify on a fresh game and dedicated server with the editor absent. Inspect the changed area near and far, cross tile boundaries, stream it out and back, switch modes and rejoin. Compare visible elevation with vehicle contact and ray hits, check surface effects, vegetation and projectile craters. Confirm stock content outside the affected area. An untouched binary round trip alone does not qualify a writer.

### Rebuilding an existing heightfield

On the installed base data without the update overlay, the check covered the first six qualifying parents in tree order on Caspian and Metro and all five on Bazaar. A qualifying parent had four children that were leaves with data. It read the persistent samples and extracted 57 referenced chunks with RimeREPL from `win32/mpchunks`. The 17 parent groups gave these results. Counts include samples on shared boundaries more than once.

- All 287,300 parent versus child comparisons matched exactly at coincident positions. Use every second fine sample for the parent inside these quadrants. An averaging filter would change the surface.
- All 45,220 sibling border comparisons matched, including the shared edge and two samples on each side. Compute a world sample once and copy it to every affected tile. Updating only the tile containing the cursor leaves stale neighbor data.
- In the streamed Caspian and Metro examples, all 4,080 leaf min/max pairs matched the extrema of their inclusive grid rectangles. All 1,020 parent pairs matched the union of the corresponding child ranges. The Bazaar JSON dump exposed inline heights without these ancillary arrays, so these pair counts exclude Bazaar.

For the sampled layout, index the 133-wide tile from the lower border at offset 2. For each interior child sample at even coordinates `x,z` from 0 through 128, write the parent at `64 * childX + x / 2` and `64 * childZ + z / 2` before adding the parent border. Here `childX` and `childZ` are the quadrant bits from the node’s coordinates. At min/max level `d`, divide the tile into `2^d` cells per axis. Include the last sample of each cell when measuring extrema. Use the native offsets. Update internal ranges from detailed children, since the parent samples can miss a peak. Keep untouched byte ranges intact. Check sparse and disabled neighbors, different resolutions and outer edges separately before extending this rule to those cases.

The stored occluder grids do not match subsampled heights. TerrainOccluderJob builds visibility geometry with its own offset. For edits on an existing tree, first evaluate a conservative approach modeled on `HeightfieldTree::updateOccluderGridStack`. Preserve original values for raised areas. Lower all vertices of potentially affected occluder cells by the maximum downward displacement over their support, clamping at zero. Include adjacent cells and ancestors. Recompute from the original grid and cumulative edited elevation each time. This can reduce culling efficiency. Compare against occlusion disabled from both sides of a lowered ridge and measure the cost. The offline generator for a new tree remains unknown.

### A measured streaming example

The main Caspian bundle alone did not resolve the sampled tile chunks. Mounting `win32/mpchunks` supplied them. All three sampled headers specified min/max depth 4 and occluder depth 5. Their arrays contain 16-bit values. Each min/max level stores pairs on a square grid. The occluder grid has an extra point per axis. The heights occupy 35,378 bytes, the min/max stack 340 and the occluder stack 816. Derive these sizes from each header. A fixed skip would misread another layout.

The extracted chunks are `8fa40e14-cf90-c24e-b872-9b43bcb1e4fb` at 36,534 bytes and `0214e5ca-cfb0-b75a-a32d-a1ac17d42d91` at 146,136 bytes. The latter splits into four height records with no remainder. Adjacent edges in the reverse child order agreed on all 133 samples on each shared edge. This checks record spacing and relative orientation on a height-only example. Mixed payloads still need independent readback after editing.

To repeat the resource checks, use an empty output directory, mount the base game, select it and run these RimeREPL commands. Keep dumps outside installed game folders.

```text
mount_sb win32/mpchunks false
mount_sb win32/levels/mp_007/mp_007 false
mount_bundle win32/levels/mp_007/mp_007
list_sb_bundles win32/levels/mp_007/mp_007
list_bundle_resources win32/levels/mp_007/mp_007
dump_partition_json levels/mp_007/mp_007/layer2_terrain entity.json
dump_partition_json levels/mp_007/terrain/mp_007 asset.json
dump_resource levels/mp_007/terrain/mp_007 root.bin
dump_resource levels/mp_007/terrain/mp_007.streamingtree tree.bin
dump_terrain_nodes levels/mp_007/terrain/mp_007.streamingtree nodes.json
dump_visual_terrain levels/mp_007/terrain/mp_007.visual visual.json
check_visual_terrain levels/mp_007/terrain/mp_007.visual check.json
round_trip_terrain
dump_chunk 0214e5ca-cfb0-b75a-a32d-a1ac17d42d91 children.bin
```

### What a playable build writes

`build_level_bundle` accepts an optional `terrain` object with the level, source folder and ordered `edits.strokes`. It decodes the stock streaming tree, applies the edits in memory and encodes the result at the stock finest level. Imported heightmaps come from the source folder. The export commands are independent of a playable build. Each node gets one lod0 chunk and no lod1 chunk, and only the root is persistent for the client.

Three engine facts shape the output:

- Compartment keeps the first resource of a name and drops later ones without a log line. The tree therefore goes in its own bundle, `<superbundle>_terrain`, which `ProjectLevel` loads before the level bundle. The project bundle stays after the level bundle.
- A dedicated server counts every node with `persistentDedicatedServer` as persistent and keeps them all in its heightfield atlas. HeightfieldTreeAtlasData has room for 16 pages, and HeightfieldTree::reinitialize writes past the array when a tree needs more. The encoder doubles the resource atlas side until the pages fit. Uniform Caspian has 5,461 nodes and needs a 4,096 side (7 pages).
- BF3 has no terrain holes. BF3 terrain reads no hole data, so a converted BF4 hole becomes ground at zero with flat occluder grids. Nothing writes or reads a hole footer.
