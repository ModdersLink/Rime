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
	/// MeshScatteringLayerData, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IMeshScatteringLayerData
	{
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
		/// Scale: 'Vec2' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | Homogeneous | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Dingo, FC25, FC26, Madden25, Madden26, { X: 0.0, Y: 0.0 } in Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IVec2 Scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
