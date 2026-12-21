# Build and inspect assets with MapEditor requests

Use `inspect_asset` to check which edits Rime will apply before running `build_asset` or `build_shaders`. All three commands read an `AssetRequest` defined in `RimeLib.Toolkit/Authoring/AssetEditor.cs`.

## Asset requests

The example shows the JSON fields. Replace the sample path, revision and empty objects with the values for your build.

```json
{"asset": "asset.json", "editor": {}, "library": {}, "preview": 3, "target": {}, "declarations": []}
```

- `asset` points to the Blender document. Resolve the path relative to the request file.
- `editor` contains the MapEditor state. `library` supplies shared materials.
- `preview` supplies the base revision. In a preview build, Rime uses `preview/<id>` as the asset identifier and `preview/<preview>/<name>` as its name. For each unedited slot, Rime multiplies the slot color by its Blender texture to produce the expression.
- `target` selects the level. Only `build_shaders` uses `declarations`, which come from the loaded base mesh.

### Check which edits take effect

When you supply an editor, `AssetEditor.Apply` merges it into the document.

- For a slot with an unset, empty or `material` scope, `AssetEditor.Effective` selects its `library` entry. A null entry means the slot is unedited.
- A typed graph supplies the slot expression. An untyped graph builds like an unedited slot.
- The editor's `fixed` value overrides the part's `fixed` value.
- Only the editor's connections survive. Rime removes positions from the animation graph and ignores other editor members.

If you pass an effective document to `build_asset` without an editor, the document keeps its own `connections`.

### Import or refresh an asset

On import, set `"import": true` and supply the editor. Use an empty object for the first import. Rime merges Blender's fixed flags and connection changes.

On refresh, omit `import` to preserve later edits. Check `asset.json` in the output directory. `inspect_asset` writes the summary, the saved `editor` and the `effective` editor, including shared materials from `library`.

## MapEditor request and report types

MapEditor's web interface reads `WebUI/src/script/modules/RimeRequests.ts`. Rime generates this file from `ShaderInspectionRequest`, `SurfaceGenerationRequest`, `AnimationInspectionRequest`, `CatalogRequest` and their nested records. It also includes `AnimationInspection`, the report from `inspect_animation`. Report fields follow the serializer's rules for null and omitted values.

After changing a record, replace `<MapEditor>` with the MapEditor directory and run `write_typescript` in the Base context. Commit the generated file in MapEditor.

```
write_typescript <MapEditor>/WebUI/src/script/modules/RimeRequests.ts
```
