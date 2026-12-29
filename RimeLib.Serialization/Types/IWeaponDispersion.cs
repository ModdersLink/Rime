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
	/// WeaponDispersion, declared in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Incom, Walrus, Blittable | ValueType in Contact, DAI, Glacier, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, ValueType in PVZGW3.<br/>
	/// </remarks>
	public interface IWeaponDispersion
	{
		/// <remarks>
		/// StandDispersion: 'FiringDispersionData' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Contact, DAI, Glacier, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, none in PVZGW3.<br/>
		/// Default: { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0, NumSubdividesForUniformDispersion: 4, NumInnerCirclesForUniformDispersion: 1, EnableUniformDispersion: false } in Casablanca, Tunguska, { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0 } in Contact, DAI, Havana, Incom, Jupiter, Pamplona, Walrus, Warsaw, Whiteshark, { MinAngle: 0.0, NumInnerCirclesForUniformDispersion: 1, IncreasePerShot: 0.0, NumSubdividesForUniformDispersion: 4, MaxAngle: 0.0, DecreasePerSecond: 5.0, EnableUniformDispersion: false } in Glacier, { NumInnerCirclesForUniformDispersion: 1, MinAngle: 0.0, NumSubdividesForUniformDispersion: 4, DecreasePerSecond: 5.0, MaxAngle: 0.0, IncreasePerShot: 0.0, EnableUniformDispersion: false } in Kingston, { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0, YawMultiplier: 1.0, PitchMultiplier: 1.0 } in PVZGW1, { DispersionMode: 0, MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0, YawMultiplier: 1.0, PitchMultiplier: 1.0 } in PVZGW2, { AlternateShapeDisplacementPairs: null, ShapeDisplacementPairs: null, MinAngle: 0.0, ShapeDisplacementPitchMult: 1.0, PitchMultiplier: 1.0, ShapeDisplacementYawMult: 1.0, FocusTargetMultiplier: 1.0, ShapeDisplacementLoopStart: 0, ShapeDisplacementLoopEnd: -1, DispersionRotationPerShot: 0.0, IncreasePerShot: 0.0, YawMultiplier: 1.0, DispersionMode: 0, MaxAngle: 0.0, FocusIncreasePerSecond: 0.0, DecreasePerSecond: 5.0, FocusTargetExponent: 1, FocusDecreasePerSecond: 0.0, DispersionRequiresHomingTarget: false, RandomDispersionEnabledForAI: false, ShapeDisplacementIndexResetByFiringStarted: true } in PVZGW3.<br/>
		/// </remarks>
		IFiringDispersionData StandDispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrouchDispersion: 'FiringDispersionData' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Contact, DAI, Glacier, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0, NumSubdividesForUniformDispersion: 4, NumInnerCirclesForUniformDispersion: 1, EnableUniformDispersion: false } in Casablanca, Tunguska, { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0 } in Contact, DAI, Havana, Incom, Jupiter, Pamplona, Walrus, Warsaw, Whiteshark, { MinAngle: 0.0, NumInnerCirclesForUniformDispersion: 1, IncreasePerShot: 0.0, NumSubdividesForUniformDispersion: 4, MaxAngle: 0.0, DecreasePerSecond: 5.0, EnableUniformDispersion: false } in Glacier, { NumInnerCirclesForUniformDispersion: 1, MinAngle: 0.0, NumSubdividesForUniformDispersion: 4, DecreasePerSecond: 5.0, MaxAngle: 0.0, IncreasePerShot: 0.0, EnableUniformDispersion: false } in Kingston, { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0, YawMultiplier: 1.0, PitchMultiplier: 1.0 } in PVZGW1, { DispersionMode: 0, MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0, YawMultiplier: 1.0, PitchMultiplier: 1.0 } in PVZGW2.<br/>
		/// </remarks>
		IFiringDispersionData CrouchDispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProneDispersion: 'FiringDispersionData' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Contact, DAI, Glacier, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0, NumSubdividesForUniformDispersion: 4, NumInnerCirclesForUniformDispersion: 1, EnableUniformDispersion: false } in Casablanca, Tunguska, { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0 } in Contact, DAI, Havana, Incom, Jupiter, Pamplona, Walrus, Warsaw, Whiteshark, { MinAngle: 0.0, NumInnerCirclesForUniformDispersion: 1, IncreasePerShot: 0.0, NumSubdividesForUniformDispersion: 4, MaxAngle: 0.0, DecreasePerSecond: 5.0, EnableUniformDispersion: false } in Glacier, { NumInnerCirclesForUniformDispersion: 1, MinAngle: 0.0, NumSubdividesForUniformDispersion: 4, DecreasePerSecond: 5.0, MaxAngle: 0.0, IncreasePerShot: 0.0, EnableUniformDispersion: false } in Kingston, { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0, YawMultiplier: 1.0, PitchMultiplier: 1.0 } in PVZGW1, { DispersionMode: 0, MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0, YawMultiplier: 1.0, PitchMultiplier: 1.0 } in PVZGW2.<br/>
		/// </remarks>
		IFiringDispersionData ProneDispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpDispersionAngle: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float JumpDispersionAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProneTransitionDispersionAngle: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float ProneTransitionDispersionAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveDispersionAngle: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MoveDispersionAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveZoomedDispersionAngle: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MoveZoomedDispersionAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecreasePerSecond: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 5.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float DecreasePerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
