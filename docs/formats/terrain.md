# Native terrain in Battlefield 3

Edit terrain at level scope. The sampled Battlefield 3 (BF3) game paths use one active terrain when present. A terrain can have several painted layers. A level can also have no terrain. Keep roads in a separate tool and brush history in the editor for recovery and undo.

For a build, start with [the current writer](#what-a-playable-build-writes) and the [command reference](../repl-commands.md). For a missing layer, trace [ownership](#what-owns-the-ground) and [the layer data](#what-a-layer-means).

The [regeneration procedure](#native-regeneration) describes proposed editing and verification work. The sample checks did not demonstrate a modified level running in game.

Rime source paths start at the checkout root. The related MapEditor references are listed below.

- Project and preview contract in MapEditor `docs/workspace/projects.md`
- Material editor in MapEditor `docs/workspace/materials.md`
- Shader recovery in MapEditor `docs/workspace/materials.md#complete-reconstruction`

## What owns the ground

Enable terrain tools only after resolving the level's terrain. Report a missing asset, an unsupported layout and a level without terrain as separate cases. Ordinary meshes do not provide sculptable ground. If several candidates resolve, inspect the active entity and report the conflict before writing.

1. Follow `TerrainEntityData.TerrainAsset` from the loaded level to `TerrainData` by partition and instance. Use the actual asset name and effective variant in the current mount. A folder search for Terrain misses dependencies and includes unrelated meshes.
2. Follow the `Terrain` resource bound by TerrainEntity. TerrainLoader reads the streaming tree name from it. The sampled roots contain only a terminated name, so replacing the root alone leaves the surface unchanged.
3. Trace ClientTerrainEntity to the visual entity on the same asset. VisualTerrainEntity appends `.Visual`. Read that resource's streaming tree and decal references. Compare the tree identities before presenting one editable surface. Follow the level shader database, texture and mesh references too.
4. Confirm which terrain the runtime selects. Client and server install global world queries through their respective `s_singleton`. VisualTerrainWPR::update selects the first visual terrain. Adding an entity could make rendering and queries select different surfaces. The file may still contain dormant entities.

### What the shipped data shows

RimeREPL inspected the installed base Data directory without Update packages. The three level superbundles identified 54 bundles. Each main bundle contained `Terrain`, `TerrainStreamingTree`, `VisualTerrain` and `TerrainDecals`. No other listed bundle held another set.

The check matched the entity reference to the terrain partition and read the root payload, tree and visual resource. The table reports sample counts. The format may permit other counts.

| Level | Entity partition under level | Visual layers | Surface draw records | Scatter types | Height tiles inline / streamed | Color tree |
| --- | --- | ---: | ---: | ---: | ---: | --- |
| Caspian Border, MP_007 | `mp_007/layer2_terrain` | 10 | 184 | 23 | 1 / 420 | Yes |
| Operation Metro, MP_Subway | `mp_subway/layer0_default` | 9 | 154 | 26 | 1 / 98 | No |
| Grand Bazaar, MP_001 | `mp_001/layer0_default` | 7 | 128 | 5 | 30 / 0 | No |

Height counts cover only nodes with samples. Metro has another 10 disabled nodes and Bazaar has 11. Draw counts include texture generation and direct surface records. Several draws can share a shader or layer combination.

A separate search of `mp_*` and `xp*_*` under Rime's `bf3-ebx-json-with-update/levels` export found 24 terrain entities in different level directories. Both identifiers resolved all 24 to distinct terrain assets. Asset names can differ from level names. For example, `xp3_alborz` uses `levels/mp_whitepeak/terrain/terrain`. The export may omit modes or patches.

### Decide whether a mode can override terrain

Keep mode overrides for buildings, spawns and objectives. Apply terrain edits across the level while it owns one terrain.

A mode-specific replacement would need to select the correct resource before client and server load the level and again after each mode change. The sampled bundles showed no such mechanism. Avoid stacked mode terrains and mode-specific brush playback.

## What a layer means

A paint layer is an indexed visual layer. Its coverage lives in the mask tree. A raster is a spatial grid of samples. Each raster tree can use different tile sizes, borders, coverage and subdivision. A quadtree divides each square into four children as detail increases.

The streaming tree loader reads typed raster trees before the node and chunk references that supply them. Only height, mask and color belong to the streamable group. Check the consumer of each kind of data before editing it.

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

Use the finest available tile at the cursor. Warn when the brush requests more detail than the grid can store.

1. Convert the unsigned 16-bit HeightfieldTree value to metres using `worldSizeY / 65535`.
2. Calculate the interior intervals per axis as `nodeSamplesPerSide - 2 * borderWidth - 1`.
3. Divide the interval count by the node width in metres to obtain samples per metre.

All sampled height tiles had 133 samples per side, a two-sample border and 128 interior intervals. The coarsest Caspian tile spans 8192 m. The sampled Metro root spans 1024 m.

HavokEntityFactory builds a sampled heightfield with the physics resolution and crop. HavokHeightField queries the height tree. The inspection found no separate cooked ground collision mesh.

Compare direct height queries with ray hits between samples. Physics resolution, triangle interpolation and rendered detail can differ. Disabled or pruned render patches do not imply collision holes. A heightfield gives one elevation per horizontal point. Model overhangs and tunnel interiors as separate geometry unless another supported mechanism is established.

#### Rooms below the ground

Everything below the surface of the heightfield is solid. A soldier who stands there is pushed out along the slope at up to 30 m/s and dies of `SoldierCollision`. The levels of BF3 with tunnels (Operation Metro, Damavand Peak) therefore have the ground below the tunnel's floor, and the rock above it is a mesh. In BF4 the ground may be above a room.

The ground that is drawn and the ground that collides are two resources. `<terrain>` (type `Terrain`) holds the name of the streaming tree that the server and the client's physics read, and `<terrain>.visual` names the one that is drawn. In the game's levels both are the same tree, but they do not have to be.

`make_room_under_ground` gives a converted terrain a second tree for the physics:

1. [`GroundRooms`](../../RimeLib.Terrain/Resources/GroundRooms.cs) looks for the rooms: the floors that soldiers spawn on below the ground or get to through a hole in it, and all floors they can go on to from there. A place with neither has no way in.
2. The samples over these floors, and a soldier's width beside them, go one metre below the floor.
3. Collision without a thickness takes the place of the surface above, with the same triangles and materials. A hole stays open.

Craters do not change the ground that collides on such a level, as the client digs them only into the ground it draws.

### Visual masks, surface shaders and color

VisualTerrainLoader supplies the default surface, layer order, virtual texturing flags, scatter settings and combination draw database. TerrainMaskTree tracks each subtile's layer index, bounds, coverage flags and high-resolution occupancy.

A full subtile can use white without storing individual samples. A partial subtile uploads one byte per sample. The sampled mask tiles had 66 samples per side. Painting the edge of a full layer may therefore allocate a new payload and change the chunk length.

Preserve the order of TerrainLayerCombinationDrawDatabase. The first entry that contains every requested index wins, even if it includes extra layers. A method selects passes by detail level. Distinguish the ordered visual layers, the combination's layer set and the mask indices consumed by each pass.

For example, the level 6 direct pass of Bazaar's `MP001_Terrain__0MD_1MD_2MD_3MD_5MD__3d__0` declares masks 1, 2, 3 and 5. The shader name suggests an extra mask. A DirectX 11 inspection resolved solution 3282 in `levels/mp_001/mp_001/shaderdb`.

Read actual shader bindings to determine texture assignments and blending. One layer can drive several inputs. Normalizing every paint channel to sum to one lacks a general basis.

Before painting an overlap, check every affected detail level. TerrainTextureGenerator renders texture passes and decals into cached tiles. TerrainBuildJob selects direct patch shaders. A missing combination can skip texture generation and leave the direct path without a valid record.

Check scattering methods separately. VisualTerrain can supply a global color texture with a neutral fallback. Preserve its native color data independently of painted weights.

Use the engine renderer and actual masks for preview and sampling. The release MapEditor preview in `WebUI/src/script/modules/TerrainMaterial.ts` assigns textures by order using physical material indices. Its comment describes the palette as a guess. Bazaar has eight physical table entries but seven visual layers.

### Scatter, physical surfaces and destruction

MeshScatteringTree generates mask and scale textures. Map its output channels back to layer types in order. Placement samples masks, heights and normals. Inspect mesh, variation, density and density lock, threshold range, jitter, scale, rotation, orientation, wind, shadows and spawn levels.

One Caspian layer has several scatter types. Bazaar's layer 1 references `levels/mp_013/scattermeshes/mp013_scatterrocks01_fixed_Mesh` at density 0.2. Painting can change visible rocks. This path does not establish collision per rock. Use ordinary placements for individually selectable physical objects.

#### Check the physical material

TerrainMaterialTree resolves discrete table indices against the level material grid with a background fallback. Several entries can target the same pair. Keep an index while any sample still references it. Sampled tiles had 256 samples per side.

Compare the material at a point with a ray hit. TerrainPhysicsEntity::finalizeRayCast uses X and Z, while the positional `partMaterial` overload passes components 0 and 1. Check both paths before assuming they agree.

#### Test crater depth independently

HeightfieldDecalPainter multiplies crater depth by the DestructionDepthTree sample divided by 15. Zero suppresses lowering and 15 permits the full computed depth for that impact. Material interaction, damage and existing deformation also affect the result.

The sampled rasters had 133 samples per side. Bazaar used 0 and 15. Caspian and Metro used every value from 0 through 15. The live sculpt brush bypasses this factor. Simulate an impact separately from mask editing and reset it before saving.

#### Preserve decals and water

TerrainDecals carries texture, direct and water geometry. A separate water entity and shape provide water physics. Lowering a bank can expose existing water without creating a lake. Display intersections and link to the responsible asset. Preserve unrelated decal and water geometry. Keep road generation separate even where its output touches terrain.

## What a playable build writes

Pass the level, source folder and ordered `edits.strokes` in the optional `terrain` object of `build_level_bundle`. Place imported heightmaps in the source folder. The export commands run independently of this build.

Rime decodes the stock streaming tree, applies strokes in memory and encodes the result at the stock finest level. Each node gets one lod0 chunk and no lod1 chunk. Only the root persists on the client.

Check the following constraints before packaging a replacement.

- **Tiles in a bundle.** The bundles of 12 stock maps hold 20 to 109 tiles, most of them coarse. `mpchunks` has them too. The client loads these with the bundle and keeps them at any distance, so its physics knows the ground far away. It loads the other tiles by distance. An edited tile that replaces one from a bundle therefore goes into `<superbundle>_terrain` and into the superbundle. A new map has no tiles in a bundle, like the other stock maps.
- **Load order.** Compartment silently discards later resources with the same name. `ProjectLevel` loads the separate `<superbundle>_terrain` bundle first so its tree wins. The level bundle follows, then the project bundle.
- **Server atlas.** The dedicated server retains every node marked `persistentDedicatedServer` in its heightfield atlas. HeightfieldTreeAtlasData holds 16 pages. HeightfieldTree::reinitialize writes beyond the array if the tree exceeds that limit. The encoder doubles the resource atlas side until the pages fit. Uniform Caspian needs a 4,096 side for 5,461 nodes (7 pages).
- **Holes.** BF3 reads no terrain hole data. A converted Battlefield 4 (BF4) hole becomes ground at zero with flat occluder grids. No reader or writer handles a hole footer.

## Native regeneration

The following design preserves an existing tile layout. A blank world or resized heightfield would also need new coverage, subdivision, streaming budgets and physics limits. Divide responsibility by the data each tool owns.

- MapEditor stores the project edits and undo history.
- Rime's common terrain library should represent editable samples, layer identities, coverage, scatter rules and references.
- `RimeLib.Terrain.Frostbite2_0` handles native representation and derived data. Run the build in a RimeREPL session.

### Existing evidence and gaps

The checks below exercised individual readers and writers during format research. The level writer uses a different path.

#### Resource checks

For each base main bundle, `round_trip_terrain` reported 3/3 byte-identical resources. It checked the visual, decal and streaming tree resources. It did not rebuild the root name or external tile payloads.

On each map, `check_visual_terrain` changed one scatter density, read it back and reported an isolated change. The checks did not package or run those edits.

#### Embedded heights and spacing

`TerrainHeightfieldReader.WriteHeightfield` accepts replacement data only at the existing embedded node length. `HeightfieldTree.Serialize` retains old bounds, min/max and occluder grids. This path cannot generate Caspian's streamed tiles or rebuild Bazaar's derived data correctly.

Translate the `depth` field from `dump_terrain_nodes` to the `level` field expected by `ReplaceTerrainHeightsCommand`.
Byte equality can hide two interpretation errors. Correct both before exposing these values for editing.

- `HeightfieldTree.cs` derives `SamplesPerMeter` from `DensityMapNodeSamplesPerSidePot`. All sampled dumps returned zero. The engine's root values are 0.015625 samples/m on Caspian and 0.125 on the other two maps.
- The engine reads `PhysicsCropWidth` as a signed integer. Rime reads a floating-point field, which turns the observed -1 sentinel into a floating-point NaN.

#### Streamed data and visual records

Use the mounted chunks. `dump_terrain_nodes` omits some streamed mask tiles. `TerrainSurfaceReader.cs` reads inline and streamed heights and masks. It can substitute coarser coverage for missing tiles and account for color bytes without exposing color samples. Stop regeneration if required input is missing.
`VisualTerrainReader.cs` can write existing layer flags, scattering records and shader references. Its exported draw list flattens methods and contains masked indices. Before allowing combination edits, expose the enclosing combination keys, method coverage, scatter channels and pass settings from the sampled game's `.Visual`.

Check that every shader name has matching solutions and resources.
Material and destruction rasters use run-length encoding with per-row sizes. All dumped material nodes reproduced their samples exactly. The check did not cover modified palettes or resized trees. Color sample edits, mask subtile changes and mixed streamed chunk writes still need work.

### Build sequence

Use this procedure to evaluate an editor that preserves the source layout. Complete the source checks before changing samples.

#### Validate the source tiles

1. Resolve the saved level, source versions, resource variants and chunks. Decode each required tile without fallback.

2. Read the edited samples and rules from the project revision. Keep independent snapshots of changed regions for undo.

3. During migration, evaluate recorded brush operations against the exact saved base. Skip any operation already applied to the tile.

#### Rebuild heights and bounds

1. Accumulate radial deltas against the baseline on the authoritative grid. Match the live editor's sample positions, falloff, clamping and rounding. Quantize after accumulation.
2. Propagate affected borders to neighbors. Derive coarser levels, then rebuild min/max stacks, bounding boxes and occluder grids.
3. Test both raising and lowering at boundaries. Runtime conservative expansion and lowering of old visibility data do not establish how the offline generator filters heights or constructs occluders.

#### Recompute mask coverage

Regenerate the affected mask samples and borders. Recalculate full flags, subtile presence, coarser occupancy, layer sets and tile counts. Check every combination and shader use.

Keep optional color tiles intact unless they changed. Recompress edited tiles in the format specified by the header. Encode surface indices separately from depth rows.

Leave rasters with unchanged inputs intact.

#### Serialize in engine order

Follow TerrainStreamingTree::getRasterTreeNodesRecursive and the individual tree readers for both resident data and streamed payloads.

Write height data first, masks second and color last.

Check whether each node owns its detailed chunk or shares the next level of its parent. Follow the flags and use the stack to visit children in reverse order. Recalculate sizes, affected chunk references, tree offsets and persistence metadata for both client and dedicated server.

#### Check the mounted output

1. Write the native resources into the mod with any new shader, texture or mesh dependencies.

2. Preserve identifiers required by the game. Check that shared chunk changes leave unrelated uses intact.

3. Reopen the result through the mount. Follow each affected reference and confirm it selects the replacement.

If the build cannot reproduce the target, report the missing data or writer. Keep the last successful output. Startup brush scripts cannot substitute for a native build.

#### Test the client and server

Start a fresh game and dedicated server without the editor. A byte-identical round trip of untouched content cannot establish that the writer handles edits.

- Inspect the changed area near and far. Cross tile boundaries, stream the area out and back, switch modes and rejoin.
- Compare visible elevation with vehicle contact and ray hits. Check surface effects, vegetation and projectile craters.
- Confirm that content outside the affected area still matches the stock level.

### Rebuilding an existing heightfield

The installed base data check excluded the update overlay. A parent qualified if all four children were leaves with data. The check sampled the first six qualifying parents in tree order on each of Caspian and Metro, and all five on Bazaar.

RimeREPL extracted 57 referenced chunks from `win32/mpchunks`. The comparison used these chunks and persistent samples across 17 parent groups. Counts include repeated samples on shared boundaries.

- All 287,300 comparisons between parents and children matched at coincident positions. Use every second fine sample in these quadrants. Averaging changes the surface.
- All 45,220 sibling border comparisons matched across the shared edge and two samples on either side. Compute each world sample once and copy it to every affected tile. Updating only the tile under the cursor leaves stale neighbors.
- For streamed Caspian and Metro tiles, all 4,080 leaf min/max pairs matched the extrema of their inclusive grid rectangles. All 1,020 parent pairs matched the union of child ranges. Bazaar's JSON dump included inline heights without these arrays, so the pair counts exclude Bazaar.

#### Reconstruct sampled parent tiles

1. Index the 133-wide tile from the lower border at offset 2. Visit interior child samples at even `x,z` coordinates from 0 through 128.
2. Take `childX` and `childZ` from the quadrant bits of the node coordinates. Write the parent at `64 * childX + x / 2` and `64 * childZ + z / 2`, then account for the parent border.
3. At min/max level `d`, divide each axis into `2^d` cells. Include the last sample of each cell when measuring extrema. Use native offsets and leave untouched byte ranges intact.
4. Update internal ranges from detailed children. The parent samples can miss a peak.

Check sparse or disabled neighbors, different resolutions and outer edges separately before applying these rules to them.

#### Evaluate an occluder update for existing trees

Stored occluder grids differ from subsampled heights. TerrainOccluderJob builds visibility geometry with its own offset. The offline generator for a new tree remains unknown.

For an existing tree, test this conservative approach based on `HeightfieldTree::updateOccluderGridStack`.

1. Start each update from the original grid and cumulative edited elevation. Keep original values in raised areas.
2. Include adjacent cells and ancestors. For each potentially affected cell, lower every occluder vertex by the maximum downward displacement over its support. Clamp at zero.
3. Compare views from both sides of a lowered ridge with occlusion disabled as the baseline. Measure the cost because conservative lowering can reduce culling efficiency.

### A measured streaming example

Mount `win32/mpchunks` to resolve the sampled Caspian tiles. The main bundle alone lacked the chunks. Derive sizes from the header each time. A fixed skip can misread other layouts.

All three sampled headers specified min/max depth 4 and occluder depth 5. Both arrays stored 16-bit values. Each min/max level stored pairs on a square grid. The occluder grid had one extra point per axis. Heights occupied 35,378 bytes, the min/max stack 340 and the occluder stack 816.

The extraction produced two chunks.

- `8fa40e14-cf90-c24e-b872-9b43bcb1e4fb` contained 36,534 bytes.
- `0214e5ca-cfb0-b75a-a32d-a1ac17d42d91` contained 146,136 bytes and split into four height records without a remainder.

In reverse child order, all 133 samples matched on each shared edge. This checks spacing and relative orientation for height-only records. Read back mixed payloads independently after editing.

#### Repeat the resource checks

Work in an empty output directory outside installed game folders. Mount and select the base game, then run these RimeREPL commands.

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
