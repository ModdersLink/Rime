# Frostbite 2.0 content archives

Battlefield 3 stores [level](levels.md) assets in archives that the base game, updates and expansion packages supply. The engine combines these packages into a single content layout. This lets a patch replace one bundle while the game continues to use the other bundles from the base installation.

The layout lists **superbundles** by path. Each superbundle consists of a table of contents (`.toc`) and a data file (`.sb`). The table locates [bundles](bundles.md) and streaming chunks. For data stored outside the superbundle, a catalog (`cas.cat`) maps a content hash to a range in a numbered archive (`.cas`).

A level and its main bundle can share the superbundle's name. Only the superbundle has a file pair. The table of contents gives the range occupied by the main bundle inside the data file.

## Select the package and revision

The base game supplies `Data/layout.toc`. Update package directories contain a text `package.mft` and can supply their own `Data` trees. Read the manifests before choosing files that share a name.

| Manifest fields | Effect on lookup |
| --- | --- |
| `Name`, `Version` | Identify a package revision. |
| `Authoritative` | Selects a patch candidate. The highest authoritative version takes precedence. |
| `MountOrder` | Orders the other content packages, higher values first. |
| `RequireVersion` | Gives the minimum authoritative version needed by this package. |
| `License`, `RequireLicense` | Declare licenses and requirements that affect which packages participate. |

An authoritative package with its own layout can add a patch layer over the base data. The layout is a named field tree. Its `superBundles` entries carry a `name` and optional `same` and `delta` flags. A `same` entry keeps the underlying superbundle. A `delta` entry needs both revisions. A replacement can supply an entire new superbundle. These flags describe the outer package selection. Inspect the bundle table separately.

## Select a range in the superbundle

For a name such as `win32/levels/mp_subway/mp_subway`, open the corresponding table of contents (`.toc`) and data file (`.sb`). The table uses named fields, so the byte offset of a particular field varies. Its `cas` flag determines how to interpret the [inner bundle manifest](bundles.md).

1. Match the desired bundle's `id` in `bundles`. Each entry supplies an `offset` and `size`, and can include a `checksum`. Offsets start at byte zero of the corresponding `.sb`.
2. Compare the patch table with the base table. If the patch has no matching entry or marks it `base`, use the underlying bundle. If it provides a complete replacement, take the patch range. A `delta` entry needs the underlying data.
3. For a streaming chunk, look up its globally unique identifier (GUID) in `chunks`. A direct record contains `offset` and `size`. A catalog record contains `sha1`. A direct range wins over a hash for a repeated identifier. Among direct ranges, the patch takes precedence.

A bundle can have its own chunk list too. A missing chunk beside a named resource does not establish that the data is absent. Level terrain, for example, can also use chunks from `win32/mpchunks`.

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

### Before each payload

In the game's data files, 32 bytes precede each payload. The catalog's offset points behind them, and its length leaves them out.

| Byte | Width in bytes | Field |
| --- | --- | --- |
| 0 | 4 | `FA CE 0F F0` |
| 4 | 20 | SHA-1 of the payload, as in the catalog |
| 24 | 4 | Stored length, as in the catalog, little-endian |
| 28 | 4 | Zero |

A writer needs them, as no payload may be at offset 0: the game takes a range that begins there for one in memory, and stops.

## Decode a framed payload

Retail zlib segments start with two big-endian 32-bit sizes, decoded first and stored second. In the example above, a single segment with a stored data size of 88 would occupy the whole range. Its data would start at `0x1208`. For a multi-segment payload, advance by the stored length after each header. Sum the original sizes to obtain the decoded length.

A full 65,536-byte segment can be stored verbatim when compression does not reduce its size. Equal lengths on a smaller segment alone do not establish that it is raw. Some pre-release data has a four-byte total decoded size before the segment chain, or no framing. Check the complete chain against the stored range before choosing that interpretation.

## Reconstruct an embedded delta

The following big-endian layout applies to a delta for an embedded bundle. Start at the patch bundle offset. Read the 32-bit run table length, the 32-bit marker `0xDE17AAAA` and eight padding bytes. Each 16-byte run contains a signed 32-bit copy length, a signed 32-bit file selector and an unsigned 64-bit offset.

A zero selector consumes literal bytes in order from the patch data following the run table. A nonzero selector copies from the given absolute base file offset. Concatenate the results in run order. The sum of copy lengths gives the size of the reconstructed stream.

For a synthetic patch, take three runs with lengths 32, 8 and 24. The run table occupies 48 bytes and literals start 64 bytes after the patch entry begins. Copy 32 bytes from base offset 256, take 8 literal bytes and copy 24 bytes from base offset 296. The reconstructed stream contains 64 bytes. The base range from 288 through 295 has been replaced. Interpret the result from its beginning as a bundle, without including the patch header or runs.

[Engine index](README.md)
