# Frostbite 2.0 materials and variations

A material specifies how the renderer shades part of a mesh. It names
a [surface shader](shaders.md) and supplies parameters such as color.
A material variation can replace the shader or change individual
parameters while retaining the same geometry.

Battlefield 3 stores the material choices for each mesh and object
variation in the level's `MeshVariationDatabase`. Each entry refers
to a list of material slots. A [mesh subset](meshes.md) selects one
slot by index. Its row gives the base material, optional variation
and texture bindings. For example, two parasols can share a mesh
but use different colors for the canopy.

## Identify the placement

For an ordinary placement, follow `ReferenceObjectData.Blueprint` to
the mesh and `ReferenceObjectData.ObjectVariation` to the variation.
A `BlueprintAndVariationPair` uses `BaseAsset` and `Variation` for the
same purpose. The variation contributes its 32-bit `NameHash`. Use
zero when the placement has no variation.

For a static model group, locate the member in
`StaticModelGroupEntityData.MemberDatas`. Follow its `MeshEntityType`
or `MemberType` and use the instance's `InstanceObjectVariation` value.
Instances of one member can select different variations. A mesh used
by a particle emitter can bypass the variation database.

The lookup key places the mesh's unsigned name hash in the upper
32 bits and the variation hash in the lower 32 bits.

```text
key = (uint64(mesh.NameHash) << 32) | entry.VariationAssetNameHash
```

This key combines fields from separate records. The entry stores a
mesh reference and a variation hash. A missing key does not trigger a
second lookup with hash zero. An explicit redirect can reuse the plain
entry for a mesh whose appearance stays the same under a variation.

## Follow the database references

Open the [EBX partition](ebx.md) and find its primary instance by the
identifier in the header. Read `MeshVariationDatabase.Entries` and
`RedirectEntries` as arrays of references to local entry instances.
Resolve ordinary entries before redirects. In Frostbite 2013.2 both
arrays hold structures directly.

These offsets count bytes from the declared start of each record in
one Windows layout. Use the partition's byte order and field descriptors.
References, hashes, array indices and string offsets occupy four bytes.

| Record | Bytes | Fields and offsets |
| --- | ---: | --- |
| `ObjectVariation` | 16 | `NameHash` 12 |
| `MeshAsset` | 40 | `NameHash` 24, `Materials` 32 |
| `MeshVariationDatabase` | 20 | `Entries` 12, `RedirectEntries` 16 |
| `MeshVariationDatabaseEntry` | 20 | `Mesh` 8, `VariationAssetNameHash` 12, `Materials` 16 |
| `MeshVariationDatabaseMaterial` | 12 | `Material` 0, `MaterialVariation` 4, `TextureParameters` 8 |

The entry's `Materials` array holds inline rows. Read the zero-based
slot at byte 16 of the subset record. Compare `MeshAsset.Materials[slot]`
with the row's `Material`. When they differ, the draw follows database
order. Several subsets can reuse one slot.

For a synthetic example, suppose the first of three rows starts at
partition byte 512. Slot 2 selects byte `512 + 2 × 12 = 536`. Read
the material reference there, the variation reference at 540 and the
texture array index at 544. Zero in the reference at 540 means no
material variation. Zero at 544 selects array descriptor zero.

## Resolve shader values and textures

The base and variation each contain an inline shader structure.
A null shader reference in the variation inherits the base surface.
A nonzero reference selects a replacement surface. Match parameter
overrides by name and category. A variation can override a vector
while retaining the other base values.

| Record | Bytes | Fields and offsets |
| --- | ---: | --- |
| `MeshMaterial` | 32 | `ShaderInstance` reference 8, inline `Shader` 12 |
| `MeshMaterialVariation` | 28 | Inline `Shader` 8 |
| `SurfaceShaderInstanceData` | 12 | `Shader` reference 8 |
| `SurfaceShaderInstanceDataStruct` | 20 | Surface reference 0, boolean, vector, vector array and texture array indices at 4, 8, 12 and 16 |
| `BoolShaderParameter` | 8 | Name 0, one-byte value 4 |
| `VectorShaderParameter` | 32 | Four floats 0, type 16, name 20. Align to 16 bytes |
| `VectorArrayShaderParameter` | 12 | Name 0, type 4, array of four-float vectors 8 |
| `TextureShaderParameter` | 8 | Name 0, `TextureAsset` reference 4 |

Read the row's `TextureParameters` for the actual [texture bindings](textures.md).
An empty inline texture list can coexist with a populated row. A binding
that matches the base texture does not reveal whether the variation
explicitly selected it.

Check the [compiled shader](shaders.md) for external parameter handles.
Hash the full asset name for a mesh, variation or surface. For an
external parameter use its bare name. Omit the terminating zero.
Start with 5381. For each byte, convert uppercase ASCII letters to
lowercase, multiply the running value by 33, then apply exclusive OR
with the byte. Keep the low 32 bits after each step. For example,
`Color` yields `0x0a8c06d8` and `Diffuse` yields `0xa6c6f28b`.

## Trace a shipped parasol

In the base Windows MP_Subway database, the mesh
`props/streetprops/parasol_01/parasol_01a_mesh` has hash `0xfc60c226`.
Replace the suffix `_mesh` with `_v4` for the variation name. Its hash
is `0x61ca02b7`, giving key `0xfc60c22661ca02b7`. The entry starts at
byte 163292 of the decoded partition. Its two material rows start at
213980.

Slot 0 selects the `_v4_shader` surface. The variation replaces
`Color` with (1, 1, 1, 1) and `Color2` with (0.782, 0.288, 0.047,
0.047). Slot 1 retains the original material. Both texture lists
are empty.

The parasol's descriptors place the mesh name hash at 36 and vector
names, types and values at 0, 4 and 16. Use those offsets for this
asset. Reading the vector at offset zero as in the table would
interpret the parameter name and type as floats.

[engine index](README.md)
