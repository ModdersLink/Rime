# EBX field descriptors and values

A **field descriptor** tells the engine where to find a property of an
object in an EBX partition and how to interpret its bytes. All instances
of a type share the same descriptors. Each instance supplies its own
values. For example, two objects can have different speeds even though
the same descriptor locates the `Speed` field in both.

A type descriptor identifies the range of fields that belong to the type.
Each field descriptor gives a name hash, type code and offset. A field
that contains a structure also identifies the type descriptor that
describes the nested fields.

Use the [Frostbite 2.0 partition layout](../Frostbite2_0/ebx.md) or
[Frostbite 2013.2 partition layout](../Frostbite2013_2/ebx.md) to find
the descriptors and the correct origin for instance fields. The offsets
below start at the beginning of a **field descriptor**.

## Read the descriptor

| Byte offset | Width | Meaning |
| --- | --- | --- |
| 0 | 4 | Name hash |
| 4 | 2 | Member flags, including the type code |
| 6 | 2 | Type descriptor index for fields that refer to another layout |
| 8 | 4 | Signed field offset, or the numeric value of an enumeration member |
| 12 | 4 | Secondary offset. Its interpretation depends on the layout |

The type descriptor for the enclosing structure gives the first field
index and a count. Follow that range in the descriptor table. Field order
alone does not tell you how many bytes to skip over padding in the instance.

To match names, split the type name table on zero bytes. For an ASCII
name, initialize a 32-bit accumulator to `0x1505`. For each byte before
the terminator, multiply by `0x21`, combine the result with the byte using
exclusive OR, and keep the low 32 bits. Preserve case. For example, `Name`
gives `0x7C82D882` and `name` gives `0x7C7275A2`. Searching the value
string table for those names would use the wrong table.

## Interpret the flags

Number bits from zero at the least significant end of the 16-bit word.
Bits 0 and 1 select the member kind. A field uses 0 and type information
uses 1. Bits 2 and 3 indicate the category, with 1 for a class, 2 for a
value type and 3 for a primitive. Extract the type code with
`(flags >> 4) & 0x1F`. Keep higher flags separate. A field can have the
same representation whether or not its layout is marked immutable.

Common codes in these partitions include the following.

| Code | Representation in the instance |
| --- | --- |
| `0x00` | Base layout entry for inherited fields. Follow the referenced descriptor on the same object |
| `0x02` | Inline value. Decode its fields relative to the nested value |
| `0x03` | 32-bit object reference, local or imported |
| `0x04` | 32-bit index into the array descriptor table |
| `0x07` | 32-bit offset into the value string table |
| `0x08` | Signed 32-bit enumeration. Match the value to the enumeration member descriptors |
| `0x09` | 32-bit file reference offset into the value string table in Frostbite 2013.2 |
| `0x0A` | One-byte Boolean |
| `0x0B`, `0x0C` | Signed and unsigned 8-bit integers |
| `0x0D`, `0x0E` | Signed and unsigned 16-bit integers |
| `0x0F`, `0x10` | Signed and unsigned 32-bit integers |
| `0x11`, `0x12` | Signed and unsigned 64-bit integers |
| `0x13`, `0x14` | 32-bit and 64-bit floating-point values |
| `0x15` | 16-byte globally unique identifier |
| `0x16` | 20-byte SHA-1 digest in Frostbite 2013.2 |
| `0x17` | 64-bit resource identifier in Frostbite 2013.2 |

The type determines what zero means. In an object reference, zero is
null. In an array field, zero can select the first array descriptor.
In a string field, zero can select the first string. An absent string
uses `0xFFFFFFFF` in Frostbite 2013.2. In Frostbite 2, it is an empty
string in the table.

## Identify array elements

The array descriptor gives the element count, data offset and an index
into the type descriptor table. This index selects the **array type**.
Its first field descriptor describes an element. Use that field's type
code to distinguish an array of object references from an array of
inline structures. Each reference occupies four bytes. For a structure,
follow the element field's type index and use the structure's declared
size as the stride.

## Decode a synthetic field

Consider the following 16-byte little-endian descriptor for a field named
`Speed`.

```text
82 0e c3 0d  3c 01  00 00  18 00 00 00  00 00 00 00
```

1. The first word is `0x0DC30E82`, the hash of `Speed`.
2. The flags are `0x013C`. The category is 3 and the type code is
   `0x13`, a 32-bit float. The zero at offset 6 does not make this a
   reference to the first type.
3. The field offset is `0x18`. If the instance's field origin is
   `0x140`, the value starts at `0x158`.
4. The bytes `00 00 20 40` at that address decode to 2.5. The descriptor
   alone says nothing about the units of that speed.

[Frostbite 2.0 engine index](../Frostbite2_0/README.md) · [Frostbite 2013.2 engine index](../Frostbite2013_2/README.md)
