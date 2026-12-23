# Havok physics in Frostbite 2.0

A collision resource (`HavokPhysicsData`) defines the shapes Battlefield 3 tests for contact and the model parts those shapes represent. When a projectile hits a compound shape, Havok returns a key that identifies the hit within the compound. The game uses the part number to identify the piece it hit and the material slot to determine the physical response.

Frostbite stores part bounds and materials in a shared header and arrays. Havok 2010.2 stores the collision objects in a packfile, a binary image of the objects and their references. The resource includes a copy for each pointer width.

## Resource layout

Bundle metadata stores four little-endian 32-bit byte lengths. The payload contains the corresponding regions in order.

1. A shared header and its arrays describe the parts.
2. A 32-bit Havok packfile contains the native objects for a 32-bit process.
3. A 64-bit packfile represents the same physics with wider pointers.
4. Pointer fixups and relocation offsets identify references the loader must restore.

### Decode the shared header

Start at byte zero of the uncompressed resource. Let `H`, `X`, `Y` and `Z` denote the four metadata lengths in the order above. The first packfile starts at `H`, the second at `H + X` and the external references at `H + X + Y`. The two native layouts represent the same objects. Pointer width changes the member offsets and the locations of the pointer fixups.

In the ordinary header the first unsigned 32-bit word gives the part count. Each array descriptor places an eight-byte resource-relative offset immediately after a 32-bit count, even when the offset field is not aligned to eight bytes. Water resources can have a fifth array slot.

| Count at | Offset at | Elements |
| --- | --- | --- |
| 4 | 8 | Zero translations or one four-float translation per part |
| 16 | 20 | One 32-byte local box per part, minimum and maximum each in a four-float slot |
| 28 | 32 | One unsigned byte per part selecting its fallback material |
| 40 | 44 | Unsigned 32-bit material words, including the final flags word |

A float at 52 gives the scale. Bytes 56 and 57 give the number of distinct fallback slots and the highest one. Padding completes the 64-byte header. Array bodies occupy successive 16-byte-aligned regions. Empty translations can point to byte 64, the same address as the first box.

In the sampled water resources, the first array offset is 80 instead of 64. A fifth array count at 52 and pointer at 56 move the scale to 64 and the two material bytes to 68 and 69. The fifth array is empty in all 24 observed water resources, so its element layout is unknown. The relocation list has a fifth entry, 56.

### Resolve the pointers

A packfile root identifies a physics container by name. Its arrays refer to shapes and constraints. The backed array stores a pointer-width slot, a signed 32-bit count and a 32-bit capacity with the high bit set for packfile-owned storage. A zero pointer in the file can be a placeholder. Check the pointer’s location in the fixups before treating it as null.

The external region starts with the 32-bit byte sizes of the two fixup buffers. The buffers follow in pointer-width order. Within each buffer, offsets use the packfile data section as their base.

- Local pairs of signed 32-bit offsets identify the pointer slot and backing storage, such as a string or array.
- Global triples identify the pointer slot, destination section 2 and target object offset. Shared references can name the same target.
- Each run ends on a 16-byte boundary. Padding bytes are `FF`, so a source offset of −1 is padding.

In the `__data__` section header, `GlobalFixupsOffset` gives the start of the global triples within this image’s external fixup buffer. `LocalFixupsOffset` gives the combined size of both runs. Local pairs begin at buffer offset zero. A source of −1 can end the local records before the declared boundary. Seek to `GlobalFixupsOffset` to read the first global triple. The source and target offsets inside each record are relative to the packfile’s data section.

The ordinary resource ends with the four 32-bit values `8, 20, 32, 44`. They locate the header’s pointer fields. The loader adds the header base to the values stored at those positions.

### Worked example from Subway

The installed `levels/mp_subway/objects/parkentrance/ped_05_physics_0_win32` resource has metadata `80000000701e00008025000098060000`. Its lengths are 128, 7792, 9600 and 1688 bytes.

The 32-bit file begins at 128 and the 64-bit file at 7920. The external region starts at 17520. Its two size words specify 832 bytes each. The second buffer starts at 18360. Header relocations occupy the last 16 bytes from 19192 to the end at 19208.

The one part has no translation array elements. Its box starts at 64 and material index at 96. That byte selects slot zero. At 112 the two material words are `0x00000492` and zero.

## From a hit to a part

A body can use a primitive, convex hull, triangle mesh or compound shape. A spatial query tree narrows the search to candidate shapes. A triangle can identify a part and a different material slot. When a hit supplies no material override, the part’s material index selects the table entry.

[Breakable bodies](destruction.md) group collision pieces into children and record connections between them. The shape-key map lets one child own several keys. Removing the child must disable all its pieces.

[Ragdolls](ragdolls.md) use a separate resource. Its metadata gives the sizes of two standalone packfiles. Bodies and joint constraints describe the physical skeleton, and bone mappings connect its motion to the animated pose.

[engine index](README.md)
