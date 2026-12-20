# Bone collision and ragdolls

Author two independent sets of shapes on the same armature. A bone capsule follows the animated pose. It lives in a `SkeletonCollisionData` partition. A ragdoll body participates in a constrained physics simulation. It lives in a `RagdollResource` with a corresponding `RagdollAsset` partition. Neither requires a mesh section. A model can have both. The runtime builds the physical skeleton from the bodies and constraints.

This chapter specifies the native soldier path. The file layout below comes from the unmodified Windows base game resource `animations/settings/ragdolls/ragdoll01` in `Data/Win32/Levels/MP_Subway/MP_Subway.sb` and the engine readers. The partition examples come from Rime's `bin/bf3-ebx-json`. The proposed writers and Blender controls have not run in game.

## Author a rig

Add proxy meshes to the rigged asset. On each proxy select **Collision only**, its visible target and **Bone**. Blender evaluates the proxy in the rest pose. It stores the model-space bounds, the render joint index and the bounds in joint coordinates as `localMin` and `localMax`. The fitted capsule follows the longest local axis. Its diameter is the smaller transverse size. The distance between cap centres equals the longest size minus this diameter.

Enable **Ragdoll body** on one proxy per simulated joint. Set its mass in kilograms. Pick **Limited hinge** for a single rotation axis or **Ragdoll** for twist, cone and plane limits. The child rest frame supplies the pivot and axes. The first local axis is the hinge axle or twist direction. The second sets the plane. The nearest simulated ancestor supplies the parent. There must be a single simulated root. Its joint settings are unused. Apply scale to the armature before export.

Leave **Bone collision** on to reuse the simulated proxy as an animated capsule. Turn it off to export a simulated body alone. A sphere needs equal local bounds and **Bone collision** off because the bone intersection routine skips capsules whose cap centres coincide. Use a separate elongated proxy on that bone when both shapes are needed.

The MapEditor overlay draws the bone capsules of the loaded `SkeletonCollisionData`: the cap centres in world space and the radius of each high level of detail record, in the current pose. It draws the ragdoll bodies too, in blue, for the loaded `RagdollAsset`: each capsule or sphere body of the ragdoll resource on the joint with its name (the body name without `r_`), in the current pose, so a proxy with **Bone collision** off shows as its ragdoll body.

`RigPhysicsBuilder` in Rime's `RimeLib.Havok.Frostbite2_0` builds the bone collision, the ragdoll asset and its standalone packfiles, and `AssetPartitions.RigPhysics` writes their partitions. `build_asset` runs them. The native reader and writer support passive hinge and ragdoll constraints. The model exporter includes these resources in the bundle. A generic model does not have the soldier component that starts simulation and drives its pose. The last section describes the additional consumer bindings. Use a baked animation clip for a generic model that must reproduce a specific fall.

## Collect the shapes

Use the joint keys and model-space rest transforms from [the rig exporter](animation-rig.md) and the converted metres and axes from Blender export. Give the artist a bone picker, a shape role, handles for the cap centres and radius, and independent visibility for each role. A sphere uses one centre. Display the full round ends beyond the handles. Store the converted endpoints relative to the selected joint. Given model-space point `p` and rigid joint rest transform `T`, store `inverse(T) * p`. Bake uniform size into lengths and radii. Reject shear or nonuniform radius scaling on an edited primitive.

Allow several bone capsules per joint, including different levels of detail. For a simulated joint use one body and one top-level shape. Generate initial handles along the selected bone and let the artist adjust them. Do not copy the render bone's length into a capsule's end-to-end extent. A radius adds to each end. Expose mass in kilograms on each body and a joint frame and limits on each non-root body. Use the same joint key for both roles even if their shapes differ.

## Write bone collision

Create a `DataContainerAsset` partition with `Name` set to the logical asset name. Make `Data` refer to a local `SkeletonCollisionData` instance. Its `SkeletonAsset` imports the render skeleton. Its `BoneCollisionData` array holds the records below in author order. Point `BoneCollisionComponentData.SkeletonCollisionData` and, if used, `RagdollComponentData.SkeletonCollisionData` at the inner instance. The wrapper and inner container have distinct instance identifiers. Preserve both on replacement. No physics resource accompanies this partition.

Use the `ComponentData` schema and the generated `RimeLib.Serialization.Frostbite2_0/fb` classes. The explicit schema `order` takes precedence over field declaration order. The Rime class for this game uses a 16-byte `SkeletonCollisionData` container with the skeleton import at 8 and array index at 12. Each element uses 144 bytes with alignment 16. Let Rime allocate strings, imports and array indices.

| Element offset | Value to write |
|---|---|
| 0 | `DebugDrawColor`, four floats |
| 16 | `CapsuleOffset`, three floats padded to 16 bytes |
| 32 | `BoneName`, string index for the render bone without the ragdoll prefix |
| 36 | `AnimationHitReactionType`, 32-bit `HitReactionType`, default `HRT_Body` |
| 40 | `MaterialPair`, reference to the selected `MaterialContainerPair` |
| 44 | `BoneAxis`, signed 32-bit axis code |
| 48, 52 | `CapsuleLength` and `CapsuleRadius`, single precision, then eight zero bytes |
| 64, 96 | `MinPitch` and `MaxPitch`. Each contains a padded `Offset` vector at 0, floats `PitchVal` and `PitchAngle` at 16 and 20, then eight zero bytes |
| 128 through 131 | Byte booleans `ValidInHiLod`, `ValidInLowLod`, `UsePhysicsRotation`, `DeactivateIfBehindWall`, then twelve zero bytes |

Set these booleans explicitly. The schema enables high detail by default. A new Rime object initializes the boolean properties to false. Preserve the material reference on replacement. Resolve newly chosen materials against mounted partitions. `BoneCollisionComponent::s_updateBoneCollisionInfo` resolves names and materials, and `getCollisionBoneTransform` passes the bone index as an unsigned byte. Reject a missing name. `AnimationSkeleton::getBoneIndex` returns the reserved value 255 on a miss.

### Convert the handles

`BoneCollisionComponent` reads the pose columns `L,U,F` and translation `t`. It permutes the columns first. This changes **both** the long axis and the space of the position offset.

| `BoneAxis` | Adjusted columns `X,Y,Z` | Direction from first centre to second |
|---|---|---|
| 0 | `-U,L,F` | `L` |
| 1 | `L,U,F` | `U` |
| 2 | `L,F,-U` | `F` |

In bone space use unit vectors for `L,U,F`. Select the axis parallel to `b - a`. If the dot product with its positive direction is negative, exchange `a` and `b`. Compute the following values.

```text
CapsuleOffset = (dot(a,X), dot(a,Y), dot(a,Z))
CapsuleLength = length(b - a)
CapsuleRadius = radius
```

An oblique segment cannot be encoded by these three axis choices. Ask the artist to align the handles or select an oriented helper bone already exported in the pose. Require a positive radius and a nonzero segment for new capsules. In preview use the animated columns and draw between `t + X*offset.x + Y*offset.y + Z*offset.z` and that point plus `Y * abs(CapsuleLength)`. See `BoneCollisionUtil`, `getIntersectionOfCapsAndEdgeNew`. In Rime's `characters/soldiers/defaultsoldierbonecollision.json` the first `RightArm` record uses axis 0, zero offset, length 0.28 and radius 0.08. Its second centre lies 0.28 metres along the original left column.

For ordinary bone following set both pitch records to zero and disable `UsePhysicsRotation`. To preserve an existing pitch-driven capsule, expose the two pose samples separately. When `UsePhysicsRotation` is true and `MaxPitch.PitchVal > MinPitch.PitchVal`, the component interpolates offsets and angles with `(pitch - minVal) / (maxVal - minVal)`, without clamping. It translates in the soldier frame and evaluates `LinearTransform(RotateX, -angle) * soldierTransform` in engine multiplication order. In that branch the ordinary bone offset and axis have no effect. The ordinary branch can additionally apply `DeactivateIfBehindWall`. Preserve that option and both detail flags per record.

## Build the simulated skeleton

`RagdollSkeletonManager` takes the first physics system, reorders and aligns its bodies and constraints and constructs a skeleton. `hkRagdollUtils` implements the ordering. Generate the tree before serializing any pointers.

1. Choose one root. For each other retained joint choose its nearest retained ancestor. Reject duplicate bodies, a second root, cycles and disconnected branches. Require a path from every body to the root. Limit this runtime to 15 bodies. `RagdollEntity` fixes `MaxNumberOfBones` and uses it for per-body storage.
2. Name each body `r_` followed by the exact render bone name. The manager skips the first two characters. It also checks the full names `r_Hips`, `r_Spine`, `r_Spine1`, `r_Spine2` and `r_Spine3` in `buildBodyPartMap`. Preserve the existing soldier names for this path.
3. Put the reference body transform at the render joint's model-space rest transform, including orientation. Move the primitive relative to this origin. Put the child's constraint pivot at that origin. Havok moves child origins to their constraint pivots during alignment. This choice leaves the origin unchanged.
4. Sort by increasing depth, retaining render order within a depth. For each body `i` after the root, create constraint `i - 1` with child as entity A and parent as entity B. Resolve the endpoints to the **same objects** present in the system's body array. Havok requires one fewer constraint than bodies and reorders them to this relationship. Keep a name map because sibling order may change.
5. For preview compute each physical local rest transform as `inverse(parentModel) * childModel`. Compare its composed model transform to the render joint. Render joints omitted between the two bodies are still present in the render skeleton. `AnimationSkeleton::addRagdollSkeletonRef` in `AntAnimationSkeleton` builds conversion maps and handles intervening joints. Never use a render index directly as a physical index.

In the installed sample the hips parent both upper legs and `Spine`. Each upper leg parents its lower leg. `Spine → Spine1 → Spine2` leads to the head and both upper arms. Each arm continues through `ArmRoll` to `ForeArm`, prefixed with its side. The three spine bodies and head use translated spheres. The other 11 bodies use capsules. The two arm roll joints use limited hinges. The remaining 12 constraints use ragdoll limits. The stored body array happens to follow branches before reordering.

## Write a standalone Havok packfile

`RagdollResource` registers `RagdollLoader`. Its `prepareTurboBulk` reads the first unsigned 32-bit metadata value as the byte count at resource offset zero and allocates 16-byte aligned memory. The constructor calls `hkNativePackfileUtils::loadInPlace` and looks up `hkpPhysicsData` in the root container. Destruction calls `unloadInPlace`. The fixups that turn offsets into pointers must be inside that range.

Generate complete little-endian files for pointer widths 4 and 8 from the same object graph. Concatenate them in that order. Write the resource type `0x319d8cd0` and separate 16-byte metadata `uint32(size4), uint32(size8), 0, 0`. Each size includes its file header, tables and padding. Restart all file offsets for the second file. The installed resource has sizes 18704 and 23040, total 41744, metadata `10490000005a00000000000000000000`. The second file preserves the native arrangement. The engine loader consumes the first file only.

Rime's `RimeLib.Havok.Frostbite2_0/RagdollResourceCookie.cs` describes the size fields. The regular physics writer puts fixups in separate `FixupData` and uses the section members differently. `HkPackfile.WriteStandalone` reuses this writer and inserts the fixups into the data section. `ReadStandalone` extracts them before calling the object reader. Both preserve shared references by target offset. `Packfile/HkRagdoll.cs` implements the physics data, system, constraint instance and both constraint data classes.

### File header and section tables

Reserve a 64-byte header and three 48-byte section headers. Write fields at these file offsets. All numeric words are little-endian 32-bit unless specified.

| Offset | Value |
|---|---|
| 0, 4 | `0x57e0e057`, `0x10c0c010` |
| 8, 12 | User tag 0, file version 8 |
| 16 | Four bytes `pointerWidth, 1, 0, 1` |
| 20 | Section count 3 |
| 24, 28 | Contents section 2, root object offset 0 |
| 32, 36 | Contents class section 0, offset to first character of `hkRootLevelContainer` |
| 40 | `hk_2010.2.0-r1` followed by bytes `00 ff` |
| 56, 60 | 0 and `0xffffffff` |

Each section header has a 19-byte zero-padded name, one `ff` byte, then seven words. The first is the absolute file offset of the section. The remaining words are **relative to that section** and give the starts of local fixups, global fixups, virtual fixups, exports, imports and finally the end of the section. Align section starts and each table start to 16 bytes. Use `ff` padding after class names and fixup records.

Section 0, `__classnames__`, starts at 208. For each entry append its signature word, byte `09`, class name in the American Standard Code for Information Interchange (ASCII) and terminating zero. Record the offset of the first letter. The sample uses the following order. Keep the reflection entries, then emit each used object class once. All six relative offsets equal the padded class table size.

```text
75585ef6  hkClass
5c7ea4c2  hkClassMember
8a3609cf  hkClassEnum
ce6f8a6c  hkClassEnumItem
2772c11e  hkRootLevelContainer
c2a461e4  hkpPhysicsData
ff724c17  hkpPhysicsSystem
75f8d805  hkpRigidBody
dd0b1fd3  hkpCapsuleShape
5ba0a5f7  hkpConvexTranslateShape
0795d9fa  hkpSphereShape
034eba5f  hkpConstraintInstance
8fb5dd29  hkpRagdollConstraintData
7c15bb6b  hkpLimitedHingeConstraintData
```

Section 1, `__types__`, is empty. Section 2, `__data__`, starts at the same file offset. Write the root object first, then its payloads and referenced objects. Align each object to 16. Record its class and start before processing its references. All pointer slots in object bytes initially contain zero. After allocating all objects, emit these tables. Each record uses signed 32-bit fields for **both** pointer widths.

| Table | Record and meaning |
|---|---|
| Local | `source, target` within section 2. Array storage and strings |
| Global | `source, 2, target`. Pointer to another object in section 2 |
| Virtual | `objectStart, 0, classNameOffset`. One record per object so Havok can finish it by class |
| Exports and imports | Empty. Both offsets equal the section end |

Skip padding records with first word `-1` while reading. Count only complete records. See `hkNativePackfileUtils`. In the installed files the root class offset is 75, the class table occupies 320 bytes and section 2 starts at 528. Both contain 51 local, 92 global and 65 virtual entries. The six relative offsets in section 2 are as follows.

```text
4    15872  16288  17392  18176  18176  18176
8    20208  20624  21728  22512  22512  22512
```

### Object graph

Each offset pair below gives **4-byte / 8-byte pointer** layouts relative to the start of the named object. Begin with zeroed storage. An array has a pointer slot, signed count and unsigned `count | 0x80000000`. A nonempty array gets a local fixup to its contiguous payload. For a pointer array add a global fixup for each payload slot. Strings have a local fixup to zero-terminated bytes. Leave empty pointers without a fixup. Use zeroed referenced-object headers of 8 / 16 bytes where present.

| Object | Fields |
|---|---|
| `hkRootLevelContainer` | Array at 0 with one named variant. Its payload has three consecutive pointers to the string `Physics Data`, the string `hkpPhysicsData` and the physics data object |
| `hkpPhysicsData` | Null world configuration at 8 / 16. Pointer array at 12 / 24 with one system |
| `hkpPhysicsSystem` | Body array 8 / 16, constraint array 20 / 32, empty actions 32 / 48, empty phantoms 44 / 64. Name pointer 56 / 80 to `Default Physics System`, zero user data 60 / 88, active byte 1 at 64 / 96 |
| `hkpConstraintInstance` | Null owner. Global fixups for data 12 / 24, child A 20 / 40 and parent B 24 / 48. Null modifiers. Bytes `01 01 00` starting at 28 / 56 for priority, runtime and remapping. Empty listeners. Name pointer 40 / 80 to the child name. Reserve 64 / 112 bytes before strings |

For example, the installed 4-byte file has the root at section offset 0, local fixup `0 → 16` to the variant, local fixups `16 → 28` and `20 → 48` to its strings and global fixup `24 → (2,64)` to the physics data. Its systems array has local fixup `76 → 96` and global fixup `96 → (2,112)`. The body and constraint pointer arrays begin at 192 and 256. The first constraint instance starts at 10016 and points to data at 10096, child at 992 and parent at 352. Recompute all of these positions when names or counts change.

### Body and shape data

The writer starts with the shared defaults in `HkpRigidBody.ForBreakableBody` and overrides quality, restitution, deactivation class, key count, penetration depth, transform and inertia for a ragdoll. Use the typed writers in `Packfile/HkShapes.cs`. The following offsets give checks on their output.

| Shape | Stored fields |
|---|---|
| `hkpCapsuleShape` | Radius float at 16 / 32. Endpoint vectors at 32 / 48 and 48 / 64, each `(x,y,z,radius)`. Object span 64 / 80 |
| `hkpSphereShape` | Radius at 16 / 32. Centred at body origin. Object span 32 / 48 |
| `hkpConvexTranslateShape` | Same radius at 16 / 32, global fixup at 24 / 48 to the sphere, centre vector at 32 / 64 with fourth component zero. Object span 48 / 80 |

Use one distinct top-level shape per body. The manager writes the reordered body index into that shape's user data. Sharing a shape would overwrite a previous body's index.

For a new body reserve 544 / 720 bytes before the local payloads, with global shape pointer 16 / 32, local name pointer 120 / 176 and properties array at 124 / 184. Set the single property to four words `0x2001, 0, 0, 0`. Use the following values from the installed bodies. Start other scalar fields at zero, including velocities, filter info, restitution and saved quality index. The sampled saved quality index varies, so zero here is a proposed default. On replacement preserve existing scalar settings unless they depend on changed geometry. Use Rime's empty array writer even when count is zero.

| Fields in `HkpRigidBody` | Values in order |
|---|---|
| `ShapeKey`, `ForceCollideOntoPpu`, `BroadPhaseType`, `ObjectQualityType` | `0xffffffff, 8, 1, 4` |
| `ResponseType`, `Friction`, `DamageMultiplier` | `1, 0.5, 1` |
| `StorageIndex`, `ContactPointCallbackDelay`, `Uid`, `NpData` | `0xffff, 0xffff, 0xffffffff, 0xffffffff` |
| `SpuCollisionCallbackEventFilter`, `SpuCollisionCallbackUserFilter` | `3, 1` |
| `MotionType` at 232 / 352 | 3 for a capsule, 2 for a sphere |
| `DeactivationIntegrateCounter`, `DeactivationNumInactiveFrames` | `15` and `[0xc000,0xc000]` |
| `LinearDamping`, `AngularDamping`, `TimeFactor`, `GravityFactor` | Raw 16-bit words `0, 0x3d4c, 0x3f80, 0x3f80` |
| `MaxLinearVelocity`, `MaxAngularVelocity`, `DeactivationClass` | `127, 127, 2` |

For the primitive in body coordinates with endpoints `a,b` and radius `r`, compute `c = (a+b)/2` and half extents `h = abs(b-a)/2 + (r,r,r)`. For a translated sphere use its centre for both endpoints. Write `AllowedPenetrationDepth = 0.4 * min(h)` at 92 / 136 and `ObjectRadius = length(h)` at 400 / 528. Those formulas reproduce all sampled bodies to six decimal places.

Write `MotionStateVectors` starting at 240 / 368. Each is four single-precision floats. Use the model-space body transform `(R,t)`, not the local transform relative to the parent.

| Vector indices | Initial values |
|---|---|
| 0, 1, 2 | Orthonormal columns of `R`, fourth components zero |
| 3 | `(t,1)` |
| 4 and 5 | Swept centres at rest, both `(R*c+t,0)` |
| 6 and 7 | Same normalized quaternion for `R` in `x,y,z,w` order |
| 8 | `(c,0)` |
| 9 | Zero delta angle |

Write `InertiaAndMassInv` at 416 / 544. Use a finite positive mass `m`. The fourth component is `1/m`. The first three components in each sampled body are equal. For new bodies the proposed writer can compute box inertia directly because `RagdollEntity` clones the instance and replaces local inertia from its shape bounds and saved mass. Use `3 / (m * (h.y² + h.z²))` for the first inverse inertia and cycle the axes for the other two. Preserve imported inertia on an unchanged body.

For a capsule from `(0,0,0)` to `(0,0.4,0)` with radius 0.08 and mass 5, use centre `(0,0.2,0)`, half extents `(0.08,0.28,0.08)`, radius field `ObjectRadius ≈ 0.3019933774`, penetration depth 0.032 and proposed inverse vector `(7.0754716981,46.875,7.0754716981,0.2)`.

### Constraint data

Write a passive joint with no motor pointers. An atom is one instruction in Havok's packed constraint data. The following tables give the fixed words needed to emit the observed atom sequences without copying another model. Start with zero bytes through the indicated span. Hexadecimal words are **numeric unsigned 32-bit values** to write little-endian. Symbols in the same rows are floats. Offsets are relative to the constraint **data**, separate from its instance. These two passive records have no outgoing fixups.

In Blender store a rigid frame at the child origin. For a ragdoll joint its first axis controls twist, its second sets the plane and its third is their cross product. For a hinge use the axle, a perpendicular and their cross product. Project the artist's second vector off the first before normalizing. Reject degenerate axes. Use the same model-space frame for both sides.

```text
u = normalize(axis)
v = normalize(second - u * dot(u,second))
W = columns(u, v, cross(u,v), childOrigin)
A = inverse(childModel)  * W
B = inverse(parentModel) * W
```

Write each frame as three basis columns and one translation column with four floats per column and unused fourth components zero. Check `childModel * A` and `parentModel * B` coincide. In this construction A has zero translation. Havok's `setInWorldSpace` and `isValid` are in `hkpRagdollConstraintData` and `hkpLimitedHingeConstraintData`. Both expect orthonormal rotations within 0.001. Store all angles in radians. A Blender control can display degrees.

| Common offset 4 / 8 | Contents |
|---|---|
| 16 / 32 | `00000002`, set local transforms |
| 32 / 48 | Frame A |
| 96 / 112 | Frame B |
| 160 / 176 | `00010017 5f7ffff0`, stabilization enabled |

For `hkpRagdollConstraintData` reserve 352 / 384 bytes. Expose lower and upper twist, maximum cone and lower and upper plane angles. Require ordered intervals and `0 ≤ coneMax < π`. The minimum cone angle is the sentinel `-100.0`. Changing the sentinel makes `isValid` return false.

| Offset 4 / 8 | Consecutive words or columns |
|---|---|
| 176 / 192 | `00000013 00640060`, disabled ragdoll motors |
| 192 / 208 | Copy the three rotation columns of frame B into the motor target |
| 256 / 288 | `00010011 00000003 40000000`, angular friction |
| 268 / 300 | `0001000f 00000001 twistMin twistMax 3f4ccccd` |
| 288 / 320 | `00010010 00380000 c2c80000 coneMax 3f4ccccd` |
| 308 / 340 | `00010010 00000101 planeMin planeMax 3f4ccccd` |
| 328 / 360 | `00000005 00000030 7f7fffee`, ball and socket |

For `hkpLimitedHingeConstraintData` reserve 256 / 272 bytes. Expose an ordered pair of angular limits. Keep the angular limit enabled and motor disabled.

| Offset 4 / 8 | Consecutive words |
|---|---|
| 176 / 192 | `00000012 00440040 00000010`, disabled hinge motor |
| 196 / 216 | `00010011 00000001 40000000`, angular friction |
| 208 / 228 | `0001000e hingeMin hingeMax 3f800000` |
| 224 / 244 | `0000000c`, two angular axes |
| 228 / 248 | `00000005 00000030 7f7fffee`, ball and socket |

The friction word `40000000` follows the first sampled joint and both hinges. Some other joints store different torque. At load the manager sets maximum friction torque to 1.5 and angular limits tau factor to 1 on both classes, and sets constraint priority to `PRIORITY_TOI`. Keep those controls out of the editor. It also sets the moving quality and maximum linear velocity. Preserve an unsupported constraint on an untouched resource by reusing the whole resource. Do not copy opaque object bytes into a rebuilt graph without understanding their fixups.

As a numeric check the installed first joint has `r_LeftUpLeg` as A and `r_Hips` as B. Its twist interval is approximately `[-0.6109,0.3491]`, cone maximum `0.6981` and plane interval `[-0.2618,0.2618]`. Both arm roll hinges use approximately `[-0.3491,0.3491]`. Verify these values in both widths before using the reader to inspect replacements.

## Bind to animation and package

Write a `RagdollAsset` with `Name` matching the resource path. Use the `PhysicsAssets` schema. Rime's `animations/settings/ragdolls/ragdoll01.json` has `MaterialPair = null` and `UseServerRagdoll = true`. Preserve server policy when replacing an asset. The manager initially fills the per-body material array from its default material. It derives body names from the physical skeleton, independently of the capsule list.

Populate `RagdollComponentData` on the consuming soldier. Reference the same `SkeletonAsset` and `SkeletonCollisionData` as the animation and bone collision paths, then the new `RagdollAsset`. Set `LeftLegBoneName` and `RightLegBoneName` to the unprefixed render names. Rime's `characters/soldiers/mpsoldier.json` uses `LeftLeg` and `RightLeg`. Resolve both leg names and the skeleton's `HipBoneName` and `HeadBoneName` against the physical map. `RagdollComponent::create` indexes the leg conversion entries and requests the hip and head mappings.

Use [graph authoring](animation-graphs.md) for the `Binding` references defined by `RagdollBinding` and `RagdollGS` in the `ComponentData` schema. The directions below are from the component's perspective.

| Reads from graph | Writes to graph |
|---|---|
| `RagdollBlend` float, `RagdollForceBlendDisabled` boolean | `RagdollOnBack` boolean, `RagdollActiveTime` float, `RagdollFullyBlendedIn` boolean |

For a new graph bind these to matching value assets. Preserve unused references on replacement. The component copies the animation pose into the physical skeleton, then writes a blended pose through the conversion map. `RagdollComponent::postUpdate` also depends on the soldier activation callback and replication state. A blend value alone does not attach physics to a generic animated model. For a model outside this component path, baked motion can use the normal clip writer. Live simulation on another entity type would need a consumer that creates the ragdoll, seeds it from the pose, handles activation and copies mapped poses back. Treat that integration separately from the native writer.

Submit the asset partition, the same-name resource and its metadata to Rime as described in Blender export. Include new collision and skeleton partitions, graph dependencies and the consuming component edits. Reuse mounted dependencies by reference. No extra physics wrapper or chunk is needed for this resource. A bone-only edit can ship just the changed partition when all incoming references remain valid.

For implementation verification, reopen each generated file independently. Resolve the root by class name, traverse the pointer arrays, compare body names, shape handles, joint frames and limits across widths and reconstruct the tree in Havok order. During a game check, compare an animated pose and the first simulated pose for a jump at the hip or a rotated child. Inspect the capsule centres in both detail modes. Verify activation, blend back to animation and unload. The format observations here do not establish that a newly serialized file passes those runtime checks.
