# Frostbite 2013.2 levels and game modes

A Battlefield 4 level defines a playable world. Its main [EBX partition](ebx.md) describes the shared world and refers to groups of objects called **sub-worlds**. The game loads the [bundles](bundles.md) for the selected sub-worlds so that different game modes can use the same map with different objectives and spawn points.

Inclusion rules select sub-worlds by platform and game mode. A sub-world can include further sub-worlds or request additional bundles to preload. A mode can therefore use objects from several branches of the level.

Each contributing bundle can have its own network registry for the objects that participate in network play. A mode bundle can also supply mesh variations that depend on shaders in the main bundle.

## Follow an inclusion from the main level

`LevelData` inherits `WorldData`, which inherits `SubWorldData`. The level's `LevelReference` points to a `SubWorldReferenceObjectData`. A sub-world reference can name both its own bundle and other bundles to preload. Follow references recursively to reach individual modes.

The table describes field positions in a 176-byte `SubWorldReferenceObjectData` layout. Measure from the EBX object's declared field origin. Read the actual type and field descriptors before using these positions on another revision. Offsets and widths are in bytes. Padding between fields is excluded from the widths.

| Offset | Width | Field | Use |
| --- | --- | --- | --- |
| 128 | 4 | `BundleName` | Offset in the partition's value string table |
| 136 | 4 | `PreloadedBundleNames` | Array index for additional bundle names |
| 144 | 12 | `BundleHeap` | Heap type at 144, initial size at 148 and growth flag at 152 |
| 160 | 4 | `InclusionSettings` | Object reference to the settings collection |
| 168 | 1 | `AutoLoad` | Automatic loading flag |
| 169–173 | 1 each | Platform flags | Win32, Xenon, PlayStation 3, Gen4a and Gen4b in order |

1. Read the bundle name and platform flags. Resolve the names in `PreloadedBundleNames` separately. A preload name does not identify a child sub-world.
2. Follow `InclusionSettings` if nonzero. Read the `Settings` array index at byte 16 of `SubWorldInclusionSettings`. Each element is a reference to a `SubWorldInclusionSetting`.
3. In each setting, resolve the `Criterion` reference at 16. The criterion names the selection variable and lists its possible `Options`. Compare the requested game mode with the setting's `EnabledOptions` array at 24. A possible option need not be enabled.
4. Open the selected bundle and follow its `SubWorldData`. Keep track of loaded parents. A child can refer to data already present in an ancestor.

## Worked trace from the Siege level

The shipped `win32/levels/mp/mp_siege/mp_siege` superbundle contains 26 bundles with 20018 distinct items. The main bundle holds 2429 items, mostly terrain, sound, effects and the shader database. The `content` and `gen4_content` sub-worlds hold 11221 and 6981 items respectively. These are sample counts. Shared items can appear in more than one bundle.

To inspect Conquest Large, locate `levels/mp/mp_siege/conquestlarge0` in the corresponding Win32 bundle. Include the main level, `content`, `gen4_content`, `gameplay` and the `conquest` branch in the search. Modes outside `deathmatch` also use `all_gamemodes_except_dm`. The `rush`, `deathmatch` and `obliteration` branches provide alternative mode families.

Some dependencies cross the level boundary. Common weapon bundles can supply shared assets, while per-weapon blueprint bundles load individually. In the Siege sample, commander vehicles such as the quadbike and jet ski ship in game mode bundles. Voice-over chunks can reside in localization superbundles outside any level bundle.

## Find the owning network registry

Look for `<bundle>_networkregistry_win32`. The primary object is a `NetworkRegistryAsset`. In its 32-byte layout, byte 24 holds the 32-bit array index of `Objects`. Read the array of EBX references in that partition's context. A local reference and a cross-partition import have different index bases.

Battlefield 3 groups registrations into four lists inside a container. Battlefield 4 uses a single object list per contributing bundle. An empty bundle registry can be absent. For a shared vehicle spawner prefab, check its blueprint bundle. Searching only the mode's object references can miss bundled missiles or unlocks.

The following rules matched 23 sampled registries, including the Siege `content` registry. They describe membership in that sample.

- Bit 0 of `DataBusData.Flags` carries `NeedNetworkId`. A sub-world reference with a bundle name can appear in the registry.
- Registered types include soldier customizations, synchronized integers and floats, kill counters, commanders, and track-player, get-player-name and play-animation data.
- The level's own `LevelData` or `SubWorldData`, object variations and event syncs are excluded.

## Resolve a mesh variation

Find `<bundle>/meshvariationdb_win32`. Sub-worlds without meshes, such as the sampled `gameplay` and `all_gamemodes_except_dm`, can omit this database. The 40-byte database layout stores the `Entries` array index at byte 24 and `RedirectEntries` at 32. Both arrays contain structures. Battlefield 3 instead uses references to entry objects.

1. Resolve the placement's `ObjectVariation` and read its name hash. For a static model group, check the per-instance `InstanceObjectVariation` hashes.
2. Match the `Mesh` reference at byte 0 of the entry and the 32-bit `VariationAssetNameHash` at 8. A full record has a `Materials` array index at 16. A redirect carries only the lookup pair. It cannot supply texture bindings by itself.
3. In each material record, resolve `Material` at 0, `MaterialVariation` at 8 and `TextureParameters` at 16. Follow the selected shader into the main level's database and match the mesh's vertex layout.

The surveyed databases include a plain entry alongside variations and also list particle meshes. The Siege main database holds 551 shaders with 25270 solutions. A shader name alone cannot tell you which solution a particular mesh uses.

[Engine index](README.md)
