# Frostbite 2.0 levels and game modes

A Battlefield 3 level defines a playable world. Its main [EBX partition](ebx.md) describes the shared world and refers to groups of objects called **sub-worlds**. The game loads the [bundles](bundles.md) for the selected sub-worlds so that different game modes can use the same map with different objectives and spawn points.

The main bundle holds a `LevelData` partition of the same name. Sub-worlds group objects for teams, individual modes or shared gameplay. Settings and user interface bundles supply additional content.

A sub-world can register an asset from the main bundle or give a shared mesh a different appearance. The network registry groups references to entities, assets and blueprints. Its mesh variation database supplies the material bindings for individual placements.

## Follow the main level into a sub-world

Start with the main partition's primary instance. `LevelData` inherits the fields of `WorldData`, which in turn inherits `SubWorldData`. The top level and its sub-worlds can therefore both carry a registry. A `SubWorldReferenceObjectData` names the bundle for a specific sub-world.

In the Win32 layout below, byte offsets start at the object's field data after the instance GUID. Decode the fields in the partition's byte order. Check the partition descriptors when inspecting another revision.

| Byte | Width | Field | Meaning |
| --- | --- | --- | --- |
| 96 | 4 | `BundleName` | Offset in the value string table |
| 100 | 4 | `InclusionSettings` | Object reference to the settings collection |
| 104 | 1 | `AutoLoad` | Automatic loading flag |
| 105 | 1 | `IsWin32SubLevel` | Win32 selection |
| 106 | 1 | `IsXenonSubLevel` | Xenon selection |
| 107 | 1 | `IsPs3SubLevel` | PlayStation 3 selection |
| 108 | 4 | Padding | End of the 112-byte object |

1. Read `BundleName`. Use the platform flags to distinguish available versions. A name in a bundle table alone does not establish that the current game mode includes it.
2. Resolve `InclusionSettings` as an EBX object reference. Zero is null. When present, read the `Settings` array index at byte 8 of `SubWorldInclusionSettings`. Follow its array of object references.
3. Each `SubWorldInclusionSetting` stores a `Criterion` reference at 8 and an `EnabledOptions` array index at 12. The criterion supplies a name and a list of possible options. For the game mode criterion, compare the selected mode against the enabled strings. The criterion's full option list alone does not identify the enabled modes.
4. Open the selected bundle and find its matching `SubWorldData` partition. Follow references to the contained objects and shared assets.

## Read the network registries

At byte 36 of the `SubWorldData` layout, follow the `RegistryContainer` object reference. Its 24-byte body contains four 32-bit array indices. Each array contains EBX object references. Resolve each element in the context of the partition that stores the array.

| Byte | Array | Examples from shipped content |
| --- | --- | --- |
| 8 | `EntityRegistry` | Weapons, soldiers, vehicles, objectives and synchronized entities |
| 12 | `AssetRegistry` | Unlocks, object variations and soldier customizations |
| 16 | `BlueprintRegistry` | Blueprints needing a network identifier and qualifying prefabs |
| 20 | `ReferenceObjectRegistry` | References to networked blueprints, spawns and sub-worlds |

Registration can cross bundle boundaries. A sub-world can register an asset whose partition ships in the main bundle. The main registry can also include entries used by sub-worlds when the corresponding partition ships with the level or its settings. A game mode's private logic can remain local to the mode.

The shipped lists are the evidence for membership. Reaching a secondary instance in a partition does not prove that the entire partition belongs in a registry. A prefab can supply sequence tracks without registering its blueprint. The sample comparisons also leave the significance of registry ordering unresolved.

## Find the material used by a placement

Look for `<bundle>/meshvariationdb_win32`. The database holds `Entries` and `RedirectEntries` as arrays of references to mesh variation entries. Resolve the references before reading the records. The mesh alone does not supply all texture bindings.

- Match the `Mesh` reference at byte 8 and the 32-bit `VariationAssetNameHash` at 12. A placement can supply `ObjectVariation`. A static model group supplies per-instance hashes in `InstanceObjectVariation`. Nested objects can inherit the enclosing variation.
- Use the `Materials` array index at 16. Each material record has a `Material` reference at 0, a `MaterialVariation` reference at 4 and a `TextureParameters` array index at 8.
- Check the variation shader first, then the material's shader. Particle emitters can draw directly from mesh materials. A shader solution for a mode can reside in the main bundle's shader database while its textures ship with the mode.

## Worked trace from the shipped Subway level

The superbundle `win32/levels/mp_subway/mp_subway` contains the main level, including geometry, terrain, Enlighten lighting, the level registry, weapon variation databases and the level's shader database. Sub-world examples include `rush`, `teams_large` and `common`.

Follow the reference to `win32/levels/mp_subway/rush` and open `levels/mp_subway/rush`. The observed `AssetRegistry` contains 1077 local entries and 1568 from the main bundle, or 2645 in total. The variation database covers 420 local meshes and 573 main-bundle meshes, or 993 together.

If a Rush mesh has geometry but lacks its expected appearance, trace its variation key in the Rush database even when the mesh comes from the main bundle. Then follow the material's texture references and check the main shader database for a solution matching its vertex layout. These counts describe the Subway sample only.

[Engine index](README.md)
