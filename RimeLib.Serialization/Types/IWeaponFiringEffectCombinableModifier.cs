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
	/// WeaponFiringEffectCombinableModifier, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IWeaponFiringEffectCombinableModifier :
		IWeaponModifierDynamicBase
	{
		/// <remarks>
		/// FiringEffectArrayIndexToOverride: 'UInt32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		uint FiringEffectArrayIndexToOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireEffect1p: 'FireEffectData' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { ZoomOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, ZoomRotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Rotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Offset: { X: 0.0, Y: 0.0, Z: 0.0 }, AttachBone: { SkeletonID: null, Bone: null }, Effect: null, EffectForFriendlies: null, UpdateTransform: false, StopLoopingEffects: false, DisableDuringZoom: false, UseShootSpaceRotation: false, UseZoomRotation: false, UseZoomOffset: false } in Glacier, { ZoomRotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Rotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Offset: { X: 0.0, Y: 0.0, Z: 0.0 }, ZoomOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, Effect: null, EffectForFriendlies: null, UseZoomOffset: false, UpdateTransform: false, DisableDuringZoom: false, UseZoomRotation: false, StopLoopingEffects: false, UseShootSpaceRotation: false } in Kingston.<br/>
		/// </remarks>
		IFireEffectData FireEffect1p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireEffect3p: 'FireEffectData' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { ZoomOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, ZoomRotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Rotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Offset: { X: 0.0, Y: 0.0, Z: 0.0 }, AttachBone: { SkeletonID: null, Bone: null }, Effect: null, EffectForFriendlies: null, UpdateTransform: false, StopLoopingEffects: false, DisableDuringZoom: false, UseShootSpaceRotation: false, UseZoomRotation: false, UseZoomOffset: false } in Glacier, { ZoomRotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Rotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Offset: { X: 0.0, Y: 0.0, Z: 0.0 }, ZoomOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, Effect: null, EffectForFriendlies: null, UseZoomOffset: false, UpdateTransform: false, DisableDuringZoom: false, UseZoomRotation: false, StopLoopingEffects: false, UseShootSpaceRotation: false } in Kingston.<br/>
		/// </remarks>
		IFireEffectData FireEffect3p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponFiringEffectCombinableModifierAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt WeaponFiringEffectCombinableModifierAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
