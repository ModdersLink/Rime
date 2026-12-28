# Sound waves in Frostbite 2.0

A sound wave lets Battlefield 3 choose among recordings of a sound and play them in segments. For a spoken line, a language entry narrows the choice to the recordings in that language. Each recording is a variation with its own sequence of segments and timed subtitles.

The sound wave stores references to the variations and a list of chunks. A variation selects one chunk by index. The chunk holds the audio bytes. Each segment gives the start of its samples within that chunk, so several segments can share the same chunk.

## Variations and segments

Each variation owns its segment and subtitle lists. It also records the total seek table size and the first and last loop segment indices. Each segment has two 32-bit offsets, one for samples and one for the seek table, followed by a floating-point length.

To locate the sound, follow the selected chunk’s identifier and seek to the segment’s sample offset from the beginning of that chunk.

## Read the sound partition

The Windows sound partition uses little-endian fields. Its type descriptors give the field offsets for that file. The offsets below are relative to the start of the corresponding record in the four-byte-aligned layout. An array field holds a 32-bit descriptor index. The descriptor supplies the element count, type and offset into the partition’s array data. Index zero can identify a real array.

The 48-byte sound wave includes the sound data fields. A variation reference identifies another object. Zero means no object. A local reference stores the instance index plus one. With the high bit set, the remaining bits select a partition and instance in the import table.

| Offset | Bytes | Sound wave field |
| --- | --- | --- |
| 12 | 4 | Name hash |
| 16 | 4 | Chunk array |
| 20 | 4 | Array of variation references |
| 24 | 4 | Localization array |
| 28 | 4 | Subtitle string identifiers |
| 32 | 4 | Variation selection |
| 36 | 4 | Stream pool reference |
| 40, 41 | 1 each | Seekable flag and preference for available variations |
| 42, 43 | 1 each | Persistent variation count and channel count |
| 44, 45, 46 | 1 each | Voice, priming and request priorities |

Each eight-byte localization record begins with a language reference. Two unsigned 16-bit values at offsets 4 and 6 give the first variation and the number available for that language.

### Follow a variation

In the 24-byte variation record, the subtitle array index starts at byte 8. The 32-bit seek table size follows at 12 and the segment array index at 16. Signed bytes at 20, 21 and 22 select the chunk and the first and last loop segments.

- Each 20-byte chunk entry stores a 16-byte identifier and an unsigned 32-bit byte size.
- Each eight-byte subtitle stores a floating-point time at 0 and a signed one-byte index at 4 into the sound wave’s string identifiers.
- Each 12-byte segment stores the sample offset at 0, seek table offset at 4 and length at 8. The offsets locate data in the selected chunk. The length describes playback. Use the record sizes below to step through encoded bytes.

In Frostbite 2013.2, runtime variations instead select ranges in shared segment and subtitle arrays.

## Format1 records

The segment contains smaller audio records. Each starts with a one-byte type and a three-byte big-endian size. The size includes the four-byte record header.

| Type | Payload |
| --- | --- |
| `0x48` | Playback parameters and decoder selection |
| `0x44` | Big-endian 32-bit sample count followed by encoded audio |
| `0x45` | End of the segment’s record sequence |

The playback header packs fields from the high bit first. Version and decoder occupy four bits each. Six bits store channel count minus one, followed by an 18-bit sample rate, two-bit play type, loop flag and 29-bit sample count.

Looping adds a signed 32-bit start sample. A partially resident recording also specifies how many samples stay in memory. A loop starting in streamed data needs a stream offset to resume playback.

### Decode the playback bits

Read bits most significant first. Count bit positions from the first byte after the four-byte record header.

| First bit | Bits | Interpretation |
| --- | --- | --- |
| 0 | 4 | Version |
| 4 | 4 | Decoder, including 2 for big-endian signed 16-bit samples and 4 for seekable XA audio |
| 8 | 6 | Channel count minus one |
| 14 | 18 | Samples per second |
| 32 | 2 | 0 for resident, 1 for streamed, 2 for partially resident |
| 34 | 1 | Loop present |
| 35 | 29 | Sample count |

Read the optional loop start first, then the resident sample count for play type 2. A looping stream of type 1 carries a 32-bit stream offset. Type 2 carries that offset only when the loop starts at or beyond the resident sample count. A compressed record’s decoded sample count cannot tell you its encoded byte length.

### Synthetic example with two mono samples

Suppose the segment points to the following bytes. Each line starts a new Format1 record.

```text
48 00 00 0C  12 00 BB 80 00 00 00 02
44 00 00 0C  00 00 00 02 00 01 FF FF
45 00 00 04
```

The first record occupies 12 bytes. The nibbles of `12` select version 1 and decoder 2. The channel code is zero, so this is mono. The rate is 48000 samples per second. Playback is resident and has no loop.

At relative offset 12, the data record declares two samples. The signed words decode to 1 and −1. The end record starts at 24 and occupies four bytes. The entire sequence consumes 28 bytes.

[engine index](README.md)
