# Native formats for asset authoring

These chapters describe the Battlefield 3 formats that Rime's authoring writers produce, with the engine readers that define them.

## Reading order

The request that `build_asset` reads is in [asset requests](../asset-requests.md). The chapters below contain the binary layouts and construction algorithms.

1. [Animation](animation.md) traces a model from its partition to playback.
   - [Bank writer](animation-bank.md) covers package headers, reflection, field layout, imports, relocation and worked binary records.
   - [Rig and actor](animation-rig.md) builds the two skeletons, pose slots, defaults, features and update operations. The worked model has a base and a hinged lid.
   - [Action and clip writer](animation-clips.md) samples Blender, writes channel maps and raw frames, extracts motion, wraps loops and binds a prefab.
   - [Graph compiler](animation-graphs.md) constructs inputs, timed tags, blends, states, conditions and transitions. It includes a complete idle and movement graph.
2. [Meshes and collisions](meshes-and-collisions.md) builds rigid, skinned and composite meshes, including declarations, buffers, bone palettes, part masks, streaming and a complete triangle layout.
   - [Ordinary collision](collisions.md) builds primitive, hull, compound and triangle shapes, query trees, material lookups, physics resources and fixups.
   - [Bone collision and ragdolls](ragdolls.md) covers capsules, simulated bodies, joint frames, angular limits, skeleton mapping and standalone Havok files.
   - [Destruction](destruction.md) covers breakable pieces, child keys, connections, display parts, debris, entity components and replication. The worked wall connects these records.
3. [Shaders and materials](shaders-and-materials.md) covers the material expression, how Rime lowers it onto a template's pixel programs, and a worked new shader for both sampled render paths.
   - [Materials](materials.md) covers effective parameter values, object variations, texture and partition writers.
   - Runtime traces solution selection and specifies live preview without replacing global shader data.
   - [Database writer](shader-database.md) builds the path containers, stage pools, constants, states, solution records and surface lookup tables.

## Format research baseline

The compatibility reference is the installed game data and the runtime behaviour observed with it. Rime `7f38b655` supplies implementation candidates and sample partition exports. Where they differ, the chapters identify the relevant reader, writer and consequence. Installed observations use base Windows Battlefield 3 data, primarily `Globals` and `Levels/MP_Subway/MP_Subway`. The figures describe those samples. A patch or another level can change pool positions, dependencies and available shaders.

- Animation checks included recomputing 246 distinct non-native layout name and hash pairs and walking the flag's 203 relocation positions. The static package extension is shorter than Rime's reader assumes. Several typed controller and feature references are too narrow. Use the actual registered slots.
- Mesh checks covered 1,339 distinct sets. The set and level flags have different meanings despite the shared Rime enum. The handoff includes embedded and separately catalogued geometry. The proposed Blender axis mapping, tangent convention and texture streaming estimate need a visual check.
- Collision checks included a real triangle whose part and material differ, standalone ragdoll files at both pointer widths and the Paris facade's 45 breakable parts, 331 leaf keys and 110 connections. The baseline Rime revision needed changes for separate triangle user data and material, conservative query bounds, standalone fixups and some destruction records. A serialized display mapping cannot supply missing runtime callbacks.
- Shader checks included both path containers, all 15,134 stored state hashes, the declaration checksums and selected compiled input, binding and output records. Original graph source is unavailable in the sampled cooked assets. The illustrated compiler targets mesh surfaces with known pass interfaces. Editing values on other surfaces is possible wherever the runtime binding can be resolved.

Prefer the native playback and data paths. Keep the existing behavior for untouched content. Material booleans that the game ignores for existing assets stay ignored.
