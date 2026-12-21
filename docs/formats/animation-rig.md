# Building a model rig, actor and scene in an animation set

Use one export table to build the two skeletons required by the [animation exporter](animation.md). The object keys, fields and offsets here come from the installed Win32 `FlagNormal_Anim` resource in the base `MP_Subway` superbundle. The stored data and reader code were checked. Reusing the flag's actor structure for a new rig is a proposal that still needs a playback check.

The Frostbite `SkeletonAsset` partition supplies render bones and bind matrices. The ANT bank holds a separate `SkeletonAsset`, rig and pose layout. For each joint, record the render index, animation index, parent, exact exported name, bind matrices, default animation transform and corresponding Blender bone.

On import, keep both index orders and poses independently. Start with [joint selection](#from-a-blender-armature-to-the-joint-table) and [sampling](#transform-convention-and-sampling). Use the [binary field reference](#binary-field-reference) to check offsets and the [new model example](#worked-new-model) to check skinning.

## From a Blender armature to the joint table

1. Select the armature, export root and meshes. Retain every weighted joint, every joint used by constraints after baking, attachments, collision or gameplay, and each required ancestor. Keep imported identity and ordering on a replacement.

   For a new rig, walk parents before children in stable armature order. If a control drives a bone but needs no runtime transform, bake the resulting bone transform and omit the control. On omission recompute the local transform against the nearest retained parent.
2. For a new model, reserve index 0 for `Reference` and index 1 for `AITrajectory`. If missing, create the unweighted helpers in the export records without changing the armature. Parent each ordinary top-level joint to `AITrajectory`.

   Keep `Reference` stationary at identity. Use identity for `AITrajectory` during in-place playback. For an authored trajectory, assign sampled movement to this joint and remove it from its children's local matrices. Applying the movement to both the entity and skeleton moves the mesh twice.
3. Put `(-1,1)` in the reference joint's `(ParentIndex,JointType)` and `(0,0)` in the trajectory joint. Set `TrajJointIndex=1`. For ordinary bones use type 0. Preserve imported type 1 for null joints. The ANT rig skeleton defines `BONETYPE_BONE=0` and `BONETYPE_NULL=1`.

   `SkeletonAsset` builds children and siblings by scanning the parent indices in array order. It compares joint names with `Strcmp`.
4. Keep names unique even under case folding. Use explicit export names for Blender names with dots, for example `Hand.L` mapped to `Hand_L`. Report collisions for the artist to resolve. `Rig::BuildLayout` takes the substring before the first dot and compares the complete slot name with the joint name and a suffix.

   The slot name including its terminator must fit a 255-byte buffer. This leaves 252 encoded bytes for the joint name with a two-byte suffix. Reuse this mapping in mesh vertex groups, attachment names, rig defaults and collision.

   Leave the Blender names unchanged.
5. Reject missing trajectory names, cycles, duplicate joints, parents after their children and indices that use `0xff`. Include the literal name `AITrajectory`. The `AntAnimationSkeleton` constructor reads the conversion array after the name lookup but before checking for a missing index. The ANT trajectory index cannot replace the name.

   Limit the export to 255 joints including helpers. `AntPoseUpdater` stores shared job counts and parent indices in unsigned bytes. Apply the separate mesh palette limit to each subset.

The sample has 20 joints. `Reference` and `AITrajectory` precede `joint1` through `joint18`. All ordinary joints have parent 1. Its ANT skeleton is the object with local key 3. The partition `animations/characters/sp/shared/objects/cloths/flags/flagnormal_skeleton` in Rime's `bin/bf3-ebx-json` export has the same names and parent indices.

## Transform convention and sampling

Use Blender column-vector notation for the following algorithm. `C` maps Blender coordinates to model coordinates, including the scene unit conversion. Use the same `C` as the mesh. `A` is the transform from armature object space to the chosen export root.

Sample an animated object transform only if that object's motion belongs to the clip. When it belongs to the placed entity, keep it out of `A`. For an imported armature let `K[j]` be the constant local frame correction for bone j.

Use identity for a new armature.

```text
converted(M) = C * M * inverse(C)
rest[j] = converted(A_rest * bone[j].matrix_local)
K[j] = inverse(rest[j]) * importedModelPose[j]     if preserving imported axes
B[j] = rest[j] * K[j]
W[j,t] = converted(A_t * evaluatedPoseBone[j,t].matrix) * K[j]
bindLocal[j] = inverse(B[parent[j]]) * B[j]
sampleLocal[j,t] = inverse(W[parent[j],t]) * W[j,t]
```

Use identity for a missing parent's model matrix. Insert the reference and trajectory matrices into the model-space arrays before deriving locals. On a replacement, calculate `K` once at import from the original bind pose.

Editing the bind pose and recomputing `K` from the old asset would undo the edit. Preserve the matrix basis rather than reconstructing it from head and tail. A bone's roll is significant.

Write `BoneNames[j]`, `Hierarchy[j]`, `LocalPose[j]=bindLocal[j]` and `ModelPose[j]=B[j]` in the render skeleton. With a fixed identity reference the formulas match the engine's special parent-zero rule.

Rime's `RimeLib.Serialization.Frostbite2_0/fb/LinearTransform.cs` calls the vector at offset 0 `right`. `AntConversionUtils` copies `left` to the first axis without inversion. Write the first basis column to offset 0, the second to 16, the third to 32 and translation to 48 in the 64-byte transform.

Do not negate the first column because of the name discrepancy. Keep the existing partition serializer for vector padding and references.

Decompose each sampled local transform into scale, unit quaternion and translation. Write quaternion components x, y, z, w. Blender's quaternion component access by name avoids accidental w-first packing.

Check that recomposition reproduces the matrix. Bake static nonuniform object scale into the mesh and rig consistently. Report unsupported per-joint shear, reflections or animated nonuniform scale at the offending joint and frame.

`poseUpdateJobActual` copies only the x component of scale to the render pose. For a fresh model use uniform unit scale on the helper joints.

### Follow the pose job through the hierarchy

The pose job reads each animation joint via `m_renderToAntConversionMap`. It uses the local transform unchanged when the parent is invalid **or zero**. Otherwise it composes local with parent world in engine order, equivalent to parent world times local in the column notation above.

After completing that traversal it rotates the trajectory world transform about its up axis by `1.5707964` radians. `JobHelpers::rotate` performs this correction. Descendants have already been computed.

Do not apply a compensating rotation to the entire rig. Avoid skin weights on the helper. For `UseTraj2Ref=true` the job saves the translations of joints 0 and 1, resets their translation and scale during composition, restores the reference separately and adds trajectory translation to the other render transforms.

The pose interpolate job has the corresponding interpolated path. Start with `UseTraj2Ref=false` unless matching an existing rig.

### Distinguish bind pose from channel defaults

At bind pose a weighted vertex must stay in place. Compare each ordinary joint's displayed skin transform with `W[j,t] * inverse(B[j])` in column notation.

Use bind locals as animation defaults for a new absolute rig. Preserve the defaults from `RigAsset` on import. An omitted channel uses the rig default, while skinning inverts the render model pose.

For example, the flag stores approximately `(0.22460225,-0.65864968,-2.16122532)` in `Translations.joint1.t`. The matching Rime skeleton export gives approximately `(0,0.7535653,-2.7118263)` for `LocalPose[2].trans`. Copying one into the other would change the pose.

## Exact rig construction

The following local keys deliberately match the sample. They are identifiers in the first little-endian word of each 16-byte reference. Zero denotes a null reference. Use the remaining bytes as zeros for this profile.

Use the top-level object order in the next section if retaining the sample's partition indices. A new writer may assign other dense keys if it also rewrites every reference.

### Create the joint layouts

Create these layouts once, then refer to them by key. Each `LayoutAsset` has `NoReorder=false`, `MinAlignment=1` and its `Slots` array in animation joint order. Each entry holds a string and an unsigned 32-bit type hash. Here `J` denotes the exact joint name.

| Key | Layout name | Slot name | Type hash |
|---|---|---|---|
| 6 | Scales | `J.s` | `0x7a2e53c6` |
| 7 | Quaternions | `J.q` | `0x0000000e` |
| 8 | Translations | `J.t` | `0x7a2e5497` |

`LayoutAssetFactory` maps the two special hashes to the engine scale and translation types. A generic vector with the same width will fail the joint tests in `Rig::IsScale` and `IsTrans`. A quaternion likewise needs hash 14.

Create key 5 as `DeltaTrajLayoutAsset` named `DeltaTrajectory` with no positive slots or embedded `LayoutAsset` base. Its constructor creates the following eight runtime slots in order with reordering disabled and 16-byte alignment.

| Slot | Name | Type |
|---|---|---|
| 0 | deltaRotation | Quaternion |
| 1 | angularVelocity | Quaternion |
| 2 | angularAcceleration | Quaternion |
| 3 | deltaTranslation | Translation |
| 4 | velocity | Translation |
| 5 | acceleration | Translation |
| 6 | lastTranslation | Translation |
| 7 | lastRotation | Quaternion |

### Assemble the layout hierarchy

Build `LayoutHierarchyAsset` records with these reference arrays.

| Key | Name | LayoutAssets | Children |
|---|---|---|---|
| 4 | AntRig | 6, 5, 7, 8 | 9, 10, 11 |
| 9 | Scales | 6, 5 | empty |
| 10 | Quaternions | 7 | empty |
| 11 | Translations | 8 | empty |

`RigAsset::CollectLayouts` recursively collects distinct layout objects. `Rig::BuildLayout` compiles the joint slots into scale, quaternion and translation at `3*j`, `3*j+1` and `3*j+2`. A clip uses a different index space. `ChannelDofMap::InternalCreate` visits only the clip target's direct layout list in order. With key 4 as `Target` and N joints the flat indices are as follows.

```text
scale(j)       = j
delta(k)       = N + k
quaternion(j)  = N + 8 + j
translation(j) = 2*N + 8 + j
```

Keep the delta slots in the numbering even for an in-place clip. Do not sample those eight slots as bone channels. For the flag, the first 20 indices in `ChannelToDofAsset.IndexData` run from 28 through 47.

The next is 49, followed by 0 through 19, then 48 and 50 through 67. The sample places trajectory translation first among its vectors. Resolve the map in actual payload order instead of assuming vectors come in skeleton order.

### Set rig defaults

For `RigAsset` key 1 set `FeatureCollection=2`, `Skeleton=3`, `DofSetLists=[4]` and `DeltaTrajDofSet=5`. Key 2 is an empty `FeatureCollectionAsset` named `RigFeatures`. Create key 3 with the joint table above.

Leave `DefaultFloatValues` and `DefaultIntValues` empty for a bone-only rig. For each joint J append both of these records to `DefaultVector3Values` and one to `DefaultVector4Values`.

```text
DefaultDofVector3("Scales." + J + ".s", scale.xyz)
DefaultDofVector3("Translations." + J + ".t", translation.xyz)
DefaultDofVector4("Quaternions." + J + ".q", rotation.xyzw)
```

`RigAssetFactory::SetDefaultPose` copies these arrays. `DefaultPoseAsset::CopyTo` compares the fully qualified names, case sensitively. The default array order need not match flat channel indices. Use a unique fully qualified name for every populated slot.

## Build the actor and update sequence

The field names below are in schema slot order. References are local keys. Create objects in memory, assign keys, fill all references, then serialize. This permits the forward references used by the game. Use a valid zero reference for an absent optional object. An empty feature collection and a null feature collection have different meanings.

### Actor

| Key | Type | Field values |
|---|---|---|
| 12 | FeatureCollectionAsset | `FeatureAssets=[]`, named `DefaultFeatureSet` in the sample |
| 28 | PrimaryRigFeatureAsset | `Rig=1` |
| 29 | ControllerFeatureAsset | `ControllerAsset=0`, `ControllerInitParams=0` |
| 30 | ModelFeatureAsset | `Model=""` |
| 14 | FeatureCollectionAsset | `FeatureAssets=[28,29,30]` |
| 13 | AnimatableAsset | `FeatureCollection=14`, `DisablePoseUpdate=0`, `DisableControllerUpdate=0` |
| 31 | FeatureCollectionAsset | `FeatureAssets=[]` |
| 16 | AnimatableConfigAsset | `Parent=0`, `DefaultPose=0`, `StartPosition=(0,0,0)`, `StartRotation=(0,0,0,1)`, `PlayerScale=1`, `FeatureCollection=31`, `OverrideGameStateTarget=[]`, `OverrideGameStateData=[]` |
| 15 | ActorAsset | `AnimatableAsset=13`, `ConfigAsset=16`. Write an inline `ActorGroupAsset` as its base with zero key, empty name and null base. |

Key 12 has no incoming reference in this sample. Retain it when reproducing the object order. A fresh writer may omit it if it recalculates all partition indices. `AntSkeletonManager::addSkeletonRef` calls through the config's feature collection before falling back to the animatable's primary rig feature.

That is why key 31 exists. A config-level rig overrides the ordinary rig. `ActorAsset::CreateAnimatable` passes the configuration to the animatable asset. `AntAnimatable::init` obtains the pose and rig through `PrimaryRigFeature`.

The model entity supplies a root controller later via `Animatable::setController(const AntAsset*)`, which asks for the controller interface and installs the instance through `ControllerFeature`.

### Scene operations

| Key | Type | Field values |
|---|---|---|
| 18 | ControllerUpdateInitParamsAsset | `ControllerAsset=0`, `InitParams=0` |
| 17 | ControllerUpdate | `InitParams=18` |
| 20 | FloatAsset | `Default=0`, name `deltaTicks` |
| 19 | DeltaTrajectory | `DeltaTicks=20`, `VelocityMode=0` |
| 21 | RigOpListAsset | `DataRigOps` contains the single inline binding below |
| 22 | RigOpListUpdate | `RigOpListKey=21`, `RunOnSpuKey=true`, `NumJobs=0`, `MaxAnimatablesPerJob=0`, `QueueBatchSize=0` |
| 23 | SceneOpMatrixAsset | `SceneOpAssets=[17,22]`, `AnimatableAssets=[13]`, `CellInfo=[true,true]`, `DeltaTicks=20` |

### Bind scene operations

The binding and its parameter are inline structs inside key 21. The sample writes the following values.

```text
RigOpListBinding
    DataRigOpType       "DeltaTrajectory"
    DataRigOpKey        19
    DataParam           [one RigOpListBindingParam]
        DataDSLKey          0
        DataDSKey           5
        DataName            ""
        DataValueKey        0
        DataParameterName   "DeltaTrajectory"
    DataEnableKey       0
```

The ANT rig op list factory finds the operation by its registered name and the parameter by exact string comparison. It selects a layout hierarchy, single layout, game-state value or name in that order.

Here the single layout is key 5. The matrix runs the controller first and then the rig operation list. `DeltaTrajectory` runs inside that list. Placing key 19 directly in `SceneOpAssets` would ask it for the wrong interface.

`SceneOpMatrixAssetFactory` indexes `CellInfo[operation + animatable * operationCount]`. Emit exactly one boolean for every operation and animatable pair. The animatable reference here is key 13, distinct from actor key 15.

`AntSceneOpMatrix` obtains the writable delta-ticks instance from the matrix and can insert the engine pre-update and pose-update operations when it has an animated entity pointer. Do not duplicate those engine operations in the bank.

The matrix and rig operation must share the same tick signal.

### Controllers and top-level order

The flag stores a clip controller at key 24 with `Target=4`, `Anim=25`, `NumTicks=136`, `FPS=30`, `FPSScale=0.5`, `DeltaTrajectory=3` and `Distance=0`. Key 25 contains a compressed animation with a nested `AnimationAsset` base, `EndFrame=68` and `ChannelToDofAsset=32`.

The base has zero key and an empty name. Key 27 is `ClipInitParam` with `StartTick=0`. Key 26 is `LoopingControllerAsset` with `SubjectControllerAsset=24`, `SubjectInitParams=27`, `IsLoopControl=false`, start and loop start both zero, and `LoopEndTime=136`.

Both controller records include a nested `ControllerAsset` base with zero key, empty name and `TagCollectionSet=0`. There is no separate top-level base object.

For a new action use the raw codec and sampling rules in [the clip specification](animation-clips.md). Substitute the raw class, layout and payload for key 25, including its new codec type. Update the channel map, duration and trajectory policy together.

If using a distinct loop payload, allocate a new clip subject for the loop. Additional actions can share key 4 and may share key 32 only for the same channel order and membership.

The complete order of top-level keys in this fixture is

```text
1 3 4 9 6 5 10 7 11 8 12 13 15 17 19 21 22 23 24 26 2 14 16 18 20 25 27 30 29 28 31 32
```

Find key 15's **position** for `ActorAssetIndex`, key 23's for `SceneOpMatrixAssetIndex`, key 24's for `ClipAssetIndices[0]` and key 26's for `LoopingClipAssetIndices[0]`. The resulting zero-based indices are 12, 17, 18 and 19. A graph may replace a controller root. Recalculate indices and check each target's runtime interface after the final object ordering.

## Binary field reference

These offsets describe the flag's little-endian reflection data. Use the layout carried by each source bank when reading. For export check that the chosen layout hash and slots match the registered factory. The factories act on slot numbers. Field order in a generated class cannot determine the physical offsets.

Offsets are relative to the field payload, after following the object's `DataOffset`. Inline records begin at the array element itself. The stride column is the aligned size of the field payload alone.

It excludes any `LayoutData` header and out-of-line storage. The next column gives byte offsets of `__guid`, `__name` and `__base` in that order. Each remaining entry gives the field name, reflected type and byte offset.

Fields proceed by slot number from zero. Brackets mean an array descriptor.

| Layout | Hash in hex | Stride | Common offsets | Slots in order |
|---|---|---|---|---|
| ActorAsset | ea86d88e | 72 | 24, 0, 16 | AnimatableAsset Guid@40, ConfigAsset Guid@56 |
| ActorGroupAsset | 7c3d2ba2 | 40 | 24, 0, 16 | none |
| AnimatableAsset | 6b09d07b | 88 | 24, 0, 16 | FeatureCollection Guid@40, DisablePoseUpdate Guid@56, DisableControllerUpdate Guid@72 |
| AnimatableConfigAsset | 2cd72428 | 160 | 88, 64, 80 | Parent Guid@104, DefaultPose Guid@120, StartPosition Vector3@0, StartRotation Quaternion@16, PlayerScale Float@152, FeatureCollection Guid@136, OverrideGameStateTarget Guid[]@32, OverrideGameStateData Guid[]@48 |
| ChannelToDofAsset | c9dedb8f | 64 | 40, 16, 32 | StorageType UInt32@56, IndexData UInt8[]@0 |
| ControllerFeatureAsset | f267a05d | 72 | 24, 0, 16 | ControllerAsset Guid@40, ControllerInitParams Guid@56 |
| ControllerUpdate | 1ff9092c | 56 | 24, 0, 16 | InitParams Guid@40 |
| ControllerUpdateInitParamsAsset | 83a9a138 | 72 | 24, 0, 16 | ControllerAsset Guid@40, InitParams Guid@56 |
| DefaultDofFloat | 66aba23e | 24 | inline | DofName String@0, Value Float@16 |
| DefaultDofInt | e3dd398f | 24 | inline | DofName String@0, Value Int32@16 |
| DefaultDofVector3 | 63207a9d | 32 | inline | DofName String@16, Value Vector3@0 |
| DefaultDofVector4 | 7979b6c6 | 32 | inline | DofName String@16, Value Vector4@0 |
| DeltaTrajLayoutAsset | b2932a71 | 40 | 24, 0, 16 | none |
| DeltaTrajectory | 36dd7d3e | 64 | 24, 0, 16 | DeltaTicks Guid@40, VelocityMode UInt32@56 |
| FeatureCollectionAsset | a8465b62 | 56 | 40, 16, 32 | FeatureAssets Guid[]@0 |
| FloatAsset | 14d6960b | 48 | 24, 0, 16 | Default Float@40 |
| JointInfo | 4e369eac | 24 | inline | JointName String@0, ParentIndex Int32@16, JointType Int32@20 |
| LayoutAsset | 0fe4702a | 64 | 40, 0, 32 | NoReorder Bool@60, MinAlignment UInt32@56, Slots LayoutEntry[]@16 |
| LayoutEntry | 6ec49814 | 24 | inline | Name String@0, Type UInt32@16 |
| LayoutHierarchyAsset | 08dd313b | 72 | 56, 32, 48 | LayoutAssets Guid[]@0, Children Guid[]@16 |
| ModelFeatureAsset | fba3bbb0 | 56 | 40, 0, 32 | Model String@16 |
| PrimaryRigFeatureAsset | 8cd9e9c2 | 56 | 24, 0, 16 | Rig Guid@40 |
| RigAsset | 95c07894 | 168 | 104, 16, 96 | FeatureCollection Guid@120, Skeleton Guid@136, DofSetLists Guid[]@0, DefaultFloatValues DefaultDofFloat[]@48, DefaultIntValues DefaultDofInt[]@80, DefaultVector3Values DefaultDofVector3[]@32, DefaultVector4Values DefaultDofVector4[]@64, DeltaTrajDofSet Guid@152 |
| RigOpListAsset | e0e7b866 | 56 | 40, 0, 32 | DataRigOps RigOpListBinding[]@16 |
| RigOpListBinding | 9e0f8443 | 64 | inline | DataRigOpType String@0, DataRigOpKey Guid@32, DataParam RigOpListBindingParam[]@16, DataEnableKey Guid@48 |
| RigOpListBindingParam | a99f6406 | 80 | inline | DataDSLKey Guid@32, DataDSKey Guid@48, DataName String@0, DataValueKey Guid@64, DataParameterName String@16 |
| RigOpListUpdate | 6663dd97 | 72 | 24, 0, 16 | RigOpListKey Guid@40, RunOnSpuKey Bool@68, NumJobs UInt32@56, MaxAnimatablesPerJob UInt32@60, QueueBatchSize UInt32@64 |
| SceneOpMatrixAsset | ba6cb211 | 104 | 72, 48, 64 | SceneOpAssets Guid[]@16, AnimatableAssets Guid[]@32, CellInfo Bool[]@0, DeltaTicks Guid@88 |
| SkeletonAsset | 931fe7fb | 64 | 40, 0, 32 | Joints JointInfo[]@16, TrajJointIndex Int32@56 |

Use the following rules to lay out arrays in this table.

- Write unsigned 32-bit capacity, unsigned 32-bit count and a 64-bit body-relative offset at bytes 0, 4 and 8. Choose capacity equal to count. Write zeros throughout for an empty array. A nonempty string counts the terminating zero. Use a zero descriptor for an empty string when matching the sample.
- The variable-array slot in reflection describes the 16-byte descriptor. Find the **element layout** by the slot's referenced layout hash. Its stride is `alignUp(layout.mDataSize, layout.mAlignment)`.

  Align the initial payload to that layout's alignment. Element i starts at `payload + stride*i`. The last element only needs `layout.mDataSize` bytes before aligning the following allocation. This is how `LayoutConstValue::operator[]` and `LayoutValue::AssureCapacity` address the data.
- Reserve the complete inline element array before appending nested strings and arrays. Add a relocation for the offset field of every nonempty descriptor. Recurse into inline elements to collect their own offsets. Use the same data body origin for all of them. A GUID inside an array is a value and needs no relocation of its own.
- `JointInfo` and `LayoutEntry` use 24-byte strides. The latter has a 20-byte value and padding between records. Vectors occupy 16 bytes, including an unused fourth float for a three-component vector. The sample stores `ff` for true and `00` for false in `CellInfo`. `LayoutConstValue::AsBool` accepts any nonzero byte.

### Byte walk of the scale layout

In the sample, data block at bank index 4 has its body at resource byte 17372. All offsets in this paragraph start at that body, after the 16-byte block prefix. Its `LayoutData` has a field offset of 32. `Slots` is at body byte 48. Its capacity and count are both 20. The offset at byte 56 leads to 104. At byte 104 the first layout entry is

```text
0c000000 0c000000 44020000 00000000 c6532e7a 00000000
```

The first two words encode a 12-byte string. The 64-bit offset points to body byte 580, which holds `Reference.s` and its terminator. The next word is the scale type hash. The last word pads the stride.

The next entry begins at 128. Its string begins at 592. The relocation list begins with 40 for the object name pointer, 56 for the slot array and 112, 136 for the first two slot names. Do not use 580 or 592 as relocation entries.

Those are destinations.

A more deeply nested example is the rig operation list at bank index 15. Its data body starts at resource byte 21300. `DataRigOps` starts at body byte 48 and points to one binding at 104. The binding's operation-type string is at 168.

Its parameter descriptor points to 184. The observed relocations are 40, 56, 112, 128 and 208. The empty `DataName` and the reference keys contribute no entries. This example exercises both an inline array and an array inside one of its elements.

## Worked new model

Use a hinge-like model with bones `Base` and `Lid`. These numbers are proposed export values. They are in game coordinates after basis conversion. Set both helper transforms to identity. Give Base translation `(0,1,0)` under the trajectory and Lid translation `(0,2,0)` under Base. Give both identity rotations and unit scale. Write these exact joint records and channel indices.

| Animation index | Name | Parent | Type | Flat scale | Flat quaternion | Flat translation | Compiled scale, quaternion, translation |
|---|---|---|---|---|---|---|---|
| 0 | Reference | −1 | 1 | 0 | 12 | 16 | 0, 1, 2 |
| 1 | AITrajectory | 0 | 0 | 1 | 13 | 17 | 3, 4, 5 |
| 2 | Base | 1 | 0 | 2 | 14 | 18 | 6, 7, 8 |
| 3 | Lid | 2 | 0 | 3 | 15 | 19 | 9, 10, 11 |

The Lid model bind translation is `(0,3,0)`. Store it in `ModelPose[3]`. Store `(0,2,0)` in both `LocalPose[3]` and the default named `Translations.Lid.t`.

1. Write all four quaternion channels, then all four scales, then all four translations. Use storage type 1 with `IndexData=[12,13,14,15,0,1,2,3,16,17,18,19]`.
2. Check the uncompressed frame. It contains 48 floats or 192 bytes. Scales start at byte 64, translations at byte 128 and Lid translation at byte 176.
3. Raise only the Lid local y translation to 2.25. Verify that model y becomes 3.25 and the skinned displacement is 0.25.
4. Test a Lid rotation too. Translation alone cannot detect an inverted quaternion.

## Rime discrepancies and implementation checks

The classes under `RimeLib.Animation.Frostbite2_0/ant` narrow several references beyond what the engine accepts. `SceneOpMatrixAsset.SceneOpAssets` is typed as `IdRefArray<ControllerUpdate>`. In the actual flag bank the second element is a `RigOpListUpdate`, which derives from `AntObject` in Rime.

`FeatureCollectionAsset.FeatureAssets` is typed as `IdRefArray<PrimaryRigFeatureAsset>`, although key 14 includes a controller feature and a model feature. `DeltaTrajLayoutAsset` inherits `LayoutAsset` in Rime, but its registered schema and the real data block supply no layout base.

Use raw GUIDs and the slot definitions when writing these fields. Resolve them against the engine's required interface. Avoid copying inherited C# properties into the wire payload.

Before bundling, reconstruct the flat layout and every default name from the serialized bank. Verify the two worked relocation lists on the installed sample. For a new rig, compare all parent chains, bind transforms and default names against the export table.

Load the packed set and inspect first, last and interpolated poses. Use the symptom to choose the next check.

- If the actor initializes but time stands still, inspect the matrix's `DeltaTicks` instance, `CellInfo` order and actual animatable key.
- If one joint stays in its default pose, check the first dot in its slot name, type hash, target layout membership, channel index and exact render-to-animation name match before changing the clip codec.
