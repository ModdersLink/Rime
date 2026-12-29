///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// MeshScatteringInstanceData, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IMeshScatteringInstanceData
	{
		/// <summary>
		/// The type of MeshScatteringInstanceData.SpawnMip, which differs between games.
		/// </summary>
		/// <remarks>
		/// TerrainMipSize: 'TerrainMipSize' from Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// MeshScatteringSpawnMip: 'MeshScatteringSpawnMip' from FC25, Madden25.<br/>
		/// </remarks>
		public union SpawnMipUnion(TerrainMipSize, MeshScatteringSpawnMip);

		/// <remarks>
		/// BaseData: 'MeshScatteringBaseData' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { UserData: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, OrientationVariation: 0.0, Definition: { Id: 0 }, RotationVariation: 1.0, HeightOffset: 0.0, Rotation: 0, Orientation: 0, _field_0x5c8498fa: true, _field_0xc7c14969: true, OrientWithVirtualTextureNormal: false } in Dingo, { UserData: { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 }, RotationVariation: 1.0, Rotation: 0, HeightOffset: 0.0, OrientationVariation: 0.0, Definition: { Id: 0 }, Orientation: 0, HeightOffsetWithDisplacement: true, OrientWithVirtualTextureNormal: false, HeightOffsetApplyScale: true } in Dingo_1.0.32.5, { UserData: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Definition: { id: 0 }, Rotation: 0, Orientation: 0, HeightOffset: 0.0, OrientationVariation: 0.0, RotationVariation: 1.0, HeightOffsetApplyScale: true, HeightOffsetWithDisplacement: true, OrientWithVirtualTextureNormal: false } in FC25, FC26, Madden25, Madden26, { UserData: { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 }, Definition: { Id: 0 }, RotationVariation: 1.0, OrientationVariation: 0.0, HeightOffset: 0.0, Orientation: 0, Rotation: 0, HeightOffsetWithDisplacement: true, HeightOffsetApplyScale: true, OrientWithVirtualTextureNormal: false } in Glacier.<br/>
		/// </remarks>
		IMeshScatteringBaseData BaseData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x64b95e95: 'Vec4' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 } in Dingo.<br/>
		/// </remarks>
		IVec4 _field_0x64b95e95
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x652e1ab0: 'Vec4' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1.0, w: 0.0 } in Dingo.<br/>
		/// </remarks>
		IVec4 _field_0x652e1ab0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinScale: 'Vec2' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { x: 0.8, y: 0.8 } in Dingo, FC25, FC26, Madden25, Madden26, { X: 0.8, Y: 0.8 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec2 MinScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxScale: 'Vec2' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { x: 1.2, y: 1.2 } in Dingo, FC25, FC26, Madden25, Madden26, { X: 1.2, Y: 1.2 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec2 MaxScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Variation: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 1.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		float Variation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Octaves: 'Int32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		int Octaves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3a1f7a53: '_type_0x0945aab1' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1 in Dingo.<br/>
		/// </remarks>
		_type_0x0945aab1 _field_0x3a1f7a53
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x69259075: '_type_0x0945aab1' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1 in Dingo.<br/>
		/// </remarks>
		_type_0x0945aab1 _field_0x69259075
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnMip: 'TerrainMipSize' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, 'MeshScatteringSpawnMip' in FC25, Madden25.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 3 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		SpawnMipUnion SpawnMip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Density: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 1.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		float Density
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleDistribution: 'MeshScatteringScaleDistribution' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		MeshScatteringScaleDistribution ScaleDistribution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DensityByMaskCurve: 'Vec4' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 1.0, w: 0.0 } in Dingo_1.0.32.5, Glacier, { x: 0.0, y: 0.0, z: 1.0, w: 0.0 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IVec4 DensityByMaskCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleByMaskCurve: 'Vec4' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 } in Dingo_1.0.32.5, Glacier, { x: 0.0, y: 0.0, z: 0.0, w: 1.0 } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IVec4 ScaleByMaskCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
