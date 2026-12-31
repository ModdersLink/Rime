# Frostbite 2013.2 textures

A texture stores image data that a shader samples while drawing a
surface. A [material](materials.md) can bind different textures for
surface color and for the direction of the surface normal.

The engine can stream an image at several resolutions. Each resolution
is a **mip level**. The levels for one image form a chain, from the
largest image to the smallest. A cube texture has one chain per face.

The `DxTexture` resource holds a 128-byte header. It identifies the
chunk containing the image data and describes the dimensions, pixel
format and byte size of each level. Battlefield 4 also has a separate
[`AtlasTexture` format](#read-an-atlas) for multiple images packed into
one texture. Its 32-byte header has no level size table.

## Read the Direct3D header

Offsets are in bytes from the start of the resource. Read the fields in
little-endian order without adding alignment between them. The type
names u8, u16 and u32 indicate unsigned integers of that bit width.
Dimensions use signed 16-bit integers.

| Offset | Storage | Meaning |
| --- | --- | --- |
| 0, 4 | u32 each | Compressed chunk offsets for the second and third mip levels |
| 8, 12 | u32 each | Texture type and pixel format |
| 16 | u16 | Flags |
| 18, 20, 22, 24 | 2 bytes each | Width, height, depth and slice count |
| 26, 27 | u8 each | Mip count and base index |
| 28 | 16 bytes | `StreamingChunkId`, the globally unique identifier of the image chunk |
| 44 | 15 u32 values | Byte sizes of successive mip levels |
| 104 | u32 | Byte size of one complete chain |
| 108 | u32 | Hash of the lowercase resource name |
| 112 | 16 bytes | Fixed-width texture group name, padded with zeros |

The base index identifies the first level loaded at full quality.
The mip count gives the number of active size entries. The table
always occupies 15 slots, including any unused entries. The group
assigns the texture to a streaming budget.

For an ASCII resource name, start with `h = 0x1505`. For each lowercase
name byte before the terminator, compute `h = (h × 0x21) XOR byte`
and keep the low 32 bits. Compare the result with the word at 108.

Frostbite 2.0 stores a version at offset zero and a wider flags field.
Both layouts place the chunk identifier at 28, so a correct chunk lookup
alone cannot confirm that you read the dimensions correctly.

Need for Speed Rivals still has the Frostbite 2.0 layout: version 10 at
offset 0, type and format at 4 and 8, 32-bit flags at 12, the dimensions
from 16 and an unused zero word at 24. It has no compressed mip offsets.
Its rows are tightly packed like those of the other 2013.2 games.

Dragon Age: Inquisition, on Frostbite 2014.1, has the 2013.2 header.

The format codes differ between the games. Take them from the
`TextureFormat` enum of the game's own type information. The codes
below are those of Battlefield 4.

## Determine the image layout

Type codes 0 through 6 select a 2D image, cube, volume, 2D array, 1D
array, 1D image and cube array respectively. A cube face or array slice
has its own chain. A volume has a single chain with depth slices inside
each level.

The provisional flag assignments include streaming (`0x01`), sRGB gamma (`0x02`),
on-demand loading (`0x08`), mutable data (`0x10`), no mip skipping
(`0x20`) and continuous streaming (`0x400`). These assignments match
Frostbite 2.0. Their meanings in 2013.2 are not all confirmed.

Selected format codes determine the unit of storage. For compressed
images the unit is a square block of four by four texels.

| Code | Format | Bytes per unit |
| --- | --- | --- |
| 0 | DXT1 | 8 per block |
| 1 | DXT1A | 8 per block |
| 2, 3, 5, 6 | DXT3, DXT5, DXN, BC7 | 16 per block |
| 4 | DXT5A | 8 per block |
| 11 | ARGB8888 | 4 per texel |
| 12 | L8 | 1 per texel |
| 15 | ABGR16F | 8 per texel |

## Find a level in the decoded chunk

First remove the [storage block framing](../shared/records.md).
A block-compressed image still consists of compressed texel blocks
after this step. The offsets at 0 and 4 address the compressed chunk.
Adding decoded sizes cannot recover those offsets.

1. For level n, shift each dimension right by n bits and clamp it to
   at least one. For a volume, reduce depth the same way.
2. For block compression, divide width and height by four, rounding
   each up separately. Even the smallest level occupies a whole block.
3. Multiply units across by bytes per unit. Rows are tightly packed.
   Do not add Frostbite 2.0 row padding.
4. Multiply the row size by the number of rows and, for volumes, by
   the current depth. Compare the result with size entry n.
5. For face or slice s, begin at `s × chainSize`. Add all level sizes
   before n. Both indices start at zero.

## Worked example with synthetic dimensions

Consider a 2D array with two slices, each a 5 × 3 L8 image with three
levels. The dimensions shrink to 2 × 1 and then 1 × 1.

| Level | Stored row bytes | Rows | Level bytes |
| --- | --- | --- | --- |
| 0 | 5 | 3 | 15 |
| 1 | 2 | 1 | 2 |
| 2 | 1 | 1 | 1 |

A chain occupies 18 bytes and the chunk contains 36 decoded bytes.
Level 1 of slice 1 begins at `18 + 15 = 33` and occupies two bytes.
Applying four-byte row alignment would incorrectly place it at byte 56.

## Read an atlas

An `AtlasTexture` header begins with four u16 fields at offsets 0, 2,
4 and 6 for flags, width, height and an unused zero word. Flag bit 0
marks a normal map. Two floats at 8 and 12 give border width and
height. A 16-byte chunk identifier starts at 16.

The chunk stores consecutive BC3 (DXT5) levels. Start at full resolution
and include another level only if its smaller dimension remains at least
four texels. A synthetic 16 × 8 atlas has a 128-byte first level and a
32-byte 8 × 4 level, for 160 bytes total. The next level would be too small.

### Platform differences

The PlayStation 3 `Ps3Texture` uses a big-endian version 10 header
with 32-bit flags. Keep the platform and texture type with the data
when interpreting the format code.

[engine index](README.md)
