# Ragdoll packfiles in Frostbite 2.0

A ragdoll gives Battlefield 3 a physical skeleton for simulating a character’s motion. Rigid bodies represent parts of the character. Joint constraints limit how each child body can rotate relative to its parent. Body names associate the simulated parts with bones in the animated skeleton. Hit detection uses separate bone collision capsules.

A ragdoll resource contains two standalone Havok packfiles. Each stores the bodies, their shapes and their constraints for one pointer width. A constraint instance identifies the two bodies it joins. Its data object stores the joint frames and angular limits.

## Select the standalone packfile

Resource type `0x319D8CD0` has 16 bytes of metadata. The first two little-endian unsigned 32-bit words give the lengths of the four-byte and eight-byte pointer images. The remaining two words are padding. Each length includes the entire packfile, including its fixups.

In the installed soldier example the metadata is `10 49 00 00 00 5A 00 00 00 00 00 00 00 00 00 00`. The first image occupies 18,704 bytes. The next starts at resource offset 18,704 and occupies 23,040 bytes. The uncompressed payload ends at 41,744. Measure file offsets from the start of the selected image.

### Read the header

The Windows files use little-endian words. Header offsets are decimal bytes. Each numeric entry occupies four bytes unless specified.

| Offset | Meaning |
| --- | --- |
| 0, 4 | Magic words `0x57E0E057`, `0x10C0C010` |
| 8, 12 | User tag 0 and version 8 |
| 16 | Four bytes giving pointer width, 1, 0, 1 |
| 20 | Three sections |
| 24, 28 | Root in section 2 at relative offset 0 |
| 32, 36 | Class in section 0 and offset of first letter of root class name |
| 40 | `hk_2010.2.0-r1` followed by `00 FF` |
| 56, 60 | 0 and `0xFFFFFFFF` |

Three 48-byte section headers follow at 64. Each starts with a 19-byte zero-padded name and byte `FF`. The first of seven words gives the absolute section start. The next six give section-relative offsets for local, global and virtual fixups, exports, imports and the section end.

Section 0, `__classnames__`, starts at 208. Each entry contains a signature word, byte `09`, a class name and a zero terminator. In the sample, offset 75 selects `hkRootLevelContainer` at file byte 283. The padded table spans 320 bytes. Empty section 1, `__types__`, and section 2, `__data__`, both start at 528.

### Resolve pointer slots

Objects and table starts align to 16 bytes. Pointer slots can be zero on disk even when they refer to objects. Read complete records of signed 32-bit words for either pointer width. Ignore padding with first word −1.

| Table | Words | Meaning |
| --- | --- | --- |
| Local | source, target | Array storage or string within section 2 |
| Global | source, 2, target | Object reference into section 2 |
| Virtual | object, 0, name | Object’s class name in section 0 |

The soldier images each have 51 local, 92 global and 65 virtual entries. In the four-byte image these tables start at section offsets 15,872, 16,288 and 17,392. Exports and imports are empty at 18,176. Adding the section base 528 gives the file length 18,704.

## Find a body and its joint

All offset pairs below are object-relative bytes for four-byte / eight-byte pointers. Arrays begin with a pointer slot, signed 32-bit count and unsigned capacity word with bit 31 set. For pointer arrays follow a local fixup to the contiguous slots, then a global fixup for each object.

| Object | Offsets | Contents |
| --- | --- | --- |
| `hkRootLevelContainer` | 0 | Named variants array. Each entry points to name, class name and object |
| `hkpPhysicsData` | 12 / 24 | Systems array |
| `hkpPhysicsSystem` | 8 / 16, 20 / 32 | Body array, constraint array |
| `hkpRigidBody` | 16 / 32, 120 / 176 | Shape pointer, name string pointer |
| `hkpConstraintInstance` | 12 / 24, 20 / 40, 24 / 48 | Constraint data, child A, parent B |

In the four-byte sample a local fixup takes the root slot at 0 to 16. The variant’s object slot at 24 points to physics data at 64. Its systems slot at 76 leads to 96, which points to the system at 112. The body and constraint pointer arrays begin at 192 and 256.

Body names connect the physical skeleton to animation. The soldier uses `r_` followed by the render bone name. The runtime skips the first two characters for bone lookup and uses full names such as `r_Hips` when mapping body parts. It can hold up to 15 bodies. Trace the constraint endpoints to reconstruct the hierarchy, since the stored body order can differ from the runtime order.

The soldier has 11 capsules and four translated spheres. A capsule stores float radius at 16 / 32 and endpoint vectors at 32 / 48 and 48 / 64. Each vector’s fourth float repeats the radius. The head and three spine bodies use spheres with a separate translation.

## Read the first joint in the installed soldier

The first instance at section offset 10,016 joins `r_LeftUpLeg` at 992 to `r_Hips` at 352. Its data slot is at file byte `528 + 10016 + 12 = 10556`. The global fixup points to section offset 10,096, or file byte 10,624.

In `hkpRagdollConstraintData`, frames A and B begin at 32 / 48 and 96 / 112. Each contains three basis columns and a translation column of four floats each. The two local frames should coincide in model space at rest.

| Limit in radians | Float offsets from data object, four-byte / eight-byte image |
| --- | --- |
| Twist minimum and maximum | 276 / 308 and 280 / 312 |
| Cone minimum and maximum | 296 / 328 and 300 / 332 |
| Plane minimum and maximum | 316 / 348 and 320 / 352 |

For this joint, file bytes 10,900 and 10,904 start the twist values, approximately −0.6109 and 0.3491. The cone maximum at 10,924 is about 0.6981. The minimum cone value −100.0 is a sentinel. Plane limits are about ±0.2618. The two arm roll joints use limited hinges with a different data layout. Check the virtual fixup before applying these offsets.

[physics](physics.md) · [engine index](README.md)
