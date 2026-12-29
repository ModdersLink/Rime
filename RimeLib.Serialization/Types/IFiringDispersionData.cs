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
	/// FiringDispersionData, declared in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Incom, Walrus, Blittable | ValueType in Contact, DAI, Glacier, Havana, Jupiter, Kingston, PVZGW1, PVZGW2, Pamplona, Tunguska, Warsaw, Whiteshark, ValueType in MOHW, NFS12, PVZGW3, Venice.<br/>
	/// </remarks>
	public interface IFiringDispersionData
	{
		/// <remarks>
		/// MinAngle: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MinAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAngle: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MaxAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncreasePerShot: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float IncreasePerShot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecreasePerSecond: 'Float32' in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 5.0 in Casablanca, Contact, DAI, Glacier, Havana, Incom, Jupiter, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float DecreasePerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumSubdividesForUniformDispersion: 'UInt32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 4 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		uint NumSubdividesForUniformDispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumInnerCirclesForUniformDispersion: 'UInt32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 1 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		uint NumInnerCirclesForUniformDispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableUniformDispersion: 'Boolean' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		bool EnableUniformDispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawMultiplier: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 1.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float YawMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchMultiplier: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 1.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float PitchMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DispersionMode: 'DispersionMode' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		DispersionMode DispersionMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlternateShapeDisplacementPairs: 'ShapeDisplacementPairList[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IShapeDisplacementPairList> AlternateShapeDisplacementPairs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapeDisplacementPairs: 'ShapeDisplacementPair[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IShapeDisplacementPair> ShapeDisplacementPairs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapeDisplacementPitchMult: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float ShapeDisplacementPitchMult
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapeDisplacementYawMult: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float ShapeDisplacementYawMult
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FocusTargetMultiplier: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float FocusTargetMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapeDisplacementLoopStart: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		int ShapeDisplacementLoopStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapeDisplacementLoopEnd: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1 in PVZGW3.<br/>
		/// </remarks>
		int ShapeDisplacementLoopEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DispersionRotationPerShot: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		float DispersionRotationPerShot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FocusIncreasePerSecond: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		float FocusIncreasePerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FocusTargetExponent: 'UInt32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1 in PVZGW3.<br/>
		/// </remarks>
		uint FocusTargetExponent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FocusDecreasePerSecond: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		float FocusDecreasePerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DispersionRequiresHomingTarget: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool DispersionRequiresHomingTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomDispersionEnabledForAI: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool RandomDispersionEnabledForAI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShapeDisplacementIndexResetByFiringStarted: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool ShapeDisplacementIndexResetByFiringStarted
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
