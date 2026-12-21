# Native formats for asset authoring

Use these chapters to trace an authored asset to the records the Windows version of Battlefield 3 reads. Start with the task you need to complete.

- To build an asset, prepare the [asset request](../asset-requests.md) and run `build_asset` in the mounted game. The [command reference](../repl-commands.md) explains how to select a game and supply request files.
- To move content between engines, check the [intermediate formats](../intermediate-formats.md) for native bytes, templates and conversion limits.
- To assemble a level, see the [level builder plan](../level-builder-plan.md). The plan separates measured coverage from proposed features.

## Reading order

Choose a topic below. Each introductory chapter links the parts of a working asset. Use the detailed chapters to check individual records.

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

   - [Database writer](shader-database.md) builds the path containers, stage pools, constants, states, solution records and surface lookup tables.
4. [Terrain](terrain.md) traces surface layers, height samples, collision and streaming. It distinguishes the current level build from proposed editing and verification steps.

## Format research baseline

Use installed content and observed engine behavior to resolve differences between a reader and a writer. The original research compared Rime `7f38b655` and sample partition exports against base Windows Battlefield 3 data, mainly `Globals` and `Levels/MP_Subway/MP_Subway`. A patch or another level can change pool positions, dependencies and available shaders. Treat the counts as sample results.

The checks below establish what the research covered. A matching binary alone cannot demonstrate that the game renders or simulates an edited asset correctly.

- Animation checks included recomputing 246 distinct non-native layout name and hash pairs and walking the flag's 203 relocation positions. The static package extension is shorter than Rime's reader assumes. Several typed controller and feature references are too narrow. Use the actual registered slots.
- Mesh checks covered 1,339 distinct sets. The set and level flags have different meanings despite the shared Rime enum. The handoff includes embedded and separately catalogued geometry. The proposed Blender axis mapping, tangent convention and texture streaming estimate need a visual check.
- Collision checks included a real triangle whose part and material differ, standalone ragdoll files at both pointer widths and the Paris facade's 45 breakable parts, 331 leaf keys and 110 connections. The baseline Rime revision needed changes for separate triangle user data and material, conservative query bounds, standalone fixups and some destruction records. A serialized display mapping cannot supply missing runtime callbacks.
- Shader checks included both path containers, all 15,134 stored state hashes, the declaration checksums and selected compiled input, binding and output records. Original graph source is unavailable in the sampled cooked assets. The illustrated compiler targets mesh surfaces with known pass interfaces. Editing values on other surfaces is possible wherever the runtime binding can be resolved.

Prefer the native playback and data paths. Keep the existing behavior for untouched content. Material booleans that the game ignores for existing assets stay ignored.
