# Breakable bodies in Frostbite 2013.2

A destruction resource describes the pieces of a breakable object in Battlefield 4, the connections that hold them together and the materials that determine their strength. Fracture records describe how a piece can split into debris.

A breakable body links a controller, a rigid body for motion and collision, and a breakable shape. A wall can have a compound shape with one child per panel. Each child points to a breakable material. Panels that share a material share its strength.

Havok 2012.2 stores strength on the material. The inline strength offset used in Battlefield 3 selects unrelated bytes in this layout.

## Find the object in the packfile

For a destruction resource (`0x4864737B`), read the four little-endian lengths from the [physics resource metadata](physics.md). They delimit the shared header and part arrays, the 32-bit image, the 64-bit image and the external fixups. All lengths apply after decompression. Choose the fixups for the same pointer width as the image.

Start at the root container’s named variants. Follow the memory resource container and its handles to the breakable bodies. A handle points to an object. Its name alone does not establish the layout. Use the class associated with the object’s start offset to select the record below.

The tables describe the **32-bit Windows image**. Offsets are decimal bytes from the start of the named object or array element. Each pointer occupies four bytes. Local fixups resolve storage such as array elements. Global fixups resolve object references. A zero pointer slot can have a target in the fixups. An empty slot without a fixup has no target.

An array descriptor occupies 12 bytes. It contains a pointer slot, a signed 32-bit element count and a capacity word whose high bit is a flag. Use the count to bound the array. Align vector data to 16 bytes.

## Follow the body and shape

The first eight bytes of each referenced object below contain the Havok object header. The controller and breakable shape are part of the base body.

| Offset | Bytes | `hkdBreakableBody` field |
| --- | --- | --- |
| 8, 12 | 4 each | Controller, breakable shape |
| 16 | 1 | Body type and flags |
| 18 | 2 | Constraint strength |
| 20 | 4 | Reserved pointer slot |
| 24, 28 | 4 each | Physics body, graphics body |
| 32 | 12 | Object properties array |

In `hkdBreakableShape`, the physics shape describes collision geometry. The material describes how the shape breaks. A compound has the same initial fields and can contain many instances of other breakable shapes.

| Offset | Bytes | Shape field |
| --- | --- | --- |
| 8, 12 | 4 each | Physics shape, breakable material |
| 16–19 | 1 each | Type and flags, connectivity, flexible joint, quality |
| 20 | 4 | Parent pointer |
| 24 | 4 | Packed principal axis space |
| 28 | 4 | Geometry pointer |
| 32 | 16 | Centre of mass and mass, four floats |
| 48 | 16 | Eight packed 16-bit inertia and related values |
| 64 | 12 | Children array |
| 76 | 4 | Graphics shape pointer |
| 80 | 12 | Object properties array |
| 92 | 4 | User data |

An `hkpSimpleBreakableMaterial` holds a strength float at 8, a signed type and flags word at 12 and a properties pointer at 16. Verify the material class first. The body’s two-byte constraint strength is a separate value.

## Resolve children and support connections

Each child spans 48 bytes. Rotation at 0 and translation at 16 place the child in its parent’s space. Each uses four floats. The pointer at 32 selects the child shape. Damage and flags occupy bytes 36 and 37. A 16-bit temporary controller value follows at 38, a float distance to the destruction point at 40, a force-fixed byte at 44 and a 16-bit parent identifier at 46.

Object properties pair a 32-bit key with a pointer at 4. In a flag set the array at 8 contains 16-byte entries with key, padding, low value and high value. Keep the two kinds of keys separate.

| Key | Where to read it | Meaning |
| --- | --- | --- |
| `0xF0010007` | Body flag set | Body type |
| `0xF0010009` | Body object properties | Decoration data |

Battlefield 3 uses `0xF0010006` and `0xF0010008` respectively. Its body property `0xF0001015`, the shape key to child map, is absent here. Follow the child’s physics shape to find its collision geometry.

A connection list has an array at 8. Each 64-byte entry stores pivot vectors at 0 and 16, a separating normal at 32, a float contact area at 48 and pointers to the two shapes at 52 and 56. Match endpoints by object reference. Adjacent children in an array need not touch.

## Trace a material in a synthetic image

All addresses here are relative to the Havok data section. Suppose the compound at `0x100` has two children. Its descriptor at `0x140` has a local fixup to `0x200`. The two records occupy `[0x200, 0x260)`.

The second record begins at `0x230`. Its slot at `0x250` has a global fixup to the child at `0x300`. Follow the material slot at `0x30C` to a simple breakable material at `0x400`. Bytes `00 00 48 41` at `0x408` decode to strength 12.5. If another child references the same material, it shares that strength.

## Interpret debris fracture

An `hkdDebrisFracture` describes how to generate pieces. Its first floats at 8, 12 and 16 give the root-to-leaf ratio, minimum size and maximum connection distance. Bytes 20–22 select type, physics refitting and hierarchy flattening.

Child fracture and template debris pointers occupy 24 and 28. A 32-bit piece limit follows at 32, then the insertion type byte at 36. The control shapes pointer at 40 precedes four transform columns at 48, 64, 80 and 96. Position source and generation type occupy 112 and 113. Gap and density are floats at 116 and 120. The piece limit describes fracture output, independent of the current number of compound children.

[engine index](README.md)
