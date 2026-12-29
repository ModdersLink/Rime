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
	/// WeaponOverheatModifier, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IWeaponOverheatModifier :
		IWeaponModifierBase,
		IWeaponModifierDynamicBase
	{
		/// <remarks>
		/// Overheat: 'OverHeatData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { OverHeatEffect: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, EffectForFriendlies: null, UseZoomOffset: false, UseShootSpaceRotation: false, UseZoomRotation: false, DisableDuringZoom: false, UpdateTransform: false, StopLoopingEffects: false }, OverHeatEffect1p: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, EffectForFriendlies: null, UseZoomOffset: false, UseShootSpaceRotation: false, UseZoomRotation: false, DisableDuringZoom: false, UpdateTransform: false, StopLoopingEffects: false }, HeatPerBullet: 0.0, HeatDropPerSecond: 0.2, OverHeatDropDelay: 0.0, OverHeatPenaltyTime: 3.0, OverHeatThreshold: 0.8, RoFPenaltyMultiplierCurve: null, StopZoomWhenOverheated: false } in Casablanca.<br/>
		/// </remarks>
		IOverHeatData Overheat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatPerBullet: 'Float32' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: -1.0 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float HeatPerBullet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatDropPerSecond: 'Float32' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: -1.0 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float HeatDropPerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverheatedPenaltyTime: 'Float32' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: -1.0 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float OverheatedPenaltyTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverHeatThreshold: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: -1.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float OverHeatThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverHeatDropDelay: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: -1.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float OverHeatDropDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatPerBulletMultiplier: 'Float32' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: 1.0 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float HeatPerBulletMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatDropPerSecondMultiplier: 'Float32' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: 1.0 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float HeatDropPerSecondMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverheatedPenaltyTimeMultiplier: 'Float32' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: 1.0 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float OverheatedPenaltyTimeMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverheatDropDelayMultiplier: 'Float32' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: 1.0 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float OverheatDropDelayMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverheatedDropMultiplier: 'Float32' in Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: 1.0 in Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float OverheatedDropMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponOverheatModifierAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt WeaponOverheatModifierAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatIncreasePerSecond: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: -1.0 in Incom, Walrus.<br/>
		/// </remarks>
		float HeatIncreasePerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverheatThreshold: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: -1.0 in Incom, Walrus.<br/>
		/// </remarks>
		float OverheatThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverheatDropDelay: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: -1.0 in Incom, Walrus.<br/>
		/// </remarks>
		float OverheatDropDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatIncreasePerSecondMultiplier: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 1.0 in Incom, Walrus.<br/>
		/// </remarks>
		float HeatIncreasePerSecondMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
