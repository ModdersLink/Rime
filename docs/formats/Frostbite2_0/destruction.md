# Breakable bodies in Frostbite 2.0

A destruction resource describes how an object in Battlefield 3 can break apart. Each breakable body links a rigid body, which moves and collides, to a breakable shape, which groups pieces that can detach. Connections between child shapes describe which pieces support one another.

For example, several collision shapes can represent one wall panel. The key map associates their collision keys with a single child. When the panel breaks away, the game can remove all its keys together and check which neighboring panels still have support.

## Locate the bodies

Resource type `0x4864737B` uses the [physics resource layout](physics.md). Read four little-endian 32-bit lengths from the bundle metadata. In order they measure the shared header and arrays, the 32-bit Havok image, the 64-bit image and the external fixup region. These lengths apply to the uncompressed payload.

In the installed Paris facade resource `parisfacade04_c90_open_destruction_physics_0_win32`, the lengths are 1,600, 211,440, 255,040 and 84,376 bytes. The images start at 1,600 and 213,040. Fixups start at 468,080. The resource ends at 552,456.

The facade header has 46 local boxes at byte 64. Each spans 32 bytes. The last box is zero. Only 45 material indices follow at byte 1,536. The three four-byte material words begin at 1,584. The extra box has no corresponding child. Debris clusters can have matching counts, so always read the individual array counts.

Follow the root's named variants to the memory resource container. Its handles point to objects. A regular Main and a server Main can share a rigid body. Both client and server prefer the server Main when present. Identify the role from the body’s flag set.

## Follow object references

Offset pairs below give decimal bytes for four-byte and eight-byte pointers, respectively. Measure from the start of each object. Local fixups connect pointer slots to array data. Global fixups connect slots to objects. A zero slot with a fixup still has a target. Use the fixups for the selected image.

| Object | Offset pair | Field |
| --- | --- | --- |
| `hkMemoryResourceContainer` | 16 / 32 | Handles array |
| `hkMemoryResourceHandle` | 8 / 16 | Object pointer |
| `hkdBreakableBody` | 16 / 32 | Rigid body pointer |
| Same | 20 / 40 | Breakable shape pointer |
| Same | 24 / 48 | Controller pointer |
| Same | 32 / 64 | Object properties array |
| `hkdBreakableShape` | 16 / 32 | Four floats for centre of mass and mass |
| Same | 52 / 72 | Children array |
| Same | 64 / 88 | Collision shape pointer |
| Same | 76 / 112 | Object properties array |
| Same | 88 / 128 | Strength float |

An array stores a pointer slot, a signed 32-bit element count and a 32-bit capacity word with bit 31 set. A child record starts with a rotation quaternion at 0, a translation vector at 16 and a child pointer at 32. The stride is 48 / 64 bytes.

## Decode properties and flags

An object property has a 32-bit key at 0 and a pointer at 4 / 8. The stride is 8 / 16. The following keys select different target types.

| Key | Owner | Target |
| --- | --- | --- |
| `0xF0001013` | Body or simple shape | Flag set |
| `0xF0001015` | Main body | Shape key to child map |
| `0xF0001010` | Compound shape | Support connections |
| `0xF0010000` | Simple shape | Graphics shape and display parts |
| `0xF0001012` | Simple shape | Optional fracture |
| `0xF0001011` | Shape | Optional action list |
| `0xF0010008` | Regular body | Global decoration data |

Flag sets, maps and connection lists each have their array at 8 / 16. Each flag occupies 16 bytes. Its four words hold the key, padding, low value and high value. The high word is zero for these flags.

Body flag `0xF0010006` and shape flag `0xF0010001` distinguish Main (1), Debris (2), Decoration (3) and Inside (4). On a Main child, `0xF023DFE4` holds the first flat ordinal without its high bit. Flag `0xF023DFE5` holds the number of keys. Optional flag `0xF0010002` selects a debris cluster slot.

## Trace a panel removal

In this synthetic 32-bit example, a fixed post A supports panel B, which supports C. The key map has one row per child in compound order. Each row has an array of unsigned 32-bit keys at 0 and a child pointer at 12 / 16. The stride is 16 / 24.

1. With rows at data offset `0x200`, row B starts at `0x210`. Its child pointer at `0x21C` resolves to B.
2. Count 2 and capacity word `0x80000002` describe two keys. Follow the local fixup at `0x210`. Bytes `01 00 00 80 02 00 00 80` give keys `0x80000001` and `0x80000002`. B’s first ordinal is 1.
3. Removing B disables both keys. To determine what remains supported, follow the compound’s connection list.

A connection stores pivots at 0 and 16, separating normal at 32, float area at 48 and endpoint pointers at 52 / 56 and 56 / 64. Its stride is 64 / 80. Removing B cuts both A–B and B–C. Only A remains fixed, so C can detach even though neither of B’s keys belongs to C.

[engine index](README.md)
