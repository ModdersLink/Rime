# Compiling a MapEditor animation graph to ANT controllers

This page describes how to compile a MapEditor graph into registered ANT controller assets in one private animation set. It covers typed inputs, clip and loop nodes, one-dimensional blends, states, ordered transitions, timed value changes and an output.

The engine already evaluates these objects. The [idle and movement example](#worked-export-of-an-idle-and-movement-graph) proposes a new set and has not run in game.

Read [the animation specification](animation.md) for the Generic Data container, rig and clip encoder. Use the Win32 retail layouts from `animations/antanimations/s_basicassets` in the base game's `Levels/MP_Subway/MP_Subway.sb`. Supply every private import within the new bank.

The documented slots match the ANT middleware factories and the installed bank. The sample contains 68 state machines, 635 state nodes, 2,955 transitions and 468 blend arrays. Use the [record notation](#record-notation-and-byte-offsets) to read the layouts and the [export checks](#rime-checks-before-enabling-export) to verify a new graph.

## Build the object list

Keep node positions, labels, links, transition order and a stable key per authored node in the MapEditor project. Store the controller tree on the animation set so one rig can expose several roots.

Preserve each output's position in the selector list. Reordering the menu changes what `ModelAnimationEntityData.AnimationIndex` selects. Reject implicit changes to imported indices.

Choose each socket and its properties by node type.

- A clip consumes an exported action on this rig. Its output is a controller. Expose a start tick on the connection to the parent, since a parent can instantiate the same controller at a different time.
- A loop consumes a controller. Expose first playback start, loop start and loop end in seconds and convert them to controller ticks on export.
- A blend consumes a scalar input and a sorted list of controller sockets, each with a position. Expose the input range, damping and optional nearest-sample selection.
- A state has one subject controller, optional entry tests and optional active output signals. A transition belongs to the source state. It has one destination, an ordered position, a list of boolean tests, a destination phase policy and a blend. A routing node with no pose is a conduit. An edge from a conduit still has a source and a destination.
- A state machine has a start state and returns a controller. A selector output points to a controller. The graph can reuse an existing clip without duplicating its sample data. Runtime controller instances keep time separately.

### Compile in two passes

1. Walk only the selected outputs. Follow controller connections recursively. Reserve every state in a machine before visiting its transitions. State transitions can cycle. Reject ownership cycles such as a blend containing itself.

   Collect the required signals, initialization tags, transition blends, tag collections and clips. Assign one nonzero local key per top-level record. Base records and blend items have no independent key.
2. Fill the records and resolve links by key. Assign selector indices from final bank order. Reject a missing required controller input even if the native factory would construct an empty pose.

### Reconstruct an imported controller

Index imported records by their original identifiers. Resolve each numeric reference, check the target interface and keep the actual subtype. Reconstruct the entire selected controller and its dependencies as specified in MapEditor `docs/workspace/animation-editor.md#full-controller-reconstruction`.

Keep unrelated records only if their references, identifiers and layouts remain valid. Report unresolved dependencies before writing.

## Record notation and byte offsets

Read `slot@byte field type` as a field's schema slot and byte offset. The slot identifies the field even when its offset changes. Measure the offset from the field data after the `LayoutData` header. The size excludes separately allocated arrays and nested records.

The hexadecimal hash identifies a reflected layout. Hashes, sizes, alignments, slot names and offsets match the installed reflection table. All observed layouts use eight-byte alignment except `BlendArrayItem`, which uses four. Write from the actual reflection entry.

- `g` is a 16-byte Generic Data globally unique identifier (GUID). In a local set write the little-endian first word followed by zeros. Use all zeros for an absent optional reference. GUIDs do not get relocation entries.
- `b` is one byte. In the inspected Boolean defaults the false and true representations were 0 and 255. Write those bytes. `u8` is an unsigned byte, `i32` and `u32` are signed and unsigned 32-bit integers, and `f` is a 32-bit float. Numbers in this profile are little-endian.
- `T[]` is a 16-byte descriptor. Write capacity then count as equal 32-bit element counts followed by an eight-byte body-relative pointer. Use all zeros for an empty array. Relocate a nonempty array's pointer field. Its elements follow the indicated type. A `ref[]` element is itself an eight-byte pointer to a nested `LayoutData` and must be relocated too.
- For each row, the first three offsets are slots −3, −2 and −1 for the GUID, name string descriptor and base pointer. The base is a nested record in the same data block. Give the nested base a zero GUID, an empty name and no base unless its type itself inherits data. Use a separate base for each derived record. Use the table to check the mounted layouts.

| Record | Layout hash | Size | GUID, name, base | Base record |
|---|---|---:|---|---|
| ControllerAsset | 9792444b | 56 | 24, 0, 16 | none |
| ClipControllerAsset | fc431be4 | 89 | 24, 0, 16 | ControllerAsset |
| ClipInitParam | 73587f6f | 44 | 24, 0, 16 | none |
| NullTag | a11b84b3 | 40 | 24, 0, 16 | none |
| LoopingControllerAsset | b7c81789 | 85 | 24, 0, 16 | ControllerAsset |
| BoolAsset | f6b24373 | 44 | 24, 0, 16 | none |
| FloatAsset | 14d6960b | 44 | 24, 0, 16 | none |
| BlendArrayAsset | e7d02906 | 72 | 40, 0, 32 | ControllerAsset |
| BlendArrayItem | f9b2f60b | 40 | absent | none |
| SignalBlendArrayControllerAsset | e3ccf947 | 109 | 24, 0, 16 | ControllerAsset |
| StateFlowControllerAsset | 48b5b0ad | 128 | 56, 32, 48 | ControllerAsset |
| StateFlowNodeControllerAsset | 0bd52af4 | 170 | 104, 80, 96 | ControllerAsset |
| StateFlowTransitionAsset | ce300c47 | 174 | 56, 32, 48 | none |
| IBlendAsset | 0a7fbfbb | 48 | 24, 0, 16 | none |
| BlendCurveAsset | a2b9f679 | 45 | 24, 0, 16 | IBlendAsset |
| BezierBlendAsset | e95262d5 | 61 | 40, 16, 32 | IBlendAsset |
| TagCollectionSetAsset | cc82e6e0 | 56 | 40, 16, 32 | none |
| ImmediateTagCollectionAsset | cc109eea | 56 | 40, 16, 32 | none |
| ImmediateBoolGameStateTag | 4e19aa78 | 66 | 24, 0, 16 | none |
| ImmediateFloatGameStateTag | 195453f7 | 69 | 24, 0, 16 | none |

### A byte-level example

The `ManDownEnterNode` data block in the inspected static resource starts at decompressed byte 3,270,544. Its field area starts 32 bytes into the block body. Its `Transitions` descriptor at field offset 0 holds count 2, capacity 2 and body pointer 312.

The parallel `TransitionLinks` descriptor at 16 points to 344. Both links are null. The name descriptor at 80 has count 17 and points to 202, the start of the null-terminated name. Its base record starts at 224.

The relocation table starts at **block** offset 392 and lists **body** offsets 120, 128, 40 and 56. This distinction matters because the block header precedes the body. The table relocates the name, base and two array pointers.

It leaves the GUIDs in both arrays untouched.

This sample uses the global bank's key convention. When constructing a private set use the local key encoding above. Copying that static key into a private set would change the index used by `SimpleAssetResolver`.

## Controllers and initialization

```text
ControllerAsset
  0@40 TagCollectionSet g

ClipControllerAsset
  0@40 Target g                  1@56 Anim g
  3@72 NumTicks f                4@76 FPS f
  5@80 FPSScale f                6@88 DeltaTrajectory u8
  7@84 Distance f

ClipInitParam
  0@40 StartTick f

LoopingControllerAsset
  0@40 SubjectControllerAsset g  1@56 SubjectInitParams g
  2@84 IsLoopControl b           3@72 StartTime f
  4@76 LoopStartTime f           5@80 LoopEndTime f
```

Set `Target` to the clip's target layout hierarchy, `Anim` to the derived animation and slot 2 to nothing. It is an empty slot. `ControllerAsset.TagCollectionSet` can be null. `NullTag` has only the common fields.

It is a real tag object when a parent expects a tag. Use a shared `ClipInitParam(StartTick=0)` for ordinary clips. Use `NullTag` for a loop or signal blend that needs no special initialization.

The game uses 60 ticks per second. `LoopingController` advances the subject by a positive `StartTime` on first update in addition to the subject initialization. Do not apply a start offset in both places.

For a full clip set `IsLoopControl=false`, both starts to zero and `LoopEndTime` to the clip duration. The controller uses the subject's remaining time. For a subrange set `IsLoopControl=true`, require a positive interval within the clip, and set `LoopEndTime` explicitly.

On wrap the controller advances to the boundary, resets phase, advances to a positive loop start if requested, then combines remaining motion when a delta trajectory binding exists. Without that binding the wrap path returns the interrupted pose.

Check the boundary with an update that crosses the endpoint. Raw codec cycling affects sample interpolation. It does not keep a finished controller running.

See `ClipControllerAssetFactory`, `ClipController`, `LoopingControllerAssetFactory` and `LoopingController` in the ANT common plugins.

## Signals, timed writes and the gameplay binding

```text
BoolAsset
  0@40 Default b                 1@41 DeactivateAfterUpdate b
  2@42 DeactivateAfterTransition b
  3@43 DeactivateAfterUpdateValue b
FloatAsset
  0@40 Default f

TagCollectionSetAsset
  0@0 TagCollectionKeys g[]
ImmediateTagCollectionAsset
  0@0 ImmediateTagKeys g[]
ImmediateBoolGameStateTag
  0@40 ValueAsset g              1@56 Time f
  2@60 Duration f                3@64 AlwaysActive b
  4@65 Value b
ImmediateFloatGameStateTag
  0@40 ValueAsset g              1@56 Time f
  2@60 Duration f                3@68 AlwaysActive b
  4@64 Value f
```

### Keep signal values local to each actor

Allocate each input once and share its asset among readers and writers. `PodValueAsset::Read` returns the default if the actor has no table entry. A write creates or updates the actor's entry. Two actors can therefore share the asset and retain independent values.

For a held boolean such as “is moving”, set every deactivation field to false. Slot 1 selects a deactivating subclass in `BoolAssetFactory`. Slot 2 lets the state machine clear the value on a transition. Enable that behavior only for a signal the transition consumes.

### Schedule writes from animation markers

For an animation marker that changes a boolean or float, create an immediate tag with a target of the matching type. Convert clip-relative marker time and duration to ticks. Group the tag keys in stable time order under an `ImmediateTagCollectionAsset`.

Put that key in a `TagCollectionSetAsset`. Reference the set from the clip's `ControllerAsset` base. A collection can mix boolean and float tags. The factory internally invokes the generic tag collection builder on the same slot.

Do not add a separate `TagCollectionAsset` base.

`ImmediateTagHelper::Update` tests the previous and current controller times, including a wrap. Each active tag writes its value. The same tag can assign its value more than once. Ending a tag does not restore the old value.

For a bounded boolean window write true at the start and false at the end. Use separate input and output assets so a gameplay write cannot overwrite the marker on the next update. For a state-relative marker use the node's base collection.

For a transition-relative marker use transition slot 7. A clip tag follows the clip clock. The node and accepted transition sets have separate clocks in `StateFlowNodeController::Update`. Check tags during interrupted blends because both controllers can update.

## One-dimensional blends

```text
BlendArrayAsset
  1@56 NumItems i32              2@16 Items ref[]
  3@64 Min f                     4@68 Max f
  5@60 SnapToAnim i32
BlendArrayItem
  0@0 Clip g                     1@16 Tag g
  2@32 X f                       3@36 EndTime f
SignalBlendArrayControllerAsset
  0@88 ClampMax f                1@92 ClampMin f
  2@96 PositiveDamping f         3@100 NegativeDamping f
  4@108 Mirrored b               5@40 MasterController g
  6@104 MasterControllerLength f 7@56 BlendSignal g
  8@72 BlendArray g
```

### Order and count blend inputs

Sort the input points by strictly increasing X. The first and last X values supply both the array range and the controller clamps. Slot 0 of the array is unused. Store the number of items in slot 1 and in both counts of the slot 2 descriptor.

The factory iterates slot 1 and dereferences every item. Do not allow null entries. Use `SnapToAnim=0` for interpolation and 1 for nearest selection. A single input can be compiled directly to that controller when no other behavior depends on the array.

### Store nested blend items

Serialize each item as a nested object in the array's data block. It has a normal data header, no negative slots and no top-level bank index. In the first inspected array the pointer list begins at body byte 208.

Its three pointers target 232, 304 and 376. The relocation list contains 40, 64, 56, 208, 216 and 224. The first three entries fix the name, base and array descriptor pointers. The last three fix the item pointer cells.

The nested layout hash in little-endian bytes is `0b f6 b2 f9`. The first item's X and EndTime are −65 and 1. This is the storage to reproduce even though the reflection entry for the dynamic array reports a 16-byte descriptor.

Each item references a controller and its initialization tag. Set EndTime in ticks for a finite child. The inspected loop array uses `1.0e35f` (bytes `0c 13 9a 79`) with a `NullTag` and looping children.

The runtime treats that value specially in `BlendArrayAsset::GetEndTime`. For an ordinary scalar blend set `MasterController` null, `MasterControllerLength=0`, `Mirrored=false`. Connect the float input to `BlendSignal` and the array key to `BlendArray`.

If supplying a master, the signal controller synchronizes the array to its phase and advances the master without producing another pose.

### Preview the active children

To preview the result, mirror these operations from `SignalBlendArrayController`, `BlendArrayAsset` and `BlendArray`.

1. Initialize current value from the signal. On update compute `diff = desired - current`. Use negative damping when `current * diff < 0`, otherwise positive damping. Move by `sign(diff) * min(damping * deltaTicks, abs(diff))` then clamp.

   Damping is input units per tick. Zero freezes movement. Set equal positive rates for both directions by default. The separate `QueryTicksPerPhase` estimate uses the direction of change instead.
2. Clamp to the available range. Find the adjacent interval in array order with the engine's 0.001 tolerance. Snap values within that tolerance of the lower position directly to that item. Otherwise compute `t = (current - x0) / (x1 - x0)`.

   Nearest selection chooses the lower point on a tie. Even in continuous mode, t below 0.03 uses only the lower child and t above 0.97 uses only the upper child.
3. With both active, compute the period as the weighted sum of the children's ticks per phase. Advance each by its own period times `deltaTicks / blendedPeriod`. Use the engine's zero-period guard. Blend with upper weight t and lower weight 1−t.

   A newly selected child starts at the current phase. For periods 60 and 120, t of 0.25 and 3 elapsed ticks, the blended period is 75. Child advances are 2.4 and 4.8 ticks. A preview that advances both by 3 ticks will drift.

## State machines and transitions

The field names below come from `StateFlowControllerRuntimeFactory`. The update logic lives in `StateFlowController`, `StateFlowNodeController` and `TransitionAsset`.

```text
StateFlowControllerAsset
  0@72 StartNode g                 1@88 MirroredSignal g
  2@104 StateOpAsset g             3@0 StateFlowNodeAssets g[]
  4@16 StateFlowTransitionAssets g[]
  5@120 MaxActiveNodes u32         6@124 Identifier u32

StateFlowNodeControllerAsset
  0@168 IsConduit b                1@120 SubjectController g
  2@136 SubjectControllerInitParams g
  3@0 Transitions g[]              4@16 TransitionLinks g[]
  5@152 StateOpAsset g             6@32 EntryConditionsRequiredTrue g[]
  7@48 EntryConditionsRequiredFalse g[]
  8@64 ActiveSignals g[]           9@169 IsTransparent b

StateFlowTransitionAsset
  0@72 OverrideBlend g             1@88 BranchWindowTypeAsset g
  2@104 BranchInWindowTypeAsset g  3@120 From g
  4@136 To g                       5@0 ConditionsRequiredTrue g[]
  6@16 ConditionsRequiredFalse g[] 7@152 TagCollectionSet g
  8@173 BranchInPhase u8           9@168 DestinationPhase f
  10@172 BranchInAny b
```

### Set the start node and blend depth

For each state machine select a concrete start node, choose a stable 32-bit identifier and write all node and transition keys into the two machine arrays. A branch type may match this identifier. No branch type is needed for ordinary value-driven edges.

Leave `MirroredSignal` and both `StateOpAsset` fields null unless the rig and game implement the corresponding behavior. `MaxActiveNodes` limits the depth of live outgoing blends. The controller caches nodes.

`PruneBlendTree` replaces an older subject with a snapshot. Use 5 for ordinary new graphs, matching 58 of the 68 inspected machines. It is not the count of authored states.

For each state, reference the subject and initialization tag. For a direct clip use `ClipInitParam`. For a loop or signal blend use `NullTag`. The machine constructs the state node and supplies its own mirror tag separately.

Do not select a bare `StateFlowNodeControllerAsset` as a model root. A null subject falls back to a null controller. Use this only for intentional routing. Leave `IsTransparent` false for ordinary states.

The transparent mode creates a special controller instead of evaluating the supplied subject.

### Preserve transition order and null links

Store the same edge key in the machine list and the source node's outgoing list. Fill both `From` and `To`. The destination selects the next state.

Give `TransitionLinks` one key for each outgoing transition in the same order. Keep the null GUID for an ordinary edge. The factory uses the first array's count to index both arrays. A linked transition supplies an alternative branch window through a conduit.

The static sample has 2,944 null link entries and 13 references to other transitions.

### Evaluation order and phase

1. Reset enters the start node. Use an ordinary state as the start unless a conduit has a valid immediate route for every possible initial input. A start conduit without an immediate branch can abort the machine.
2. Test the transition's required true and false lists against the actor table, then the destination's entry lists. Every test must pass. An empty list passes. To express a logical alternative, author separate edges.

   For a conduit, take the first accepted onward path recursively. `TransitionAsset::CanTakeTransition` starts with a depth budget of 10 and decrements it per edge. Reject longer paths, circular conduits and cyclic linked windows.
3. `GetTicksRemainingToBranch` visits outgoing edges in order. It retains the earliest eligible transition and stops at an immediate one. Ties keep the earlier edge. An edge without a branch type is immediate once conditions pass.

   An empty condition list does **not** mean “when the clip ends”. For a clip-end change on a simple subject, put an immediate boolean assignment near the end of the clip and consume the resulting true signal on the transition.

   Reset its signal when entering the clip. This tests on the next branch evaluation and is not sub-tick synchronization.
4. For a typed exit window the subject must return an `IBranchTable` with a matching `BranchOutPointTag` type and appropriate controller filter identifier. The evaluator considers the tag's start and length on the branch clock.

   The incoming window similarly consults the destination table. A plain clip plus an arbitrary marker does not establish that interface. Preserve these connected records when importing known graphs. Only offer window selection on an authored subject for which the runtime exposes that table.

   Ordinary clip graphs use zero keys in slots 1 and 2 and false in slot 10.
5. The update can traverse several edges before it spends the elapsed ticks. Check each zero-time cycle for a consistent set of input values under which all edges can fire. In a simple cycle, union the required true and false sets, including destination entry conditions.

   Disjoint sets indicate a possible infinite path unless an edge consumes a signal or a time window intervenes. Show the states and offending inputs. The runtime flags more than 25 transitions in one frame as an abort.
6. On transition, the old node clears its active signals and the entering node sets its active boolean signals. Use distinct output assets. The new subject becomes the blend master and the outgoing controller the slave.

   The runtime tries a matching branch-in window before the phase rule. `BranchInPhase` maps to the `TransitionAsset::PhaseMode` enum. Mode 0 is automatic. It first takes a positive destination phase or an outgoing tag's positive destination phase, otherwise preserves phase for two looping states.

   Mode 1 adds the destination phase to the current phase and normalizes it. Mode 2 normalizes the specified destination phase. Use mode 2 with zero to force a restart. Mode 3 selects branch phase and needs the associated window.

   Mode 4 leaves initialization timing alone. Do not serialize seconds in `DestinationPhase`.

**Engine discrepancy.** In the false-condition path, `StateFlowTransitionAssetFactory::BuildAsset` imports the boolean interface twice and omits the deactivation interface. Both node and transition factories also write the generic condition pointer to index i instead of the true-count offset plus i.

The non-buffered evaluator reads the correctly indexed boolean and required value. That explains why persistent negative tests can still work. Do not depend on deactivation after a negative test or on the generic pointer for mixed lists until verified.

A positive trigger with an explicit reset avoids that dependency. Preserve the original boolean lists when round-tripping retail assets.

### Transition curves

```text
IBlendAsset
  0@40 BlendTime f               1@44 LaunchAngle f
BlendCurveAsset
  0@40 CurveType i32             1@44 ShouldSyncPhase b
BezierBlendAsset
  2@0 Samples f[]                3@60 BlendBallActive b
  4@56 BlendBallTime f
```

Use a null `OverrideBlend` to accept the source branch tag's blend or the default in `TransitionAsset::CreateBlend`. With ordinary subjects and no branch blend this creates an eight-tick ease-out. For an explicit duration emit a derived blend object with a nested `IBlendAsset` containing the duration in ticks and zero launch angle.

Set the override key to the derived object. The ANT blend utilities define 0 ease-out, 1 ease-in-out, 2 ease-in and 3 linear. Leave `ShouldSyncPhase` false for independent clips. When true, `BlendCurve::Update` advances the leading controller and derives the other controller's time from the phase difference.

For a custom curve, evaluate MapEditor’s normalized destination weight at `i / 20` for integer i from 0 through 19. Store exactly 20 floats, starting at zero. `BezierBlend::GetBlendWeight` interpolates adjacent samples and supplies the final 1.0 at the end.

The factory copies by array count into the runtime sample buffer. Do not append the final point. Slots 0 and 1 of the derived record are empty. Leave `BlendBallActive` false and `BlendBallTime` zero for a normal blend.

The first inspected retail curve stores 20 values, with 0.5 at the midpoint and approximately 0.99654 as the last stored value.

## Worked export of an idle and movement graph

Start from the [rig example](animation-rig.md). The following are proposed local keys. Assume the baked idle, slow and fast animation objects use free keys 51, 52 and 53, all target layout 4, and each supplies its own correct channel map.

The exported clips in this example are stationary loops sampled at 60 frames per second. Use the [action encoder](animation-clips.md) with `Cycle=false` and an explicit matching endpoint. For the durations below, store 61, 61 and 121 keys respectively.

The loop controller wraps at the last key.

```text
33 ClipControllerAsset  Target=4 Anim=51 NumTicks=60 FPS=60 FPSScale=1
34 ClipControllerAsset  Target=4 Anim=52 NumTicks=60 FPS=60 FPSScale=1
35 ClipControllerAsset  Target=4 Anim=53 NumTicks=120 FPS=60 FPSScale=1
36 ClipInitParam        StartTick=0
37 NullTag
38 LoopingControllerAsset  SubjectControllerAsset=33 SubjectInitParams=36 LoopEndTime=60
39 LoopingControllerAsset  SubjectControllerAsset=34 SubjectInitParams=36 LoopEndTime=60
40 LoopingControllerAsset  SubjectControllerAsset=35 SubjectInitParams=36 LoopEndTime=120
41 BoolAsset   name=IsMoving Default=false
42 FloatAsset  name=Speed Default=0
43 BlendArrayAsset  NumItems=2 Min=0 Max=1 SnapToAnim=0
   Items[0]  Clip=39 Tag=37 X=0 EndTime=1.0e35
   Items[1]  Clip=40 Tag=37 X=1 EndTime=1.0e35
44 SignalBlendArrayControllerAsset  ClampMax=1 ClampMin=0 PositiveDamping=1
   NegativeDamping=1 BlendSignal=42 BlendArray=43
45 StateFlowNodeControllerAsset  name=Idle SubjectController=38
   SubjectControllerInitParams=37 Transitions=[47] TransitionLinks=[0]
46 StateFlowNodeControllerAsset  name=Move SubjectController=44
   SubjectControllerInitParams=37 Transitions=[48] TransitionLinks=[0]
47 StateFlowTransitionAsset  From=45 To=46 ConditionsRequiredTrue=[41]
   BranchInPhase=2 DestinationPhase=0 OverrideBlend=49
48 StateFlowTransitionAsset  From=46 To=45 ConditionsRequiredFalse=[41]
   BranchInPhase=2 DestinationPhase=0 OverrideBlend=49
49 BlendCurveAsset  CurveType=1 ShouldSyncPhase=false
   base IBlendAsset  BlendTime=8 LaunchAngle=0
50 StateFlowControllerAsset  StartNode=45 StateFlowNodeAssets=[45,46]
   StateFlowTransitionAssets=[47,48] MaxActiveNodes=5 Identifier=1
```

Unspecified fields are zero or empty, with the required base records from the layout table. For example, key 47 contains `2d 00 00 00` and twelve zero bytes at field offset 120 for Idle, and `2e 00 00 00` and twelve zero bytes at 136 for Move.

Its true-list descriptor points to one GUID beginning `29 00 00 00`. The edge does not contain a pointer to the BoolAsset data. Both edges share the curve asset. Each use creates a separate policy at runtime.

### Select and update the exported controller

Map the final bank position of key 50 into the output's looping selector and use `ModelAnimationEntityData.Looping=true`. If both selectors should run this same machine, put that position into both arrays.

A separate one-shot output can instead select a finite clip. Do not add a loop around an already persistent machine. Leave `ExternalTime=-1` for autonomous playback. `ClientModelAnimationEntity` stops a non-looping entity when its controller reports phase 1, and its external time path sets phase from the current controller duration.

State flow exposes the active subject's phase rather than a single timeline for the whole graph.

`GameAnimatable::addToUpdateManager` passes the bank root to `ant::Animatable::setController`. That function requests the `ControllerAsset` interface and invokes `CreateController`. The state machine implements that factory path.

At default values it starts in Idle. Setting IsMoving true selects Move. Once the float reaches 0.25, the blend should use the weighted periods above. Releasing IsMoving takes the reverse edge. The example uses a held boolean with no automatic deactivation.

Check restarting, changing the value during a blend and running two instances with different inputs independently.

## Rime checks before enabling export

Rime's `RimeLib.Animation.Frostbite2_0/ant` classes are useful for inspection. Several reference types do not describe the range accepted by the engine. Resolve by GUID and verify the corresponding interface after lookup.

- `StateFlowNodeControllerAsset.SubjectController` is typed as a signal blend array. The static bank also contains 48 direct clip subjects and 23 loop subjects. Its initialization reference is typed as `NullTag`, yet 195 node records use `ClipInitParam`.
- `StateFlowTransitionAsset.OverrideBlend` is typed as a Bézier blend. The engine requests `IBlendAsset`. The bank contains 26 curve overrides and other implementations.
- `LoopingControllerAsset.SubjectControllerAsset` is typed as a clip. The sample contains 429 sequence containers and a signal blend array as loop subjects. `ImmediateTagCollectionAsset.ImmediateTagKeys` is typed as immediate boolean tags. A sampled collection contains both boolean and float tags.
- The additional enumeration condition properties on the Rime state and transition classes are explicitly for pre-release layouts. They overlap retail slot annotations. Select the mounted layout hash and iterate its actual nonempty slots. Rime's reader looks up property names. Enumerating all annotated properties in a writer would produce a different record.

### Verify the compiled graph

1. Before bundling, reconstruct the tree. Follow every data reference and resolve each GUID to the expected interface.
2. Compare node, transition and blend item counts with the authoring graph. Check that the selected bank index points to the intended controller and that all parent layouts are present.
3. After packaging, exercise the graph through the entity callback. Check phase, transition order, timing and signal independence. Archive readback cannot establish these behaviors.
