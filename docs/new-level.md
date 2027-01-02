# New levels

`create_level <request.json> <output-dir>` makes a level from the partitions of a project: it makes the ground, and copies all that the partitions refer to. The build of a filled map is the same command with more content, so nothing of an earlier build is read back. Battlefield 3 only.

```json
{
  "level": "MyMap",
  "width": 512,
  "length": 512,
  "template": {
    "level": "levels/mp_012/mp_012",
    "terrain": "levels/mp_012/terrain/mp_012",
    "partitions": ["systems/terrain/noisetexture2d"],
    "superbundles": ["win32/globals", "win32/weapons"],
    "prefixes": ["animations/antanimations/"],
    "bundles": ["Settings_Win32", "UiPlaying"]
  },
  "partitions": "C:/project/partitions.json",
  "subBundles": [{"name": "Win32/Levels/MyMap/ConquestLarge0", "partitions": ["levels/mymap/conquestlarge0"]}]
}
```

- `level`: 3 to 32 letters, digits and `_`. The name of a stock level is refused.
- `width`, `length`: the playable area along x and z, 64 to 32768 m, with the origin in its middle.
- `template`: the level of the game that gives the new one what every level has.
  - `level` and `terrain`: its partition, and its terrain with the ground materials.
  - `partitions`: partitions that the engine asks a level for by their names, so nothing refers to them.
  - `superbundles`: those that the game loads with every level. Their content is not copied.
  - `prefixes`: the starts of the names of partitions that the game leaves to the bundle of each level, such as those of weapons.
  - `bundles`: the ends of the names of its bundles that every level has, for example settings, screens and music.
- `partitions`: a file of complete partitions, as for `build_level_bundle`. The LevelData of the level is in `levels/<level>/<level>`, and it refers to the terrain `Levels/<level>/Terrain/<level>`. Everything else that is the level's own is in the file too: the world part with the ground, the light and the placed objects.
- `subBundles`: as for `build_level_bundle`. Each has the partition with the name of the bundle, without `Win32/`. That one gets the registry.
- `blackTextures`: the names of TextureAssets in the file that get a small black picture, for what a mod replaces while the level runs.
- `terrain.edits`: strokes, as `build_level_bundle` takes them. On a new level a `paint` stroke can bring a layer to ground that does not have it.
- `bundles`, `images`, `shaders`, `borders`: as for `build_level_bundle`. The pictures are in the bundle `Win32/Chunks/<level>_menu`, the shaders in `Win32/Chunks/<level>_shaders`.
- `assets`: partition guids that the scripts of the level need. Their content comes into the level's bundle and gets network ids, so a mod can also spawn a vehicle from them.

A member that the command does not know is refused. The report `create_level.json` is beside the request, as the output folder is the `sb` folder of a mod. It names two superbundles, and the mod mounts both: `Win32/Levels/<level>/<level>` and `Win32/Chunks/<level>` with the streamed ground. The engine looks for chunks that it streams in the lists of the superbundles.

## Where the content comes from

The ground materials come from the terrain of the template. Its heights are not used. Everything that the level refers to is copied into its bundles, except what `superbundles` of the template have.

## Ground

The ground is a square with a side of 1024 m to 65536 m, the smallest power of 2 with 64 m around the playable area. It is flat at y = 64 m and goes up to 1024 m. Samples are 1 m apart on a square up to 8192 m, else 2 m.

A node of the terrain has 133 x 133 samples. A tree with the finest nodes everywhere would have more nodes than the engine can count (65535) and more memory than a server should need. So `TerrainWriter` keeps a coarser node where the samples that it leaves out change the ground by less than 5 cm, and by about one pixel outside the playable area. Inside it a node is at most 8 times coarser. The tree counts 4096 nodes more than it has. The engine takes them for craters and live edits on coarse ground, which needs finer nodes there. This needs a newer VU.

The visual layers are those of the template. With Operation Firestorm (`levels/mp_012`) layer 0 covers everything, 1 to 5 can be painted. Near the camera, each set of layers on a tile needs a shader of its own. Rime joins the sets that the game does not have from the shaders of the game (`GroundShaders`).
