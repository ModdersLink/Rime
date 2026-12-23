# Manifest fields and compressed blocks

Frostbite uses a **field tree** to store a manifest with named entries
and **blocks** to store the bytes of individual entries. The game can
read the manifest to find an asset without decompressing its data.

In a catalog-backed bundle, the field tree (`DbObject`) groups entries
into lists. An entry can identify a range in an archive by its content
hash. If that range contains framed data, each block has a header that
gives the stored and decoded sizes. The two versions of Frostbite use
different block headers.

## Read a field

Each element begins with a tag byte. Mask it with `0x1F` to obtain the type.
Type zero ends the current container immediately. For other types, bit
`0x80` means the element has no name. When the bit is clear, read a
zero-terminated field name before reading the value.

For example, `02` introduces a named object, while `82` introduces an
anonymous object. Array elements commonly omit the name. An anonymous
element still carries its type.

The table lists field encodings by hexadecimal type. Fixed-width
numbers in these nested objects use little-endian order.

| Type | Value | Bytes following the optional name |
| --- | --- | --- |
| `00` | End of container | None, including no name |
| `01`, `02` | Array, object | Encoded byte length followed by child elements and a final zero tag |
| `03` | Homogeneous array | Encoded byte length followed by the child field tree |
| `04` | Null | None. The next byte begins another field |
| `05` | Object identifier | 12 bytes |
| `06` | Boolean | One byte |
| `07` | String | Encoded byte length followed by the string and its terminating zero |
| `08`, `09` | Signed integer | Four or eight bytes respectively |
| `0A` | Variable-length signed integer | Seven-bit groups with ZigZag encoding |
| `0B`, `0C` | Floating-point number | Four or eight bytes respectively |
| `0D` | Timestamp | Eight bytes |
| `0E` | Record identifier | Three signed 16-bit integers for extent, page and slot |
| `0F` | Globally unique identifier (GUID) | 16 bytes |
| `10` | SHA-1 digest | 20 bytes in digest order |
| `11` | 4 × 4 matrix | Four vectors of four 32-bit floats each |
| `13` | Binary blob | Encoded byte length followed by exactly that many bytes |
| `14` | Attachment | 20-byte content digest |
| `15` | Time span | Variable-length signed integer with ZigZag encoding |

The tags `12` (Vector4), `16` (StrongAtom), `17` (TypedBlob) and
`18` (Environment) have known names. Their payload layouts remain
unverified here.

For a length, take the low seven bits of each byte, least significant
group first. A set high bit means another group follows. The sequence
`82 01` therefore represents 130. A signed variable-length integer uses
the same grouping. ZigZag maps successive unsigned values to 0, −1, 1,
−2 and so on.

Start counting a container's bytes **after** the length field. The count
includes the closing zero tag. It excludes the prefix that encodes the
length. A blob has no terminator, so a zero inside it carries no structural
meaning. An unfamiliar field name is safe to skip if you know the type's
size rule. The tag alone gives no universal size for an unknown type.

## Decode a small object

This synthetic example contains the Boolean field `cas` and the string
field `name`. The offsets are hexadecimal and relative to the tag at the
start of the example.

```text
00  82 12
02  06 63 61 73 00 01
08  07 6e 61 6d 65 00 04 61 62 63 00
13  00
```

1. The anonymous object begins with `82`. Its body spans `0x12` bytes,
   starting at offset `0x02`. The next byte outside it is at `0x14`.
2. The tag at `0x02` is a Boolean. After the name `cas` and its terminator,
   the value `01` sets the field to true.
3. At `0x08`, the tag is a string. The byte `04` after the name counts
   the three letters of `abc` and the string terminator.
4. The last zero ends the object. Treating the string terminator as this
   tag would end the object one byte early.

## Distinguish the compression headers

Both block layouts start with two big-endian 32-bit words. The first is
the decoded byte count. The second depends on the framing convention.

### Frostbite 2.0 zlib segments

The second word gives the stored byte count. The segment begins immediately
after the eight-byte header. Inflate compressed segments with zlib. A
full-size stored segment with both words equal to `0x10000` carries raw
bytes. Equal lengths alone are insufficient to classify a shorter segment.

The retail sequence starts at the first header. Some pre-release data
prefixes the sequence with a big-endian total decoded size. In that variant,
the sum of decoded lengths must equal the prefix. In both variants the
final segment must end at the entry boundary.

### Frostbite 2013.2 packed blocks

For a packed header, split the second word as follows. Bit zero is the
least significant bit of the decoded word.

| Bits | Meaning |
| --- | --- |
| 0 through 19 | Stored byte count, masked with `0x000FFFFF` |
| 20 through 23 | Guard value `7` |
| 24 through 31 | Method. Common values are `0` for raw bytes, `2` for zlib and `9` for LZ4 |

Check the guard before extracting a method. A legacy length-only header
can also occur. In that case the entire second word gives the stored
length. For this compatibility layout, equal lengths indicate raw data.
Otherwise inflate the segment with zlib.

## Track two positions across blocks

This synthetic Frostbite 2013.2 sequence starts at offset zero. The first
block expands to 32 copies of the byte `41`. The second contains four
uncompressed bytes.

```text
00  00 00 00 20 02 70 00 0b
08  78 9c 73 74 c4 0f 00 86 30 08 21
13  00 00 00 04 00 70 00 04
1b  42 43 44 45
```

The first packed word `0x0270000B` selects zlib and gives 11 stored bytes.
The next header is at stored offset `0x13`, while the next decoded byte
belongs at offset `0x20`. The four raw bytes start at stored offset `0x1B`.
The sequence occupies 31 bytes and produces 36 bytes. A texture offset in
the compressed stream and an offset into its decoded pixels can therefore
refer to the same block with different numbers.

[Frostbite 2.0 bundles](../Frostbite2_0/bundles.md) · [Frostbite 2013.2 bundles](../Frostbite2013_2/bundles.md)

[Frostbite 2.0 engine index](../Frostbite2_0/README.md) · [Frostbite 2013.2 engine index](../Frostbite2013_2/README.md)
