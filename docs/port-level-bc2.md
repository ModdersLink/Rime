# Port a level from Battlefield: Bad Company 2

`port_level` converts a multiplayer level of Battlefield: Bad Company 2 (BC2, Frostbite 1.5) and builds it as a Battlefield 3 (BF3) level. [Port a level](port-level.md) describes the command, the size limits and the shared catalog. This page has what is special about BC2.

All 30 multiplayer levels, those of the Vietnam expansion too, have been converted and loaded in the game. See [State of the maps](#state-of-the-maps) for what that covers.

- [Run it](#run-it)
- [How it works](#how-it-works)
- [What is converted](#what-is-converted)
- [What is not converted](#what-is-not-converted)
- [Rules that guess](#rules-that-guess)
- [Traps](#traps)
- [Check a finished map](#check-a-finished-map)
- [State of the maps](#state-of-the-maps)
- [Open](#open)

## Run it

Put the commands in a text file and pass it to `RimeREPL.exe`:

```
mount_game "D:/Games/Battlefield Bad Company 2" Frostbite1_5 true
mount_game "D:/Games/Battlefield 3" Frostbite2_0 true
port_level levels/mp_006cq levels/mp_subway/mp_subway "D:/out"
```

With a Venice Unleashed mod around it:

```
port_level levels/mp_006cq levels/mp_subway/mp_subway "D:/maps/BC2Arica" false "" "" false BC2Arica "Arica Harbor"
```

The arguments are those of the [table](port-level.md#run-it). For BC2 they differ in this:

| Argument | For BC2 |
| --- | --- |
| Template | Only says which mounted game to build for. Any BF3 level will do: what a new level needs comes from the [templates of `create_level`](new-level.md#where-the-content-comes-from) |
| List | `true` reads the level, writes the log of the reader and stops. Nothing is built, so it is the quick way to see the mode, the flags, what is left out and the death areas |
| Mode | The mode of the source by default. Otherwise a name of the map list, such as `ConquestLarge0`. The places stay those of the source, so a Conquest level cannot become a Rush |
| All animations | `true` also brings the animations of the campaign, co-op, faces and voices, 320 MB. Try it first when something does not move |
| Setup, Largest texture, Raise | Not used |

Several levels can be converted one after another without mounting the games again. Each is read from a mount of its own, as the levels hold different versions of the same content.

### Names

The levels of BC2 have one mode each. The name usually tells which:

| End of the name | Mode | In the map list |
| --- | --- | --- |
| `cq` | Conquest | `ConquestSmall0` |
| `gr`, `r` | Rush | `RushLarge0` |
| `sr` | Squad Rush | `SquadRush0` |
| `sdm` | Squad Deathmatch | `SquadDeathMatch0` |
| none: `mp_001`, `mp_003`, `mp_005`, `mp_007` | Conquest | `ConquestSmall0` |
| none: `mp_002`, `mp_004`, `mp_006`, `mp_008` | Rush | `RushLarge0` |

The reader does not go by the name but by what the level has: a chain of triggers that count crates is a Rush, a point of a fourth team is Squad Deathmatch, and the rest is Conquest.

`mp_005` becomes `BC2_005_CQ`, `mp_005gr` becomes `BC2_005_RU` and `nam_mp_005cq` becomes `BC2_NAM005_CQ`. [Port a level](port-level.md#battlefield-bad-company-2) says why.

## How it works

The formats of BC2 are too far from those of BF3 to convert one by one. So there are two halves with a level in no engine's terms between them:

| Step | Where |
| --- | --- |
| Read the superbundles `level` and `terrain` of the level into an [`ImportedLevel`](../RimeLib.Toolkit/Authoring/ImportedLevel.cs) | [`LevelSource`](../RimeLib.Toolkit.Frostbite1_5/LevelSource.cs) and the readers beside it |
| Write models, vehicles, effects and light as BF3 assets | [`LevelImport`](../RimeLib.Toolkit.Frostbite2_0/Authoring/LevelImport.cs), [`LevelLight`](../RimeLib.Toolkit.Frostbite2_0/Authoring/LevelLight.cs), [`Ambience`](../RimeLib.Toolkit.Frostbite2_0/Authoring/Ambience.cs) |
| Write ground, roads and water | [`GroundImport`](../RimeLib.Toolkit.Frostbite2_0/Authoring/GroundImport.cs) |
| Set up the game mode | [`LevelModes`](../RimeLib.Toolkit.Frostbite2_0/Authoring/LevelModes.cs) |
| Put it together as [`create_level`](new-level.md) does, check it, write the superbundles | [`CreateLevelCommand`](../RimeLib.Cmd/Commands/Game/CreateLevelCommand.cs), [`CheckLevelCommand`](../RimeLib.Cmd/Commands/SbBuilding/CheckLevelCommand.cs) |

Many of BC2's textures hold masks and shades in their channels, not colours. The names do not tell. So the port runs the pixel shaders of the source on the processor ([`PassRun`](../RimeLib.Toolkit.Frostbite1_5/PassRun.cs)) and looks at what comes out. That is behind the colours of the ground, the roads, the walls, the plants and all that has holes.

## What is converted

### Terrain and ground

| What | How |
| --- | --- |
| Heights | Those of all tiles to the horizon, a sample each metre (each 2 m when the terrain is wider than 8192 m). The tile in the middle has the playable area |
| Layers | Each layer of the source goes to one of the layers of Operation Firestorm's terrain: base, grass, rock, loose or paved. The masks are the source's. Rock without a mask lies where the ground is steep, from nothing at 18 degrees to all at 28. Close by, a set of layers that no shader of the game draws gets one that Rime joins from the game's ([`GroundShaders`](../RimeLib.Toolkit/Authoring/GroundShaders.cs)) |
| Texture of a layer | A tile painted by the source's own terrain shader ([`GroundShader`](../RimeLib.Toolkit.Frostbite1_5/GroundShader.cs)), at the place that looks most like the others of the layer. Of several layers that become one, it is that of the one with the most of the combat area |
| Colour | A tint gives each place the colour that the source's shader has there, seen from 15 m |
| Horizon | Far hills that are models are converted as models, those drawn without light too |

### Roads

Roads, lines and arrows are decals on the ground, or above it for a bridge. [`RoadShader`](../RimeLib.Toolkit.Frostbite1_5/RoadShader.cs) runs the source's shader of each for one repeat of the road, with how much it covers. BF3 draws all of them with the dirt road shader of Kharg Island, which has one texture, so they lie side by side in it. The roads of Operation Firestorm are not used: their shader lights a road as if it stood upright.

Some roads have a shader without a program. BC2 does not draw them either: the asphalt roads of `mp_005` and the far ones of `mp_008cq`. The log lists them.

### Grass, plants and stones

- What the source spreads over a layer becomes the grass, bushes and stones of Operation Firestorm, or the high and low grass of the subway level. The subway grass takes the colour of the ground below, as most plants of BC2 do.
- Density, height and how strong the layer has to be are the source's. There is an upper limit for the density of each mesh.
- The textures get the colours that the source's shaders give the plants ([`MaterialReader`](../RimeLib.Toolkit.Frostbite1_5/MaterialReader.cs)). There is one texture for each mesh on the whole map, so the most used layer decides.
- BF3 has one list of plants for each layer. Several layers that become one all get the plants of the most used one. A layer whose plants would be lost, or would be on others too, goes to another kind of layer when that puts more of the area right.
- Nothing can grow on rock and on paved ground. Cans, bottles and paper on the ground are left out.

The log says what grows on which layer, and `Left out what grows on` names what does not.

### Water

One level surface, the largest part of the source's water, drawn with the sea of Kharg Island. Foam and waves at the shore and waterfalls are left out. Soldiers and boats can go as far out as in the source: see [death areas](#bases-flags-and-spawns).

### Models

| What | How |
| --- | --- |
| Meshes | Static models with all their LODs and their collision. A last LOD that only throws the shadow is left out |
| Undergrowth | Soldiers walk through it as in BC2, though its bushes have bodies there |
| Walls and props | `facadepreset1uv` with the diffuse and normal texture of the source and its tint |
| Blended materials | A wall where plaster is worn down to the bricks gets `facadepreset2uvs` with two textures: one that covers the model, painted by the source's shader ([`LayeredSurface`](../RimeLib.Toolkit.Frostbite1_5/LayeredSurface.cs)), and the finest of its own. The log lists them with their errors |
| Holes | `proppreset_alphatest`, or `vegetationalphapreset` for what is seen from both sides, as shiny as in the source. Nets, signs and cables, which BC2 blends, are drawn like this when hardly any of them is half seen |
| Glass | BF3's own glass. It takes nothing from the source |
| Plain colours | A material without a texture is one colour. Nothing is darker than soot, as burnt metal in BC2 only shows by what it mirrors, which is not converted |

### Destruction

Each part of a model has its health, its states with their own mesh and collision, and the links to the parts that it holds up ([`BreakableParts`](../RimeLib.Toolkit.Frostbite2_0/Authoring/BreakableParts.cs)). What a part is made of gives it a BF3 material, with the damage that breaks it, the sound and the debris:

- Walls of concrete, brick and stone break like BF3's storefronts and garage doors, only by explosives and heavy weapons. Wood, metal and wire break like its lamp posts and benches, and glass like its windows.
- In BF3, a part of a model with links falls with the first damage when no link leads to it from a supported part. So a window hangs in the wall next to it, and what else BC2 holds up by itself is supported.
- A model can have 127 parts. One with more stops the build.

The collapse of a whole house is not converted: its walls can all be gone and the roof stays up.

### Light, sky and fog

They come from the weather state that the level starts with ([`WeatherReader`](../RimeLib.Toolkit.Frostbite1_5/WeatherReader.cs)). They go into a copy of the visual environment of Operation Firestorm, without its dark corners and its colour grading.

| What | How |
| --- | --- |
| Sun and shade | Direction, colours and lens flare of the source. The light comes from where BC2 lets the shadows come from, which can be higher than the sun in the sky |
| Sky | The clear sky, the haze, the glow around the sun and the clouds are painted into one panorama |
| Fog | The line of the source as the nearest curve that BF3 can have. The log has the largest error. The fog takes the colour of the sky |
| Exposure and bloom | The numbers of the source. Both engines work the exposure out in the same way |
| Colours | Brightness, contrast, saturation and hue of the source |
| View distance | That of the source. Without it, the engine cuts the hills on the horizon |

There is no baked indirect light. Shade has the sky and ground colours alone, so a room is as light as shade outdoors.

### Effects

An effect that always plays gets an effect of BF3 ([`AmbienceReader`](../RimeLib.Toolkit.Frostbite1_5/AmbienceReader.cs) finds the kind, [`Ambience`](../RimeLib.Toolkit.Frostbite2_0/Authoring/Ambience.cs) the effect):

- The kind is the first known word in the name: fire, smoke, column of smoke, ground smoke, mist, snow, dust, embers, litter or leaves.
- The size of smoke and fire is the largest puff of its emitters in metres times its seconds. BF3's effect with the nearest value is taken. A fire without smoke is compared by the size of its flames alone. The word for the size in the name (`s`, `m`, `l`, `xl`) counts for all others, and where there is no emitter.
- Smoke that a sequence starts belongs to a blast that comes now and then. It is left out, or it would never end.
- Those with `s`, `m` or `l` for their size that are more than 300 m outside the box around the combat area are left out. Larger ones are kept, as they are seen from afar.

### Sounds and music

- An area with its own background sound gets one of BF3: field, shore, harbour, industry, town, forest, river or mountain. The outline, the height and the fade are the source's. Field, shore, harbour, industry and town also have a sound of what is far away.
- Weapons, vehicles, steps, voices and what breaks sound as in BF3.
- Single sources of sound, such as a radio or a machine, and reverb are not converted.
- The music and the picture of the loading screen are those of a level of BF3.

### Animations

Soldiers, weapons and vehicles are BF3's, with BF3's animations. Models with bones are written as static ones, and things that BC2 moves by its events stand still. There is no converter for animations of BC2.

### Bases, flags and spawns

| What | How |
| --- | --- |
| Conquest | The flags in the order of their numbers in BC2, with the letters A, B and on instead of their names. Bases, spawns, radius (10 m at least), tickets and combat area are the source's. In the Vietnam levels each team has a combat area of its own |
| Pole of a flag | The point of a flag hangs about 1.9 m in the air in BC2. The pole goes on the first surface below: the ground, a bridge or a roof |
| Spawns in the air | They go to the ground below, or to the nearest place within 24 m that is not steep, not on a roof and where the team may be. Some Rush levels of BC2 begin with a jump out of an aircraft, and BC2 opens the parachutes itself |
| Spawns outside | One outside the combat area of its team is left out, as who spawns there dies |
| Death areas | Deep water, minefields and the bottom of gorges, with the height, the time and the damage of the source. In most deep water a soldier has ten seconds, on a mine none |

### Rush

- The bases come in the order in which the source opens them, each with its crates, the spawns of both teams and their combat areas. Squad Rush has one crate for each base. BF3's prefab has room for five bases.
- A station stands on the floor where the crate was, with its front to the same side. The crate itself is left out: a soldier can arm a station only when he sees a point on it, and the crate would hide that.
- The lives of the attackers are the source's.
- Only the vehicles that are there from the start are converted. Those that come with a later base are left out, and the log says how many. Emplacements of all bases stand there from the start.

### Squad Deathmatch

All squads of BC2 can appear at the same places. BF3 wants four zones, so the places are split into four groups by where they are. The combat area is the source's.

### Vehicles

Each gets the BF3 vehicle of the same role, such as an Abrams for the `m1a2`. Some go by the team, such as a growler or a VDV buggy for a quad bike: the team of the nearest base in Conquest, and that of the spawn in Rush. The time until a lost one is back is the source's, and so is the height above which engines lose their power.

Both teams can take each of them. In Conquest, those of a flag are there from the start, whoever holds the flag. What stands outside the combat area and what BF3 has no counterpart of, such as UAV stations, is left out with a line in the log.

### Map

The minimap and the deploy screen show a picture from above with the ground, water, roads and buildings ([`TacticalMap`](../RimeLib.Toolkit/Authoring/TacticalMap.cs)). It covers 2048 m.

## What is not converted

- The collapse of whole houses, and debris that lies around.
- Baked indirect light, point lights, reflections of the surroundings, and the gloss of what has no holes.
- Changes of the weather during a round.
- Waves and foam at the shore, waterfalls, water at a second height.
- Graffiti and other see-through materials that are not glass, lightning and cones of light.
- Invisible walls, and the physics materials of the ground.
- Vehicles of later Rush bases, UAV stations.
- Animations, single sources of sound, reverb, music and the loading picture.
- Wind, the distance of the shadows and the distances of the LODs. They are those of the template or of BF3.
- The darker, bluer colour that the forest of some levels, such as Laguna Presa, gets from about 80 m on. Far slopes are lighter here.

## Rules that guess

Nothing in the game marks these, so check them first when a map looks wrong. There is no setting for a single map: a rule is changed in the code, for all maps. So run the tests that are named here and convert a few other maps after a change. With `List` most of them can be compared in the log without a build.

| Rule | In the log | Where to correct it |
| --- | --- | --- |
| **Kind of an effect** by a word in its name. The first word in the list counts, so `smokedrift` stands before `fire` | `Left out ... effects`, `... takes the place of ...` | `s_Effects` in [`AmbienceReader`](../RimeLib.Toolkit.Frostbite1_5/AmbienceReader.cs), `AmbienceTest` |
| **Size of an effect** by its puffs | The same lines | `s_ByReach` in [`Ambience`](../RimeLib.Toolkit.Frostbite2_0/Authoring/Ambience.cs): the numbers are the same measure of BF3's effects, `AmbienceTest` |
| **Kind of a sound** by a word in its name | `Left out the sound` | `s_Sounds` in the same two files |
| **Kind of a ground layer** by a word in the name of its texture, then of the layer | `Ground: ... as Loose of ...`, with the shares | `s_Kinds` in [`GroundReader`](../RimeLib.Toolkit.Frostbite1_5/GroundReader.cs) |
| **Names of the layers.** The name of a shader has those of its layers with `_` between them, which they can have themselves. They are split so that the counts of layers and masks fit | An error, `The layers of the ground cannot be told` | [`GroundLayers`](../RimeLib.Toolkit.Frostbite1_5/GroundLayers.cs), `GroundLayersTest` |
| **Layer of a list of plants.** It is the layer that is in just the combinations with the list | `On ...: ... per square metre of ...` | `GroundLayers.Grown` |
| **Mesh of a plant** by a word in its name | `Left out what grows on` | The words above `Write` in [`GroundImport`](../RimeLib.Toolkit.Frostbite2_0/Authoring/GroundImport.cs), `GroundImportTest` |
| **Road or mark** by a word in the name of its shader. Paved roads lie over dirt roads, and marks over both | `Left out ... ground marks` | `Decals` in `GroundReader` |
| **Texture of a material**: the one that changes the colour most when the shader is run with it black and white | `blend textures at different places`, with the errors | [`MaterialReader`](../RimeLib.Toolkit.Frostbite1_5/MaterialReader.cs) |
| **Burnt or read wrong.** What is all but black is lifted. One that is not burnt metal was read wrong | `Lifted a material that is all but black` | `MaterialReader` |
| **Glass**: a shader that is lit, lets through what is behind it, and has `glass`, `window` or `light` in its name | `Left out the material` | `IsGlass` in `MaterialReader` |
| **What nobody sees**: `inv_wall`, `occluder`, `smoke` and the like in the name of the shader | `Left out the material` | `s_Unseen` in `MaterialReader` |
| **What a part is made of** by a word in its physics material | None; it breaks or sounds wrong | [`Surfaces`](../RimeLib.Toolkit.Frostbite1_5/Surfaces.cs) of BC2, [`Surfaces`](../RimeLib.Toolkit.Frostbite2_0/Authoring/Surfaces.cs) of BF3 |
| **Vehicle** by the start of its name. The first that fits counts, so `bmdaa` stands before `bmd` | `Left out the vehicle`, `... takes the place of ...` | `s_Vehicles` in [`LevelImport`](../RimeLib.Toolkit.Frostbite2_0/Authoring/LevelImport.cs) |
| **Order of the bases of a Rush** by which trigger turns on which. The areas go by the number in their names | An error, `no spawns for a team at base`; the summary has the count of bases | `Stages` in [`ModeReader`](../RimeLib.Toolkit.Frostbite1_5/ModeReader.cs), `ModeReaderTest` |
| **Death area**: damage that everyone gets who enters a box. The damage of a falling house and of an area for one team is not one | `Death area of ... after ... s` | `DeathAreas` in `ModeReader` |

## Traps

Each of these has happened. The first table is about what is seen, the second about what stops the game. Most are corrected in the code; the cause helps when a new map shows the same.

| Symptom | Cause | What to do |
| --- | --- | --- |
| No plants anywhere on the map, though the log lists them | A cell of the ground had plant masks at a level of detail where none of its layers spreads a mesh. The engine never ends the build of such a cell, and it has two to eight channels for them | Corrected in `TemplateVisualTerrain`: no mask is written where nothing grows. Build older maps again |
| Leaves grow on dirt and in houses | A list of plants was given to a layer by its place. BC2 only has lists for layers with plants | Corrected in `GroundLayers.Grown` |
| Plants have the wrong colour | BC2's plants take the colour of a picture of the ground that has a shader of its own. The most frequent grass of Operation Firestorm makes any texture yellow | Corrected. Compare the colours in the log: `... is ... on ground of ...` |
| Ground, roads or walls are pink, yellow or blue | A texture of masks was taken for one of colours | Look at the channels of the texture, then at `HasColor` and `IsColor` in `MaterialReader` |
| The ground is one plain colour | The shaders leave out fine textures far from the camera, or a layer of the horizon gave its texture | The shaders have to run from close by, and the shares of the combat area have to count |
| Roads are black on one side of the sun | The road shaders of Operation Firestorm take their light from the side | Use the one of Kharg Island |
| Light of another map, or a night | The weather was not found: it can be in a prefab or an object of the level itself. Or the state came from the wrong place | The check says `FAULT WEATHER` |
| Rooms are pale | The curve of the fog did not start at 0, and the fog has the bright colour of the sky | `Cubic` in `LevelLight` keeps it at 0 |
| Hills on the horizon are cut or missing | No view distance, or a material without a lit pass | See `ViewDistance` and `Backdrop` |
| Dark panes stand in the sky | Lightning or a cone of light was drawn as glass | `IsGlass` asks how the shader blends |
| Dark columns of smoke everywhere, or white glaring clouds | Ground smoke and mist were drawn as smoke. BF3's soft mist is a dense white cloud | They are kinds of their own with thin effects |
| A column of smoke hides a station or a landing place | The size in the name of an effect says little: `xl` is 7 m on one level and 45 m on another | The puffs are measured |
| Fires are gone or tiny | Flames were compared with BF3's fires by their smoke, which reaches much farther | Flames have their own values, by size alone |
| Smoke of a missile or a blast never ends | A sequence plays it now and then in BC2 | It is left out |
| A station cannot be armed | The crate stood around it, it faced a wall, or something stands in front of it | The check says `FAULT STATION ... it cannot be armed there` |
| A station or a flag is below the house | The floor has a material with holes for its broken edges, or is a grate | Such floors count when they are nearest to the height of the source |
| Soldiers fall to their death at the start | The spawns are in the air for a jump | They are put down; look for `Put ... spawns of ... down` in the log |
| Soldiers die a few seconds after they spawn | They are outside the area of their team, or in a death area | The log has the spawns that were left out, the check has `FAULT DEATH AREA` |
| A test soldier dies, or sees a black room, where nothing is wrong | He was put outside the combat area, or into a closed container whose walls are not drawn from inside | Look at the place on the map before you look for a fault |

| Symptom | Cause | What to do |
| --- | --- | --- |
| Another map loads than the one in the map list | A map list takes the first level that has the text anywhere in its name | Keep the names that the port gives. Look which level was loaded, not only that one was |
| The client goes back to the menu while it joins | A file of the mod is too large for the 32-bit client | See [Size](port-level.md#size). The largest file of the 30 maps has 124 MB |
| Loading never ends | A superbundle is not named in `mod.json` or not mounted, or a chunk's range does not end with a block | See [Size](port-level.md#size) and [Before you play it](port-level.md#before-you-play-it). Give the `Mod` argument |
| "Local content does not match" after a new build | Files of the old build are still in the client's folder of the mod | Delete them there, or give the new build another name |
| The connection is lost once while joining, and not the next time | The machine had too much to do. It happened on one map at a load far above the number of processors, and not again | Test again on a quiet machine before you look for a fault in the map |
| The server stops when a player deploys | A spawn is in a prefab, or a networked object is in no registry | Both are corrected. The check says `FAULT ... NETWORK` |
| The second map of a session differs or fails | The levels hold different versions of the same content | Each level is read from its own mount |

## Check a finished map

**The build checks itself.** Before the superbundles are written, `check_level` looks for what the game would crash with or draw wrong. Each finding is a line with `FAULT`, and the build stops. Without one, the log has `has what the game takes from it unchecked, and is drawn as it can`. For BC2 it looks at:

- weather that is missing or that all levels share ([`ImportedLevelCheck`](../RimeLib.Cmd/ImportedLevelCheck.cs)), and exposure that is not the source's;
- flags, stations and spawns in a death area;
- stations that are more than 0.2 m off the floor, or that nobody can see from where he could arm them ([`LevelStationCheck`](../RimeLib.Cmd/LevelStationCheck.cs));
- too many tiles or blocks of decals and water, wrong mips, no light ([`LevelDrawCheck`](../RimeLib.Cmd/LevelDrawCheck.cs));
- registries, resources, materials and LOD groups ([`LevelCheck`](../RimeLib.Cmd/LevelCheck.cs)).

**Then read the log:**

1. The summary: mode, flags or bases, models. Compare the counts with BC2.
2. `Warning:` lines, `Left out`, `Lifted a material` and `Left out what grows on`.
3. `Put ... spawns down` and `Death area`. A death area around a flag or on a road is wrong.
4. The superbundles with their sizes.

**Then load it:**

1. Start a server without a player. A chunk with a wrong range shows here.
2. Join, and look at each flag or station, each base, and the place with the most plants. Walk up to a wall, a road and the water.
3. Stand in deep water and in a minefield. Stand at a landing place for a minute.
4. Look into the sun and into a dark room, for the exposure.
5. Play a round. Only that shows the order of the bases of a Rush.

The check cannot see wrong colours, a wrong kind of effect or a sound that does not fit.

## State of the maps

As of December 2026. All of them have been built without a fault, have been loaded in the game with a client, and pictures of them have been looked at. The size is that of the mod's folder without a shared catalog. Four of them (Harvest Day in both modes, Laguna Alta, Heavy Metal) were built just before the last change to how smoke and fire are chosen, which does not concern their effects.

The pictures and sizes are from before two later changes. The ground close by has more shaders, and the effects and sounds of hits are complete for all materials, which has not been looked at on these maps (open). The textures of looks that a map never shows are left out, which makes it smaller: Arica Harbor puts 125 MB into an empty catalog, not 139 MB.

| Map | Conquest | MB | Rush | MB |
| --- | --- | --- | --- | --- |
| Panama Canal | `mp_001` | 116 | `mp_001sr`, Squad Rush | 116 |
| Valparaiso | | | `mp_002` | 112 |
| Laguna Alta | `mp_003` | 106 | | |
| Isla Inocentes | | | `mp_004` | 110 |
| Atacama Desert | `mp_005` | 114 | `mp_005gr` | 118 |
| Arica Harbor | `mp_006cq` | 136 | `mp_006` | 131 |
| White Pass | `mp_007` | 121 | `mp_007gr` | 116 |
| Nelson Bay | `mp_008cq` | 127 | `mp_008` | 129 |
| Laguna Presa | `mp_009cq` | 107 | `mp_009gr` | 107 |
| Port Valdez | `mp_012cq` | 107 | `mp_012gr` | 108 |
| Cold War | | | `mp_sp_002gr` | 93 |
| Heavy Metal | `mp_sp_005cq` | 104 | | |
| Harvest Day | `bc1_harvest_day_cq` | 109 | `bc1_harvest_day_gr` | 110 |
| Oasis | `bc1_oasis_cq` | 136 | `bc1_oasis_gr` | 136 |
| Vantage Point | `nam_mp_002cq` | 120 | `nam_mp_002r` | 120 |
| Hill 137 | `nam_mp_003cq` | 114 | | |
| Cao Son Temple | `nam_mp_005cq` | 108 | | |
| Phu Bai Valley | `nam_mp_006cq` | 105 | | |
| Operation Hastings | `nam_mp_007cq` | 110 | | |

Arica Harbor is also there for Squad Deathmatch, `mp_006sdm`, with 130 MB.

What that covers:

| Checked | How |
| --- | --- |
| Loading, light, ground, models, effects | In the game, in pictures at the flags or the first station, and at the place with the most plants |
| Conquest | In the game: the flags are there. No full rounds have been played on each map |
| Rush | In the game: only at the first station. Later bases only on files, by the check |
| Landing places of Nelson Bay, Port Valdez and Cold War | In the game: a soldier who stands there for a minute lives. The way to the first stations was looked at by putting a soldier on places along it, in an earlier build |
| Death areas | In the game on Port Valdez Conquest: the sea kills after 6 to 12 seconds, a mine at once. The others only on files |
| Destruction | In the game: walls of houses break. Not gone through model by model |
| Plants at each level of detail, stations, weather, exposure | On files, for all maps |

## Open

Not tested:

- Rush and Squad Rush to the end, on any map. Oasis Rush has only been loaded.
- Vehicles: whether each stands where it can be used. Nobody has gone through them map by map.
- Sounds: they are chosen by a word in the name, and nobody has compared them with BC2 by ear.
- The sign of the angle by which the light of the sky and of the ground is mixed on a slope.

Known, and left as it is:

- A room is as light as shade outdoors.
- The lens flare is strong towards the sun on Laguna Alta, Atacama Desert and Port Valdez, and the snow of Cold War is very bright.
- At the landing place of Port Valdez Rush one column of smoke is larger than in the source, as BF3 has none of its size.
- Effects that BC2 starts by an event, other than the smoke of blasts, play all the time.
- The names of flags are letters.
