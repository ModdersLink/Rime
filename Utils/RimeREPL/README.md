# RimeREPL

RimeREPL is Rime's command line. It's a thin front end: the contexts and every command live in
[`RimeLib.Cmd`](../../RimeLib.Cmd), and the REPL reads lines, hands them to the current context and
prints the output. Everything Rime can do without the editor (mounting games, inspecting and dumping content,
building superbundles, generating levels and game types) is reached from here.

It runs in three modes:

| Mode | How | For |
|---|---|---|
| Interactive | `RimeREPL` | Exploring: history, tab completion, a prompt that shows where you are |
| Script file | `RimeREPL commands.txt` | Repeatable jobs, one command per line |
| Piped stdin | `... \| RimeREPL` | Other tools driving it, or a long-lived session through a FIFO |

## Contents

- [Getting started](#getting-started)
- [How it works](#how-it-works)
- [Contexts](#contexts)
- [Commands and arguments](#commands-and-arguments)
- [Scripts and piped input](#scripts-and-piped-input)
- [Common workflows](#common-workflows)
- [Adding a command](#adding-a-command)

## Getting started

### Build

From the repository root:

```sh
dotnet build Utils/RimeREPL/RimeREPL.csproj -c Debug
```

This builds the REPL into `bin/Debug/` together with **every engine project** (`RimeLib.*.Frostbite*`). The
REPL doesn't reference those, it loads them at run time, so they're built alongside it and placed in the same
folder. Engine assemblies left in `bin/` from another branch whose project no longer exists are deleted after
the build, because a stale one breaks mounting.

### Generate the game types

Reading partitions needs the game's types, `RimeLib.Serialization.<Game>`, which are generated rather than
checked in. On a fresh clone, or after the schemas change, generate them once from the repository root:

```sh
echo "generate_types schemas" | dotnet bin/Debug/RimeREPL.dll
```

That writes the shared interfaces and every game's project from `schemas/`, adds them to the solution and builds
them into `bin/Debug/`, where the REPL finds them. See the
[main README](../../README.md#games-and-their-types-bindings) for what they are.

### Run

```sh
dotnet bin/Debug/RimeREPL.dll            # interactive
dotnet bin/Debug/RimeREPL.dll job.txt    # run a script
dotnet bin/Debug/RimeREPL.dll -q job.txt # run a script, no output
```

(`bin/Debug/RimeREPL` or `RimeREPL.exe` works too.)

### A first session

```
[0 games mounted]
> mount_game "/games/Battlefield 3" Frostbite2_0 true Venice
Reading with Venice's types.
Mounting game. Please wait...
Game successfully mounted with id '1'.

[0 games mounted]
> select_game 1

[1 - /games/Battlefield 3 - Frostbite2_0]
> help
...
> where_is levels/mp_subway/mp_subway
> dump_partition_json levels/mp_subway/mp_subway ./mp_subway.json
> exit

[1 games mounted]
> exit
```

- `mount_game <path> <engine> [auto_mount] [game]`: `auto_mount true` mounts every superbundle and bundle up
  front (slower, but everything is reachable); `false` mounts only the layout, and you mount what you need with
  `mount_sb` / `mount_bundle`. The game's internal name (`Venice`, `Warsaw`, `Havana`) is required, even though
  it's shown as optional: it comes after `auto_mount`, so give `auto_mount` too.
- The line in brackets is the current context. `help` lists the commands it offers.
- `exit` leaves the current context; in the base context it quits. So does Ctrl-C.

## How it works

```
Program.Main
 ├─ loads every RimeLib.*.dll next to the executable    (engine and game assemblies, so
 │                                                        EngineInterfaceRegistry and GameTypes find them)
 ├─ parses options (-q, commands file)
 └─ runs one of:
      REPL                     interactive: key handling, history, completion
      ProcessCommandsFromFile  one line at a time; DROP switches to interactive
      ProcessCommandsFromStdin one line at a time, with markers for callers
                    │
                    ▼
      ExecutionContext.ProcessCommand(line, writer, out nextContext)       (RimeLib.Cmd)
        parse arguments → find the command type registered under its name
        → create it, fill its [CommandArgument] properties → Execute(ref context, writer)
```

- **Program.cs**: start-up and the two non-interactive modes. Loading every `RimeLib.*.dll` up front matters:
  `EngineInterfaceRegistry` finds implementations by scanning the loaded assemblies, and nothing references
  the engine projects, so without this their commands would be missing.
- **REPL.cs**: the interactive loop. It reads keys itself (`Console.ReadKey`) to support history, cursor
  movement and inline suggestions, so it needs a real console; with redirected input the REPL switches to
  plain line reading on its own.
- **RimeLib.Cmd**: `ExecutionContext` (commands, help, completion), the contexts in `Contexts/`, and the
  commands in `Commands/<Context>/`.

A command's `Execute` gets the current context by `ref` and can replace it. That's how contexts are entered
(`select_game` sets a `GameContext`) and left (`exit` sets the parent). When the context becomes null, the REPL
ends.

## Contexts

The REPL is always in one context. Each has its own commands; `help` lists them.

```
BaseContext                         [N games mounted]
 └─ select_game <id> ──────────►  GameContext                  [id - path - engine]
                                   inspect, dump, verify, extract, round-trip one mounted game
                                    └─ build_sb <name> ... ─►  SbBuildingContext     build a superbundle for this game
                                         └─ build_bundle <name> ─►  BundleBuildingContext
                                                                     add/replace partitions, resources, chunks
```

| Context | Entered with | What it's for | Leaves with |
|---|---|---|---|
| Base | start | `mount_game`, `dismount_game`, `list_games`, `select_game`, `build_level`, `generate_level`, `generate_types`, `extract_types`, `compare_schemas` | `exit` (quits) |
| Game | `select_game <id>` | Listing and mounting superbundles and bundles; dumping partitions, resources, chunks, meshes, textures, shaders, terrain; analysis (`analyze_level`, `where_is`, `find_partitions`); checks (`round_trip_*`, `verify_superbundle`, `check_*`); `extract_ebx_types`; `build_sb` | `exit` |
| Superbundle building | `build_sb <name> <folder> [cas]` inside a game: for that game, of its engine | Adding bundles and chunks | `build` (writes it), `exit` |
| Bundle building | `build_bundle <name>` inside a superbundle | Adding, replacing, cloning and removing partitions, resources and chunks; converted content from another game; registries, mesh variation databases, shader databases | `build` (adds it to the superbundle) |

The game context offers only what the engine supports: commands that need, say, `IMeshConverter` appear only
when the mounted engine has an implementation. A command that needs an interface the engine lacks says
*not supported on &lt;engine&gt;*.

Several games can be mounted at once; each gets an id (`list_games`). Commands that copy from another game
(the bundle building context's `reference_converted_partition`, for example) take that game's id.

## Commands and arguments

```
help                  the commands of the current context, with their arguments
help <command>        one command's usage and argument descriptions
```

- Arguments are **positional**, in the order `help` shows them: `<required>`, `[optional]`. To give an optional
  argument you must give every one before it.
- Quote arguments with spaces: `"/games/Battlefield 3"`. Inside quotes, `\"` is a literal quote.
- Booleans are `true` / `false`. Enums take a member name (`Frostbite2013_2`). Paths may be relative to the
  current directory.
- Command names are case-insensitive.

Interactive keys:

| Key | Does |
|---|---|
| Tab | Suggests completions, again for the next one: command names, `help`'s argument, enum values, file and folder paths |
| → or Enter | Accepts the shown suggestion |
| ↑ / ↓ | History |
| ← / → | Move the cursor |
| Ctrl-C | Quit |

## Scripts and piped input

### Script files

One command per line, run in order from the base context. Contexts carry across lines, exactly as typed:

```
mount_game "/games/Battlefield 3" Frostbite2_0 true Venice
select_game 1
dump_level_meshes glb levels/mp_subway/mp_subway ./mp_subway.gltf
DROP
```

A line reading exactly `DROP` hands over to the interactive REPL once the script is done, with the games it
mounted still mounted. Empty lines are skipped. The script keeps going after a failing command.

`External/RimeScripts/` has older examples. They predate required game names and `build_sb` inside a game:
add the name to their `mount_game` lines, and run `build_sb <name> <folder> [cas]` after `select_game`.

### Piped stdin

When input is redirected, lines are read from stdin. `#` lines and blank lines are skipped, and every command's
output is framed so a calling program can tell where it ends:

```
> select_game 1
...output...
[time] 0.0s
<<< done
```

An exception is printed as `[error] ...` and the session continues. This mode suits tools that drive Rime, or a
session kept open across many commands (mounting a whole game takes a while):

```sh
mkfifo /tmp/rime.in
tail -f /tmp/rime.in | dotnet bin/Debug/RimeREPL.dll > rime.log &
echo 'mount_game "/games/Battlefield 3" Frostbite2_0 true Venice' > /tmp/rime.in
echo 'select_game 1' > /tmp/rime.in
```

## Common workflows

### Generate a level from patches

What Venice Unleashed runs before joining a server, and what the editor's *Generate Level* does: the game's
own level plus `.rimepatch` files in load order, written whole as its own superbundle. The game folder is only
read.

```
generate_level "/games/Battlefield 3" Frostbite2_0 win32/levels/mp_subway/mp_subway ./out false "a.rimepatch;b.rimepatch" Venice
```

Arguments: game folder, engine, the level's superbundle, output folder, `cas` (`false` writes everything inline),
the patches separated by `;`, and the game's internal name.

### Build a level from a recipe

```
mount_game "/games/Battlefield 3" Frostbite2_0 true Venice
build_level docs/recipes/mp_subway.json
```

A recipe names the mounted game's id, the superbundle and its bundles, and lets the builder derive each
bundle's registry and mesh variation database. See `docs/recipes/` and `docs/level-builder-plan.md`.

### Build a superbundle by hand

```
mount_game "/games/Battlefield 3" Frostbite2_0 false Venice
select_game 1
build_sb mysb ./out false
build_bundle win32/levels/mylevel/mylevel
add_partition levels/mylevel/mylevel ./mylevel.ebx
build
build
```

The first `build` finishes the bundle and returns to the superbundle; the second writes the superbundle and
returns to the game.

### Add a game's types

```
mount_game "/games/Battlefield Hardline" Frostbite2013_2 false Havana
select_game 1
extract_ebx_types schemas/Havana.json
exit
generate_types schemas /tmp/rime-types
```

The full procedure, including overrides and checks, is in the
[main README](../../README.md#adding-a-game).

### Check Rime against a game

All read-only:

```
round_trip_partitions <bundle> [limit] [output folder]   read and rewrite partitions, compare with shipped bytes
round_trip_resources ...                                  the same for resources
verify_superbundle ...                                    check a superbundle Rime wrote
```

## Adding a command

1. Create a class in `RimeLib.Cmd/Commands/<Context>/`, deriving from `Command`:

   ```csharp
   using System.IO;
   using RimeLib.Cmd.Attributes;
   using RimeLib.Cmd.Contexts;

   namespace RimeLib.Cmd.Commands.Game
   {
       [CommandDescription("Counts the partitions whose name starts with a prefix.")]
       public class CountPartitionsCommand : Command
       {
           [CommandArgument(Description = "The name prefix, e.g. levels/mp_subway/.")]
           public string? Prefix { get; set; }

           [CommandArgument(Description = "Whether to list them too. Defaults to false.", Optional = true)]
           public bool List { get; set; }

           public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
           {
               var s_Mounter = ((GameContext)p_Context).GetMounter();
               ...
               p_Writer.WriteLine($"{s_Count} partitions.");
               return true;
           }
       }
   }
   ```

   - The command's name is the class name in snake case without `Command`: `count_partitions`.
   - Arguments are the `[CommandArgument]` properties, **in declaration order** (the attribute records its
     line number). Optional ones must come last: registering a command with an optional argument before a
     required one throws. Supported types: `string`, primitives (numbers, `bool`), enums, `GUID`, `FileInfo` and
     `DirectoryInfo` (the last three get tab completion).
   - Write all output to `p_Writer`, not the console, so `-q` and piped mode work. Return `false` on failure.
   - For engine code, use `Require<T>(engine, p_Writer)`: it returns the implementation, or writes *not
     supported on &lt;engine&gt;* and returns null.
   - To enter a context, assign a new one to `p_Context` (with the current one as its parent).

2. Register it in its context's constructor (`RimeLib.Cmd/Contexts/<Context>.cs`):

   ```csharp
   RegisterCommand<CountPartitionsCommand>();
   ```

   In `GameContext`, put it inside the `IsSupported<...>` block of the engine interface it needs, if any, so it
   only appears for engines that have it.

3. Tests for command logic go in `RimeLib.Cmd.Tests`.
