# Movie texture assets

A `MovieTextureAsset` identifies the video and subtitle data for movie
playback. The game reads the two streams from separate chunks. The asset
also tells the game whether the movie has localized audio tracks and
whether to override the background music.

The asset is an object in an EBX partition. Its chunk references differ
from the frame and tag records of a [Scaleform movie](movies.md).
The fields below describe the asset. The binary layout of the separate
`MovieTexture` resource type in Battlefield 4 remains undocumented.

## Locate the streams

Measure byte offsets from the object's field origin in the
[Battlefield 3](../Frostbite2_0/ebx.md) or
[Battlefield 4](../Frostbite2013_2/ebx.md) partition. The declared
object sizes are 56 and 72 bytes respectively. Each includes the
inherited asset fields before `ChunkGuid`.

| Field | Bytes | Battlefield 3 offset | Battlefield 4 offset |
| --- | ---: | ---: | ---: |
| `ChunkGuid` | 16 | 12 | 24 |
| `ChunkSize` | 4 | 28 | 40 |
| `SubtitleChunkGuid` | 16 | 32 | 44 |
| `SubtitleChunkSize` | 4 | 48 | 60 |
| `HasLocalizedAudioTracks` | 1 | 52 | 64 |
| `OverrideBackgroundMusic` | 1 | 53 | 65 |

Each globally unique identifier selects a chunk. Each size is an unsigned
32-bit byte count for that stream. For example, in Battlefield 4 the
subtitle identifier starts immediately at offset 44, immediately after the movie size.
Rounding its start to the next eight-byte boundary would include the
first four bytes of the subtitle size in the identifier.

[Frostbite 2.0 engine index](../Frostbite2_0/README.md) · [Frostbite 2013.2 engine index](../Frostbite2013_2/README.md)
