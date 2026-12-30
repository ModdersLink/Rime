# New levels

`create_level <request.json> <output-dir>` makes a level from nothing: ground, light and what a project puts in it. The build of a filled map is the same command with more content, so nothing of an earlier build is read back. Battlefield 3 only.

```json
{"id": "3b6f0c1e-0d5c-4c57-9a43-0b7f4f0a1c2d", "level": "MyMap", "title": "My map", "width": 512, "length": 512}
```

- `id`: every identifier of the level's objects derives from it. A new name or size keeps them.
- `level`: 3 to 32 letters, digits and `_`. The name of a stock level is refused.
- `width`, `length`: the playable area along x and z, 64 to 32768 m, with the origin in its middle.
- `world.placements`: placed objects. `variation` is the hash of an object variation's name.
- `terrain.edits`: strokes, as `build_level_bundle` takes them. On a new level a `paint` stroke can bring a layer to ground that does not have it.
- `subWorlds`: the sub-worlds of the level. Each has a `name` and `partitions`, the names of its partitions in the file `partitions`. They go into the bundle `Levels/<level>/<name>`, whose SubWorldData is in the partition with the name of the bundle. The level of Rime loads the sub-world with the game mode `mode`. A level in `partitions` has to refer to the bundle itself.
- `partitions`, `bundles`, `images`, `shaders`, `borders`: as for `build_level_bundle`. When `partitions` has the level itself, `levels/<level>/<level>`, Rime makes no partitions for the level, its ground and its light. The pictures are in the bundle `Win32/Chunks/<level>_menu`, the shaders in `Win32/Chunks/<level>_shaders`.
- `assets`: partition guids that the scripts of the level need. Their content comes into the level's bundle and gets network ids, so a mod can also spawn a vehicle from them.

A member that the command does not know is refused. The report `create_level.json` is beside the request, as the output folder is the `sb` folder of a mod. It names two superbundles, and the mod mounts both: `Win32/Levels/<level>/<level>` and `Win32/Chunks/<level>` with the streamed ground. The engine looks for chunks that it streams in the lists of the superbundles.

## Where the content comes from

The level's settings and ground materials come from Operation Firestorm (`levels/mp_012`), the light, sky and exposure from the day of Kharg Island as one set (`levels/mp_018/lighting/ve_mp018_night`). The template's ground, objects and minimap pictures are not used. The minimap has three small black pictures, so that MapEditor can put others in their place while the level runs. Everything that the level refers to is copied into its bundles, except what `win32/globals` and `win32/weapons` have.

The light in the shade is `SkyColor` (surfaces that look up) and `GroundColor` (surfaces that look down) of the outdoor light. The stock maps get it from Enlighten, which needs data calculated for all objects of a map. So it is the same everywhere on a new map: inside a building as bright as beside its wall. Objects also have no reflections of their surroundings, because the engine draws them only with Enlighten.

## Ground

The ground is a square with a side of 1024 m to 65536 m, the smallest power of 2 with 64 m around the playable area. It is flat at y = 64 m and goes up to 1024 m. Samples are 1 m apart on a square up to 8192 m, else 2 m.

A node of the terrain has 133 x 133 samples. A tree with the finest nodes everywhere would have more nodes than the engine can count (65535) and more memory than a server should need. So `TerrainWriter` keeps a coarser node where the samples that it leaves out change the ground by less than 5 cm, and by about one pixel outside the playable area. Inside it a node is at most 8 times coarser. The tree counts 4096 nodes more than it has. The engine takes them for craters and live edits on coarse ground, which needs finer nodes there. This needs a newer VU.

The visual layers are those of Operation Firestorm: layer 0 covers everything, 1 to 5 can be painted. Near the camera, each set of layers on a tile needs a shader of its own. Rime joins the sets that the game does not have from the shaders of the game (`GroundShaders`).
