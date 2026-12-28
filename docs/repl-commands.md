# RimeREPL command reference

Start `RimeREPL` in [Base](#base). Type `help` to see which commands you can run or `help build_sb` to inspect one command. The read–evaluate–print loop (REPL) keeps the current context between commands. Check the context before reusing a command from a script. For example, `build` adds a bundle in one context and writes files in another.

| From | Command | Result |
| --- | --- | --- |
| Base | `mount_game` | Registers a game and prints its mount ID. Stays in Base. |
| Base | `select_game` | Enters [Mounted game](#mounted-game) for that ID. |
| Anywhere | `select_target` | Enters Mounted game for a level and its bundles. Leaves the current context, including unfinished builds. |
| Base | `build_sb` | Starts a [Superbundle](#superbundle). |
| Superbundle | `build_bundle` | Opens a [Bundle](#bundle) in that superbundle. |
| Bundle | `build` | Adds the bundle to the superbundle and returns to Superbundle. |
| Superbundle | `build` | Writes the files and returns to Base. |
| Any | `exit` | Returns to the parent without running `build`. Ends the session in Base. |

See [common commands](#common-commands) for target selection, [running scripts](#running-scripts) for automation and [intermediate formats](intermediate-formats.md) for what survives conversion.

## Inspect a level

Replace the installation directory with your own. The example uses Battlefield 3 on Frostbite 2 (FB2). Run the first command and use the ID it prints in place of `1` in the next command.

```text
mount_game "/games/Battlefield 3" Frostbite2_0
select_game 1
mount_sb win32/levels/mp_subway/mp_subway true
list_mounted_bundles
list_partitions
exit
list_games
```

`mount_sb` with `true` mounts the superbundle and its bundles. Check that the expected bundles appear before you inspect partitions. After `exit`, `list_games` should still show the game. Use `dismount_game` in Base to remove it.

## Build from mounted games

1. Mount the source and target games in Base. Use `list_games` to confirm their IDs.
2. Run `build_sb` with the target engine and output directory. When multiple mounts match the engine, pass both the `cas` value and the target ID. For example, `build_sb example Frostbite2_0 ./out false 2` selects mount 2.
3. In Superbundle, configure conversion before you open a bundle with `build_bundle`.
4. In Bundle, declare dependencies before adding content. Give commands that read the source game its source ID. Check the result with `list_partitions`, `list_resources` and `list_chunks`.
5. Run `build` to add the bundle to the superbundle. Repeat for other bundles. Use `list_bundles` to confirm which ones you added.
6. In Superbundle, run `build` to write the files and return to Base.

**Before leaving a builder**, finish any work you want to keep. Neither `exit` nor `select_target` runs `build`.

## Bake the indirect light of a level

The light baker calculates how the sun, the sky and the lamps of a Battlefield 3 level light its surroundings, also where a wall or a lamp breaks. Three steps make a mod with this light. Each step reads only the files of the step before, so an exported level can be baked again without the game.

1. Write the level into a folder of its own, with all of its game modes:

   ```text
   mount_game "/games/Battlefield 3" Frostbite2_0
   select_game 1
   export_light_scene levels/mp_001/mp_001 ./scene
   exit
   ```

   The command mounts the superbundles that the level needs.

2. Bake it with the program `LightBaker` from `Utils/LightBaker`. On a GeForce RTX 5090, which has ray tracing by Vulkan, this took 16 seconds for Donya Fortress and 93 seconds for Grand Bazaar, without the game modes:

   ```text
   LightBaker ./scene/mp_001.scene ./light
   ```

   It takes the first such card. If there is none, it takes a card without ray tracing that has its own memory, which takes about three times as long. `device=TEXT` chooses the card with TEXT in its name, also one that shares the memory of the processor. Without a card the processor does the work. With 16 threads that took 28 times as long for Donya Fortress.

3. Pack the result into a mod, back in Rime:

   ```text
   build_light_grid levels/mp_001/mp_001 ./light ./mods/light_mp_001
   ```

   A number at the end multiplies the light of the sky, the sun and the lamps. Without one it is 1. These numbers make the baked light of a stock map as bright as the light that the map was made with:

   | Map | Strength |
   | --- | --- |
   | Donya Fortress (`xp2_palace`) | 1.13 |
   | Grand Bazaar (`mp_001`) | 1.25 |
   | Operation Firestorm (`mp_012`) | 1.39 |
   | Caspian Border (`mp_007`) | 1.43 |
   | Seine Crossing (`mp_011`) | 1.6 |
   | Noshahr Canals (`mp_017`) | 1.8 |

   To change it later without a new pack, change the numbers of `LightGrid:SetStrength(sky, sun, lamps)` in `ext/Client/__init__.lua` of the mod. Light that the editor of VU baked has the strength 1. There it is the number `strength` of `light` in `ext/Shared/__init__.lua` of the built mod, and the next bake writes 1 again.

To build the baker for a computer without .NET, run `dotnet publish Utils/LightBaker -c Release -r win-x64 --self-contained true -o ./LightBaker`, or with `linux-x64`. The folder holds all that it needs but the driver of the graphics card. Windows also needs the Microsoft Visual C++ Redistributable (x64).

Add the mod to the server beside the others. It loads the light with the level and changes nothing else. The [light grid](formats/light-grid.md) format describes the files.

**A map of the editor** and a stock level that a project of the editor changes go the same way. Build the project first, then give the folder of the built mod. The second value is the level of detail, 1 is the usual one:

```text
export_light_scene levels/mymap/mymap ./scene 1 ./mods/MyMap
```

The scenes have the ground, the placed objects and the changed objects and values of the project. Of a stock level, only the game mode of the project gets a scene. The command says which changes it leaves out, and writes how many they are into `notes.txt` beside the scenes. A surface whose material the project changes keeps its old colour in the scene. The files of the mod stay mounted, so start Rime again before you export another project or the stock level.

Bake again after each change of buildings, ground, lamps or sun.

## Reading the signatures

A command signature links to its implementation. The [argument parser](../RimeLib.Cmd/CommandUtils.cs) reads values in order. For example, `mount_game <path> <engine> [auto_mount=false]` requires the path and engine. To mount all content, add `true` as the third value.

- Type only values. Angle brackets mark required values. Square brackets mark optional values. You can omit trailing values. Rime ignores extra arguments.
- An omitted optional value uses the default after `=` or stays unset if none appears. `NaN` means no numeric override.
- Separate text arguments with spaces. Tabs do not separate arguments. Enclose paths with spaces in double quotes, use `""` for an empty string and `\"` for a literal double quote. A backslash just before a closing quote escapes it.
- Use `true` or `false` for booleans and a decimal point for fractions. Commands and [enum names](#enum-values) ignore case. String filters can be case-sensitive.
- Names identify game content unless the argument specifies a file or directory. A globally unique identifier (GUID) looks like `00000000-0000-0000-0000-000000000000`.
- A partition holds an EBX object graph. Its dependency closure includes the assets it references. Content-addressable storage (CAS) lets a build refer to payloads by hash.

## Running scripts

Choose the input mode by how you want to handle failures. Keep the process open when later commands need the current context.

### Command files and pipes

Use `RimeREPL commands.txt NAME=value` to run a file. Rime substitutes `%NAME%` from command-line assignments or the environment. **A file stops on failure.** Put `DROP` on a line by itself to request an interactive session in Base after the file finishes.

Pipe one command per line to `RimeREPL` to continue after failures. A later command can run in an unexpected context if an earlier command failed.

Both modes trim lines and skip blank lines and lines starting with `#`. Unless quiet mode is active, expect `> command`, the command output, `[failed]` on failure, `[time]` and `<<< done`.

### JSON requests over standard input

Use `RimeREPL --json` without a commands file. Send one JavaScript Object Notation (JSON) object per line. Comments starting with `#` are invalid. Each request needs a numeric or string `id` and a `command`. If supplied, `args` must be an array of strings, even for numbers and booleans.

The first line requests help. The second selects a target and leaves the current context. Its argument is inline JSON encoded as a string. Commands that read request files still expect file paths.

```text
{"id":1,"command":"help","args":["build_sb"]}
{"id":2,"command":"select_target","args":["{\"game\":\"/games/Battlefield 3\",\"engine\":\"Frostbite2_0\",\"level\":\"win32/levels/mp_subway/mp_subway\",\"bundles\":[]}"]}
```

Read one reply per request from standard output. Match the echoed `id` and check `ok`. On failure, read `error.code` and `error.message`. A `report` path can appear even on failure. Command text such as help goes to standard error. Use `-q` or `--quiet` to suppress diagnostics.

Add `"progress": true` to a request to follow a long command, such as `port_level`. Lines with the `id` and `progress` then come before the reply, which is the first line with `ok`. `percent` goes from 0 to 100 and never back, and `step` says what is being done.

```text
{"id":3,"command":"port_level","args":["levels/mp_006cq","levels/mp_subway/mp_subway","/maps"],"progress":true}
{"id":3,"progress":{"percent":15,"step":"Converting model 1 of 235"}}
{"id":3,"ok":true}
```

See [Program.cs](../Utils/RimeREPL/Program.cs) for the line protocol and command-file options.

## Common commands

These commands work in every context.

[Common command registration](../RimeLib.Cmd/ExecutionContext.cs)

### [`help [command]`](../RimeLib.Cmd/Commands/Common/HelpCommand.cs)

List commands in the current context or show the signature and help for one command.

- `command` (text). Command in this context.

### [`exit`](../RimeLib.Cmd/Commands/Common/ExitCommand.cs)

Leave this context without building. In Base, end the session.

### [`select_target <target>`](../RimeLib.Cmd/Commands/Common/SelectTargetCommand.cs)

**The three games last used stay mounted.** They are the targets last selected and the whole game that `create_level` reads. Selecting another target drops the oldest of them before Rime attempts the new mount. Every `select_target` leaves any unfinished build. See [JSON requests](#json-requests-over-standard-input) for a complete example.

Enter Mounted game and mount the shared superbundles, level, requested bundles and all superbundles with chunks.

- `target` (text). Inline JSON object.

Supply the installation directory (`game`), `engine`, `level` and a `bundles` array, which can be empty. Optional `superbundles` adds containers. Optional `folders` lists folders with superbundles that are not of the game, at `Win32/<name>.sb`. The level can be in one of them. Optional `selection` distinguishes later content choices.

Rime resolves `game` from the working directory. It lowercases level and bundle paths, normalizes slashes and add `win32/` when absent. Rime mounts the level as both a superbundle and a bundle. Reuse requires the same resolved game path, engine, normalized level and bundle lists, and `selection`.

## Base

Mounting a game assigns it an ID. Selecting that ID opens its content commands. To start a build, stay in Base.

- [Mount and select games](#mount-and-select-games)
- [Generate levels and start builds](#generate-levels-and-start-builds)
- [Export editor definitions](#export-editor-definitions)

[Base command registration](../RimeLib.Cmd/Contexts/BaseContext.cs)

### Mount and select games

#### [`mount_game <path> <engine> [auto_mount=false]`](../RimeLib.Cmd/Commands/Base/MountGameCommand.cs)

Register a game and print its mount ID. Stay in Base.

- `path` (directory). Installation directory.
- `engine` (EngineType). Game engine.
- `auto_mount` (boolean). Mount all superbundles and their contained bundles.

#### [`list_games`](../RimeLib.Cmd/Commands/Base/ListGamesCommand.cs)

List mounted games and their IDs.

#### [`select_game <id>`](../RimeLib.Cmd/Commands/Base/SelectGameCommand.cs)

Enter Mounted game for the selected ID.

- `id` (integer). Mount ID.

#### [`dismount_game <id>`](../RimeLib.Cmd/Commands/Base/DismountGameCommand.cs)

Dismount a mounted game.

- `id` (integer). The ID of the game to dismount.

### Generate levels and start builds

If several mounts match the target engine, you must supply `cas` and an explicit `target` ID.

#### [`build_sb <name> <engine> <output_path> [cas=false] [target=0]`](../RimeLib.Cmd/Commands/Base/BuildSbCommand.cs)

A mounted target supplies the catalog and is needed for `add_cas_chunk`, `cap_texture`, `strip_sb_level_chunks` and `clone_sb_chunks`.

Create the output directory and enter Superbundle. With `target=0`, Rime uses the only matching mount or builds without one if none match.

- `name` (text). The name of the superbundle to build.
- `engine` (EngineType). Target engine.
- `output_path` (directory). Output directory. Rime creates it if necessary.
- `cas` (boolean). Use content-addressable storage.
- `target` (integer). Matching mount ID.

#### [`build_level <recipe>`](../RimeLib.Cmd/Commands/Base/BuildLevelCommand.cs)

The recipe’s `game` must be mounted (default ID 1). The recipe calls `build_sb` without a target, so multiple mounts for its engine are ambiguous.

Build a superbundle from a JSON level recipe. Rime derives each bundle’s registry and mesh variation database from its content.

- `recipe` (file). Level recipe in JSON format.

#### [`generate_level <game> <engine> <superbundle> <output> [cas=false] [patches]`](../RimeLib.Cmd/Commands/Base/GenerateLevelCommand.cs)

Write a separate `.sb` and `.toc` for a level. Rime reads the installed game files without modifying them and applies any `.rimepatch` files in order.

- `game` (directory). Installation directory.
- `engine` (EngineType). The game's engine.
- `superbundle` (text). The level's superbundle, e.g. win32/levels/mp_subway/mp_subway.
- `output` (directory). The folder for `.sb` and `.toc` files under the superbundle’s own path. Choose a directory outside the game.
- `cas` (boolean). Write a CAS superbundle (refers to the game's CAS data) rather than non-CAS (everything inline).
- `patches` (text). List `.rimepatch` files in load order, separated by `;`. Omit this argument for the shipped level.

#### [`build_light_grid <level_partition> <tables> <mod> [strength=1] [superbundle]`](../RimeLib.Cmd/Commands/Base/BuildLightGridCommand.cs)

Pack the tables that the light baker made for a level into a mod, which loads them with the level. See [Bake the indirect light of a level](#bake-the-indirect-light-of-a-level).

- `level_partition` (text). The path to the level partition.
- `tables` (directory). The output folder of the light baker.
- `mod` (directory). The folder of the mod.
- `strength` (float). A factor for the light of the sky, the sun and the lamps. [Bake the indirect light of a level](#bake-the-indirect-light-of-a-level) has the numbers for some stock maps.
- `superbundle` (text). The name of the superbundle. Without one it is `lightgrid_LEVEL`. Two mods for one map need different names.

The file `light.json` in the folder of the mod has the level, the names of the superbundle and its bundle, and the strength.

### Merge a catalog

#### [`merge_catalog <catalog> [limit=0]`](../RimeLib.Cmd/Commands/Base/MergeCatalogCommand.cs)

Copy the small `.cas` files of a catalog together, one that `port_level` or `build` made (see [Share a catalog](port-level.md#share-a-catalog)). Files of more than half the limit stay as they are. No game has to be mounted.

- `catalog` (text). The path of the `.cat` file.
- `limit` (integer). The most megabytes of a new file. The default is 1000.

### Export editor definitions

#### [`list_material_nodes <output>`](../RimeLib.Cmd/Commands/Base/ListMaterialNodesCommand.cs)

Write the editor palette as JSON. Include supported and rejected material expression operations and their pins.

- `output` (text). The JSON file to write.

#### [`write_typescript <output>`](../RimeLib.Cmd/Commands/Base/WriteTypescriptCommand.cs)

Write TypeScript declarations for `inspect_shader`, `generate_surface`, `inspect_animation` and `catalog_assets` requests and the `inspect_animation` report.

- `output` (text). The .ts file to write.

## Mounted game

Mount a superbundle before mounting its bundles. `list_bundles` shows available bundles. Only `list_mounted_bundles` confirms which ones you have mounted.

Command availability depends on loaded engine assemblies. Compared with FB2, Frostbite 2013.2 (Battlefield 4, BF4) omits `dump_level_meshes`, `dump_level_placements`, `export_light_scene`, `export_terrain_heightmap`, `export_terrain_layer` and `preview_terrain_heightmap`. Frostbite 2014.4 can list raw content but lacks the asset codecs. Even a registered command can fail if the required implementation or data is missing.

Commands with `<input> <output>` read a JSON request **file** and write to an output **directory**. See [asset requests](asset-requests.md) and the [JSON command implementation](../RimeLib.Cmd/JsonCommand.cs).

- [Find and mount content](#find-and-mount-content)
- [Inspect bundles and chunks](#inspect-bundles-and-chunks)
- [Find and export partitions](#find-and-export-partitions)
- [List and export resources](#list-and-export-resources)
- [Compare files and check writers](#compare-files-and-check-writers)
- [Check conversions between games](#check-conversions-between-games)
- [Inspect and build assets](#inspect-and-build-assets)
- [Create and mount catalogs](#create-and-mount-catalogs)
- [Analyze level content](#analyze-level-content)
- [Inspect meshes and textures](#inspect-meshes-and-textures)
- [Inspect and regenerate shaders](#inspect-and-regenerate-shaders)
- [Read and edit terrain](#read-and-edit-terrain)
- [Inspect and convert physics](#inspect-and-convert-physics)
- [Inspect and edit animation banks](#inspect-and-edit-animation-banks)

[Mounted game command registration](../RimeLib.Cmd/Contexts/GameContext.cs)

### Find and mount content

#### [`list_sb`](../RimeLib.Cmd/Commands/Game/ListSbCommand.cs)

List all available superbundles.

#### [`mount_sb <name> [auto_mount=false]`](../RimeLib.Cmd/Commands/Game/MountSbCommand.cs)

Mount the superbundle.

- `name` (text). The name of the superbundle to mount.
- `auto_mount` (boolean). Mount all contained bundles or not.

#### [`mount_standalone_sb <name> <path> [auto_mount=false]`](../RimeLib.Cmd/Commands/Game/MountStandaloneSbCommand.cs)

Mount the standalone superbundle from the filesystem.

- `name` (text). The name of the superbundle to mount.
- `path` (file). The path to the superbundle (.sb file) on the filesystem.
- `auto_mount` (boolean). Mount all contained bundles or not.

#### [`list_mounted_sb`](../RimeLib.Cmd/Commands/Game/ListMountedSbCommand.cs)

List all mounted superbundles.

#### [`list_sb_bundles <superbundle>`](../RimeLib.Cmd/Commands/Game/ListSbBundlesCommand.cs)

List bundle IDs from the superbundle’s table of contents, one per line, after applying the patch layer.

- `superbundle` (text). The superbundle name, e.g. win32/levels/mp_017/mp_017.

#### [`list_bundles`](../RimeLib.Cmd/Commands/Game/ListBundlesCommand.cs)

List all available bundles.

#### [`mount_bundle <name>`](../RimeLib.Cmd/Commands/Game/MountBundleCommand.cs)

Mount the bundle.

- `name` (text). The name of the bundle to mount.

#### [`mount_all_bundles`](../RimeLib.Cmd/Commands/Game/MountAllBundlesCommand.cs)

Mount all available bundles.

#### [`list_mounted_bundles`](../RimeLib.Cmd/Commands/Game/ListMountedBundlesCommand.cs)

List all mounted bundles.

#### [`where_is <name> [destination]`](../RimeLib.Cmd/Commands/Game/WhereIsCommand.cs)

Find the bundle and superbundle that contain a partition or resource.

- `name` (text). Partition or resource name, e.g. levels/coop_009/architecture/wirelightsblink.
- `destination` (file). Output JSON file.

### Inspect bundles and chunks

#### [`list_sb_chunks <super_bundle>`](../RimeLib.Cmd/Commands/Game/ListSbChunksCommand.cs)

List all chunks of the given superbundle.

- `super_bundle` (text). Superbundle name.

#### [`list_bundle_chunks <bundle>`](../RimeLib.Cmd/Commands/Game/ListBundleChunksCommand.cs)

List all chunks present in a specific bundle.

- `bundle` (text). Bundle name.

#### [`list_bundle_partitions <bundle>`](../RimeLib.Cmd/Commands/Game/ListBundlePartitionsCommand.cs)

List all partitions present in a specific bundle.

- `bundle` (text). Bundle name.

#### [`list_bundle_resources <bundle>`](../RimeLib.Cmd/Commands/Game/ListBundleResourcesCommand.cs)

List all resources present in a specific bundle.

- `bundle` (text). Bundle name.

#### [`dump_bundle_chunk_meta <bundle>`](../RimeLib.Cmd/Commands/Game/DumpBundleChunkMetaCommand.cs)

Show each chunk’s GUID and asset name hash (`h32`) in a mounted bundle. Zero means the metadata is missing.

- `bundle` (text). Bundle name.

#### [`list_chunks`](../RimeLib.Cmd/Commands/Game/ListChunksCommand.cs)

List all mounted chunks.

#### [`list_duplicate_chunks`](../RimeLib.Cmd/Commands/Game/ListDuplicateChunksCommand.cs)

List all mounted duplicate chunks.

#### [`dump_chunk <id> <destination>`](../RimeLib.Cmd/Commands/Game/DumpChunkCommand.cs)

Export the chunk to a file.

- `id` (GUID). The ID of the chunk to dump.
- `destination` (file). The destination file name where the chunk will be dumped to.

### Find and export partitions

#### [`list_partitions`](../RimeLib.Cmd/Commands/Game/ListPartitionsCommand.cs)

List all mounted partitions.

#### [`find_partitions <types> [superbundles] [prefixes] [destination]`](../RimeLib.Cmd/Commands/Game/FindPartitionsCommand.cs)

List mounted partitions whose primary instance matches any requested type. Optionally restrict the search by superbundle or name prefix. Level templates use this query.

- `types` (text). Comma-separated primary instance type names. Names are case-sensitive. A trailing `*` matches a prefix, for example `SoldierWeapon*`.
- `superbundles` (text). Comma-separated superbundles that carry them, e.g. win32/xp4weapons, or - for any.
- `prefixes` (text). Comma-separated name prefixes, e.g. persistence/unlocks/, or - for any.
- `destination` (file). A file to write the names to, one per line.

#### [`find_partition_by_guid <guid>`](../RimeLib.Cmd/Commands/Game/FindPartitionByGuidCommand.cs)

Requires `IPartitionConverter`.

Print the name of the mounted partition with the given partition GUID, and the bundles holding it.

- `guid` (text). The partition GUID.

#### [`dump_partition <name> <destination>`](../RimeLib.Cmd/Commands/Game/DumpPartitionCommand.cs)

Export the partition to a file.

- `name` (text). The name of the partition to dump.
- `destination` (file). The destination file name where the partition will be dumped to.

#### [`dump_partition_by_guid <guid> <destination>`](../RimeLib.Cmd/Commands/Game/DumpPartitionByGuidCommand.cs)

Export the partition to a file.

- `guid` (GUID). The guid of the partition to dump.
- `destination` (file). The destination file name where the partition will be dumped to.

#### [`dump_partition_json <name> <destination> [formatting=None]`](../RimeLib.Cmd/Commands/Game/DumpPartitionJsonCommand.cs)

Requires `IPartitionConverter`.

Export the partition to a JSON file.

- `name` (text). The name of the partition to dump to JSON.
- `destination` (file). The destination file name where the partition will be dumped to.
- `formatting` (Formatting). How to format the generated JSON file. Default: None.

#### [`dump_partition_json_by_guid <guid> <destination> [formatting=None]`](../RimeLib.Cmd/Commands/Game/DumpPartitionJsonByGuidCommand.cs)

Requires `IPartitionConverter`.

Export the partition to a JSON file.

- `guid` (GUID). The name of the partition to dump to JSON.
- `destination` (file). The destination file name where the partition will be dumped to.
- `formatting` (Formatting). How to format the generated JSON file. Default: None.

#### [`dump_mounted_partitions_json <destination> [formatting=None]`](../RimeLib.Cmd/Commands/Game/DumpMountedPartitionsJsonCommand.cs)

Requires `IPartitionConverter`.

Export all mounted partitions to JSON files.

- `destination` (directory). The destination directory where the partitions will be dumped to.
- `formatting` (Formatting). How to format the generated JSON files. Default: None.

#### [`dump_ebx_layout <name> <destination>`](../RimeLib.Cmd/Commands/Game/DumpEbxLayoutCommand.cs)

Export an EBX partition's declared type/field layout as JSON.

- `name` (text). Partition name, e.g. levels/mp_001/terrain/mp001_terrain/mp001_terrain.
- `destination` (file). Output JSON file.

#### [`dump_int_fields <destination> [max_partitions=0]`](../RimeLib.Cmd/Commands/Game/DumpIntFieldsCommand.cs)

Requires `IPartitionConverter`.

Export every 32-bit integer field value in every mounted partition, keyed by declaring type and field, for hash-field detection.

- `destination` (directory). Destination directory.
- `max_partitions` (integer). Stop after this many partitions (0 = all). For smoke tests.

#### [`dump_name_sources <destination> [max_partitions=0]`](../RimeLib.Cmd/Commands/Game/DumpNameSourcesCommand.cs)

Requires `IPartitionConverter`. Execution needs the FB2 `IEbxNameTable`.

Export names from partitions, resources, bundles, EBX type, field and string tables, and Ant rigs. Include known hashes for building a reverse lookup table.

- `destination` (directory). Destination directory for the name-source dump.
- `max_partitions` (integer). Stop after this many partitions (0 = all). For smoke tests.

### List and export resources

In Mounted game, calling `list_resources` without a type returns no entries. In Bundle, the same name lists all added resources.

#### [`list_resources [resource_search=""]`](../RimeLib.Cmd/Commands/Game/ListResourcesCommand.cs)

List resources of an exact type such as `DxTexture`. Omitting the filter prints no entries.

- `resource_search` (text). Resource type name.

#### [`list_resources_of_type <type>`](../RimeLib.Cmd/Commands/Game/ListResourcesOfTypeCommand.cs)

List resources whose type matches the exact spelling supplied.

- `type` (text). The resource type to list.

#### [`list_resources_of_type_json <type> <destination>`](../RimeLib.Cmd/Commands/Game/ListResourcesOfTypeJsonCommand.cs)

Write the matching resource names and metadata to JSON. Type matching is case-sensitive.

- `type` (text). The resource type to list, e.g. ShaderDatabase.
- `destination` (file). Output JSON file.

#### [`dump_resource <name> <destination>`](../RimeLib.Cmd/Commands/Game/DumpResourceCommand.cs)

Write the first variant’s payload to the file. Print metadata as hexadecimal when available.

- `name` (text). The name of the resource to dump.
- `destination` (file). The destination file name where the resource will be dumped to.

#### [`dump_resource_with_chunks <name> <destination>`](../RimeLib.Cmd/Commands/Game/DumpResourceWithChunksCommand.cs)

Write a MeshSet and its external geometry chunks, or a DxTexture, Ps3Texture or ITexture and its texture chunk, to a directory.

- `name` (text). The name of the resource to dump.
- `destination` (directory). Output directory.

#### [`dump_swf_json <name> <destination>`](../RimeLib.Cmd/Commands/Game/DumpSwfJsonCommand.cs)

Write the `SwfMovie` header and tag table as JSON. Each tag includes its type, offset, length and raw hexadecimal data. For editable XML, extract the Scaleform `.gfx` with `dump_resource`, then run `ffdec -swf2xml`.

- `name` (text). The name of the SwfMovie resource to dump.
- `destination` (file). The destination .json file.

### Compare files and check writers

Use a file comparison to test candidate output. A round trip instead tests whether Rime can read and rewrite mounted data without changing its bytes.

#### [`compare_resource <name> <candidate> [id=1]`](../RimeLib.Cmd/Commands/Game/CompareResourceCommand.cs)

Requires `ITerrainDecalsConverter`.

Compare a file with the mounted resource byte for byte. Also compare the metadata that tells the engine how to read the payload.

- `name` (text). The resource name, as the game knows it.
- `candidate` (file). The candidate file to compare against it.
- `id` (integer). Accepted but unused. The current game supplies the comparison data.

#### [`compare_resources <manifest> <destination> [id=1]`](../RimeLib.Cmd/Commands/Game/CompareResourcesCommand.cs)

Requires `ITerrainDecalsConverter`.

Compare candidate files with the mounted resources of the same names. Pass a JSON object mapping resource names to file paths. Rime writes a JSON verdict per name.

- `manifest` (file). JSON object mapping each resource name to a candidate file path.
- `destination` (file). Output JSON file.
- `id` (integer). Accepted but unused. The current game supplies the comparison data.

#### [`check_resource_cookies`](../RimeLib.Cmd/Commands/Game/CheckResourceCookiesCommand.cs)

Check each supported resource’s 16-byte metadata record (cookie). Report by type whether the declared sizes match the payload and whether the record writes back unchanged.

#### [`round_trip_resources [type] [list=3] [dump]`](../RimeLib.Cmd/Commands/Game/RoundTripResourcesCommand.cs)

Rewrite mounted resources with known structures. Report exact byte matches by type and identify types without a structure.

- `type` (text). Only this resource type.
- `list` (integer). How many differing resources to list per type.
- `dump` (directory). A directory to write every differing resource to: &lt;name&gt;.bin as read, .meta and .out as written.

#### [`round_trip_partitions <name> [limit=0] [output]`](../RimeLib.Cmd/Commands/Game/RoundTripPartitionsCommand.cs)

Read and rewrite a partition or an entire bundle’s partitions. Compare the output with the shipped bytes.

- `name` (text). A bundle name (e.g. win32/levels/mp/mp_siege/conquestlarge0) or a partition name.
- `limit` (integer). How many partitions to try at most (0 = all).
- `output` (directory). Directory to write differing partitions to (shipped and written), for inspection.

#### [`round_trip_writers [havok_dump_dir] [limit=0]`](../RimeLib.Cmd/Commands/Game/RoundTripWritersCommand.cs)

Read mounted assets, serialize them again and compare bytes.

- `havok_dump_dir` (directory). Directory to dump HavokPhysicsData payloads into, for offline work.
- `limit` (integer). Cap on how many resources of each kind to test (0 = all).

#### [`verify_superbundle <path> [list=10]`](../RimeLib.Cmd/Commands/Game/VerifySuperbundleCommand.cs)

Mount matching game bundles first. Missing matches report `no retail namesake`. The verified superbundle stays mounted.

Mount the built superbundle and compare each partition, resource and chunk byte for byte with the game’s bundles of the same name.

- `path` (file). The built superbundle's .sb file.
- `list` (integer). How many differences to list.

### Check conversions between games

Select the source game first. Pass the target mount ID to the check. See [intermediate formats](intermediate-formats.md) for what each target can represent.

#### [`check_partition_conversion <target> <name> [top=15]`](../RimeLib.Cmd/Commands/Game/CheckPartitionConversionCommand.cs)

The target must provide `IEbxTypeLibrary` (FB2).

Convert one partition or all partitions in a bundle by type and field name. Write and reread the target EBX to identify values the target cannot represent. Same-engine conversion must reproduce the source writer’s output.

- `target` (integer). Target mount ID.
- `name` (text). A bundle name (e.g. win32/levels/mp/mp_prison/mp_prison) or a partition name.
- `top` (integer). How many entries to list per kind of loss.

#### [`check_mesh_conversion <target> [list=3] [chunks=false]`](../RimeLib.Cmd/Commands/Game/CheckMeshConversionCommand.cs)

Check that each mounted MeshSet writes back unchanged through the shared model. Fit the model to the target, write it with the target codec and read it back. Report what the target cannot represent.

- `target` (integer). Target mount ID.
- `list` (integer). How many MeshSets to list per failure.
- `chunks` (boolean). Also repack each LOD's chunk to its own vertex layouts, which must give the same bytes.

#### [`check_texture_conversion <target> [list=3] [chunks=false]`](../RimeLib.Cmd/Commands/Game/CheckTextureConversionCommand.cs)

Fit every mounted texture to the target formats and streaming groups. Write and reread each texture with the target codec. Report format conversions, group mappings and failures.

- `target` (integer). Target mount ID.
- `list` (integer). How many textures to list per failure.
- `chunks` (boolean). Also read each texture's chunk, which must be the size its header gives.

### Inspect and build assets

#### [`catalog_assets <input> <output>`](../RimeLib.Cmd/Commands/Game/CatalogAssetsCommand.cs)

Search the installed partition index. Supply an absolute cache folder. Optional fields are `search`, `category`, `type`, `offset` (default 0) and `limit` (default 100). Both numbers must be nonnegative. Rime caps `limit` at 500. An empty category selects assets from the high-level categories. The textures that the ground of a level shows are in `Ground textures`, the other ones in `Textures`. With `meshes`, the instances of the meshes of an object, the list has only the object variations that one superbundle has for all of them, and `source` is that superbundle. `category` does not count then. Read `catalog.json` for results and indexing status. A vehicle has `vehicle` with its `icon` on the map, which says what kind it is, and the `identifier` of its name in the menus. `motionBuilder` is the number of the builder of weapon motions, as `build_weapon_motions` writes it.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`inspect_asset <input> <output>`](../RimeLib.Cmd/Commands/Game/InspectAssetCommand.cs)

Write `summary`, `editor`, `effective` and `materials` to `asset.json`. With an editor, `import=true` merges fixed flags and connection changes, and with `previous` also the [material edits](asset-requests.md#keep-material-edits-on-a-refresh). The effective editor applies `library` and is null when no editor is supplied. `materials` is null unless a merge changed them.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`build_asset <input> <output>`](../RimeLib.Cmd/Commands/Game/BuildAssetCommand.cs)

Build and verify an FB2 asset superbundle. Pass a request file whose `asset` names the Blender or effective document. Relative paths resolve from the request directory. Writes `build.json`.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`build_weapon_model <input> <output>`](../RimeLib.Cmd/Commands/Game/BuildWeaponModelCommand.cs)

Build the mesh and materials of an asset for the records of an FB2 weapon or projectile, without a blueprint. The request is that of `build_asset` with `model`: an `id` of letters, digits and dashes that names this build, and a `use`. `Held` binds the bones to the joints of the weapon skeleton by name, and geometry without weights follows `Wep_Root`. `Projectile` makes a rigid mesh. `Attachment` is a part for a weapon: when only `Wep_Root` moves it, the mesh is rigid in the space of the document, and `place` gives the document's origin relative to `Wep_Root` as left, up, forward and trans. When another joint moves a part of it, it is bound as with `Held` and `place` is null. `Reticle` is the picture in a sight: a rigid mesh that is see-through and glows in the color of its material, where the brightness of the picture is how solid it is. Rime compiles its shader programs itself, so the output has none of the game's. The scopes of the game have their reticle in the model for aiming. To replace it, give the partition of that model as `scope`. The output then also has the [model without its reticle](formats/shaders-and-materials.md#take-the-reticle-out-of-a-scope), and the game must load it after the bundle that has the scope. A level keeps the builds it loaded, so give every build its own `id`. Rime writes `build.json`, whose `weaponModel` has the `bundle`, the `mesh` reference, the used `joints`, `place` and `scope`, the reference to the model without a reticle. `scope` is null when the model of the game shows none.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`build_vehicle_model <input> <output>`](../RimeLib.Cmd/Commands/Game/BuildVehicleModelCommand.cs)

Build the mesh with moving parts, the materials and the physics of an asset for the records of an FB2 vehicle or its wreck, without a blueprint. The request is that of `build_asset` with `vehicle`:

| Member | Meaning |
| --- | --- |
| `id` | Letters, digits and dashes that name this build. A level keeps the builds it loaded, so give every build its own |
| `base` | The partition of the stock vehicle, or of its wreck. The model keeps its part numbers, the physical materials of its parts and a copy of its level of detail group |
| `use` | `Vehicle` (the default) for a vehicle or a wreck. `Inside` for what the people inside see in first person in place of the vehicle: the same parts without physics. `Track` for one track that runs around its wheels |
| `isBurnt` | Makes every material darker, for a wreck from the same objects |
| `parts` | The parts that are drawn. A part of the base that is not here is invisible |
| `hitOnly` | Objects of the parts that another model draws, such as a track. Bullets still hit them here |
| `track` | Only for `Track`: how many `joints` the skeleton of the stock track has, and its `wheels` |

A part has a `number`, which the health states of the vehicle's components call `PartIndex`, and `objects`, the ids of the document's parts that it draws. `origin` is the point of the document that becomes the origin of the part. `place` is where its component stands in the vehicle as left, up, forward and trans, and is only needed when that is not `origin` without a turn. `isTurned` turns the objects by a half around the up axis, for a wheel that is used on both sides. A number above those of the base takes its physical material from the base part `materialOf`. A part with `isKept` has a `place` and no `objects`: it looks as the part `materialOf` of the stock vehicle, with the stock materials, and bullets hit it there. The game draws the numbers 0 to 59.

A `Track` is the skinned mesh of a track component (`TrackComponentData`). It has one part, whose `place` is that of the component. Rime takes only the triangles on the side of the part's `origin`, so one object can have the tracks of both sides. A wheel has a `joint`, the index of its bone in the skeleton, a `place` where it rests in the space of the track, and `rest`, the height of the bone. The game moves the bone by how far the wheel is above `rest`. The part of the track below the middle of the wheels follows the two wheels beside it, and the rest stays. The game tells the material how far the track has run, from 0 to 1. The textures repeat along the axis (U or V) that goes along the track, and Rime calculates `turns` from the coordinates: how many times the picture passes for each metre that the vehicle drives forward. It is below zero when the coordinates run against the links, and 0 when they do not go around the track. `ScrollFactor` of the component is `turns` multiplied by the radius of the wheels.

The document's colliders on the objects are what the vehicle drives and collides with. They must be solid, so shapes of triangles are left out. Bullets hit the triangles of the parts. Rime writes `build.json`, whose `vehicleModel` has the `bundle`, the `mesh` reference, the `physics` reference to a HavokAsset (null for `Inside`), the `inside` reference to the blueprint of an inside view (null for `Vehicle`), the number of `parts`, and `turns` of a track (null for the others). The game modes of a level load into compartments of their own, and a bundle finds what it refers to only in its own compartment and in that of the level. So when only game modes have the vehicle, the bundle is named `beside_<hashes>_<id>`, with the hash (`HashQuick`) of the lowercase name, without `win32/`, of each bundle of the level that has the vehicle. Load it into the compartment of one of these.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`build_level_bundle <input> <output>`](../RimeLib.Cmd/Commands/Game/BuildLevelBundleCommand.cs)

Build `superbundle` from an optional `partitions` file and `world.placements`. A `terrain` request with nonempty `edits.strokes` adds `<superbundle>_terrain`. `images` ({`name`, `file`, optional `label` for error messages} of PNG files) adds `<superbundle>_menu` with the interface textures `name`, `name_small` and `name_unlock`. `bundles` lists the `.sb` files of finished superbundles, such as weapon models. Each needs its `.toc` beside it. The bundle with the name of its superbundle goes into the bundle of `superbundle`, and others, such as the poses of a soldier in a seat, stay apart. Imported textures with the same contents become one texture there, and textures that an older Rime wrote without compression are compressed. `world.mode` holds what refers to content that only a game mode of the level has: its own `placements`, the names of `partitions` and the indices of `bundles`, from 0. It goes into the bundle `<superbundle>_mode`, which a mod loads together with the bundle of the game mode, and the ids of its objects are in `world.mode` of the report. Writes `build_level_bundle.json` beside the request.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`create_level <input> <output>`](../RimeLib.Cmd/Commands/Game/CreateLevelCommand.cs)

Execution needs the FB2 `INewLevel`.

Make a level from nothing, with flat ground, light and game modes, in superbundles of its own. Writes `create_level.json` beside the request. See [New levels](new-level.md).

- `input` (file). JSON request.
- `output` (directory). The `sb` folder of a mod.

#### [`build_object <input> <output>`](../RimeLib.Cmd/Commands/Game/BuildObjectCommand.cs)

Execution needs the FB2 `ILevelWorld`.

Copy objects of the game with all that they need into a superbundle with one bundle, `name`, which a level loads while it runs. Each of `objects` has `blueprint`, the partition of the object, and `source`, a superbundle that has it. What several objects need is in the bundle once. Identifiers stay the same, so content that the level holds already is used from there. The mesh variation database takes the plain look of each mesh, or all looks when the game has no plain one. The shader database leaves out the engine's own shaders. Objects from the superbundles of the expansions can be large, because those hold the data itself. An object can also have `variation`, the partition of an object variation. `source` must have both. The bundle then has that variation of the object in place of the plain one. The registry has the variation and not the object, because the level has registered that. The network registry is in the partition `name`. Rime writes `build.json` with the `files`, their size in `bytes`, the `blueprints` that a level can place once it has the bundle, and all its `partitions`.

With `picture` in place of `objects`, the bundle holds one texture for the ground: `picture` has the `id` of its partition, its `name`, which ends in `_n` for a normal map, and `file`, a PNG or a compressed DDS with mip levels in `folder`.

With `border` in place of `objects`, the bundle holds the picture with which the minimap shows the outside of a combat area: `border` has the `id` and the `name` of the asset for `UICombatAreaEntityData`, the `corners` [x, z] of the area, and the `center` [x, z] and `size` of the minimap in meters.

With `minimap` in place of `objects`, the bundle holds the three pictures of a level's minimap: the photo, the houses, and the roads with the water. `minimap` has the `id` and the `name` of the pictures, the `size` in metres of the square that they show, `ground`, and `photos` or `picture`. `ground` is a file with a square of cells from north to south, each row from west to east. A cell has three bytes: what is there (0 nothing, 1 ground, 2 road, 3 water, 4 object), and its height in tenths of a metre as an Int16. `photos` are files with PNG pictures in base 64 that together fill the square, and `picture` is one PNG or DDS file. The files are in `folder`. `build.json` has the references to the pictures and `preview`, a small PNG in base 64.

With `waterLook` in place of `objects`, the bundle holds a look for water: a copy of `surface`, a surface shader with which a terrain of the game draws water, and its textures. `source` is a superbundle of the level that has the shader. `color` (red, green and blue, linear) replaces the light that comes from below the surface. The reflections of the sky and the sun stay. Foam that is a part of the color of a shader goes away with it. `clarity` is how many times deeper the ground can be seen; a shader that does not look at the depth refuses it.

With `water`, the bundle holds water for a level. Each of `areas` has a `look` (the `name` of a build with `waterLook`, whose bundle the level must have first), a `height` and an `outline` of corners `[x, z]`, whose sides must not cross. `waves` is how steep its waves are, from 0 for flat water, with 1 as in the game. `keep` lists the physics resources of the level's own water, so that players swim there as well, because a level uses only its last water. The partition `name` lists a `WaterEntityData` and, when there are areas, a `MeshProxyEntityData` with the same triangles. Numbers are rounded as in the water of the game: between 64 and 128 m, heights are multiples of 0.0625 m.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`inspect_sound <input> <output>`](../RimeLib.Cmd/Commands/Game/InspectSoundCommand.cs)

Execution needs the FB2 `ISoundPatches`.

List what the weapon sound with the partition `sound` plays. Rime writes `sound.json` with one entry in `layers` for the recordings that start together on the same action. A layer has an `id`, the `events` that start it, the distances from which it is heard (`near`, `far`), the `parameter` and `value` that choose it, `picks` (what picks one of its recordings) and its `waves`.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`build_sound <input> <output>`](../RimeLib.Cmd/Commands/Game/BuildSoundCommand.cs)

Execution needs the FB2 `ISoundPatches`.

Build changed copies of weapon sounds into `superbundle`. Each entry of `sounds` has the `sound` to copy and `layers`: the `layer` id from `inspect_sound` with `recordings` (the names of uncompressed mono or stereo WAV files in `folder`), a `wave` (the partition of a recording of the game), or neither for silence. Of several recordings, the game picks another one each time. Either all of them repeat a part or none. They load with the level when the recording that they replace does, up to 1 MB of data for a layer. Larger ones are read when they first play, so that play can start late, and a short press of a horn can lose its start. A recording without a repeated part repeats as a whole where the layer goes on as long as an engine runs or a horn is pressed. The player who holds the weapon does not hear the layers whose ids are in the optional `heardByOthers`. A sound that is the same for all players refuses it. The same request gives the same partitions. `bundles` lists the loaded bundles of the level, first its own. When only game modes have a sound, the superbundle is named `beside_<hashes>_<id>` in place of `superbundle`, as in `build_vehicle_model`. Rime writes `sounds.json` with the name of the superbundle and the new sounds in request order.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`build_shaders <input> <output>`](../RimeLib.Cmd/Commands/Game/BuildShadersCommand.cs)

Build the private surface shader database from an asset request with declarations. Rime writes `build.json` without a superbundle.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

### Create and mount catalogs

#### [`build_cas_catalog <name_list> <out_dir> [start_index=1]`](../RimeLib.Cmd/Commands/Game/BuildCasCatalogCommand.cs)

Execution needs the FB2 `ICasCatalogWriter`.

Write `cas.cat` and its data files from stored frames for the named objects. Skip objects already in a mounted catalog. A mod can then reference the new catalog instead of embedding those bytes.

- `name_list` (file). Text file with one resource/partition name per line.
- `out_dir` (directory). Output directory for cas.cat + cas_NN.cas.
- `start_index` (integer). First cas file number (default 1).

#### [`mount_external_cat <cat_path>`](../RimeLib.Cmd/Commands/Game/MountExternalCatCommand.cs)

Execution needs the FB2 `ICasCatalogWriter`.

Attach an external `cas.cat` to the mounted catalog for this build. The builder references matching hashes instead of embedding the bytes.

- `cat_path` (file). Path to the external cas.cat.

### Analyze level content

#### [`analyze_level <superbundle> <destination>`](../RimeLib.Cmd/Commands/Game/AnalyzeLevelCommand.cs)

Requires `IPartitionConverter`.

Write a JSON report that classifies each item in the main bundle by what uses it. Distinguish main content, sub-bundles alone, indexes alone and unused items. Break down the registry, mesh variation database and shader database by entry.

- `superbundle` (text). The level superbundle, e.g. win32/levels/mp_subway/mp_subway. It is mounted if it is not yet.
- `destination` (file). Where to write the JSON report.

#### [`analyze_registry <partition> <destination> [registry_partition]`](../RimeLib.Cmd/Commands/Game/AnalyzeRegistryCommand.cs)

Requires `IPartitionConverter`.

Compare the registries of a level partition (LevelData or SubWorldData) with its closure, instance by instance, by type.

- `partition` (text). The level partition, e.g. levels/mp_subway/rush.
- `destination` (file). Where to write the JSON report.
- `registry_partition` (text). Network registry partition to use when the registries are not embedded (BF4), e.g. levels/mp/mp_siege/rushlarge0_networkregistry_win32. Default: &lt;partition&gt;_networkregistry_win32.

#### [`derive_registry <partition> [destination] [registry_partition]`](../RimeLib.Cmd/Commands/Game/DeriveRegistryCommand.cs)

Requires `IPartitionConverter`.

Derive the registries of a level partition (LevelData or SubWorldData) and compare them with the shipped registries.

- `partition` (text). The level partition, e.g. levels/mp_subway/rush.
- `destination` (file). Where to write the JSON report of every missing and extra entry.
- `registry_partition` (text). Network registry partition to compare with when the registries are not embedded (BF4). Default: &lt;partition&gt;_networkregistry_win32.

#### [`derive_materials <partition> [grid] [destination]`](../RimeLib.Cmd/Commands/Game/DeriveMaterialsCommand.cs)

Find the global material indices used by the level and its sub-worlds in EBX, Havok physics and terrain. Compare them with the rows in the material grid.

- `partition` (text). The level partition, e.g. levels/mp_subway/mp_subway.
- `grid` (text). The grid to compare with, e.g. levels/mp_subway/mp_subway/materialgrid_win32/grid (BF3) or levels/mp/mp_siege/mp_siege/materialgrid_win32 (BF4).
- `destination` (file). Where to write the JSON report: every material and where it was found.

#### [`derive_mesh_variation_db <partition> [destination] [database]`](../RimeLib.Cmd/Commands/Game/DeriveMeshVariationDbCommand.cs)

Requires `IPartitionConverter`.

Derive the mesh variation database of a level partition from its content and the game's other databases, and compare it with the shipped one.

- `partition` (text). The level partition, e.g. levels/mp_subway/rush.
- `destination` (file). Where to write the JSON report.
- `database` (text). The database to compare with. Default: &lt;partition&gt;/meshvariationdb_win32.

#### [`dump_level_placements <level_partition> <destination>`](../RimeLib.Cmd/Commands/Game/DumpLevelPlacementsCommand.cs)

Requires `IMeshSetCodec + IToolKit + IPartitionConverter`.

Export where every mesh in a level is placed, as JSON, without extracting geometry.

- `level_partition` (text). The path to the level partition.
- `destination` (file). Output JSON file.

#### [`export_light_scene <level_partition> <destination> [lod=1] [mod]`](../RimeLib.Cmd/Commands/Game/ExportLightSceneCommand.cs)

Requires `IMeshSetCodec + IToolKit + IPartitionConverter`.

Write what the light baker needs of a level: geometry, material colours, lamps, the area to bake, the brightness of the level, the direction to its sun, and the walls that break with their state before and after. The folder gets `LEVEL.scene`, and `LEVEL-MODE.scene` for each game mode that adds objects. A wall counts when the part that breaks has at least 1 square meter. The command mounts the superbundle of the level and those that every level can use, but leaves what is mounted as it is. See [Bake the indirect light of a level](#bake-the-indirect-light-of-a-level).

- `level_partition` (text). The path to the level partition.
- `destination` (directory). The output folder.
- `lod` (integer). The level of detail, 0 is the finest.
- `mod` (directory). The folder of a playable mod that MapEditor built for this level. The scenes get its changes.

#### [`dump_level_meshes <format> <level_partition> <destination> [havok_transforms]`](../RimeLib.Cmd/Commands/Game/DumpLevelMeshesCommand.cs)

Requires `IMeshSetCodec + IToolKit + IPartitionConverter`.

Export level geometry as one scene. The exporter currently ignores havok_transforms.

- `format` (MeshConverterType). Format of the exported mesh.
- `level_partition` (text). The path to the level partition.
- `destination` (file). The output path name.
- `havok_transforms` (file). Accepted but unused.

#### [`dump_level_enlighten <level> <destination>`](../RimeLib.Cmd/Commands/Game/DumpLevelEnlightenCommand.cs)

Execution needs the FB2 `IEnlightenCodec`.

Export every Enlighten resource belonging to one level as a single JSON, payloads included.

- `level` (text). The level, e.g. mp_001 -- or a full resource-name prefix if it contains a slash.
- `destination` (file). Output JSON file.

#### [`dump_enlighten <name> <destination>`](../RimeLib.Cmd/Commands/Game/DumpEnlightenCommand.cs)

Execution needs the FB2 `IEnlightenCodec`.

Export an Enlighten database, probe set or shader database as JSON.

- `name` (text). The Enlighten resource, e.g. levels/mp_001/lighting/enlighten_mp_001.
- `destination` (file). Output JSON file.

### Inspect meshes and textures

#### [`dump_mesh <export_type> <path> <destination>`](../RimeLib.Cmd/Commands/Game/DumpMeshCommand.cs)

Requires `IMeshSetCodec`.

Export the mesh to a file.

- `export_type` (MeshConverterType). Mesh export format.
- `path` (text). The path of the mesh.
- `destination` (file). The destination file name where the mesh will be exported.

#### [`dump_mesh_textures <name> <destination>`](../RimeLib.Cmd/Commands/Game/DumpMeshTexturesCommand.cs)

Write mesh, material and texture bindings from a MeshVariationDatabase to JSON.

- `name` (text). The MVDB resource name, e.g. levels/mp_001/mp_001/meshvariationdb_win32.
- `destination` (file). Output JSON file.

#### [`dump_mesh_variation_db_variations <name> <mesh>`](../RimeLib.Cmd/Commands/Game/DumpMeshVariationDbVariationsCommand.cs)

Show mesh names, `VariationAssetNameHash` and material counts for matching mesh variation database entries. Hash 0 selects the base appearance.

- `name` (text). The MVDB resource name, e.g. levels/mp_017/r/meshvariationdb_win32.
- `mesh` (text). Mesh name substring, e.g. 9k22_tunguska_m_mesh.

#### [`check_mesh_variations <bundles> [list=30]`](../RimeLib.Cmd/Commands/Game/CheckMeshVariationsCommand.cs)

List mounted meshes missing from the mounted bundles’ mesh variation databases.

- `bundles` (text). Prefix of the bundles whose meshes and databases to check, e.g. win32/levels/mp_prison/.
- `list` (integer). How many meshes without an entry to list.

#### [`check_mesh_solutions <name> <bundles> [only=""] [list=30] [detail=""]`](../RimeLib.Cmd/Commands/Game/CheckMeshSolutionsCommand.cs)

Count mesh subsets in mounted bundles for which the shader database matches both the material’s shader and the vertex declaration. The game skips unmatched subsets.

- `name` (text). The shader database resource, e.g. levels/mp_prison/mp_prison/shaderdb, or * for all mounted ones.
- `bundles` (text). Prefix of the bundles whose meshes to check, e.g. win32/levels/mp_prison/.
- `only` (text). A directory of partition JSON dumps. Only meshes with a dump there are checked. Empty for all.
- `list` (integer). How many undrawn shader and declaration pairs to list.
- `detail` (text). Comma-separated parts of the names of meshes whose every subset to list.

#### [`dump_texture <name> <destination>`](../RimeLib.Cmd/Commands/Game/DumpTextureCommand.cs)

Requires `ITextureConverter`.

Convert the texture resource to a DDS file.

- `name` (text). The name of the texture resource to convert and dump.
- `destination` (file). The destination file name where the DDS file will be saved.

#### [`find_texture_chunk <chunks>`](../RimeLib.Cmd/Commands/Game/FindTextureChunkCommand.cs)

List the mounted textures streaming from the given chunks, with their size, format and mip levels.

- `chunks` (text). Comma-separated chunk GUIDs.

#### [`round_trip_texture_codecs [list=3]`](../RimeLib.Cmd/Commands/Game/RoundTripTextureCodecsCommand.cs)

Rewrite mounted texture headers through `TextureImage`. Report exact matches by format and compare chunk sizes with the image layout. When layouts differ, also convert the chunk to the image layout and back.

- `list` (integer). How many failures to list per reason.

### Inspect and regenerate shaders

#### [`dump_shader_db <name>`](../RimeLib.Cmd/Commands/Game/DumpShaderDbCommand.cs)

Show render paths, shader names and the counts of solutions and streamable textures per shader.

- `name` (text). The shaderdb resource name, e.g. levels/mp_017/mp_017/shaderdb.

#### [`dump_shader_solutions <name> <shader> [destination]`](../RimeLib.Cmd/Commands/Game/DumpShaderSolutionsCommand.cs)

Show `Technique`, `ColorScale`, `BoolPermutation`, `Mode` and `StateHash` for every solution of one shader.

- `name` (text). The shaderdb resource name, e.g. levels/mp_017/mp_017/shaderdb.
- `shader` (text). Shader name (or substring), e.g. Vehicles/M1A2/M1A2_Frame_Main.
- `destination` (text). Optional directory to write the bytecode into.

#### [`dump_shader_textures <name> <destination>`](../RimeLib.Cmd/Commands/Game/DumpShaderTexturesCommand.cs)

Write each shader’s `StreamableTextures` from a shader database to JSON.

- `name` (text). The shaderdb resource name, e.g. levels/mp_001/mp_001/shaderdb.
- `destination` (file). Output JSON file.

#### [`dump_shader_bytecode <database> <match> <destination>`](../RimeLib.Cmd/Commands/Game/DumpShaderBytecodeCommand.cs)

Uses the FB2 shader program database reader.

Export compiled shader bytecode from Systems/ShaderProgramDb.

- `database` (text). The program-database resource, e.g. levels/mp_001/mp_001/shaderdb.
- `match` (text). Case-insensitive substring of the shader name to match, or ? to list.
- `destination` (directory). Directory to write &lt;stage&gt;.&lt;name&gt;.dxbc files into.

#### [`inspect_shader <input> <output>`](../RimeLib.Cmd/Commands/Game/InspectShaderCommand.cs)

Execution needs the FB2 `ISurfaceCodec`.

Inspect solutions, bindings and programs for `surface` or `surfaceKey`. Optional database, path, poolIndex, state, stages and recover (true). Rime writes `inspection.json`.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`generate_surface <input> <output>`](../RimeLib.Cmd/Commands/Game/GenerateSurfaceCommand.cs)

Execution needs the FB2 `ISurfaceCodec`.

Apply edits of one or more pixel programs to matching surface variants and compile them. Supply programs, each with program, edits and optional additions, and `surface` or `surfaceKey`. Optional database, seeds (4) and name. Rime writes `generation.json` and programs.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`check_shader_generation <input> <output>`](../RimeLib.Cmd/Commands/Game/CheckShaderGenerationCommand.cs)

Execution needs the FB2 `ISurfaceCodec`.

Regenerate pixel programs and check their results. Optionally select `surface` or `surfaceKey`, database, limit (200) and seeds (8). Requires positive limits and seeds and an available HLSL compiler. Writes `generation.json` and, when available, `.hlsl`, `.original.asm` and `.regenerated.asm` files.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`map_shader_stand_ins <target> <name> [top=40]`](../RimeLib.Cmd/Commands/Game/MapShaderStandInsCommand.cs)

For each surface shader used by a bundle’s mesh materials, choose a substitute from another mounted game by matching material parameters. List the chosen shaders and unsupported texture parameters.

- `target` (integer). ID of the mounted game to take stand-in shaders from.
- `name` (text). A bundle name (e.g. win32/levels/mp/mp_prison/mp_prison) or a partition name.
- `top` (integer). How many shaders to list.

#### [`rebuild_shader_database <name> [others_only=false] [all_solutions=false]`](../RimeLib.Cmd/Commands/Game/RebuildShaderDatabaseCommand.cs)

Rebuild a shader database from mounted databases and compare it with the original.

- `name` (text). The shader database, e.g. levels/mp_subway/mp_subway/shaderdb.
- `others_only` (boolean). Take the shaders only from the other databases, as a level that doesn't ship has to.
- `all_solutions` (boolean). Give each shader the solutions of every database that has it, not just the first.

#### [`round_trip_shader_databases`](../RimeLib.Cmd/Commands/Game/RoundTripShaderDatabasesCommand.cs)

Rewrite every mounted shader database and report byte differences.

### Read and edit terrain

Identify terrain by `level` or `streamingTree` in the request file. Supply an absolute `folder`. Terrain file names resolve relative to it. Height and layer operations accept `edits.strokes`. Terrain requests write `inspection.json` in the output directory.

#### [`inspect_terrain_layers <input> <output>`](../RimeLib.Cmd/Commands/Game/InspectTerrainLayersCommand.cs)

Requires `IVisualTerrain`.

List visual layers and physical materials, including which can be painted and rebuilt.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`edit_layer_textures <input> <output>`](../RimeLib.Cmd/Commands/Game/EditLayerTexturesCommand.cs)

Requires `IVisualTerrain`. Execution needs the FB2 `ISurfaceCodec`.

List the textures that the layers of the ground repeat, with the metres that one repeat covers. With `size`, give the textures of one entry (`textures` and `scale`) that size in every surface of the ground. Supply `level`, and in `surfaces` the edits that surfaces already have. With `replacement` in place of `scale` and `size`, the ground shows that texture in place of the one in `textures`. Rime writes `textures.json`, which also names the textures that the level loads whole.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`export_terrain_heightmap <input> <output>`](../RimeLib.Cmd/Commands/Game/ExportTerrainHeightmapCommand.cs)

Requires `ITerrainSurface`.

Write .r16 heights and JSON metadata. Supply folder and file, optionally bounds and spacing.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`preview_terrain_heightmap <input> <output>`](../RimeLib.Cmd/Commands/Game/PreviewTerrainHeightmapCommand.cs)

Requires `ITerrainSurface`.

Compare file with the edited terrain and store the heightmap and metadata under their content hash in folder.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`export_terrain_layer <input> <output>`](../RimeLib.Cmd/Commands/Game/ExportTerrainLayerCommand.cs)

Requires `ITerrainSurface`.

Write a mask or physical material map (.r8) with JSON metadata. Supply folder, file, layer (mask or material) and the mask index where applicable.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`dump_terrain_nodes <name> <destination>`](../RimeLib.Cmd/Commands/Game/DumpTerrainNodesCommand.cs)

Requires `ITerrainDecalsConverter`.

Export a terrain streaming tree's heightfield nodes (bounds + chunk IDs) as JSON.

- `name` (text). The streamingtree resource, e.g. levels/mp_001/terrain/mp001_terrain/mp001_terrain.streamingtree.
- `destination` (file). Output JSON file.

#### [`dump_terrain_decals_json <name> <destination> [formatting=None]`](../RimeLib.Cmd/Commands/Game/DumpTerrainDecalsJsonCommand.cs)

Requires `ITerrainDecalsConverter`.

Export the `TerrainDecals` header and 2D, 3D and water geometry as JSON. `replace_terrain_decals` can reproduce the original bytes from the unchanged export.

- `name` (text). The name of the TerrainDecals resource to dump.
- `destination` (file). The destination .json file.
- `formatting` (Formatting). How to format the generated JSON file. Default: None.

#### [`dump_visual_terrain <name> <destination>`](../RimeLib.Cmd/Commands/Game/DumpVisualTerrainCommand.cs)

Requires `IVisualTerrain`.

Export a level's VisualTerrain resource (layers and their shaders) as JSON.

- `name` (text). The visualterrain resource, e.g. levels/mp_017/mp_017/visualterrain.
- `destination` (file). Output JSON file.

#### [`write_visual_terrain <name> <edits> <destination>`](../RimeLib.Cmd/Commands/Game/WriteVisualTerrainCommand.cs)

Requires `IVisualTerrain`.

Rebuild a `VisualTerrain` resource with layer and scattering edits in the JSON format from `dump_visual_terrain`.

- `name` (text). The visual terrain resource to rebuild, e.g. levels/mp_001/terrain/mp_001.visual.
- `edits` (file). Edits in the JSON format from `dump_visual_terrain`.
- `destination` (file). The rebuilt resource file.

#### [`check_visual_terrain <name> [destination]`](../RimeLib.Cmd/Commands/Game/CheckVisualTerrainCommand.cs)

Requires `IVisualTerrain`.

Compare a rewritten `VisualTerrain` resource with the original bytes, then check whether an edit survives.

- `name` (text). The visual terrain resource, e.g. levels/mp_001/terrain/mp_001.visual.
- `destination` (file). Optional .json file to write the full result to.

#### [`round_trip_terrain`](../RimeLib.Cmd/Commands/Game/RoundTripTerrainCommand.cs)

Rewrite mounted `VisualTerrain`, `TerrainLayerCombinations`, `TerrainDecals` and `TerrainStreamingTree` resources. Report byte differences.

### Inspect and convert physics

#### [`dump_collision_shapes <name> <destination>`](../RimeLib.Cmd/Commands/Game/DumpCollisionShapesCommand.cs)

Requires `IVisualTerrain`.

Export the collision shapes in a HavokPhysicsData resource as JSON.

- `name` (text). The physics resource, e.g. levels/mp_001/mp_001_physics.
- `destination` (file). Output JSON file.

#### [`round_trip_havok_objects [list=5] [dump]`](../RimeLib.Cmd/Commands/Game/RoundTripHavokObjectsCommand.cs)

Rebuild Havok packfiles from objects, compare bytes and query original and rebuilt collision trees. Count missing classes separately.

- `list` (integer). How many differing resources to list.
- `dump` (directory). A directory to write each differing resource to: &lt;name&gt;.bin as read and .out as written.

#### [`convert_havok_physics <engine> [prefix=""] [list=5] [dump]`](../RimeLib.Cmd/Commands/Game/ConvertHavokPhysicsCommand.cs)

Rebuild mounted physics packfiles from shapes and destruction packfiles from breakable bodies using the target Havok version. Read and rewrite the results to check byte identity. Query each MOPP collision tree with the bounds of its geometry.

- `engine` (EngineType). The engine to build the packfiles for.
- `prefix` (text). Only the resources whose names start with this.
- `list` (integer). How many failures to list.
- `dump` (directory). A directory to write each converted resource to, as &lt;name&gt;.bin.

### Inspect and edit animation banks

#### [`inspect_animation <input> <output>`](../RimeLib.Cmd/Commands/Game/InspectAnimationCommand.cs)

Execution needs the FB2 `IAnimationInspector`.

Trace animation projects, packages and references for level and subject. Optional depth (2), packages, configuration and character. Rime writes `inspection.json`. It lists the clips that a weapon can reach in the state graphs of the soldier. The third-person throws need a hold-and-release fire type in the weapon's data. A weapon's clip has `sequences`, the times at which the game can start and leave it, in seconds of the clip. `addedIn` is the layers controller that adds an additive clip to the pose of the weapon. In first person the list also has the motions of the soldier that weapons share and that the game adds to the pose of the weapon, such as a walk, a crawl or a vault, except those while aiming. "Weapon lowered" is one of them, though it is a single pose: the game lowers the weapon with it, for example while a menu is open. `weaponWords` has the words for the `action` and `attachment` of these clips, in the order to list them, and in `movements` the actions of these motions.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`export_weapon_reference <input> <output>`](../RimeLib.Cmd/Commands/Game/ExportWeaponReferenceCommand.cs)

Execution needs the FB2 `IWeaponReferenceExporter`.

Export the soldier who holds a weapon, for Blender. The request has the `level`, the `subject` (the `SoldierWeaponBlueprint` partition) and the `view` (`firstPerson` or `thirdPerson`). Optional `configuration` and `character`. Rime writes `reference.json` with the `version` that the Blender add-on compares with its own, and a base64 glb of one skeleton in the pose of a soldier who stands still, the soldier's meshes and the weapon's mesh. It also lists the weapon's motions with a `label` for the author, their `action`, `attachment` and `sequences` (as `inspect_animation` has them), the words of these labels in `weaponWords`, and the camera. In first person `aimed` of the camera is its place over `Wep_Root` while the player aims with the iron sights. In third person, `stances` has the pose of the soldier who stands, crouches, lies and crawls (`stand`, `crouch`, `prone`, `crawl`), each with the arms corrected for the weapon (`ready`) and without that (`below`). A motion has the `stance` for which the game plays it, and `addsToStance` when the game adds it to the pose of that stance. With `clips`, a list of clip controllers, the report has the frames of those motions in place of the glb. The command mounts the chunk superbundles that hold the mesh data.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`export_vehicle_reference <input> <output>`](../RimeLib.Cmd/Commands/Game/ExportVehicleReferenceCommand.cs)

Execution needs the FB2 `IVehicleReferenceExporter`.

Export a stock vehicle of the mounted game, for Blender. The request has the `subject`, the `VehicleBlueprint` partition. Rime writes `reference.json` with the `version` that the Blender add-on compares with its own, a base64 glb and the `components`. The glb has a node for each part that the vehicle draws, named `part_` and its number, in the place where the part rests. A component has the `type` of its record, its `parent` as an index in the list (or -1), the `number` of the part that it moves, its `place` in the vehicle as left, up, forward and trans (for a gun at the end of its barrel), and for a seat its number `seat`, which is 0 for the driver. For a rotor this is the part that it draws while it is slow. The command mounts the chunk superbundles that hold the mesh data.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`build_weapon_motions <input> <output>`](../RimeLib.Cmd/Commands/Game/BuildWeaponMotionsCommand.cs)

Build new motions for one weapon into a superbundle. The request has a new `id` for the build, the `weapon` (an `inspect_animation` request), the `folder` of the Actions and the `motions`: `controller`, the clip controller to replace, and `action`, the file name of a Blender Action. The bundle holds one animation bank with the new clips and the list of the controllers that they replace, and one partition with the package that a weapon's `AnimationData` names. A first-person clip of another length also gets its own copy of the sequence that plays it, with all times scaled. The markers `Starts here with rounds left`, `Repeat from here` and `Repeat to here` of an Action move one of these times. In a motion of other players they do this too, but the reloads for standing, crouching and prone share the times of the first motion in the request. There the aim and everything else that the game turns down for the reload stays down from `Repeat from here` to `Repeat to here`, and the marker `Aim from here` sets from when it comes back, as fast as in the game. A rest that is too short for that gives a warning, and a marker before `Repeat to here` refuses the motion. `aimFrom` of a sequence is this time in seconds, in this report, in `inspect_animation` and in the clips of `export_weapon_reference`, or null.

The "Fire" of other players is a clip that adds to the pose of the soldier. Rime calculates it from the weapon's "Hold" for the same stance, the new one when the request has it. It does the same for the soldier's movement in first person, such as a vault, which adds to the "Hold" of the weapon. A new motion there plays only for this weapon. In both, a joint that the author did not move keeps the pose of the weapon. In a crawl or a vault the game takes the left hand off the weapon. The pose that Rime gives for these motions shows this. A new motion there moves both hands itself, so it gets its own copy of the sequence without this. The game shows the projectile to other players when this motion starts, so the shot belongs in its first frames. The marker `Release` ends the follow-through: it starts the fade to "Cycle the action", over the blend time that the game uses. Without the marker, or for a weapon without a cycle, the motion plays to its end.

Several Actions for one controller are its versions. Each needs another number of loaded `rounds`, and the game plays the nearest one when the motion starts. A joint is hidden while its scale is below 0.5. This works only in first person, for the magazine, belt, grenade, extra and physics joints of the weapon. A marker `Sound: name` sends the event of an `AntEventData`. The motions of other players for standing, crouching and prone share one set of them, that of the first motion in the request that has any. The id of the event is made from the name and `unlock`, the instance of the weapon's unlock, which such a request needs. Rime refuses these for a pose, and for a clip that the game does more with than play it in a sequence.

Rime leaves out joints that the replaced clip cannot move, with a warning when the Action moves them. It also warns when the Action changes the rotation, the place or the size of a joint and the clip cannot change that. The fingers, for example, only turn. A motion in place of a clip that the weapon cannot reach is built, with a warning. It refuses a motion that cannot play in place of its controller, and builds the others. Rime writes `motions.json`, with `motionBuilder`, the number of the builder, which rises when the same motions give a better bank, the new `sequences` and the `sounds` (`name`, `event` and `time`) of each motion, the `refused` motions (`controller` and `reason`) and `warnings`. When every motion is refused, the command fails with the reasons.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`build_seat_pose <input> <output>`](../RimeLib.Cmd/Commands/Game/BuildSeatPoseCommand.cs)

Execution needs the FB2 `ISeatPoseBuilder`.

Build the pose of a soldier in a vehicle seat into a superbundle. The game has a fixed list of poses with numbers, and a seat names a number in `AntEntryEnumeration`. A vehicle brings the clips of its own numbers, so a level has free numbers, whose clips are in no loaded bundle. The request has a new `id` for the build, the `folder` of the Actions, the `configuration` (the bundle of the game configuration, which has the animations of soldiers) and the `numbers`. Each has its `number` and its `motions`: `controller`, the clip controller to fill, `action`, the file name of a Blender Action, and `place`, the place of the soldier from what carries him, the vehicle or the gun mount that turns him. For a controller of the first person, `place` is the place of the seat's camera, and the soldier goes where his eyes are at the camera. An Action needs all joints that the clips of the controller's view move. The game adds the place to `SoldierOffset` of the seat, or, when the soldier holds his own weapon, to the place of the seat.

The superbundle has one bundle for each number, `<superbundle>_<number>`, so a mod can choose a number that is free on the level and load only that one. When two bundles fill the same controller, the game uses the one that it loaded last. An Action with one frame is a still pose. A longer one plays as a loop, in the time of the controller. In first person the game shows only the first frame. The superbundle goes into a level through `bundles` of `build_level`. Rime writes `pose.json`.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`export_seat_poses <input> <output>`](../RimeLib.Cmd/Commands/Game/ExportSeatPosesCommand.cs)

Execution needs the FB2 `ISeatPoseBuilder`.

Write the poses that the vehicles of the mounted level have for soldiers in their seats, for Blender. The request has the `configuration`, as in `build_seat_pose`. Rime writes `reference.json` with the `version` that the Blender add-on compares with its own, and the `poses`: the `name` of the clip controller, the `view` (`firstPerson`, `thirdPerson`, or `ownWeapon` for the lower body of a soldier who holds his own weapon), the `place` of the soldier from what carries him (the vehicle, the gun mount that turns him, or the seat when he holds his own weapon), and the `joints` with their `turn` and `place` relative to the joint above, or null for the rest pose. A motion has the pose in its middle, which for a driver is the one that steers straight ahead.

- `input` (file). JSON request.
- `output` (directory). Destination for results.

#### [`dump_animation_bank <name> <destination> [samples=0]`](../RimeLib.Cmd/Commands/Game/DumpAnimationBankCommand.cs)

Requires `IPartitionConverter`. Execution needs the FB2 `IAnimationBankCodec`.

Load the `AntPackageAsset` partition and its streamed chunk. Write the animation bank’s objects as JSON.

- `name` (text). The AntPackageAsset partition, e.g. animations/antanimations/xp1_l96.
- `destination` (file). Output JSON file.
- `samples` (integer). How many decoded frames to include per clip, for eyeballing the values. Default 0.

#### [`dump_anim_codec_clips <destination> [prefix]`](../RimeLib.Cmd/Commands/Game/DumpAnimCodecClipsCommand.cs)

Requires `IPartitionConverter`. Execution needs the FB2 `IAnimationBankCodec`.

Export every VBR and CURV clip in every mounted Ant bank as JSON, payload included.

- `destination` (directory). Directory to write one &lt;bank&gt;.json per bank into.
- `prefix` (text). Partition name prefix. Defaults to where the engine keeps its animation packages.

#### [`check_animation_codec <name> <destination> [edit_probe]`](../RimeLib.Cmd/Commands/Game/CheckAnimationCodecCommand.cs)

Requires `IPartitionConverter`. Execution needs the FB2 `IAnimationBankCodec`.

Re-encode every clip in an Ant bank and report how many re-encode to the shipped bytes.

- `name` (text). The AntPackageAsset partition, e.g. animations/antanimations/ak74, or * for every one the mount holds.
- `destination` (file). The output .json report.
- `edit_probe` (file). Also write an edits .json here that nudges one clip, ready for `patch_animation_bank`.

#### [`patch_animation_bank <name> <edits> <destination> [report=true]`](../RimeLib.Cmd/Commands/Game/PatchAnimationBankCommand.cs)

Requires `IPartitionConverter`. Execution needs the FB2 `IAnimationBankCodec`.

Replace clips in a copy of the bank. An edit with `keys` can change the size of a clip. The other edits keep it. Verify the decoded edits and write the resulting blob.

- `name` (text). The AntPackageAsset partition, e.g. animations/antanimations/ak74.
- `edits` (file). JSON with a `clips` array. Use each object’s `index` from `dump_animation_bank` with `frames` for DCT clips, `data` for Raw and Frame clips, or `keys` with `times` and `values` for Raw, Frame, DCT and VBR clips.
- `destination` (file). The output bank blob.
- `report` (boolean). Write `<destination>.json` when the codec returns a report.

#### [`convert_animation_bank <name> <target> <destination> [compare]`](../RimeLib.Cmd/Commands/Game/ConvertAnimationBankCommand.cs)

The importer reads 2013.2 banks. The target writer is FB2.

Write the converted bank and read it back to check the target writer. The optional object comparison is diagnostic. A failed check can leave the file in place.

- `name` (text). The bank's AssetBank resource, named after its AntAnimationSetAsset partition.
- `target` (integer). Target mount ID.
- `destination` (file). The file to write the converted bank to.
- `compare` (text). A bank of the target's to compare the converted one with, object by object.

## Superbundle

Set conversion options before opening a bundle and converting its partitions. Chunks here belong to the superbundle table of contents. Check the signature before copying a chunk command into Bundle, where argument order differs.

- [Configure partition and shader conversion](#configure-partition-and-shader-conversion)
- [Configure lighting](#configure-lighting)
- [Manage superbundle chunks](#manage-superbundle-chunks)
- [Manage bundles and write the superbundle](#manage-bundles-and-write-the-superbundle)

[Superbundle command registration](../RimeLib.Cmd/Contexts/SbBuildingContext.cs)

### Configure partition and shader conversion

#### [`set_collision_object <partition>`](../RimeLib.Cmd/Commands/SbBuilding/SetCollisionObjectCommand.cs)

Use the target object as a template for invisible collision boxes.

- `partition` (text). The target's object, e.g. levels/xp4_earthquake/collisionmeshes/xp4_invisiblecollision_01_scalable.

#### [`set_light_emitter <partition>`](../RimeLib.Cmd/Commands/SbBuilding/SetLightEmitterCommand.cs)

Use the target emitter as a template for lights in converted effects.

- `partition` (text). The target's emitter, e.g. fx/weapons/muzzleflashes/generic/em_rifle/em_muzz_generic_rifle_1p_light_02.

#### [`let_go <partitions>`](../RimeLib.Cmd/Commands/SbBuilding/LetGoCommand.cs)

Make the listed objects disappear when nearby supporting geometry breaks.

- `partitions` (text). The source partitions of the objects, separated by commas, e.g. objects/props/messageboard_01/messageboard_01.

#### [`limit_textures <size>`](../RimeLib.Cmd/Commands/SbBuilding/LimitTexturesCommand.cs)

Leave out the mips of converted textures that are larger than this.

- `size` (integer). The most texels a side of a texture may have; 0 for no limit.

#### [`translate_shaders [enabled=true]`](../RimeLib.Cmd/Commands/SbBuilding/TranslateShadersCommand.cs)

Translate source G-buffer pixel shaders onto target substitutes. Finish with `add_translated_shaders`.

- `enabled` (boolean). Use `false` to substitute shaders without translating them.

#### [`scatter_meshes <visual> <id>`](../RimeLib.Cmd/Commands/SbBuilding/ScatterMeshesCommand.cs)

Include shaders for scattered meshes when converting dependencies. Run after `translate_shaders` and before `reference_converted_partition`.

- `visual` (text). The source's visual terrain, e.g. levels/mp/mp_prison/mp_prison_terrain_8k/mp_prison_terrain_8k.
- `id` (integer). Mount ID for the game it is in.

### Configure lighting

For live radiosity, supply probes first and lightmaps second. Enable live radiosity after both files are in place.

#### [`set_light_probes <file>`](../RimeLib.Cmd/Commands/SbBuilding/SetLightProbesCommand.cs)

Use the supplied lighting values when converting the level’s probes.

- `file` (file). The light at each probe, in the source's order: 16 floats, four for red, green, blue and the sky's visibility each.

#### [`set_lightmaps <file>`](../RimeLib.Cmd/Commands/SbBuilding/SetLightmapsCommand.cs)

Use the supplied atlas and mesh transforms for baked lighting. Requires `set_light_probes`.

- `file` (file). The atlas' width and height, 4 bytes each, then per mesh 88 bytes: the GUID of its mesh asset, 12 floats of its transform, 4 of the transform and 2 of the translation from its lightmap UVs to the atlas.

#### [`set_live_radiosity`](../RimeLib.Cmd/Commands/SbBuilding/SetLiveRadiosityCommand.cs)

Preserve live radiosity during conversion. Requires `set_light_probes` and `set_lightmaps`.

### Manage superbundle chunks

#### [`list_chunks`](../RimeLib.Cmd/Commands/SbBuilding/ListChunksCommand.cs)

List all chunks that have been added to the superbundle.

#### [`clone_sb_chunks <superbundle>`](../RimeLib.Cmd/Commands/SbBuilding/CloneSbChunksCommand.cs)

Copy the mounted superbundle’s table of contents entries as bare SHA-1 chunk references. A level override without these references hangs while loading terrain.

- `superbundle` (text). The mounted superbundle whose toc chunks to clone, e.g. win32/levels/mp_017/mp_017.

#### [`add_existing_chunk <guid> <id>`](../RimeLib.Cmd/Commands/SbBuilding/AddExistingChunkCommand.cs)

Add an existing chunk to this superbundle. The source engine must match.

- `guid` (GUID). Chunk GUID.
- `id` (integer). Mount ID from `mount_game`.

#### [`add_chunk <guid> <file_path> [asset_name]`](../RimeLib.Cmd/Commands/SbBuilding/AddChunkCommand.cs)

Add a new chunk to this superbundle or replace an existing one. Rejects CAS builds.

- `guid` (GUID). Chunk GUID.
- `file_path` (file). The path to the file containing the chunk data.
- `asset_name` (text). The name of the asset this chunk is for. Optional.

#### [`remove_chunk <guid>`](../RimeLib.Cmd/Commands/SbBuilding/RemoveChunkCommand.cs)

Remove the chunk from the superbundle.

- `guid` (GUID). Chunk GUID.

### Manage bundles and write the superbundle

#### [`build_bundle <bundle> [own_variations=false]`](../RimeLib.Cmd/Commands/SbBuilding/BuildBundleCommand.cs)

Open a bundle. Reopening a built bundle starts from its existing content.

- `bundle` (text). The name of the bundle to start building, or to add to.
- `own_variations` (boolean). Whether the bundle gets a mesh variation database of its own with `build_mesh_variation_db` or `add_variation_entries`. That adds the textures of its looks, so a mesh does not bring those of every level.

#### [`list_bundles`](../RimeLib.Cmd/Commands/SbBuilding/ListBundlesCommand.cs)

List all bundles that have been added to the superbundle.

#### [`remove_bundle <bundle>`](../RimeLib.Cmd/Commands/SbBuilding/RemoveBundleCommand.cs)

Remove the bundle from the superbundle.

- `bundle` (text). The name of the bundle to remove.

#### [`build [no_cas_refs=false] [chunks] [limit=0] [catalog]`](../RimeLib.Cmd/Commands/SbBuilding/BuildCommand.cs)

Write the superbundle files and return to Base.

- `no_cas_refs` (boolean). For a CAS build, embed all payloads instead of referring to the target catalog. Use for diagnostics.
- `chunks` (text). Write the chunks into superbundles of this name of their own, such as `Win32/Chunks/MyLevel`, with the large mips of new textures, and split them and the bundles over as many as the limit takes. Without it, everything goes into one superbundle.
- `limit` (integer). The most megabytes a file may have then. The default is 200, which a stock Venice Unleashed client can download. The build fails when a file is larger all the same.
- `catalog` (text). For a CAS build, the path of a `.cat` file that takes the payloads and chunks the game does not have (see [Share a catalog](port-level.md#share-a-catalog)).

## Bundle

Work on one bundle at a time. Run `build` here to add the bundle to the superbundle. Run `build` again in Superbundle to write the files. Only the FB2 builder registers `reference_converted_partition`, `add_converted_shaders` and `add_translated_shaders`. The 2013.2 builder lacks the target type library they need.

- [Clone and inspect a bundle](#clone-and-inspect-a-bundle)
- [Declare dependencies and scenarios](#declare-dependencies-and-scenarios)
- [Include partitions and their dependencies](#include-partitions-and-their-dependencies)
- [Add or edit individual partitions](#add-or-edit-individual-partitions)
- [Add and replace resources](#add-and-replace-resources)
- [Manage bundle chunks](#manage-bundle-chunks)
- [Build level content](#build-level-content)
- [Build mesh variation databases](#build-mesh-variation-databases)
- [Build shader databases and include textures](#build-shader-databases-and-include-textures)
- [Build and compare registries](#build-and-compare-registries)
- [Remove content and finish the bundle](#remove-content-and-finish-the-bundle)

[Bundle command registration](../RimeLib.Cmd/Contexts/BundleBuildingContext.cs)

### Clone and inspect a bundle

#### [`clone_bundle <bundle> [id=1]`](../RimeLib.Cmd/Commands/BundleBuilding/CloneBundleCommand.cs)

Clone an existing bundle for editing.

- `bundle` (text). Bundle name.
- `id` (integer). Mount ID for the game the bundle is in.

#### [`list_partitions`](../RimeLib.Cmd/Commands/BundleBuilding/ListPartitionsCommand.cs)

List all partitions that have been added to the bundle.

#### [`list_resources`](../RimeLib.Cmd/Commands/BundleBuilding/ListResourcesCommand.cs)

List all resources added to this bundle.

#### [`list_chunks`](../RimeLib.Cmd/Commands/BundleBuilding/ListChunksCommand.cs)

List all chunks that have been added to the bundle.

#### [`export_bundle_contents <output_path>`](../RimeLib.Cmd/Commands/BundleBuilding/ExportBundleContentsCommand.cs)

Write JSON lists of partition names (`ebx`), resource names (`res`) and chunk GUIDs (`chunks`). The file contains no payloads.

- `output_path` (text). Path to the output JSON file.

### Declare dependencies and scenarios

A dependency bundle describes content already available at load time. A scenario describes one possible set of loaded bundles. Declare these before resolving partition dependencies.

#### [`add_dependency_bundle <name> [walked=false]`](../RimeLib.Cmd/Commands/BundleBuilding/AddDependencyBundleCommand.cs)

Declare a bundle that always loads before this one.

- `name` (text). The name of the dependency bundle: the mounted game's, or one built earlier into this superbundle.
- `walked` (boolean). The bundle is loaded but not self-contained: leave out what it carries, but still add what that content references.

#### [`add_dependency_superbundle <name>`](../RimeLib.Cmd/Commands/BundleBuilding/AddDependencySuperbundleCommand.cs)

Exclude the declared superbundle’s chunks from this bundle.

- `name` (text). The name of the dependency superbundle.

#### [`add_loaded_content <file>`](../RimeLib.Cmd/Commands/BundleBuilding/AddLoadedContentCommand.cs)

Declare content the target already loaded even though no mounted or built bundle names it. Dependency closures omit this content.

- `file` (text). A text file: one entry per line, 'p &lt;partition name&gt;' or 'r &lt;resource name&gt;'.

#### [`add_scenario_bundle <scenario> <name>`](../RimeLib.Cmd/Commands/BundleBuilding/AddScenarioBundleCommand.cs)

Add a bundle loaded in one mutually exclusive scenario. The closure keeps anything not present in every scenario.

- `scenario` (text). Name of the scenario this bundle belongs to, e.g. 'skybar_domination'.
- `name` (text). The name of the bundle loaded in that scenario.

### Include partitions and their dependencies

#### [`reference_existing_partition <name> [id=1] [strict=true] [skip_prefixes]`](../RimeLib.Cmd/Commands/BundleBuilding/ReferenceExistingPartitionCommand.cs)

Requires `IPartitionConverter`.

Add an existing partition and its whole dependency closure, skipping whatever the dependency bundles already carry.

- `name` (text). Partition name.
- `id` (integer). Mount ID from `mount_game`.
- `strict` (boolean). Fail when a reference cannot be resolved. An unresolved reference is a crash at load, not a missing detail, so this defaults to true.
- `skip_prefixes` (text). Omit partitions with any listed prefix, for example `characters/,ui/`. Start a prefix with `+` to include target partitions with matching names and GUIDs instead. Start it with `!` to convert a match even if another prefix excludes it.

#### [`reference_converted_partition <name> <id> [skip_prefixes] [move_names] [top=10] [dump]`](../RimeLib.Cmd/Commands/BundleBuilding/ReferenceConvertedPartitionCommand.cs)

Requires `IEbxTypeLibrary + IPartitionGenerator`.

Convert source partitions and their dependencies to this bundle’s engine. Add the results to the bundle. References to omitted dependencies become null.

- `name` (text). The partition to convert, or comma-separated partitions, e.g. a level and its mesh variation database.
- `id` (integer). Source mount ID from `mount_game`.
- `skip_prefixes` (text). Comma-separated partition name prefixes to leave out of the closure, e.g. 'characters/,ui/'. One marked '+' ships the target game's partitions of the same name and GUID instead, one marked '!' is converted although another prefix leaves it out.
- `move_names` (text). Supply comma-separated `from=to` mappings, starting with the level. Rime rewrites the prefix of partition names and strings that name them. Example mapping `levels/mp/mp_prison/=Levels/MP_Prison/`.
- `top` (integer). How many entries to list per kind of loss.
- `dump` (directory). A directory to write each converted partition to as JSON, by its name.

#### [`hoist_content <partition> <types> [id=1]`](../RimeLib.Cmd/Commands/BundleBuilding/HoistContentCommand.cs)

Add the partitions of the given types that a sub-world's partition reaches, with their closure.

- `partition` (text). The sub-world's partition, e.g. levels/mp_subway/rush.
- `types` (text). Comma-separated primary instance type names. A trailing * matches a prefix, e.g. UI*,EffectBlueprint.
- `id` (integer). Mount ID.

### Add or edit individual partitions

Choose `add_partition` if the raw file will remain available until the final build. Choose `add_raw_partition` to read the bytes now or `add_json_partition` for JSON.

#### [`add_partition <name> <file_path>`](../RimeLib.Cmd/Commands/BundleBuilding/AddPartitionCommand.cs)

Add or replace a raw EBX partition by file reference. Keep the file available until the superbundle is written.

- `name` (text). Partition name.
- `file_path` (file). The path to the file containing the partition data.

#### [`add_raw_partition <name> <file_path>`](../RimeLib.Cmd/Commands/BundleBuilding/AddRawPartitionCommand.cs)

Read a raw EBX file into memory immediately. Use `add_json_partition` for JSON input.

- `name` (text). Partition name.
- `file_path` (file). The path to the raw .bin partition file.

#### [`add_json_partition <name> <file_path>`](../RimeLib.Cmd/Commands/BundleBuilding/AddJsonPartition.cs)

Requires `IPartitionConverter + IPartitionGenerator`.

Add a new partition generated from a JSON file to this bundle, or replace an existing one.

- `name` (text). Partition name.
- `file_path` (file). The path to the JSON file containing the partition data.

#### [`clone_partition_fresh <orig_name> <id> <new_name> [old_string] [new_string] [old_float=NaN] [new_float=NaN]`](../RimeLib.Cmd/Commands/BundleBuilding/ClonePartitionFreshCommand.cs)

Clone a mounted EBX partition under a new name. Remap GUIDs consistently to preserve internal references and print the new primary GUID.

- `orig_name` (text). The name of the partition to clone (must exist in a mounted game).
- `id` (integer). Mount ID from `mount_game`.
- `new_name` (text). The name to add the cloned partition under (the bundle key).
- `old_string` (text). An internal ASCII string to rewrite, e.g. the vanilla WaterAsset.Name.
- `new_string` (text). Its replacement, which must be the same length as OldString.
- `old_float` (float). A float32 value to find in the partition, e.g. the vanilla LakeData Y.
- `new_float` (float). Its replacement.

#### [`set_reference <partition> <field> <target> [id=1] [instance]`](../RimeLib.Cmd/Commands/BundleBuilding/SetReferenceCommand.cs)

Point a reference field of a bundle partition's primary instance at another partition's primary instance, or at a copy of one of its instances.

- `partition` (text). The bundle's partition, e.g. levels/mp_prison/mp_prison.
- `field` (text). The reference field of its primary instance, e.g. EmitterSystemAsset. A reference array, e.g. AntProjectAssets, drops its null entries and gains the target.
- `target` (text). The partition to point at, in the bundle or the mounted game, e.g. levels/mp_subway/mp_subway/emittersystem_win32.
- `id` (integer). The ID of the mounted game to find the target in when the bundle does not hold it.
- `instance` (text). The GUID of an instance of the target to copy into the partition and point at, instead of the target's primary instance.

### Add and replace resources

#### [`add_resource <name> <type> <file_path> [meta]`](../RimeLib.Cmd/Commands/BundleBuilding/AddResourceCommand.cs)

Add a new resource to this bundle or replace an existing one.

- `name` (text). Resource name.
- `type` (ResourceType). The resource type.
- `file_path` (file). The path to the file containing the resource data.
- `meta` (text). Optional 16-byte resource metadata as 32 hex characters.

#### [`add_existing_resource <name> <id>`](../RimeLib.Cmd/Commands/BundleBuilding/AddExistingResourceCommand.cs)

Add an existing resource to this bundle. The source engine must match.

- `name` (text). Resource name.
- `id` (integer). Mount ID from `mount_game`.

#### [`add_existing_resource_with_chunks <name> <id> [chunk_dir]`](../RimeLib.Cmd/Commands/BundleBuilding/AddExistingResourceWithChunksCommand.cs)

Add an existing resource and the chunks its payload references to this bundle.

- `name` (text). Resource name.
- `id` (integer). Mount ID from `mount_game`.
- `chunk_dir` (directory). Directory of dumped &lt;guid&gt;.chunk files, used only when a chunk the payload names has no usable variant in the mounted game.

#### [`replace_resource <name> <id> <file_path>`](../RimeLib.Cmd/Commands/BundleBuilding/ReplaceResourceCommand.cs)

Override the payload of an existing resource such as a `SwfMovie` with a file. Keep its type, metadata and ID.

- `name` (text). The name of the resource to replace (must exist in a mounted game).
- `id` (integer). Mount ID from `mount_game`.
- `file_path` (file). The path to the file containing the NEW resource data.

#### [`replace_resource_as <orig_name> <new_name> <id> <file_path> [meta_hex]`](../RimeLib.Cmd/Commands/BundleBuilding/ReplaceResourceAsCommand.cs)

Add a resource under a new name with data from a file and the original resource’s type and metadata. Leave the original intact.

- `orig_name` (text). The existing resource to copy the type and meta from. Must exist in a mounted game.
- `new_name` (text). The resource name to create.
- `id` (integer). Mount ID from `mount_game`.
- `file_path` (file). The path to the file containing the new resource data.
- `meta_hex` (text). Meta override as a hex string, for a resource whose section sizes changed. Defaults to the original's meta.

#### [`add_dds_texture <asset_name> <file_path> [srgb_gamma=false] [streaming=true] [normal_map=false] [texture_group]`](../RimeLib.Cmd/Commands/BundleBuilding/AddDdsTextureCommand.cs)

Requires `ITextureCodec`.

Generate a new texture resource and chunks from a DDS texture and add it to this bundle.

- `asset_name` (text). The name of the resource asset to create.
- `file_path` (file). The path to the DDS texture.
- `srgb_gamma` (boolean). Whether this texture should use sRGB gamma. Defaults to 'false'.
- `streaming` (boolean). Whether the texture is streamable. Defaults to 'true'. Use 'false' for a texture shipped self-contained in a mod bundle.
- `normal_map` (boolean). Whether this is a normal map (uses NormalDXT1/DXN formats). Defaults to 'false'.
- `texture_group` (text). TextureGroup override, e.g. 'AtlasTextureGro'. Defaults to the mounted original's group, or 'Default'.

#### [`cap_texture <name> <mip>`](../RimeLib.Cmd/Commands/BundleBuilding/CapTextureCommand.cs)

Set streaming and the base mip on the target texture header. Write 16 zero metadata bytes. Supply a matching tail-range chunk.

- `name` (text). The exact resource/asset name, e.g. levels/mp_007/textures/mp_007_asphalt01_d.
- `mip` (text). The first resident mip, 1 through 14. Must match the paired chunk's firstMip and logicalOffset.

### Manage bundle chunks

#### [`add_chunk <guid> <asset_name> <file_path>`](../RimeLib.Cmd/Commands/BundleBuilding/AddChunkCommand.cs)

Add a new chunk to this bundle or replace an existing one.

- `guid` (GUID). Chunk GUID.
- `asset_name` (text). The name of the asset this chunk is for.
- `file_path` (file). The path to the file containing the chunk data.

#### [`add_existing_chunk <guid> <id>`](../RimeLib.Cmd/Commands/BundleBuilding/AddExistingChunkCommand.cs)

Add an existing chunk to this bundle. The source engine must match.

- `guid` (GUID). Chunk GUID.
- `id` (integer). Mount ID from `mount_game`.

#### [`add_cas_chunk <chunk_id> <sha1> [h32] [first_mip] [range_start] [range_end] [logical_offset]`](../RimeLib.Cmd/Commands/BundleBuilding/AddCasChunkCommand.cs)

Needs a mounted FB2 catalog. Use signed decimal values for `h32` and `first_mip`, unsigned decimal for the range and offset. A dash, empty string or failed parse leaves the value unset.

Add or replace a catalog chunk by ID and SHA-1 hash. Supply its range and `chunkMeta` directly. The original bundle can remain unmounted.

- `chunk_id` (GUID). The GUID of the chunk, from the source bundle manifest.
- `sha1` (text). The chunk payload's 40-hex-character SHA1. Must exist in a mounted catalog.
- `h32` (text). chunkMeta h32, the hash of the owner asset's name, when the source entry had one.
- `first_mip` (text). chunkMeta meta.firstMip, which retail keeps equal to the header's MipmapBaseIndex.
- `range_start` (text). rangeStart, when the source entry was ranged. '-' for none.
- `range_end` (text). rangeEnd. Defaults to the end of the payload.
- `logical_offset` (text). logicalOffset, the payload offset the range starts at.

#### [`strip_sb_level_chunks`](../RimeLib.Cmd/Commands/BundleBuilding/StripSbLevelChunksCommand.cs)

Remove chunks that the game stores only in superbundles. The engine retrieves them by GUID at runtime. Each `STRIP-SB` line identifies a superbundle the loader must mount.

#### [`remove_chunk <guid>`](../RimeLib.Cmd/Commands/BundleBuilding/RemoveChunkCommand.cs)

Remove the chunk from the bundle.

- `guid` (GUID). Chunk GUID.

### Build level content

#### [`add_sub_world <level> <bundle> <template_id> <template_level> <template_bundle>`](../RimeLib.Cmd/Commands/BundleBuilding/AddSubWorldCommand.cs)

Needs the FB2 `ILevelComposer`.

Add a sub-world bundle to a level in this bundle. Follow the template level’s example for including a sub-world.

- `level` (text). The level partition of this bundle, e.g. levels/mp_prison/mp_prison.
- `bundle` (text). The sub-world's bundle, e.g. Levels/MP_Prison/TeamDeathmatch.
- `template_id` (integer). Mount ID for the game the template level comes from (this bundle's engine).
- `template_level` (text). The template level, e.g. levels/mp_subway/mp_subway.
- `template_bundle` (text). The template level's sub-world bundle to include it like, e.g. Levels/MP_Subway/TeamDeathmatch.

#### [`build_game_mode <name> <template_id> <template> <source_id> <source> <mode> <parts> [fields]`](../RimeLib.Cmd/Commands/BundleBuilding/BuildGameModeCommand.cs)

Needs the FB2 `ILevelComposer`.

Build a game mode’s sub-world from a template’s setups. Link it to the objects used by the source map’s mode.

- `name` (text). The sub-world to build, e.g. Levels/MP_Prison/TeamDeathmatch. Its partition is the name in lower case.
- `template_id` (integer). Mount ID for the game the template comes from (this bundle's engine).
- `template` (text). The template sub-world, e.g. levels/mp_subway/teamdeathmatch.
- `source_id` (integer). Mount ID for the game the map comes from.
- `source` (text). The source sub-world that links the mode's objects, e.g. levels/mp/mp_prison/deathmatch.
- `mode` (text). The bundle of the source mode's sub-world, which the source references, e.g. Levels/MP/MP_Prison/TeamDeathmatch0.
- `parts` (text). Comma-separated converted partitions of this bundle that hold the linked objects.
- `fields` (text). Comma-separated template=source field pairs, by name or ID, where the source names a link or interface field differently, e.g. 698556373=FriendZones.

#### [`add_minimap <partition> <minimap> <source> <template> <target>`](../RimeLib.Cmd/Commands/BundleBuilding/AddMinimapCommand.cs)

Reads a 2013.2 minimap and applies an FB2 template.

Use the source minimap asset with the layout of a template level in the target engine.

- `partition` (text). The bundle's level partition, e.g. levels/mp_prison/mp_prison.
- `minimap` (text). The source game's minimap asset, e.g. levels/mp/mp_prison/minimaps/win32/minimap_minimap2dtexture.
- `source` (integer). The ID of the game the minimap asset is in.
- `template` (text). A level of the bundle's engine whose minimap settings and texture layout to take, e.g. levels/mp_subway/mp_subway.
- `target` (integer). The ID of the game the template is in.

#### [`build_emitter_system <name> <template> <template_id> <source_id>`](../RimeLib.Cmd/Commands/BundleBuilding/BuildEmitterSystemCommand.cs)

Uses FB2 emitter rules and a 2013.2 atlas source.

Build an emitter system and atlases from a template level and the atlas textures found during dependency conversion.

- `name` (text). The emitter system to build, e.g. Levels/MP_Prison/MP_Prison/EmitterSystem_Win32. Its atlases go beside it.
- `template` (text). The template emitter system, e.g. levels/mp_subway/mp_subway/emittersystem_win32.
- `template_id` (integer). Mount ID for the game the template is in.
- `source_id` (integer). Mount ID for the game the converted closures came from.

#### [`build_material_grid <partition> <materials> [id=1] [level] [carry=false]`](../RimeLib.Cmd/Commands/BundleBuilding/BuildMaterialGridCommand.cs)

Build a material grid partition from the mounted game’s grids. Include materials from selected grids or all grids.

- `partition` (text). The grid partition to build, cased as its asset is named, e.g. Levels/MP_Subway/MP_Subway/MaterialGrid_Win32/Grid (BF3) or levels/mp/mp_siege/mp_siege/materialgrid_win32 (BF4).
- `materials` (text). Whose materials the grid gets rows for: 'all', or comma-separated grid partition names and 'converted', the materials converted bundles map theirs to.
- `id` (integer). Mount ID.
- `level` (text). A level partition of this bundle to point at the grid, through its world's RuntimeMaterialGrid.
- `carry` (boolean). Add what the grid's relations reference (impact effects, decals, sounds) to the bundle, which no other bundle loads for a level.

#### [`add_template_visual_terrain <terrain> <template> <id> [decals] [decals_id=0] [decal_shaders] [visual] [layer_combinations] [move_names] [keep3d=false] [scattering=false]`](../RimeLib.Cmd/Commands/BundleBuilding/AddTemplateVisualTerrainCommand.cs)

Needs the FB2 `ITemplateVisualTerrain`.

Copy and rename the template’s visual terrain without scattering. Draw this terrain’s decals with the template’s decal shaders or use empty decals.

- `terrain` (text). The terrain, as its TerrainData names it, e.g. Levels/MP_Prison/MP_Prison_Terrain_8k/MP_Prison_Terrain_8k.
- `template` (text). The template's visual terrain resource, e.g. levels/mp_007/terrain/mp_007.visual.
- `id` (integer). Mount ID for the game the template is in.
- `decals` (text). The terrain's own decals resource, e.g. levels/mp/mp_prison/mp_prison_terrain_8k/mp_prison_terrain_8k.decals. Omit for decals with no geometry.
- `decals_id` (integer). Mount ID for the game the decals are in.
- `decal_shaders` (text). Separate `pattern=shader` pairs with `;`. When a shader name contains the pattern, use the named template shader. An empty value skips the decal. `*` keeps its own shader, which you must add with `add_converted_shaders`. Use `=*` to keep every decal’s own shader.
- `visual` (text). The terrain’s own visual resource in the decals’ game, for example `levels/mp/mp_prison/mp_prison_terrain_8k/mp_prison_terrain_8k`. Use its layers and shaders with `add_converted_shaders`. Retain only the template’s default surface shader and decal shaders.
- `layer_combinations` (text). The terrain's own layer combinations resource beside its visual terrain, e.g. levels/mp/mp_prison/mp_prison_terrain_8k/mp_prison_terrain_8k.layercombinations_win32.
- `move_names` (text). Names to move in its own shaders' names, as 'from=to', e.g. 'levels/mp/mp_prison/=Levels/MP_Prison/'.
- `keep3d` (boolean). Whether its own layers also draw the ground close up with their 3d shaders, which `add_converted_shaders` then has to add too: ground whose shader is missing is not drawn.
- `scattering` (boolean). Keep meshes such as stones and grass on the terrain’s own layers. Include the meshes in the level. Add their mask scale shaders with `add_converted_shaders`. A missing mesh crashes the game.

#### [`replace_terrain_decals <name> <id> <file_path> [water_height=NaN] [water_shader]`](../RimeLib.Cmd/Commands/BundleBuilding/ReplaceTerrainDecalsCommand.cs)

Requires `ITerrainDecalsConverter`.

Replace `TerrainDecals` data with JSON from `dump_terrain_decals_json`. Keep the original type, metadata and ID.

- `name` (text). The TerrainDecals resource to replace. Must exist in a mounted game.
- `id` (integer). Mount ID from `mount_game`.
- `file_path` (file). The path to the JSON file containing the new TerrainDecals data.
- `water_height` (float). Move the water geometry to this absolute Y height. Omit to keep the JSON's water as it is.
- `water_shader` (text). Only move water blocks whose surfaceShaderName is exactly this, so pools sharing the .decals stay put. Omit to move all of them.

#### [`replace_terrain_heights <name> <edits> [id=1] [save]`](../RimeLib.Cmd/Commands/BundleBuilding/ReplaceTerrainHeightsCommand.cs)

Replace heightfield samples in a terrain streaming tree and add the rebuilt resource to the bundle. The edits file contains a `nodes` array. Each node has `level`, `indexX`, `indexY` and base64-encoded `data`.

- `name` (text). The streamingtree resource to rebuild, e.g. levels/mp_001/terrain/mp001_terrain/mp001_terrain.streamingtree.
- `edits` (file). JSON file holding the edited nodes.
- `id` (integer). Mount ID from `mount_game`.
- `save` (file). Also write the rebuilt resource here, so it can be diffed against the shipped one.

#### [`raise_water_physics <name> <id> <delta_y> [new_name] [keep_mopp_offset=false]`](../RimeLib.Cmd/Commands/BundleBuilding/RaiseWaterPhysicsCommand.cs)

Move water geometry along the Y axis in `HavokPhysicsData`. Shift the vertices, MOPP origin and bounding box together. The relative MOPP tree needs no recompilation.

- `name` (text). The HavokPhysicsData (.water.mesh) resource to move. Must exist in a mounted game.
- `id` (integer). Mount ID from `mount_game`.
- `delta_y` (float). How much to add to the water's Y (e.g. 23 to raise from 67 to 90. Negative to lower).
- `new_name` (text). Publish under a different name, keeping the original's type and meta. Omit to replace in place.
- `keep_mopp_offset` (boolean). Leave the shared MOPP origin alone and move only this body. Set it when one Havok serves water bodies at different heights.

### Build mesh variation databases

#### [`build_mesh_variation_db [partition] [id=1] [varied_only=false]`](../RimeLib.Cmd/Commands/BundleBuilding/BuildMeshVariationDbCommand.cs)

Build the bundle's mesh variation database from its level partition's content and the mounted game's databases.

- `partition` (text). The level partition (LevelData or SubWorldData). Default: the bundle name without its platform prefix.
- `id` (integer). The ID of the mounted game to resolve everything outside the bundle with.
- `varied_only` (boolean). Also take the varied entries of a mesh that no database of the game has a plain entry for.

#### [`add_variation_entries <partition> <source> [id=1]`](../RimeLib.Cmd/Commands/BundleBuilding/AddVariationEntriesCommand.cs)

Copy entries for meshes in this bundle from a mounted game into this bundle’s mesh variation database.

- `partition` (text). The bundle's mesh variation database, e.g. levels/mp_prison/mp_prison/meshvariationdb_win32.
- `source` (text). The game's database to copy from, e.g. levels/mp_subway/mp_subway/meshvariationdb_win32, or * for every database of the game, for the meshes no database of the superbundle's bundles has an entry for: run once they are all built.
- `id` (integer). Mount ID.

#### [`mesh_variation_db_add_all <source_name> <target_name> <id> <include_destruction> <exclude_bundles>`](../RimeLib.Cmd/Commands/BundleBuilding/MeshVariationDbAddAllCommand.cs)

Create a `MeshVariationDatabase` partition with the source entries for every mesh in this bundle. Rime reports their texture partitions as `MVDB-TEX`.

- `source_name` (text). Source MVDB partition name that holds the entries, e.g. levels/xp1_002/cq_l/meshvariationdb_win32.
- `target_name` (text). New MVDB partition name to create, e.g. levels/mp_subway/objpack/meshvariationdb_win32.
- `id` (integer). Mount ID from `mount_game`.
- `include_destruction` (text). true = also add entries for destruction meshes. Only safe with the object's full destruction chain in the bundle.
- `exclude_bundles` (text). Comma-separated bundle names whose meshes to skip, or '-'. Re-registering a mesh the level already provides freezes the client. A 'keepbase' token keeps the shared meshes.

#### [`mesh_variation_db_add_entry <source_name> <target_name> <id> <mesh_name> [mode]`](../RimeLib.Cmd/Commands/BundleBuilding/MeshVariationDbAddEntryCommand.cs)

Create a minimal `MeshVariationDatabase` partition with one source entry. The mesh, material and texture partitions must share a bundle.

- `source_name` (text). Source MVDB partition name that holds the entry, e.g. levels/mp_017/mp_017/meshvariationdb_win32.
- `target_name` (text). Name of the MVDB partition to create in this bundle.
- `id` (integer). Mount ID from `mount_game`.
- `mesh_name` (text). Mesh asset name of the entry to copy, e.g. levels/mp_017/terrain/mp_017_waves_01_mesh.
- `mode` (text). 'all' copies every entry for the mesh, variations included. Defaults to the first entry only.

### Build shader databases and include textures

#### [`collect_drawn_shaders [id=1]`](../RimeLib.Cmd/Commands/BundleBuilding/CollectDrawnShadersCommand.cs)

Record the shaders this bundle draws with for a shader database built later in the superbundle.

- `id` (integer). Mount ID.

#### [`build_shader_database <name> [all_solutions=false] [id=1] [always] [drawn_only=false] [ground] [textures]`](../RimeLib.Cmd/Commands/BundleBuilding/BuildShaderDatabaseCommand.cs)

Build a shader database from mounted databases. Include shaders used by the bundle, engine and terrain.

- `name` (text). The shader database resource, e.g. levels/mp_subway/mp_subway/shaderdb.
- `all_solutions` (boolean). Give each shader the solutions of every database that has it, not just the first. Covers more vertex layouts.
- `id` (integer). Mount ID.
- `always` (text). Comma-separated shader name prefixes to hold however the content draws, for shaders the engine asks for by name, e.g. systems/emitter/.
- `drawn_only` (boolean). Leave out the engine's own shaders, for a bundle that a level with a database of its own loads.
- `ground` (text). The level's visual terrain, e.g. levels/my_map/terrain/my_map.visual. Adds its shaders for the near ground that the game does not have, joined from the game's.
- `textures` (text). A folder of textures. A shader that uses a texture of the same last name in another folder gets the one in this folder instead.

#### [`add_converted_shaders <name> <source> <id> <templates> <template_id> [move_names]`](../RimeLib.Cmd/Commands/BundleBuilding/AddConvertedShadersCommand.cs)

Requires `IEbxTypeLibrary + IPartitionGenerator`.

Convert shaders from another engine using a template shader’s render states. Add them to this bundle’s shader database with their partitions and textures.

- `name` (text). The bundle's shader database, built with `build_shader_database`, e.g. levels/mp_prison/mp_prison/shaderdb.
- `source` (text). The shader database of the other game, e.g. levels/mp/mp_prison/mp_prison/shaderdb.
- `id` (integer). Source mount ID from `mount_game`.
- `templates` (text). Separate `pattern=template` pairs with `;`. A matching source shader uses the target template’s render states. Use `*` to match any text.
- `template_id` (integer). Mount ID for the game of this bundle's engine holding the templates.
- `move_names` (text). Names to move, as 'from=to', as `reference_converted_partition` moves them, e.g. 'levels/mp/mp_prison/=Levels/MP_Prison/'.

#### [`add_translated_shaders <name> <template_id>`](../RimeLib.Cmd/Commands/BundleBuilding/AddTranslatedShadersCommand.cs)

Requires `IEbxTypeLibrary + IPartitionGenerator`.

Add shaders translated by `translate_shaders` to the bundle’s shader database. Use the substitutes’ solutions to draw them.

- `name` (text). The bundle's shader database, built with `build_shader_database`, e.g. levels/mp_prison/mp_prison/shaderdb.
- `template_id` (integer). Mount ID for the game of this bundle's engine holding the stand-ins.

#### [`add_shader_textures <name> [partition] [id=1]`](../RimeLib.Cmd/Commands/BundleBuilding/AddShaderTexturesCommand.cs)

Add the textures a shader database binds for the shaders this bundle's partitions use, with their closure.

- `name` (text). The shader database resource, e.g. levels/mp_subway/mp_subway/shaderdb.
- `partition` (text). The level partition whose content's shaders count (LevelData or SubWorldData), or * for every shader of the database. Default: the bundle's own partitions.
- `id` (integer). Mount ID.

#### [`resolve_shader_textures <name> <id>`](../RimeLib.Cmd/Commands/BundleBuilding/ResolveShaderTexturesCommand.cs)

Requires `IShaderResolver`.

Resolve shader texture dependencies and add them to the bundle.

- `name` (text). The name of the shader resource.
- `id` (integer). Mount ID from `mount_game`.

### Build and compare registries

#### [`derive_registry_container [partition] [id=1] [also]`](../RimeLib.Cmd/Commands/BundleBuilding/DeriveRegistryContainerCommand.cs)

Derive the bundle's registry from its level partition with the engine's measured registry rules.

- `partition` (text). The level partition (LevelData or SubWorldData). Default: the bundle name without its platform prefix.
- `id` (integer). The ID of the mounted game to resolve everything outside the bundle with.
- `also` (text). Comma-separated names of more partitions in the bundle whose content gets entries, such as a vehicle that only a mod places.

#### [`generate_registry_container`](../RimeLib.Cmd/Commands/BundleBuilding/GenerateRegistryContainerCommand.cs)

Needs the FB2 `IRegistryContainerBuilder`.

Collect networked entities, assets, blueprints and reference objects from all partitions in the bundle into a new `RegistryContainer`.

#### [`compare_registry_containers <partition_name>`](../RimeLib.Cmd/Commands/BundleBuilding/CompareRegistryContainersCommand.cs)

Needs the FB2 `IRegistryContainerBuilder`.

Compare the generated RegistryContainer (from context) to an existing one in a partition.

- `partition_name` (text). The name of the existing RegistryContainer partition to compare against.

#### [`emit_subworld_registry <partition_name> <sub_world_name> <mode>`](../RimeLib.Cmd/Commands/BundleBuilding/EmitSubworldRegistryCommand.cs)

Needs the FB2 `IRegistryContainerBuilder`.

Emit a SubWorldData partition using the registry from `generate_registry_container` and references added by `build_mesh_variation_db` or `mesh_variation_db_add_all` in this bundle.

- `partition_name` (text). Partition name to create, e.g. levels/vehmenu/m1abrams. This is what the loader looks up.
- `sub_world_name` (text). SubWorldData.Name, e.g. Levels/VehMenu/m1abrams (cosmetic. The loader keys off PartitionName).
- `mode` (text). Required. Use `mvdbonly` for mesh variation databases only or `-` for the full registry.

### Remove content and finish the bundle

These commands change the current bundle. In particular, `keep_only_partition` discards every resource and chunk, even those referenced by the retained partition.

#### [`remove_partition <name>`](../RimeLib.Cmd/Commands/BundleBuilding/RemovePartitionCommand.cs)

Remove the partition from the bundle.

- `name` (text). Partition name.

#### [`remove_resource <name>`](../RimeLib.Cmd/Commands/BundleBuilding/RemoveResourceCommand.cs)

Remove the resource from the bundle.

- `name` (text). Resource name.

#### [`keep_only_partition <name>`](../RimeLib.Cmd/Commands/BundleBuilding/KeepOnlyPartitionCommand.cs)

Keep one EBX partition and discard every other partition, resource and chunk. Use this to extract a sidecar from a bundle after resolving dependencies.

- `name` (text). The one partition name to keep, e.g. levels/vehmenu/m1abrams.

#### [`build`](../RimeLib.Cmd/Commands/BundleBuilding/BuildCommand.cs)

Add the finished bundle to the superbundle and return to Superbundle. Run `build` there to write the files.

## Enum values

The parser accepts these names. An engine name alone does not provide support. This tree has content projects for `Frostbite2_0`, `Frostbite2013_2` and `Frostbite2014_4`. The last has no matching serialization project for `build_sb`.

### EngineType

`Frostbite1_0`, `Frostbite1_5`, `Frostbite2_0`, `Frostbite2013_2`, `Frostbite2014_1`, `Frostbite2014_4`, `Frostbite2015_4`, `Frostbite2016_4`, `Frostbite2017_7`, `Frostbite2018_2`, `Frostbite2021_1`, `Frostbite2022_2`, `Frostbite2024_1`, `Frostbite2025_1`

### Formatting

`None`, `Indented`

### MeshConverterType

`Gltf`, `Glb`, `Obj`

### ResourceType

`IesResource`, `MorphTargetsResource`, `DxShaderProgramDatabase`, `TerrainDecals`, `VisualTerrain`, `TerrainStreamingTree`, `SwfMovie`, `OccluderMesh`, `RagdollResource`, `MovieTexture`, `RawFileData`, `IShaderDatabase`, `EAClothData`, `PSDResource`, `RenderTexture`, `BundleRefTableResource`, `HavokDestructionPhysicsData`, `MeshSet`, `AssetBank`, `EnlightenShaderDatabase`, `EnlightenSystem`, `DxTexture`, `Terrain`, `Dx12Texture`, `EnlightenDatabase`, `StaticEnlightenDatabase`, `EAClothAssetData`, `EAClothEntityData`, `LinearMediaAsset`, `HavokPhysicsData`, `Ps3Texture`, `AtlasTexture`, `HeightfieldDecal`, `UITtfFontFile`, `TerrainLayerCombinations`, `XenonTexture`, `CompiledLuaResource`, `NewWaveResource`, `Dx11Texture`, `ITexture`, `MeshEmitterResource`, `PamReplayResource`, `EnlightenStaticDatabase`, `AnimatedPointCloud`, `ImpulseResponse`, `AnimTrackData`, `EnlightenProbeSet`, `HavokClothPhysicsData`, `DxShaderDatabase`, `FifaPhysicsResourceData`, `ZoneStreamerGrid`, `Dx11ShaderProgramDatabase`, `None`
