# Frostbite 2013.2 compiled Lua

A compiled Lua resource (`CompiledLuaResource`, type `0xAFECB022`) stores
a script that Battlefield 4 can run in a level. The script’s signature
contains its name and arguments. A header gives the lengths of both
strings and of the script payload that follows them.

A script entity in an [EBX partition](ebx.md) connects the script to
level events and properties. The entity determines when the script runs,
for example at initialization or when a property changes.

## Follow the reference from the entity

`LuaRunnerScriptEntityData` describes the script's inputs and outputs.
It contains event names and lists of properties for floats, integers,
Booleans, strings, transforms and three-component vectors. The entity
also specifies the execution realm, priority and whether it starts at
initialization, runs per frame or responds to property changes.

For the compiled form, follow the `CompiledLua` object reference to a
`LuaRunnerCompiledLua` asset. Its `CompiledLuaResource` field holds a
64-bit resource identifier. Find that identifier in the [bundle's resource
records](bundles.md) and check the resource type. The object reference
and the numeric resource identifier select entries in different tables.

The declared Windows object layouts give `CompiledLua` at field offset
`0xA0` on the entity and `CompiledLuaResource` at `0x18` on the asset.
Both offsets are relative to their respective object layouts. Neither
is a file offset into the script.

## Read the resource header

Offsets here start at the first byte of the decoded resource. The
24-byte header contains six little-endian 32-bit words. All lengths
count bytes.

| Offset | Field | Interpretation |
| --- | --- | --- |
| `0x00` | Version | Version of the resource envelope |
| `0x04` | `IsByteCode` | Bytecode indicator occupying a full word |
| `0x08` | Name size | Signature name including its terminating zero |
| `0x0C` | Arguments size | Entire argument string including its terminating zero |
| `0x10` | `SignatureArgCount` | Number of arguments described by the signature |
| `0x14` | Payload size | Number of bytes following both strings |

The name begins at `0x18`. Its end is the start of the argument string.
Both strings use UTF-8. Each must end with a zero byte at the end of
its declared range. Even an empty argument string occupies one byte.
A multibyte character contributes its encoded byte length to the size.

The payload immediately follows the argument string. There is no
alignment gap between the strings or before the payload. The argument
count is independent of the argument string's size. Do not iterate over
that many terminated strings.

## Worked example with an unaligned payload

The following synthetic envelope uses the name `update` and the argument
text `dt,mode`. The version, flag and four payload bytes illustrate the
layout only. They do not represent a working script or prescribe an
argument grammar.

```text
00  01 00 00 00 01 00 00 00 07 00 00 00
0c  08 00 00 00 02 00 00 00 04 00 00 00
18  75 70 64 61 74 65 00
1f  64 74 2c 6d 6f 64 65 00
27  01 02 03 04
```

The left column gives hexadecimal offsets. The name occupies seven bytes,
so the argument string starts at `0x1F`. The argument count is two, but
the string occupies eight bytes. The first payload byte is at `0x27`.
Rounding that address up to a word boundary would skip the first byte.

The exclusive end is `0x2B`. Compare it with the resource's decoded size,
using `24 + nameSize + argsSize + payloadSize`. A mismatch indicates a
wrong starting position, a truncated range or inconsistent lengths.
The header gives no instruction table or constant pool offsets. Those
depend on the payload's own encoding.

[Engine index](README.md)
