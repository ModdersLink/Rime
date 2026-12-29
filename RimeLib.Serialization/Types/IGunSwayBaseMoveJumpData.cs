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
	/// GunSwayBaseMoveJumpData, declared in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous | ValueType in Incom, PVZGW3, Walrus, ValueType in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IGunSwayBaseMoveJumpData
	{
		/// <remarks>
		/// BaseValue: 'GunSwayDispersionData' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, PVZGW3, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 } in Contact, Havana, PVZGW1, PVZGW2, PVZGW3, Venice, Whiteshark, { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 } in Incom, Tunguska, Walrus, Warsaw, { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 } in NFS12.<br/>
		/// </remarks>
		IGunSwayDispersionData BaseValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Moving: 'GunSwayDispersionData' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, PVZGW3, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 } in Contact, Havana, PVZGW1, PVZGW2, PVZGW3, Venice, Whiteshark, { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 } in Incom, Tunguska, Walrus, Warsaw, { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 } in NFS12.<br/>
		/// </remarks>
		IGunSwayDispersionData Moving
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Jumping: 'GunSwayDispersionData' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, PVZGW3, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 } in Contact, Havana, PVZGW1, PVZGW2, PVZGW3, Venice, Whiteshark, { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 } in Incom, Tunguska, Walrus, Warsaw, { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 } in NFS12.<br/>
		/// </remarks>
		IGunSwayDispersionData Jumping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sprinting: 'GunSwayDispersionData' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, PVZGW3, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 } in Contact, Havana, PVZGW1, PVZGW2, PVZGW3, Venice, Whiteshark, { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 } in Incom, Tunguska, Walrus, Warsaw, { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 } in NFS12.<br/>
		/// </remarks>
		IGunSwayDispersionData Sprinting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultingSmallObject: 'GunSwayDispersionData' in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Warsaw, Whiteshark, none in MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 } in Contact, Havana, PVZGW1, PVZGW2, PVZGW3, Venice, Whiteshark, { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 } in NFS12, { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 } in Warsaw.<br/>
		/// </remarks>
		IGunSwayDispersionData VaultingSmallObject
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultingMediumObject: 'GunSwayDispersionData' in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Warsaw, Whiteshark, none in MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 } in Contact, Havana, PVZGW1, PVZGW2, PVZGW3, Venice, Whiteshark, { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 11.0 } in NFS12, { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0, NoFireDecreasePerSecond: 15.0, NoFireTimeThreshold: 0.2 } in Warsaw.<br/>
		/// </remarks>
		IGunSwayDispersionData VaultingMediumObject
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Recoil: 'GunSwayRecoilData' in Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, PVZGW3, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 } in Contact, Havana, Incom, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { RecoilAmplitudeMax: 10.0, RecoilAmplitudeIncPerShot: 2.0, HorizontalRecoilAmplitudeIncPerShotMax: 1.0, HorizontalRecoilAmplitudeIncPerShotMin: -1.0, HorizontalRecoilAmplitudeMax: 10.0, RecoilAmplitudeDecreaseFactor: 4.0 } in PVZGW3.<br/>
		/// </remarks>
		IGunSwayRecoilData Recoil
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GunSwayLag: 'GunSwayLagData' in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Contact, Havana, PVZGW1, PVZGW2, Warsaw, Whiteshark, none in MOHW, NFS12, Venice, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { MoveStrafeModifier: 0.0, MoveForwardModifier: 0.0, RotateYawModifier: 0.0, RotatePitchModifier: 0.0, ReleaseModifier: 0.0 } in Contact, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IGunSwayLagData GunSwayLag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InAir: 'GunSwayDispersionData' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { MinAngle: 0.0, MaxAngle: 5.5, IncreasePerShot: 1.8, DecreasePerSecond: 15.0 } in PVZGW3.<br/>
		/// </remarks>
		IGunSwayDispersionData InAir
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
