# Breakable models and debris

Give every breakable part a permanent Blender reference and assign its export number once. A fixed support counts as a part. Each part can contain several convex shapes, draw in several subsets and connect to several neighbours.

Build a native `BreakableModelEntityData` with a composite mesh, a physics asset containing a prepared Havok Destruction body and one component per part. The [worked wall](#worked-wall) shows why breaking one part can remove several shapes and detach a neighbour.

Use the Blender export contract for staging, [mesh writer](meshes-and-collisions.md) for the composite geometry and [collision writer](collisions.md) for primitives, physical materials, the Havok images and the resource envelope.

## Author a connected prop

The current add-on infers breakability from connections on an unskinned asset. **Removing the last connection returns the asset to ordinary static export.**

1. Start with separate mesh objects in one asset. The exporter treats each visible object as one piece. For a mesh with loose islands, use Blender's **Separate → By Loose Parts** first.
2. Select a piece and use **Support Connections** to select its neighbours.
3. Mark pieces anchored to the level as **Fixed support**.

### Synchronize support edits

The add-on sends part identifiers in `editor.connections` and the links from the last successful send or sync in `editor.sentConnections`.

Rime's `inspect_asset` compares the endpoints as unordered pairs. It adds the new links and removes the deleted ones from MapEditor's saved set. An unrelated MapEditor edit survives the next mesh export.

Only changed fixed flags enter `editor.fixed`. These override each part's initial `fixed` value.

### Understand what the current writer builds

`BreakableBuilder` in Rime's `RimeLib.Havok.Frostbite2_0` accepts up to 126 visible pieces. It adds a fitted box to each piece without an explicit proxy.

- For inertia, it treats each piece's axis-aligned bounds as a solid box at 1000 kg/m³. The compound uses their enclosing box.
- The physical material of a part follows from `madeOf` of the part and the [`physicalMaterials`](../asset-requests.md#asset-requests) of the request. In MapEditor's request, which has `concrete`, `stone`, `metal`, `wood`, `glass`, `plastic`, `cloth` and `cardboard`, a fixed part has the property `Indestructible`, a part that breaks has a property that BF3 has on its own parts of that material, only the one for `stone` is on none of them.
- Every part has 100 health, as BF3's own concrete, brick and metal parts. One direct hit of an RPG-7 breaks a part of concrete, stone or metal, and rounds never do. One M67 grenade within 1.5 m breaks wood. Four near rounds of an M16A4 break glass, plastic, cloth and cardboard, and rounds pass through these four.
- Each connection has area 1 m², a pivot halfway between the box centres and a normal from the second centre towards the first.
- The writer emits a shared Main body, one graphics display per piece, a building controller and one part component per piece.

Detached pieces use a fracture without a debris template. Separately authored contact patches, replacement effects and debris clusters need the additional records below.

### Preview, reset and replay

1. Initialize the client breakable model. Wait until the body enters its Havok destruction world. If necessary, retry on the next update. Fracturing earlier removes the physics part but leaves its mesh visible.
2. Destroy the client breakable part component at zero-based index i. This disables a fixed piece or asks Havok to fracture a movable piece.
3. To reset, destroy the entities on the preview bus. On the next update, create a new bus with the same blueprint, compartment and placement. Initialize each entity and apply visibility again. This restores both the visible part mask and the physics body.
4. To replay, issue the last break after initialization. Each preview client must apply the commands to its own model. Simulation state is transient.

In this chapter Rime packfile paths start at `RimeLib.Havok.Frostbite2_0/Packfile`.

## What to build in Blender

The following workflow describes the proposed authoring controls.

MapEditor `docs/workspace/gameplay.md#destruction-preview` stores **Breakable** explicitly. The planned sync in MapEditor `docs/workspace/projects.md#blender-sync` preserves unsent support edits and asks the artist to resolve conflicts. If the target cannot represent the chosen combination of destruction, animation and collision, report the limitation and keep the author's settings.

### Prepare the intact geometry

1. Choose a shared model origin and put the intact model in its rest position. Divide it along the intended breaks. Make a separate render object or face selection per part at each level of detail.
2. Duplicate vertices across part boundaries. Supply interior faces wherever a missing neighbour would expose an open surface. The building controller only removes or separates existing geometry. It does not create render triangles for a cut.
3. Select the boxes, hulls or other convex pieces for each part. Keep the proxies convex, closed and non-overlapping within a part for the mass calculation. Split a concave proxy before export.
4. Assign one physical material per part. Choose mass, fixed support, health percentage, whether collapse removes it and optionally `Fragile`, nearby object destruction and objects to spawn.
5. Use the same basis conversion and metres as the mesh. Start with one common origin and identity child transforms. Bake placements into each shape or its convex wrapper.

### Generate and edit support connections

Generate initial connections from touching faces when **Breakable** is first enabled. Store references to both parts and their contact patch.

Let artists select contact faces to add missed connections or remove incidental ones. Preserve manual edits during regional regeneration.

Show suggested foundations (MapEditor `docs/workspace/gameplay.md#destruction-preview`) separately from confirmed fixed parts. Use only confirmed supports when predicting which groups remain supported after a part breaks.

### Decide what replaces a part

- To hide the part, change visibility on the intact mesh.
- For prebuilt replacement props or effects, use `Objects`.
- For simulated fragments, build a separate debris cluster. Keep the collision pieces of the intact part separate from these smaller fragments. Export the cluster first if one is referenced.
Freeze the part order before writing the mesh, physics and entity partition. Only then add the resulting partitions, resources, chunks and dependency references to the Rime package. The placed reference points to the object blueprint. Replacing just the mesh can change which wall disappears on a client.

### Keep part order consistent

Let P be the number of main parts. Use zero-based indices i across the following records.

| Consumer | Value for part i |
|---|---|
| Composite mesh | Part i in every level, including subset visibility masks, part bounds and rest transforms |
| Entity | The ith breakable part component has `PartIndex = i` |
| Havok compound | `children[i].shape.userData = i` and the ith key map row points to that same shape |
| Collision | Each convex leaf and placed wrapper carries i as shape user data |
| Graphics | Main display record has index i and type 1 |
| Physics header | Local box i and material fallback byte i |
| Network | Suppress spawned objects at `2 + i`, disable the part at `2 + P + i` |

This order applies to new exports. `HavokDestructionUtils::findChildIndexForPart` searches by user data, so imported children can appear in another order. Keep the key map in that child order.

`BreakableControllerComponent` counts components of the right class to find a part, independently of `PartIndex`. Reordering components without renumbering can apply damage to one part and remove another.

For the main mesh, use the composite path with movable transforms disabled. Use the mesh writer's vertex part and subset rules even when a material spans parts.

Do not merge parts into a single lower-detail part if the user can still see the break at that distance. A hidden part can have no triangles at a level. Preserve its table position.

Keep P within the renderer's 192-bit visibility mask. If the model exceeds the mask, split it into independent entities in Blender and show which support connections would be lost.

## Build the entity partition

Use the `BreakableModelEntityData` and `DestructionPhysicsTypes` schemas. The following recipe is for a new, stationary, networked building.

### Create the blueprint

Create an `ObjectBlueprint` with `NeedNetworkId = true`. Set `Object` to an enabled `BreakableModelEntityData` with `IndexInBlueprint = 0`, its local transform, `Mesh` referencing the composite asset, `BoneCount = 0` and `PhysicsData` referencing a `PhysicsEntityData`. Leave decal and edge light map references null when unused.

### Add one component per part

Put P `BreakablePartComponentData` references first in `Components`. Use `IndexInBlueprint = i + 1`, identity local transforms for the common origin, `Excluded = false` and no nested components.

Set `PartIndex`, `ConnectivityType` and `Fixed` from the part table. Start the remaining properties with these defaults.

| Field | Default |
| --- | --- |
| `Fragile` | false |
| `HealthPercentage` | 100 |
| `Collapsable` | true |
| `DestroyNearbyStaticEntities` | false |

Set `Collapsable` false for any support that must survive a scripted collapse.

`Objects` is a list of game object records. A reference object in it needs its own blueprint and transform. An empty list is valid.

### Append the controller

Append optional `DestructionVolumeComponentData` and `EdgeModelComponentData`, then one `BreakableControllerComponentData`. Continue the component indices consecutively. Set `RuntimeComponentCount` to the actual included component count for this flat hierarchy.

Set controller `BreakablePartCount = P`, `NetworkIdCount = 2 + 2*P`, `AttachToNearbyObjects = false` and `DebrisClusters` to the ordered blueprint list below, empty if unused.

### Supply the scale variants

Start the `ScaledAssets` list on `PhysicsEntityData` with the unit-scale `HavokAsset`. The destruction callbacks read `ScaledAssets[0]` even when the factory uses a scale lookup.

Set its `Name` to the physics resource path, including the `_Physics_0_Win32` suffix, and `ExternalAssets` to the ordered cluster physics records. Use a null `Asset`, `EncapsulatePartsInLists = true` and `MovableParts = false` as in the facade example.

Bake scale into new geometry. For several imported scales retain the same external asset order and part numbers in every copy.

### Match rigid bodies to shape roots

Add a fixed `RBTypeCollision` entry in `RigidBodies`. Optional `RBTypeCharacter` and `RBTypeRaycast` entries need corresponding shape roots. Use the ordinary rigid body material and damping rules.

The main simulated body comes from the Havok breakable body. The factory explicitly sets its main clone to fixed. Keep the entity, rigid body and container constraint arrays empty for a building with support connections.

The order of `RigidBodies` is the order of `HavokPhysicsContainer.m_shapes`. `HavokUtils::getRootShapes` assigns roles after indexing that array. `HavokDestructionEntityFactory` uses role 2 for a separate character rigid body and role 3 for a detail raycast shape. Neither is required to build a simple wall.

Avoid a separate character proxy across a removable gap. `disablePhysicsPart` removes keys on the breakable body and its effects proxy, with no equivalent edit of the separate character body in that function.

For a detail root keep part user data consistent so `fixedDetailRayCast` can filter disabled parts.

## Construct the Havok objects

Create a `hkRootLevelContainer`. Use the following named variants. Case and spaces in the body container names matter.

| Name | Class | Contents |
|---|---|---|
| `PhysicsContainer` | `HavokPhysicsContainer` | Ordered shapes, empty constraints |
| `Breakable Bodies` | `hkMemoryResourceContainer` | One handle to the regular Main body |
| `Server Breakable Bodies` | `hkMemoryResourceContainer` | Optional handle to a reduced Main body |
| `Debris Fractures` | `hkMemoryResourceContainer` | Handles to fracture records when following the installed facade layout |

Use Rime's `HkContainers.cs` and `HkResources.cs`. A root variant stores name, class name and object pointer. Set a body container's parent null, children empty and `ResourceHandles` to the handle list.

Each `hkMemoryResourceHandle` points through `Variant` to the actual object. Use a name such as `Breakable Body 0` and empty external references.

Keep fracture handles outside the body containers. `HavokDestructionPhysicsData::extractBreakableBodies` recursively traverses their handles and treats every object as a breakable body.

### Choose which Main bodies to include

Always provide a regular Main body. `findBreakableBody` uses the first body with the matching type in its property flags. Both client and server clone the server Main if present. Otherwise they clone the regular Main.

The client also clones the regular Main for effects. `BreakablePhysicsEntity` uses that clone alone when the worlds coincide or simulation is client dynamic. Otherwise it keeps the effects clone as a proxy.

Supply a real `hkdBuildingController` on the main body. Its finish constructor sets the type. The manager replaces the serialized controller by type and supports Building and ContactRegion.

For a simple wall use a single Main body with no decoration. Add a server Main when omitting visual actions or debris on the server. In that case build separate breakable shapes, properties, connections and maps for each Main.

Share the underlying collision geometry and rigid body as the installed facade does. Keep all child positions, keys and part numbers identical. The proxy uses the primary body's keys, not a second part lookup.

### Generate collision and keys

Use `HkPhysicsBuilder.BuildBreakable` after the [query tree corrections](collisions.md#build-the-query-tree). Give it ordered tuples of local convex leaves and child placement. It returns the whole shape, the child physics shapes and key lists.

Compare its output with the file-local helper `_prepareBreakableShape` in `hkdBuildingController`. Export the prepared data. The game factory does not run the filter pipeline.

Keep at least one piece per child and at most 256 in this list. Rime rejects a triangle mesh in this path. For each child create a local shape from its leaf if there is just one. For several leaves use a list of the local convex pieces.

If the child has a placement, build separate placed copies for the whole model. Compose each leaf's placement with its child's transform in that order of application. With identity child placement the local and whole collections can share the same leaf objects.

Flatten only the whole collection into one ordered array of convex shapes. Use a single shapes subpart of `hkpExtendedMeshShape` with identity placement and no triangle subparts. Build a Memory Optimized Partial Polytope (MOPP) tree over it.

In this layout bit 31 selects shapes, subpart index is zero and the remaining low bits hold the absolute leaf ordinal. Use the following construction.

```text
pieces = []
for i in part order
    first[i] = size(pieces)
    append all placed convex shapes for i to pieces
    count[i] = size(pieces) - first[i]
    keys[i] = [0x80000000 OR j for first[i] <= j < size(pieces)]

bits = 1
while (1 << (bits - 1)) < size(pieces)
    bits += 1
require size(pieces) - 1 <= (0xFFFFFFFF >> bits)
```

Set `NumBitsForSubpartIndex = bits` following `hkpShapeCutterUtil`, `createCompoundExtendedMesh`. Check the terminal range because `hkpExtendedMeshShape::getChildShape` masks the index with `0xFFFFFFFF >> bits`.

Use the actual keys as MOPP terminals. Set the cached child count and union bounds from the placed shapes. Set whole shape user data to zero. Leave the local shape on the individual breakable child.

A different imported collector, such as a plain list, uses its own keys. A list uses direct child ordinals without the high bit.

### Set up the collision body

Have the physics container collision slot, the main compound's physics shape and the serialized rigid body's collidable all reference the same whole shape.

Use `HkpRigidBody.ForBreakableBody` in `HkRigidBody.cs` with the whole shape, length of its bounds half-extents and fixed motion. Set its friction and restitution to the authored values.

Compute `NumShapeKeysInContactPointProperties` with the same depth rule as `hkpShapeDepthUtil::getShapeDepth`.

- A leaf without a container has depth zero.
- For each container take one plus the maximum depth returned by its key enumeration.

Use the resulting value instead of assuming Rime's constant 2. `hkdBuildingController::fromFilterPipeline` does this after generating the whole shape.

Build the ordered map and the child flags together. Record each child's first ordinal and count under the keys below. Put each key in exactly one map row. Point that row at the corresponding `hkdBreakableShape` object. A pointer to its `hkpShape` would identify the physics shape instead. An empty row makes `findFirstShapeKey` return `0xFFFFFFFF`.

- For a movable part, `BreakablePhysicsEntity::destroyPart` sends the first key and radius 0.5 to Havok. The building controller resolves the key back to the child and removes all its keys.
- For a fixed part, `disablePhysicsPart` removes the keys, disables the compound child and notifies the listener.
- For a MOPP, `hkpBreakOffPartsUtil::removeKeysFromListShape` clears the high bit before addressing the disabled-child bitfield.

### Write the two kinds of properties

An object property associates a 32-bit key with a referenced object. A flag property is a numeric entry inside the `hkdPropertyFlagSet` object.

Keep them separate. Use the literal unsigned bit patterns below even if Rime declares the key as a signed integer.

| Owner | Object key | Referenced class and use |
|---|---|---|
| Body or simple shape | `0xF0001013` | `hkdPropertyFlagSet`, required on each body and each simple shape |
| Main body | `0xF0001015` | `hkdBreakableBodyShapeKeyToChildMap`, in compound child order |
| Compound | `0xF0001010` | `hkdBreakableShapeConnectionList`, for support connectivity |
| Simple shape | `0xF0010000` | `HavokGraphicsShape` |
| Simple shape | `0xF0001012` | Optional dynamic fracture, here `hkdDebrisFracture` |
| Shape | `0xF0001011` | Optional `hkdBreakableShapeActionList` |
| Shape | `0xF0001014` | Optional `hkdStringObject` name |
| Shape | `0xF0001000` | Facade decoration information |
| Regular body | `0xF0010008` | Global decoration data with edge templates |

| Flag key | Value |
|---|---|
| `0xF0010006` | Body type. Main 1, Debris 2, Decoration 3, Inside 4 |
| `0xF0010001` | Simple shape type, using the same enumeration |
| `0xF023DFE4` | Main child first flat ordinal, without the high bit |
| `0xF023DFE5` | Number of keys on this child |
| `0xF0010002` | Optional index into the debris cluster tables on a shape with replacement debris |
| `0xF0010004` | Optional shape collision setting, default 1 |
| `0xF0010009` | Body collision setting copied by the replacement callback, default 1 |

The body type flag is separate from Havok's `m_bodyTypeAndFlags`. Set the latter to `BODY_TYPE_SIMPLE` (1) for the stationary example. Use the type flag to distinguish Main from Debris.

The controller reads the first child's flags for a compound. `HavokDestructionControllerCallback::beforeReplaceBodies` turns a moving Main into Inside and propagates the collision setting.

## Prepare the breakable shapes

- For a child use `SHAPE_TYPE_SIMPLE = 1`. Set flexible joint type to Self (0) and quality to Fixed (1) on anchors or Inherited (0) otherwise.
- Give the main root `SHAPE_TYPE_COMPOUND = 2` and add flag 16 when it contains fixed children. Use the maximum child quality and set `UseChildrenBreakableThreshold = true` for the building controller.
- Leave enabled-child storage null. Havok initializes the bitfield when disabling children.

New child instances use damage and flags zero, temporary controller data `0xFFFF` and zero runtime fields, matching the facade.

### Mass and strength

Use the equivalent of `hkdBreakableShape::setMassProperties` and `hkdCompoundBreakableShape::recalcMassPropertiesFromChildren`. These operate on the geometry of each part, including parts initially held fixed. The native helper for a convex shape is `hkpInertiaTensorComputer::computeShapeVolumeMassProperties`.

#### Proposed calculation from closed proxies

For a cross-platform writer, compute volume, centroid and inertia in Blender from the closed proxy solids. One possible implementation follows.

Use the actual convex solids for boxes and hulls. For a sphere or capsule use the analytical mass routine or the same closed approximation used for its collision hull.

1. For each consistently oriented triangle a,b,c in child space form the signed tetrahedron with the origin. Its volume is `v = dot(a,cross(b,c))/6`. Reverse inward winding before summing separate solids.
2. Accumulate volume V, first moment `v*(a+b+c)/4` and second moment matrix `v*(outer(s,s)+outer(a,a)+outer(b,b)+outer(c,c))/20` with `s = a+b+c`. Here `outer(x,y)` is the matrix of all products of their components.
3. Divide the first moment by V for centroid C. Subtract `V*outer(C,C)` from the accumulated second moment to get S about C.
4. Require positive volume and mass. With mass m, inertia is `(m/V)*(trace(S)*identity - S)`. This recipe treats the solid proxy as the mass volume. Small collision margins need not change the mass.
5. For a compound, transform each centroid into parent space. Sum masses and volumes. Compute the mass-weighted centre.
6. For child rotation R and offset d from that centre add `R*Ichild*transpose(R) + m*(dot(d,d)*identity - outer(d,d))` to the parent tensor. To follow Havok exactly use the decoded child mass properties for this step.

#### Pack the principal moments

Diagonalize the symmetric inertia tensor. Use a right-handed orthonormal basis with the principal axes as columns and the corresponding three moments in column order.

Store `ComAndMass = (Cx,Cy,Cz,m)`. Store the moments and volume in the first four lanes of `InertiaAndValues`. The remaining lanes are reference volume, minimum destruction radius, breaking propagation rate and relative subpiece strength.

The simple shape constructor uses `(0,0,0.1,1)`. The compound takes the smallest child radius, mean strength and relative strength 0.7 when deriving defaults from its children.
These are Havok `hkHalf8` values. Converting to the usual half-precision floating point format corrupts the inertia.

For each lane multiply by `1.00390625` in 32-bit float precision, then write the upper 16 bits of that float. Decode by shifting left 16 into a float bit pattern. See `hkSseVector4` and `hkMath`.

#### Encode the principal axes

Convert the principal basis to a unit quaternion in x,y,z,w order. For each component q compute `t = f32(f32(q * f32(116.363632)) + f32(196736.500))`.

The corresponding byte of `MajorAxisSpace` is `(floatBits(t) >> 6) & 255`. Write x first. This reproduces `hkVector4Util::packQuaternionIntoInt32`.

On read normalize the unpacked quaternion and reconstruct the tensor with `R*diag(moments)*transpose(R)`.

#### Set strength separately from health

`hkdBuildingController::calcStrength` copies the child's strength to each of its non-fixed collision keys.

The installed facade uses zero strength on every child. Use that value to reproduce this material-driven behaviour. Preserve authored nonzero thresholds on import.

### Connections and constraints

Write actual shape-to-shape connections. A generic physics constraint between rigid bodies does not describe the support graph.

Use the same named connectivity values in the entity and Havok records, with this translation from the `DestructionPhysicsTypes` schema to `hkdShape`.

| Name | Entity value | Havok value |
|---|---|---|
| Full | 0 | 2 |
| Partial | 1 | 1 |
| None | 2 | 3 |
| Inherited | 3 | 0 |

Havok also defines RootOnly (4) with no matching entity value here. `hkdConnectivityCalculator` tests the common ancestor. Inherited climbs to its parent, Partial admits siblings, Full admits descendants and None rejects a connection.

With the proposed flat compound use Full on the root and author the actual edge list. Changing a child's enum alone cannot remove an existing edge.

### Calculate contact patches

For automatic connections, expand each child's axis-aligned box by half the selected contact tolerance. For overlapping candidate pairs, compare opposing proxy faces in the same model frame. Project faces within tolerance onto a common plane. Intersect the convex polygons and discard zero-area results.

Use the accepted patch's area in square metres and its area-weighted centroid. For manual connections use the patch the artist selected. Reject self-connections and avoid adding the reverse of an existing contact.

For each patch, create a connection on the common compound. Store child object references A and B. Transform the shared centroid into A and B space for the two pivots. Rotate the contact normal into A space. Havok points the normal from B towards A.

- For adjacency alone, set both section moduli and the angle to zero. Leave contact area details null.
- On import, preserve measured fourth components and any detailed contact polygon. Havok stores the Y and Z section moduli in the fourth lanes of pivots A and B. The normal's fourth lane holds the section angle. Other controllers use these values to describe the cross section.
- For new flexible joints, use the full calculator and the corresponding controller. The building factory described here does not create that controller.

### Predict which pieces detach

The building controller excludes disabled and newly broken children. When the connection list has entries, the controller groups the remaining parts by surviving edges.

- If several groups remain, the controller keeps each group that contains a fixed child and detaches the others.
- If only one group remains, the controller skips the support pass. Preserve this condition in the preview.

The server independently enumerates neighbours in both directions for fragile parts. A missing edge can therefore affect both physics and replicated destruction.

## Binary layout for the destruction objects

Write both Havok pointer widths with `HkPackfile.Write` using the [collision resource layout](collisions.md). The following offsets are decimal bytes from each object or array element. Each pair is for 4-byte and 8-byte pointers respectively.

The two images contain the same logical references. Rebuild the fixups independently. Never store an address from Blender.

Write little-endian integers, fill padding and ignored fields with zero and emit a class finish record for each referenced polymorphic object.

- An array contains the pointer slot, 32-bit element count and 32-bit count with bit 31 set. The pointer has a local fixup to contiguous elements if nonempty. Object references use global fixups.
- Small arrays here are empty pointer slots followed by a zero 16-bit count and 16-bit capacity flags.
- Referenced objects reserve 8 or 16 bytes at the start. Use Rime's alignment for the class and round vector array elements to a 16-byte boundary.

| Object | 4-byte offsets | 8-byte offsets | Fields in order |
|---|---|---|---|
| `hkMemoryResourceContainer` | 8, 12, 16, 28 | 16, 24, 32, 48 | Name pointer, parent pointer, handles array, child containers array |
| `hkMemoryResourceHandle` | 8, 12, 16 | 16, 24, 32 | Object pointer, name pointer, external links array |
| `hkdBreakableBody` | 8, 10, 12 | 16, 18, 24 | Type and flags byte, constraint strength half, ignored world pointer |
| Same | 16, 20, 24, 28 | 32, 40, 48, 56 | Rigid body, breakable shape, controller, ignored graphics body pointers |
| Same | 32, 44, 52, 56 | 64, 80, 96, 104 | Object properties array, listeners small array, fixed connectivity pointer, decorations small array |
| `hkdBreakableShape` | 8, 12 | 16, 24 | Four bytes for type and flags, connectivity, flexible joint, quality. Then ignored parent pointer |
| Same | 16, 32, 48 | 32, 48, 64 | Centre and mass vector, eight packed lanes, 32-bit principal basis |
| Same | 52, 64, 68, 72 | 72, 88, 96, 104 | Children array, physics shape, optional geometry, ignored graphics shape pointers |
| Same | 76, 88, 92 | 112, 128, 136 | Object properties array, float strength, pointer-width user data |
| `hkdCompoundBreakableShape` extension | 96, 100, 104, 108 | 144, 152, 160, 168 | Root shape pointer, use-child-threshold byte, ignored enabled-child pointer, padding word |
| `HavokGraphicsShape` | 8, 12, 16 | 16, 20, 24 | Type byte, signed 32-bit transform count, display parts array |
| Flag set, key map or connection list | 8 | 16 | Array of the corresponding element below |

Use a null root shape pointer for the original compound. On finish, `hkdBreakableShape` sets each child's parent and `hkdBreakableBody` sets the rigid body's reverse reference.

`HavokDestructionPhysicsData::resolveGraphicsShapes` recursively restores the graphics pointer from the simple shape's property. Do not construct cycles through those ignored slots.

| Array element | 4-byte offsets | 8-byte offsets | Fields and stride |
|---|---|---|---|
| Object property | 0, 4 | 0, 8 | 32-bit key then object pointer, stride 8 or 16 |
| Flag property | 0, 4, 8, 12 | Same | 32-bit key, padding, low and high value words, stride 16. High word zero for these flags |
| `hkdShapeInstanceInfo` | 0, 16, 32 | Same | Rotation quaternion, translation vector, child shape pointer |
| Same | 36, 37, 38, 40, 44, 46 | 40, 41, 42, 44, 48, 50 | Damage byte, flags byte, temporary 16-bit value, float distance, force-fixed byte, parent identifier 16-bit. Stride 48 or 64 |
| Key map row | 0, 12 | 0, 16 | Array of unsigned 32-bit keys then child pointer, stride 16 or 24 |
| Connection | 0, 16, 32, 48 | Same | Pivots A and B, separating normal and float area |
| Same | 52, 56, 60 | 56, 64, 72 | A, B and optional area details pointers, stride 64 or 80 |
| Display part | 0, 4 | Same | Unsigned 16-bit index, signed 32-bit type, stride 8 |

### Physics resource header

Use the ordinary four-array header with destruction resource type `0x4864737B`. For a new stationary building, follow the installed examples.

| Field | Value for P main parts |
| --- | --- |
| Header part count and local box count | `P + 1` |
| Local boxes | P part bounds followed by one zero box |
| Translations | Empty |
| Material indices | P bytes |
| Material words | Include the final combined flag word |

The extra box is an observed convention. It creates no part component or mesh part. The constructor uses the header count to allocate enabled bits and transform-node storage. `partMaterial` and `translateIndexToFlags` use the separate material byte count.

Use the same envelope writer as ordinary collision, with independently sized arrays. Pass header part count explicitly. Do not deduce it from the material bytes.

Include relocations at 8, 20, 32 and 44 even for an empty translation array. Cluster templates can have a different count pattern, as described below.

## Graphics, debris and replacement objects

Give each simple main shape a `HavokGraphicsShape` with type byte 0, one child transform and one display record `(i, 1)`. Collision removal also has to happen. Clearing a render mask alone leaves the old physics in place.

The client controller's `onPartDestroyed` clears `MeshModel.m_partsEnabled[i]`, calls `updateParts`, disables the matching occluder part when available, queues part objects, updates any destruction volume and invalidates the edge model.

For a movable mesh `ClientBreakableModelEntity::onSpawn` initializes every `worldTransforms[i]` to the entity transform. `BreakableModelEntityRenderer` uses that array directly in `writeMovableTransforms` and writes zero rows for disabled parts. Do not assume the pivot multiplication of an ordinary composite entity.

`HavokGraphicsBody::updateChild` computes body times child and calls `onUpdateGraphicsShape`, except for display type 3, which uses a transform relative to the original for edge models. The client breakable controller does not apply graphics updates to still-enabled main parts.

Use a separate debris cluster for visible moving replacements.

For a simple replacement put a `ReferenceObjectData` in the part's `Objects`. The client creates objects through the component's spawn queue. It skips debris cluster references when effects are suppressed.

The server examines references to `ObjectBlueprint` records whose object is `DebrisClusterData` and can spawn these outside predestruction. Avoid also configuring the same pieces as dynamic fracture replacements.

### Dynamic fracture and cluster construction

#### Create the cluster blueprint

Build a separate composite debris mesh with D movable parts. Keep D between 1 and 32 for this callback. `DebrisCluster` defines `EnabledParts` with 32 physics pointers.

Write a matching physics asset and a `DebrisClusterData` in its own object blueprint. Set `CompositePartCount = D`, `Mesh`, `PhysicsData`, lifetime, activation and collision settings.

For cosmetic fragments use `ClientSideOnly` and `InEffectWorldOnly`. The installed brick cluster uses `NeedNetworkId = false` and `ActivateOnSpawn = false`.

#### Order the hierarchy

Use the flat case for a one-to-one mapping from replacement bodies. For a flat hierarchy put a synthetic entry with `NumberOfChildren = D` first in `PartHierarchy`. Follow with D leaf records in part order, each with its own `PartIndex`, zero children and optional starting velocities.

For a nested hierarchy write each child immediately followed by its descendants. `DebrisClusterInstance::scheduleSpawnCompositeMeshParts` reads entry zero's count and `buildSubParts` walks that order.

#### Build the cluster physics resource

In the cluster physics resource use a regular body of flag type Debris (2). Write D translations, D boxes, D material bytes and header count D. Follow the ordinary movable-part translation and box convention. Keep the cluster's own mesh part positions aligned with its collision transforms.

The installed brick cluster has a compound with list physics, no controller and no building key map. Each child has flag type 2, shape user data j and display `(j, 2)`.

#### Connect the cluster to the building

Choose a dense cluster slot c. The replacement contact callback reads this slot and the new shape's first display index directly.

1. At the building's `HavokAsset.ExternalAssets[c]` reference the cluster's **physics entity data**.
2. At the controller's `DebrisClusters[c]` reference its **object blueprint**.
3. Set child shape flag `0xF0010002 = c` on the main shape that emits these pieces.

Never supply just one side of this mapping.

#### Configure the fracture

Put a `hkdDebrisFracture` at object key `0xF0001012` of the emitting child. Write `MaxNumPieces = (c << 16) | limit`, with c below `0xFFFF` and a positive 16-bit fragment limit.

- `HavokDestructionPhysicsManager::getDebrisTemplate` uses the high half to obtain the Debris body.
- `hkdDebrisFractureImpl` uses the low half for the piece limit.

The high half `0xFFFF` means no external template. Use this on both client and server to remove a part without inserting fragments.
Use insert type 0 to retain template pivots, 1 to randomize position or 2 to randomize the transform. Set density, gap and count limit together.

The installed client record for the brick cluster has type 2, the next byte 1, gap 0, density 1 and limit 15 at slot 0. Its stored template pointer is null. The callback resolves the template at runtime.

#### Check the facade layout

For the facade record, write the three base floats at 8, 12, 16 or 16, 20, 24 as 1000000, 0 and 0.1. The next three bytes are 0, 1, 0. The finish constructor assigns fracture type 7.

The child fracture and template pointers are at 24 and 28 or 32 and 40. Leave both null for this external-template case.

Write insert type at 32 or 48, the order flag in the next byte and two zero bytes. Gap, density and packed limit follow at 36, 40, 44 or 52, 56, 60.

#### Avoid invalid slots when no debris should appear

`hkdBuildingControllerOperation::execute` calls `triggerDestruction` on each detached body, including pieces that lost support. The second call uses ContactRegion. When it produces replacement bodies, `HavokDestructionContactRegionControllerCallback` indexes the external assets by the debris cluster slot.

Omitting the fracture entirely on a simple movable leaf can produce replacement bodies with an invalid slot of -1.

The authoring writer shares one `hkdDebrisFracture` with `MaxNumPieces = 0xFFFF001E` across movable leaves. This matches the installed facade's no-template record. The template callback returns null and fracture produces no replacement bodies.

When a cluster is present the client groups returned items by cluster slot and display index, creating another cluster instance when a slot is already occupied.

This is why the debris display index belongs to the cluster mesh even when the broken wall has a different number of parts.

### Optional volume and edge data

#### Index the impact spheres

Limit the total to 256 spheres because `DestructionVolumeUpdateJobData.impacts` has that capacity.

1. Group local impact spheres by main part. Write `Impacts` as centre xyz and radius w.
2. Build `PartToImpactIndices` starting at zero, appending the cumulative sphere count after each part. Empty parts repeat the previous value.
3. Check that the last entry equals the total. `DestructionVolumeManager::disablePart` reads consecutive indices.
4. Reference this record from the volume component and supply enclosing local bounds.

#### Preserve imported edge decorations

For a new asset use authored interior faces. `HavokGraphicsBody::addEdgeModel` and the controller edge callbacks have empty bodies here. Do not promise procedural edge placement from these records.

For existing edge models keep `RigidMeshes`, `MaxInstanceCount`, `EdgeModelLightMapData.LightMapUvs`, body decoration templates, per-shape decoration data and action references together.

The regular body's global decoration property lets the resource loader resolve template graphics. Type 3 display records use the edge update path.

Editing an imported decorated topology requires rebuilding its connection-specific decoration references. If the editor cannot do so, retain the original resource unchanged or explicitly remove decoration and replace it with authored surfaces.

## Worked wall

Make a fixed post A, a removable middle panel B composed of two convex pieces and a removable end panel C. Give A and C one piece each. Use common-origin geometry. Connect A to B and B to C.

Leave all parts non-fragile, turn off `Collapsable` for A and use no optional components.

The controller follows the three parts at blueprint index 4. Set `RuntimeComponentCount = 4`, `BreakablePartCount = 3`, `NetworkIdCount = 8`. The physics header has four boxes including the empty final one and three material bytes.

| Part | First, count | Key map | Suppress, disable |
|---|---|---|---|
| A, 0 | 0, 1 | `0x80000000` | 2, 5 |
| B, 1 | 1, 2 | `0x80000001`, `0x80000002` | 3, 6 |
| C, 2 | 3, 1 | `0x80000003` | 4, 7 |

### Check the break sequence

1. Send the part `Destroy` event to B. The first key selects B. Both keys must stop colliding.
2. Check that the controller detaches C. Of the remaining groups, only A contains a fixed child.
3. Check that the server reports both removed indices and the client hides B and C. A client entering later should see A alone.
4. Reset the wall. Confirm that all parts regain visibility and collision.
5. For a cluster variant, attach the external slot and fracture to B. Check that the matching debris piece appears on the client without changing the wall's network bit assignments.

## Installed reference and Rime differences

In base `Levels/MP_Subway/MP_Subway`, the Win32 images of seven distinct Main building resources use header count one greater than the compound child count. The brick and concrete cluster resources instead have matching counts.

The following detailed checks used `architecture/parisfacade_04/parisfacade04_c90_open_destruction_physics_0_win32`.

- The resource has 552456 bytes. Metadata lengths are 1600, 211440, 255040 and 84376. The external fixup lengths are both 42176.
- The four array counts and offsets are (0, 64), (46, 64), (45, 1536) and (3, 1584). Box 45 is zero. The material words are `0x00001442`, `0x0900302B` and `0x09000000`.
- Both pointer widths have a regular and a server Main. For each body the check covered 45 child references against its 45 map rows, every first ordinal and count, the 331 consecutive keys, the main displays and both endpoints of all 110 connections. Part 12 has fixed quality.
- The regular and server bodies share the rigid body. The separate character root is a list. The composite mesh has 45 parts at both levels and movable transforms disabled.
- Rime's matching exported partition under `bin/bf3-ebx-json/architecture/parisfacade_04` lists parts 0 through 44, then volume, edge model and controller, with 48 runtime components and 92 network bits. It has collision then character rigid bodies.
- These are observations of the exported partition. The resource bytes above came directly from the game.
- All 29 class names used by the Win32 virtual fixups and their signatures match Rime's `HkObject.cs`. This checks class identification only.

### Choose the writer

Reuse the ordinary resource writer with the additional graph above. `BuildBreakable` builds collision geometry and keys. It leaves property flags, graphics, mass, connectivity, controllers, body handles and entity components to its caller.

The conversion in `RimeLib.Havok.Frostbite2013_2/Packfile/DestructionConversion.cs` assumes an existing source object graph. It can discard unsupported objects such as fixed connectivity. Keep a report of unsupported imported classes and avoid a lossy rewrite.

### Account for writer differences

Check these cases before rebuilding an imported resource.

- `HkDestruction.cs` calls all three bytes after `InsertType` padding. The first is `m_unknown21` in `hkdDebrisFracture`. In pivot mode `hkdDebrisFractureImpl` can shuffle the selection when that byte is false.
  Expose the first byte as a boolean or preserve it verbatim. Keep the other two as padding.
- Rime's connection reader skips the last pointer and the writer emits a null slot. Havok reflection declares `contactAreaDetails` as a serializable pointer.
  For a non-null input implement its `hkdBreakableShapeContactArea` vertex array and reference or decline to rebuild that resource. The simple adjacency recipe emits null intentionally.
- Earlier versions of `BuildBreakable` counted at least two pieces. The authoring branch starts at one bit for a single piece and checks that every key fits the mask.
  Only use this formula for one shapes subpart.
- `ForBreakableBody` defaults to depth 2. The authoring writer overrides it because the MOPP exposes the subpart's children directly.
  The depth is 1 for direct convex leaves and 2 when any leaf has a transform wrapper.

### Verify the package

1. Reopen both Havok images independently. Walk the body handles and resolve the two maps by object identity.
2. Compare the key sets with the whole collection and the compiled tree.
3. Check every display index against its own mesh and every endpoint against its own compound. Confirm that both cluster references identify the same target.
4. Perform the worked wall sequence in a disposable game bundle.
