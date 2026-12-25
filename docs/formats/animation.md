# Blender animation authoring for Battlefield 3

For a new Battlefield 3 model, export one `AntAnimationSetAsset` and an `AssetBank` resource at the same path. Bake Blender actions to raw clips and compile the graph into controllers in that bank. The model can play without changes to the global character project or the animation evaluator. Budget more storage for raw clips than for the game's compressed clips.

Start with [the construction sequence](#construction-sequence) to implement the exporter. To check a build, compare [the writer's output](#what-the-rime-writer-exports) with [the installed flag](#worked-reference-and-identifier-rules).

The examples use the base game's Win32 superbundle index and content-addressed storage catalog. Rime `7f38b655` for `Frostbite2_0` is the code baseline. The game's readers determine compatibility.

## What the Rime writer exports

### Prepare the bone list

When the Blender document includes bones, `build_asset` runs `AnimationBuilder` in `RimeLib.Animation.Frostbite2_0/Authoring`.

- Supply each bone's name, zero-based parent index (−1 for a root) and column-major model-space bind matrix. List parents first.
- Use at most 253 user bones and positive uniform bind scale. After replacing dots with underscores, names must be unique ASCII strings of at most 252 characters.
- The writer reserves indices 0 and 1 for `Reference` and `AITrajectory`. It adds two to every Blender joint index in the mesh and hierarchy and parents each Blender root to `AITrajectory`.

### Check the mesh palette and bind pose

`MeshBuilder` in `RimeLib.Mesh.Frostbite2_0` splits each material into draws with at most 60 distinct joints. Every skinned vertex stores four local palette indices and four normalized weight bytes. The writer distributes rounding error in order of largest remainder, then sorts weights and corresponding indices together.

It binds a rigid part in the same asset to `Reference`. The skeleton partition preserves both model and parent-relative matrices. The static model gets identity base transforms for the pose relay.

### Supply samples in playback order

`AnimationBankWriter` creates the rig, scene operations and one shared channel map. Each clip has an identifier, name, frame count, sample rate and flat array of samples. Iterate frames first, then Blender bones in skeleton order.

Each sample stores quaternion x, y, z, w followed by translation x, y, z and uniform scale. The writer adds identity helper tracks and emits full raw keys. A single frame is repeated once. An asset with no clips gets a stationary rest clip.

The game turns the pose of an animated model by a quarter turn around its up axis. The writer turns the joints without a parent the other way, in the clips and in the bind pose of the rig, so that the model stands as in Blender. The skeleton partition and the mesh keep the matrices of Blender.

Root motion stays in the pose. The current writer does not move the entity through extracted trajectory data.

### Place the animated prefab

For an animated asset, `AssetPartitions.Animate` in `RimeLib.Toolkit.Frostbite2_0/Authoring` replaces the primary object blueprint with a `SpatialPrefabBlueprint` under the same partition and instance identifiers.

Its `Objects` array contains a reference to the existing `StaticModelEntityData` and a reference to the new `ModelAnimationEntityData`. Add a link from the animation entity's `fieldhash_SkinnedModel` (453968090) to the model entity.

Place this single blueprint from `build.json`. Initialize both client entities on its bus. The animation entity starts the first looping action or the compiled state machine. Signal blend arrays, authored phase windows and timed signal writes remain design specifications.

## Worked reference and identifier rules

In `Data/Win32/Levels/MP_Subway/MP_Subway.sb`, resource `animations/characters/sp/shared/objects/cloths/flags/flagnormal_anim` has type `0x51a3c853`, zero resource metadata and 33,480 uncompressed bytes.

Its reflection table and 32 data blocks were walked. Rime's `bin/bf3-ebx-json` export of the same name selects actor 12, scene matrix 17, clip 18 and loop 19. Those positions contain the corresponding runtime types.

The clip has 136 ticks, 30 frames per second, scale 0.5 and delta trajectory 3. Its local key is `0x18`. The loop references that key. The compressed animation is at position 25 and the channel map at 31.

### Keep keys separate from bank positions

Keep three identifier spaces separate.

- Use globally unique identifiers (GUIDs) for partition and instance references.
- Use zero-based bank positions for EBX indices. Assign them after ordering all objects.
- Use local keys for references inside the bank. For a fresh set, assign dense, deterministic, nonzero keys. Store each key in the first little-endian word of a 16-byte GUID and zero the remaining bytes. All zeros means null.

Resolve every required target and interface offline. The deferred resolver indexes its array without a bounds check. `SimpleAssetResolver` uses the first word directly. `BaseAssetResolver::GuidToInt` and `AssetBank::addAsset` byte-swap the word for other purposes. During the static duplicate check, the private resolver returns null from `GetAsset`.

## Blender data and coordinate conversion

Use one armature as the export root. An action entry names a clip, action, frame range, sample rate, loop policy and trajectory source. Store persistent export names and partition/instance GUIDs on the asset, independent of display names.

Preserve imported bone names, order, rest axes and extra trajectory joints. For a fresh rig use parent-before-child order, unique names and a single root. Treat 255 as the invalid byte index. Reject missing joints even though the engine can remap one to joint zero.

### Convert evaluated poses

Use evaluated pose bones after constraints. Sample time in seconds from the scene frame rate including its base divisor. Convert Blender units to metres once. Use one basis matrix C for the armature, mesh, shapes and animation.

Proposed Blender Z-up to game Y-up mapping is `(x,z,-y)`. Confirm forward direction, unit scale and bone roll against a known asymmetric imported model before freezing the preset. Preserve any per-bone rest-axis correction from import.

Convert absolute rest and sampled matrices by basis conjugation, then compute local transforms as `inverse(parentModel) * childModel` in column-vector notation. Apply object transforms only once relative to the export root.

Reject shear and bake unsupported scale into geometry before skinning. Restore the user's active action, frame and pose after sampling.

### Generate both skeletons from one list

Write both skeletons from that single ordered list.

- The `SkeletonData` schema requires parallel `BoneNames`, `Hierarchy`, `LocalPose` and `ModelPose` arrays. Use −1 for the root. Write model bind transforms directly. The runtime computes their inverses. Keep gameplay bone names valid for the chosen entity.
- ANT `SkeletonAsset` holds `Joints` with `JointName`, `ParentIndex`, `JointType` and a separate `TrajJointIndex`. Use the joint kind and trajectory convention from a matching rig. Use `Reference` at zero and `AITrajectory` at one before deform joints. `AnimationSkeleton` indexes the map using a lookup of the literal `AITrajectory` before checking the invalid sentinel.
- Build `LayoutAsset.Slots` and `LayoutHierarchyAsset` for the rig and the clip target. Preserve the native type numbers and alignment of the corresponding scale, translation and quaternion slots. In the flag, qualified defaults include `Scales.joint1.s`, `Translations.joint1.t` and `Quaternions.joint1.q`.

  Generate each slot and its qualified default together. Populate `RigAsset.Skeleton`, `DofSetLists`, `DefaultVector3Values`, `DefaultVector4Values`, `DeltaTrajDofSet` and the feature collection. Use the converted rest pose for a fresh ordinary absolute clip.

  Preserve separate defaults on import. Verify the default pose with every channel omitted.
- Reuse the model actor setup as a structural template. Regenerate references to the rig, primary rig feature, controller and model features, feature collections, animatable, configuration and actor. Preserve the scene matrix order for controller update and rig operation list update.

  Delta trajectory belongs inside the rig operation list. Clone reachable support objects and remap all imports. Never keep a template joint count, channel list or default transform when changing the skeleton.

## Construction sequence

1. Read [the binary contract](animation-bank.md) and use the layouts verified against installed data. Keep Generic Data layouts separate from the rig's pose layouts.
2. Build [the skeleton, rig and actor](animation-rig.md) and retain a map from each logical joint channel to its flat slot. Create the scene operations once per set.
3. [Bake actions and write clip objects](animation-clips.md). This includes a real raw block, a worked replacement of the flag clip, root motion and prefab construction.
4. [Compile the controller graph](animation-graphs.md). Select the output controllers before assigning bank array indices. A plain action needs no state machine.
5. Freeze order, emit the set and bank, then bind the prefab and pack all referenced assets. See the Blender export contract for the common handoff.

## Write the bank and hand it to Rime

Use Rime’s existing `RimeLib.Animation/Frostbite/AnimationSetBank.cs` and `EA/GenericData/Archive.cs` serializers. Blender provides evaluated samples and rest matrices. MapEditor supplies the graph document for the same asset identifier.

Keep numeric arrays in contiguous binary buffers and names, shapes, references and offsets in a small JSON (JavaScript Object Notation) manifest. The same command can accept [mesh and collision data](meshes-and-collisions.md).

Leave bundle compression and catalog updates to Rime.

Use `GenericDataArchiver` and `Methods` as the reader contract.

1. After the package word write `GD.STRMl`, total stream byte size including its header and largest data block size as little-endian 32-bit words. Write one `GD.REFLl` followed by one `GD.DATAl` per top-level object. No RefPack compression is required. Each inner block starts with the eight-byte tag, total block size and relocation-table offset from the block start.
2. Source reflection from the installed model bank and the static bank for additional registered types. Reuse an intact reflection block when it covers all hashes. Otherwise gather the transitive slot layouts, deduplicate identical hashes, reject conflicting definitions and rebuild the collection.

   Its body starts with a 64-bit count and 64-bit layout offsets. Follow `Layout` for header, slot range including gaps, entries and string table. Remap nested layout pointers. Preserve registered hashes, flags, field offsets and alignment.

   A matching name alone is insufficient.
3. Build each data body separately. The observed root has 64-bit type marker `0x030E6205`, zero allocator, 64-bit layout hash slot, 32-bit reference count, 16-bit data offset, mutable byte and padding.

   Use the recorded data offset and slot offsets. Encode strings and variable arrays with capacity, count and 64-bit pointer, including the string terminator as in the source. Store nested base data in the same body.

   Use the nested element layout to calculate a variable array's stride. The array field itself describes the descriptor.
4. Write live pointer values as offsets from the body after the 16-byte block header. Append a 32-bit relocation count followed by 32-bit body offsets of the pointer **fields**. Include each live pointer once. Leave nulls and GUID imports out. Patch sizes and the block-relative relocation offset. Re-read all blocks and compare resolved references before packaging.
5. Submit the set and skeleton partitions with `BundleBuilder.WithPartition`, the same-name bank via `WithResource`, and the entity partition and dependencies in the intended bundle. Use `WithChunk` only for an actual chunk. Build in a separate output tree and remount that tree to check dependency closure.

### Rime differences and limits

`Frostbite/AntBankPatcher.cs` and `AssetBank.ArrayLocations` support fixed-size edits. They do not relocate a new graph. The claim in the `AssetBank.cs` comment that there is no writer is stale. Use `AnimationSetBank` for full rewrites.

`AntBankFile.Locate` looks for an `AntPackageAsset` and can miss the model-set root. Dispatch on the primary type and support `AntAnimationSetAsset` directly. Use package kind to choose chunk versus resource.

`PackageMeta.cs` reads an eighth static extension word, `StaticGuidToIntSize`. The installed `s_basicassets` has `ExtraBytes=0x1c` and the engine consumes seven words followed by the import map. Rime seeks back to the declared end, but can misinterpret the first map key as a byte count.

Bound parsing by the declared size. Rime's `StateFlowNodeControllerAsset` has alpha-only enum condition lists beyond the ten registered node slots and narrows the subject to a signal blend array. Use the engine controller interface and the registered slots.

Treat generated classes as views.

## Implementation checks

Test archive readback and playback separately.

1. Decode the flag and reproduce its object order and imports. Rewrite it unchanged, remount the result and compare decoded fields.
2. Replace one clip with raw samples. Compare the start, midpoint, last frame and wrap against Blender.
3. Export an asymmetric rig. Check the bind pose, joint transforms and skinning.
4. Exercise a two-state graph with a float blend, an interrupted transition, stop and restart, and a sublevel reload. Compare client and server root motion where applicable.
