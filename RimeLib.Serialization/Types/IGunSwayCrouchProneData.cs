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
	/// GunSwayCrouchProneData, declared in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous | ValueType in Incom, Walrus, ValueType in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IGunSwayCrouchProneData
	{
		/// <remarks>
		/// NoZoom: 'GunSwayBaseMoveData' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } } in Contact, Havana, PVZGW1, PVZGW2, Venice, Whiteshark, { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 } } in Incom, Tunguska, Walrus, { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } } in NFS12, { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } } in Warsaw.<br/>
		/// </remarks>
		IGunSwayBaseMoveData NoZoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Zoom: 'GunSwayBaseMoveData' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } } in Contact, Havana, PVZGW1, PVZGW2, Venice, Whiteshark, { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 } } in Incom, Tunguska, Walrus, { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } } in NFS12, { BaseValue: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Moving: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 }, Recoil: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 }, GunSwayLag: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } } in Warsaw.<br/>
		/// </remarks>
		IGunSwayBaseMoveData Zoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
