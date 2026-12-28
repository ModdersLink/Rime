# Ragdoll assets in Frostbite 2013.2

A ragdoll lets Battlefield 4 simulate a character’s motion with rigid bodies and joint constraints. The ragdoll component links the character’s animated skeleton to the physical skeleton. Its animation binding controls the transition between animation and simulation.

The component references two sets of physics data. The ragdoll asset identifies the Havok resource that holds the simulated bodies and joints. The skeleton collision data defines capsules attached to individual bones for hit detection.

## Locate the component fields

Read the [EBX partition](ebx.md) byte order from its magic. The examples below use little-endian values. Measure field offsets from the instance data using the partition’s type descriptors. Exclude an exported instance’s preceding identifier.

`RagdollComponentData` spans 304 bytes with 16-byte alignment. The fields below follow the inherited component data. Reference indices, array indices and string offsets on disk each occupy four bytes, even where the next field begins eight bytes later.

| Offset | Bytes | Field |
| --- | --- | --- |
| `0x70` | 4 | Skeleton asset reference |
| `0x78` | 4 | Ragdoll asset reference |
| `0x80` | 4 | Skeleton collision data reference |
| `0x88` | 120 | Inline `RagdollBinding` |
| `0x100`, `0x108` | 4 each | Left and right leg bone name offsets |
| `0x110`, `0x118` | 4 each | Bone materials and buoyant parts array indices |
| `0x120` | 1 | `AllowClientTriggerOnBlend` |

For each instance reference, zero means null. If bit 31 is set, the remaining bits index the import table. Each import identifies an external partition and an exported instance. Otherwise subtract one to get the local instance index. For a string, add its offset to `MetaSize` and read to the zero terminator. The sentinel `0xFFFFFFFF` has no string table entry. Treat the value as an empty string.

## Select the Havok image

`RagdollAsset` spans 48 bytes with eight-byte alignment. Its material pair at `0x18` is a packed unsigned 32-bit word. At `0x20`, read an unsigned 64-bit resource identifier. This value selects a resource in the bundle. Applying the partition import rules to its low word would give the wrong target. The `UseServerRagdoll` byte follows at `0x28`.

Resource type `0x319D8CD0` contains a pair of Havok packfiles. On Windows the separate 16-byte metadata contains little-endian unsigned words.

| Metadata offset | Meaning |
| --- | --- |
| 0 | Size of the 32-bit image in bytes |
| 4 | Size of the 64-bit image in bytes |
| 8, 12 | Padding |

The first image starts at byte zero of the uncompressed resource. The second starts at the first size. Their sum gives the end of the payload. This layout lacks the shared part header and external fixup region of [ordinary collision resources](physics.md). The image lengths establish the boundaries only. The internal joint offsets and class signatures from Battlefield 3 have not been verified for Battlefield 4.

## Read the animation binding

The binding contains six inline `AntRef` records. Each record starts with a 16-byte globally unique identifier for the [animation](animation.md) asset, then a signed 32-bit project identifier. The following offsets are relative to the binding.

| Offset | Reference |
| --- | --- |
| `0x00` | `RagdollOnBack` |
| `0x14` | `RagdollBlend` |
| `0x28` | `RagdollBlendEarly` |
| `0x3C` | `RagdollForceBlendDisabled` |
| `0x50` | `RagdollActiveTime` |
| `0x64` | `RagdollFullyBlendedIn` |

## Find a bone collision capsule

`SkeletonCollisionData` spans 32 bytes. Its skeleton reference is at `0x10`. Its array index at `0x18` selects a descriptor that gives the element count, type and offset. Add that offset to `MetaSize + StringTableSize + ArrayOffset` to locate the first element.

Each `BoneCollisionData` record spans 144 bytes and aligns to 16. The bone name links the capsule to the animated skeleton. A capsule index alone does not identify a simulated rigid body.

| Offset | Contents |
| --- | --- |
| `0x00`, `0x10` | Debug colour and capsule offset in 16-byte slots |
| `0x20`, `0x40` | Maximum and minimum pitch modifiers, 32 bytes each |
| `0x60` | Four-byte bone name offset |
| `0x68`, `0x6C` | Hit reaction enumeration and packed material, four bytes each |
| `0x70` | Signed 32-bit bone axis |
| `0x74`, `0x78` | Length and radius as floats |
| `0x80` | Four-byte aim assist reference |
| `0x88`–`0x8B` | One byte each for high and low detail validity, deactivation behind walls and use of physics rotation |

## Recognize a partition constraint

The separate partition type `PhysicsRagdollContraintData` uses that spelling. It spans 144 bytes with 16-byte alignment. Read successive floats for twist limits at `0x70` and `0x74`, plane limits at `0x78` and `0x7C`, cone limit at `0x80`, friction at `0x84` and stiffness at `0x88`. Check the `HasLimits` byte at `0x8C` before interpreting the limits. These offsets belong to the partition type only.

## Trace a synthetic partition

Suppose the component starts at `0x500`. Its ragdoll reference at `0x578` contains `02 00 00 80`. This selects import 2. If the imported asset starts at `0x700` in its own partition, its resource identifier starts at `0x720` there.

Back in the component, `RagdollActiveTime` starts at `0x500 + 0x88 + 0x50 = 0x5D8`. Its project identifier starts at `0x5E8`. The binding ends at `0x600`, where the left leg name offset begins.

Suppose the local skeleton collision array has two elements. With `MetaSize = 0x400`, `StringTableSize = 0x80`, `ArrayOffset = 0x400` and descriptor offset `0x60`, its first element starts at `0x8E0`. Adding the 144-byte stride gives `0x970`. The second radius starts at `0x9E8`. Bytes `00 00 00 3E` give 0.125.

[engine index](README.md)
