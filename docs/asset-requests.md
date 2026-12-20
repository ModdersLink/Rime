# Asset requests and the MapEditor request types

## Asset requests

`build_asset`, `build_shaders` and `inspect_asset` read an asset request (`AssetRequest` in `RimeLib.Toolkit/Authoring/AssetEditor.cs`):

```json
{"asset": "asset.json", "editor": {}, "library": {}, "preview": 3, "target": {}, "declarations": []}
```

- `asset` is the Blender document, by a path relative to the request file.
- `editor` is MapEditor's editor state. `AssetEditor.Apply` merges it into the document: a slot whose scope is unset, empty or `material` takes its `library` entry (`AssetEditor.Effective`) (null means unedited), a typed graph becomes the slot's expression, an untyped graph builds as an unedited slot, `fixed` overrides the part's `fixed`, the connections are the editor's only, and the animation graph loses its positions. Rime ignores the other editor members.
- `preview` is the base revision of a preview build: the asset is built as `preview/<id>` named `preview/<preview>/<name>`, and each unedited slot gets its color times its Blender texture as its expression.
- `target` is the level to build for. `declarations` (`build_shaders` only) are the loaded base mesh's.

`build_asset` also reads an effective document without an editor, which keeps its own `connections`.

`inspect_asset` writes the summary, saved `editor` and `effective` editor to `asset.json`. Set `"import": true` and supply the editor (an empty object on first import) to merge Blender's fixed flags and connection changes. Omit `import` on refresh to keep later edits. The effective editor includes shared materials from `library`.

## MapEditor request and report types

MapEditor's `WebUI/src/script/modules/RimeRequests.ts` holds the TypeScript interfaces of the requests its WebUI sends: `ShaderInspectionRequest`, `SurfaceGenerationRequest`, `AnimationInspectionRequest`, `CatalogRequest` and the records they hold. It also includes the `inspect_animation` report, `AnimationInspection`. Report fields follow the serializer’s rules for null and omitted values. `write_typescript` writes it from those records. After changing one, run it from the base context and commit the result in MapEditor:

```
write_typescript <MapEditor>/WebUI/src/script/modules/RimeRequests.ts
```
