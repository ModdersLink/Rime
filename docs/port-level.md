# Port a level from Battlefield 4 to Battlefield 3

`port_level` converts a Battlefield 4 (BF4) level and builds it as a Battlefield 3 (BF3) superbundle. It reads what the level needs from the two installed games, then runs the REPL commands that build it. There is no recipe to write.

All 33 multiplayer levels of BF4 can be read in `ConquestLarge`, with Operation Métro (`mp_subway`) as the template; the Test Range has no Conquest. 20 of them have been built and five have been started in the game, see [Levels of Battlefield 4](#levels-of-battlefield-4). Expect to look into the [rules that guess](#rules-that-guess) and the [faults seen so far](#when-something-is-wrong) for another level.

In this document, "(offline)" marks what was only checked in the files, and "(open)" what is not solved or not confirmed.

The levels of Battlefield: Bad Company 2 go another way, with rules, traps and checks of their own: see [Port a level from Bad Company 2](port-level-bc2.md).

## Run it

Put the commands in a text file and pass it to `RimeREPL.exe`:

```
mount_game "D:/Games/Battlefield 4" Frostbite2013_2 true
mount_game "D:/Games/Battlefield 3" Frostbite2_0 true
port_level levels/mp/mp_prison/mp_prison levels/mp_subway/mp_subway "D:/out"
```

The arguments of `port_level` are:

| Argument | Meaning |
| --- | --- |
| Source | The BF4 level to convert |
| Template | The BF3 level to take what BF4 has no counterpart of from: the game mode, UI, settings and weapons |
| Output | The folder to write to; the superbundles go to `Win32/Levels/<level>/<level>` and `Win32/Chunks/<level>` in it (see [Size](#size)). Choose one outside the games |
| List | Optional. `true` only lists the commands |
| Mode | Optional. The game mode, such as `ConquestLarge`; `TeamDeathmatch` by default. The source needs to have it, and the template or another BF3 level |
| Setup | Optional. The BF3 prefab to set the mode up by, or the sub-world to build it from (`levels/mp_011/conquest_large`), if the one found is not it. |
| All animations | Optional. Only for [Bad Company 2](port-level-bc2.md#run-it) |
| Mod | Optional. The name of a Venice Unleashed mod to make of the output folder: its description, and a script that adds the level to the game's list and mounts all its superbundles, which go into the folder `sb` |
| Title | Optional. What that mod calls the level in the game |
| Largest texture | Optional. The most texels a side of a converted BF4 texture may have: 2048 by default, `-1` for no limit |
| Catalog | Optional. The path of a `.cat` file that takes what the game does not have, see [Share a catalog](#share-a-catalog) |
| Raise | Optional. Flags to raise by metres (`A=1.5`), where BF3's pole, which stands on a base, would hang under a roof that BF4's bare pole comes out of. Siege of Shanghai needs `A=1.5,E=0.55` |

To see or change a single step, list the commands, copy them into a file after the two `mount_game` lines and run that.

Operation Locker takes about 50 seconds the first time and 25 seconds later, mounting the games included (Linux, 32 processors). Later builds take the translated shaders from the cache. In a session that has the games mounted and built a level before, it takes about 17 seconds. That was measured on an idle computer, before the search for rooms and the check of the level were added. With the processors loaded about six times over by other programs, a level takes 8 to 28 minutes, see the [table](#levels-of-battlefield-4). All need 3.5 to 5 GB of memory. A build also keeps about 4 GB in files in the `Rime` folder of the temporary folder, which it deletes at the end.

## Size

A stock Venice Unleashed client keeps each file of a mod in memory in one piece while it downloads it. It is a 32-bit program whose menu leaves one free block of under 900 MB, so a level in one file of 2 GB sends it back to the menu without a message. `port_level` and `create_level` therefore write no file above 200 MB, and stop with an error if one is all the same:

- The game's own content is stored as references into its catalogs, not as copies.
- Of a new texture's chunk, a bundle holds only the mips that the engine loads with it, from the one its header names on. The whole chunk is stored once, for all bundles, in `Win32/Chunks/<level>`. The game's own levels are made the same way. The large mips are then loaded only where they are seen, rather than with the level.
- What one file has no room for goes into `Win32/Chunks/<level>_2` and on, and bundles into `Win32/Levels/<level>/<level>_2` and on. The bundles named after the level, such as its loading screen, stay in the first, as the game reads them before a mod can mount another. One bundle cannot be split.

The log lists the superbundles with their sizes. A mod has to name all of them in its `mod.json` and mount all but the first when the level loads. The game waits forever for a chunk in one that is not mounted, and for a mounted superbundle that `mod.json` does not name. Give the `Mod` argument to have this written.

## Share a catalog

With the argument `Catalog`, such as `D:/maps/maps.cat`, the superbundles only refer to what the game does not have. The payloads and the chunks go into files beside the catalog, `maps_01.cas` and on, 200 MB each at most. For a Bad Company 2 level about 2 MB are left in the superbundles. Several levels can share a catalog and have what they have in common once. The game has to load the catalog.

- Each run writes new `.cas` files and never into one that is there, then replaces the catalog. A run that is stopped leaves the catalog as it was. The next one deletes the files that it left.
- In a catalog of an older version, the first payload of each `.cas` file has no header before it, and the game cannot read it. A run takes these payloads out of the catalog, and adds those that its level needs. Convert the other levels of the catalog again too.
- A catalog has room for 255 files. `merge_catalog D:/maps/maps.cat` copies the small ones together, and a run does so by itself when there are more than 200. A game that is running keeps the files it has open, but may miss payloads that it has not read yet, so merge while none is. On Windows, files that are in use are deleted by a later run.
- Two runs with one catalog are possible: the second waits with its writing until the first is done. The lock is `maps.cat.lock`, which stays.
- The same level from the same game files gives the same superbundles and the same payloads, on every computer and whatever the catalog already has. Only the places of the payloads in the `.cas` files depend on that.
- Superbundles that name a payload the catalog lacks do not load, so do not replace the catalog by an older one.
- For a BF4 level, 3 to 5 MB are left in the superbundles, and 1.0 to 2.0 GB go into an empty catalog. A level that joins others adds 0.5 to 0.9 GB, as they share the rest: Siege of Shanghai, Dawnbreaker, Operation Locker, Zavod 311 and Rogue Transmission take 4.6 GB together. All 33 levels would need about 30 GB (offline, an estimate).
- Without a catalog, Siege of Shanghai is 1,969 MB in 11 superbundles and Operation Locker 1,372 MB in 7 (offline). Builds since then leave out the textures of looks that the level never shows, 13 MB for Operation Locker.
- Files that a merge writes have up to 1,000 MB each, not 200.
- The catalog is not in the folder of the mod. To copy a level to another computer, copy the `.cat` file and all its `.cas` files along, and not while a run writes.

## Before you play it

- A built level needs the version of the game it was built from. The update of 16 December 2026 (build 1776553) moved much of the content that a level refers to. A level built from it lacks about 2,000 textures and meshes on an older installation, where it may never finish loading.
- Start a server without a player first. The game reads a bundle in one pass and waits forever for a chunk whose range does not end with one of its compressed blocks, without a message. The build stops with an error for such a range.

## What it reads

Each game's project reads its own levels ([BF4](../RimeLib.Serialization.Frostbite2013_2/LevelReader.cs), [BF3](../RimeLib.Serialization.Frostbite2_0/LevelReader.cs)). [`LevelPortReader`](../RimeLib.Cmd/LevelPortReader.cs) puts what they say together in a [`LevelPort`](../RimeLib.Cmd/LevelPort.cs), whose steps are the commands that build the level.

It walks the content once before anything is converted: the main bundle comes first, but has to hold the debris of the others' effects.

| What | Where it comes from |
| --- | --- |
| Content bundles | The sub-worlds the source level refers to, without those only consoles load |
| Game mode | The sub-world that holds the mode's own, the layer it links to that mode, and the layers the mode has itself. Sub-worlds only loaded in this mode come along |
| Flags and bases | A BF3 flag for each of the source's, by letter, and a base by team. Position, spawns, capture area, radius, cameras and name are the source's; tickets, teams and voices are BF3's. BF3 names seven flags at most, so the eighth of Dragon Valley is left out, and the log says so |
| Terrain | The source's `TerrainData` with decals, drawn like the template's terrain. A level whose terrain cannot be found or converted is an error |
| Sounds, voices, animations, skeletons | What the template's `LevelData` names |
| Weapon shaders | The variation databases in the template's main bundle that are not the level's |
| UI and settings bundles | The template's bundles named `<template>_*` |
| Loading music and picture | What the source's `UILevelDescriptionComponent` and `LevelLoadData` name; the template's if there is none. The game takes the names from the list of levels, so the mod's script puts them there |
| Minimap | The `Minimap2DEntityData` that is not a patch |
| Vehicles of a mode of flags | BF3's own that are most like the source's, with how a soldier sits in them from the levels that have them. A player can deploy straight into those of a team while they stand at their spawn; they have no team until someone is in them. One that BF3 has no like of, such as a jet bomber or a rocket artillery truck, is left out; the lines `VEHICLE no` of the log name them |
| Left out | Asset types BF3 has its own of, such as weapons, soldiers and vehicles, and the lighting of other levels. The `leave_out` line of the list shows them |

Conversion itself finds more in the content: collision boxes, lights of effects, where light falls on meshes, objects that hang on a wall that breaks and have to go with it, and rooms and tunnels [below the ground](formats/terrain.md#rooms-below-the-ground), which BF3 would throw a soldier out of (`ROOMS` in the log).

## Rules that guess

Nothing in the games marks these, so check them first when a new level looks wrong:

- **What falls down.** Battlefield 4 places the ruins of a building that can fall, and the copy of it that is seen falling, in the place of the building, and has its logic switch them on. The port works out what each switch says as the level starts and leaves out the objects that are off, with their collision (`LEFT OUT` in the log). What they would take the place of then stands for good (`STAYS`). An object whose switch cannot be told is kept.
- **Thrown meshes.** Meshes an emitter names are debris. So are those that nothing but a shader variation database names, as effects of weapons and other levels throw most of them. For Operation Locker that also picks a gun shield the level does not have. The `throw_meshes` line of the list shows all of them.
- **Setup of the game mode.** The prefab of the game that holds the most of the others the template's mode refers to. The log names it. To use another one, give it as `setup`.
- **Level the mode is built from.** The template, if its mode has as many flags and bases as the source's. Otherwise the BF3 level that has enough, the fewest too many, and its mode in one piece. The log names it.
- **Names of flags.** BF3 does not have BF4's texts. The names of the flags of all 33 levels are in [`PlaceNames.txt`](../RimeLib.Serialization.Frostbite2013_2/PlaceNames.txt), so they do not depend on the languages that are installed. A flag that is not in it shows the words of the text's id, such as `MESS HALL` for `ID_CAP_MESS_HALL`, and the log has a line `NAME`.
- **Logic of the modes.** World parts beside the modes whose names end in `_schematic` are left out, as the template's mode brings its own.

One name is fixed: the shaders under `systems/` always go into the shader database, because the BF3 engine asks for them by name.

## Limits

These are limits of the game. `port_level` stops with an error only where the last column says so:

| What | Most | Reached by | Checked |
| --- | --- | --- | --- |
| Size of a superbundle, for a stock client | 200 MB | 200 MB, as files are split there | Yes |
| Files of a catalog | 255 | | Yes, and merged above 200 |
| Blocks of decals and water of the ground | 2,048. The engine has room for 4,096 commands in a view, those of the ground included | 384 of water and 331 of decals, Hammerhead | Yes (`TERRAIN`) |
| Tiles of the ground | 1,157, the most that a level of BF3 has | 577, Hammerhead | Yes (`TERRAIN`) |
| Mesh sets that a client has at once | 2,048 | 1,813, Siege of Shanghai | No (open) |
| Static bodies of the physics | 16,383 | About 7,430, Siege of Shanghai | No (open) |
| Flags | 7 | 8, Dragon Valley | The eighth is left out |

A level near the limit of mesh sets leaves little room for other mods with meshes.

## When something is wrong

Before the superbundles are written, [`check_level`](../RimeLib.Cmd/Commands/SbBuilding/CheckLevelCommand.cs) looks through the level for what the game takes from it unchecked. Each fault is a line `FAULT`, and with one `port_level` stops and writes no superbundle. A level that was built with an older version of Rime has not been checked for all of this, so build it again before you look for another cause.

| What you see | Cause | Where it shows |
| --- | --- | --- |
| The client crashes at the first frames of the level | The ground has more blocks of decals and water in view than the engine's list holds. Hammerhead had 115,257 blocks of water of 128 m, stacked over each other. They are now larger, 384 in all | Fault `TERRAIN` |
| The client crashes while it joins | A mesh of BF3 has a null reference to its LOD group. BF4 has another partition of the same name (`lodgroups/world_streamablelods2`), which was taken for the one of BF3 in Dawnbreaker. Such a reference now goes to the one that is loaded. Not confirmed in the game (open) | Line `POINTED`, fault `MESH` |
| The game crashes as the level loads or a client joins | A networked object that is in no registry, or a breakable object whose physics are missing | Faults `NETWORK`, `REGISTRY` and `RESOURCE` |
| A soldier is thrown about and dies in a room or tunnel | The ground of BF4 lies above the room, and BF3 takes everything below it as solid, see [Rooms below the ground](formats/terrain.md#rooms-below-the-ground) | Line `ROOMS` |
| The picture has false colours, or the light of the menu | The light, sky and colour table of the level are not loaded. In Hammerhead they are in a sub-world (`Gen4_content`) that only another sub-world refers to, and in Rogue Transmission in a folder with another name than the level's | Faults `WORLD`, `LOOK`, `LIGHT` and `COLOUR`, line `EXCLUDED` |
| Trees without a trunk, walls or cables that are missing | The shader of the mesh's variation has no version for its vertex layout. The port takes another shader alike, or draws the mesh as without the variation: a cable without its snow | Lines `UNDRAWN VARIATION`, `PLAIN` and `RESTANDIN` |
| Ruins stand in a building that is whole | The logic of BF4 switches them off as the level starts, and that was not found | `LEFT OUT` and `STAYS` list what was found |
| A level of an expansion has no ground | Older versions did not find the resources of levels that are not in a catalog of BF4. Build it again | An error, or a line `RESOURCES LEFT` |
| A texture is drawn with the wrong mips | Its chunk does not name the first mip that its header has. Seen in the files, not in the game (offline) | Fault `TEXTURE` |

A line `UNDRAWN` without `VARIATION` is mostly for a mesh that the level does not place, such as a wreck of a BF4 vehicle.

## Levels of Battlefield 4

The sizes are those of a build into an empty catalog, in `ConquestLarge`. The times are of a computer with 32 processors, loaded about six times over. The same level took up to twice as long from one run to the next.

| Level | Superbundles | Catalog | Mesh sets | Time | Memory | In the game |
| --- | --- | --- | --- | --- | --- | --- |
| Operation Locker (`mp_prison`) | 3.2 MB | 1.3 GB | 1,223 | 12 min | 3.6 GB | Passed: the way between the bases by all five flags was walked, the ground above the rooms carries, the loading screen is right, and four joins in a row worked. In an earlier run the client stopped answering once, near flag D (open) |
| Rogue Transmission (`mp_thedish`) | 3.0 MB | 1.0 GB | 1,085 | 8 to 16 min | 3.9 GB | Passed: joined, all five flags with their names, every way between them and four roofs. The trunks of some trees were missing, which is fixed (offline) |
| Lancang Dam (`mp_damage`) | 3.7 MB | 1.2 GB | 1,320 | 12 to 19 min | 4.2 GB | Joined. All flags, both bases and the edge of the water at four places are right |
| Hammerhead (`xp4_subbase`) | 3.8 MB | 2.0 GB | 1,340 | 19 to 28 min | 4.9 GB | Joined. A soldier can stand at all flags and on the roofs, and it has its daylight. Colours of snow and a floor are wrong, see below |
| Siege of Shanghai (`mp_siege`) | 4.9 MB | 1.8 GB | 1,813 | 23 to 27 min | 4.1 GB | Joined. The sliding doors open for a soldier. Not walked as a whole |
| Dawnbreaker (`mp_tremors`) | 4.2 MB | 1.5 GB | 1,602 | 18 to 20 min | 4.2 GB | The server runs, with a way between all flags. The client crashed while joining; the fix is not confirmed (open) |

Built, but not started in the game (offline): Zavod 311, Flood Zone, Golmud Railway, Paracel Storm, Hainan Resort, Caspian Border, Firestorm, Operation Métro, Gulf of Oman, Silk Road, Altai Range, Guilin Peaks, Dragon Pass and Lost Islands. They were built with older versions, before `check_level` was part of a port. Those of the expansions had no ground then; only Caspian Border and Altai Range were built again with it, and it has the same heights as in BF4. All of them have to be built again, and may stop with a fault (open).

Only read, never built to the end (open): Hangar 21, Nansha Strike, Wave Breaker, Operation Mortar, Pearl Market, Propaganda, Lumphini Garden, Sunken Dragon, Whiteout, Giants of Karelia, Zavod: Graveyard Shift, Operation Outbreak and Dragon Valley. A build of Hangar 21 stopped, as its sub-worlds are in an inner folder of the level's name; that is fixed, but it was not built again.

Repeated builds of Siege of Shanghai and Operation Locker on one computer gave the same superbundles, byte for byte. For a level of BF4 this was not tried on a second computer or on Windows (open).

### What is open

- **Colours of Hammerhead.** Snow on the ground close by is yellow-green, and the floor and pipes at flag B are cyan. The cause is not known. A missing first mip of the colour table was not it.
- **Lifts.** The lifts of BF4 do not move: they swap the soldiers of two cabins with a `TeleportAreaEntityData`, which is not converted. The buttons and doors come across (offline), but nobody is carried, so flag C on the tower of Siege of Shanghai cannot be reached on foot. Dawnbreaker, Hainan Resort, Operation Métro, Hangar 21 and Gulf of Oman have such lifts too.
- **Collapses.** Nothing falls down by the level's logic: the ruin is left out and the building stands for good. Small houses and yurts show no ruin either.
- **Video screens** of Siege of Shanghai are not drawn, as BF3's shaders have no version for their vertex layout. The same goes for the lights of the snowmobile from afar, a lit screen on a milling machine, and the shadow of a track lamp.
- **Decals** on the water of the source, and those whose shader cannot be converted, are left out. Look at the edge of the water in Operation Métro and Hainan Resort.
- **Vehicles.** Jet bombers, the rocket artillery truck and the amphibious vehicle of the second team are left out, as BF3 has none alike.
- **Light of rooms.** A look that belongs to several places is faded in by the nearest of them. No level has been looked at in the game with this yet.
- **Ways on foot.** The port does not check whether each flag can be reached. No usable floor was found in the source for the US base of Gulf of Oman, flag A of Lost Islands, flag C of Hangar 21 and flags C and H of Dragon Valley.

## Battlefield: Bad Company 2

`port_level` also takes a multiplayer level of Bad Company 2 (BC2), whose engine is Frostbite 1.5:

```
mount_game "D:/Games/Battlefield Bad Company 2" Frostbite1_5 true
mount_game "D:/Games/Battlefield 3" Frostbite2_0 true
port_level levels/mp_006cq levels/mp_subway/mp_subway "D:/out"
```

All 30 multiplayer levels have been converted and loaded in the game. [Port a level from Bad Company 2](port-level-bc2.md) says what is converted and how, which rules guess, what goes wrong and why, how to check a map, and what is open.

A map list takes the first level that has the given text anywhere in its name, in no fixed order. So the name of a converted level is never a part of another one, and has none of the game's own names in it: the game it is from, the level without `MP` and `_`, and two letters for the mode. `mp_005` is `BC2_005_CQ`, `mp_005gr` is `BC2_005_RU` and `nam_mp_005cq` is `BC2_NAM005_CQ`. `MP_Prison` of Battlefield 4 with ConquestLarge is `BF4_Prison_CL`. See [`PortedLevelName`](../RimeLib.Toolkit/Building/PortedLevelName.cs).
