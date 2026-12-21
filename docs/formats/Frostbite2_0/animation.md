# ANT animation banks in Frostbite 2.0

An ANT animation bank (`AssetBank`) stores the objects Battlefield 3 uses to animate an actor. A clip controller selects motion samples and a target. A channel map assigns the samples to pose values, such as a joint’s rotation. The skeleton defines how the joints fit together.

An animation set packages these objects with descriptions of their fields. A static bank also carries information for resolving references across banks. A separate [animation track](#separate-animation-tracks) stores a curve as individual keys.

## Bank layout

The first four bytes give the package type in big-endian order. An animation set begins with `00 00 00 03`. Its GenericData stream follows immediately. Other packages can insert metadata and import slots before the stream.

The Windows animation set described here uses little-endian blocks. Its `GD.STRMl` header gives the stream size and the scratch space needed for the largest data block. Two kinds of block follow.

- One `GD.REFLl` block describing types, field numbers, offsets and storage.
- One `GD.DATAl` block per top-level object. The animation set identifies roots by their zero-based positions in this sequence.

Each nested block records its size and the offset of its relocation table. The table identifies fields that point to data within that block, such as a name or sample array. References between objects use identifiers.

### Locate the nested blocks

Measure these offsets from the first byte of the uncompressed animation set. In a static bank, package metadata and imports shift the stream start. Find the stream before using its internal offsets.

| Offset | Bytes | Meaning |
| --- | --- | --- |
| 0 | 4 | Big-endian package type |
| 4 | 8 | Stream tag including its byte-order letter |
| 12 | 4 | Stream size including its header, excluding the package word |
| 16 | 4 | Scratch space required for the largest data block body including its relocation table |
| 20 | Variable | Reflection, then one data block per object |

At the beginning of each nested block, read an eight-byte tag, a 32-bit block size and a 32-bit relocation table offset. The final letter of the tag is `l` for little-endian or `b` for big-endian. Both the size and table offset use the tag’s first byte as their origin. Advance by the declared size until the stream ends. There is no separate object count or end marker.

### Locate the stream in other packages

Package types 0 (static bank), 1 (streamed chunk) and 2 (bundle) put metadata between the package word and the stream. Read the following big-endian 32-bit words from the start of the resource.

| Offset | Meaning |
| --- | --- |
| 4 | Metadata length, excluding the package word |
| 8 | Repeated package type |
| 12, 16 | Asset and import counts for the resolver |
| 20 | Runtime asset allocation in bytes |
| 24 | Length of the extension starting at byte 28 |

Use `4 + metadataLength` to locate the stream. The asset count sizes runtime storage and can differ from the number of data blocks.

In the Battlefield 3 static bank `s_basicassets`, the 28-byte extension contains seven words. The first three give the nonstatic asset count, maximum nonstatic asset count and maximum nonstatic import count. The next four give the key range per bucket, slots per bucket, flat import count and total slot count.

The import table begins at byte 56. Each 12-byte slot contains a big-endian key, a pointer placeholder and an interface type. Include unused slots. In this bank the stream starts at `56 + 8960 × 12 = 107576`. There is no intervening identifier map of the kind used by [Frostbite 2013.2 static banks](../Frostbite2013_2/animation.md#static-level-banks).

### Decode a type

The reflection body begins 16 bytes after the block tag. A 64-bit layout count precedes that many 64-bit offsets from the reflection body. In the sampled flag bank, layouts start on eight-byte boundaries.

The 32-byte layout header contains the signed minimum and maximum slot numbers, inline size, alignment, string table offset and length, flags and a 32-bit type hash at byte 28. Each slot occupies 32 bytes, including gaps. The slot number determines the entry position, while the entry’s byte offset determines where the value lives.

For example, type 10 is a four-byte float. Types 12 and 14 represent a three-component vector and a quaternion respectively. Both occupy 16 bytes. Type 16 is a 16-byte identifier, type 17 a string descriptor and type 18 an eight-byte reference to an owned object.

### Find an object’s fields

The first object starts at the beginning of the data block body. Its 32-byte header gives the layout hash in the low word at byte 16 and the unsigned 16-bit data offset at byte 28. Add this offset to the object start, then add the field’s offset from the matching layout. An inline structure has no extra object header.

A dynamic array descriptor stores 32-bit capacity and count followed by a 64-bit body-relative offset. An empty array has a zero descriptor. For strings, the byte count includes the terminating zero. An empty string therefore differs from a null string.

The relocation table starts with a 32-bit count followed by 32-bit body offsets of **pointer fields**. At each listed location, the 64-bit value identifies a target in the same body. Null pointers have no relocation. An identifier linking to another object also has no relocation. These links let a controller graph contain cycles without nesting objects indefinitely.

## Clips and playback

A raw clip stores 16-bit key times and a sample array. Counts for quaternion, vector and scalar tracks determine the frame layout. Compressed clips can instead use a discrete cosine transform, variable bit rates or curves.

The controller stores duration in ticks, frame rate, rate scale, distance and a delta trajectory flag. A separate loop controller names its subject and specifies start and loop times. A single set of samples can therefore play under different timing rules.

The raw clip’s key and sample descriptors begin at inline offsets 0 and 16. Four unsigned words at 72, 76, 80 and 84 give scalar, vector, quaternion and key counts. The cycle byte is at 88. The controller’s loop times are separate from that byte.

## Synthetic raw clip

Suppose a clip has two quaternion tracks, one vector track and one scalar track. The key times are 0, 1 and 2. A frame stores the rotations as x, y, z, w, followed by the vector as x, y, z, 0 and the scalar in its own lane. Round the total float count up to a multiple of four.

```text
Frame stride = (4 × 2 + 4 × 1 + 1 + 3) & ~3 = 16 floats
Frame bytes  = 16 × 4 = 64
Sample bytes = 3 × 64 = 192
```

The second frame starts 64 bytes into the sample array. The key table is separate. At a time halfway between two keys, vector and scalar values interpolate linearly. Interpolated quaternions are normalized.

## Separate animation tracks

An animation track resource (`AnimTrackData`) stores a sequence of 24-byte keys. There is no count prefix. Divide the decoded resource size by 24 to obtain the key count. Each key stores six 32-bit floats in order, `Time`, `Value`, `InTanX`, `InTanY`, `OutTanX` and `OutTanY`. The last four values give the incoming and outgoing tangent vectors.

[engine index](README.md)
