# Rime

Rime is a set of .NET libraries and tools for reading, converting and rebuilding Frostbite game data.
It mounts a game's files (layouts, tables of contents, superbundles, bundles, CAS), reads partitions
(EBX), meshes, textures, shaders, terrain, Havok physics, animation and audio, and writes them back out:
whole bundles and superbundles included.

Its main use is making maps for **Battlefield 3 through Venice Unleashed (VU)**. A map is edited as a set of
changes against the game's own files and saved as a `.rimepatch`. Before joining a server, each player's
local Rime generates the level from vanilla BF3 plus the server's patches as its own `.sb`/`.toc`, which VU
loads in place of the vanilla level. The game's own files are only ever read, never changed. Content can also
be brought over from other games (BF4, Hardline) and converted to BF3's engine on the way.

There are three ways in:

| Front end | What it is |
|---|---|
| **RimeREPL** (`Utils/RimeREPL`) | A command line over every library: mount games, inspect and dump content, build superbundles, generate levels and game types. See [its README](Utils/RimeREPL/README.md). |
| **RimeLib.UI** | The editor (Avalonia): open several games, browse and view their content, edit with undo, save a project and export `.rimepatch` files. Work in progress, see [PLAN.md](PLAN.md). |
| **The libraries** | Everything above is built on `RimeLib.*`, which can be used directly. |

## Contents

- [Supported games](#supported-games)
- [Getting started](#getting-started)
- [Project structure](#project-structure)
- [How it fits together](#how-it-fits-together)
- [Games and their types (bindings)](#games-and-their-types-bindings)
- [Adding a game](#adding-a-game)
- [Adding engine support](#adding-engine-support)
- [Development](#development)
- [Further reading](#further-reading)

## Supported games

Rime is organised by **engine version** (`EngineType`: `Frostbite2_0`, `Frostbite2013_2`, ...) and by
**game**, identified by its **internal name**:

| Game | Engine | Internal name | Status |
|---|---|---|---|
| Battlefield 3 | `Frostbite2_0` | `Venice` | Read, write, build; the target of level generation |
| Battlefield 4 | `Frostbite2013_2` | `Warsaw` | Read, write; source for conversion to BF3 |
| Battlefield Hardline | `Frostbite2013_2` | `Havana` | Read, write; source for conversion to BF3 |
| Frostbite 2014.4 games | `Frostbite2014_4` | — | Mounting only (`RimeLib.Content.Frostbite2014_4`) |

Other internal names, for reference when adding a game: Battlefield 1 `Tunguska`, Battlefield V `Casablanca`,
Star Wars Battlefront II `Walrus`, Mass Effect Andromeda `Contact`, Dragon Age Inquisition `DA3`.

## Getting started

### Requirements

- The **.NET 11 SDK**.
- Linux or Windows. A few projects are Windows-only (`BuildInfoProxy`, a C++ project) and a few tests expect
  Windows paths; everything else builds and runs on both.
- A game install to work with. Rime reads it and never writes to it.

### First build

The per-game types assemblies (`RimeLib.Serialization.Venice`, `.Warsaw`, `.Havana`) are **generated** from
the checked-in schemas in `schemas/` and are not in the repository (they are gitignored). Several projects in
the solution reference them, and the REPL needs the shared interfaces (`RimeLib.Serialization.Types/Generated`)
to build, so generation runs from `Utils/TypeGen`, which references only `RimeLib.CodeGen` and needs nothing
generated:

```sh
# 1. Build TypeGen and generate the shared interfaces and every game's types project from schemas/ into an
#    output folder. It only writes files: it builds nothing and doesn't touch the solution.
cd /path/to/Rime
dotnet build Utils/TypeGen/TypeGen.csproj -c Debug
dotnet Utils/TypeGen/bin/Debug/TypeGen.dll schemas /tmp/rime-types

# 2. Copy the output next to the solution (each game's project folder, and Generated/ over
#    RimeLib.Serialization.Types/Generated), add any new game project to the solution, and build.
cp -r /tmp/rime-types/RimeLib.Serialization.* .
dotnet build RimeLibLite.sln -c Debug
```

Every project writes to `bin/<Configuration>/` at the repository root, so the REPL, the engine assemblies and
the game assemblies all end up side by side. That matters: engine and game assemblies are loaded from that
folder at run time by name, not referenced.

Repeat step 2 whenever a schema, `schemas/overrides.json` or `schemas/members/` changes, or after pulling
changes to them.

### First commands

```sh
dotnet bin/Debug/RimeREPL.dll
```

```
> mount_game "/games/Battlefield 3" Frostbite2_0 true Venice
> select_game 1
> list_sb
> dump_partition_json levels/mp_subway/mp_subway ./mp_subway.json
> exit
> exit
```

The [RimeREPL README](Utils/RimeREPL/README.md) covers contexts, scripts and the common workflows.

## Project structure

### Base and engine projects

Most areas come as a pair or more: a **base project** with the interfaces, engine-neutral models and the
algorithms over them, and one **engine project** per engine version with that engine's layouts and the
implementations.

```
RimeLib.Mesh                 base: IMeshConverter, IMeshSetCodec, neutral mesh model
RimeLib.Mesh.Frostbite2_0    engine: BF3 mesh layouts, implements the interfaces for Frostbite2_0
RimeLib.Mesh.Frostbite2013_2 engine: BF4/Hardline mesh layouts
```

A base project must never reference an engine project. It reaches engine code only through
`EngineInterfaceRegistry` (see [How it fits together](#how-it-fits-together)). `Directory.Build.targets`
enforces this: a `RimeLib.*` project without "Frostbite" in its name that references one with it fails to
build. Tests and applications are exempt.

| Area | Base | Engines | What it covers |
|---|---|---|---|
| Core | `RimeLibLite` | — | `EngineType`, `EngineInterfaceRegistry`, `AssemblyUtils`, IO and hashing helpers |
| Content | `RimeLib.Content` | `2_0`, `2013_2`, `2014_4` | Mounting (`IEngineMounter`): layouts, TOCs, superbundles, bundles, CAS, chunks, resources. Writing bundles and superbundles (`BundleBuilder`, `SuperbundleBuilder`). |
| Serialization | `RimeLib.Serialization` | `2_0`, `2013_2` | EBX partitions: readers, writers, layouts, schema reader (`IEbxSchemaReader`), JSON, partition conversion between engines |
| Types | `RimeLib.Serialization.Types` | — | Shared, generated interfaces and enums over every game's types; `GameTypes`, `ITypeFactory` (see [Games and their types](#games-and-their-types-bindings)) |
| Game types | `RimeLib.Serialization.<Game>` | — | Generated, one per game: the game's `fb.*` classes. Not checked in. |
| Code generation | `RimeLib.CodeGen` | — | Schema extraction, merging and the C# emitters behind `extract_ebx_types` / `generate_types` |
| Mesh | `RimeLib.Mesh` | `2_0`, `2013_2` | Mesh sets, conversion, export |
| Texture | `RimeLib.Texture` | `2_0`, `2013_2` | Texture codecs, conversion, generation |
| Shader | `RimeLib.Shader` | `2_0`, `2013_2` | Shader databases, translation |
| Terrain | `RimeLib.Terrain` | `2_0`, `2013_2`, `3` | Visual terrain, terrain decals, heights |
| Havok | `RimeLib.Havok` | `2_0`, `2013_2` | Havok physics objects, destruction, conversion |
| Animation | `RimeLib.Animation` | `2_0`, `2013_2` | Animation banks and codecs |
| Enlighten | `RimeLib.Enlighten` | `2_0`, `2013_2` | Enlighten lighting data |
| Audio | `RimeLib.Audio` | — | Sound data |
| Toolkit | `RimeLib.Toolkit` | `2_0` | Higher-level operations built on the rest (`IToolKit`) |
| Modding | `RimeLib.Modding` | — | `.rimepatch` reading and applying, `LevelGenerator` (the headless generator), `GameTypeLoading` |
| Editor | `RimeLib.Editor` | — | Editor model with no UI: game sessions, assets, undo, change tracking, projects |
| UI | `RimeLib.UI` | — | The Avalonia editor: docking, Vulkan viewport, asset browser |
| Commands | `RimeLib.Cmd` | — | The REPL's contexts and commands, and the pipelines they drive (closures, cross-engine conversion, registry and mesh variation derivation) |

### Other folders

| Folder | What it holds |
|---|---|
| `Utils/` | Small standalone tools: `RimeREPL`, extractors (`ContentExtractor`, `MeshExtractor`, `TextureExtractor`, `AudioExtractor`, `EbxExtractor`, ...), `FBCCompiler`, `HavokTool`, `InitFsTool`, ... |
| `schemas/` | Every game's type schema (`<Game>.json`), `overrides.json`, hand-written members (`members/<Game>/`), and reports `generate_types` writes (`conflicts.md`, `reports/`) |
| `docs/` | Design notes (`level-builder-plan.md`) and level recipes for `build_level` (`recipes/`) |
| `RimeLib.Tests`, `RimeLib.Cmd.Tests` | xUnit tests |
| `External/` | Reference material: 010 Editor templates, 3ds Max and Python scripts, sample REPL scripts (`RimeScripts/`) |
| `PLAN.md`, `PLAN_MULTIGAME.md` | The editor plan and the multi-game types plan, with decisions and status per phase |

## How it fits together

### Loading an engine at run time

Nothing references an engine project directly. When a game is mounted, `AssemblyUtils.LoadEngine(engine)`
loads `RimeLib.Content.<Engine>` and, where they exist, `RimeLib.Havok`, `.Texture`, `.Serialization`,
`.Shader`, `.Mesh`, `.Terrain`, `.Toolkit` + `.<Engine>`, by name, from the application's folder.

Code then asks for what it needs:

```csharp
var mounter = EngineInterfaceRegistry.Create<IEngineMounter>(EngineType.Frostbite2013_2);
if (EngineInterfaceRegistry.IsSupported<IMeshConverter>(engine)) { ... }
```

`EngineInterfaceRegistry` scans the loaded assemblies for classes that implement the interface (every engine
interface extends `IEngineInterface`) and asks each which engines it supports. An engine gets the
implementation of the **newest engine at or below it** that lists it: a struct can live in the oldest engine
project with that layout and name the later engines it still fits, and an engine whose layout changed brings
its own implementation, which then wins.

### Mounting and reading

```
IEngineMounter.Mount(path)  →  superbundles → bundles → partitions / resources / chunks (raw bytes)
                                                │
                       game's types (GameTypes) ▼
                                     EbxReader → fb.* objects, seen through shared interfaces (IMeshAsset)
```

Mounting needs no types. Reading a partition into objects needs the game's types (next section).

### Generating a level

`LevelGenerator` (RimeLib.Modding) takes a game folder, the level's superbundle and `.rimepatch` files in load
order, applies the patches' field-level changes to the game's own partitions, and writes the whole level as a
new superbundle in an output folder. Identical inputs give byte-identical output. The REPL's `generate_level`
and the editor's *Build → Generate Level…* both call it.

## Games and their types (bindings)

Frostbite data is made of typed objects (`MeshAsset`, `SoldierEntityData`, ...), the `fb.*` types. Their
layouts belong to the **game**, not the engine: BF4 and Hardline share an engine, but `AILocoVaultTaskData` is
48 bytes in one and 144 in the other. So each game has its own types, its **bindings**: a generated assembly,
`RimeLib.Serialization.<InternalName>`.

```
schemas/<Game>.json ──generate_types──►  RimeLib.Serialization.Types/Generated   (shared, checked in)
schemas/overrides.json                     IMeshAsset, ... : the union of every game's fields
schemas/members/<Game>/*.cs                shared enums: the union of every game's members
                                        ►  RimeLib.Serialization.<Game>          (one per game, gitignored)
                                           fb.* classes with the game's file layout and Serialize,
                                           implementing the interfaces; <Game>Enums, <Game>TypeFactory
```

- **A schema** (`schemas/<Game>.json`) lists every type the game's EBX describes: kind, module, base, size,
  alignment; per field its name, type, offset and flags; enum members; defaults where known. Schemas are
  checked in, so generating types never needs the games installed.
- **Interfaces** are the union of all games. A field a game doesn't have reads as its default and throws
  `FieldNotInGameException` when set; `obj.HasField(name)` tells in advance. Enums are per game in the classes
  (so values are written as the game expects) and shared in the interfaces, mapped by member name.
- **Rime code uses only the interfaces.** It creates objects through the game's factory,
  `types.Factory.Create<IMeshAsset>()`, never `new fb.X()`. The writers refuse a partition that mixes objects
  from two games.
- **Loading:** `GameTypes.TryLoad("Warsaw", out var types)` loads `RimeLib.Serialization.Warsaw` from the
  application folder. The assembly names its game, engine and factory with
  `[assembly: GameTypes("Warsaw", EngineType.Frostbite2013_2, typeof(WarsawTypeFactory))]`.
- **Every game must be named.** `mount_game`, `generate_level`, editor sessions and projects take the internal
  name; neither engine has types of its own any more. The REPL's other commands run inside the selected game
  (`select_game`) and take it from there: `extract_ebx_types`, `round_trip_partitions`, and `build_sb`, whose
  superbundle is for that game, of its engine.

The names in the generated code are not invented by Rime: they're the ones the EBX type descriptors carry.

> The older binding mechanism (`RimeLib.Bindings.<Engine>.<Game>`, `AssemblyUtils.LoadBindingAssembly`) is
> what this replaced. It's still in the code but unused, and goes in phase 7 of
> [PLAN_MULTIGAME.md](PLAN_MULTIGAME.md).

## Adding a game

For a game whose engine Rime can already mount (see [Adding engine support](#adding-engine-support) if it
can't). The example adds Hardline, `Havana`, on `Frostbite2013_2`.

**1. Mount it without types.** A game with no types yet still mounts, with a warning; only extraction works.

```
> mount_game "/games/Battlefield Hardline" Frostbite2013_2 false Havana
Warning: there are no types for Havana yet (RimeLib.Serialization.Havana is missing). ...
> select_game 1
```

**2. Extract its schema** from the type descriptors of every partition. Modules and the classes that untyped
references hold are filled in from the other schemas in the same folder, by type and field name.

```
> extract_ebx_types schemas/Havana.json
> exit
```

If the file exists, the new schema is **merged** into it, not replacing it: EBX gives the file layout of every
type it has, defaults and types from other sources are kept, and nothing is dropped.

**3. Generate.** This regenerates the shared interfaces and *every* game's project (the interfaces are the
union of all of them) into an output folder. It only writes files: copy them next to the solution (each
`RimeLib.Serialization.<Game>/`, and `RimeLib.Serialization.Types/Generated` over the project's own), add a new
game's project to `RimeLibLite.sln`, and build.

```
> generate_types schemas /tmp/rime-types
```

**4. Read `schemas/conflicts.md`.** It lists what the schemas couldn't decide: fields whose type differs
between games (left out of the interface until resolved), types whose base differs, and enum members only some
games have (often a rename). Resolve them in `schemas/overrides.json`:

```jsonc
{
  "Havana": {
    // the game's enum member is another game's member of that name
    "enumAliases": { "SomeEnum.SomeEnum_OldName": "SomeEnum_NewName" },
    // the game's field appears on the interface under another name
    "fieldRenames": { "SomeType.Field": "SignedField" }
  }
}
```

Hand-written members for a generated class (e.g. `Vec3.ToString()` in Venice) go in
`schemas/members/<Game>/<Type>.cs` and are inserted at the end of the class. Then run `generate_types` again
and copy the output. A name in `overrides.json` that no longer exists fails generation, so stale overrides can't linger.

**5. Check it.** Mount with the name, which now loads the types, and round-trip a level's partitions: each is
read with the game's types and written back, and the bytes compared with the shipped ones.

```
> mount_game "/games/Battlefield Hardline" Frostbite2013_2 true Havana
> select_game 1
> round_trip_partitions <a bundle, e.g. one of the level's from list_bundles>
```

It reports each partition as identical, same content, or failed; give it an output folder as a third argument
to keep the shipped and written bytes of the ones that differ.

**6. Commit** the schema, `overrides.json`, `members/`, `conflicts.md` and `RimeLib.Serialization.Types/Generated`.
The game project itself stays out of git; others get it by running `generate_types` and copying the output.

Do not edit generated files by hand: neither a game's `fb/` folder nor `RimeLib.Serialization.Types/Generated`.
Change the schema, the overrides or the members and regenerate. The hand-written parts of
`RimeLib.Serialization.Types` (`GameTypes`, `MathTypes`, the exceptions, ...) are the files outside `Generated/`.

## Adding engine support

A new engine version needs, at the least, a content project so its games can be mounted, and a serialization
project so their partitions can be read.

1. **Add the engine** to `EngineType` (`RimeLibLite/Frostbite/EngineType.cs`) if it isn't there.
2. **Create the engine project** next to its base: `RimeLib.<Area>.<EngineType>`, for example
   `RimeLib.Content.Frostbite2015_4`. The name has to be exactly that: `AssemblyUtils` loads
   `RimeLib.<Area>.<EngineType>` by name. It references its base project (and `RimeLibLite`); nothing references
   it. RimeREPL builds every `RimeLib.*.Frostbite*` project with itself, so a new one is picked up.
3. **Implement the base project's interfaces**, each class with a public parameterless constructor and
   `GetSupportedEngines()`:

   ```csharp
   public class EngineMounter : IEngineMounter
   {
       public EngineType[] GetSupportedEngines() => new[] { EngineType.Frostbite2015_4 };
       ...
   }
   ```

   Content needs `IEngineMounter`; Serialization needs the EBX reader and `IEbxSchemaReader` (so
   `extract_ebx_types` can make the first schema). Other areas are optional: commands that need an interface
   the engine lacks say *not supported on &lt;engine&gt;*, and the REPL's game context only offers commands whose
   interfaces the engine has.
4. **Reuse what still fits.** If an older engine's implementation is right for the new engine too, add the new
   engine to its `GetSupportedEngines()` instead of copying it; the newest implementation at or below an engine
   wins.
5. **Add its games** as in [Adding a game](#adding-a-game). The emitters write classes in the style of the
   game's engine, so a new serialization format also needs an emitter in `RimeLib.CodeGen/Emit`.

Keep engine-specific code in engine projects. If base code needs something from an engine, declare an
interface in the base project and implement it in the engine project.

## Development

### Building and testing

```sh
dotnet build RimeLibLite.sln -c Debug
dotnet test RimeLib.Tests
dotnet test RimeLib.Cmd.Tests
```

Tests are unit tests and don't need a game installed. A few expect Windows paths and fail elsewhere. Checks
against a real game (`round_trip_partitions`, `verify_superbundle`, ...) are done from the REPL, read-only.

Running the editor:

```sh
dotnet run --project RimeLib.UI
```

### Conventions

- Naming: `m_Field` for fields, `s_Local` for locals and statics, `p_Parameter` for parameters. Match the
  indentation of the file you're in.
- Base projects never reference engine projects (enforced at build time, see
  [Project structure](#project-structure)).
- Rime code reaches game types through the interfaces in `RimeLib.Serialization.Types` and creates objects
  through a game's factory. Only a game's own tests and single-game tools reference a game assembly, under an
  extern alias (`<ProjectReference ... Aliases="Venice" />`).
- Game files are read-only. Anything Rime produces goes to its own output folder.
- Server GC is on for every application (`Directory.Build.props`): mounting a whole game allocates gigabytes
  from all cores, and the workstation GC spent most of the mount paused.

### Adding a REPL command

See [Utils/RimeREPL/README.md](Utils/RimeREPL/README.md#adding-a-command).

### Releases

`pwsh ./build-release.ps1 [-Runtime win-x64] [-Configuration Release]` builds RimeREPL, generates the game
types from `schemas/`, and publishes the REPL (self-contained), every engine assembly and every game's types
into `dist/`. CI (`.github/workflows/build.yml`, .NET 11 SDK) runs the same script on pushes to `master` and
`development` and uploads `dist/` as the `Rime-win-x64` artifact.

## Further reading

- [Utils/RimeREPL/README.md](Utils/RimeREPL/README.md): the REPL, its contexts and workflows.
- [PLAN.md](PLAN.md): the editor, projects, change tracking, `.rimepatch` and level generation.
- [PLAN_MULTIGAME.md](PLAN_MULTIGAME.md): per-game types, schemas, interfaces, overrides and conversion.
- [docs/level-builder-plan.md](docs/level-builder-plan.md): building level superbundles from recipes.
- [schemas/conflicts.md](schemas/conflicts.md): the current differences between games' types.
