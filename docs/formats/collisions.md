# Ordinary Havok collision resources

Export the collision as a native `HavokPhysicsData` resource (type `0x91043F65`) and link it to the entity in the Frostbite object partition (EBX). The resource contains shapes. The entity supplies the rigid body settings. For a fixed box the entire Havok object graph can be a root container, a physics container and one box. Neither a serialized world nor a serialized rigid body belongs in this case.

Use the Blender and Rime export contract for staging and bundling. This chapter covers ordinary entities. A ragdoll needs bodies and joints. A breakable assembly needs additional destruction data. A static model group uses subparts and a different entity factory path. Do not convert any of these into a set of ordinary collision roots on import.

## Author a fixed model

Select the visible meshes and create an asset. In **Game Asset**, enable **Collider** on a visible part. For a separate proxy, include its mesh in the asset, enable **Collision only** on the proxy and choose **Attached part**. A single visible part is selected automatically. The proxy contributes no render geometry. Several proxies may target one part.

The add-on evaluates modifiers at rest and expresses each proxy in the anchor's coordinate system in metres. It sends a `colliders` array with the part identifier, `min`, `max` and `kind` for each fitted shape. An absent kind means box. `CollisionBuilder` in Rime's `RimeLib.Havok.Frostbite2_0` uses these rules.

| Shape | Export |
|---|---|
| Box | Centre halfway between the bounds. Half extents equal half the size. |
| Sphere | Centre at the same point. Radius equals the smallest half extent. |
| Cylinder | Axis along the longest side. Use the smaller of the remaining half extents as radius. |
| Capsule | Same axis and radius as a cylinder. Shorten the segment by one radius at each end. Equal endpoints produce a sphere. |
| Convex Hull | Blender builds a hull from the transformed vertices. Send flat `vertices` triples and `planes` quadruples. The last plane value is the negative dot product of its outward unit normal and a face vertex. |
| Triangle Mesh | Send flat `vertices` triples and triangle `indices`. Reverse mirrored triangles. Rime drops degenerate faces and compacts vertex numbers. A flat surface is valid here. |

Use **Convex Hull** for an oblique object when an axis-aligned box would extend too far. Use **Triangle Mesh** for a fixed concave surface. The writer rejects triangle surfaces on connected breakable parts. Assigning a bone switches to the [bone capsule path](ragdolls.md).

The fixed model writer combines these leaves under one collision root, one part and the default physical material. It emits both pointer widths with `HavokPhysicsData.CreateSinglePart`. The sections below also describe multiple independently movable bodies, separate physical materials and replacement of installed shapes. These features require more controls than the fixed model exporter provides.

MapEditor's collision overlay draws the fitted primitives in the game with `DebugRenderer`. Convex proxies carry an extra `edges` array of zero-based vertex pairs for display. Blender omits edges between coplanar faces. A triangle surface shows its bounds. No render mesh is needed in the overlay. On breakable assets Rime includes the implicit boxes and the client skips disabled parts using `physicsEntityBase:IsPartEnabled(index)`. The support view highlights fixed pieces in green.

## Blender input and indices

Let the artist add a collision root to the asset collection, choose a role and select objects under it. A useful default is one collision root, one part and the selected object's fitted box. Provide explicit box, sphere, capsule, cylinder, convex hull and triangle mesh choices. Preview the actual fitted shape, including its radius. Use evaluated geometry without changing the source. Store each shape's part key and physical material key separately from its visual material. Allow the artist to assign physical materials by face for a triangle mesh. Split its staging records by part and material while retaining the original triangle order within each record. Report an unassigned face by object and polygon.

Use metres and the same anchor and basis as the render model. Apply the conversion in blender-export.md once. A point already expressed relative to the anchor in game coordinates needs identity placement. Supply the actual object-to-anchor placement only for local points. Reverse the second and third triangle indices if the full point transform has negative determinant. Apply any scale or shear to geometry before reducing the remaining placement to rotation and translation. Convert a sheared box or nonuniformly scaled sphere to a hull if the user approves an approximation. Rime's largest-axis factor for round shapes can expand collision outside the model. Show the result explicitly if using that fit.

Resolve keys before building Havok objects.

- Assign dense parts in the asset's shared part order. A part can have several collision leaves. Put the part index in each convex leaf's `UserData`, its placement wrapper, and each triangle's `m_userData`. The ray collectors in `HavokRayCollectors` mask this field with `0x7FFFFFFF` for the hit part.
- Assign roots consecutively in the same order as `PhysicsEntityData.RigidBodies`. A root's ordinal selects a shape in `HavokPhysicsContainer.m_shapes`. Its rigid body type assigns that shape to an engine role. With collision and raycast only, the root ordinals are 0 and 1 while the role values are 0 and 3. Rime's `hkpCollisionShape.Root` takes the ordinal. A gap causes `HkPhysicsBuilder.Build` to try to build an empty root.
- Build one resource-wide table of physical material words and assign a local slot to each distinct word. For each part choose the fallback slot used by its non-triangle shapes. For each triangle record its actual slot independently. A Havok shape key selects a child of a collection. It does not select a part or a material.

For new assets start at scale 1. Keep part-local bounds in unscaled metres. Bake object transforms into the points or primitive placement for the chosen root. If the project needs scaled variants, generate the same role and part order at each uniform scale, with a matching `HavokAsset.Scale` and header scale. Scale the geometry, radii and positions used to build the variant. Keep the unscaled part boxes. `PhysicsEntity::computeScaledPartBoundingBox` multiplies them by the header scale. Compare the projected bounds with the render variant before packaging.

## Entity and rigid bodies

Follow the `PhysicsAssets`, `PhysicsEntityData` and `PhysicsTypes` schemas. For an ordinary static model create these instances in its partition using the reference encoding in the export contract.

1. Set `StaticModelEntityData.Mesh` to the render asset. Set `PhysicsData` to a `PhysicsEntityData` instance. Keep the model's part components and `PhysicsPartInfos` in sync. Each physics part needs the intended `PartComponentIndex` and `HealthStateIndex`. A one-part model with the first component and first health state uses zero for both.
2. Create a `HavokAsset` named with the resource path, for example `Models/Banner/Banner_Physics_0_Win32`. Use the same path under the bundle's lowercase resource key. Set `ExternalAssets` empty for the self-contained graph described here. Connect it through `PhysicsEntityData.Asset` with empty `ScaledAssets`, or put all variants, including scale 1, in `ScaledAssets`. `PhysicsUtils::findScaledHavokAsset` chooses the nearest listed scale when the list is nonempty. It uses `Asset` when the list is empty.
3. Create one `RigidBodyData` per root. Set `RigidBodies` to their references in shape order. Keep the entity's override fields at schema defaults unless specifically needed. For the ordinary fixed model leave `MovableParts` and `EncapsulatePartsInLists` false, `FloatPhysics` null and both constraint lists empty.
4. Set `RigidBodyType` on each record. `HavokUtils::getRootShapes` assigns a five-entry array by this value. Require one `RBTypeCollision` (0) and no duplicates. `RBTypeCharacter` (2) creates a separate character collision body. `RBTypeRaycast` (3) supplies an optional hit shape. Preserve `RBTypeDetail` (1) and `RBTypeGroup` (4) where their consumers require them. The ordinary `HavokEntityFactory::createPhysicsEntity` uses role 3 or falls back to 0 for part setup. Adding a detail root alone does not select it for that path.
5. For a fixed body choose `RigidBodyMotionType_Fixed`, mass 0, friction 0.5, restitution 0.4, both damping values −1 and unit `InertiaModifier`. Leave `QualityType` and `CollisionLayer` at their invalid defaults. These settings match Rime's exported `levels/mp_subway/objects/parkentrance/ped_05.json`. Its entity uses `ScaledAssets` with one entry and a null `Asset`. Its entity-level mass, restitution and friction are 1000010 in the JSON export. The schema defaults these fields to −1. Use the schema for new data and do not copy the JSON values into the rigid body.

For a moving body, use the appropriate owning dynamic entity and simulation mode. The motion field alone cannot change a static owner into a dynamic entity. Choose keyframed for externally driven movement or dynamic for simulation. Use closed convex volumes with positive mass for moving bodies. Keep a detailed concave triangle surface on the raycast root if needed. `HavokUtils` multiplies body mass by the supplied scale if the caller passes a negative mass override. Invalid motion chooses dynamic for positive resulting mass and fixed otherwise. Fixed, keyframed and dynamic select fixed, keyframed and box-inertia motion with fixed, keyframed and moving quality respectively. Nonnegative damping overrides the Havok default. For nonfixed bodies the engine computes volume mass properties, takes the diagonal inertia terms and multiplies each by its corresponding inertia modifier. Author the body properties and geometry. Let the engine calculate inertia and centre of mass.

A parent joint is a separate export case. `HavokEntityFactory::setupConstraints` takes actual constraint instances from the native physics container and binds them to the new body and a parent or the fixed world body. A partition `RigidBodyConstraintData` entry alone cannot create one. Preserve an existing constrained resource unchanged until the required joint and instance classes have writers. Rime's ordinary `HkClasses` registry lacks those instances. Do not silently drop them when editing a model.

## Primitive records

The paths below use Rime's `RimeLib.Havok.Frostbite2_0` directory. Feed `Packfile/HkPhysicsBuilder.cs` the collected leaves after the corrections described below. `Packfile/HkShapes.cs` implements the native shapes. In the following recipes a vector occupies four little-endian 32-bit floats at a 16-byte boundary. Use zero in the fourth component unless a field explicitly uses it. Store vectors as columns for a transform.

- **Box.** In an orthogonal local frame project the vertices onto each axis and find component minima and maxima. The centre is `(min + max) / 2` and half sizes are `(max - min) / 2`. Supply the centre through placement. Havok adds the convex radius outside the core. For a requested outer fit subtract the radius from each half size and require positive core dimensions. A zero radius keeps a sharp fit. Supply the core values in `HalfExtents`, with the smallest component in w. Rime multiplies by absolute placement scale, so pass unit scale if already fitted in metres.
- **Sphere.** Store the centre in placement and the distance from the centre to the most distant fitted point in `Radius`, or use the artist's radius. The native sphere consists of the convex base and three zero words.
- **Capsule.** Store the two centres of the end spheres in `VertexA` and `VertexB`, with their common radius in both w lanes and in the convex base. If the inputs are outer tips, inset them along the axis by the radius. Coincident centres give a sphere. Rime applies placement to both endpoints.
- **Cylinder.** Use cap centres for the endpoints. Store the cylinder radius in `CylinderRadius` and endpoint w, with a separate convex radius outside the core. Use `CylinderBaseRadiusFactorForHeightFieldCollisions = 0.8` as in Rime. Normalize the endpoint difference to get axis d. Choose unit X unless `abs(d.x) >= 0.9`, then use unit Y. Write `normalize(cross(d, chosen))` as `Perpendicular1` and `cross(d, Perpendicular1)` as `Perpendicular2`. Reject coincident endpoints.
- **Placement.** For a centred box or sphere at identity use the primitive directly. Add `hkpConvexTranslateShape` for translation alone or `hkpConvexTransformShape` for rotation and translation. Copy the child's part and radius. The wrapper's single-shape container has a zero virtual pointer, a reference to the child and an integer child size, initially zero. Follow with translation or the three unit rotation columns and translation. Endpoints, hulls and mesh points already transformed to root space need no wrapper.

## Convex hulls

Compute a hull from the selected points in Blender using `bmesh.ops.convex_hull` on a temporary mesh. Use the resulting boundary vertices and polygon loops only. Reject a flat or zero-volume result. Display this geometry so that the artist can see filled recesses. For a concave moving object allow several artist-authored hull objects under the same part.

1. Bake the point transform first and merge duplicate points. Assign each surviving hull vertex one dense index. Pick an interior point by averaging the hull vertices. For each polygon take a noncollinear triple a,b,c and compute `n = normalize(cross(b-a, c-a))`. Reverse its loop and negate n if `dot(n, interior-a) > 0`. Store the plane `(n, -dot(n,a))`. Every vertex must lie on or inside every outward plane within the geometry tolerance used for the hull.
2. Combine adjacent coplanar faces. Remove their shared interior edges and follow the remaining directed edges around the boundary. Keep one outward plane per merged face. If transforming an existing plane, transform a point on it with the point transform, transform its normal by inverse transpose and normalize, then recompute w. Pass identity placement for a hull already in root space.
3. Set `AabbHalfExtents` and `AabbCenter` from the hull's axis-aligned bounding box (AABB). For an exact polyhedral fit use zero convex radius. A nonzero radius expands the support surface. Include that expansion in the parent and part bounds.
4. Set `VertexCount` to the true count. Pack groups of four vertices into `RotatedVertices` as three vectors `(x0,x1,x2,x3)`, `(y0,y1,y2,y3)`, `(z0,z1,z2,z3)`. Repeat the last vertex to complete a partial group. Then write the true count field, the array of plane vectors and the optional connectivity reference in the order specified by `HkpConvexVerticesShape.Write`.
5. Rime's builder leaves connectivity null. To preserve topology for consumers that need faces, connect a `HkpConvexVerticesConnectivity` object. Write `VertexIndices` as all outward face loops concatenated in plane order, with 16-bit vertex indices. Write one unsigned byte per face in `VerticesPerFace`. Their sum must equal the length of the index array. Preserve imported connectivity when the hull is unchanged. Recompute it when vertices or plane order change. Split an oversized hull into separate authorable pieces if indices or face counts do not fit their fields.

## Compounds and part lookup

Use one shape directly for a simple root. For several children build a `hkpListShape`. Each child record contains an object reference, unsigned 32-bit filter word, signed 32-bit shape size and signed 32-bit child count, padded to the next 16-byte boundary. Use zeros for these three numeric fields in a new unfiltered list. Write list flags and disabled count as zero 16-bit values. Store the union of placed child bounds, with the largest direct convex radius in half-extents w and 1 in centre w. Set all eight 32-bit enabled words to `0xFFFFFFFF`. A bit for child i is `1 << (i & 31)` in word `i >> 5`. Rime uses a plain list through four children and puts a Memory Optimized Partial Polytope (MOPP) tree around larger lists. The threshold is a builder choice. The tree accelerates queries and returns a child key.

For independently addressed parts build one top-level child per part in **part order**. Group multiple leaves of the same part inside a child list and assign its part number. Set the same part on all descendant leaves. Use `0xFFFFFFFF` for an unassigned aggregate, as in Rime. `HavokEntityFactory::initParts` assigns child i to part i only if list count equals part count. Otherwise it assigns the entire list to each part. In the ordinary factory a tree over a list is unwrapped before this check. A tree over a mesh remains a tree and reaches the single-shape case. Keep a single merged mesh root for one part or use a list of per-part roots when independent shape access matters.

Rime's default `Root` puts grouped mesh leaves before convex leaves, merges all-mesh inputs, and can reorganize lists above 256 children. For indexed parts call `BuildRoot` separately per part, then assemble the outer list in the required order with `PlainList` and its optional tree. Expose that operation in the same builder. Subdivide large collections **inside** a part. Do not insert another top-level grouping that changes the part lookup. For more independently switchable children than the enabled mask holds, split the ordinary model into entities or use the game's dedicated group path. Keep the shared part map when splitting.

The loose-part creation path in `HavokEntityFactory` treats `EncapsulatePartsInLists` specially. With it set, the engine indexes the collision list directly. Otherwise it can search children by user data and remove the part translation from a placement wrapper. Use zero translations or an empty array for an ordinary fixed object with no pivot offsets. Supply all part translations in part order when using the offset path. Keep the part-local box relative to that pivot and avoid applying the offset again to already local geometry.

## Triangle surfaces

For a new fixed triangle surface use `hkpCompressedMeshShape` with its big-vertex and big-triangle arrays. Despite the class name these arrays take full-precision points. This avoids a new strip builder, chunk quantizer and welding pass. The cost is a larger resource. The relevant runtime class is `hkpCompressedMeshShape`. The loader accepts an empty chunk array. `getNextKey`, `getBigTriangle`, `getChildShape` and `getMaterialInfo` all handle the big-triangle case.

Triangulate the evaluated faces, transform all points, remove degenerate triangles and compact the surviving vertices before assigning keys. Match Havok's `hkpTriangleUtil::isDegenerate` and `hkDefaultTriangleDegeneracyTolerance` when deciding which triangles can participate. Pass a multiple of three indices and check each against the original vertex count before concatenation. For each leaf append its positions to `BigVertices` as four-float vectors. Add the previous vertex count to all three indices of every triangle. Use the same part and local material slot for all triangles of that leaf. Never truncate an index to fit.

Set the following fields in the order used by `HkpCompressedMeshShape.Write`.

- Shape user data `0xFFFFFFFF` for the whole unassigned mesh, collection type 6, bits per index 17, bits per winding index 18, winding index mask `0x3FFFF`, index mask `0x1FFFF`. Use a zero surface radius for an exact static surface, welding type 6 (none) and material type 1. This material type selects a chunk convention. Big triangles return their own material regardless of the chunk convention.
- Empty `Materials`, `Materials16`, `Materials8` and `Transforms`. Then `BigVertices` and `BigTriangles`, followed by empty `Chunks` and `ConvexPieces`. Set `Error` to 0.001 as in Rime. The big vertices bypass quantization.
- Store the placed bounds in `BoundsMin` and `BoundsMax`. The engine uses these bounds directly with query tolerance. Include any requested skin in the bounds supplied to both this shape and the tree. Leave the default filter at zero for the unfiltered case, runtime-only mesh material pointer null, material stride 4, material count zero and named material array empty. The engine's physical material table is outside this shape.

For each big triangle use the following byte offsets from the start of the element. P is the packfile pointer width. The part is an integer of width P. It has no fixup.

| Member | P = 4 | P = 8 | Encoding |
|---|---:|---:|---|
| a, b, c | 0, 2, 4 | 0, 2, 4 | Three unsigned 16-bit indices |
| padding | 6 | 6 | Two zero bytes |
| user data | 8 | 8 | Part index |
| material | 12 | 16 | Unsigned 32-bit local slot |
| welding info | 16 | 20 | Unsigned 16-bit zero |
| transform index | 18 | 22 | Unsigned 16-bit `0xFFFF` for baked geometry |
| stride | 20 | 24 | Bytes per element |

For these settings a big triangle's key is its zero-based position in `BigTriangles`. The chunk number `key >> 18` is zero and `key & 0x1FFFF` must reproduce the index. Keep at most 131072 triangles and, with Rime's existing guard, 65535 vertices per mesh. Start another mesh before adding a face that exceeds either bound. Rebuild local vertices and keys for each mesh. Multiple mesh roots under a list change how ray material lookup works. Preserve per-face hits by using a direct raycast tree over a single mesh or separate entities where needed.

### Rime triangle layout

Earlier versions of `Packfile/HkMeshShapes.cs` labelled the part at offset 8 as `Material` and read the low half of the real material as welding. The authoring branch now serializes a pointer-sized `UserData`, then `Material`, `WeldingInfo` and `TransformIndex`. `HkPhysicsBuilder.Mesh` accepts separate part and material values on the leaf. The fixed model exporter uses slot zero.

An installed example distinguishes the two fields. In base `Levels/MP_Subway/MP_Subway`, resource `levels/sp_paris/lobbysluice_001/lobbygate02_physics_0_win32` has lengths `208, 3376, 3872, 664`. The Win32 data section starts at packfile offset 464. Its compressed mesh at data offset 1328 points to triangles at data offset 1664. The first element at uncompressed resource offset 2336 is

```text
01 00 02 00 05 00 00 00 00 00 00 00 01 00 00 00 00 00 FF FF
```

The 64-bit element at resource offset 6128 has four more zero bytes in the user data field. Both layouts give indices 1, 2 and 5. The hit belongs to part 0, material slot 1. The part fallback slots in the same header are 2 and 3. Mapping every triangle to its part's fallback loses information.

For imported chunks earlier versions of the same Rime file called the final word a fixed trailer and read the user data as `MaterialInfo`. In the sampled Subway resources the two fields differ in 728 of 1226 chunks. The engine declares the following members after the offset vector and four arrays. Pointer-sized user data is at 64 or 80 for P of 4 or 8, then a 32-bit material at 68 or 88, then 16-bit reference and transform at 72 and 74 or 92 and 94. The element is padded to 16, a stride of 80 or 96. A final word of `0xFFFFFFFF` is two null references. `ConvexPiece` also has pointer-sized user data between the face-offset array and the reference pair.

The authoring branch now reads and writes these members in both widths. That covers packfile preservation. Rewriting each of the 358 sampled resources with compressed meshes gives identical object bytes in both widths, and chunk fields agree between widths. Preserve non-null references and their target arrays when copying a shape.

Rime's `HkShapeLeaves` decodes a compressed mesh as one mesh leaf. Big triangles come first over the big vertices. Each chunk then appends its own vertices and triangles. A vertex is the chunk offset plus `Error` times an unsigned 16-bit triplet. Each triangle gets its user data and material in the leaf's `Triangles` list, from the triangle for a big triangle and from the chunk otherwise. A strip of length L gives L - 2 triangles in the order of `Chunk::getNextIndex`, and the indices after the strips are read in triples. Winding 1 reverses the corners as `getChildShape` does. Degenerate triangles are skipped. The leaf stores no shape keys. The engine's key for zero-based chunk i, winding w and index-buffer start j is `((i + 1) << 18) | (w << 17) | j`, and skipped triangles are not renumbered. In the lobbygate02 resource above, key `0x40000` gives indices 2, 1, 3 and key `0x60001` gives 7, 3, 1.

Readback still refuses convex pieces, any mesh, big-triangle or chunk transform, chunk references, named materials, a default filter other than 0 and chunk material types other than 1. None occur in the sample. Four resources still fail for other classes: `hkpExtendedMeshShape`, `hkpStorageExtendedMeshShape` in mobileantenna_01, a five-array water header and `hkpBreakableConstraintData`. The writer emits no chunks. For replacement without topology changes copy unsupported shapes unchanged. For changed ordinary mesh geometry rebuild as big triangles within the limits above. Preserve the old part and material meanings, and update any consumer of changed shape keys.

## Build the query tree

A `hkpMoppBvTreeShape` points to the exact collection it indexes and a `hkpMoppCode` object. Build it after child order is final. Rime has the instruction encoder in `Mopp/MoppInstruction.cs` and a tree builder in `Mopp/MoppBuilder.cs`. The interpreter to match is in the Havok Mopp machine sources. In particular `hkpMoppLongRayVirtualMachine` uses floating point endpoints and clips against byte-sized planes.

Use one primitive per surviving triangle with key equal to its array index, or one per direct list child with key equal to its child index. For a triangle take the component minima and maxima of its three points. For a convex list child use the actual placed bounds including radius. A rotated box can be bounded by transforming its eight corners. Never use a part index in place of a key.

The following proposed policy keeps Rime's median split and avoids rounding a maximum inward. It needs no scale opcodes for a first implementation.

1. Find the union lower and upper corners. Let `extent = max(dx, dy, dz, 0.001)`, `margin = extent * 0.01`, `origin = lower - (margin, margin, margin)`, `scale = (2^24 - 1) / (extent + 2 * margin)`. Here the exponent means a power. Store origin xyz and scale in `Code.Offset` as four floats. Use **those stored floats** to calculate all planes. Set build type 1, built without chunk subdivision.
2. In each axis convert a bound x to `q = (x - origin) * scale / 65536`. Use `floor(q)` for a lower plane and `ceil(q)` for an upper plane. The margin leaves space at each end. If a rounded plane cannot fit 0 through 255, enlarge the margin and recompute the whole transform. If keeping Rime's optional rescale, compute q in the new cell before rounding. Choose a cell that still fits the outward-rounded planes.
3. For a single primitive emit double cuts X, Y, Z as bytes `26 lo hi`, `27 lo hi`, `28 lo hi` in hexadecimal. Append a terminal for its key. For keys below 32 the whole terminal is the byte `0x30 + key`. Otherwise use `0x50`, `0x51`, `0x52` or `0x53` for one, two, three or four key bytes respectively. All multi-byte instruction operands are **big-endian**. End here. No return or extra terminator follows a terminal.
4. Otherwise take the widest axis of the set. Sort stably by the sum of each primitive's minimum and maximum on that axis, breaking ties by key. Give the first `floor(count / 2)` entries to the left child and the rest to the right. Compute L as the greatest upper plane on the left and R as the least lower plane on the right. Overlaps are legal. Encode each subtree recursively, retaining the final byte length S of the left child.
5. For S through 255 emit `0x10 + axis, L, R, S` followed by left then right code. Axis numbers are X 0, Y 1, Z 2. Through 65535 emit `0x23 + axis, L, R, u16(0), u16(S)`. Both offsets are relative to the end of the split. For a larger left subtree use `0x23 + axis, L, R, u16(4), u16(0)`, then `0x07, u24(S)`, then left and right. The extra jump skips the left subtree from the end of the jump. Split the source collection before exceeding the 24-bit operand limit.
6. Write the encoded byte count as the code array size. Padding belongs outside that count. For the tree use the normal shape base, tree type zero, a code object reference, zero cached code pointer, zero cached size and a zero code-info vector. Follow `HkpMoppBvTreeShape.Write` for its four reserved pointer slots, single-shape container virtual pointer, child reference and zero child size. Resolve the references through the global fixups below.

Rime's `ToBox` rounds the upper coordinate up to a 24-bit integer. The old `Plane` then shifted away the fractional bits, which could move the upper plane inward. Its integer `MoppQuery` could still agree with its own builder. The long-ray interpreter multiplies by `scale / 65536` and compares continuous endpoints to the actual high plane. A ray parallel to the plane in the discarded fraction can miss. The authoring branch rounds upper planes outwards for double cuts and the left split maximum.

For example, one zero-radius triangle with points `(0,0,0)`, `(1,0,0)`, `(0,1,0)` gives origin `(-0.01,-0.01,-0.01)` and scale 16448250. The lower coordinate maps to about 2.510 and the upper x and y to about 253.490. The proposed unscaled code for key 0 is `26 02 FE 27 02 FE 28 02 03 30`. A z interval of `02 02` would exclude the triangle's own plane for a continuous query. This example specifies the proposed encoder. It is not a recorded game execution.

## Physical materials

`MaterialGridManager` indexes the active grid's `MaterialPairs` by the low 24 bits of the material word. The upper byte carries flags. Present the grid pair and its flags in the Blender picker using the mounted level. For a new asset use a selected pair and its known flags from that grid. On replacement preserve the complete word unless the author changes it. When moving a pair between grids, resolve its identity in the destination and replace the low bits. An unresolved index falls back to the default pair in the engine, which can hide export errors.

Deduplicate the selected words in stable order for new assets. Keep existing slots on replacement. Limit the ordinary table to 255 usable slots because `PhysicsEntity` stores the count in one byte. Append a final word equal to the bitwise OR of the usable words' upper bytes in their original positions, with low 24 bits clear. This construction is inferred from installed data. The loader reads bit `0x02000000` of the final word into runtime flags. `PhysicsEntity` uses the table count minus one as material count. A fallback or triangle must never select the final word.

`HavokRaycastUtils` and `PhysicsEntity::rayCast` implement two lookups. A direct tree over a compressed mesh can supply `getMaterialInfo(hitShapeKey)`. That is a local slot into `materialFlagsAndIndices`. If the result is `0xFFFFFFFF`, the engine uses `materialFlagsAndIndices[materialIndices[hitPart]]` for an in-range part and zero for an out-of-range part. An outer list can prevent per-triangle resolution on a path that sees only the outer shape. For a compound physical body with different surface materials on one part, give the raycast role its own direct mesh tree. Give each part a fallback even if all its visible faces have materials.

In base Subway data one entry per distinct resource name was compared. Among ordinary four-array headers with a nonempty part map, 725 had a final word matching the upper-byte OR, a distinct fallback slot count matching `materialCountUsed` and a maximum fallback slot matching `highestMaterialIndex`. The map count equalled part count. Four static model group resources had empty local boxes. Keep these special cases out of the ordinary writer.

## Frostbite resource bytes

Use little-endian fields. Let `align16(n) = (n + 15) & ~15`. Zero general padding. The bundle metadata consists of four unsigned 32-bit byte lengths H, X, Y, Z in that order. Write the following blocks consecutively with no metadata prefix.

| Start | Length | Contents |
|---|---:|---|
| 0 | H | LoadedData header and four array payloads |
| H | X | Native 32-bit Havok packfile |
| H + X | Y | Native 64-bit Havok packfile |
| H + X + Y | Z | External Havok fixups and Frostbite relocation offsets |

`HavokPhysicsData` uses the sizes in `prepareTurboBulk`. The Win32 path selects the first packfile and skips the second to get the fixups. Emit both native layouts for compatibility. `fixupTurboBulk` passes the first packfile's fixups to `hkNativePackfileUtils::loadInPlaceWithFixups` and the final relocation list to `fixupRelocDataPack`.

### LoadedData

At zero write unsigned 32-bit part count N. Each array descriptor below is a nonnegative 32-bit count followed immediately by an eight-byte resource-relative offset with zero high word. Do not align the offset separately. The descriptors occur at the same byte locations for both packfiles because there is one shared header.

| Count | Offset field | Array | Element |
|---:|---:|---|---|
| 4 | 8 | `partTranslations` | Four floats, count T = 0 or N |
| 16 | 20 | `localAabbs` | Min then max, each four floats, count N |
| 28 | 32 | `materialIndices` | One unsigned byte per part, count N |
| 40 | 44 | `materialFlagsAndIndices` | Unsigned 32-bit words, count K including the final flags word |

Write float scale at 52, distinct fallback slot count at byte 56 and greatest fallback slot at byte 57. Pad to 64. Use the same offsets for a replacement after recomputing counts. Water uses an additional descriptor in Rime. It is outside this header layout.

```text
partTranslationsOffset        = 64
localAabbsOffset              = 64 + align16(16 * T)
materialIndicesOffset         = localAabbsOffset + align16(32 * N)
materialFlagsAndIndicesOffset = materialIndicesOffset + align16(N)
H                             = materialFlagsAndIndicesOffset + align16(4 * K)
```

Even an empty translation array has offset 64. The next array can begin at the same address. This is how Rime distinguishes the ordinary layout when reading. Write the array bodies at these offsets, including alignment after the final word.

### Build both packfiles

Call `HkPackfile.Write(root, 4)` and `HkPackfile.Write(root, 8)` on the same logical objects. Recompute every member offset, stride and fixup for each width. The writer produces a packfile and its own external fixup bytes. The following layout describes that operation so the output can be checked independently of Rime.

Build a `hkRootLevelContainer` consisting solely of an array of named variants. Write one variant with three pointer slots for the strings `PhysicsContainer`, `HavokPhysicsContainer` and a reference to the `HavokPhysicsContainer` object. The latter starts with a referenced-object header and contains the shape-reference array followed by the constraint-reference array. The engine finds this object by class name. A nonempty reference array needs a local fixup to its element storage and a global fixup for each non-null object pointer inside that storage.

Use `HkWriter.WriteTree` to lay out the data section.

1. Begin each object at a 16-byte boundary. Remember its offset by object identity before traversing children. Write members base-first. Align integers and floats to their size, pointer-sized integers and pointers to P, vectors to 16. Pad each base to its largest alignment so far before writing derived fields. A referenced object starts with a zero virtual pointer, 16-bit memory flags and 16-bit reference count, both zero for new packfile-owned objects. A shape adds P-byte user data and a zero 32-bit runtime type. Its finish constructor supplies the live type. A convex shape adds float radius. A shape collection adds a zero container virtual pointer, a byte for disabled welding and a byte for collection type.
2. Write zero placeholders for all real pointers. Record object references as global fixups. Record array and string pointers as local fixups when their storage becomes known. Null pointers have no record. Runtime virtual pointers get no local or global fixup.
3. An `hkArray` consists of P-byte pointer, signed 32-bit count, unsigned 32-bit `0x80000000 | count` capacity and ownership flags. An empty array still has the high bit set. Write the object's fixed fields before any backing storage. Start its first data block on a 16-byte boundary. Write array elements consecutively at their own stride. Drain their queued string and array data before the next sibling block. A string is a nul-terminated byte sequence at the current position. Pad after it to 16. Pad completed array blocks to 16. The first variant string may follow its three pointer slots immediately.
4. Traverse the object's referenced children in member order, depth first, writing each once and reusing its recorded offset for later references. Keep the virtual fixups in object emission order. Let D be the length of all padded object bytes including backing storage. All offsets in this step start at the beginning of the data section.

The packfile starts with this 64-byte header.

| Offset | Fields |
|---:|---|
| 0 | Four 32-bit words `0x57E0E057, 0x10C0C010, 0, 8` for magic values, user tag and file version |
| 16 | Four bytes `P, 1, 0, 1` for the layout rules |
| 20 | Five 32-bit words for section count 3, contents section 2, root object offset, class-name section 0 and root name offset |
| 40 | The 14 bytes of `hk_2010.2.0-r1` followed by a zero byte and `0xFF` |
| 56 | 32-bit flags zero and signed 32-bit padding −1 |

At offsets 64, 112 and 160 write a 48-byte section header. Use a 19-byte zero-padded tag, a byte `0xFF` and seven signed 32-bit fields. They are absolute start in this packfile, local fixups, global fixups, virtual fixups, exports, imports and end. The first two fixup fields have special meanings with external fixups. The rows below specify them directly.

Build the class-name section beginning at packfile offset 208. Use `HkClasses.Reflection` in order (`hkClass`, `hkClassMember`, `hkClassEnum`, `hkClassEnumItem`), then each distinct object class at first occurrence. Write each class's 32-bit signature from `Packfile/HkObject.cs`, byte `0x09` and nul-terminated name. For example, root and physics container signatures are `0x2772C11E` and `0x71817D59`. Record the first character's offset **relative to this section**, five bytes past the entry start. The root name offset in the examples is 75. Pad the class section with `0xFF` to 16 and call the padded size C. Rime uses that byte to stop reading descriptors.

Let L be the padded local fixup size, F the combined local and global fixup size, V the padded virtual fixup size, and `E = D + V`. Use the following section headers.

| Tag | Start | Local | Global | Virtual | Exports | Imports | End |
|---|---:|---:|---:|---:|---:|---:|---:|
| `__classnames__` | 208 | 0 | 0 | C | C | C | C |
| `__types__` | 208 + C | 0 | 0 | 0 | 0 | 0 | 0 |
| `__data__` | 208 + C | F | L | D | E | E | E |

Append the data section at the declared position, with the virtual records immediately following the D object bytes. Each virtual record contains three signed 32-bit words `(objectOffset, 0, classNameOffset)`. Pad with `0xFF` to 16. Rime writes this triple as a 64-bit offset and a 32-bit key. This gives the same bytes here because the upper offset word and the class section index are both zero. The engine's finish registry uses the name at the indicated class section offset to initialize the native object. The complete packfile length is `208 + C + E`. Neither local nor global pointer records are part of that length.

### External fixups and relocations

Follow the external path in `hkNativePackfileUtils`. For each pointer width write these two runs into its own fixup buffer.

- Local pairs are signed 32-bit `(source, target)` offsets within the data section. The loader stores `dataBase + target` into the pointer at `dataBase + source`. Pad with `0xFF` to 16. Thus `L = align16(8 * pairCount)`.
- Global triples are signed 32-bit `(source, 2, target)` with destination section 2. Source identifies the pointer slot and target the referenced object's start in that section. Pad this run separately with `0xFF`. Thus `F = L + align16(12 * tripleCount)`. Padding produces a source of −1, which the reader skips.

The final resource block contains unsigned 32-bit F32 and F64 byte counts, buffer for P = 4, buffer for P = 8, then four unsigned 32-bit offsets `8, 20, 32, 44`. Thus `Z = 8 + F32 + F64 + 16`. These last offsets locate the **pointer fields in the Frostbite header**. There is no preceding count. `RelocData` adds the loaded header base to the stored relative pointer at each location. Never substitute the offsets of the array bodies.

## Worked resource and Rime integration

In the installed base Subway bundle `levels/mp_subway/objects/parkentrance/ped_05_physics_0_win32` is 19208 bytes uncompressed. Its metadata is `80000000701e00008025000098060000`. It gives H = 128, X = 7792, Y = 9600 and Z = 1688. The 64-bit packfile starts at 7920. The external block begins at 17520 and declares 832 bytes for each fixup buffer. The second buffer starts at 18360. Header relocations begin at 19192.

The header has one part, no translations at 64, one box at 64, one material index at 96 and two material words at 112. Scale is 1. The index byte is zero. The words are `0x00000492` and zero. The Win32 data section starts at packfile offset 528 and its seven fields are `528, 832, 176, 6592, 7264, 7264, 7264`. Resolve the following pointers relative to that data section.

| Source | Target | Meaning |
|---:|---:|---|
| 0 | 16 | Root's named variant array |
| 16 | 28 | Variant name |
| 20 | 48 | Variant class name |
| 24 | 80 | Physics container object |
| 88 | 112 | Shape pointer array |
| 112 | 128 | One root, a tree |
| 148 | 208 | Code object |
| 196 | 592 | List shape |
| 240 | 256 | Code byte array |
| 616 | 704 | Child records |
| 704 | 1136 | First child, a convex hull |

The list has 27 children. The header has one part and the partition has one collision body. This example separates part count, child count and body count.

Use `HavokPhysicsData.CreateSinglePart` for one ordinary part and `CreateBreakable` for a connected model. Both set four array slots, material indices, relocation offsets and packfile references together. They use scale 1. `Serialize` seeks to the given offsets but calculates the packfile start from the array lengths. A changed array length with stale offsets can overwrite another array. Recompute them together for every new or resized resource.

Assign `HavokInstance32` and `HavokInstance64` from the two `HkPackfile.Write` calls. Use `HavokPhysicsData.Serialize(out payload)`, then `HavokResourceCookie.Of(payload).ToArray()` for the metadata. The latter rereads the final boundaries. `HavokObjectModel.Rewrite` and `HkPackfile.Rewrite` retain the old resource header. Reserve that path for changes that leave those fields valid. Some comments on `HavokInstance` describe opaque object and fixup bytes. The separate `Packfile` writer already generates them. Reuse it.

For implementation acceptance, compare the emitted object classes, member offsets and resolved references at both widths with the intended graph. Check the first and last triangle of each mesh, and hits where the part and material differ. For a tree, compare the engine's ray and box query results against direct primitive intersection, including near upper cut planes. Check that a movable body's mass and centre match its fitted volume and that toggling one part leaves adjacent parts present. Mount the staged bundle and resolve the owner, scale selection and physical material in the destination level. The byte examples here came from direct resource reads.
