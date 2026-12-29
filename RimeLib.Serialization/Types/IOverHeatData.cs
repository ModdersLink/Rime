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
	/// OverHeatData, declared in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IOverHeatData
	{
		/// <remarks>
		/// OverHeatEffect: 'FireEffectData' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, EffectForFriendlies: null, UseZoomOffset: false, UseShootSpaceRotation: false, UseZoomRotation: false, DisableDuringZoom: false, UpdateTransform: false, StopLoopingEffects: false } in Casablanca, { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, UseZoomOffset: false, UseZoomRotation: false, DisableDuringZoom: false, UpdateTransform: false, StopLoopingEffects: false } in Contact, DAI, Incom, Jupiter, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, { ZoomOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, ZoomRotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Rotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Offset: { X: 0.0, Y: 0.0, Z: 0.0 }, AttachBone: { SkeletonID: null, Bone: null }, Effect: null, EffectForFriendlies: null, UpdateTransform: false, StopLoopingEffects: false, DisableDuringZoom: false, UseShootSpaceRotation: false, UseZoomRotation: false, UseZoomOffset: false } in Glacier, { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, UseZoomOffset: false, UseZoomRotation: false, DisableDuringZoom: false, UpdateTransform: false, StopLoopingEffects: false, UseAsMuzzleOffset: false } in Havana, { ZoomRotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Rotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Offset: { X: 0.0, Y: 0.0, Z: 0.0 }, ZoomOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, Effect: null, EffectForFriendlies: null, UseZoomOffset: false, UpdateTransform: false, DisableDuringZoom: false, UseZoomRotation: false, StopLoopingEffects: false, UseShootSpaceRotation: false } in Kingston, { Rotation: { x: 0.0, y: 0.0, z: 0.0 }, Offset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, UseZoomOffset: false, UseZoomRotation: false, DisableDuringZoom: false, UpdateTransform: false, StopLoopingEffects: false } in NFS12, Venice, { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, ChargingEffect: null, ChargeEffects: null, UseZoomOffset: false, UseZoomRotation: false, DisableDuringZoom: false, UpdateTransform: false, StopLoopingEffects: false } in PVZGW1, PVZGW2, { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, ChargeEffects: null, ChargingEffect: null, Effect: null, UseZoomRotation: false, UseZoomOffset: false, UpdateTransform: false, DisableDuringZoom: false, StopLoopingEffects: false } in PVZGW3.<br/>
		/// </remarks>
		IFireEffectData OverHeatEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverHeatEffect1p: 'FireEffectData' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// Default: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Rotation: { x: 0.0, y: 0.0, z: 0.0 }, ZoomOffset: { x: 0.0, y: 0.0, z: 0.0 }, ZoomRotation: { x: 0.0, y: 0.0, z: 0.0 }, Effect: null, EffectForFriendlies: null, UseZoomOffset: false, UseShootSpaceRotation: false, UseZoomRotation: false, DisableDuringZoom: false, UpdateTransform: false, StopLoopingEffects: false } in Casablanca, { ZoomOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, ZoomRotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Rotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Offset: { X: 0.0, Y: 0.0, Z: 0.0 }, AttachBone: { SkeletonID: null, Bone: null }, Effect: null, EffectForFriendlies: null, UpdateTransform: false, StopLoopingEffects: false, DisableDuringZoom: false, UseShootSpaceRotation: false, UseZoomRotation: false, UseZoomOffset: false } in Glacier, { ZoomRotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Rotation: { X: 0.0, Y: 0.0, Z: 0.0 }, Offset: { X: 0.0, Y: 0.0, Z: 0.0 }, ZoomOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, Effect: null, EffectForFriendlies: null, UseZoomOffset: false, UpdateTransform: false, DisableDuringZoom: false, UseZoomRotation: false, StopLoopingEffects: false, UseShootSpaceRotation: false } in Kingston.<br/>
		/// </remarks>
		IFireEffectData OverHeatEffect1p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatPerBullet: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float HeatPerBullet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatDropPerSecond: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.2 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float HeatDropPerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverHeatDropDelay: 'Float32' in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float OverHeatDropDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverHeatPenaltyTime: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 3.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float OverHeatPenaltyTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverHeatThreshold: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.8 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float OverHeatThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoFPenaltyMultiplierCurve: 'FloatCurve' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IFloatCurve? RoFPenaltyMultiplierCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopZoomWhenOverheated: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool StopZoomWhenOverheated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverHeatDropDelayMatchRateOfFire: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool OverHeatDropDelayMatchRateOfFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageMultiplierCurve: 'FloatCurve' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IFloatCurve? DamageMultiplierCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverHeatDataAggregateReference: 'PackedEnumerationInt' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Item: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt OverHeatDataAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DropHeatWhileFiring: 'Boolean' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: true in Havana.<br/>
		/// </remarks>
		bool DropHeatWhileFiring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatIncreasePerSecond: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float HeatIncreasePerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverHeatEffectStartThreshold: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float OverHeatEffectStartThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatIncPerSecond: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float HeatIncPerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatRateOfFireIncreaseMultiplier: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float HeatRateOfFireIncreaseMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverHeatEffectPersists: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool OverHeatEffectPersists
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeatDropDelay: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		float HeatDropDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
