# Frostbite 2013.2 materials and variations

A material specifies how the renderer shades part of a mesh. It names
a [surface shader](shaders.md) and supplies parameters such as color.
A material variation can replace the shader or change individual
parameters while retaining the same geometry.

In Battlefield 4, the `MeshVariationDatabase` stores an entry for
each combination of mesh and object variation that it defines.
The object placement selects the variation. Each [mesh subset](meshes.md)
then selects a slot in the entry's material array. Its row identifies
the base material, an optional material variation and the named
textures for the draw. Two placements can use different textures
even when they share the same base material.

## Find the entry for a placement

1. Follow `ReferenceObjectData.Blueprint` to the placed object and find
   its `MeshAsset`. Keep the mesh reference. The 64-bit
   `MeshSetResource` identifies geometry and cannot select a database
   entry by itself.
2. Follow `ReferenceObjectData.ObjectVariation` to
   `ObjectVariation.NameHash`. Use the stored unsigned 32-bit value.
   A placement without an object variation uses zero.
3. Open the [EBX partition](ebx.md) whose primary instance is
   `MeshVariationDatabase`. Look for an element of `Entries` whose
   `Mesh` resolves to the same asset and whose `VariationAssetNameHash`
   equals the placement hash. Compare resolved identities. Import
   indices are local to each partition.
4. Read the subset's unsigned material index at byte 16 of its subset
   record. Use that zero-based slot in the entry's `Materials` array.
   Compare its `Material` reference with `MeshAsset.Materials[slot]`.
   Keep the database row even when both references agree. It can supply
   textures absent from the mesh.

A mesh used with a variation can also have a plain entry with hash
zero. Look for an explicit match before consulting `RedirectEntries`.
A redirect identifies a shared binding by mesh and variation hash.
It has no material array or destination partition field. Check the
other loaded databases for the binding. The record alone establishes
neither a fallback to zero nor a search order among those databases.

Battlefield 4 databases also cover particle emitter meshes. A sublevel
without meshes can omit the database entirely.

## Read the database arrays

These are byte offsets from the declared start of each record in an
eight-byte-aligned Windows layout. Follow the partition's byte order
and field descriptors if its layout differs. Each object reference,
hash and array index uses four bytes. The spacing between successive
fields includes padding.

| Record | Bytes | Fields and offsets |
| --- | ---: | --- |
| `ReferenceObjectData` | 128 | `Blueprint` 24, `ObjectVariation` 96 |
| `ObjectVariation` | 32 | `NameHash` 24 |
| `MeshAsset` | 96 | `MeshSetResource` 32, `Materials` 72, `NameHash` 80 |
| `MeshVariationDatabase` | 40 | `Entries` 24, `RedirectEntries` 32 |
| `MeshVariationDatabaseEntry` | 24 | `Mesh` 0, `VariationAssetNameHash` 8, `Materials` 16 |
| `MeshVariationDatabaseRedirectEntry` | 16 | `Mesh` 0, `VariationAssetNameHash` 8 |
| `MeshVariationDatabaseMaterial` | 24 | `Material` 0, `MaterialVariation` 8, `TextureParameters` 16 |

Both database arrays hold structures directly. Frostbite 2.0 stores
references to entry instances instead. Here, use the array descriptor
to find the first element, then advance by the element size in the
table. In contrast, the mesh asset's own `Materials` array contains
references to material instances.

## Trace the override

If `MaterialVariation` is null, follow `Material` to `MeshMaterial`.
Otherwise inspect the selected `MeshMaterialVariation` alongside its
base. Both contain an inline `Shader` structure. Compare its shader
reference and parameter names to see which values the variation
supplies. A variation can declare a different surface or give values
for individual parameters.

| Record | Bytes | Fields and offsets |
| --- | ---: | --- |
| `MeshMaterial` | 112 | `ShaderInstance` reference 16, inline `Shader` 24 |
| `MeshMaterialVariation` | 56 | Inline `Shader` 16 |
| `SurfaceShaderInstanceData` | 24 | `Shader` reference 16 |
| `SurfaceShaderInstanceDataStruct` | 40 | Surface reference 0, boolean, vector, vector array and texture array indices at 8, 16, 24 and 32 |
| `BoolShaderParameter` | 16 | Name 0, one-byte value 8 |
| `VectorShaderParameter` | 32 | Four floats 0, name 16, type 24. Align to 16 bytes |
| `VectorArrayShaderParameter` | 24 | Name 0, type 8, array of four-float vectors 16 |
| `TextureShaderParameter` | 16 | Name 0, `TextureBaseAsset` reference 8 |

Read the database row's `TextureParameters` even if both inline
texture lists are empty. Each name identifies a binding and each
nonzero value references a [texture asset](textures.md). Check the
[compiled shader](shaders.md) for the corresponding external inputs.
The records alone do not establish which value wins if both inline
blocks and the row specify conflicting values for one name.

The base also carries tessellation settings at bytes 64 through 80
and a displacement map reference at 88. The scale, bias and texture
coordinate index start at 96, 100 and 104. Byte 108 controls edge
smoothing. The variation has no corresponding fields.

## Synthetic example

Suppose a placement carries hash `0x12003456`. The same mesh has
entries with hashes zero and `0x12003456`. Choose the second. Its
materials descriptor gives three rows starting at partition byte 512.

A subset with slot 2 selects byte `512 + 2 × 24 = 560`. Read the base
reference at 560, variation reference at 568 and texture array index
at 576. If the variation reference is `0x80000003`, import 3 identifies
the material variation. Follow its inline shader at offset 16.

Suppose that shader supplies a green `Color` vector and the row binds
`Diffuse` to a canvas texture. The vector comes from the variation
and the image comes from the database row. Looking only at the
variation would miss the canvas.

[engine index](README.md)
