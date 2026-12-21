# ANT animation banks in Frostbite 2013.2

An ANT animation bank (`AssetBank`) supplies motion and playback rules to actors in Battlefield 4. A clip controller pairs an animation with a target. The animation supplies samples, the target selects the channels to drive, and the controller determines when to apply the samples.

An animation set contains objects and their type descriptions. A static level bank adds a directory of assets and imports so other banks can refer to those objects. The first big-endian 32-bit word identifies the package type. Values 0 and 1 designate a chunk and a bundle respectively. The layouts below cover animation sets (2) and static banks (3).

## Animation sets

The GenericData stream begins immediately after the package type in an animation set. A reflection block describes the types and their field layouts. Each subsequent data block contains one top-level object with its own relocation table. Names, arrays and nested values belong to the block. Local identifiers connect objects. The order of the blocks matters because external references can select objects by position.

A clip controller references both an animation and a target. Its fields include tick count, frames per second, rate scale, playback modes, distance, tick offset and trim offset. A loop record identifies the clip as its subject. The root controller feature connects playback to the actor and can supply initialization parameters.

### Follow the stream and object offsets

For an animation set, the stream begins four bytes into the resource. For a static bank, add the metadata size to four first. The GenericData stream is self-describing.

| Stream offset | Bytes | Meaning |
| --- | --- | --- |
| 0 | 8 | `GD.STRM` and a byte-order letter |
| 8 | 4 | Stream byte length, including this header |
| 12 | 4 | Scratch allocation for the largest data block body and its relocations |
| 16 | Variable | Reflection block and ordered object data blocks |

A final `b` in a tag selects big-endian fields and `l` selects little-endian fields. Read the tag on each block. The Windows platform alone does not determine the byte order of these banks.

Each `GD.REFL` or `GD.DATA` block starts with an eight-byte tag followed by two 32-bit words. The first is the block size. The second locates the relocation table relative to the tag. Advance by the size of the whole block, including its table.

A relocation table contains a 32-bit count followed by that many 32-bit offsets. These offsets start at the **body**, 16 bytes past the tag. Each locates a pointer field whose 64-bit value is also relative to that body. A null reference has no relocation. In the Siege gameplay bank, the first data payload ends at block offset `0x7EC` and its table starts at `0x7F0`. The reflection table begins at `0x1484`. Data and reflection can have different padding.

### Connect a controller to its data

The reflection block associates layout hashes with field descriptions. A layout’s 32-byte header gives the lowest and highest signed slot numbers, inline size, alignment, string table location and length, flags and hash. A 32-byte entry follows for each slot, including unused positions. Field number and byte position are independent.

Each top-level object starts at its data block’s body. Read its layout hash at object offset 16 and the 16-bit inline data offset at 28. Add the latter to the object start before applying a field offset. Dynamic arrays use 32-bit capacity and count followed by a 64-bit body offset. Empty arrays can have an all-zero descriptor.

A clip’s target tells the animation system which channels it drives. Its animation reference selects the sample data. The controller’s tick and trim offsets affect playback timing. They are separate from file offsets. A loop record references its subject by identifier, so resolving the subject requires the bank’s object keys rather than a pointer relocation.

## Static level banks

Static banks insert metadata before the stream. Big-endian words describe the metadata size, asset and import counts, allocator size and import buckets. At offset `0x38` from the metadata start, the identifier map begins. Its 20-byte entries pair a globally unique identifier with a little-endian key. Entries sort by identifier bytes and cover assets looked up from outside the bank.

Within a bank, the first word of a reference carries a key. Static keys use `0x80000 | index`. A bundle clip can instead resolve through a 12-byte import slot containing a bundle key, pointer field and type. Unused slots contain `FF` bytes.

### Locate the import buckets

Measure the following offsets from the first metadata byte, immediately after the package type. Each entry in the table is a big-endian 32-bit word.

| Offset | Meaning |
| --- | --- |
| `0x00` | Total metadata byte size |
| `0x08`, `0x0C` | Static asset count and pending static imports |
| `0x10` | Linear allocation size |
| `0x24`, `0x28` | Key range per bucket and slots per bucket |
| `0x2C`, `0x30` | Flat import count and total slot count including unused slots |
| `0x34` | Byte length of the identifier map |

The import slots follow the map. Divide a bundle key by the key range per bucket, discarding the remainder, to find its bucket. Search that bucket in key order. The first word of each slot is a big-endian key. In contrast, the key appended to an identifier in the map is little-endian.

#### Synthetic lookup

Assume two identifier entries, four import slots, two slots per bucket and a key range of 100 per bucket.

1. The map starts at metadata byte 56. Two 20-byte entries put the first import slot at metadata byte 96.
2. Four 12-byte slots bring the metadata size to 144. The stream begins at resource byte 148.
3. Bundle key 105 selects bucket 1. Its first slot begins at resource byte `4 + 96 + 2 × 12 = 124`. Read the key there before checking the next slot.
4. Static key `0x80007` instead selects static index 7. It needs no import bucket.

The package word matters across versions. Type 3 in Frostbite 2.0 denotes an animation set and does not imply this static header.

## Animation state chunks

A bundle can have a separate `AntStateAsset` partition named
`<bundle>_win32_antstate`. For example, the Conquest Large bundle on
Siege of Shanghai has `levels/mp/mp_siege/conquestlarge0_win32_antstate`.

In the 48-byte [EBX object](ebx.md), `StreamingGuid` at byte 24
identifies the chunk. The signed 32-bit `ChunkSize` at byte 40 gives
its length. These fields locate the stream. Its internal layout remains
unverified.

## Separate animation tracks

An animation track resource (`AnimTrackData`) stores a sequence of 24-byte keys. There is no count prefix. Divide the decoded resource size by 24 to obtain the key count. Each key stores six 32-bit floats in order, `Time`, `Value`, `InTanX`, `InTanY`, `OutTanX` and `OutTanY`. The last four values give the incoming and outgoing tangent vectors.

[engine index](README.md)
