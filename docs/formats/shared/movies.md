# Scaleform movies

A Scaleform movie defines an animated user interface. Battlefield 3 and
Battlefield 4 store these movies in `SwfMovie` resources (type `0x2D47A5FF`).
Each resource contains a Flash movie (SWF) or a stripped Scaleform GFx movie.

The frame header sets the stage dimensions and playback rate. A sequence
of tags defines the timeline. Some tags define reusable objects such as
shapes and fonts. Others place objects on the stage or display a frame.
An image tag can reference an external texture, so the movie can display
images stored outside the resource.

For video and subtitle chunk references, see [movie texture assets](movie-textures.md).

## Identify the body

Start at the first byte of the decoded resource. Any [archive compression](records.md)
around the resource is independent of compression inside the movie.

| Offset | Size | Meaning |
| --- | --- | --- |
| `0x00` | 3 bytes | Signature, without a terminator |
| `0x03` | 1 byte | Movie version |
| `0x04` | 4 bytes | Little-endian length of the entire uncompressed movie |
| `0x08` | Variable | Body, beginning with the frame rectangle after decompression |

The last two signature letters distinguish SWF from GFx. The first letter
determines whether the body needs inflation.

| Format | Plain body | zlib-compressed body |
| --- | --- | --- |
| SWF | `FWS` | `CWS` |
| GFx | `GFX` | `CFX` |

For a compressed movie, begin inflation at offset `0x08`. The output must
occupy the declared length minus eight bytes. Measure subsequent offsets
in the uncompressed movie, including its original eight-byte header.
Seeking to that same offset in a compressed file will generally land in
the middle of a compressed stream.

## Decode the frame header

Read five bits, most significant bit first, to obtain a field width
`n`. The next four signed integers each occupy `n` bits. In storage order
they are left, right, top and bottom. Their units are twips, with 20 twips
per pixel at the nominal display scale.

The rectangle occupies `ceil((5 + 4 × n) / 8)` bytes. Skip the unused bits
in the last byte. The stored width can exceed the minimum the coordinates
need, so calculating a width from their values can shift the next read.

Read two little-endian 16-bit words on the byte boundary. The first is
the frame rate in unsigned 8.8 fixed point. Divide by 256 to obtain frames
per second. The second gives the frame count. A frame can contain many
tags, so this count cannot delimit the tag sequence.

## Walk the tags

Each tag starts with a little-endian 16-bit word `h`. The type is
`h >> 6`. The low six bits encode the body length unless they equal
`0x3F`. In that case the next four bytes supply the length, even when
the body is short enough to fit the compact form.

Count body bytes from the end of the entire tag header. An unfamiliar tag
can be skipped by length. A zero-length body by itself does not end the
movie. Check the type.

| Type | Role |
| --- | --- |
| 0 | End of the current tag stream |
| 1 | Finish the current frame |
| 2, 10, 11 | Define a shape, font or text character |
| 4, 5 | Place or remove a display object |
| 9 | Set the background color |
| 39 | Define a sprite with its own timeline |
| 1000, 1001, 1002 | GFx exporter information, external image and font texture information |
| 1003, 1004, 1005 | GFx external gradient, gradient map and compacted font |
| 1006, 1007 | GFx external sound and external streaming sound |
| 1008, 1009 | GFx subimage and second external image format |

For example, the bytes `7F FA` give `0xFA7F`. The type is 1001. The
length field is 63, so read the extended length before looking for the
external image data.

## Worked example with one frame

This synthetic uncompressed movie sets a background color and displays
one frame. The left column gives hexadecimal offsets.

```text
00  46 57 53 08 1c 00 00 00
08  60 00 32 00 00 25 80
0f  00 18 01 00
13  43 02 11 22 33
18  40 00
1a  00 00
```

1. The signature is `FWS`, the version is 8 and the length is 28 bytes.
2. The rectangle starts with width 12. Its coordinates are 0, 1600, 0
   and 1200 twips. These 53 bits plus three padding bits occupy seven
   bytes. The stage measures 80 by 60 pixels at nominal scale.
3. At `0x0F`, the rate word `0x1800` means 24 frames per second. The
   count is one frame.
4. At `0x13`, the tag word `0x0243` means type 9 with a three-byte
   body. The next bytes are red `11`, green `22` and blue `33`.
5. The word `0x0040` ends the frame. The following zero word ends the
   movie at the declared boundary, `0x1C`.

[Frostbite 2.0 engine index](../Frostbite2_0/README.md) · [Frostbite 2013.2 engine index](../Frostbite2013_2/README.md)
