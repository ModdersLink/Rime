# Frostbite 2.0 shader databases

A shader database holds the compiled programs the renderer uses to
draw surfaces. A [material](materials.md) names a surface shader.
The surface entry in the database lists the ways the renderer can
draw that surface. For example, a skinned model and a rigid model
can use the same material but need different vertex programs.

Each **solution** selects a set of programs and bindings. The bindings
specify which constants and textures the programs use. A matching
**solution state** describes when the solution applies. The renderer
compares that state with the [mesh subset's vertex layout](meshes.md)
and draw settings, including lighting and skinning.

Each render path has its own database. Within it, separate arrays
called pools let solutions share programs, bindings and vertex layouts.
The [built-in program database](#built-in-programs) groups programs
by name and stage instead of by surface.

## Select the database

For a level, look for the resource named after the main level with
`/shaderdb` appended. For example, `levels/mp_subway/mp_subway/shaderdb`
contains programs that the level's sub-worlds can also use.

Read the Windows resource in little-endian order after removing the
[storage framing](../shared/records.md). A 32-bit unsigned count precedes
the render paths. For each path, read a 32-bit key and a 32-bit byte
length. The length covers the database that follows. Skip that many bytes
to reach the next key.

The database begins with 32-bit words for version 182 and render path.
Version 194 adds a quality word before the first pool. Each pool starts
with a 32-bit record count. Read the pools in order.

1. Constants, constant functions and texture functions.
2. Vertex, pixel and geometry programs.
3. Solutions and solution states. The two counts must agree.
4. Geometry declarations and surface shader entries.

Record each pool's start as you read it. Many records contain variable
lengths. A solution stores indices within individual pools, so the same
integer can refer to unrelated records in different pools.

## Find the surface and its solutions

The surface entry key is the hash of the lowercase shader asset
partition name. Offsets in this table start at the entry's first byte.

| Offset | Size in bytes | Field |
| --- | --- | --- |
| 0, 4 | 4 each | Key and surface shader type |
| 8, 9 | 1 each | Flags and active Boolean parameter count |
| 10, 11 | 1 each | Default and required Boolean masks |
| 12 | 32 | Eight 32-bit parameter identifiers, including unused slots |
| 44 | 4 | Streamed texture count |

Read that many [texture](textures.md) mappings, then a 32-bit count
of external texture mappings and their records. A direct mapping starts
with a null-terminated name. An external mapping starts with a null-terminated
parameter name and a 32-bit parameter identifier.
Each mapping ends with a 32-bit coordinate type, a 32-bit vertex usage
and a floating-point scale. A 32-bit count and that many **16-bit**
solution indices complete the entry.

## Decode a solution

Use offsets from the start of the selected 64-byte record. A signed
64-bit index of `-1` means the corresponding program or block is absent.

| Offset | Size in bytes | Field |
| --- | --- | --- |
| 0 | 8 | State hash |
| 8–11 | 1 each | Flags, surface type, blend mode and alpha reference |
| 12 | 12 | State pointer area, skip on disk |
| 24, 32, 40 | 8 each | Vertex, pixel and geometry program indices |
| 48, 56 | 8 each | Vertex and pixel constant block indices |

Read the same ordinal in the state pool. Each state occupies 32 bytes.
The geometry declaration hash links to a 32-bit hash followed by the
76-byte declaration described in [meshes](meshes.md).

| State offset | Field |
| --- | --- |
| 0, 4, 8 | 32-bit hashes of the surface, vertex fragment and geometry declaration |
| 12–16 | Mode, geometry space, skinning, instancing and object lighting |
| 17–21 | Color scale, technique, Boolean permutation, clip plane count and heightfield tessellation |
| 22–26 | Outdoor light enable, shadow method, shadow quality, transparency shadow enable and multisample count |
| 27–31 | Unused bytes |

Each field after the hashes occupies one byte. Compare all relevant
draw settings. A matching geometry declaration alone can identify several
solutions with different lighting or skinning.

## Worked example with synthetic pool positions

Suppose a surface entry contains solution index 2 and the solution pool
has three records beginning at resource offset 1000, after its count.
The selected record starts at `1000 + 2 × 64 = 1128`. The following state
count starts at 1192. Skip that four-byte count. State 2 begins at
`1192 + 4 + 2 × 32 = 1260`. The next pool count begins at 1292.

Read the pixel program index at solution offset 32. If it is zero, use
the first pixel record. A negative sentinel would end that lookup.

## Read the program and bindings

Each program begins with a 16-byte identifier, a 32-bit byte count
and the compiled Direct3D bytecode. A geometry record ends with a
32-bit instruction count. Other stages first supply three signed
32-bit indices for constants, constant functions and texture functions.

Vertex records also contain a length-prefixed input signature, a counted
array of six-word input elements and a counted list of null-terminated
semantic names. The instruction count comes last.

Each constant block starts with its padded byte length. At offset 8,
five 64-bit offsets relative to the block locate values, textures,
external values, external textures and samplers. Their strides are 16,
152, 60, 40 and 64 bytes. At 48 and 50 read the 16-bit constant count
and value start. Five one-byte array counts follow. Arrays begin after
the 64-byte header. Round the total block size up to 16 bytes.

## Built-in programs

`DxShaderProgramDatabase` uses a different lookup. Each render path
groups named programs by stage. Read a null-terminated name, 32-bit
byte length and bytecode. Vertex records also contain a declaration.
Each built-in program has six 16-bit permutation counts followed by
six 16-bit offsets. The final counted table pairs 32-bit masks with
32-bit indices.

[engine index](README.md)
