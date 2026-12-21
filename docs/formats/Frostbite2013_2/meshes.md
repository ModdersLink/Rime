# Frostbite 2013.2 meshes

A mesh describes the geometry of a model. The renderer can draw the
same model at different levels of detail. Each level has its own vertex
and index buffers. The vertices carry attributes such as position and
texture coordinates. The indices group vertices into primitives such
as triangles.

The `MeshAsset` defines the model's material slots. Its `MeshSet` resource
organizes each level into **subsets**. A subset describes one draw,
including the range of indices, the layout of the vertex data and the
[material slot](materials.md) to use. For example, a window frame and
its glass can share a vertex buffer but use separate subsets.

The mesh set stores the level and subset records in a block called the
image. A relocation list identifies the pointers inside that image.
The geometry buffers can follow the image or occupy a separate chunk
that the engine streams independently.

## Split the resource

Read the Windows resource in little-endian order after decompressing any
[storage blocks](../shared/records.md). The bundle supplies 16 bytes of
metadata separately. All offsets below are decimal byte positions from
the start of the named record. The types u8, u16 and u32 are unsigned
integers of the indicated bit width. Each float occupies four bytes.

| Metadata offset | Type | Meaning |
| --- | --- | --- |
| 0 | u32 | Layout image size C |
| 4 | u32 | Embedded geometry size E including padding |
| 8 | u32 | Relocation list size R |
| 12 | u16 | Set header size 112 (`0x70`) |
| 14 | u16 | Subset stride 192 (`0xC0`) |

The image starts at byte zero, embedded geometry at C and relocations
at C + E. The relocation list has R / 4 entries without a count prefix.
Each u32 entry identifies a pointer **field** in the image. Read the
image-relative target from the low word of that eight-byte slot. A null
pointer has no relocation. An empty category can still have a pointer,
so use its count to decide whether to read any indices.

## Select the level

The header has room for six level pointers. Frostbite 2.0 has a header
of the same size, but it starts with the mesh type and has only five
pointers. Check the subset stride before choosing the layout.

| Set offset | Size in bytes | Field |
| --- | --- | --- |
| 0, 16 | 16 each | Minimum and maximum coordinates, each three floats and padding |
| 32 | 48 | Six level pointers |
| 80, 88 | 8 each | Full and short name pointers |
| 96, 100, 104 | 4 each | Name hash, mesh type and set flags |
| 108, 110 | 2 each | Active level count and total subset count |

Follow the level pointer for the desired detail. The extra `MaxInstances`
word after the type moves all subsequent level fields by four bytes
relative to Frostbite 2.0.

A level array descriptor contains a u32 count followed immediately by
an eight-byte pointer. The four category arrays contain byte indices
into the contiguous subset array. Follow them in draw order.

| Level offset | Storage | Field |
| --- | --- | --- |
| 0, 4 | u32 each | Mesh type and maximum instances |
| 8 | Descriptor | Subsets |
| 20, 32, 44, 56 | Descriptor each | Opaque, transparent, transparent decal, depth only |
| 68, 72 | u32 each | Level flags and index format |
| 76, 80, 84 | u32 each | Index, vertex and edge buffer sizes in bytes |
| 88 | 16 bytes | Geometry chunk identifier |
| 104 | u32 | Geometry offset relative to the embedded region |
| 108 | Pointer | Embedded edge data |
| 116, 124, 132 | Pointer each | Shader debug name, full level name and short name |
| 140 | u32 | Name hash |
| 144 | 8 bytes | Runtime pointer, zero on disk |
| 152 | u32 | Bone or part count |
| 156, 164 | Pointer each | Bone indices and name hashes, or part bounds and transforms |
| 172 | Pointer | Composite part masks |

Level masks select a base level (1), stream instancing (16), streaming
(64) and vertex animation (128). The availability bit `0x20000000`
describes runtime state. Rigid levels (type 0) end after the count.
Skinned levels (1) use the bone arrays. Composite levels (2) have two
four-float bounds and a transform per part plus a 24-byte mask per
subset. With 16-byte alignment, the records occupy 160, 176 and 192
bytes respectively.

An all-zero chunk identifier selects embedded geometry. Add the level's
geometry offset to C to locate its vertex buffer. For a nonzero identifier,
the vertex buffer begins at the start of the decoded chunk. In both cases,
advance by the full vertex buffer size, including padding, to find the
index buffer. Each index counts from the subset's first vertex.

## Decode a subset

| Subset offset | Storage | Field |
| --- | --- | --- |
| 0, 8 | 8 bytes each | Runtime declaration pointer (zero), material name pointer |
| 16, 20 | u32 each | Material slot and primitive count |
| 24, 28, 32 | u32 each | Start index in elements, vertex offset in bytes, vertex count |
| 36–39 | u8 each | Stride, primitive type, skinning method and palette count |
| 40 | Pointer | Palette of u16 bone indices, null for a plain rigid draw |
| 48 | 76 bytes | Vertex declaration |
| 124 | Six floats | Texture coordinate ratios |
| 148 | 44 bytes | Trailing data of unknown meaning, part of the subset stride |

Read sixteen four-byte element slots in the declaration. Each gives the
usage, format, byte offset and stream index. Four two-byte stream slots
give stride and classification. The final bytes hold the active element
count, active stream count and two padding bytes. Only active slots
describe vertex data. A skinned vertex selects a palette entry.

## Worked example with synthetic offsets

Suppose a rigid level points to two subsets beginning at image byte 272.
Category index 1 selects byte `272 + 192 = 464`. The following subset
boundary is 656. Do not round individual subsets up to 16 bytes.

Let embedded geometry start at resource byte 832 with level offset zero.
With 256 vertex bytes, the index buffer follows at byte 1088. For index
format 0, each index occupies two bytes. Start index 6 selects byte
`1088 + 6 × 2 = 1100`. Format 1 uses four-byte indices.

For a triangle list (primitive type 3), read three indices per triangle.
If the first index is 2, the vertex offset is 128 and the stride is 32,
the vertex starts at byte `832 + 128 + 2 × 32 = 1024`. For external
geometry, repeat the calculation relative to the decoded chunk start.

## Resolve the appearance

Match the mesh reference and `VariationAssetNameHash` in
`MeshVariationDatabase`. Zero selects the default. Entries and redirects
are inline structures. Frostbite 2.0 uses references to instances.
Use the [material slot](materials.md) to select the material, optional variation and
[texture parameters](textures.md). Follow the [surface shader](shaders.md) reference.

[engine index](README.md)
