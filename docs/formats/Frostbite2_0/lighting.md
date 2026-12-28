# Enlighten lighting in Frostbite 2.0

Enlighten calculates indirect lighting, the light that reaches a
surface after bouncing off other surfaces. It divides a level into
regions called radiosity systems. Each system records which other
regions contribute light to it.

The renderer uses lightmaps to shade surfaces. A lightmap atlas packs
many surfaces into one texture. Each mesh placement maps its lightmap
coordinates to a region of the atlas. For objects that move through
the level, probes supply lighting samples at points in space.

Battlefield 3 stores the atlas layout and mesh placements in
`EnlightenDatabase`. The database names separate `EnlightenSystem`
and `EnlightenProbeSet` resources. The static database holds baked
lighting values, and the shader database describes the materials
that contribute to the lighting calculation.

## Level database

After its flags and atlas dimensions, an enabled database contains the following counted lists.

1. Null-terminated radiosity system names
2. Terrain lightmap records
3. Mesh lightmap instances
4. Null-terminated probe set names

A separate count gives the total number of probes. Each radiosity system describes a region, its position in the atlas, the systems it receives light from and its visibility and lighting data.

### Step through the variable-length lists

The Windows payload is little-endian. Start with the one-byte enable flag at offset 0. If disabled, the normal lists are absent. An enabled resource stores the dynamic flag at 1, two unsigned 32-bit dimensions at 2 and 6, and the 32-bit system count at 10. Names start at 14. Advance past each terminating zero before reading the next field.

Each remaining list has its own 32-bit count. Terrain lightmaps use 48 bytes each. The first six floats give the minimum and maximum corners of the world bounds. The next four transform texture coordinates, and the final two add a translation. Mesh placements use a different stride. After both lists, read the probe set names and the total probe count. The purpose of additional trailing bytes is uncertain.

### Read a named radiosity system

A system supplies data for indirect light bouncing between surfaces. Its core, input and material sections each start with the 32-bit marker `0xAD105174` followed by a 32-bit version. For each typed block, read a four-byte type and four-byte payload length before the data.

1. Core version 22 holds 48 bytes of metadata followed by a radiosity block.
2. Input version 8 contains the input workspace block. Two signed 32-bit sizes precede the visibility bytes. The first size includes the second size word and therefore exceeds the second by four.
3. Material version 4 contains the material data block.
4. A counted list of 64-bit shader identifiers follows. Read six floats for the bounds, two unsigned 32-bit atlas coordinates, a counted array of 32-bit input system indices and the one-byte terrain flag.

These lengths delimit the solver data. They do not describe the internal encoding of each lighting calculation.

## Mapping a mesh to the atlas

Each 88-byte instance identifies a mesh asset by a 16-byte identifier and its placement by four tightly packed three-component vectors. Four floats transform the mesh’s lightmap coordinates and two more translate them into its atlas region. The same mesh at another placement can use different lighting.

## Probe sets and materials

A probe set stores forward and inverse transforms, bounds, blend distance, grid dimensions, priority, probe count and global offset. Its vectors use 16-byte slots. An optional indirection grid maps each cell to a local probe. A nonzero probe count can coexist with an absent position array.

### Resolve a separate probe resource

The resource metadata gives the cell block and fixup sizes as 32-bit words. The fixed portion of a probe set has the following layout. All offsets are bytes from the resource start.

| Offset | Bytes | Value |
| --- | --- | --- |
| 0, 64 | 64 each | Forward and inverse transforms |
| 128, 144 | 16 each | Minimum and maximum bounds |
| 160 | 4 | Blend distance as a float |
| 164 | 12 | Three unsigned grid dimensions |
| 176, 180, 184 | 4 each | Priority, probe count and global offset |
| 188, 189 | 1 each | Static set and dynamic data flags |
| 190 | 2 | Padding |
| 192, 200, 208 | 8 each | Indirection, position and valid index offsets |
| 216 | 8 | Enlighten data field |

Each array offset is relative to the beginning of the resource. Zero indicates an absent array. The offsets have no adjacent counts. Multiply the dimensions for the number of unsigned 32-bit grid entries. For positions and signed 32-bit valid indices, use the probe count. Each position occupies 16 bytes. The meaning of the fourth float in the padded vectors is uncertain.

### Synthetic probe set

Assume a 2 by 2 by 2 grid with eight probes. Place its indirection array at byte 224. The eight four-byte entries end at byte 256, where the position array begins. Eight 16-byte positions extend to byte 384, exclusive. If the valid index offset is zero, no further index bytes follow from this count. A nonzero offset would locate eight signed indices elsewhere in the resource.

### Baked lighting and material records

`StaticEnlightenDatabase` starts with an enable byte. An enabled
database stores 32-bit width, height and probe count followed by
64-byte probes. Each probe contains four vectors of four floats each.
The first three hold red, green and blue coefficients.

`EnlightenShaderDatabase` begins with a material count followed by
tightly packed 37-byte material records. A three-float color comes first, followed by a 16-byte identifier, eight-byte shader identifier and one-byte emissive flag. Frostbite 2013.2 adds padding to these material records and embeds the probe sets inside the main image.

[engine index](README.md)
