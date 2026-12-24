# Port a level from Battlefield 4 to Battlefield 3

`port_level` converts a Battlefield 4 (BF4) level and builds it as a Battlefield 3 (BF3) superbundle. It reads what the level needs from the two installed games, then runs the REPL commands that build it. There is no recipe to write.

It has been used on one level so far: Operation Locker (`mp_prison`) with Operation Métro (`mp_subway`) as the template. Expect to look into the [rules that guess](#rules-that-guess) for another one.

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
| Output | The folder to write to; the superbundle goes to `Win32/Levels/<level>/<level>` in it. Choose one outside the games |
| List | Optional. `true` only lists the commands |
| Mode | Optional. The game mode, such as `ConquestLarge`; `TeamDeathmatch` by default. The source needs to have it, and the template or another BF3 level |
| Setup | Optional. The BF3 prefab to set the mode up by, or the sub-world to build it from (`levels/mp_011/conquest_large`), if the one found is not it. `""` for none, to give the next one |
| Raise | Optional. Flags to raise by metres (`A=1.5`), where BF3's pole, which stands on a base, would hang under a roof that BF4's bare pole comes out of |

The level is a normal superbundle, not a CAS one. The engine holds a whole CAS bundle in memory while it loads it, which is up to 828 MB for mp_prison, and the superbundle would only be 12 % smaller.

To see or change a single step, list the commands, copy them into a file after the two `mount_game` lines and run that.

Operation Locker takes about 50 seconds the first time and 25 seconds later, mounting the games included (Linux, 32 processors). Later builds take the translated shaders from the cache. In a session that has the games mounted and built a level before, it takes about 17 seconds. All need 4 GB of memory. A build also keeps about 4 GB in files in the `Rime` folder of the temporary folder, which it deletes at the end.

## What it reads

Each game's project reads its own levels ([BF4](../RimeLib.Serialization.Frostbite2013_2/LevelReader.cs), [BF3](../RimeLib.Serialization.Frostbite2_0/LevelReader.cs)). [`LevelPortReader`](../RimeLib.Cmd/LevelPortReader.cs) puts what they say together in a [`LevelPort`](../RimeLib.Cmd/LevelPort.cs), whose steps are the commands that build the level.

It walks the content once before anything is converted: the main bundle comes first, but has to hold the debris of the others' effects.

| What | Where it comes from |
| --- | --- |
| Content bundles | The sub-worlds the source level refers to, without those only consoles load |
| Game mode | The sub-world that holds the mode's own, the layer it links to that mode, and the layers the mode has itself. Sub-worlds only loaded in this mode come along |
| Flags and bases | A BF3 flag for each of the source's, by letter, and a base by team. Position, spawns, capture area, radius, cameras and name are the source's; tickets, teams and voices are BF3's |
| Terrain | The source's `TerrainData` with decals, drawn like the template's terrain |
| Sounds, voices, animations, skeletons | What the template's `LevelData` names |
| Weapon shaders | The variation databases in the template's main bundle that are not the level's |
| UI and settings bundles | The template's bundles named `<template>_*` |
| Loading music and picture | What the source's `UILevelDescriptionComponent` and `LevelLoadData` name; the template's if there is none |
| Minimap | The `Minimap2DEntityData` that is not a patch |
| Vehicles of a mode of flags | BF3's own that are most like the source's, with how a soldier sits in them from the levels that have them. A player can deploy straight into those of a team while they stand at their spawn; they have no team until someone is in them |
| Left out | Asset types BF3 has its own of, such as weapons, soldiers and vehicles, and the lighting of other levels. The `leave_out` line of the list shows them |

Conversion itself finds more in the content: collision boxes, lights of effects, where light falls on meshes, and objects that hang on a wall that breaks and have to go with it.

## Rules that guess

Nothing in the games marks these, so check them first when a new level looks wrong:

- **Thrown meshes.** Meshes an emitter names are debris. So are those that nothing but a shader variation database names, as effects of weapons and other levels throw most of them. For Operation Locker that also picks a gun shield the level does not have. The `throw_meshes` line of the list shows all of them.
- **Setup of the game mode.** The prefab of the game that holds the most of the others the template's mode refers to. The log names it. To use another one, give it as `setup`.
- **Level the mode is built from.** The template, if its mode has as many flags and bases as the source's. Otherwise the BF3 level that has enough, the fewest too many, and its mode in one piece. The log names it.
- **Names of flags.** BF3 does not have BF4's texts, so a flag shows the words of the text's id: `ID_CAP_MESS_HALL` is `MESS HALL`.
- **Logic of the modes.** World parts beside the modes whose names end in `_schematic` are left out, as the template's mode brings its own.

One name is fixed: the shaders under `systems/` always go into the shader database, because the BF3 engine asks for them by name.

## Battlefield: Bad Company 2

`port_level` also takes a Conquest level of Bad Company 2 (BC2), whose engine is Frostbite 1.5:

```
mount_game "D:/Games/Battlefield Bad Company 2" Frostbite1_5 true
mount_game "D:/Games/Battlefield 3" Frostbite2_0 true
port_level levels/mp_006cq levels/mp_subway/mp_subway "D:/out"
```

It has been used on one level so far: Arica Harbor (`mp_006cq`). An earlier build of it loaded on a Venice Unleashed server, where a player could spawn and move about; the light, ground, water and map described here have been read back, but not seen in the game yet.

BC2's formats are too far from BF3's to convert one by one. [`ILevelSource`](../RimeLib.Toolkit/Authoring/ImportedLevel.cs) reads the level into an `ImportedLevel`, which has no engine's terms, and the steps of [`create_level`](new-level.md) make a level with it. The template only says which mounted game to build for. The mode is `ConquestSmall0` unless another one is given, by the name of the map list.

| What | How it is converted |
| --- | --- |
| Terrain | The heights of all tiles to the horizon, 4 km for Arica Harbor, with a sample each metre |
| Ground | Each layer of the source goes to one of the layers of Operation Firestorm's terrain: base, grass, rock, loose or paved. They get textures of the source, and a tint gives each place the source's colour. The log shows the shares |
| Roads | Decals on the ground, or above it for a bridge, with a paved and a dirt road shader and the texture that most roads of the kind have |
| Water | The level surface of the source, drawn with the sea of Kharg Island |
| Light, sky and fog | Those of the weather state that the level starts with, in a copy of Operation Firestorm's visual environment. The sky with its clouds is baked into a panorama. There is no baked indirect light: shade is lit by the sky and ground colours alone, so interiors are as light as shade outdoors |
| Map | A picture from above with the ground, water, roads and buildings, for the minimap and the deploy screen |
| Models | Static models with all their LODs and their collision. The parts that only a damaged model shows are left out |
| Materials | BF3's `facadepreset1uv`, or `proppreset_alphatest` and `vegetationalphapreset` for what has holes, with the diffuse and normal texture of the source. [`MaterialReader`](../RimeLib.Toolkit.Frostbite1_5/MaterialReader.cs) runs the source's pixel shaders to find the texture that colours a material and its tint |
| Conquest | The flags, bases, spawns, tickets and combat area of the source |
| Vehicles | A growler or a VDV buggy for a quad bike in the combat area |
| Animations | Without those of the campaign, co-op, faces and voices, which take 320 MB, unless the last argument of the command, `All animations`, is `true` |
| Left out | Destruction, effects, sounds, painted marks, grass and stones on the ground, the ground's physics materials, waves at the shore, glass, graffiti and invisible walls. The log lists them |
