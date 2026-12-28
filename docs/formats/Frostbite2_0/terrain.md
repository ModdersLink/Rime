# Frostbite 2.0 terrain

The terrain format divides the ground into square tiles. Each tile
can split into four smaller tiles so the engine can load finer detail
for part of the landscape. The streaming tree identifies the chunks
that hold the samples for each region.

Several grids, called rasters, describe the same ground. The heightfield
gives the elevation. Physics uses the physical material grid to identify
the surface at a point. The renderer uses masks and colors to blend the
visible layers. Each raster has its own tree. The tile coordinates
and tree level link its nodes to the corresponding streaming node.

In Battlefield 3, `VisualTerrain` names the streaming tree and the
decal resource. It also describes the meshes scattered across each
layer and which combinations of layers the renderer draws together.

## Find the streaming tree root

Follow `TerrainEntityData.TerrainAsset` to the `TerrainData` partition.
Use the asset name to find the `Terrain` resource. Its payload is a
zero-terminated name. For example, the Caspian Border resource
`levels/mp_007/terrain/mp_007` names
`levels/mp_007/terrain/mp_007.streamingtree`. Read the tree header from
that second resource. The separate `.visual` resource stores its own
tree and decal names. Use those names even if the suffixes differ from
the example.

The Windows format uses little-endian numbers. Offsets below count
bytes from the start of `TerrainStreamingTree`. Flags take one byte.
The following numbers start immediately after each flag, without padding.

| Offset | Type | Field |
| ---: | --- | --- |
| 0 | uint32 | Unblurred samples per node side, a power of two |
| 4 | Flag | Track texture detail falloff |
| 5, 9 | float32 each | Reduction factors for invisible and occluded regions |
| 13 | uint32 | Resource blurriness |
| 17 | uint32 | Streaming node count |
| 21 | Flag | Free streaming |
| 22 | Variable | Raster trees |

Frostbite 2013.2 inserts a level count before the node count.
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
holds samples for up to four descendants per raster. Read heights first,
then masks, then colors. For each raster, walk the subtree depth first,
visiting children from 3 through 0. Exclude the root of this walk. Take
the first four streamable nodes, or all of them if fewer qualify.
A child without streamed samples can still have a qualifying descendant.

Skip persistent nodes. A height node must have data and be enabled.
A mask node qualifies if it has subtiles or was pruned. Each subtile
that is not full contributes one byte per sample. A color node with
data contributes one tile.

### Synthetic example

Suppose a tree contains one 128-byte raster payload and five streaming
nodes. The type at offset 22 and the four-byte length put the terminator
at 22 + 1 + 4 + 128 = 155. The root starts at 156. It has both chunk
references and four children. Its 43 bytes put the first child at 199.
If each child is a leaf with only a primary reference, the others start
at 222, 245 and 268. The next free byte is 291.

## Decode a heightfield

Restart offsets at the first byte of the height raster payload.

| Offset | Type | Field |
| ---: | --- | --- |
| 0 | uint32 | Samples per node side, N |
| 4, 8 | uint32 each | Atlas sample counts |
| 12 | int32 | Resource blurriness exponent |
| 16, 20 | float32 each | Vertical world size and physics meters per sample |
| 24 | float32 | Crop width |
| 28 | Flag | PlayStation 3 heightfield enabled |
| 29 | float32 | Cache fraction |
| 33, 37 | uint32 each | Min/max and occluder grid stack depths |
| 41, 45, 49 | uint32 each | Total, persistent and dedicated server persistent node counts |
| 53 | uint32 | Node border width |
| 57 | Variable | Root heightfield node |

Read six 32-bit floats for the minimum and maximum corners of the
bounding box. A set disabled flag ends the node. Otherwise read the
pruned and has data flags. If both are clear, the node ends here.
Otherwise read the persistent flag.

A persistent node with data stores N × N unsigned 16-bit heights,
then the min/max and occluder stacks.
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

In `VisualTerrain`, 15 four-byte scattering, patch and texture settings
precede a null-terminated surface shader name at byte 60. A 32-bit layer
count follows. Each layer starts with a virtual texture flag and a
32-bit scattering count. Each scattered [mesh](meshes.md) has a
null-terminated name, a 32-bit variation hash, a floating-point density
and a density lock flag. Other settings control mask range, scale,
orientation, spawn levels, shadows and wind.

After the layers, read the null-terminated streaming tree and decal
names, then the 32-bit draw count. Frostbite 2013.2 keeps these draws
in a separate resource.
Each draw starts with a 32-bit count of one-byte layer indices.
Separate method lists describe mask scaling and two-dimensional and
three-dimensional draws.

### Decal geometry

`TerrainDecals` separates two-dimensional, three-dimensional and water
geometry. Each group starts with a 32-bit block count. Zero skips the
group. Otherwise, blocks give surface and depth shader names,
bounds, draw distance and buffer ranges. Two 32-bit byte counts
precede the vertex buffer and the buffer of 32-bit indices.

[engine index](README.md)
