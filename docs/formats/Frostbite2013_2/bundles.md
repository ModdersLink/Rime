# Frostbite 2013.2 bundles

A **bundle** is a named group of assets that Battlefield 4 loads together. A level can use several bundles so that the game can load shared assets once and select additional content for the current game mode.

On [Siege of Shanghai](levels.md#worked-trace-from-the-siege-level), Conquest Large uses the main level bundle, shared gameplay bundles and bundles specific to Conquest. A mesh in a mode bundle can reuse a shader from the main bundle.

A [superbundle](content.md) can store several bundles. Its table of contents (`.toc`) maps each bundle name to a byte range in the companion data file (`.sb`). For a complete bundle, that range starts with the **manifest**, which lists the members. A delta entry contains instructions for reconstructing the bundle from an earlier version. The member data can reside in the same range or in separate archives.

## Bundle members

- [EBX partitions](ebx.md) describe game objects and their references to other objects and resources.
- Resources hold data in a format specific to the asset, such as a mesh or texture. Each resource entry gives its type and metadata.
- Chunks hold data the game can stream separately, such as geometry or image data.

For example, a texture asset stores a 64-bit resource identifier. The corresponding entry gives the resource name, type, metadata and content hash. The texture resource’s header identifies a chunk of image data. The engine can use that chunk identifier to request the pixels separately.

The superbundle's `cas` flag selects the manifest format. An embedded bundle has a binary manifest followed by the member data. A content-addressable storage (CAS) bundle uses [named fields](#read-the-cas-alternative) and can store data inline or refer to archive entries by hash.

## Decode the embedded manifest

Let `B` be the start of the bundle in the superbundle file, or byte zero of a reconstructed bundle. The first big-endian unsigned 32-bit word gives the manifest length `M`. It excludes the length word itself. Set `H = B + 4`. The table gives offsets relative to **H**. Every row occupies four bytes. Counts and relative offsets are signed integers in the file layout and should be nonnegative for populated sections.

| Byte | Field | How to use it |
| --- | --- | --- |
| 0 | Magic | EBX bundle marker `0x9D798ED5` |
| 4 | Total entries | Number of SHA-1 hashes |
| 8 | Partition count `P` | First group of named entries |
| 12 | Resource count `R` | Second group of named entries |
| 16 | Chunk count `C` | Entries identified by a globally unique identifier (GUID) |
| 20 | String block offset | Add to `H` before applying any name offset |
| 24 | Chunk metadata offset | Relative to `H` |
| 28 | Chunk metadata size | Length in bytes, zero for an absent block |

Check that the total equals `P + R + C`. The hash array begins at `H + 32`. Each hash occupies 20 bytes. A partition's zero-based position indexes this array directly. For resource `i`, use position `P + i`. For chunk `j`, use `P + R + j`. Only the partitions and resources have name records.

The marker combines `0xED1CEDB8` with the salt `0x7065636D` by exclusive OR. The header has the same width as the Battlefield 3 header. The named records, resource tables and chunks have different widths.

## Trace a resource identifier

Read the sections after the hashes in this order.

| Section | Count | Contents of each record |
| --- | --- | --- |
| Named records | `P + R` | 32-bit name offset, then 32-bit original byte count |
| Resource types | `R` | 32-bit type hash |
| Resource metadata | `R` | 16 bytes interpreted according to the type |
| Resource references | `R` | 64-bit resource identifier |
| Chunk records | `C` | 16-byte GUID, 32-bit logical offset and 32-bit logical size |

Find the identifier in the resource reference array. Use the same position in the type and metadata arrays. Add the partition count only for the combined named records and hashes. Follow the name offset from the string block to a zero-terminated name.

The optional chunk metadata block contains a `chunkMeta` list ordered like the chunks. Look for an owner name hash in `h32` and a texture's first mip level in `meta.firstMip`. The identifiers in the chunk records remain the lookup keys even when those fields are absent.

### Worked lookup across byte orders

Suppose the `Resource` field of a texture contains these eight bytes in
a little-endian Windows partition.

```text
05 00 00 00 01 00 00 00
```

The value is `0x0000000100000005`. In a big-endian embedded bundle's
resource identifier array, the same number occupies the bytes
`00 00 00 01 00 00 00 05`. Comparing the raw byte strings would miss
the match. Keeping only the low word would reduce the value to 5.

If the match is at zero-based resource index 2, the identifier starts
16 bytes into the identifier array. The corresponding type starts
8 bytes into the type array and the metadata starts 32 bytes into
the metadata array. Each offset has a different origin. For a
`DxTexture`, the type bytes are `5C 49 54 A6`. The chunk identifier
comes from the decoded texture header, not from this type word.

## Find the next payload

The first ordinary encoded payload begins at `H + M`. Walk partitions, resources and chunks in that order. The named record gives an original byte count but no stored length. Do not insert Battlefield 3's 16-byte alignment between these members.

1. Read the next big-endian eight-byte block header. The first word gives the decoded size. The low 20 bits of the second word give the stored data length.
2. Advance over the stored bytes. Add the decoded size to the running total for this member.
3. Stop when the decoded count matches the original size. The next byte begins the next member. If the total overshoots, check that the input is still encoded. A reconstructed patch stream can already contain decoded payloads.

For a chunk, use `(logicalOffset & 0xFFFF) + logicalSize` as the decoded count. A range starting inside a 64 KiB block includes the leading part of that block. For example, a synthetic offset of `0x10040` and logical size of 256 require 320 decoded bytes. Advancing by 256 alone would leave the next lookup inside the current chunk.

## Worked example with synthetic block sizes

Take one partition named `x`, one resource named `mesh` and no chunks. Let the bundle start at zero. The name block contains `x\0mesh\0`.

| Section | Start | End, exclusive |
| --- | --- | --- |
| Length and header | 0 | 36 |
| Two hashes | 36 | 76 |
| Named records | 76 | 92 |
| Resource type | 92 | 96 |
| Resource metadata | 96 | 112 |
| Resource identifier | 112 | 120 |
| Name block | 120 | 127 |

The resource identifier at byte 112 maps to resource position 0. Its combined named record is at 84. The string block offset is 116 relative to `H = 4`. A name offset of 2 selects byte 122. The length word holds 123, so the first payload starts at 127.

Suppose the first member contains one uncompressed block of 81 bytes. Its header contains `0x00000051` and `0x00700051`. Skip the eight-byte header and the 81 bytes. The resource starts at 216. If its block expands to 128 bytes and the second header word is `0x02700041`, the packed data occupies 65 bytes. The next position is 289. The original size of 128 serves as a decoded count only.

## Read the CAS alternative

The [field tree](../shared/records.md) stores `path` and the lists `ebx`, `dbx`, `res`, `chunks` and `chunkMeta` as sibling fields. For a patched bundle, use the patch's complete member list. Merging both lists would restore entries the patch removed.

In `res`, match `resRid` and read `name`, `resType`, `resMeta`, `size` and any `originalSize`. Look for inline `idata` or resolve the `sha1` through the catalog. For a delta entry, check `casPatchType`, `baseSha1` and `deltaSha1` before treating the stored data as a complete payload. The [archive reference](content.md) explains the distinction between manifest edits and payload edits.

[Engine index](README.md)
