# Blender mesh and collision authoring

Export the evaluated render geometry as a native `MeshSet` and a matching `MeshAsset` partition. Select collision geometry separately. The two meshes can use different topology and materials, but they must agree on the export root, bind pose, units and part identifiers. The model entity, skeleton and composite part table connect them.

Use the [worked triangle](#worked-binary-layout) to check offsets in a small embedded mesh. For a missing draw, check the [subset categories](#subset-record) and [material registration](#register-and-check) before changing the vertex data.

Choose the companion writer by the type of physics you need.

- [Ordinary collision](collisions.md) covers shape construction, physics roots, physical materials and Havok packfile fixups.
- [Bone collision and ragdolls](ragdolls.md) covers bone-relative capsules, constrained bodies and their skeleton mappings.
- [Destruction and breakable models](destruction.md) covers fracture pieces, connections, child keys, visible parts and replication.
- The common export contract describes the Blender data and how to submit generated files to Rime. [Animation](animation.md) and [materials](shaders-and-materials.md) define the other dependencies.

## What the installed meshes establish

The reference data comes from Rime `7f38b655` and direct reads of the resource and chunk bytes in the base Win32 `Levels/MP_Subway/MP_Subway` superbundle. The tangent conversion and texture streaming estimates are proposed export algorithms. Verify them in game before applying them to a new material.

The sample contained 1,339 distinct mesh resource names, 3,520 levels and 9,261 subsets. The image sizes, relocation field sets, name hashes, subset totals, geometry range bounds, declaration padding, stream strides and palette membership matched the rules below.

The range checks used declared byte sizes. Only the named examples received separate checks of the actual vertex and index bytes.

## Choose a model before building buffers

Use the `MeshAssets` and `MeshTypes` schemas. Build one set per independently referenced model. All levels of detail (LODs) of that set share the same kind and material table.

| Kind | Value | Partition | Per-vertex interpretation |
|---|---:|---|---|
| Rigid | 0 | RigidMeshAsset | One object transform |
| Skinned | 1 | SkinnedMeshAsset | Weighted indices into a subset palette |
| Composite | 2 | CompositeMeshAsset | One part index, visibility or movable transform |

### Connect the model to its entity

- Follow the `StaticModelEntityData` schema. For an ordinary model with collision, create `StaticModelEntityData` with `Mesh` and the inherited physics references. Match `PartLinks` and `PhysicsPartInfos` to the part table. If the entity uses a pose provider, take `BoneCount` and `BasePoseTransforms` from the matching model. Enable `AnimatePhysics` only with linked physics.
- For a render-only model, choose `RigidMeshEntityData`, `CompositeMeshEntityData` or `MeshProxyEntityData` from the `MeshEntityDatas` schema.
- For a driven skinned mesh, add the [model animation link](animation-clips.md). For a destructible entity, follow the breakable model instructions above.

### Match asset names and hashes

Give the partition asset and the set the same permanent logical path. When the mesh loads, the game looks up the asset by that path and copies the values of its level of detail group. Supply a valid group in the bundle of the mesh or in one that loads before it, because the game crashes without it. Rime puts one beside each mesh that it builds. Set the cull and LOD scales to 1 for an ordinary asset.

For example, the short name of `models/banner/banner_Mesh` is `banner_Mesh`. Append `_lod0` for the first level. Use the final path component for the level's short name and prefix the full level name with `Mesh:` for its debug string. Terminate each string with a null byte.

Use dynamic lighting unless you have matching baked data. Enable occlusion generation only if you also provide the separate occluder resource.

Preserve original nonstandard hashes when replacing without renaming.

For new names, use Rime `Utils.HashQuickLowerCase` as observed in the set and level records. For an ASCII path start at 5381 and replace h with `((h * 33) XOR lowercaseByte) mod 2^32` per byte, excluding the terminator.

Keep the case of the stored name. Write the set hash to both `MeshAsset.NameHash` and the set header.

The installed bottle's mixed-case set name hashes to `0x518f4968` after lowercasing. Its exported partition has 1368344936.

## Native resource

Build the geometry buffers before calling `Encode`. The codec packages the buffers and returns `Data` and `Meta`. The caller must supply weights, declarations, bounds and chunk contents. Use the file layout below instead of copying padding from a host C++ struct.

The relevant files are `RimeLib.Mesh/Sets/MeshSetModel.cs`, `RimeLib.Mesh.Frostbite2_0/MeshSetCodec.cs` and `Frostbite/MeshSetResource.cs`.

The resource type is `0x49b156d4`. Four regions matter. The metadata is separate. All numeric fields here are little-endian.

In the tables, u8, u16 and u32 are unsigned integers of the indicated bit width, f32 is a single-precision float and ptr is an eight-byte relocatable slot. Write the layout-relative target in the low word and zero in the high word.

| Metadata offset | Type | Meaning |
|---:|---|---|
| 0 | u32 | C, byte count of the layout image |
| 4 | u32 | E, byte count of embedded geometry including any padding |
| 8 | u32 | R, byte count of the relocation list |
| 12 | u16 | Set header size 112 |
| 14 | u16 | Subset size 148 |

Write the layout image at zero, E bytes at C and the relocation list at C+E. `MeshSet::turboPrepare` reads these ranges separately. The relocation list contains R/4 unsigned words without a count prefix.

Each word identifies the **offset of a pointer field** inside the image. `RelocData::fixupRelocDataPack` adds the image base to the low word at that offset. Include each live pointer once. Exclude nulls, numeric offsets and runtime pointers.

An empty category can still point to its insertion position. The sampled empty edge region points exactly one past the layout image. Allow this only for unused data.

### Set header

| Offset | Storage | Value |
|---:|---|---|
| 0, 4 | u32 each | Kind and set flags |
| 8, 12 | u32 each | Level count and sum of subset counts, including depth subsets |
| 16, 32 | four f32 each | Model-space minimum and maximum, unused fourth component zero |
| 48 | five ptr | Level offsets in decreasing detail, remaining slots zero |
| 88, 96 | ptr each | Full name and short-name suffix |
| 104, 108 | u32 each | Name hash and zero padding |

`MeshSet` allocates five runtime mesh records. Require one through five contiguous levels. Combine bounds over all levels in the assembled bind configuration.

For skinned animation include expected displacement in the culling envelope. Use `BoundingBoxPositionOffset` and `BoundingBoxSizeOffset` on the skinned asset where a matching entity uses them. Check the outermost pose in game.

### Interpret flags at the correct level

The `MeshSet` header and each `Mesh` level both use Rime's `MeshFlags`, but the masks have different meanings. Using the wrong streaming flag changes whether the engine reads E or requests chunks. Preserve unrecognized bits when replacing a set.

| Behavior | Set mask in `MeshSetModel.Flags` | Level mask in `MeshLodModel.Flags` |
| --- | --- | --- |
| Streaming | 1 | 64 (`StreamingEnable=0x40`) |
| Base level | Does not apply | 1 (`IsBaseLod=1`) |
| Half resolution | 2 | Does not apply |
| Dynamic environment map | 4 | Does not apply |
| Planar reflection | 8 | Does not apply |
| Movable parts | 32 | Does not apply |
| Stream instancing | Does not apply | 16 |
| Vertex animation | Does not apply | 128 |

### Level record

| Offset | Storage | Meaning |
|---:|---|---|
| 0, 4, 8 | u32, u32, ptr | Kind, subset count, first contiguous subset |
| 16, 28, 40, 52 | u32 count then ptr | Four arrays of u8 subset indices, opaque, transparent, transparent decal, depth only |
| 64 | u32 | Level flags |
| 68 | u32 | Index format 0 for 16-bit, 1 for 32-bit |
| 72, 76, 80 | u32 each | Index bytes, vertex bytes, edge partition bytes |
| 84 | 16 bytes | Chunk globally unique identifier (GUID), zero for new embedded data |
| 100 | u32 | Offset into E for embedded data, `0xffffffff` on the sampled streamed levels |
| 104 | ptr | Embedded edge data, no edge bytes for the proposed Win32 profile |
| 112, 120, 128 | ptr each | Shader debug name, full level name, short level name |
| 136, 140 | u32, ptr | Level name hash and zero runtime mesh data |
| 148 | u32 | Bone or part count, zero for rigid |
| 152, 160 | ptr each | Skinned bone indices and name hashes, or composite bounds and transforms |
| 168 | ptr | Composite subset part masks only |

Write only the applicable tail. With 16-byte alignment Rime reserves 160 bytes for rigid and 176 for skinned or composite.

The runtime has a union. The desktop file uses the short rigid record. A fixed full union size for every level would move the next record.

Keep the runtime availability bit `0x20000000` clear. Vertex animation needs another buffer. Leave it off for ordinary skeletal animation, which uses bone transforms. Preserve stream instancing only when the matching shader variants exist.

### Choose embedded or streamed geometry

For a new small model use embedded storage. Set `MeshAsset.StreamingEnable=false`, clear set bit 0 and level mask 64, and store all levels in E.

Start each at a 16-byte boundary and record that offset at 100. Write the complete vertex buffer followed immediately by the complete index buffer. Any padding before the indices belongs to `VertexDataSize`.

Align the next level after the index data. `Mesh::loadData` sets the index pointer by adding the vertex byte count regardless of the order of the size fields.

For streamed geometry, enable streaming in the asset, set bit 0 on the set, set mask 64 on each level and omit E. Give each level its own chunk with vertex bytes followed by index bytes at the start of the chunk. `MeshStreamingPool::beginLoad` reads their combined size at offset zero. Preserve stable GUIDs on replacement. Mark at least the coarsest level as base so `MeshStreamingManager::unload` can retain it.

Search the mounted superbundle catalogs as well as the level bundle. The installed helmet uses flags 64, 65, 65, 65. The first level references `2d0b2597c125ef9a075e35b8245aa467` in `Chunks1.toc`. The level bundle's own chunk list omits it. The decoded chunk contains 86,512 vertex bytes followed by 23,760 index bytes, 110,272 bytes in total.

### Subset record

| Offset | Storage | Meaning |
|---:|---|---|
| 0, 8 | ptr each | Zero runtime declarations and material-name string |
| 16, 20 | u32 each | Material slot and primitive count |
| 24, 28, 32 | u32 each | First index in elements, first vertex in bytes, vertex count |
| 36–39 | u8 each | Vertex stride, primitive type, skinning method, palette count |
| 40 | ptr | Palette of u16 render indices, null for a plain rigid draw |
| 48 | 76 bytes | Geometry declaration |
| 124 | six f32 | World-size ratios for texture coordinate sets |

Assign every visible subset to a draw category. The engine iterates category lists, so a subset absent from all lists never draws.

Use triangle list type 3. Within a level, group triangles by material, draw category, declaration and skinning method. Split a group if its palette would overflow. Different materials can share a vertex declaration. Store subset positions as byte indices in each category and preserve transparent draw order.

`MeshRenderer::drawSubset` applies the vertex byte offset at binding time. Index values start again at zero for each subset.

In `sub_tunnel_stairs_05_Mesh_lod0` the first draw has eight vertices of stride 48 and four triangles. The next starts at index 12 and vertex byte 384. Its indices span 0–161 for 162 vertices.

The depth subset starts at index 384 and vertex byte 11136. Its separate 104 vertices use stride 16. The opaque category actually contains `[3,2,1,0]` and the depth category `[4]`.

## Build the vertex and index buffers

1. Triangulate the evaluated mesh using corner indices. Read split normals, tangent frames, texture coordinates (UVs), colors and point weights at their correct domains. Assign the material and part before splitting corners.
2. Reject zero-area geometry after quantization. Diagnose a degenerate primary UV triangle when the shader needs normal mapping.
3. Apply the shared basis and unit conversion. Pick the declaration from a compatible material and shader solution. Pack each complete corner into that format first.
4. Deduplicate identical packed records within the subset, including skin and part information. This preserves hard edges, mirrored tangent seams and UV seams. Use deterministic first occurrence order.
5. Build local triangles. Choose one index width for the entire level based on its largest local index. Use 16-bit through 65535.
6. If the selected shader or tooling requires 16-bit, split at triangle boundaries and start a fresh vertex dictionary and palette. Otherwise use 32-bit for a larger local index.
7. Concatenate all subset vertex blocks in order and all subset index blocks in the same order. Keep byte and element cursors separate.

Before submitting a subset, verify both ranges.

- Vertex bytes must satisfy `vertexOffset + vertexCount*stride <= vertexDataSize`.
- Index bytes must satisfy `(startIndex + 3*primitiveCount)*indexWidth <= indexDataSize`.
- Every local index must be smaller than its subset's vertex count.

### Build a depth-only subset

Where a depth-only draw is required, derive a second subset from eligible opaque triangles. Deduplicate using its reduced attributes. Retain the skin weights or part channel.

A cutout that samples opacity needs a matching depth solution with the required texture coordinates. Never automatically turn a cutout into a solid depth silhouette.

### Encode the vertex declaration

Reserve room for the elements that `Mesh::fixupSubset` appends at runtime. Ordinary draws need three extra slots, leaving 13 base elements. Stream instancing needs five, leaving 11. Do not append the instance data yourself.

Follow the fixed `RenderTypes` layout.

| Byte offset | Contents |
| --- | --- |
| 0 | Sixteen four-byte entries `usage, format, offset, streamIndex`. Fill unused slots with `00 00 ff 00`. |
| 64 | Four pairs `stride, classification`. Use per-vertex stream zero, classification zero and clear unused streams. |
| 72 | Active element count, active stream count and two zeros. |

Use the `VertexTypes` schema for numeric codes. These profiles are decoded directly from installed records.

The numbers in each entry are usage, format and byte offset. All use stream zero. Half denotes a 16-bit floating-point component. Fill unused stride bytes with zeros.

| Profile | Stride | Entries in order |
|---|---:|---|
| Bottle rigid | 32 | position 1/7/0, binormal sign 9/5/6, normal 6/8/8, tangent 7/8/16, UV0 33/6/24, UV1 34/6/28 |
| Helmet skinned | 48 | position 1/7/0, sign 9/5/6, indices 2/12/8, weights 4/13/12, color 30/13/16, normal 6/8/20, tangent 7/8/28, UV0 33/6/36, UV1 34/6/40 |
| Movable dumpster | 32 | position 1/7/0, sign 9/5/6, normal 6/8/8, tangent 7/8/16, UV0 33/6/24, part indices 2/12/28 |
| Depth rigid | 16 | position 1/8/0 |
| Depth composite | 16 | position 1/8/0, part indices 2/12/8 |
| Depth skinned | 16 | position 1/8/0, indices 2/12/8, weights 4/13/12 |

Formats 5, 6, 7 and 8 store one through four half components. Format 12 stores four unsigned bytes, 13 four unsigned bytes normalized to [0,1].

Preserve material-specific color and UV meanings. The stair material additionally uses usage 41 at byte 32 for radiosity. Avoid synthesizing baked illumination from arbitrary UVs. Pick a dynamic permutation for new unbaked work.

### Implementation in Blender and Rime

For a skinned model evaluate a temporary copy with the deforming armature modifier disabled. Use the same modifier settings and rest shape for the entire export. Reject a downstream modifier that depends on posed positions unless the artist first bakes an equivalent rest mesh.

Retain the object's vertex group order when copying it. Obtain the evaluated object from the dependency graph and use `to_mesh(preserve_all_data_layers=True, depsgraph=depsgraph)`. Release the temporary mesh with `to_mesh_clear()` on that same evaluated object in a finally block.

```text
mesh.calc_loop_triangles()
for tri in mesh.loop_triangles
    face = mesh.polygons[tri.polygon_index]
    slot = materialTable[object.material_slots[face.material_index].material]
    part = resolvePart(object, face)
    for i in windingOrder(tri.loops, determinant)
        p = mesh.loops[i].vertex_index
        position = mesh.vertices[p].co
        normal = mesh.corner_normals[i].vector
        uv = mesh.uv_layers[slot.primaryUV].data[i].uv
        colorIndex = i for a corner attribute, p for a point attribute
        weights = map each mesh.vertices[p].groups entry through object.vertex_groups
        append the converted corner to this triangle
```

Only fetch attributes in the selected declaration. Resolve a group by its exported bone name and ignore groups explicitly excluded from deformation. An unknown deform group is an export error.

Store the source face and object beside each triangle until packing succeeds. For flat shading, duplicated source positions can have different corner normals. Keep them distinct through tangent generation.

#### Populate the Rime records

1. Create a `MeshSubsetModel` per draw. Use `MeshPrimitive.TriangleList`, one per-vertex stream and the active elements in declaration order. Convert numeric codes through the engine enum mapping.
2. `MeshLodModel.IndexSize` takes 2 or 4 **bytes**, while the file stores an enum. Give `CategorySubsetIndices` four arrays even if some are empty.
3. Put the complete aligned E region in `MeshSetModel.EmbeddedData`. The codec derives `BoneOrPartCount` from `Bones.Length` or `PartTransforms.Length`.

A `BoneIndices` value of null omits the pointer. A present array must have exactly `BoneCount` elements.

#### Check a rigid corner

For a byte check, take a rigid corner at (1,0,0) with sign −1, normal (0,0,1), tangent (−1,0,0), first UV (1,0) and second UV (0,0). The bottle profile packs little-endian half values in the order `3e e 4e 4e 2e 2e`.

With both vector w values set to one the bytes are `003c0000000000bc00000000003c003c00bc00000000003c003c000000000000`.

Use round-to-nearest half conversion. Reject a nonfinite result and identify the source attribute.

### Tangent convention and texture streaming

For the initial rigid profile calculate the tangent from **final stored UVs**. If the source uses Blender's lower-left convention and the selected game texture uses the opposite origin, convert V to `1−V` before this step.

Preserve imported UVs when writing an unchanged mesh. Compute smoothed corner frames only across compatible edges.

```text
e1 = p1 - p0
e2 = p2 - p0
d1 = uv1 - uv0
d2 = uv2 - uv0
det = d1.x*d2.y - d1.y*d2.x
du = (e1*d2.y - e2*d1.y) / det
dv = (e2*d1.x - e1*d2.x) / det
T = -normalize(du - N*dot(du,N))
sign = signOf(dot(cross(N,T),dv))
```

This is an inferred convention. In all 62 triangles of the installed bottle the first corner's stored tangent opposed increasing U and `sign * cross(N,T)` agreed with increasing V.

The first stored position is approximately `(-0.06433,0.01675,0.05786)`. Its sign, normal w and tangent w are all 1. The sign varies across the mesh.

Use unit w for normal and tangent in this profile. Check a mirrored island with an asymmetric normal texture in game. Do not assume the same convention for every material.

### Estimate texture streaming ratios

Preserve the ratios if geometry and UVs have not changed. `MeshStreamingManager::calcMeshStreamableTextureWorldSize2` multiplies each relevant ratio by the shader's texture factor. This tells us how the runtime uses each value. The original offline calculation remains unknown.

For new UVs, try `sqrt(sum(worldTriangleArea)/sum(absoluteUvTriangleArea))` over nondegenerate mapped triangles. Set unused channels to 1. Check mip selection as the camera moves. The estimate gives 0.540272 for the bottle's first ratio. The stored value is 0.594248.

### Declaration identity

Hash all 76 bytes including unused slots with `Fletcher`.

1. Starting from zero read big-endian unsigned 16-bit words.
2. Add each word to A and then A to B.
3. Fold each sum by adding high and low 16-bit halves, then fold once more.
4. Return `(A << 16) | B`.

`Mesh` formats this as the hexadecimal suffix of `Mesh/Standard/` and creates other declarations for instancing. The bottle yields `0xc83353e0` and the first helmet draw `0x56576ebb`.

Rime `MeshSetCodec.DeclarationHash` uses the same even-length calculation. Its `Utils.Fletcher32` handles a trailing odd byte differently, which does not affect a 76-byte declaration.

`GeometryDeclarationDesc` can retain unused slots directly, while `MeshSetCodec.DecodeSubset` only copies the active entries. Check the rebuilt hash on imported declarations with noncanonical padding. Use the lower-level representation to preserve such slots when necessary.

## Skinning

Keep the level's render bone indices separate from the local palette indices stored in vertices. Build the render index table from [the render skeleton](animation-rig.md). For each new level, take the sorted unique union of its subsets' render indices and store them as u32 values. In the parallel u32 short-name array, store the hash of each lowercased bone name.

The first helmet entries match Rime's `veniceantske01` export.

| Render index | Bone | Name hash |
| --- | --- | --- |
| 8 | `LeftShoulder` | 990875232 |
| 44 | `Neck1` | 180581399 |
| 45 | `Head` | 2087804397 |

The subset palette is a different order. `compactBoneTransforms` reads each u16 value directly as a source render index and copies three vectors into a compact array.

The first helmet palette starts 49, 75, 120, 8, 45. A vertex index of 4 therefore selects render bone 45. The first sampled vertex stores indices `04 04 04 04` and weights `00 00 00 ff`.

### Match the declaration and skinning method

The `ShaderTypes` schema defines linear 1, 2, 4 and 8, and dual quaternion 4 as method 10. The byte named `bonesPerVertex` is passed to the shader as a method.

Use linear four for the documented skinned profile. For eight weights require both index and weight pairs and a compatible shader.

Reject unweighted deform vertices. Report weight loss before truncating to the chosen method.

### Build the subset palette

Gather each triangle's used render bones. If adding it exceeds the subset limit, finish the previous subset and start a new one.

Use 60 bones as the conservative linear palette limit. `ShaderState` lists 180 bone vector constants and the maximum skinned subset observed in the sampled level was 60. A byte count alone does not establish shader capacity.
1. Assign contiguous local palette indices in deterministic order.
2. Normalize nonnegative influences, multiply by 255, floor each and distribute the remaining units by largest fractional remainder with a stable tie break.
3. Sort weight/index pairs together, smallest to largest for the sampled four-byte layout.
4. Pad unused lanes with a valid index and zero weight.
5. Require an exact sum of 255 and in-range indices even in unused lanes. Repeat the same process for depth geometry.

### Check the packed weights

For example, palette entries [8,45,49] with respective influences [0.1,0.2,0.7] give [25.5,51,178.5] before rounding. Flooring gives a sum of 254.

Break the tie in favor of the smaller palette index, then pad on the left. Write indices `00 00 01 02` and weights `00 1a 33 b2`.

This is a proposed deterministic encoding. Compare deformation after decoding the actual stored weights.

## Composite parts

Use the part index as the vertex selector. Split corners on part boundaries. A triangle belongs to one rigid part. Keep the same numbering across levels and visible, depth and physics data.

Use a dense identity palette for the basic profile and replicate the index in all four bytes of usage 2.

Store one bounding box per part as minimum and maximum four-float vectors, one `LinearTransform` per part and 24 bytes of mask per subset. Set bit `part % 8` in byte `part / 8` using integer division. Clear all unused bits.

### Choose the transform space

For a stationary composite bake vertices into model space and use identity part transforms. `MeshRenderer::drawComposite` uses one enable vector per part and skips a subset when its 192-bit mask has no overlap with enabled parts.

For a movable composite set mask 32 on the set, transform each vertex into its part's local pivot space, calculate bounds there and store the pivot-to-model transform. `CompositeMeshEntityRenderer` composes that with the entity transform, or writes zero vectors for disabled parts.

This path uploads all part transforms together. Splitting a subset alone cannot reduce that count. Enforce the mask width and the selected shader's capacity, using 60 as the initial movable limit pending other permutations.

`RimeWriter.Write(Matrix4x4)` emits rows in order. Put the three game basis vectors and translation into successive rows, transposing the Blender column representation. Preserve the observed zero fourth lanes.

Compare the part transforms with these installed examples.

- The installed movable `objects/dumpster_01/dumpster_01_mp_cluster_yellow_mesh` has seven parts, palette 0–6, mask beginning `7f` for both draws and first pivot approximately `(0.01989,1.42949,0.41085)`.
- The stationary `objects/ventceiling_01/ventceiling_01_mesh` has two parts, identity first transform and masks beginning `03`.

Follow [destruction](destruction.md) to connect those indices to simulation.

## Worked binary layout

The following offsets are calculated from Rime's placement algorithm, not a game-tested new asset.

For a minimal new triangle use the bottle declaration, one opaque subset named `Canvas`, no bones, one embedded base level and the example banner path. This exercises the writer without requiring a second depth material. Use a compatible material that permits this draw list.

1. Reserve header at 0, rigid level at 112 and subset at 272. Align to 16. Write `Canvas` at 432, `Mesh:models/banner/banner_Mesh_lod0` at 439 and `models/banner/banner_Mesh` at 475.

   The full and short level name pointers target 444 and 458. The set short name points to 489. Set and level hashes are `0x812623b5` and `0x6e474a5d`.
2. At 512 write the opaque index byte zero. Point empty queues to 513 with count zero. Align to 528.

   For the bottle's empty edge convention set `HasEmbeddedEdgeData=true` and edge size zero. The pointer targets 528. End the layout image there.
3. Write three 32-byte vertices at 528 and three u16 indices at 624. Record vertex size 96, index size 6 and auxiliary offset zero. Pad the embedded region to 112 bytes. Start relocations at 640.
4. Write u32 field offsets `120,280,132,144,156,168,216,224,232,240,48,88,96`. The payload ends at 692. Supply metadata `10020000700000003400000070009400` separately.

   This list uses the same pointer fields as the installed bottle. No field points to a file address outside the layout except its unused edge endpoint.

### Check alignment against the installed bottle

For comparison the installed bottle has C=624, E=2720 and R=52. Its 73 vertices occupy 2336 bytes and 62 triangles occupy 372 bytes. Indices start at 2960.

The final index ends before 12 padding bytes and the relocation list starts at 3344. The complete payload is 3396 bytes. These observations distinguish alignment from geometry counts.

## Register and check

Rime's `MeshVariationDeriver` searches existing entries. An entirely new mesh needs its own entry and registry reference. See [shader editing](shaders-and-materials.md).

1. Write one `MeshMaterial` instance per slot. Set `MeshAsset.Materials` to the ordered instance references.
2. Create a `MeshVariationDatabaseEntry` for the mesh and default variation hash zero. Its `Materials` array follows the same slot order with the matching material, optional variation and texture bindings.
3. Check slot order before adding redirects. `MeshVariationManager::onDatabaseLoading` indexes this array directly. Redirect entries require the base entry to exist first.

The bottle's partition has `ShaderInstance=null` and a populated inline `Shader` with its shader asset reference and parameter arrays.

### Verify the packaged model

1. Before packaging, read the emitted cookie and relocation offsets independently. Resolve every subset range and reconstruct world-space vertices in the bind pose.
2. Remount the package. Compare the selected shader, declaration hash, material and every chunk.
3. In game, inspect near and far levels, depth and shadows, transparent order, mirrored UVs and streamed reload. Check a bent joint and a disabled composite part where applicable.
4. Compare a physics query with the displayed pivot before and after the part moves.
