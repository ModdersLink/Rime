# derive_material_relations

Gives content from another level (a vehicle, a weapon) the material relations it would have had there, on any level,
without shipping a level partition.

## Why

A Frostbite 2 level's `MaterialGridData` has rows only for the materials that level uses. `MaterialIndexMap` maps a
global material index (one of the 180 in `Materials/MaterialContainer`, the same game-wide) to the grid's row, and 0
means "no row". `InteractionGrid[row].Items[column]` is a `MaterialRelationPropertyPair`: the material half
(effects, sounds, decals, vehicle effects) and the property half (damage, penetration, terrain destruction). Damage is
looked up as (projectile property, target property).

A material with no row resolves to the default row, which relates to nothing. A vehicle from another level whose body
material the level lacks takes no damage, and a weapon whose projectile material it lacks deals none.

Every retail grid is a consistent piece of one global grid. Across BF3's 49 grids, every pair that two or more grids
relate is related the same way. So a missing row and column can be assembled exactly from the grids that have them.
No global grid partition ships. The union of the level grids is the only source.

## Usage

```
derive_material_relations <destination.lua> <partition;partition;...|@file> [missing|all] [grid regex]
```

- `partitions`: the content whose materials to cover, e.g. vehicle blueprints. Its materials are derived as
  `derive_materials` derives a level's: the EBX material references and the Havok physics data it reaches.
- `missing` (default) writes only the materials some covered grid lacks. `all` writes every material the content uses.
- `grid regex` picks the grids whose gaps count, e.g. `^levels/(mp_|xp)` for multiplayer. The relations still come
  from every grid.

## The table

```lua
return {
	defaultMaterial = 0,
	gridMaterials = { ... },            -- every material some grid has a row for
	instances = { { "MaterialRelationDamageData", { collisionDamageMultiplier = 1, ... } }, ... },
	pairs = { { { material-half instances }, { property-half instances } }, ... },
	materials = {
		[167] = { name = "bikeDamage", analog = 168, properties = <pair>,
			row = { [j] = <pair>, ... },     -- 167's relation to j (InteractionGrid[167][j])
			column = { [j] = <pair>, ... },  -- j's relation to 167 (InteractionGrid[j][167])
			approximated = { row = { j, ... }, column = { j, ... } } },
	},
}
```

Fields are named as VEXT names them (camelCase). A reference is `{ ref = { partitionGuid, instanceGuid }, type =
<declared type> }`, to be resolved at runtime with `ResourceManager:FindInstanceByGuid` and cast to `type`. Relation
data references only effects, sounds and decals.

`row` and `column` cover every material in `gridMaterials`, so a runtime merge never needs anything else. A pair that no
grid relates means the two materials never share a level, so the game has no answer for it. That pair takes the
relation of the material's closest analog (the material whose relations agree most with its own) and is listed under
`approximated`.

## At runtime

On `Partition:Loaded` for the level's `MaterialGridData`, for each material `m` with `materialIndexMap[m + 1] == 0`:

1. give it the next row number;
2. add its `properties` pair to `materialProperties`;
3. add a column to every existing row from `column`;
4. add a row with `row`, the new materials' columns included.

Create each instance once and share it, as the retail grid does.
