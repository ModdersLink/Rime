# Frostbite 2013.2 shader databases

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
A database also identifies its quality level. For surfaces that use
tessellation, a solution can select hull and domain programs to
subdivide and evaluate patches.

## Select the database

For a level, look for the resource named after the main level with
`/shaderdb` appended. For example, `levels/mp/mp_siege/mp_siege/shaderdb`
contains programs that the level's sub-worlds can also use.

Read the Windows resource in little-endian order after removing the
[storage framing](../shared/records.md). A 32-bit unsigned count precedes
the render paths. For each path, read a 32-bit key and a 32-bit byte
length. The length covers the database that follows. Skip that many bytes
to reach the next key.

The database begins with 32-bit words for version 194, render path and
quality level. Version 182 omits the quality word. Each pool starts
with a 32-bit record count. Read the pools in order.

1. Constants, constant functions and texture functions.
2. Vertex, pixel and geometry programs, then hull and domain programs
   for tessellation.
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
with the 32-bit hash of the lowercase texture name. An external mapping
starts with a parameter name hash and parameter identifier, both 32 bits.
Each mapping ends with a 32-bit coordinate type, a 32-bit vertex usage
and a floating-point scale. A 32-bit count and that many **16-bit**
solution indices complete the entry.

## Decode a solution

Use offsets from the start of the selected 80-byte record. A signed
64-bit index of `-1` means the corresponding program or block is absent.

| Offset | Size in bytes | Field |
| --- | --- | --- |
| 0 | 8 | State hash |
| 8–11 | 1 each | Flags, surface type, blend mode and alpha reference |
| 12 | 12 | State pointer area, skip on disk |
| 24, 32, 40 | 8 each | Vertex, pixel and geometry program indices |
| 48, 56 | 8 each | Hull and domain program indices |
| 64, 72 | 8 each | Vertex and pixel constant block indices |

Read the same ordinal in the state pool. Each state occupies 32 bytes.
The geometry declaration hash links to a 32-bit hash followed by the
76-byte declaration described in [meshes](meshes.md).

| State offset | Field |
| --- | --- |
| 0, 4, 8, 12 | 32-bit hashes of the surface, vertex fragment, tessellation fragment and geometry declaration |
| 16 | Packed state word |
| 20–23 | Outdoor light enable, shadow method, shadow quality and transparency shadow enable |
| 24–28 | Clip plane count, packed flags, multisample count, quality and Boolean permutation |
| 29–31 | Unused bytes |

The low byte of the packed word combines color scale and technique.
Mode, skinning and instancing each occupy the next four bits, followed
by two bits each for object lighting and geometry space. Keep the
remaining bits and the packed flags byte intact. The packed layout
differs from version 182's separate fields.

## Worked example with synthetic pool positions

Suppose a surface entry contains solution index 2 and the solution pool
has three records beginning at resource offset 1000, after its count.
The selected record starts at `1000 + 2 × 80 = 1160`. The following state
count starts at 1240. Skip that four-byte count. State 2 begins at
`1240 + 4 + 2 × 32 = 1308`. The next pool count begins at 1340.

Read the pixel program index at solution offset 32. If it is zero, use
the first pixel record. A negative sentinel would end that lookup.

## Read the program and bindings

Each program begins with a 16-byte identifier, a 32-bit byte count
and the compiled Direct3D bytecode. A geometry record ends with a
32-bit instruction count. Other stages first supply three signed
32-bit indices for constants, constant functions and texture functions.

Vertex records also contain a length-prefixed input signature, a counted
array of six-word input elements and a counted list of null-terminated
semantic names. A count and pairs of 16-bit values follow. Their meaning
is unknown. The instruction count comes last.

Each constant block starts with its padded byte length. At offset 8,
five 64-bit offsets relative to the block locate values, textures,
external values, external textures and samplers. Their strides are 16,
152, 60, 40 and 64 bytes. At 48 and 50 read the 16-bit constant count
and value start. Five one-byte array counts follow. Arrays begin after
the 64-byte header. Round the total block size up to 16 bytes.

Constant functions begin with 16-bit entry and register counts followed
by eight-byte entries. Texture functions begin with a 32-bit count
followed by four-byte entries for function, value type, index and
parameter.

[engine index](README.md)
