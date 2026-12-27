# New levels

`create_level <request.json> <output-dir>` makes a level from nothing: ground, light and the game modes that the request names, and what a project puts in it. The build of a filled map is the same command with more content, so nothing of an earlier build is read back. Battlefield 3 only.

```json
{"id": "3b6f0c1e-0d5c-4c57-9a43-0b7f4f0a1c2d", "level": "MyMap", "title": "My map", "width": 512, "length": 512, "modes": ["ConquestLarge0"]}
```

- `id`: every identifier of the level's objects derives from it. A new name, size or list of modes keeps them.
- `level`: 3 to 32 letters, digits and `_`. The name of a stock level is refused.
- `width`, `length`: the playable area along x and z, 64 to 32768 m, with the origin in its middle.
- `setups`: by mode, `area` (corners as `[x, z]`), `bases` and `flags` (`at`, `radius`, `spawns`) and `tickets`. A place is `[x, z, yaw, height]`, or `[x, z, yaw]` on the flat ground. Such a mode has its spawns in the world part itself, so it plays on the unchanged game.
- `world.placements`: placed objects. `variation` is the hash of an object variation's name.
- `terrain.edits`: strokes, as `build_level_bundle` takes them. On a new level a `paint` stroke can bring a layer to ground that does not have it.
- `partitions`, `bundles`, `images`: as for `build_level_bundle`. The pictures are in the bundle `Win32/Chunks/<level>_menu`.
- `allAnimations`: `true` also brings the animations of the campaign and co-op, and those of faces and voices. They take 320 MB. See [Animations](#animations).
- `assets`: partition guids that the scripts of the level need. Their content comes into the level's bundle and gets network ids, so a mod can also spawn a vehicle from them. A shader among them is compiled into the level's shader database, for meshes that a mod brings itself.

A member that the command does not know is refused. The report `create_level.json` is beside the request, as the output folder is the `sb` folder of a mod. It names the superbundles, and the mod mounts all of them: `Win32/Levels/<level>/<level>` and `Win32/Chunks/<level>` with the streamed ground. A level too large for [one file](port-level.md#size) has more. The engine looks for chunks that it streams in the lists of the superbundles, and the list of a CAS superbundle can only name chunks of the game.

## Where the content comes from

The level's settings and ground materials come from Operation Firestorm (`levels/mp_012`), the light, sky and exposure from the day of Kharg Island as one set (`levels/mp_018/lighting/ve_mp018_night`). That environment expects baked indirect light, which a new level does not have, so its shade is lit by the colours of its sky box, three times as bright. The template's ground, objects and minimap pictures are not used. The minimap has three small black pictures, so that MapEditor can put others in their place while the level runs. Everything that the level refers to is copied into its bundles, except what `win32/globals` and `win32/weapons` have.

The light in the shade is `SkyColor` (surfaces that look up) and `GroundColor` (surfaces that look down) of the outdoor light. The stock maps get it from Enlighten, which needs data calculated for all objects of a map. So it is the same everywhere on a new map: inside a building as bright as beside its wall. Objects also have no reflections of their surroundings, because the engine draws them only with Enlighten.

## Animations

The game has one list of all its animation banks, and it names each of the 236. `create_level` leaves out the banks of the campaign, co-op, faces and voices (`NewLevelTemplate.Unused`), as the game's own multiplayer levels do. A level then has 38 banks with 52 MB in its main bundle, not 234 with 372 MB. If a soldier, weapon or vehicle does not move as it should, build the level again with `"allAnimations": true` first. `port_level` has the same option for a level of Bad Company 2.

## Ground

The ground is a square with a side of 1024 m to 65536 m, the smallest power of 2 with 64 m around the playable area. It is flat at y = 64 m and goes up to 1024 m. Samples are 1 m apart on a square up to 8192 m, else 2 m.

A node of the terrain has 133 x 133 samples. A tree with the finest nodes everywhere would have more nodes than the engine can count (65535) and more memory than a server should need. So `TerrainWriter` keeps a coarser node where the samples that it leaves out change the ground by less than 5 cm, and by about one pixel outside the playable area. Inside it a node is at most 8 times coarser. The tree counts 4096 nodes more than it has. The engine takes them for craters and live edits on coarse ground, which needs finer nodes there. This needs a newer VU.

The visual layers are those of Operation Firestorm: layer 0 covers everything, 1 to 5 can be painted. Near the camera, each set of layers on a tile needs a shader of its own. Rime joins the sets that the game does not have from the shaders of the game (`GroundShaders`).

## Game modes

`ILevelModes` (`RimeLib.Toolkit/Authoring/LevelModes.cs`) sets up a mode, `create_level` calls it for each name in `modes`. Battlefield 3 has these:

| Mode | At the start | A round ends when |
| --- | --- | --- |
| `ConquestLarge0` | Two bases, five flags in a zigzag between them, 300 tickets | A team has no tickets |
| `ConquestSmall0` | Two bases, three flags, 250 tickets | A team has no tickets |
| `TeamDeathMatch0` | Four zones with spawns around the middle | A team has 100 kills |
| `GunMaster0` | As Team Deathmatch | A player has gone through the 17 weapons, 32 kills |
| `SquadDeathMatch0` | As Team Deathmatch, for four teams | A team has 50 kills |
| `RushLarge0` | Four stages with two stations each, 75 lives | The attackers destroy the last stage or have no lives |
| `SquadRush0` | Two stages, 20 lives. The mode uses the first station of a stage only | As Rush |

The logic, teams, score, screens and voices are prefabs of the game (`gameplay/gamemodes/conquest`, `gameplay/level_setups/...`). The mode of a map holds only what differs between maps.

### Positions

`LevelModeSetup` calculates the positions from the two sides of the map, in metres along x and z. The mode follows the longer side:

- The bases stand 3/8 of the longer side from the middle, 250 m at most. The flags or stages lie between them.
- The combat area is the whole rectangle. In Conquest each team has its own shape for it, and in Rush also each stage, so that one can change alone.
- Each base, flag, zone and stage has 8 spawns.
- A flag has a radius of 10 m. On a map below about 120 m (Conquest Large) or 92 m (Conquest Small) the circles end where they would touch.

### Partitions

Each mode has its own bundle, which the level loads when the server starts the mode:

- `levels/<name>/<mode>` is the `SubWorldData`. It links the prefabs to spawns and areas, and it holds their fixed values in its interface: tickets, cameras of the spawn screen, the places of the Rush stations.
- `levels/<name>/<mode>/objects` is the world part with the objects: `ReferenceObjectData` for prefabs, `VolumeVectorShapeData` for the combat areas and the zones, and a `UICombatAreaEntityData` for each combat area. That one shows the outside of the area on the minimap, with a picture that all modes share.
- `levels/<name>/<mode>/flag_a`, `base_us` and so on are prefabs with a flag or base, its fixed values and its spawns, so that they move together.
- `levels/<name>/<mode>/flag_a_spawn_1` and so on are prefabs with one `AlternateSpawnEntityData`. The interface takes the link `Spawn`. An editor shows objects that place a prefab, so a spawn is one. The spawns of the other modes are the same, placed in the world part.
- `levels/<name>/<mode>/stage_1_station_a` and so on are prefabs without objects that show the places of the Rush stations. The game makes the station from a value in the interface of the sub-world. The id of that field is `HashQuick` of the GUID of the object that places the prefab. An editor that moves the object writes the value: the place relative to the Rush prefab, which is 50 m below the ground.

A server of the unchanged game stops when a player deploys at a spawn that is in a prefab. A level that `port_level` makes from another engine's therefore has its flags, bases and spawns in the world part itself (`IsPlain`).

The prefab of a spawn has `AlwaysCreateEntityBusServer` and `InterfaceHasConnections` set. Without them the server finds no entity bus for the spawn and crashes at the deploy.

A spawn works only through its link. A copy of a spawn needs a copy of its links. To take one away in a running level, disable the entity in its prefab: the game crashes when a linked spawn has no entity.

### A new mode

Add a row to `s_Modes` in `RimeLib.Toolkit.Frostbite2_0/Authoring/LevelModes.cs`: the start setup and a function that places the prefabs. Read the links and fields from a stock level that has the mode. The bundle's registry must list every entity that the server sends to clients (`RegistryRules`), or the client crashes when the round starts.
