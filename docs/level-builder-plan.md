# Level builder plan

Use a level recipe to describe which bundles to ship and which assets they need. The builder resolves references, derives indexes and writes a superbundle. A change to a game mode can also change the main bundle. For example, a mesh in a sub-world may need a new shader solution in the main database.

The design goal is to start with an empty level that loads and add one bundle at a time. The measurements below cover shipped Battlefield 3 (BF3) and Battlefield 4 (BF4) levels. They measure two different things.

- **Analysis coverage.** `analyze_level` accounted for every item in every bundle of `mp_subway` and `mp_siege` (0 unexplained items). BF4 required [two reader fixes](#bf4). A known leftover counts as explained.
- **Rebuild coverage.** A recipe can explain a missing item without knowing how to generate it. Compare the rebuilt partitions and indexes with the originals. Neither this comparison nor a byte-identical clone proves the level loads.

To build a BF4 level for BF3, see [Port a level](port-level.md) instead.

Start with [the builder design](#builder-design) and the [sample recipes](#recipe-results). For a mismatch, check [bundle dependencies](#cross-bundle-effects), [registries](#registry-rules-for-bf3), [mesh variation databases](#mesh-variation-databases), [shader selection](#how-the-shader-database-is-filled) or [material grids](#material-grid). The [remaining work](#phases) separates proposed features from current behavior.

## Builder design

### Level recipe

The [current command](../RimeLib.Cmd/Commands/Base/BuildLevelCommand.cs) reads a JSON file in Base. Start with [the Subway recipe](recipes/mp_subway.json) for BF3 or [the Siege recipe](recipes/mp_siege.json) for BF4. Set `game` to an existing mount ID and choose an output directory outside the installation. Keep one mount for the target engine because the command starts `build_sb` without an explicit target ID.

The proposed recipe describes a name, an empty or cloned base, a tree of bundles, game mode inclusion, user interface (UI) and settings bundles. Authors specify roots, templates and imported files. The goal is to derive the rest. The current command processes the listed bundles in order. It does not construct an empty level for you.

### Pipeline (`build_level <recipe>`)

In the [command reference](repl-commands.md), find the syntax for each step. The builder calls these commands internally and stops on a failed step.

1. Open a superbundle. Expand shared superbundles into their bundles. Keep walked dependencies separate so their references remain visible.
2. For each bundle, add dependencies and expand templates. Resolve root partitions and their dependencies (the closure). Hoist selected types into the receiving bundle.
3. Derive the requested mesh variation database, shader data, registry and material grid. Collect the shaders used by earlier bundles before building the main database.
4. Compare the bundle with its installed counterpart. Build the bundle, then write the superbundle after the last bundle. Output can use content-addressable storage (CAS) or inline data.

The full design also calls for mutually exclusive game mode scenarios, automatic sub-world references and inclusion settings in `LevelData`, derived `SubWorldData`, and checks for unresolved references, duplicate registrations, missing shader solutions and superbundle chunks. Run `analyze_level` again after changing a rule. Investigate every unexplained item.

Keep game-specific derivation behind engine interfaces. For example, BF4 uses separate network registry partitions where BF3 uses a `RegistryContainer`.

### Existing building blocks

- Resolve dependencies with `reference_existing_partition` and its `AssetReferenceScanner`. Set dependency and scenario bundles first. Use `hoist_content` for selected shared content.
- Compare installed data with `derive_registry`, `derive_mesh_variation_db` and `analyze_level`. Build with `derive_registry_container` and `build_mesh_variation_db`. The older `generate_registry_container` uses different rules. BF3 also has `emit_subworld_registry`.
- For manual entry selection, use `mesh_variation_db_add_all` or `mesh_variation_db_add_entry` (called `mvdb_add_all` and `mvdb_add_entry` in the original plan).
- Use `collect_drawn_shaders`, `build_shader_database`, `add_shader_textures` and `resolve_shader_textures` for shader dependencies. `build_material_grid` takes grid selections. See [material collection](#material-grid) for the separate analysis of mesh, Havok and terrain inputs.

### Templates

Use a template to select roots from the mounted game each time a recipe runs. This lets a selection follow patches. For example, “all weapons” would query weapon blueprints and unlocks. “xp4 soldiers” would select soldier assets in XP4 superbundles. Resolve and deduplicate the results like explicit roots.

A bundle's `templates` in a recipe are such queries: primary instance types (a trailing `*` matches a
prefix), optionally limited to some superbundles and name prefixes. Each partition they find is a
root.

Run `find_partitions <types> [superbundles] [prefixes] [destination]` in the REPL to preview the query. Separate values in each filter with commas. Use `-` for either optional filter to accept any value while supplying later arguments. The command prints each matching partition name followed by the total count. If you supply `destination`, it also writes the names to that file, one per line, without the count.

The type
comes from the partition's EBX metadata, so a query over all of BF4 (80000 partitions) takes
seconds: every `SoldierWeaponUnlockAsset` is 316 partitions, those in `win32/xp4weapons` 6, and in
BF3 those under `weapons/` 182. Example: `{"types": ["SoldierWeaponUnlockAsset"], "prefixes":
["weapons/"]}` gives a BF3 game mode bundle every weapon unlock and whatever of their closure its
dependencies don't carry.

## Recipe results

Compare these results with the shipped bundles, keeping generated indexes separate from cloned manifests.

### Measured on `mp_subway` (BF3)

The [Subway recipe](recipes/mp_subway.json) builds the 11 game mode and sub-world bundles first, then the main bundle with its shader database.

| Output | Match with installed content |
| --- | --- |
| Game mode bundles compared with the retail main bundle | 6 of 11 exact. The others lacked one or two partitions and added none. `rush` had 1541 of 1542. |
| Main partitions | 10087 of 10096, no extras |
| Mesh variation entries | 1023 of 1025 |
| Shaders | 639 of 640, all included solutions identical |

The recipe names roots such as UI assets and weapon mesh variation databases. It moves the `UI*`, `VeniceUI*`, `EffectBlueprint` and `ShaderGraph` partitions reached by game modes into the main bundle. The level carries its own in-game UI flow, so it has no dependency on `win32/ui`.

Derive the bundle's mesh variation database before collecting textures for each mesh. Collecting from every retail database includes the camouflage textures of every level.

The recipe missed two meshes listed only in the retail mesh variation database, the scattering shader and texture used by one of those meshes, and five frontend visual environment textures.

### Measured on `mp_siege` (BF4)

The [Siege recipe](recipes/mp_siege.json) builds 18 sub-world bundles, parents first, followed by the main bundle and its shader database. Each bundle depends on the UI bundles and its ancestors. From `mp_siege`, the tree passes through `content` and `gen4_content`, then `gameplay`, then `conquest`, `rush`, `deathmatch` or `obliteration`, then individual game modes. Modes outside `deathmatch` also use `all_gamemodes_except_dm`.

| Output | Match with installed content |
| --- | --- |
| All 19 bundles | 23243 of 23622 partitions, 6 extras |
| `content` and `gen4_content` | 5212 of 5216 and 3153 of 3158 |
| Small sub-worlds | Exact |
| Large game modes | 52 to 55 missing. `conquestlarge0` had 1515 of 1570. |
| `dm_objects` | 73 of 108 |
| Main bundle | 2032 of 2059 partitions, 5 extras |
| Main shader database | 528 of 551 shaders, all included solutions identical |
| Main mesh variation database | All 33 entries plus one |

### Compare CAS clones and recipe builds

BF4 builds are CAS, like retail. A bundle's content mounted from the game's cas bundles keeps the
entry it came from (sha1, sizes, and for patched content the patch type, base and delta), and the
manifest copies it as a reference into the game's catalogs. Generated partitions and resources are
stored inline as codec blocks (zlib), as the game stores them. A bundle without chunks has no
`chunks` or `chunkMeta` list, and its sizes are the bytes it reads from cas: `dbxTotalSize` those of
its resources and chunks (a ranged chunk counts its range), `totalSize` those and its EBX.
Measured: cloning all 26 `mp_siege` bundles gives the 24 manifests of retail's patch superbundle
byte for byte, and `verify_superbundle` reads back all 40627 objects identical to the game's. The
recipe builds as CAS in 8:42: 39395 references and 36 inline entries, and read back, everything
equals the game's except the regenerated indexes and the 6 extra partitions.

BF3's cas output, checked the same way: cloning all 20 `mp_subway` bundles gives the 20 manifests
of retail's patch superbundle byte for byte, and reads back 32018 of 32018 objects identical to the
game's. That needed the builder to list each bundle's `dbx` entries (the editor's text form of its
EBX, which the game's catalogs do not hold, so they are copied as mounted), to list a chunk's range
exactly when its meta names a first mip, and to leave out `chunks` and `chunkMeta` for a bundle
without chunks. `totalSize` is the sum of the ebx, res, chunk and dbx sizes.

### Which BF4 dependencies can the builder omit?

Omit content only when the dependency supplies it at load time. The Siege sample illustrates these cases.

- `win32/globals`, `warsawmppersistence`, and of the weapons only the common bundles
  (`weaponsbundlecommon`, `weaponsbundlemp`, `xpNweaponsbundlemp`). The per-weapon `_bpb` bundles
  load one at a time, so content the level reaches directly ships with it.
- `win32/mpcharacter` is loaded but not self-contained (`walkedSuperbundles`): its partitions are
  left out, but what they reference ships with the level (`mpsoldier`'s blood and swimming effects).
- `win32/mpvehicles` is not a dependency: the commander's vehicles (quadbike, jet ski) ship whole in
  each game mode bundle.
- `win32/ui` is not a dependency either: the game modes carry the in-game UI they reach.
- Chunk superbundles (`win32/loc/*`, `mpchunks`) carry their chunks outside any bundle. The closure
  doesn't copy those (7000 voice-over chunks for `mp_siege`).
- No mesh variation database or network registry for a bundle without entries, and the main
  bundle ships every shader its database names, those only sub-worlds draw with included (438).

### Remaining BF4 recipe differences

- In every large game mode: about 45 jet and helicopter weapon partitions (AA-10 and AS-14
  projectiles, countermeasure flares, missile trails, their sounds) that only blueprint bundles of
  vehicles the game mode doesn't name carry. Retail ships them. No rule for that is known yet.
  Counting the content two or more named blueprint bundles share adds about 700 partitions retail
  doesn't ship.
- In every large game mode: 7 UI textures and font styles that the level's UI bundles also carry,
  and 4 that `gen4_content` also carries (a blood decal texture, a flag's ambient sound). Retail
  ships these twice.
- Main bundle: the 27 shaders the database holds that no content uses (terrain decal shaders
  such as road marks and tire tracks, electric cables) and the textures only they bind.

## Shipped bundle layout in BF3

The following measurements cover `mp_subway`. A root is an item the engine can reach without following a reference.

| Bundle kind | Example | Root the engine starts from | Holds |
|---|---|---|---|
| Main bundle | `mp_subway` | `LevelData` partition named like the bundle | Level geometry, terrain, Enlighten, the level `RegistryContainer`, the only shader database, weapon mesh variation databases, and content the game modes need (see below) |
| Sub-world (game mode, team, common) | `rush`, `teams_large`, `common` | `SubWorldData` partition named like the bundle | Its own `RegistryContainer` and `meshvariationdb_win32` |
| UI bundles | `mp_subway_uiplaying`, `..._uiendofround` | none | SWF movies and textures used by the main bundle's UI and the game modes |
| Settings / config | `mp_subway_settings_win32`, `..._gameconfiglight_win32`, `..._loading_music` | their own entry points (1-4 each) | Profile options, dog tags, level descriptions, game tips |

`LevelData` lists every sub-world as a `SubWorldReferenceObjectData` (bundle name plus a
`SubWorldInclusionSetting` deciding which game modes load it).

### Main bundle coverage

The main bundle contains 18152 items.

| Main bundle covered by | Items |
|---|---|
| Closure of `LevelData` | 17101 |
| Mesh variation databases, found by name (the level's and 204 `weapon_shaderstateassets/*`) | 282 |
| Entry points only other levels import (leftovers, see below) | 13 |
| Entry points nothing in the game imports | 313 |
| Supplied for sub-worlds (in a game mode's closure, not the main bundle's own) | 443 |
| Unexplained | 0 |

Run `mount_game ... true` before checking which partitions import an entry point. Inspect every mounted partition's import table. An importer in a shared superbundle would load the item with that superbundle. Neither sampled game had such an importer for these items.

Items imported only by other levels remain unused here. Examples in `mp_subway` include 7 shaders, an effect and a sound wave.

Each sub-world gets 97-99 % of its content from `SubWorldData`, plus its mesh variation database. The rest serves the main bundle. UI bundles supply the main bundle's UI and the game modes. Every bundle had 0 unexplained items.

## BF4

The `mp_siege` sample (26 bundles, 20018 distinct items) differs from BF3 in these ways.

- The sub-worlds `content` (11221 items) and `gen4_content` (6981) hold the level's objects. The main bundle (2429) mostly supplies terrain, sound, effects and the shader database. Game modes such as `conquestlarge0` and `rushlarge0` have about 2000 items each.
- Each bundle uses a `<bundle>_networkregistry_win32` partition (`NetworkRegistryAsset`) and its own `meshvariationdb_win32`. BF4 has no `RegistryContainer`.
- EBX uses a resource identifier (`ResourceRef`) for lookup by ID.

The main bundle had 2293 items from the closure of `LevelData` and 88 from its mesh variation database and network registry. Another 42 entry points had no importers. These included terrain chunks and assets, the ANT state and 5 borrowed textures. The analysis found 3 leftovers and 0 unexplained items. Every other bundle also had 0 unexplained items.

Two BF4 reader defects affected earlier measurements.

- Disabling the partition GUID index broke all cross-partition references (#51).
- The EBX reader populated only the first instance in each run of the same type (#52). Of 160 voice-over dialog clips, 159 appeared to have no takes. Import tables listed 2400 level partitions that no parsed field referenced. Use `analyze_level` to find import entries missing from the parsed references.

## The rules

Apply the rules for the target game. The cross-bundle examples use BF3.

### Cross-bundle effects

| When a bundle gets | The builder also has to |
|---|---|
| A mesh | add its entry to *that* bundle's mesh variation database |
| A mesh whose shader the level lacks | add the shader to the **main** bundle's shader database, with a solution for each way it is drawn (see [How the shader database is filled](#how-the-shader-database-is-filled)) |
| Textures a main-database shader binds | ship them where the shader's users are. Retail keeps them in the game mode bundles |
| A networked entity, blueprint, asset or reference object | list it in that sub-world's `RegistryContainer`. Sub-world registries **also list main-bundle content** they use: `rush`'s `AssetRegistry` has 1077 own entries plus 1568 from the main bundle |
| A mesh whose geometry is in the main bundle | still list it in the sub-world's mesh variation database (`rush`: 420 own meshes plus 573 main-bundle meshes) |
| A new sub-world | add a `SubWorldReferenceObjectData` and its inclusion setting to the main `LevelData` |
| Anything an always-loaded parent bundle already has | leave it out. Registering it twice can freeze the client (two mesh variation registrations do) |
| Content only game modes need | may live in the main bundle: 109 `SoldierWeaponUnlockAsset`, 100 `ValueUnlockAsset`, UI graphs and combat-area assets, shaders and effects |

### Registry rules for BF3

`analyze_registry <partition> <destination> [registry_partition]` compares a registry with the closure of its level partition,
instance by instance, and searches for the property that decides whether an instance is listed.
`derive_registry <partition> [destination] [registry_partition]` builds the registries from the closure with the rules below
(`IRegistryRules`, per engine) and compares them with the shipped ones entry by entry.

Start at the level partition’s primary instance. Follow references to instances. Reaching one instance does not generally include the entire partition. For example, `carrier_nongroupable_autogen`, a flattened carrier prefab, borrows sequence tracks without registering the carrier blueprint.

If the walk reaches a partition’s primary instance, include the whole partition. This catches loose reference objects in destruction prefabs, such as the debris clusters in `parisfacade_02_s1024_destruction`. Exclude the registries themselves and values held by `InterfaceDescriptorData`, including the container variations in `LevelData` interface defaults.

Apply the following rules to the instances you reach.

- `EntityRegistry` includes all networked weapons, controllables (vehicles and soldiers), projectiles except bullets, vehicle projectiles, pickups, bangers and vegetation trees. Include synced bool, sequence and transform instances, event syncs, objectives, capture points, map markers, combat areas, game interactions, life and ticket counters, pre-round, round-over and coop lobby entities. Include debris clusters only when `ClientSideOnly` is false.
- `AssetRegistry` includes every unlock, object variation and soldier customization. Include a skinned mesh only if an unlock points to it through `UnlockAsset.LinkedTo` or the `BaseAsset` of a `BlueprintAndVariationPair` there.
- `BlueprintRegistry` includes blueprints with `NeedNetworkId`. Also include prefabs without that flag, especially world parts, if they directly contain a listed object, contain `SoldierTestEntityData` or start a `ModelAnimationEntityData` through an interface event. Building collapses qualify. Cloth animations started inside a prefab do not.
- `ReferenceObjectRegistry` includes references to blueprints with `NeedNetworkId`, except `LevelData.LevelReference`. Add spawn and sub-world reference objects and references to qualifying prefabs. Repeat until the lists stop changing. Adding a reference can qualify its enclosing prefab.

A sub-world registers its own content. The registry in `LevelData` also includes sub-world entries whose partitions ship in `win32/<level>` or `win32/<level>_settings_win32`. This includes the shared weapons, vehicles and ~1500 unlocks but excludes game mode logic.

The comparison covered 19 BF3 registries. It included 13 MP and XP1 main levels, `mp_subway` modes `rush`, `conquest_small` and `teams_large`, `mp_018` mode `rush`, `coop_002` and `sp_bank`. All four lists matched the shipped sets in 14 cases.

- In `xp1_001` and `xp1_003`, the rule adds 3 extra loose reference objects in `mec_house_high_01_breakable`. The shipped registry omits unreferenced instances there but includes them in the Paris facade. The rule favors extra network IDs over unsynchronized objects.
- Some bundled unlocks lie outside every closure. Examples include `aavheupgrade` in XP1 levels and `sp_valley_sprint_unlock` in `mp_007`.
- In singleplayer `sp_bank`, a mortar and 14 vehicle unlocks lie outside every closure. One visual environment blueprint also differs.
- Shipped order differs from traversal order. Whether the engine requires a particular order remains open.

### Registry rules for BF4

Use bundle membership to derive BF4 registries. Each bundle, including shared content, registers its own networked content in `<bundle>_networkregistry_win32` (`NetworkRegistryAsset`). This includes unreferenced vehicle missiles and unlocks. Vehicle spawner prefabs used by a game mode belong in their own blueprint bundles.

Apply the BF3 type rules with these BF4 changes.

- Read `NeedNetworkId` from bit 0 of `DataBusData.Flags`.
- Exclude object variations, event syncs and the level’s own `LevelData` or `SubWorldData`.
- Include soldier customizations, synced ints and floats, kill counters, commanders, track-player, get-player-name and play-animation data.
- Include sub-world reference objects when they name a bundle.

All 23 BF4 registries matched exactly. The sample covered all 11 MP main levels, 8 `conquestlarge0` registries, `teamdeathmatch0`, `rushlarge0`, `squaddeathmatch0`, `obliteration` and the `content` registry of `mp_siege`.

### Choose the registry command

Use `derive_registry_container [partition] [id=1]` while building a bundle. It reads the bundle’s own partitions first, resolves the rest against the mounted game and stores the engine’s registry object in the context. On cloned `rush` and `mp_subway` bundles, `compare_registry_containers` reported all four lists identical.

The older `generate_registry_container` scans only the current bundle and uses a fixed type list. On a cloned `rush` bundle it missed 2056 assets, 146 entities and 118 blueprints. It also added entries absent from the shipped registries.

For BF3, `emit_subworld_registry` consumes the result. The current [registry command](../RimeLib.Cmd/Commands/BundleBuilding/DeriveRegistryContainerCommand.cs) also writes BF4’s `_networkregistry_win32` partition. It omits empty registries where required.

### Mesh variation databases

Use the mesh and variation name hash as the key. Each material in an entry binds a material variation and textures. Cooking moved textures out of shipped mesh materials, so a mesh alone cannot supply an entry.

Across 664 BF3 databases (8635 keys) and 2208 BF4 databases (11096 keys), every occurrence of a key had the same bindings. Pool those entries, then derive which keys each bundle needs.

Run `derive_mesh_variation_db <partition> [destination] [database]` to compare the inferred keys with the shipped database.

1. Walk the level partition with the current variation. A reference object supplies its blueprint’s `ObjectVariation`. A static model group supplies each member’s `InstanceObjectVariation` hash. An unlock pair supplies the variation of its asset.
2. Inherit the enclosing variation when the placement supplies none. A destruction prefab’s debris clusters can inherit the trash bin’s variation.
3. Pair each mesh with the active variation. Also pair variations with meshes reached without one when the pool has the pair. Unlocks can list meshes and variations side by side.
4. If neither the level nor a sub-world supplies a key for a mesh shipped in the level bundle, use its plain entry.

BF3 particle emitters use their meshes directly. BF4 lists those meshes and includes the plain entry whenever it lists a variation.

Compare derived keys against shipped keys separately for each game.

- BF3 tests covered 13 MP/XP1 main levels and 5 game mode sub-worlds. Of these, 9 matched exactly. The others differed by at most 2 entries. Differences involved a weapon socket's reticule mesh in every game mode, terrain scattering meshes and a destruction mesh.
- BF4 tests covered 15 databases across 5 main levels, 5 content sub-worlds and 5 conquest sub-worlds. Each lacked 1 to 2 shipped keys for terrain scattering or shell casing particles. Extra keys reached 3 %.
- Coop and singleplayer differed more. For example, `coop_002` lists none of the weapons shipped in its bundle.

In the Bundle context, run `build_mesh_variation_db [partition] [id=1]` to build the database partition and read it back. A clone of retail `mp_subway` reproduced all 1025 entries. A clone of `rush` reproduced all 993 entries and added the reticule mesh.

### Find roots by name

Follow these names in addition to the partition references. A level can depend on a resource even when no EBX field refers to it.

- `<bundle>/meshvariationdb_win32`, one per bundle, plus `weapon_shaderstateassets/*/meshvariationdb_win32`.
- BF4 also: `<bundle>_networkregistry_win32` and `<bundle>_win32_antstate` (`AntStateAsset`), one
  per bundle. `UIResourceTable` and `UILoadingScreenData` in the UI bundles.
- Shared UI: 115 `ui/assets/*` UI assets and 58 of their textures. Identical in every level. BF4
  ships the `ui/assets/*_iN` texture pages in every game mode bundle (8 each).
- About 40 shared assets: root and headgear shaders, `b_basicassetsmp` animation packages, muzzle
  flash emitters, weapon sounds, vegetation skeletons, generic textures. All also ship elsewhere.
  BF4 has the same kinds: vegetation skeletons, `_edit/*/animtrackdata/*` resources, a handful of
  textures borrowed from other levels.
- Same-name asset/resource pairs: a name in a resource payload refers to the asset of that name as
  well. Terrain is the visible case: the `TerrainDecalsData` and `TerrainStreamingTreeAsset`
  partitions hold only a `Name`, nothing references them, and the `Terrain` and `VisualTerrain`
  payloads name `X.streamingtree` and `X.decals`, which exist as both a resource and a partition.
- The level's shader database: the resource named after `LevelData` plus `/shaderdb`
  (`levels/mp_subway/mp_subway/shaderdb`). It names its shaders and their textures, and those names
  are partitions. This is the only way to about 90 generated terrain shader permutations
  (`levels/mp_subway/terrain/mp_subway_terrain__0ms_1m_2ms__maskscale2d__0`, `...__0mv_5mv__2d__0`,
  `...__0md__3d__0`, one per layer combination), `defaultterrainsurfaceshader`, the
  `systems/terrain/surface/*` and `systems/terrain/decal/*` shaders, and about 20 terrain textures
  (some borrowed from other levels). No EBX or terrain resource references any of them, so a level
  builder has to generate the terrain permutations into the shader database, not just copy shaders.
- Terrain roots nothing references at all: `systems/terrain/noisetexture2d` (`NoiseTextureAsset`)
  and its `noisetexture2d_output_win32`, `grey50percentdxt1`, `grey50percentrgb`. BF4 has
  `X.layercombinations_win32` (`TerrainLayerCombinationsData`) and its terrain chunks (26 in the main
  bundle).

### Resolve BF4 terrain dependencies

Use `ResourcePayloadReader` in `RimeLib.Content.Frostbite2013_2` to trace terrain references. It consumed each payload to the last byte on all 16 retail terrains.

- `TerrainLayerCombinations` names the default surface shader and every generated permutation. BF3 stores these in `VisualTerrain`.
- `TerrainDecals` names each block's shader, z-only shader and mesh scattering mask shader.
- `VisualTerrain` names only scattering meshes.
- `TerrainStreamingTree` names tile chunks.

On `mp_siege`, the reader found 48 shaders previously identified only through the shader database (37 permutations, the default surface shader and 10 decal shaders). It also found 18 terrain chunks and 5 scattering meshes.

Mount the whole game before converting a BF4 tree with `ITerrainCodec` and `ITerrainWriter`. Only 18 of the 70 chunks in the `mp_siege` tree resolve from the level superbundle alone.

1. Decode with the 2013_2 `TerrainCodec.Decode`. The resulting `TerrainLayers` contains heights on one grid at the finest level, masks, colour, materials, destruction and holes.
2. Map the materials using the level's `LevelData.RuntimeMaterialGrid` (see [Material grid](#material-grid)).
3. Write the BF3 tree with the 2_0 `TerrainWriter.Encode`. Each node gets one new lod0 chunk at uniform density. BF3 lacks terrain holes, so hole samples sink to zero and the occluder grids lie flat. See the 2_0 `TerrainCodec` remarks.

### How the shader database is filled

Each sampled level has one main-bundle database named after `LevelData` with `/shaderdb` appended. The counts below group shaders by use.

| | BF3 `mp_subway` | BF4 `mp_siege` |
|---|---|---|
| Shaders | 640 | 551 |
| used by main-bundle content | 497 | 26 |
| used only by sub-world content | 23 | 437 (`content`, `gen4_content`) |
| generated terrain permutations (`<terrain>__<layers>__<mode>__0`), used by no content | 81 | 37 |
| used only by shared content (imported by vehicles, weapons, decal templates, effects in shared superbundles) | 0 | 35 |
| engine defaults nothing references (`Systems/*`, including default mesh, decal volume, sky, emitter, Enlighten debug, terrain surface roots and the terrain's default surface shader) | 37 | 2 |
| terrain decal shaders, named only by the `TerrainDecals` payload (road markings, skid marks, `whitedecal2d`) | 0 | 10 |
| other shaders nothing references (electric cables, a glass shard) | 0 | 3 |
| imported only by other levels | 2 | 1 |

Collect shaders across all level bundles, including engine defaults and generated terrain permutations. BF4 also keeps shaders used by loaded shared content in the level database. The BF3 sample suggests BF3 omits them. Most BF4 level objects live in `content` and `gen4_content`, which accounts for those sub-worlds' large share of the shaders.

Both games name terrain decal shaders in `TerrainDecals`. BF4 names terrain permutations in `TerrainLayerCombinations`.

Each solution covers a particular shader permutation and vertex layout. BF4 `mp_siege` has 25270 solution entries for 551 shaders. Texture names appear as strings in solution data. Compile or copy a solution for each way the meshes draw a shader. Retail solutions cover the corresponding retail shaders and meshes. Generate terrain permutations from the level's layer combinations.

### Build a BF3 shader database

Run `build_shader_database` to copy shaders from mounted databases. Rime prefers the level's namesake database when available. Otherwise it selects the first database containing the shader. Set `all_solutions` to include solutions found only in later databases.

The format pools constants, constant and texture functions, vertex, pixel and geometry permutations, solutions and their states, and geometry declarations. Shaders reference these records by index. Rime preserves the record bytes, renumbers indices and stores identical records once when merging databases.

All 33 retail databases reproduced their original bytes in `round_trip_shader_databases`. Copying still requires a source for each compiled solution. Rebuilding `mp_subway` from the other 32 databases missed 195 shaders. Even with all solutions enabled, 4 % of the remaining shaders' solutions were missing.

Collect shaders from these sources.

- Follow shader references from non-mesh partitions. For each mesh variation entry, use the variation shader if present, otherwise the material’s shader. Include a mesh’s own materials for draws that bypass the database, such as mesh particles.
- Run `collect_drawn_shaders` while building the game mode bundles. Build the main bundle last so it can include those shaders.
- Include the engine shaders that nearly every database holds even though no partition imports them. For terrain, look for shaders common to levels with terrain and absent elsewhere.
- Include the terrain permutations named after a partition (`<terrain>__<layers>__<mode>__0`) and the default surface shader.

The shaders it lists ship in its bundle as partitions. The bundle also carries the textures they bind,
except those another bundle of the superbundle carries.

### Build a BF4 shader database

Use the level's own BF4 database to preserve its appearance. BF4 compiles level textures into shaders. For example, `mp_siege` uses a dirt mask and `mp_flooded` uses rain drops. With the same shader and solution state, 3280 of the 7245 solutions shared by `mp_siege` and `mp_flooded` differed in pixel bytecode and constants. Copying another level's shader also copies that level's look.

Version 194 retains the pooled format. Its header specifies quality. Render path 3 uses hull and domain permutation pools. Each 80-byte solution has seven indices. The solution state includes the tessellation fragment. Shaders identify textures by hash. Look up their names in the solution's texture constants.

Both versions use the reader, writer and merger in `RimeLib.Shader.Pooled`. Each engine describes its layout. All 32 BF4 databases reproduced the original bytes. Rebuilding `mp_siege` from its own database matched every solution. Rebuilding `mp_siege` from the other 31 databases missed 117 of its 551 shaders.

### Material grid

Every level ships its own cooked grid (`levels/<level>/<level>/materialgrid_win32` in BF4,
`.../materialgrid_win32/grid` in BF3), referenced by `LevelData.RuntimeMaterialGrid`. The BF4
`mp_siege` sample has the following `MaterialGridData` fields.

- `MaterialIndexMap` maps 240 global material indices from meshes and Havok data to 165 grid rows. Row 0 selects the default.
- `MaterialProperties` contains 165 entries for sound, terrain and impulse properties.
- `InteractionGrid` contains 165 × 165 `MaterialRelationPropertyPair` records. They describe damage, effect, sound, penetration, decal, vehicle, terrain-destruction and tire-trail relations. Their references bring about 200 effects and sounds into the level, including impact effects.

### Derive a level grid from shipped grids

Combine the shipped grids by global material index within each game. No shared pair differed in its relations and no material differed in its properties across the surveyed levels.

| Game | Grids checked | Pairs in multiple levels | Global indices | Materials found across grids | Most used by one level |
| --- | --- | --- | --- | --- | --- |
| BF4 | 19 | 33275 | 240 | 190 | 171 |
| BF3 | 33 | 17265 | 180 | 138 | 121 |

Each level's cooked grid covers the materials it uses. The game files omit some source information. BF3 supplies `materials/materialcontainer` in `win32/globals` and each level's `gameconfiglight` bundle. Each grid's `DefaultMaterial` and `MaterialPairs` (180 × 180) point to the container. It defines materials but omits their relations. BF4 uses packed material indices without a container.

Derive the level grid in four steps.

1. Merge all retail grids once per game using the global material index as the key.
2. Collect the indices used by meshes, Havok physics data, terrain and the soldiers, weapons and vehicles loaded by the level.
3. Write one row per used material and its index map. Copy each used pair's relations from the global grid. No retail grid covers 50 BF4 indices and 42 BF3 indices. These cannot be derived. Retail levels do not use them, so the gap should affect only new materials.
4. Include every effect and sound referenced by the copied relations. For example, `mp_siege` holds effects and sounds referenced only by other levels' grids.

For a cloned level, keep its existing grid and add rows for materials introduced by new content.

### Identify material indices

Run `derive_materials <partition> [grid] [destination]`. The command walks the level and every referenced sub-world. It includes entire weapon, vehicle and configuration bundles named directly by content, including `SoldierWeaponUnlockAsset.WeaponBundleName` and `PreloadedBundleNames`. Following those bundles’ own bundle references would reach every vehicle in the game.

Collect material values from EBX material references, the Havok material table in the Frostbite header before the packfiles, and the terrain material tree including its background material. Each value identifies a material and a property.

- In BF3, use the low 16 bits to find the pair in `materials/materialcontainer` (180 x 180 pairs). Read `PhysicsMaterialIndex` and `PhysicsPropertyIndex`.
- In BF4, read the two high bytes of `MaterialDecl` as indices. The low 16 bits contain flags. No container lookup is required.

Meshes contribute no separate materials in this analysis. The comparison with shipped grids gave these results.

- `mp_subway` matched 101 of 102 materials. Mud was missing.
- `mp_001` matched all 111 and added a second material named Default that the grids omit.
- BF4 `mp_siege` matched 162 of 165 with no extras.

### Check the rebuilt grid

Run `build_material_grid <partition> <materials> [id=1] [level] [carry=false]` for steps 1, 3 and 4. Set `materials` to `all` or a comma-separated grid list. Rime writes the selected material rows, draws relations from every grid in the game and prints a `GRID-REF` line for each partition referenced by those relations.

Rebuilding with each level's original material set reproduced every relation and property in `mp_subway` (10506) and `mp_001` (12432).

Using `all` includes all 138 materials present in any BF3 grid. The 812 pairs that never occur together in a retail level use the default material's relation.

## Phases

The original plan called for research, a recipe pipeline, new derivations, templates and finally an empty level. Analysis now accounts for the shader databases of both sample levels and the material grids surveyed across levels. Recipes, templates, shader database generation, material grids and hoisting have implementations. The recipe comparisons above show where the results still differ.

1. Rebuild the reference levels and compare registries, mesh variation databases, shader databases and sub-world references. Rerun `analyze_level` and investigate any unexplained item.
2. Complete sub-world reference generation and verify material coverage for new content.
3. Test the smallest level in game. Once it loads, add one game mode bundle and verify it end to end.

### Empty level

Test a candidate with `LevelData`, settings and game configuration bundles, UI bundles and the roots found by name. Check experimentally whether it needs flat terrain. The shipped-level results do not establish this minimum.

## Open questions

- Which game should get the first empty level? BF3 has more existing build work. BF4 has a different registry and bundle layout.
- Should a mod loader inject the result at runtime, as `emit_subworld_registry` anticipates, or should the build replace superbundles on disk? This determines whether the main bundle can change or the derived records need sidecars.

The original plan also asked whether to use a JSON recipe or a command script. `build_level` consumes JSON. Individual commands remain available for manual builds.
