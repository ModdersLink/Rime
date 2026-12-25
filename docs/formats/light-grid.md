# Light grid

A light grid holds the indirect light of a Battlefield 3 level in points in space, called probes. It is a format of its own, made for VU: the stock game does not have it. The light baker (`Utils/LightBaker`) writes it and `build_light_grid` packs it into a mod. See [Bake the indirect light of a level](../repl-commands.md#bake-the-indirect-light-of-a-level).

A level has several grids, the finest one first. Each has cells of one size, with probes at their corners. A tile is 32 x 32 columns of cells.

## Names

| File of the baker | In the mod |
| --- | --- |
| `lightgrid.bin` | `RawFileData` resource `LEVEL/lightgrid`, the table for all game modes |
| `lightgrid-MODE.bin` | `RawFileData` resource `LEVEL/lightgrid/MODE`, the table for one game mode |
| `chunks/ID` | A chunk for each tile. Its name is the 16 bytes of the chunk ID as hexadecimal digits. |

`LEVEL` is the path of the level partition in small letters. A table for a game mode is complete, and shares the chunks of the tiles that are the same. A chunk ID is the start of the SHA-1 hash of the chunk with the lowest bit of the last byte cleared, because the game unpacks chunks with that bit itself.

## Table

All numbers are little-endian and without gaps. Integers and floats have 32 bits. A vector is three floats.

| Field | Type | Meaning |
| --- | --- | --- |
| Magic | integer | `0x4452474C`, the letters `LGRD` |
| Version | integer | 2 |
| Checksum | integer | The first four bytes of the SHA-1 hash of the scene |
| Brightness | float | The light for which the level was made: pi times the mean brightness of the sky and half of the sun on level ground |
| Counts | 5 integers | Grids, parts, lamps, tiles, entries of all part lists |
| Required | integer | 1 if the player cannot turn the grid off |
| Painted | integer | The number of painted surfaces |

These lists follow in order:

| List | For each entry |
| --- | --- |
| Grids | Float: the size of a cell in metres |
| Parts | Integer: 0 for a sun, 1 for lamps. Vector: the direction to the sun |
| Lamps | Integer: the number of the part. Two vectors: the position, and the colour times the square of the radius |
| Air | One [light](#light) with all parts, for places above the grids, filled up with zeros to a multiple of four bytes |
| Tiles | Integers: grid, X, Z, the lowest block, the height in blocks, the number of probes, the first entry in the part lists, the number of parts, the size of the chunk. Then the 16 bytes of the chunk ID |
| Part lists | Integer: the number of a part. A tile leaves out the parts that have no light in it |
| Painted | Integer: the hash of the name of a shader or an emitter whose colours already hold the daylight, as in names of the game |
| Walls | Integer for each tile: the size of its [walls](#walls) in bytes. The list is missing if no wall changes the light |

There are at most 28 parts: 15 directions of the sun over a day, the sun of the level, the lamps that are always on, then groups of lamps that go on and off together. The sky is not in this list.

## Tile

A chunk is one zlib stream with the blocks, the probes and the walls of the tile.

A block has 4 x 4 x 4 cells. The blocks go along X first (eight), then Y (the height of the tile), then Z (eight). Each has 20 bytes: 64 bits for the cells that have light, 64 bits for the corners that have a probe, and the number of its first probe as an integer. The bit of a cell or a corner is `x + 4 * (y + 4 * z)`, each from 0 to 3. The probes are in the order of the blocks and of their bits.

The bytes of the probes are sorted: the first byte of all probes, then the second byte of all, and so on. A probe is the [light](#light) of the parts of the tile and then 64 bits for the space that it sees. This space reaches one cell to each side and is split into 4 x 4 x 4 cubes. The bit of a cube is `16 * x + 4 * y + z`.

A surface takes the light of the cell at `position / cell size + 0.4 * normal`, weighted between its eight corners. A probe that does not see this place counts by 0.001, and one behind the surface by 0.02. The baker fits the light and chooses the bits for this.

## Light

A light has the sky first, then each part in order. A colour has 32 bits: nine each for red, green and blue and five for an exponent that they share, as in `DXGI_FORMAT_R9G9B9E5_SHAREDEXP`. All other numbers are signed bytes from -127 to 127.

| Bytes | Content |
| --- | --- |
| 4 | The light of a white sky, a colour |
| 3 | Its direction: X, Y and Z in steps of 1.8 / 127, as shares of the brightness of the colour |
| 3 times 6 | What a sky adds that grows along X, Y and Z: the colour as shares of the first one in steps of 1 / 127, and the direction in steps of 1.8 / 127, as shares of the brightness of the first one |
| 7 for each part | A colour and its direction. A sun is white with a strength of 1, lamps have their own colours |
| 4 | The open sky: X, Y, Z and the constant in steps of 1.8 / 127 |

The brightness of a colour is `0.3 * red + 0.59 * green + 0.11 * blue`. A surface with the normal `n` gets the colour plus the dot product of `n` and the direction.

## Walls

The walls of a tile say how its light changes when a wall breaks or a lamp goes out with its object.

1. Four integers: the numbers of walls, of changes, of changed probes and of values.
2. For each wall 20 bytes: the FNV-1a hash of its mesh name in small letters, the place of the model as a vector, the number of the part in 16 bits, and in 16 bits the number of the wall that is the fall of the whole building, or `0xFFFF`. A whole building has the part `0xFFFF`.
3. For each change four numbers of 16 bits: its wall, a second wall or `0xFFFF`, the number of its probes, and 0. A change with two walls counts when both are gone, on top of the changes of each one.
4. For each changed probe its number in the tile, in 16 bits.
5. For each changed probe an integer with a bit for each part that changes. The lowest four are the sky, the others are the parts of the tile.
6. A value of seven signed bytes for each of these bits, sorted as the bytes of the probes: an exponent, the colour in steps of `2^exponent / 127`, and the direction of the brightness in steps of `2 * 2^exponent / 127`.

A lamp that breaks is a wall with the light that it takes away, and its object as the mesh.
