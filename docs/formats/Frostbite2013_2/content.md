# Frostbite 2013.2 content archives

Battlefield 4 stores [level](levels.md) assets in archives that the base game, updates and expansion packages supply. The engine combines these packages into a single content layout. This lets a patch replace one bundle while the game continues to use the other bundles from the base installation.

The layout lists **superbundles** by path. Each superbundle consists of a table of contents (`.toc`) and a data file (`.sb`). The table locates [bundles](bundles.md) and streaming chunks. For data stored outside the superbundle, a catalog (`cas.cat`) maps a content hash to a range in a numbered archive (`.cas`).

A patch can replace the table of contents while retaining an asset's bytes in the base game. Keep both revisions available. The patch can also supply instructions for reconstructing a bundle or changing individual members.

## Locate a superbundle

Read the text `package.mft` files in the update directories. The fields `Name`, `Version`, `MountOrder` and `RequireVersion` describe a package and its dependency on the authoritative revision. Check the version requirement before looking for the package's content. The authoritative package supplies `Data/layout.toc` when present. Otherwise use the base layout.

The layout is a named field tree. Its `head` and `base` fields identify revisions. Each member of `superBundles` has a `name` and can carry `same` or `delta` flags. The name is a path relative to a content directory.

1. Look for the named table of contents (`.toc`) under the base `Data` directory, then in the other packages in mount order. The companion data file ends in `.sb`.
2. Check for the same path under the authoritative package. Retain the original table to resolve inherited entries.
3. Find the requested `id` in the `bundles` list. A missing patch entry or a `base` flag leaves the underlying bundle in use. A replacement has its own `offset` and `size` in the patch `.sb`. A `delta` combines the two sources. Use the table's `cas` field to distinguish the [bundle layouts](bundles.md).

For a chunk, use its globally unique identifier (GUID) in the `chunks` list. A direct entry supplies an offset from the beginning of the corresponding `.sb` and a stored byte length. An entry with `sha1` instead requires a catalog lookup. A streaming tree can reference chunks outside the level's own superbundle.

## Resolve a catalog hash

Content-addressable storage (CAS) maps a SHA-1 hash to a range in a numbered data file. Check the authoritative update's catalog first, then the base catalog. Open the numbered file beside the catalog that supplied the entry. Two directories can both contain a `cas_01.cas` with unrelated bytes.

In the decoded `cas.cat` stream, look for the 16-byte marker `NyanNyanNyanNyan`. A file envelope can precede this marker. The fixed records run from the end of the marker to the end of the catalog. Each record occupies 32 bytes. Numbers use little-endian byte order.

| Byte in record | Width in bytes | Field |
| --- | --- | --- |
| 0 | 20 | SHA-1 lookup key |
| 20 | 4 | Unsigned byte offset from the beginning of the data file |
| 24 | 4 | Unsigned stored length, including any block headers |
| 28 | 4 | Unsigned file number for `cas_NN.cas` |

### Synthetic catalog lookup

Suppose the matching hash lies in record 3, numbering from zero. Measure from the start of the decoded marker. The record begins at `16 + 3 × 32 = 112`. Its three integers start at bytes 132, 136 and 140. Suppose the last 12 bytes are as follows.

```text
00 12 00 00  60 00 00 00  01 00 00 00
```

Open `cas_01.cas` and take 96 bytes from `0x1200` up to but excluding `0x1260`. That offset belongs to the data file. Seeking to the same offset in the catalog would read unrelated records.

## Decode the stored blocks

A framed payload contains successive big-endian block headers and data. Read the decoded length in the first 32-bit word. Split the second word into a method in bits 24–31, a guard nibble in bits 20–23 and a stored byte count in bits 0–19. The usual guard is 7. Examples of methods are 0 for stored bytes, 2 for zlib and 9 for LZ4.

In the synthetic range above, a second word of `0x02700058` indicates zlib and 88 stored bytes. The data begins at `0x1208` after the header and ends at `0x1260`. Use the decoded count for the output position. A Battlefield 3 segment uses a different second word. Treating the method and guard as part of the length here would run past the catalog range.

## Reconstruct an embedded delta

Version 1 separates edits to the manifest from edits to the member payloads. Its header contains four big-endian unsigned words. Offsets below start at the patch bundle entry.

| Byte | Width | Meaning |
| --- | --- | --- |
| 0 | 4 | Version, 1 for this layout |
| 4 | 4 | Flags, with individual meanings unspecified here |
| 8 | 4 | Manifest patch size `M`, including the output length word |
| 12 | 4 | Entry patch size `E` |

The manifest patch occupies `[16, 16 + M)`. The entry patch immediately follows and occupies `E` bytes. Read the base manifest length first, then work on its body. The first patch word gives the new body length. Subsequent 32-bit words encode an operation in their top two bits and a byte count in the low 30 bits.

- Operation 0 copies base bytes and advances both the base and output positions.
- Operation 1 skips base bytes and advances only the base position.
- Operation 2 inserts literal bytes following the word and advances only the output position.

### Synthetic manifest edit

To replace eight bytes in a 64-byte body, declare the output length as `0x00000040`. Issue the following operations in order.

| Word | Action | Output length so far |
| --- | --- | --- |
| `0x00000020` | Copy 32 bytes | 32 |
| `0x40000008` | Skip 8 bytes | 32 |
| `0x80000008` | Insert the next 8 literal bytes | 40 |
| `0x00000018` | Copy the remaining 24 bytes | 64 |

The length word, four operation words and eight literal bytes occupy 28 bytes. The entry patch therefore starts at byte 44. Verify the emitted length before reading any payload operations.

## Apply payload edits

Entry operations put their opcode in the top four bits and a parameter in the low 28 bits. For opcodes 0, 3 and 4, the parameter counts blocks. Copy that many base blocks, take new blocks from the patch or discard base blocks, respectively. Opcodes 1 and 2 each edit one decoded base block.

| Opcode | Parameter | Following data |
| --- | --- | --- |
| 1 | Number of edits | For each edit, a 16-bit base position, a 16-bit skip count and one framed replacement block |
| 2 | Byte length of the edits, including literals | A 16-bit output length minus one, excluded from the parameter, followed by the edits. Each edit has a 16-bit base position, an 8-bit skip count, an 8-bit literal length and that many literal bytes |

Read positions and skip counts in decoded base bytes. For each edit, copy up to the specified position, skip the replaced bytes and append the replacement. For opcode 1, decode the replacement block first. For opcode 2, copy the literals directly. Append the remainder of the base block after the last edit. Unconsumed base blocks after the entry patch pass through unchanged.

A patched CAS member can also carry `casPatchType`. For type 2 with `baseSha1` and `deltaSha1`, locate both catalog streams and apply entry operations. These are payload edits. They do not begin with the embedded bundle's 16-byte patch header.

[Engine index](README.md)
