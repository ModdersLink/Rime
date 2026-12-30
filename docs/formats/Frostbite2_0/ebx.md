# Frostbite 2.0 EBX partitions

An **EBX partition** stores the objects that define a Battlefield 3 asset and the references that connect them. For example, a [level](levels.md) partition describes which sub-worlds belong to the level and when to include them. A sub-world reference can name a [bundle](bundles.md) that contains the sub-world's own partition.

Each object is an instance of a type. The partition stores the type and field descriptions once, then stores the values for each instance. References can select another instance in the same partition or an object in a different partition through the import table.

The header contains two globally unique identifiers (GUIDs). One identifies the partition. The other selects the primary instance anywhere in that partition. For a level, match the second identifier against instance GUIDs to find the level root. It need not be the first object.

## Read the partition header

Start at byte zero of the decoded partition. Read the magic `0x0FB2D1CE` as bytes. The sequence `CE D1 B2 0F` selects little-endian integers and `0F B2 D1 CE` selects big-endian integers. Use the partition's own byte order even when the bundle manifest uses a different one.

The header occupies 80 bytes. Widths and offsets below are in bytes. Integer fields are unsigned.

| Offset | Width | Field | Meaning |
| --- | --- | --- | --- |
| 0 | 4 | Magic | Byte order |
| 4 | 4 | `MetaSize` | Absolute start of value strings |
| 8 | 4 | `PayloadSize` | Size of strings, instances and array data including padding |
| 12 | 4 | `ImportCount` | External object references |
| 16 | 4 | Reserved | Zero in the layout described here |
| 20 | 4 | `TypeCount` | Instance groups |
| 24 | 4 | `TypeDescriptorCount` | Type records, including types without top-level instances |
| 28 | 4 | `FieldDescriptorCount` | Field records |
| 32 | 4 | `TypeStringTableSize` | Padded type and field name bytes |
| 36 | 4 | `StringTableSize` | Padded value string bytes |
| 40 | 4 | `ArrayCount` | Array descriptors |
| 44 | 4 | `ArrayOffset` | Array data relative to the instance payload start |
| 48 | 16 | Partition GUID | Identity used by other partitions |
| 64 | 16 | Primary instance GUID | Root object |

The imports start at 80. Each 32-byte entry stores the target partition GUID first and the target instance GUID second. A single partition can supply several imported instances.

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

## Locate instances and arrays

Each instance group consists of three 32-bit words in order, the internal count, exported count and type descriptor index. For the exported layout described here the internal count is zero. This description does not establish how to advance over additional internal records in other variants.

After the groups, align to a 16-byte boundary. Read `ArrayCount` descriptors. Each stores three 32-bit values in order, a relative offset, an element count and a type descriptor index. The metadata ends on a 16-byte boundary at `MetaSize`.

1. Resolve a string field at `MetaSize + stringOffset`. Every string field needs a string, also an empty one, because the game adds the offset without a check. No file of Battlefield 3 has the `0xFFFFFFFF` of later formats. Offset zero can identify the first string.
2. Start the instance stream at `I = MetaSize + StringTableSize`. Within each group, read the 16-byte GUID followed by the number of bytes given by its type descriptor. Measure field offsets from the data after the GUID.
3. For an array field, look up the array descriptor by index. The array elements begin at `I + ArrayOffset + descriptor.offset`. Use the descriptor's element count and the [array type](../shared/ebx-fields.md#identify-array-elements) to traverse the array.

## Resolve a 32-bit object reference

- Zero means null.
- A nonzero value with the high bit clear is a one-based position across all instance groups. Value 1 selects the first object.
- With the high bit set, use the low 31 bits as a zero-based import index. `0x80000000` selects the first import. Follow both GUIDs to locate the object.

Reordering groups changes these local positions even if every GUID stays the same. Rebuild the local reference map before moving instances.

## Worked example with synthetic offsets

Suppose a partition has one import, 48 bytes of type names, three field descriptors, three type descriptors (including the array type), two groups and one array descriptor. The following ranges exclude the end byte.

| Section | Start | End |
| --- | --- | --- |
| Import | 80 | 112 |
| Type names | 112 | 160 |
| Fields | 160 | 208 |
| Types | 208 | 256 |
| Groups | 256 | 280 |
| Array descriptor after alignment | 288 | 300 |

Padding brings `MetaSize` to 304. With 32 bytes of value strings, string offset 6 selects byte 310 and the instance stream begins at 336. Suppose each group has one exported instance with a 32-byte body. The second GUID begins at 384 and its body at 400. A local reference of 2 selects that object even if the primary GUID identifies the first one.

With `ArrayOffset = 96`, the array area starts at 432. Suppose the only array contains three 32-bit integers. Its descriptor gives offset 0 and count 3. Read the first integer at 432. The array ends just before byte 444. Padding brings the partition end to 448 and the payload size to 144 bytes.

[Engine index](README.md)
