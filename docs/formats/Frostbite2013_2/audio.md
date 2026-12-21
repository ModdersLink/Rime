# Sound waves in Frostbite 2013.2

A sound wave tells Battlefield 4 which recording to play, which segments to repeat and when to display subtitles. Each available recording is a variation. For localized speech, the game chooses a variation from the range for the selected language.

The sound wave stores variations, segments and subtitles in separate arrays. A variation selects a range of segments, a range of subtitles and a chunk containing the audio bytes. The segment records give the positions of samples and seek tables within that chunk.

## Select a recording

A localization entry associates a language with a first variation index and a variation count. These two 16-bit values identify the available range for that language. The sound wave specifies sequential or random selection and whether to prefer available variations.

The `RuntimeVariations` array holds inline `SoundWaveRuntimeVariation` records. The separate 40-byte `SoundWaveVariation` object has its own subtitle and segment arrays and a different layout.

Each runtime variation occupies 12 bytes. Offsets below are relative to the start of that record.

| Offset | Field |
| --- | --- |
| 0 | 32-bit persistent data size |
| 4 | 16-bit first segment index |
| 6, 7 | First subtitle index and subtitle count, one byte each |
| 8, 9 | Segment count and chunk index, one byte each |
| 10, 11 | First and last loop segment indices, one byte each |

## Resolve samples and subtitles

The chunk index selects a 20-byte entry in the sound data asset. It holds a 16-byte identifier and a 32-bit chunk size. The sound data asset also supplies a loading policy and priorities for priming and requesting data.

Start at the variation’s first segment index and read its segment count. A segment stores a 32-bit sample offset, a 32-bit seek table offset and a floating-point length. The segment index selects a record. The sample offset locates audio within the chunk.

Follow the subtitle range independently. Each subtitle stores a floating-point time and a one-byte index into the sound wave’s subtitle string identifiers.

## Resolve the partition arrays

The Windows partition stores little-endian fields. Use the partition’s own type descriptors to locate fields. The table shows offsets from the start of the 112-byte sound wave in the eight-byte-aligned layout. The first 48 bytes hold inherited sound data.

| Offset | Bytes read | Meaning |
| --- | --- | --- |
| `0x18` | 4 | Chunk array index |
| `0x20` | 4 | Sound data policy reference |
| `0x28`, `0x29` | 1 each | Priming and request priorities |
| `0x30` | 4 | Runtime variation array index |
| `0x38` | 4 | Localization array index |
| `0x40` | 4 | Subtitle string identifier array index |
| `0x48` | 4 | Subtitle array index |
| `0x50` | 4 | Selection, 0 sequential or 1 random |
| `0x58` | 4 | Stream pool reference |
| `0x60` | 4 | Segment array index |
| `0x68`, `0x69` | 1 each | Seekable flag and persistent variation count |
| `0x6A`, `0x6B` | 1 each | Prefer available variations and streaming mode |
| `0x6C`, `0x6D` | 1 each | Channel count and voice priority |

A gap of eight bytes between two fields does not imply an eight-byte index. Read the 32-bit array index, then resolve the corresponding array descriptor. Its element count sets the legal range. Its byte offset is relative to the array area, which starts at the sum of partition metadata size, string table size and array offset.

A zero object reference is null. Other local references encode the instance index plus one. An external reference sets the high bit and stores the import index in the remaining bits. Array indices follow different rules. Array zero can contain data.

Streaming modes 0, 1 and 2 designate normal, zero-latency and low-latency playback respectively. These values describe scheduling. They do not identify the compression used in the chunk.

### Check the record strides

Localization records occupy 16 bytes with eight-byte alignment. The language reference starts at 0, followed by the two unsigned 16-bit range fields at 8 and 10. The shared segment, subtitle, variation and chunk arrays use four-byte alignment. A subtitle occupies eight bytes even though only its first five bytes hold the time and string index.

The runtime variation’s byte fields are unsigned. The first segment index is wider than its segment count. Resolve each range against its own array before following the chunk identifier. Frostbite 2.0 instead stores references to variation objects with their own segment and subtitle arrays.

## Synthetic example of a localized recording

Assume a language selects variations 3 and 4. The following bytes describe variation 3 in a runtime variation array starting at byte 256 of a partition.

```text
00 10 00 00  05 00  02 01  02 01 00 01
```

1. The variation begins at `256 + 3 × 12 = 292`. The first word gives 4096 persistent bytes. The first segment index is 5, and the segment count is 2.
2. With the segment array at byte 512, the two 12-byte records start at 572 and 584. Read their sample offsets relative to the selected external chunk.
3. The first subtitle index is 2 and its count is 1. With subtitles at 768, read the cue at byte 784. Its string index selects the localized text identifier.
4. The chunk index is 1. If its array starts at 1024, read the identifier at byte 1044 and the size immediately after it.

The last two bytes give loop indices 0 and 1. The example illustrates the field boundaries. It does not establish a sentinel for non-looping recordings.

[engine index](README.md)
