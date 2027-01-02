# Frostbite 2.0 bundles

A **bundle** is a named group of assets that Battlefield 3 loads together. A level can use several bundles so that the game can load shared assets once and select additional content for the current game mode.

On [Operation Metro](levels.md#worked-trace-from-the-shipped-subway-level), the main bundle supplies the terrain and level geometry. Selecting Rush adds a bundle with the objects specific to that mode. Rush can use meshes from the main bundle without storing another copy of their geometry.

A [superbundle](content.md) can store several bundles. Its table of contents (`.toc`) maps each bundle name to a byte range in the companion data file (`.sb`). For a complete bundle, that range starts with the **manifest**, which lists the members. A delta entry contains instructions for reconstructing the bundle from an earlier version. The member data can reside in the same range or in separate archives.

## Bundle members

- [EBX partitions](ebx.md) describe game objects and their references to other objects and resources.
- Resources hold data in a format specific to the asset, such as a mesh or texture. Each resource entry gives its type and metadata.
- Chunks hold data the game can stream separately, such as geometry or image data.

For example, a texture asset names a resource. That resource contains a texture header, and the header identifies a chunk of image data. Looking up the resource by name yields the header. Loading the pixels requires the chunk.

The superbundle's `cas` flag selects the manifest format. An embedded bundle has a binary manifest followed by the member data. A content-addressable storage (CAS) bundle uses [named fields](#read-a-cas-bundle) and can store data inline or refer to archive entries by hash.

## Decode the embedded manifest

Let `B` be the start of the bundle in the superbundle file, or byte zero of a reconstructed bundle. The first big-endian unsigned 32-bit word gives the manifest length `M`. It excludes the length word itself. Set `H = B + 4`. The table gives offsets relative to **H**. Every row occupies four bytes. Counts and relative offsets are signed integers in the file layout and should be nonnegative for populated sections.

| Byte | Field | How to use it |
| --- | --- | --- |
| 0 | Magic | Retail EBX bundle marker `0x970D1C13` |
| 4 | Total entries | Number of SHA-1 hashes |
| 8 | Partition count `P` | First group of named entries |
| 12 | Resource count `R` | Second group of named entries |
| 16 | Chunk count `C` | Entries identified by a globally unique identifier (GUID) |
| 20 | String block offset | Add to `H` before applying any name offset |
| 24 | Chunk metadata offset | Relative to `H` |
| 28 | Chunk metadata size | Length in bytes, zero for an absent block |

Check that the total equals `P + R + C`. The hash array begins at `H + 32`. Each hash occupies 20 bytes. A partition's zero-based position indexes this array directly. For resource `i`, use position `P + i`. For chunk `j`, use `P + R + j`. Only the partitions and resources have name records.

The retail marker combines `0xED1CEDB8` with the Frostbite 2.0 salt `0x7A11F1AB` by exclusive OR. Some pre-release files carry `0x0D1CEDB8` instead. Their metadata counts can differ from retail. The checks below describe the retail form.

## Connect records to payloads

Read the following sections in order after the hashes.

| Section | Records | Record layout in bytes |
| --- | --- | --- |
| Names and sizes | `P + R` | Name offset at 0, stored size at 4, original size at 8. Each occupies 4 bytes. |
| Resource types | `R` | 4-byte type hash |
| Resource metadata | `R` | 16 bytes interpreted by the resource type |
| Chunk records | `C` | 16-byte GUID at 0, 4-byte range start at 16, range end at 20, logical offset at 24 |

For each name, seek from the string block start and read to the first zero byte. The name offset counts bytes within that block. For a resource, index the type and metadata arrays with its position among resources alone. This layout identifies resources by name and has no separate array of numeric resource identifiers.

The optional chunk metadata block contains a `chunkMeta` list in chunk order. A record can supply `h32`, the owner name hash, and `meta.firstMip` for texture streaming. These fields describe how to use the chunk. The GUID identifies it. A range covers `rangeEnd - rangeStart` stored bytes. Keep the logical offset separate from both range endpoints.

### Worked lookup in an embedded manifest

Suppose an embedded bundle contains three partitions followed by several
resources. The mesh name matches the **first resource**. Its zero-based
index in the combined name and digest lists is 3. Its resource-only index
is 0. Read the digest at byte 60 of the digest array and the type and
metadata at the start of their respective arrays. Selecting metadata
entry 3 instead would skip 48 bytes and describe a different resource if that entry exists.

For a mesh set, the big-endian type bytes are `49 B1 56 D4`. Read the
metadata before interpreting the resource payload. Its sizes distinguish
the pointer-bearing layout, optional geometry and relocation list.
The layout itself uses little-endian fields on Windows. The byte order
of the outer manifest does not carry into the mesh.

## Advance between members

Begin after `H + M` at a 16-byte boundary. Payloads follow partition, resource and chunk order. Advance by the stored length, then align to the next 16-byte boundary before reading another member. Include padding in the file position but exclude it from the stored length.

For a partition whose stored and original lengths match, read the bytes directly. Framed zlib data carries its own per-segment lengths. The [archive reference](content.md) explains how to distinguish a stored segment inside a framed stream. The named entry's size comparison and the individual segment's size comparison answer different questions.

## Worked example with synthetic lengths

Assume a bundle starts at byte zero, has one partition called `x`, one resource called `mesh` and no chunks. The name block contains `x\0mesh\0`. These values illustrate record boundaries only.

| Region | Start | End, exclusive |
| --- | --- | --- |
| Length and header | 0 | 36 |
| Two hashes | 36 | 76 |
| Partition and resource records | 76 | 100 |
| Resource type | 100 | 104 |
| Resource metadata | 104 | 120 |
| Name block | 120 | 127 |
| Alignment padding | 127 | 128 |

Here `H = 4`, the string offset is 116 and `M = 124`. The resource record begins at byte 88. Its name offset of 2 selects byte 122. The resource uses hash position 1 and metadata position 0.

If the partition occupies 81 bytes, it ends at 209. Its resource begins at 224 after alignment. A 65-byte resource ends at 289, and the next aligned position is 304. Stepping from byte 209 directly into the next member would read padding as payload.

## Read a CAS bundle

The named field tree holds `path`, `magicSalt`, lists named `ebx`, `dbx`, `res`, `chunks` and `chunkMeta`, and layout information such as `alignMembers` and `totalSize`. List members have their own fields rather than fixed offsets in the binary header above.

For a texture, locate its `name` in `res`. Keep `resType` and `resMeta` together with the payload. If the record contains inline `idata`, the bytes are already in the bundle. Otherwise resolve `sha1` through the catalog. Use the resulting texture header's chunk GUID to find the image data in the bundle or superbundle chunk table. A catalog hash locates content only after the correct member has been selected.

### References of VU to data outside the catalog

Much content of the expansions is not in the catalog. A CAS bundle for Venice Unleashed (VU) can still refer to it. These fields are an addition of VU. The original game does not know them.

```
sources: [ { superbundle: "Xp4Chunks" },
           { superbundle: "Levels/XP5_003/XP5_003", bundle: "Levels/XP5_003/Rush" } ]
ebx:     [ { name: "weapons/gadgets/medicbag/mediccrate_n", sha1: ..., size: 368, originalSize: 368, from: 1 } ]
chunks:  [ { id: 6d8cfaa9..., sha1: ddbcc3aa..., size: 20784, rangeStart: 18791, rangeEnd: 20784, from: 0 } ]
```

| Field | Meaning |
| --- | --- |
| `sources` | A list in the bundle. `superbundle` and `bundle` are names of the game without `Win32/`. The bundle is not a CAS bundle. Without `bundle`, the source has the chunks that the `.toc` of the superbundle lists. |
| `from` | The zero-based place in `sources` of the source that has the data. An entry of `ebx`, `res` or `chunks` can have it. The entry has no `idata`. |

`sha1` and `size` describe the stored data. VU finds the data in the list of the source bundle by `sha1`, and a chunk of a `.toc` by its `id`. For a chunk they describe the whole chunk, and the range counts from its start, as for a chunk in the catalog. A bundle that has only the end of a chunk cannot be its source.

VU looks in the catalog first and uses `from` only when the hash is not there. It reads the files in the `Data` folder of the game, so a mod that replaces the superbundle does not change the result. VU checks the signature of the `.toc`, the sizes in the list of the bundle and the hash of the data.

### Resources that are put together from pieces

The shader database of a mod has shaders of the game from several databases, next to its own. No resource of the game has the same bytes. The entry then has a list of pieces in place of `idata`:

```
bases: [ { name: "levels/mp_018/shaderdb", sha1: ..., size: ..., originalSize: ..., resType: ... } ]
res:   [ { name: "weapons/m4a1/shaderdb", sha1: ..., size: 807412, originalSize: 807412, resType: ..., resMeta: ..., pieces: <binary> } ]
```

| Field | Meaning |
| --- | --- |
| `bases` | A list in the bundle of the resources of the game that have the pieces. The fields are those of an entry of `res`, and `from` can be one of them. |
| `pieces` | The list of pieces, compressed in segments like a resource. |

Without compression, `pieces` has these contents. All numbers are little-endian unsigned integers of 32 bits:

| Contents | Meaning |
| --- | --- |
| Count | The number of pieces. |
| For each piece: base, offset, size | The place in `bases`, and the range in the contents of that resource without compression. The base `0xFFFFFFFF` means own bytes. |
| Own bytes | All that follows the last piece. The offsets of own pieces count from here. |

The pieces in their order are the resource without compression. `sha1`, `size` and `originalSize` describe this result. VU puts it together when it loads the bundle, and checks the hash. It finds the bases in the same way as other references.

### A bundle that was built with another version of the game

The same partition or resource name can refer to different data in another version of the game. A resource can also have different chunks. If the catalog and `from` cannot supply the data, VU can use compatible data from the installed game. The log warns you for each affected bundle and says how many entries needed data. Build the mod again when you see this warning. If any entry still lacks data, the game shows a message and quits.

### How Rime writes references

Rime makes a CAS superbundle refer to all data that the target game has. Only data that the build made or changed stays in the superbundle as `idata`. Rime first looks in the catalog, then in the bundles without a catalog, then in the chunks of the `.toc` files. It chooses the sources so that VU has few bundle lists to read. Rime never refers to a superbundle in `Loc`, because players have different languages. Rime stores a shader database as pieces when a database of the game has parts of it. It uses few bases, and leaves out parts below 64 bytes. It also reads all these fields.

[Engine index](README.md)
