# Frostbite 2013.2 terrain

The terrain format divides the ground into square tiles. Each tile
can split into four smaller tiles so the engine can load finer detail
for part of the landscape. The streaming tree identifies the chunks
that hold the samples for each region.

Several grids, called rasters, describe the same ground. The heightfield
gives the elevation. Physics uses the physical material grid to identify
the surface at a point. The renderer uses masks and colors to blend the
visible layers. Each raster has its own tree. The tile coordinates
and tree level link its nodes to the corresponding streaming node.

In Battlefield 4, the terrain partition identifies the resources by
number. `VisualTerrain` describes the layers and the meshes scattered
across them. `TerrainLayerCombinations` specifies which layers the
renderer draws together. `TerrainDecals` supplies additional geometry.

## Find the streaming tree root

The Windows format uses little-endian numbers. Offsets below count
bytes from the start of `TerrainStreamingTree`. Flags take one byte.
The following numbers start immediately after each flag, without padding.

| Offset | Type | Field |
| ---: | --- | --- |
| 0 | uint32 | Unblurred samples per node side, a power of two |
| 4 | Flag | Track texture detail falloff |
| 5, 9 | float32 each | Reduction factors for invisible and occluded regions |
| 13 | uint32 | Resource blurriness |
| 17 | uint32 | Levels to skip (`SkipLevels`) |
| 21 | uint32 | Streaming node count |
| 25 | Flag | Free streaming |
| 26 | Variable | Raster trees |

Frostbite 2.0 omits the word at offset 17.
Read one type byte per raster tree. Values 0 through 4 select height,
mask, color, physical material and destruction depth, respectively.
A 32-bit unsigned byte count precedes each payload. Skip that many bytes
to reach the next type. The terminator `FF` has no length. The streaming
root starts at the next byte.

## Follow a tile into its chunk

Each streaming node starts with a 32-bit unsigned size and a 16-byte
chunk identifier for level of detail 0. Byte 20 indicates whether a
second pair follows for level of detail 1. If present, its size starts
at byte 21 and its identifier at byte 25. Two flags end the record.

| Second pair | Server persistence | Has children | Bytes before children |
| --- | ---: | ---: | ---: |
| Absent | 21 | 22 | 23 |
| Present | 41 | 42 | 43 |

If the node has children, read four subtrees recursively in order from
0 to 3. Derive their coordinates from the parent. The root is at level
0 and coordinates (0, 0). At the next level, double both coordinates
and add (0, 0), (1, 0), (1, 1) or (0, 1), respectively. Match this
level and position to the raster nodes.

The primary chunk holds the current node's streamed samples. The second
can hold samples for its children. Within the decoded chunk, take
heights first, then masks, then colors. For each raster, visit children
in reverse order, 3 through 0. Skip absent data. Each height block
includes the stacks and density map described [below](#decode-a-heightfield).
Skip pruned masks. For the other masks, each subtile that is not full
contributes one byte per sample. Only color nodes with nonpersistent
data contribute a color tile.

### Synthetic example

Suppose a tree contains one 128-byte raster payload and five streaming
nodes. The type at offset 26 and the four-byte length put the terminator
at 26 + 1 + 4 + 128 = 159. The root starts at 160. It has both chunk
references and four children. Its 43 bytes put the first child at 203.
If each child is a leaf with only a primary reference, the others start
at 226, 249 and 272. The next free byte is 295.

## Decode a heightfield

Restart offsets at the first byte of the height raster payload.

| Offset | Type | Field |
| ---: | --- | --- |
| 0 | uint32 | Samples per node side, N |
| 4, 8 | uint32 each | Atlas sample counts |
| 12 | int32 | Resource blurriness exponent |
| 16, 20 | float32 each | Vertical world size and physics meters per sample |
| 24 | int32 | Additional level count |
| 28 | Flag | PlayStation 3 heightfield enabled |
| 29 | float32 | Cache fraction |
| 33, 37 | uint32 each | Min/max and occluder grid stack depths |
| 41, 45, 49 | uint32 each | Density map side, border and power-of-two side |
| 53 | float32 | Resolution ratio |
| 57, 61, 65 | uint32 each | Total, persistent and dedicated server persistent node counts |
| 69 | uint32 | Skipped node count |
| 73 | uint32 | Node border width |
| 77 | Variable | Root heightfield node |

Read six 32-bit floats for the minimum and maximum corners of the
bounding box. A set disabled flag ends the node. Otherwise read the
pruned, has data, partial nonphysics and persistent flags. A pruned
node retains a separate min/max stack. A zero height marks a hole
only when the partial nonphysics flag is set.

A persistent node with data stores N × N unsigned 16-bit heights,
then the min/max and occluder stacks and a byte per density map sample.
Square the side length at offset 41 to get the density map byte count.
The power-of-two side at 49 would give the wrong count for an unpadded map.
Multiply a height by the vertical world size divided by 65535.
For depth d, the min/max grid starts at 2^(d−1) cells per side and
halves down to one. Each cell stores two unsigned 16-bit values.
The occluder grid adds one position per side at each level and stores
one unsigned 16-bit value per position. A child flag precedes any
child nodes.

## Read ground materials

Physical material and destruction depth nodes use run-length encoding
for persistent samples. Read the unsigned 32-bit encoded length, then
a 16-bit length for each scanline before its bytes. A repeated byte
introduces a run. `A A n` produces n + 1 copies of A. Other bytes are
literals. For example, `00 00 7F` expands to 128 zero bytes. That gives
256 material indices because even x uses the low four bits and odd x
uses the high four. The material tree ends with a 32-bit pair count,
that many 32-bit pair indices and a 32-bit background value.

## Trace a visible layer

`VisualTerrain` starts with four floating-point scattering scales.
The signed layer index at byte 80 uses −1 for no disabled layer.
The unsigned 32-bit layer count at 84 precedes the layers. Each starts
with a 32-bit scattering count. Each scattered [mesh](meshes.md) has a
null-terminated name, 64-bit resource identifier, 32-bit variation hash
and 32-bit identifier. Density, enablement, spawn levels and shadows
vary across Low, Medium, High and Ultra. Multi-tile atlases add cumulative
tile weights. Instance data can contain a normal, color, wind or atlas index.

`TerrainLayerCombinations` starts with a null-terminated default surface
shader name, a shared destruction mask flag and a 32-bit draw count.
Frostbite 2.0 embeds these draws in the visual terrain resource.
Each draw starts with a 32-bit count of one-byte layer indices.
Separate method lists describe mask scaling and two-dimensional and
three-dimensional draws.

### Decal geometry

`TerrainDecals` separates two-dimensional, three-dimensional and water
geometry. Each group starts with a 32-bit block count. Zero skips the
group. Otherwise, blocks give surface, depth and scattering mask shader names,
bounds, draw distance and buffer ranges. A tangent-space flag affects
vertex interpretation. Two 32-bit byte counts
precede the vertex buffer and the buffer of 32-bit indices.

[engine index](README.md)
