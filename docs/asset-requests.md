# Build and inspect assets with MapEditor requests

Use `inspect_asset` to check which edits Rime will apply before running `build_asset` or `build_shaders`. All three commands read an `AssetRequest` defined in `RimeLib.Toolkit/Authoring/AssetEditor.cs`.

## Asset requests

The example shows the JSON fields. Replace the sample path, revision and empty objects with the values for your build.

```json
{"asset": "asset.json", "editor": {}, "library": {}, "preview": 3, "target": {}, "declarations": [], "lodGroup": "", "physicalMaterials": {}}
```

- `asset` points to the Blender document. Resolve the path relative to the request file.
- `editor` contains the MapEditor state. `library` supplies shared materials.
- `preview` supplies the base revision. In a preview build, Rime uses `preview/<id>` as the asset identifier and `preview/<preview>/<name>` as its name. For each unedited slot, Rime multiplies the slot color by its Blender texture to produce the expression.
- `target` selects the level. Only `build_shaders` uses `declarations`, which come from the loaded base mesh.
- `lodGroup` is the name of the partition with the level of detail group for `build_asset` and `build_weapon_model`.
- `physicalMaterials` has a name for each thing that `madeOf` of a part can say. Only `build_asset` uses it. `{"wood": {"stays": 1169, "breaks": 536876254}}` gives the numbers of the physical material as the physics resource stores them: `stays` for a part that weapons cannot break, `breaks` for one that they can.

### Check which edits take effect

When you supply an editor, `AssetEditor.Apply` merges it into the document.

- For a slot with an unset, empty or `material` scope, `AssetEditor.Effective` selects the `library` entry of its Blender material (`material`, or `id` in a document without it). A null entry means the slot is unedited.
- A typed graph supplies the slot expression. An untyped graph builds like an unedited slot.
- The editor's `fixed` value overrides the part's `fixed` value.
- When a slot has edits that need the Blender image and the document has none, the slot uses `lastTexture`, the last image that arrived for it.
- `heat[id]` is how bright a slot of `build_vehicle_model` is in a thermal view, from 0 to 1, or 0.5 without a value. It does not depend on the scope of the slot, and the library does not have it.
- Only the editor's connections survive. Rime removes positions from the animation graph and ignores other editor members.

If you pass an effective document to `build_asset` without an editor, the document keeps its own `connections`.

### Import or refresh an asset

On import, set `"import": true` and supply the editor. Use an empty object for the first import. Rime merges Blender's fixed flags and connection changes.

On refresh, omit `import` to preserve later edits. Check `asset.json` in the output directory. `inspect_asset` writes the summary, the saved `editor` and the `effective` editor, including shared materials from `library`.

### Keep material edits on a refresh

Set `import` to true and add `previous`, the `materials` of the last document. `AssetEditor.MergeMaterials` then brings the edits into the new document. The edits of a slot (`scopes`, `graphs`, `colors`) stay with its `id`, so a renamed material and another slot order change nothing. A slot without edits shows what Blender sent.

- `editor.slots[id]` is `{material, name}`, the Blender material that the edits were made on. When the slot now has another material, the edits stay in effect and MapEditor offers **Use Blender**. An edit for every use becomes an edit of this slot, because the shared entry belongs to the earlier material.
- `lastTexture` of a material is the last image of the slot. Rime adds it when the new document has none and the edits read the image, when another material is in the slot, or when `textureError` says that the add-on could not read the image.
- The edits of a slot that is gone stay in the editor. They return when a slot with this `id` returns.
- Documents from before `material` have one slot for each material, with the material as `id`. Rime gives its edits to every slot that shows this material.

`materials` in `asset.json` is the list with `lastTexture`. Store it in place of the document's own.

## MapEditor request and report types

MapEditor's web interface reads `WebUI/src/script/modules/RimeRequests.ts`. Rime generates this file from `ShaderInspectionRequest`, `SurfaceGenerationRequest`, `AnimationInspectionRequest`, `CatalogRequest` and their nested records. It also includes `AnimationInspection`, the report from `inspect_animation`. Report fields follow the serializer's rules for null and omitted values.

After changing a record, replace `<MapEditor>` with the MapEditor directory and run `write_typescript` in the Base context. Commit the generated file in MapEditor.

```
write_typescript <MapEditor>/WebUI/src/script/modules/RimeRequests.ts
```
