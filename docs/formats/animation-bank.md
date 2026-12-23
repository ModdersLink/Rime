# Writing a native animation bank

Use `AnimationSetBank` to write a private `AnimationSet` for a new skeleton, clips and controllers. The bank contains layouts and instances. A layout defines a type's field numbers, offsets and storage. Each instance supplies values for one object of that type. Adding another clip of the same type changes the instances and reuses the layout.

This procedure ends at the uncompressed resource payload. The [package boundaries](#package-and-stream-boundaries), [reflection block](#reflection-block) and [data blocks](#data-block-construction) explain what the serializer writes. Use the [worked examples](#worked-binary-examples) to debug mismatches.

For the surrounding assets, see [animation authoring](animation.md) for Frostbite partitions, [rig construction](animation-rig.md) for the actor, [clip export](animation-clips.md) for samples and [controller graphs](animation-graphs.md) for the graph compiler. Paths beginning with `RimeLib` are relative to Rime.

## Build the resource with Rime

Battlefield 3's `AnimationBankWriter` in `RimeLib.Animation.Frostbite2_0/Authoring` starts with `AntLayouts.Create()`. If the dictionary already covers the types you need, begin at step 3. Use steps 1 and 2 to verify or extend it for the mounted game revision.

1. Mount the target Frostbite 2 revision. Resolve `animations/antanimations/s_basicassets` as an `AssetBank` of type `0x51a3c853` and read its uncompressed payload. Skip the static metadata using the [prefix rules](#package-prefixes-for-existing-project-banks).

   Read the stream header, including the largest-block field, then a `RelocatableBlob` of type `Reflection`. Pass its body reader to `new Reflection(reader)`. Stop at the layout collection. You can skip the static bank's animation objects.
2. Index layouts by hash and by exact name. Check names, slots and hashes against the [registered factories](#recreate-or-check-a-registered-layout). For missing types, read another bank's reflection or derive the layout from the target engine's registered schema.

   Keep one `LayoutHeader` per hash. Resolve each `EntryHeader.Layout` to that object. If one hash identifies conflicting definitions, stop and report both names and source resources.
3. Reserve local keys before filling references. A transition can then refer to an object you haven't created yet. Assign consecutive nonzero keys in a fresh set. On an edit, preserve keys and root order where possible and assign the next unused key to each new node.

   Map each top-level object to its zero-based position in the ordered stream. Write these positions into `AntAnimationSetAsset` only after the order is final.
4. Create each top-level object and each object owned through a `DataRef` with `Instance.Create(layout)`. For inline structures such as vectors, use `Instance.Create(layout, false)`. Set fields by exact name. Store repeated values and dynamic arrays in `List<object?>`.

   Preserve the distinction between null and empty strings. Use `Guid.Empty` for an absent object reference and `null` for an absent base. The generated defaults initialize storage. The rig and graph compilers must supply meaningful values such as identity rotations.
5. Collect every instance layout recursively, including objects inside lists and base classes. Pass the sequence to `Reflection.Gather`. This method follows field-type links, but a `DataRef` identifies only the pointer type. Gathering only top-level layouts would omit the concrete base layout.
6. Set `AnimationSetBank.PackagingType = 3` and `Archive.BigEndian = false`. Assign the gathered reflection to `Archive.Reflection` and the ordered list to `Archive.Objects`. Leave `SizeOfLargestBlock` at zero for a fresh archive.

   Call `Serialize(out bytes)`. The returned bytes already include the package word. For the observed Win32 format, use them directly as the resource, with 16 zero metadata bytes and the same normalized path as the animation-set partition.
7. Read the bytes with `AnimationSetBank.Deserialize`. Compare slot values, globally unique identifiers (GUIDs), root indices and referenced layouts. Check relocation tables independently. Direct file seeks can hide a missing relocation that will prevent the game from loading the bank.

### Find the serializer and import paths

The entry points are `RimeLib.Animation/Frostbite/AnimationSetBank.cs`, `RimeLib.Animation/EA/GenericData/{Archive,Instance,Reflection,DataBlob,RelocatableBlob}.cs` and `RimeLib.Animation/EA/Reflection/{LayoutHeader,EntryHeader}.cs`.

`RimeLib.Animation.Frostbite2_0/ImportedAnimationBankWriter.cs` shows how to gather layouts and write a Frostbite 2 set. `RimeLib.Animation.Frostbite2013_2/AnimationBankImporter.cs` reads Frostbite 2013.2's banks, whose package number differs.

### Rime coverage and differences

The original 58 definitions in `RimeLib.Animation.Frostbite2_0/AntLayouts.cs` omitted raw clips and state flow. The authoring branch also defines `RawAnimationAsset`, `StateFlowControllerAsset`, `StateFlowNodeControllerAsset`, `StateFlowTransitionAsset`, `NullTag`, `BoolAsset`, `IBlendAsset` and `BlendCurveAsset`.

All 66 definitions match the installed static bank's hashes, header properties and field descriptions. The static bank contains 261 layouts. The generated C# types alone do not add layouts to `AntLayouts.Create()`.

Use one dictionary for the whole archive because `Reflection.Gather` deduplicates by object identity.

Use `AssetBankStructs.RoundTrip` for type 3. It calls the generic writer despite the stale note in `Frostbite/AssetBank.cs`. Use `AntBankPatcher` for fixed-size edits. Shared project formats still lack `PackageMeta.Serialize`.

Keep new streams plain and little-endian, as in every inspected base MP_Subway stream. `GenericDataArchiver::LoadStream` can unwrap RefPack compression, but `Archive.Deserialize` rejects it.

## Package and stream boundaries

Use unsigned integers of the width indicated by `u8`, `u16`, `u32` and `u64`. An `i` prefix indicates a signed integer. Offsets are byte offsets. A width in these type names is in bits. Except for the package prefix and explicitly identified byte arrays, write little-endian Win32 data. Use `align(n,a) = (n + a - 1) & ~(a - 1)` for power-of-two alignment.

| Offset in a new resource | Encoding | Meaning |
|---:|---|---|
| 0 | big-endian u32 | `00 00 00 03` |
| 4 | 8 bytes | `GD.STRMl`, including the final lowercase letter and no terminator |
| 12 | u32 | Stream size including the tag and size word, excluding the package prefix |
| 16 | u32 | Scratch space required for the largest data block |
| 20 | nested block | One `GD.REFLl` block |
| end of reflection | nested blocks | One `GD.DATAl` block per top-level object in bank order |

### Locate blocks and size the scratch allocation

Let `S` be the offset of `GD.STRMl`. Start the nested blocks at `S + 16`. Stop at `S + streamSize`. There is no object count or end marker. The loader identifies blocks by the first seven tag bytes, with `l` or `b` selecting the byte order of the block. The writer should use the same endianness throughout the stream.

For either nested block starting at `P`, write the tag at +0, complete block size at +8 and relocation-table offset at +12. The block body starts at `B = P + 16`. The relocation table starts at `P + relocationOffset`. The following block starts at `P + blockSize`. No separate gap follows the table.

The scratch size must cover `max(dataBlockSize - 16)` across the data blocks. Include their relocation tables. Reflection uses a separate allocation. A larger declared size is legal. The installed flag bank declares 10,484 bytes while its largest data body with relocations needs 9,292.

`LoadAllocator` reuses this allocation from offset zero for every data block. Pointers into another data block cannot survive this process.

### Package prefixes for existing project banks

For other package kinds `AntResourceLoaders` reads a big-endian package word, then `PackageMeta`. The initial fields are big-endian u32 values at the following offsets from the resource start.

| Offset | Field | Meaning |
|---:|---|---|
| 0 | package kind | 0 static, 1 streamed chunk, 2 bundle |
| 4 | MetaBytes | Total metadata after the package word in the measured resources |
| 8 | PackageType | Repeated kind |
| 12 | AssetCount | Resolver allocation input. Do not equate this with the data block count. |
| 16 | ImportCount | Import allocation input |
| 20 | AssetBytes | Runtime asset budget. This is separate from the stream byte length. |
| 24 | ExtraBytes | Size of the extension starting at 28 |

For zero extension, the stream begins at 28. For the installed static bank the extension has seven words, in order from byte 28 through 52. They are `TotalNonStaticAssetCount`, `MaxNonStaticAssetCount`, `MaxNonStaticImportCount`, `StaticBundleImportBucketSize`, `StaticBundleImportBucketEntries`, `StaticBundleFlatImportCount`, `StaticBundleImportCountInSlots`.

The import map follows at 56. Each entry holds a big-endian key, a Win32 pointer placeholder and an interface type, each four bytes. `AssetResolver::LoadStaticImportMap` swaps only the key. It consumes 12 bytes per slot, including unused slots.

In `s_basicassets`, `ExtraBytes=28`, slot count is 8,960 and the stream starts at 107,576. Confirm that the calculated position agrees with `4 + MetaBytes` and the stream tag.

Rime's Frostbite 2 `PackageMeta.Deserialize` reads an extra `StaticGuidToIntSize` even for this 28-byte extension. It seeks back but may then skip that many bytes of the map. The first map key was 1 in the sample, below Rime's skip threshold of 8.

This masks the discrepancy there. Read exactly the declared extension. A second difference is that the zero-extension return bypasses the method's restoration of the previous byte order. Set each subsequent reader's byte order explicitly when extracting layouts.

Existing shared banks use a different key convention. `BaseAssetResolver::GuidToInt` interprets the first four bytes in big-endian order. Bit `0x80000` selects static storage. `AssetResolver::create` sizes that storage and the bundle arrays from the static metadata.

The observed static bank declares 63,370 assets and has 62,766 data blocks. `ResolveStaticBundleImports` advances through a map in key order. Preserve existing imported keys, order, metadata and dependencies when using such a bank as a source.

Adding global objects would require rebuilding capacities and static-to-bundle import slots across the project. This writer creates private sets instead. It never writes shared project metadata.

## Reflection block

A reflection body contains a u64 layout count at body offset zero and one u64 pointer per layout starting at +8. Each pointer holds the layout's offset from the same reflection body. Emit them in ascending unsigned hash order as Rime does.

`LayoutCollection` also sorts them on load and looks them up by hash. `Methods::LoadREFL` adds space for its own allocator and reference count in memory. Do not serialize these as part of the reflection body.

Allocate the first layout at `8 + 8 * count`. For each layout calculate its serialized size as `32 + 32 * slotCount + stringTableLength`. Align the next layout start to eight bytes. Fill in every layout position before writing the field pointers.

The runtime's `Layout::GetLayoutSize` rounds a **memory allocation** to 16. The serialized layout offsets in the flag reflection are eight-byte aligned.

### Layout header and entries

| Byte in layout | Type | Field |
|---:|---|---|
| 0, 4 | i32 each | Minimum and maximum slot number, inclusive |
| 8, 12 | u32 each | Byte size of the inline value and required alignment |
| 16, 20 | u32 each | String table offset relative to the layout and its byte length |
| 24, 25 | u8 each | Reordered, native. Rime names the first field `Recorded`. |
| 26 | u16 | Zero padding |
| 28 | u32 | Layout hash |
| 32 | entries | One entry per slot, including gaps |

Use `slotCount = maxSlot - minSlot + 1`. A native scalar has min 0 and max −1. A slot `i` is at `layoutStart + 32 + 32 * (i - minSlot)`. Always store entries in ascending slot order, even when the value offsets are reordered.

| Byte in entry | Type | Field |
|---:|---|---|
| 0 | u32 | Layout hash of the field's type or array element |
| 4 | u32 | Inline element size, 16 for a dynamic array descriptor |
| 8 | u32 | Byte offset in the owning inline value |
| 12 | u32 | Field-name offset from the start of this layout's string table |
| 16 | u16 | Fixed repetition count, normally 1 even for a dynamic array |
| 18 | u16 | Flags. Bit masks 1, 2, 4, 8 select dynamic array, forced alignment 4, 8, 16 respectively. |
| 20 | u16 | Element alignment, 8 for a dynamic array descriptor |
| 22 | i16 | Run length of adjacent equal field types and flags |
| 24 | u64 | Body-relative pointer to the element layout, relocated |

A gap has a zero type hash, zero count and no pointer. Preserve it. `ClipControllerAsset` has an unused slot 2. Renumbering subsequent slots changes both the hash and the factory's inputs.

The string table starts with a zero byte, then the layout name followed by a zero byte, then zero-terminated field names in schema declaration order. Offset zero means no name. For object schemas `Schema::Schema` declares `__name` first at slot −2, `__guid` second at −3, then `__base` at −1.

The entry table stores those fields in numeric order. Their strings retain declaration order. Preserve the exact spelling and byte sequence.

### Native type numbers

The source of the following fixed hashes and alignments is `LayoutType`. Include the actual layouts reached by fields, including the native types. Vectors contain inline Float component entries. A matrix contains four Vector4 entries. A quaternion uses x, y, z, w in that order.

| Hash | Type | Inline bytes | Alignment |
|---|---|---:|---:|
| 0 | Invalid or unused | 0 | 0 |
| 1, 2, 3 | Bool, Int8, UInt8 | 1 | 1 |
| 4, 5 | Int16, UInt16 | 2 | 2 |
| 6, 7, 10 | Int32, UInt32, Float | 4 | 4 |
| 8, 9 | Int64, UInt64 | 8 | 8 |
| 11, 12, 13, 14 | Vector2, Vector3, Vector4, Quaternion | 16 | 16 |
| 15 | Matrix44 | 64 | 16 |
| 16 | Guid | 16 | 4 |
| 17 | String | 16 | 8 |
| 18 | DataRef | 8 | 8 |

Write zero for false and `0xff` for true, matching the sampled raw clip and Rime's converter. `LayoutConstValue::AsBool` accepts any nonzero byte. Rime's shared type enumeration includes Double at 19 and later-engine types. The Frostbite 2 native lookup in the engine ends at 18.

### Recreate or check a registered layout

Prefer the game's reflection. The following algorithm specifies how to verify it and how to obtain a missing layout from the target's factory. A new combination of controller nodes uses the registered types. Merely writing the description of an unregistered object cannot give the game a factory for it.

1. Read the schema registration in the corresponding factory and preserve its reorder argument. With a factory, prepend the three negative slots in declaration order above, with types String, Guid and DataRef. Plain nested structures without a factory have no implicit fields. Start the minimum at zero, maximum at −1 and alignment at the schema minimum, normally 1.
2. Build the string table in declaration order. Allocate and zero entries for the full slot range. For each declared slot copy the child hash, element size, alignment, flags and count. Dynamic arrays override size and alignment with descriptor values.

   Compute the placement alignment as the maximum of element alignment and any forced alignment. The runtime checks the force bits in order 2, 4, 8.
3. To place values, visit slots by ascending number if reordering is off. Otherwise sort by descending placement alignment, descending element size, descending count, ascending unsigned type hash, then ascending signed slot number.

   Skip empty slots. Align the cursor to each placement alignment, store its offset, then advance by `(count - 1) * align(elementSize, elementAlign) + elementSize`. Take the maximum placement alignment for the layout.

   Store the final cursor as data size without rounding the tail.
4. Return to ascending slot order. From the last slot backwards initialize each run length to its count. When the following entry has the same layout hash and flags, add its run length. Store the low 16 bits. Follow `Layout::Init` and `Layout::SortByAlignmentAndSize`.
5. Calculate the layout's 32-bit cyclic redundancy check using `Layout::CalculateHash` and `CRC32`. Start with zero. For each slot, including holes, feed consecutive little-endian values in this order, without padding.

```text
u32 layoutHash
u32 nameOffset
u16 count
u16 flags
u32 valueOffset
u16 runLengthBits
```

Append the complete string table with the leading zero and all terminators, then little-endian i32 min slot, i32 max slot and u32 layout alignment. For each input byte exclusive-or the byte into the high eight bits of the accumulator.

Shift left one bit eight times. On each shift, if the pre-shift high bit was set, exclusive-or with `0x04c11db7`. Keep the low 32 bits. No bit reversal or final complement. Native types instead use their fixed numbers.

`SchemaRegistry::FindFactory` looks up this layout hash. The separate name lookup in `SchemaRegistry` cannot substitute for it.

All non-native layout hashes were recomputed in the six inspected MP_Subway banks. The 246 distinct non-native name/hash pairs matched. Field positions and inline sizes for the non-native layouts of the static bank were recalculated too. These values provide cross-checks for the writer.

| Layout | Hash |
|---|---|
| LayoutHierarchyAsset | `0x08dd313b` |
| LayoutAsset | `0x0fe4702a` |
| SkeletonAsset | `0x931fe7fb` |
| RigAsset | `0x95c07894` |
| ActorAsset | `0xea86d88e` |
| SceneOpMatrixAsset | `0xba6cb211` |
| ControllerAsset | `0x9792444b` |
| ClipControllerAsset | `0xfc431be4` |
| LoopingControllerAsset | `0xb7c81789` |
| AnimationAsset | `0xceafe7c0` |
| RawAnimationAsset | `0x5497013c` |
| ChannelToDofAsset | `0xc9dedb8f` |
| SignalBlendArrayControllerAsset | `0xe3ccf947` |
| StateFlowControllerAsset | `0x48b5b0ad` |
| StateFlowNodeControllerAsset | `0x0bd52af4` |
| StateFlowTransitionAsset | `0xce300c47` |

## Data block construction

Use a fresh zero-filled buffer per top-level object. The first object header is at body offset zero. A nested object header starts at its own body-relative offset. An inline structure has no header.

| Offset from object start | Type | Stored value |
|---:|---|---|
| 0 | u64 | `0x030e6205`, replaced by the runtime virtual table pointer |
| 8 | u64 | Zero allocator slot |
| 16 | u64 | Layout hash in low 32 bits, high bits zero |
| 24 | u32 | Zero initial reference count |
| 28 | u16 | Data offset from the object start, `align(32, layout.Alignment)` |
| 30 | u8 | Mutable flag, zero |
| 31 | u8 | Zero padding |

The first byte of a field is at `objectStart + dataOffset + entry.Offset`. For an inline structure, start from the structure's first byte and add the field offset directly. The header's hash is a lookup key. It is never a relocation.

### Emit inline values and owned data

Use the following two passes per object. They mirror `DataBlob.WriteObject`, `WriteInline` and `WriteDeferred`. The loader accepts arbitrary valid target offsets. Following this order also reproduces the observed field traversal and makes byte comparisons useful.

1. Reserve the complete header and inline value area, starting at an offset aligned to `max(8, layout.Alignment)`. Set the header. Write each fixed-width scalar and identifier at its declared offset. For inline structures, recurse through inline fields without allocating headers.

   For a fixed repetition, the stride is `align(entry.ElementSize, entry.ElementAlign)`. Leave all dynamic descriptors and data references zero.
2. Visit slots by numeric order, including negative slots. Allocate out-of-line data at the end of the body and patch the reserved fields by offset. Keep offsets even if buffer growth changes the buffer address. Record relocations in traversal order. Recurse into inline structures for their deferred values too.
3. For a string, encode the bytes using the single-byte Latin-1 encoding used by Rime. Reject embedded zero bytes and names that would lose characters. Append one zero byte. Store the length including this terminator as both capacity and count. A non-null empty string occupies one byte. A null string leaves its descriptor zero.
4. For a dynamic array, write a descriptor with `u32 capacity`, `u32 count` and `u64 bodyOffset`. Set both numbers to the element count. A zero-length array has an all-zero descriptor. For a nonempty array, align the target to the **child layout's** alignment.

   Use `stride = align(child.DataSize, child.Alignment)`. Reserve `(count - 1) * stride + child.DataSize`. Write all elements inline before appending the owned data of any element. Then process the deferred values in element order.

   For an array of GUIDs, only the array's pointer is relocated.
5. For a non-null `DataRef`, record the pointer-field position, recursively emit the referenced object with its own header and patch the field with that object's body offset. Keep all nested pointers relative to the same body.

   Use this representation for `__base`. A derived clip owns its `AnimationAsset` base this way. An owned base usually has a zero GUID and null name. Do not assign it a separate bank index.
6. For a GUID import, write the target's 16 key bytes inline. A new private set uses `new Guid(localKey, 0, 0, new byte[8])` in Rime with a positive signed integer as the first argument. The serialized first word is little-endian. Keep all remaining bytes zero. A graph cycle must use imports. Recursive ownership through `DataRef` cannot represent a state transition cycle.

The order of capacity and count is defined by the Generic Data types and `LayoutConstValue::GetCount`. Rime also requires them to be equal when reading these arrays. A dynamic array's descriptor alignment is independent of the alignment of the pointed-to elements.

For example, an array of Float has descriptor alignment 8 and element alignment 4. A Vector3 occupies 16 bytes even though it has three components.

### Finish a relocatable block

The same rule applies to reflection and data blocks. Store each pointer value as a u64 offset from the body. The table stores the u32 body offsets of the **fields containing those pointers**. Write exactly one entry per live pointer. A null field must stay zero and have no entry. Include the following pointers.

- In reflection, each layout pointer in the prefix array and the pointer at +24 in each populated field entry.
- In data, the pointer at +8 of each nonempty string or array descriptor and every non-null `DataRef`, including those nested inside structures or bases.

Pad the body to four bytes. Set `relocationOffset = 16 + paddedBodyBytes`. Append a u32 count then that many u32 field positions. Set `blockSize = relocationOffset + 4 + 4 * count`. Keep the table in the block size and scratch-size calculations.

`Methods::ApplyRelocTable` adds the in-memory body address to each listed field. Listing a null field would convert it to a pointer to the start of the body. Listing a field twice would add the body address twice. `PatchEnumerator::InplaceDeserialize` then patches object headers by hash and descends into arrays and owned objects. The Generic Data loader does not resolve GUID references.

### Resolve the bank

`AntAssetResolver::InternalOnReceive` selects the most-derived factory. It creates the asset once. `InternalBuildAsset` recursively processes slot −1 and runs factories from base to derived on the same asset.

The resolver then registers its key and adds the top-level asset to the bank. Verify that every concrete header in a base chain has a factory. A missing base factory cannot be replaced with a plain inline structure.

`SimpleAssetResolver::InternalRegisterImport` reads the first word of the GUID directly. It either obtains the requested interface from an existing object or records the key, type and destination pointer for later resolution.

`InternalRegisterAsset` grows an array to fit the key. `ResolveImports` indexes that array for remaining imports. Validate against the factory's requested interface. The existence of a key alone cannot prevent a null result.

Keep the highest key small and all required references inside the same set. A type-3 bank cannot borrow a signal from the static resolver by copying its GUID.

The base resolver also computes a byte-swapped key for its static duplicate check. `SimpleAssetResolver::GetAsset` in `AntAssetResolver` returns null, so this check does not suppress private objects. The shared resolver's `Validated` callbacks are absent from the simple resolver's import pass.

For example, `LayoutHierarchyAssetFactory::Validated` calls `Rehash`. Check the actual consumer before depending on such a cache in a new private graph. The existing `LayoutHierarchyAsset::FindLayoutAsset` scans its array directly.

## Worked binary examples

All positions below are decimal offsets in the **uncompressed resource**, except where a body-relative position is marked. These measurements came from the base Win32 MP_Subway superbundle. They are reference values for a decoder and writer, not constants for a new asset.

### Locate and read a controller

The flag resource `animations/characters/sp/shared/objects/cloths/flags/flagnormal_anim` starts with these bytes.

```text
00 00 00 03 47 44 2e 53 54 52 4d 6c c4 82 00 00 f4 28 00 00
```

The stream is 33,476 bytes. The reflection starts at 20, has size 12,372, relocation offset 11,360 and 252 relocation entries. Its body starts at 36. It contains 48 layout pointers. The first data block begins at 12,392.

Layout pointer 47 is at body offset 384, resource byte 420. Its value 10,856 leads to byte 10,892, the `ClipControllerAsset` layout. Its min and max slots are −3 and 7. Data size is 89 and alignment is 8.

The string table begins at byte 11,276. Slot 1 (`Anim`) has its entry at byte 11,052. The layout pointer at byte 11,076 contains 1,184, taking the reader to byte 1,220, the Guid layout. The corresponding pointer position in the reflection relocation list is 11,040.

Top-level object 18 begins at 22,000. Its block size is 260, relocation offset 248 and body origin 22,016. The header selects hash `0xfc431be4` and a data offset of 32. The inline value begins at 22,048.

| Slot | Offset in value | Interpretation |
|---|---:|---|
| −3 | 24 | Controller's own key 24 |
| −2 | 0 | Name capacity and count 16, pointer 121 to byte 22,137 |
| −1 | 16 | Pointer 144 to byte 22,160, a separate header for `ControllerAsset` |
| 0 | 40 | Target key 4 |
| 1 | 56 | Animation key 25 |
| 2 | none | Unused |
| 3, 4, 5 | 72, 76, 80 | Float values 136, 30 and 0.5 |
| 6 | 88 | Delta trajectory byte 3 |
| 7 | 84 | Distance Float 0 |

The base header has hash `0x9792444b`. Its inline fields start at 22,192. The table at 22,248 is the sequence of u32 values `2, 40, 48`. These positions point to the name and base pointer fields. The next block begins at 22,260.

A writer that treated the GUIDs as pointers would have extra table entries. All 32 data blocks in this sample were walked, and all 203 relocation positions were reproduced in order by traversing the field descriptions.

### Write a raw clip with its base

The flag uses a compressed animation. For raw data, the base game's `animations/antanimations/b_basicassetsmp` contains a `RawAnimationAsset` at resource byte 10,076. This is a shared type-2 bank. Its structure is suitable for a private set after remapping imports and changing the key byte convention. Never copy a shared project key into a new local reference unchanged.

The block has size 2,856, relocation offset 2,836 and body start 10,092. The layout hash is `0x5497013c`. Write a data header with offset 32, then the following 89-byte inline value. Array descriptors in the table are shown as (capacity, count, body offset).

| Offset in value | Slot | Type | Observed value |
|---:|---|---|---|
| 0 | 0 KeyTimes | Int16 array | (2, 2, 256) |
| 16 | 1 Data | Float array | (640, 640, 260) |
| 32 | −2 name | String | (26, 26, 121) |
| 48 | −1 base | DataRef | 152 |
| 56 | −3 key | Guid | First four bytes `00 00 00 03` |
| 72 | 2 FloatCount | UInt32 | 0 |
| 76 | 3 Vec3Count | UInt32 | 13 |
| 80 | 4 QuatCount | UInt32 | 67 |
| 84 | 5 NumKeys | UInt32 | 2 |
| 88 | 6 Cycle | Bool | 0 |

The name occupies bytes starting at 10,213. Align the next object to eight bytes relative to the body. The owned `AnimationAsset` header begins at 10,244, selects `0xceafe7c0` and has inline data at 10,276. This base has size 71, alignment 8 and the following fields.

| Offset in base value | Slot | Type | Observed value |
|---:|---|---|---|
| 0 | −2 name | String | Null |
| 16 | −1 base | DataRef | Null |
| 24 | −3 key | Guid | All zero |
| 40 | 5 ChannelToDofAsset | Guid | First four bytes `00 00 0c 48`, shared key 3144 |
| 56 | 0 CodecType | UInt32 | `0x52415720` |
| 60 | 1 AnimId | UInt32 | `0xd94cc16c` |
| 64 | 2 TrimOffset | Float | 0 |
| 68 | 3 EndFrame | UInt16 | 1 |
| 70 | 4 Additive | Bool | `0xff` |

The key times at 10,348 are `00 00 01 00`. The data starts at 10,352 and contains two frames of 320 floats. Its end is 12,912, exactly the start of the relocation table. The table holds `4, 72, 80, 40, 56`.

These are the count, then the pointer fields for the name, base, key times and samples in traversal order. The next block starts at 12,932. For a fresh absolute action set Additive to false, generate the sample values from the rig and link a new local channel map.

The original additive data here demonstrates storage only.

### Acceptance checks for the exporter

The byte and source checks here did not exercise Rime serialization or engine playback. Verify both before accepting a new exporter.

1. Check that one reflection block precedes the data and that each declared block size reaches the next block start.
2. Check each populated entry's child hash against its target layout. Check every owned object's header hash against the gathered layouts.
3. Enumerate live pointers from the values. Compare their field positions with the relocation table and verify each target stays inside its body at the declared alignment.
4. Check the runtime type of every indexed top-level object. Resolve each required GUID to a compatible object.
5. Load the set through the game resource loader. Inspect the actor, scene matrix and selected controller, then run playback.
