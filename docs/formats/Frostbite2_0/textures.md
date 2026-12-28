# Frostbite 2.0 textures

A texture stores image data that a shader samples while drawing a
surface. A [material](materials.md) can bind different textures for
surface color and for the direction of the surface normal.

The engine can stream an image at several resolutions. Each resolution
is a **mip level**. The levels for one image form a chain, from the
largest image to the smallest. A cube texture has one chain per face.

The `DxTexture` resource holds a 128-byte header. It identifies the
chunk containing the image data and describes the dimensions, pixel
format and byte size of each level. Battlefield 3 also uses this layout
for [emitter atlases](#locate-an-emitter-image-in-an-atlas), which
combine several images in one texture.

## Read the Direct3D header

The format numbers below apply to version 10 on Windows. Check the
version field before interpreting them.

Offsets are in bytes from the start of the resource. Read the fields in
little-endian order without adding alignment between them. The type
names u8, u16 and u32 indicate unsigned integers of that bit width.
Dimensions use signed 16-bit integers.

| Offset | Storage | Meaning |
| --- | --- | --- |
| 0 | u32 | Version 10 |
| 4, 8 | u32 each | Texture type and pixel format |
| 12 | u32 | Flags |
| 16, 18, 20, 22 | 2 bytes each | Width, height, depth and slice count |
| 24 | 2 bytes | Unused, zero |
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

Frostbite 2013.2 also uses a 128-byte header. Its first two words
describe offsets into compressed data. Reading those words as a version
and a type can give plausible values for the wrong fields.

## Determine the image layout

Type codes 0 through 6 select a 2D image, cube, volume, 2D array, 1D
array, 1D image and cube array respectively. A cube face or array slice
has its own chain. A volume has a single chain with depth slices inside
each level.

Common flag masks include streaming (`0x01`), sRGB gamma (`0x02`),
on-demand loading (`0x08`), mutable data (`0x10`), no mip skipping
(`0x20`) and continuous streaming (`0x400`). Keep platform-specific bits
separate from the pixel format.

Selected format codes determine the unit of storage. For compressed
images the unit is a square block of four by four texels.

| Code | Format | Bytes per unit |
| --- | --- | --- |
| 0 | DXT1 | 8 per block |
| 1, 2, 4 | DXT3, DXT5, DXN | 16 per block |
| 3 | DXT5A | 8 per block |
| 9 | ARGB8888 | 4 per texel in red, green, blue, alpha order |
| 10 | L8 | 1 per texel |
| 13 | ABGR16F | 8 per texel |

## Find a level in the decoded chunk

First remove the [storage block framing](../shared/records.md).
A block-compressed image still consists of compressed texel blocks
after this step. The header sizes include padding at the end of each row.

1. For level n, shift each dimension right by n bits and clamp it to
   at least one. For a volume, reduce depth the same way.
2. For block compression, divide width and height by four, rounding
   each up separately. Even the smallest level occupies a whole block.
3. Multiply units across by bytes per unit. Round each row up to a
   multiple of four bytes before multiplying by the row count.
4. Multiply the row size by the number of rows and, for volumes, by
   the current depth. Compare the result with size entry n.
5. For face or slice s, begin at `s × chainSize`. Add all level sizes
   before n. Both indices start at zero.

## Worked example with synthetic dimensions

Consider a 2D array with two slices, each a 5 × 3 L8 image with three
levels. The dimensions shrink to 2 × 1 and then 1 × 1.

| Level | Stored row bytes | Rows | Level bytes |
| --- | --- | --- | --- |
| 0 | 8 | 3 | 24 |
| 1 | 4 | 1 | 4 |
| 2 | 4 | 1 | 4 |

A chain occupies 32 bytes and the chunk contains 64 decoded bytes.
Level 1 of slice 1 begins at `32 + 24 = 56`. Read two L8 values
and skip the two padding bytes. Counting only texels would place the
same level at byte 33.

## Locate an emitter image in an atlas

Battlefield 3 uses ordinary texture resources for emitter atlases.
Find the emitter's texture name in the atlas entries. The entry's minimum
and maximum texture coordinates bound its image inside the shared
texture. Follow the atlas texture's chunk reference and apply the level
calculation above to the whole atlas. The entry describes a rectangle
within a level. It does not give a separate chunk offset.

Frostbite 2013.2 also has a distinct `AtlasTexture` resource type with
a shorter header.

### Platform differences

The PlayStation 3 `Ps3Texture` uses a big-endian version 10 header
with 32-bit flags. Keep the platform and texture type with the data
when interpreting the format code.

[engine index](README.md)
