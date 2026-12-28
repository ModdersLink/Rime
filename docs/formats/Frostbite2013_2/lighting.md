# Enlighten lighting in Frostbite 2013.2

Enlighten calculates indirect lighting, the light that reaches a
surface after bouncing off other surfaces. It divides a level into
regions called radiosity systems. Each system records which other
regions contribute light to it.

The renderer uses lightmaps to shade surfaces. A lightmap atlas packs
many surfaces into one texture. Each mesh placement maps its lightmap
coordinates to a region of the atlas. For objects that move through
the level, probes supply lighting samples at points in space.

Battlefield 4 embeds the radiosity systems, mesh placements and
probe sets in a single `EnlightenDatabase` image. Two separate
databases supply baked lighting values and material properties.

## Database image

The bundle supplies 16 bytes of resource metadata. Four 32-bit words give the flags, image size, relocation table size and padding. The image stores references as offsets. The relocation table identifies the fields to adjust when the image loads.

The image starts with the output atlas width and height. The counts and offsets below locate the main arrays.

| Contents | Count offset | Array pointer offset | Bytes per entry |
| --- | --- | --- | --- |
| Mesh instances | `0x08` | `0x10` | 48 |
| Radiosity systems | `0x20` | `0x24` | 112 |
| Probe sets | `0x2C` | `0x30` | `0xF0` |

Each mesh instance starts with six floats that transform lightmap coordinates into atlas coordinates. The key at byte 32 combines the mesh asset identifier with its quantized position, rotation and scale. Different placements of one mesh can select different regions.

Radiosity systems record their bounds, atlas position, input systems and lighting data. A probe set stores a spatial grid, transforms, priority and a range of probes. Grid cells select local probes. A separate index array maps them to solved values.

### Resolve image offsets

The Windows image uses little-endian values. Read 32-bit atlas dimensions at offsets 0 and 4. Array counts occupy four bytes and array pointers occupy eight. A pointer is an offset measured from the beginning of the database image, even when it occurs inside a nested record. Do not insert padding before the pointer at `0x24`. Use the offsets in the image rather than advancing by the size of the preceding array.

The terrain lightmap count at `0x0C` was zero in the examined levels. The mesh instance layout alone does not establish how to read a nonempty terrain array.

### Match a placement

Each mesh entry’s first four floats form the coordinate transform. The next two add a translation. The 32-bit placement key at offset 32 uses FNV-1 over the 16 bytes of the mesh asset identifier followed by integer placement components.

To reproduce the placement key, use the lengths of the three transform rows as scale factors. Derive the rotation quaternion from the rows before removing scale.

1. Multiply position and scale components by 100 and quaternion components by 10000. Add 0.4999 to each result and truncate toward zero. For example, position −1 becomes −99.
2. After the identifier bytes, append signed 32-bit little-endian integers in order of position (x, y, z), quaternion (x, y, z, w) and scale (x, y, z).
3. Start with 2166136261. For each byte, multiply by 16777619, keep the low 32 bits and apply exclusive OR with the byte.

For a synthetic identifier with consecutive bytes from `00` through `0F`, position (−1, 0, 0), identity rotation (0, 0, 0, 1) and unit scale, the result is `0x0CB01440`. Rounding near a quantization boundary can change the key even when two placements look identical.

### Read the lighting dependencies

Each 112-byte system record describes one radiosity region. Offsets in this table locate fields within the record. The pointers stored there still use the image base.

| Offset | Value |
| --- | --- |
| `0x00`, `0x10` | Minimum and maximum bounds in 16-byte slots |
| `0x20`, `0x24` | Horizontal and vertical atlas positions |
| `0x28`, `0x2C` | Input system count and shader count |
| `0x30`, `0x38` | Pointers to 32-bit input indices and 64-bit shader identifiers |
| `0x40` | Core data pointer |
| `0x50` | Workspace array pointer |
| `0x58`, `0x60` | Visibility and material data pointers |

The core stores its system index at byte 8. The radiosity block descriptor starts at core offset `0x30`. A block descriptor pairs an eight-byte pointer with a 32-bit byte count. Each 32-byte workspace entry similarly gives a system index at 8 and a block descriptor at 16. The region’s own workspace is the entry matching its system index.

### Connect grid cells to solved probes

Each set begins with a 16-byte prefix before its two transforms and bounds. Blend distance starts at `0xB0`. Three 32-bit grid dimensions follow. Priority, probe count and global offset begin at `0xC0`, `0xC4` and `0xC8`. The two flag bytes follow at `0xCC` and `0xCD`.

Read eight-byte pointers at `0xD0`, `0xD8`, `0xE0` and `0xE8` for the grid, positions, valid indices and solve data. Multiply the dimensions to count grid cells. Each cell stores a 32-bit local index. Positions occupy 16 bytes per probe. Each probe has a signed 32-bit index into the solved values. The global offset counts probes in preceding sets.

## Baked probes and materials

An enabled `EnlightenStaticDatabase` stores atlas dimensions and a probe array. Its relocation table identifies the array pointer at byte 12. A disabled database contains only `0xDEADBEEF`.

The metadata for `EnlightenShaderDatabase` gives the payload size and material count. Each material occupies 48 bytes. In a material, the three color floats start at 0. Four padding bytes precede the 16-byte identifier at 16. The 64-bit shader identifier starts at 32 and the emissive flag at 40. Seven padding bytes complete the record.

### Synthetic static database

An enabled static image starts with 32-bit width, height and probe count. The eight-byte pointer at 12 holds 32. The remaining header bytes are zero. Each probe stores four four-float vectors, with the first three carrying the red, green and blue coefficients.

For three probes the image size is `32 + 3 × 64 = 224` bytes. The relocation table adds four bytes, bringing the payload to 228. Its only word is 12, the position of the pointer field. The pointer’s **value** is 32, the first probe’s position. The metadata stores the enable word, image size, relocation size and padding separately.

[engine index](README.md)
