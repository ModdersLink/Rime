# Havok physics in Frostbite 2013.2

A collision resource (`HavokPhysicsData`) defines the geometry Battlefield 4 tests for contact. A static compound groups shapes and places them in the world. Two instances can use the same shape at different positions and belong to different model parts.

Frostbite stores bounds and material indices for those parts. A Havok 2012.2 packfile stores the shapes and their placement as a binary image of connected objects. Each pointer width has its own image. When loading an image, the engine uses fixups to restore pointers between objects and their data.

## Collision resources

Four little-endian 32-bit byte lengths in the bundle metadata divide the payload into a shared header and arrays, a 32-bit packfile, a 64-bit packfile and a final region of pointer fixups and relocation offsets. The part arrays include local bounds, optional translations and material indices. Each material index selects an entry in the material table.

### Read the wrapper before the shapes

The Windows resource uses little-endian fields. The wrapper begins with a 32-bit part count. In the ordinary 64-byte layout, each array has a four-byte count immediately followed by an eight-byte resource-relative offset.

| Count offset | Pointer offset | Array contents |
| --- | --- | --- |
| 4 | 8 | Optional four-float translations |
| 16 | 20 | Local bounds, two four-float slots per part |
| 28 | 32 | One byte per part selecting the fallback material |
| 40 | 44 | Four-byte material and flag words |

The array data starts on 16-byte boundaries. These offsets are measured from the beginning of the uncompressed resource. Inside the packfile, use the data section and the pointer fixups to find an array’s backing storage. The next offsets apply to the 32-bit layout only. Wider pointer slots change the native record layout.

The external region starts with two 32-bit buffer sizes, followed by the buffers for the 32-bit and 64-bit images. Each buffer stores local pairs (source, target) for arrays and strings, then global triples (source, section, target) for object references. Each component is a signed 32-bit word.

In the `__data__` section header, `GlobalFixupsOffset` gives the start of the global triples within this image’s external fixup buffer. `LocalFixupsOffset` gives the combined size of both runs. Local pairs begin at buffer offset zero. A source of −1 can end the local records before the declared boundary. Seek to `GlobalFixupsOffset` to read the first global triple. The source and target offsets inside each record are relative to the packfile’s data section.

### Read a compound instance

In a static compound, the instance array descriptor starts at byte 32. Follow the instance array’s pointer fixup. Its count is the 32-bit word at compound offset 36. Apply a stride of 64 bytes to the array data.

| Instance offset | Contents |
| --- | --- |
| 0 | Translation in a 16-byte slot |
| 16 | Quaternion in x, y, z, w order |
| 32 | Scale in a 16-byte slot |
| 48 | Four-byte child shape pointer |
| 52, 56 | Filter information and child mask |
| 60 | Four-byte user data |

For a static model group member, the high byte of user data gives the part count. The lower bits give the first part. For example, the synthetic user word `0x0200000A` assigns two parts starting at part 10. A zero high byte gives no member range in this encoding. The low bits alone do not establish that the instance owns a part.

### Decode compressed mesh sections

A compressed mesh stores a hierarchy of bounding boxes. Havok can discard entire sections outside a query before testing individual triangles.

The user data palette array starts at shape offset 44. The mesh tree begins at 80. The following offsets are relative to the **tree**.

| Offset | Meaning |
| --- | --- |
| 16, 32 | Minimum and maximum of the whole tree |
| 60 | Section array |
| 72 | Primitive array |
| 84 | Shared vertex index array |
| 96, 108 | Packed and shared vertex arrays |
| 120 | Data runs |

Each 96-byte section carries its own minimum and maximum at 16 and 32. Three origin floats begin at 48 and three scale floats at 60. Byte 72 holds the first packed vertex index as a 32-bit word. Bytes 88 and 89 count local vertices and shared indices.

1. For a packed vertex, split a 32-bit word into 11, 11 and 10 bits from low to high. For each axis, multiply the integer by that axis’s scale and add its origin. The synthetic word `0x00C01001` gives integers 1, 2 and 3.
2. Follow the shared index range from the word at 76, shifted right by eight. Shared vertices use 21, 21 and 22 bits across the whole tree’s bounds. Divide each integer by the maximum for its bit width and interpolate between the corresponding bounds.
3. At 80 and 84, read the primitive and data run ranges. The low byte gives the count and the upper bits give the first array index.
4. Interpret each primitive as four one-byte indices into the section’s local vertices followed by shared vertices. Skip `DE AD DE AD`. Emit triangle `a,b,c` and, when `c` differs from `d`, a second triangle `a,c,d`.

An eight-byte data run selects a user data palette index in the second byte of its first word. The first two bytes of the second word give the first primitive and count. A palette value of `0x00050003` identifies part 3 and material slot 5. This split differs from the static compound’s part range.

## Destruction, ragdolls and cloth

[Destruction resources](destruction.md) carry breakable bodies, child shapes, fracture data and actions. A breakable body describes how its pieces can separate. Its collision geometry describes what a query can hit.

[Ragdoll resources](ragdolls.md) pair physical bodies with joint constraints. The resource metadata gives the sizes of the 32-bit and 64-bit packfiles.

A cloth resource (`HavokClothPhysicsData`) stores its lengths inside the payload. Read two little-endian 32-bit byte counts at offsets 0 and 4. The 32-bit image starts at byte 8. The 64-bit image starts at `8 + size32`. Use the full declared size of each image, including any bytes after its last Havok section.

[engine index](README.md)
