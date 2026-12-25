# From a Blender action to a playable model

Use the raw codec to export a sampled action without adding a decoder to the game. Blender evaluates the pose. Rime builds the native object graph. Both must use the same [ordered joint list](animation-rig.md).

Follow the [sampling contract](#sampling-contract), [pack the channels](#channel-order-and-data-bytes) and [write the records](#native-object-records). To test an exporter with an existing rig, start by [replacing the flag action](#replacing-a-compressed-action).

## Sampling contract

Save the armature, action, applicable action slot, first and last frame, sample rate and root-motion policy in each Blender action entry. Include the last frame in the export. A loop can then end at the starting pose while its trajectory advances by one cycle.

1. Save the scene frame and subframe, animation action and slot, pose mode and non-linear animation track state. Restore them even if export fails. Isolate the action, leave constraints and drivers active, and evaluate in pose mode. Keyed location and Euler curves alone omit the evaluated motion.
2. Compute `sceneRate = fps / fps_base` and `duration = (last-first)/sceneRate`. Choose the rate that preserves both endpoints.

   - For a nonzero duration, use `intervals = max(1, round(duration * requestedRate))` and `rate = intervals / duration`. This preserves fractional endpoint times.
   - For a single pose, set `intervals=1`, `rate=requestedRate` and `duration=1/rate`. Read the same pose twice.

   Playback uses unsigned 16-bit time keys. Reject counts above 65535 intervals. Report the action name and range and suggest a lower sampling rate or separate actions.
3. For each sample i from zero through intervals, compute `frame = first + i*(last-first)/intervals`. Set the integer floor and remaining subframe. Evaluate the armature, read pose bone matrices in armature space and copy the values before advancing time. Include animated object transforms relative to a fixed export root. Using a moving object as its own reference cancels that motion.
4. Use the same axis correction and scale as the bind pose. In column notation let `B[j]` be the imported Blender rest matrix in export space, `G[j]` the original game model rest matrix and `convert` the basis conversion including translation units.

   At import store `A[j] = inverse(convert(B[j])) * G[j]` permanently. For a newly authored bone with no import correction use identity. Compute `M[j,t] = convert(evaluated[j,t]) * A[j]`. This cancels Blender bone roll introduced by import.

   Apply trajectory extraction to the absolute samples before deriving locals.
5. For each joint take the transform relative to its actual exported parent. Use the root convention of the selected rig. Decompose to translation, normalized quaternion and scale. Compare recomposition to the input matrix.

   Report the first bone and time with shear, reflection or unsupported nonuniform animated scale. The standard render pose path uses a scalar scale. Avoid silently averaging the components.
6. For every quaternion track negate the current quaternion if its dot product with the preceding stored sample is negative. Convert Blender's w,x,y,z representation to x,y,z,w. Compare loop endpoints as orientations, allowing opposite quaternion signs.

   If a full turn ends at the antipode, retain continuous samples through the endpoint. Removing that endpoint and interpolating directly across the sign change can produce a zero quaternion.

Use absolute local samples initially. `AnimationAsset.Additive` also changes default-pose handling in `ChannelDofMap::InternalCreate`. Enabling that bit on absolute samples gives the wrong result. For a Blender additive layer, evaluate it on the selected reference action and export the combined absolute action.

Preserve native additive payloads and their base controllers untouched when copying existing content.

## Channel order and data bytes

A degree of freedom is one typed slot in a rig layout. The map goes from payload channel to flat target slot. Build the map from the clip's `Target.LayoutAssets`, independently of memory offsets in the compiled pose.

```text
flat = empty map
base = 0
for layout in target.LayoutAssets in stored order
    for slot in layout by numeric slot id
        flat[layout.key, slot.id] = base + slot.id
    base += layout.maximumSlot + 1

channels = animated quaternion slots, then vector slots, then float slots
indices = [flat[channel.layout, channel.slot] for channel in channels]
if maximum(indices) <= 255
    StorageType = 1
    IndexData = bytes(indices)
else
    StorageType = 2
    IndexData = concatenate unsigned high byte then low byte for each index
```

### Account for gaps and runtime slots

Slots missing in a sparse layout still consume numbering. `DeltaTrajLayoutAsset` creates eight slots at runtime even though its serialized schema has no ordinary fields. Count them, leave them unwritten and let the rig operation calculate them.

For the first exporter, include every ordinary scale, quaternion and translation track. A later constant-track optimization may omit a track only if its value equals the corresponding rig default for every sample.

Bind both trajectory rotation and translation when extracting motion.

### Compare the flag map with a fresh export

The flag's target key 4 lists layouts 6, 5, 7 and 8. Their flat ranges are scales 0–19, delta trajectory 20–27, quaternions 28–47 and translations 48–67. Its compressed map is 28–47, then 49, then 0–19, then 48 and 50–67.

The translation at 49 is deliberately out of numeric order. A fresh raw clip can instead use 28–47, 0–19, 48–67 if the payload follows that same order. Check that the mapped slot type matches the payload type.

A slot number of 256 encodes as `01 00` in storage type 2. The surrounding little-endian array descriptor counts bytes.

### Write one frame at a time

For Q quaternion, V vector and F scalar tracks write the following for each frame. All offsets in this algorithm are in floats.

```text
stride = (4*Q + 4*V + F + 3) & ~3
data = zeroes(sampleCount * stride)
for frame in chronological order
    cursor = frame.index * stride
    for rotation in quaternion order
        write x,y,z,w at cursor
        cursor += 4
    for vector in vector order
        write x,y,z,0 at cursor
        cursor += 4
    for scalar in float order
        write value at cursor
        cursor += 1
```

`RawCodec::Compress` transposes its channel-major input into this frame-major output. Do not transpose again. The evaluator reads vectors with a four-float stride. It copies defaults, normalizes interpolated quaternions and linearly interpolates vectors and scalars.

Never put a scalar in a vector's spare lane. Emit each float in the block byte order. For the flag example with 20 quaternion and 40 vector tracks at 30 samples per second through frame 68, the array holds 69 frames of 240 floats, or 16,560 floats and 66,240 bytes before descriptors and keys.

The controller duration stays 136 ticks.

## Native object records

These are measured field offsets in the Win32 `s_basicassets` reflection. Sizes are unpadded data bytes, excluding the `LayoutData` header. For an object at body offset P, add its own `DataOffset` to P before adding a field offset.

Use the layout dictionary to write them. Treat the offsets below as checks against accidental substitution of another game version. See [bank serialization](animation-bank.md) for descriptor and pointer encoding.

Use `Instance.Create(layout)` for each top-level and base object. Supply dynamic arrays as `List<object?>`. Set `__name` and `__guid` on the top-level object. Set the nested base's name empty and GUID null. A GUID reference is a value, while `__base` is a pointer to another object in the same data block. In the following records an omitted base is null.

| Runtime layout | Hash | Size | Offsets of name, base, GUID |
|---|---|---:|---|
| ChannelToDofAsset | 0xc9dedb8f | 60 | 16, 32, 40 |
| RawAnimationAsset | 0x5497013c | 89 | 32, 48, 56 |
| AnimationAsset | 0xceafe7c0 | 71 | 0, 16, 24 |
| ControllerAsset | 0x9792444b | 56 | 0, 16, 24 |
| ClipControllerAsset | 0xfc431be4 | 89 | 0, 16, 24 |
| ClipInitParam | 0x73587f6f | 44 | 0, 16, 24 |
| LoopingControllerAsset | 0xb7c81789 | 85 | 0, 16, 24 |

Build these records in memory before assigning final bank indices.

- `ChannelToDofAsset` has slot 0 `StorageType` as unsigned word at 56 and slot 1 `IndexData` as a byte-array descriptor at 0. No base. Its key is the import target of the animation base.
- `AnimationAsset` has slots 0–5 in this order. Write `CodecType` as unsigned word `0x52415720` at 56, `AnimId` as unsigned word at 60, `TrimOffset` as float at 64, `EndFrame` as unsigned short at 68, `Additive` as a byte at 70 and the channel map GUID at 40.

  Preserve an existing animation identifier on replacement. For new clips allocate a stable distinct 32-bit value within the authored set. The factory copies this field separately from the bank key. Set trim to zero for freshly baked ranges.
- `RawAnimationAsset` owns the above base. Slots 0 and 1 are `KeyTimes` at 0 and `Data` at 16. Slots 2–5 are unsigned words `FloatCount` at 72, `Vec3Count` at 76, `QuatCount` at 80 and `NumKeys` at 84.

  Slot 6 `Cycle` is a byte at 88. Write explicit key times zero through intervals, `NumKeys=sampleCount` and `EndFrame=intervals`. The layout calls each key `Int16`. Rime's `DataBlob.WriteElement` converts to signed short.

  Reinterpret the unsigned key bits as a signed short before passing them to Rime. The engine copies the bytes to unsigned shorts.
- `ControllerAsset` supplies `TagCollectionSet` at 40. Use a null GUID for an untagged action. Both clip and loop contain a separate instance of this base. Neither points to the other as its base.
- `ClipControllerAsset` has target and animation GUIDs at 40 and 56. Slot 2 is a gap. Slots 3–5 are floats `NumTicks=duration*60` at 72, `FPS=rate` at 76 and `FPSScale=rate/60` at 80. Slot 6 is the `DeltaTrajectory` byte at 88.

  Slot 7 is `Distance` as float at 84. Use zero for stationary actions. For an authored distance-driven controller derive distance from its exported trajectory in metres. The registration order differs from byte order.
- `ClipInitParam` has `StartTick` as float at 40. Set zero unless starting inside the action. `LoopingControllerAsset` takes the clip GUID at 40 and initialization tag GUID at 56. Slots 2–5 are `IsLoopControl` byte at 84 and floats `StartTime` at 72, `LoopStartTime` at 76 and `LoopEndTime` at 80. Set false, zero, zero and the subject duration for a full loop.

### Raw block to compare against

This is the first `RawAnimationAsset` in the base `Globals.sb` resource `animations/antanimations/s_basicassets`. File positions below are in the decompressed resource. The block at `0x11fa5e8` starts with `GD.DATAl`, length `0x7b98` and relocation position `0x7b84`.

The name is `KLR650_Aim360 Anim`. The nested animation at `0x11fa688` has codec `0x52415720`, identifier 3518758398, zero trim, end frame 60 and additive false. Keys at `0x11fa6f0` are consecutive 0–60.

Data starts at `0x11fa76c`. The counts are 23 quaternions, 9 vectors, no scalars, 61 keys and cycle false. The stride is 128 floats and the array count is 7808. The first rotation is approximately `(0,-0.70710653,0,0.70710701)`.

The relocation words in that block are `4, 0x48, 0x50, 0x28, 0x38`. The first is a count. The fields point to the name, base, keys and data. A writer may place payloads differently. Compare the resolved fields and all sample values. Do not reuse the global package's GUID convention inside a model set.

### Replacing a compressed action

Use the installed flag as a replacement test. Its reflection lacks the raw layout, so you also need the static bank.

1. Parse the flag with `AnimationSetBank.Deserialize`. Keep all support objects. Resolve index 18 to key 24 and its `Anim` to key 25.
2. Replace the object at index 25 with a raw record. Keep key 25 and the original base's `AnimId`. Update the codec and counts.
3. Check whether another animation uses the map at index 31, key 32. If so, append a private map and update the new base. Otherwise rebuild the existing map.
4. Keep the loop at index 19, key 26, and its tag at index 26, key 27. Update ticks and loop endpoints together.
5. Gather reflection again with the raw layout from the static bank.

The original compressed flag stores 55 keys through frame 68. Those sparse key indices do not determine the sample count of a newly baked action. To keep an unedited compressed animation, retain its original object, base, map and references. Re-encoding edited actions as raw avoids implementing a separate compressor for every legacy codec.

## Time, looping and root motion

### Choose a single wrap convention

Use `Cycle=false` with an explicit endpoint and the loop controller above as the default. The native flag uses this arrangement. `RawAnimation::FindKey` clamps outside the range. Inside, it finds adjacent key times A and B and weights by `(sampleTime-A)/(B-A)`.

`RawClipNode::Create` adds trim to ticks times the controller scale. A pair of samples at 30 frames per second spans two ticks. At tick one a translation from zero to one must yield 0.5. Reject duplicate key times.

For an existing `Cycle=true` clip the raw sampler instead wraps modulo `EndFrame+1` and the last-to-first interval uses the fractional time. Do not add a second duplicate endpoint to that representation.

`LoopingController::Update` uses the subject's remaining time unless loop control is enabled. For a subrange require `0 <= LoopStartTime < LoopEndTime <= NumTicks` and a first start before the end. On a wrap it evaluates the remaining interval, resets phase and optionally seeks to the loop start.

With a delta binding it concatenates the tail and next interval. Preserve accumulated travel at the endpoint of a locomotion clip. Resetting the last trajectory sample to the origin introduces backward motion.

### Extract a trajectory once

For in-place playback, leave trajectory channels at their defaults and set `DeltaTrajectory=0`. If an imported rig already has an independent trajectory track, export it directly. Otherwise use this procedure to extract motion from an explicit source bone.

1. Compute displacement relative to the initial model transform, `D(t)=M(t)*inverse(M(0))`. For horizontal motion, project displacement onto the ground plane and extract continuous yaw about the game up axis.
2. Put the motion on the trajectory joint in its parent frame. Keep the original absolute samples of visual bones. Set the trajectory helper's model matrix to D before calculating local transforms.
3. For each direct visual child, the local calculation now gives `inverse(D) * M(child)`. Deeper local transforms stay unchanged. Stripping D from the samples as well would remove the motion twice.
4. Recombine the trajectory and residual and compare the result to every original model transform.

`ClipControllerAsset::IsDeltaTrajectory` tests nonzero. Its mask tests bit 1. Use 1 for full motion and 3 for the masked case. `RawClipNode_ComputeDeltaTrajectory` rotates the translation difference into the preceding orientation's frame and multiplies the conjugate of the previous rotation by the current one.

The mask clears quaternion x and z components. It does not remove vertical translation. Select vertical travel explicitly in Blender. Enabling extraction produces rig data. The owning entity still decides how to move the world object.

## Binding the prefab and verifying playback

Write `AntAnimationSetAsset` with the external skeleton partition/instance pair, final actor and scene matrix indices and equally sized controller arrays. Each entry is an index into the built bank. For a persistent state machine put its compiled root in the looping array and set the entity's `Looping` true.

The graph manages its own state loops. For an ordinary action put the clip in the one-shot array and the wrapper in the looping array.

### Connect the prefab to the pose relay

Use the `ScriptedAnimationData` schema and Rime's `bin/bf3-ebx-json/animations/characters/sp/shared/objects/cloths/flags/flagnormalprefab.json` as the construction reference.

1. Create a `SpatialPrefabBlueprint` containing a `ReferenceObjectData` targeting the model blueprint and `ModelAnimationEntityData` targeting the set. Assign distinct instance GUIDs and set each `IndexInBlueprint` to its position in `Objects`.

   The reference object owns the placement transform. The model must resolve to a supported pose relay. The client handles `ClientStaticModelEntity`, `ClientPhysicsEntityWithPoseProvider` and `MeshProxyEntity`.
2. Add a link with the animation entity as source and the model reference as target. Use `SourceFieldId=453968090` from `fieldhash_SkinnedModel` and `TargetFieldId=0` as in the flag. Keep local references within the new partition. The animation set, model blueprint and skeleton have their own external reference pairs.
3. Start with client realm, world transform mode, entity space inactive, `ExternalTime=-1`, `PlayFirstFrame=false`, `ResetAfterStop=true`, an in-range `AnimationIndex` and `AutoStart=true`. The sample instead receives a delayed start event.

   Omit that event when using automatic start. The client selects by index, regardless of `DefaultAnimation` text. Disable animation culling during pose comparison.
4. Outside entity space, `ApplyRotationCompensation` turns the model by −1.5707964 radians around the up axis. The game has turned the whole pose by the same angle before, so a model with the flag stands turned by 180 degrees around its up axis and one without it by −90 degrees. The clips of the game's flags and curtains are made for the 180 degrees. Leave the flag off for a new model and turn its top joints by 90 degrees in the clips and in the rig. That is also right for a tilted model, which the flag turns around the wrong axis.

   In entity space the root mesh bone can drive placement. Supply valid trajectory, connect and root mesh names when using the model or entity-space paths. Keep `UseTraj2Ref` consistent with the chosen rig.
5. `ModelAnimationManager` reuses the entry for a target. Switching controllers is appropriate only for a compatible actor and rig. `Animatable::setController` asks for the controller interface, constructs it with the current pose and game-state table, then calls `ControllerFeature::SetController`.

   For an external scrub, supply seconds. The client divides by controller length and forces phase zero for the first-frame option. For a nonlooping entity phase 1 stops playback. A graph with no finite duration must leave external time disabled.
6. `ServerModelAnimationEntity::onInit` registers a slave with null actor, controller, scene and skeleton arguments. Do not promise independent server evaluation from a client prefab. For gameplay motion use the owning replicated entity and verify the shared pose route, instance seed, timing and collision transforms in both realms.

### Check the bank and playback independently

Use a decoder independent of the Blender action evaluator. For each channel, check the key count, stride, target type and map bounds. Compare local transforms at exact keys and interpolation at fractional ticks.

Check the first, last and wrap poses in game. If the decoded bank is correct but the pose never reaches the model, check the prefab link to the pose relay.
