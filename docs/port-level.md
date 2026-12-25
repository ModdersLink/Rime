# Port a level from Battlefield 4 to Battlefield 3

`port_level` converts a Battlefield 4 (BF4) level and builds it as a Battlefield 3 (BF3) superbundle. It reads what the level needs from the two installed games, then runs the REPL commands that build it. There is no recipe to write.

Operation Locker (`mp_prison`), Siege of Shanghai (`mp_siege`) and Zavod 311 (`mp_abandoned`) have been built in `ConquestLarge` with Operation Métro (`mp_subway`) as the template. The mode of the other multiplayer levels is found as well, but they have not all been built; the Test Range has no Conquest. Expect to look into the [rules that guess](#rules-that-guess) for another level.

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
| All animations | Optional. Only for Bad Company 2, see below |
| Mod | Optional. The name of a Venice Unleashed mod to make of the output folder: its description, and a script that adds the level to the game's list and mounts all its superbundles, which go into the folder `sb` |
| Title | Optional. What that mod calls the level in the game |
| Largest texture | Optional. The most texels a side of a converted BF4 texture may have: 2048 by default, `-1` for no limit |
| Catalog | Optional. The path of a `.cat` file that takes what the game does not have, see [Share a catalog](#share-a-catalog) |
| Raise | Optional. Flags to raise by metres (`A=1.5`), where BF3's pole, which stands on a base, would hang under a roof that BF4's bare pole comes out of |

To see or change a single step, list the commands, copy them into a file after the two `mount_game` lines and run that.

Operation Locker takes about 50 seconds the first time and 25 seconds later, mounting the games included (Linux, 32 processors). Later builds take the translated shaders from the cache. In a session that has the games mounted and built a level before, it takes about 17 seconds. All need 4 GB of memory. A build also keeps about 4 GB in files in the `Rime` folder of the temporary folder, which it deletes at the end.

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
- **Names of flags.** BF3 does not have BF4's texts, so a flag shows the words of the text's id: `ID_CAP_MESS_HALL` is `MESS HALL`.
- **Logic of the modes.** World parts beside the modes whose names end in `_schematic` are left out, as the template's mode brings its own.

One name is fixed: the shaders under `systems/` always go into the shader database, because the BF3 engine asks for them by name.

## Battlefield: Bad Company 2

`port_level` also takes a multiplayer level of Bad Company 2 (BC2), whose engine is Frostbite 1.5:

```
mount_game "D:/Games/Battlefield Bad Company 2" Frostbite1_5 true
mount_game "D:/Games/Battlefield 3" Frostbite2_0 true
port_level levels/mp_006cq levels/mp_subway/mp_subway "D:/out"
```

Arica Harbor (`mp_006cq`) has been played on a stock Venice Unleashed server and client: a player can spawn and move about in the light, ground, water and map described here. What it had no version of then is marked "not played yet".

A map list takes the first level that has the given text anywhere in its name, in no fixed order. So the name of a converted level is never a part of another one, and has none of the game's own names in it: the game it is from, the level without `MP` and `_`, and two letters for the mode. `mp_005` is `BC2_005_CQ`, `mp_005gr` is `BC2_005_RU` and `nam_mp_005cq` is `BC2_NAM005_CQ`. `MP_Prison` of Battlefield 4 with ConquestLarge is `BF4_Prison_CL`. See [`PortedLevelName`](../RimeLib.Toolkit/Building/PortedLevelName.cs).

The reader takes the multiplayer levels of the game, those of the Vietnam expansion too. The name of the level says the mode: `cq` is Conquest, `gr` and `r` are Rush, `sr` is Squad Rush and `sdm` is Squad Deathmatch. Without a suffix, `mp_001`, `mp_003`, `mp_005` and `mp_007` are Conquest, and `mp_002`, `mp_004`, `mp_006` and `mp_008` are Rush.

BC2's formats are too far from BF3's to convert one by one. [`ILevelSource`](../RimeLib.Toolkit/Authoring/ImportedLevel.cs) reads the level into an `ImportedLevel`, which has no engine's terms, and the steps of [`create_level`](new-level.md) make a level with it. The template only says which mounted game to build for. Several levels can be converted one after another without mounting the games again. The mode is the one of the source, `ConquestSmall0`, `RushLarge0`, `SquadRush0` or `SquadDeathMatch0`, unless another one is given by the name of the map list.

| What | How it is converted |
| --- | --- |
| Terrain | The heights of all tiles to the horizon, 4 km for Arica Harbor, with a sample each metre |
| Ground | Each layer of the source goes to one of the layers of Operation Firestorm's terrain: base, grass, rock, loose or paved. The source's own terrain shader is run ([`GroundShader`](../RimeLib.Toolkit.Frostbite1_5/GroundShader.cs)) for the texture of each layer, as many of its textures hold masks and shades in their channels and not colours, and for a tint that gives each place its colour. Of several layers that become one, the texture is that of the one with the most of the combat area, taken at the place that looks most like the others of the layer. Rock that has no mask lies where the ground is steep. The colours are those from close by. The source makes the forest of some levels, such as Laguna Presa, darker and more blue from about 80 m on, which is not carried over: far slopes are lighter here. The log shows the shares |
| Grass and stones | What the source spreads over a layer, as the grass, bushes and stones of Operation Firestorm. Plants whose own texture is grey and whose colour is thus that of the ground are the grass of the subway level instead, and so is grass whose hue is nearer to that of the ground than to the yellow of the other: it takes the colour of the ground below as they do, and has a high and a low mesh. The density, the height and where the layer has to be how strong are the source's. [`MaterialReader`](../RimeLib.Toolkit.Frostbite1_5/MaterialReader.cs) runs the source's shaders for their colours, which mix in the ground below as the level's own shader for that paints it, and the textures of the game are made as bright; the hue of the grass is fixed in BF3's shader. The terrain has one list for each of its layers, so several layers that become one all get what grows on that one of them, and nothing grows on rock and on paved ground. A layer whose plants would be lost or be on others too goes to grass or loose when the source has none of that kind. The log lists what is left out. Cans, bottles and paper are left out too |
| Roads | Decals on the ground, or above it for a bridge, with lines and arrows. [`RoadShader`](../RimeLib.Toolkit.Frostbite1_5/RoadShader.cs) runs the source's shader of each for one repeat of the road, with how much it covers. All of these lie side by side in the one texture of Kharg Island's dirt road shader. Those of Operation Firestorm light a road as if it stood upright. The source has roads whose shader has no program, which its game does not draw: the asphalt roads of `mp_005` and the far ones of `mp_008cq`. The log lists them |
| Water | The level surface of the source, drawn with the sea of Kharg Island |
| Light, sky and fog | Those of the weather state that the level starts with, in a copy of Operation Firestorm's visual environment, without its dark corners and its colour grading. The middle grey, the limits of the exposure and the bloom are the source's: both engines work the exposure out in the same way. The sky with its clouds is baked into a panorama. There is no baked indirect light: shade is lit by the sky and ground colours alone, so interiors are as light as shade outdoors |
| Map | A picture from above with the ground, water, roads and buildings, for the minimap and the deploy screen |
| Models | Static models with all their LODs and their collision. A last LOD that only throws the shadow is left out. The wall texture that is drawn close by, and whether a wall has the normals of its bricks, follow what the source's shader shows on most of the surface. A model that breaks in the source is a breakable model, see the next row |
| Destruction | Each part of a model has the health, the states with their own mesh and collision, and the links to the parts it holds up that it has in the source. The surface of a part gives it the effects and the sound of a BF3 material when it breaks. Walls of houses have been seen to break in the game |
| Materials | BF3's `facadepreset1uv`, or `proppreset_alphatest` and `vegetationalphapreset` for what has holes, with the diffuse and normal texture of the source. [`MaterialReader`](../RimeLib.Toolkit.Frostbite1_5/MaterialReader.cs) runs the source's pixel shaders to find the texture that colours a material and its tint. A material that blends textures by masks at other texture coordinates, as plaster that is worn down to the bricks, gets `facadepreset2uvs` with two: [`LayeredSurface`](../RimeLib.Toolkit.Frostbite1_5/LayeredSurface.cs) runs its shader for each texel of one that covers the model, with the finest texels of a sheet of pictures, as coarse ones mix them, gives it the mean colour that is seen from close by, and picks the finest of its own textures for the other. The log lists them with their errors. What is blended with what is behind it is drawn with holes when hardly any of it is half seen, such as nets and signs. A material without a texture is a plain colour. What has holes is drawn with its texture alone, so where the source's shader tints that or reads masks from it, a new one with the shader's colours is painted. It is as shiny as in the source. The gloss of everything else is not ported |
| Conquest | The flags, bases, spawns, tickets and combat area of the source. The point of a flag hangs about 1.9 m in the air there, so its pole goes on the first surface below: the ground, a bridge or a roof. Where each team has its own area, as in the Vietnam levels, it gets that one. A spawn outside the area of its team is left out, as who spawns there dies, and the log says so |
| Rush | The bases in the order in which the source opens them, each with its crates, the spawns of both teams and their combat areas. BF3's Squad Rush has one crate in each base, as the source. A station of BF3 stands on the floor where each crate is, with its front to the same side. The crate itself is left out: a soldier can arm a station only when he sees a point in it, and the chest would hide that |
| Squad Deathmatch | The spawn zones of the source and its combat area |
| Vehicles | The BF3 vehicle of the same role and side, such as an Abrams for the `m1a2` and a growler or a VDV buggy for a quad bike. Only what stands in the combat area. In Rush, only what is there from the start: the vehicles that a later base brings are left out, and the log says how many. UAV stations, what BF3 has no counterpart of and what only flies by are left out |
| Effects and sound | An effect that always plays gets a BF3 effect of the same kind and size: fire, smoke, dust, litter, leaves or mist. An area with its own background sound gets a BF3 one of the same kind. The kind comes from a word in the name, and the log lists what has none. Not played yet |
| Animations | Without those of the campaign, co-op, faces and voices, which take 320 MB, unless the argument `All animations` is `true` |
| Left out | The collapse of whole houses, the ground's physics materials, waves at the shore, graffiti, waterfalls and invisible walls. The log lists them |

The layers of the ground are told apart by the names of their shaders, which [`GroundLayers`](../RimeLib.Toolkit.Frostbite1_5/GroundLayers.cs) splits with the counts that the terrain has.
