# Frostbite 2013.2 EBX partitions

An **EBX partition** stores the objects that define a Battlefield 4 asset and the references that connect them. For example, a [level](levels.md) partition describes which sub-worlds belong to the level and when to include them. A sub-world reference can name a [bundle](bundles.md) that contains the sub-world's own partition.

Each object is an instance of a type. The partition stores the type and field descriptions once, then stores the values for each instance. References can select another instance in the same partition or an object in a different partition through the import table.

The header gives the partition's globally unique identifier (GUID). The first instance is the root. Exported instances have GUIDs so that other partitions can refer to them. Local instances have positions meaningful only within this partition.

## Read the header

Read the magic at the start of the decoded partition, independently of the surrounding bundle's byte order. The value `0x0FB2D1CE` appears as `CE D1 B2 0F` for little-endian fields or `0F B2 D1 CE` for big-endian fields. The same magic occurs in Frostbite 2.0. Select the layout from the game version before interpreting the counts.

The header occupies 56 bytes before padding. Offsets and widths below are in bytes. Integers are unsigned.

| Offset | Width | Field | Meaning |
| --- | --- | --- | --- |
| 0 | 4 | Magic | Byte order |
| 4 | 4 | `MetaSize` | Absolute start of value strings |
| 8 | 4 | `PayloadSize` | Padded strings, instance data and arrays |
| 12 | 4 | `ImportCount` | External references |
| 16 | 2 | `RangeCount` | Runs of instances |
| 18 | 2 | `ExportedRangeCount` | Leading runs that include instance GUIDs |
| 20 | 2 | `TypeCount` | Distinct types represented in the runs |
| 22 | 2 | `TypeDescriptorCount` | All type records, including nested types |
| 24 | 2 | `FieldDescriptorCount` | Field records |
| 26 | 2 | `TypeStringTableSize` | Padded type and field name bytes |
| 28 | 4 | `StringTableSize` | Padded value string bytes |
| 32 | 4 | `ArrayCount` | Array descriptors |
| 36 | 4 | `ArrayOffset` | Start of array data relative to instance payload |
| 40 | 16 | Partition GUID | Identity of this graph |

Align to 16 bytes after the header. Each import starting at byte 64 pairs a 16-byte partition GUID with a 16-byte instance GUID.

## Read the descriptors

After the imports comes a table of null-terminated UTF-8 type and field names, padded to the size in the header. Descriptor names are hashes of strings from this table. The separate value string table holds strings used by instances. A name hash is never a byte position into either table.

The field descriptors precede the type descriptors. Each record occupies 16 bytes. The two columns below describe separate arrays. All offsets are relative to the start of one record.

| Byte | Field descriptor | Type descriptor |
| --- | --- | --- |
| 0 | 32-bit name hash | 32-bit name hash |
| 4 | 16-bit flags | 32-bit index of the first field descriptor |
| 6 | 16-bit referenced type index | Part of the preceding index |
| 8 | Signed 32-bit field offset | 8-bit field count |
| 9 | Part of the preceding offset | 8-bit alignment |
| 10 | Part of the preceding offset | 16-bit flags |
| 12 | Signed 32-bit secondary offset | 16-bit instance size |
| 14 | Part of the preceding offset | 16-bit secondary size |

Take the indicated run of field descriptors for a type. The [member flags](../shared/ebx-fields.md) determine how to interpret the field. For a structured value, follow its type index before reading nested fields. Keep the secondary fields when reproducing a layout. Their meaning is not established for every type.

## Expand the instance ranges

Read `RangeCount` consecutive records after the type descriptors. Each is a 16-bit type descriptor index followed by a 16-bit instance count. A type can appear in more than one range. The same type can have both exported and local instances.

Align to 16 bytes after the ranges. Each array descriptor holds three 32-bit words, the element offset, count and type descriptor index. Padding extends the metadata to `MetaSize`.

1. Set the instance origin to `I = MetaSize + StringTableSize`. String offsets are relative to `MetaSize`. A string offset of `0xFFFFFFFF` represents an absent string.
2. Align the start of each range to its type's alignment. For each instance in the first `ExportedRangeCount` ranges, consume its GUID. Later ranges omit it. Count all instances in order regardless of whether they have GUIDs.
3. For the four-byte-aligned instance layout, the declared field origin lies eight bytes before the stored body. Subtract eight from the declared size to obtain the body length. For other alignments, use the declared size directly.
4. Locate an array at `I + ArrayOffset + descriptor.offset`. Use the descriptor's count and type. Follow the header's offset across padding after the instances.

In the layout below, the array area starts on a 16-byte boundary after at least four bytes of padding. Descriptor zero represents the empty array and has count and offset zero. For a populated array, the offset points directly to the first element, aligned for its type. A 32-bit element count immediately precedes it. Use the [array type](../shared/ebx-fields.md#identify-array-elements) to determine the element size.

## Distinguish references by field type

A 32-bit object reference of zero means null. If the high bit is clear, a nonzero reference is a one-based local position. With the high bit set, mask the word with `0x7FFFFFFF` and use the result as a zero-based import index. `0x80000000` selects the first import.

A resource field stores a 64-bit resource identifier. Find that value in the resource reference array of the bundle, then use its position to locate type and metadata. Applying the object-reference mask to this field would discard part of the identifier.

## Worked example with synthetic ranges

Take one import, 48 bytes of type names, three field descriptors, three type descriptors (including the array type), two ranges and two array descriptors. End offsets are exclusive.

| Section | Start | End |
| --- | --- | --- |
| Import | 64 | 96 |
| Type names | 96 | 144 |
| Fields | 144 | 192 |
| Types | 192 | 240 |
| Ranges | 240 | 248 |
| Array descriptors after alignment | 256 | 280 |

Padding brings `MetaSize` to 288. With 32 bytes of value strings, string offset 6 selects byte 294 and instances begin at 320. Suppose both ranges describe one instance with a 32-byte body and 16-byte alignment. Set `ExportedRangeCount` to 1. The first instance starts with a GUID and its data ends at 368. The second begins directly with its fields at 368. Reference 2 selects it. Reading another GUID there would consume the start of those fields.

With `ArrayOffset = 96`, array data starts at 416. Suppose descriptor 1 has count 3 and offset 4 for an array of 32-bit integers. Byte 416 starts the count word. The first integer begins at 420 and the last ends just before 432.

[Engine index](README.md)
