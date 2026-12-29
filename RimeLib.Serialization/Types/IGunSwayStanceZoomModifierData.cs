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
	/// GunSwayStanceZoomModifierData, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Incom, PVZGW3, Walrus, Blittable | ValueType in Contact, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, ValueType in Glacier, Kingston, MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IGunSwayStanceZoomModifierData
	{
		/// <remarks>
		/// DispersionMod: 'GunSwayDispersionModData' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Walrus, Blittable in Contact, Glacier, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, FirstShotDispersionModifier: 1.0, DispersionDecreaseModifier: 1.0, DispersionDecreaseIdleModifier: 1.0 } in Casablanca, { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 } in Contact, Havana, PVZGW1, PVZGW2, PVZGW3, Warsaw, Whiteshark, { MinAngleModifier: 1.0, DispersionDecreaseIdleModifier: 1.0, DispersionDecreaseModifier: 1.0, FirstShotDispersionModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0 } in Glacier, { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0, NoFireDecreasePerSecondModifier: 1.0, NoFireTimeThresholdModifier: 1.0, FirstShotDispersionModifier: 1.0 } in Incom, Tunguska, Walrus, { DispersionDecreaseIdleModifier: 1.0, DispersionDecreaseModifier: 1.0, IncreasePerShotModifier: 1.0, MinAngleModifier: 1.0, MaxAngleModifier: 1.0, FirstShotDispersionModifier: 1.0 } in Kingston, { MinAngleModifier: 1.0, MaxAngleModifier: 0.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 } in NFS12, Venice.<br/>
		/// </remarks>
		IGunSwayDispersionModData DispersionMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovingDispersionMod: 'GunSwayDispersionModData' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Walrus, Blittable in Contact, Glacier, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, FirstShotDispersionModifier: 1.0, DispersionDecreaseModifier: 1.0, DispersionDecreaseIdleModifier: 1.0 } in Casablanca, { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 } in Contact, Havana, PVZGW1, PVZGW2, PVZGW3, Warsaw, Whiteshark, { MinAngleModifier: 1.0, DispersionDecreaseIdleModifier: 1.0, DispersionDecreaseModifier: 1.0, FirstShotDispersionModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0 } in Glacier, { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0, NoFireDecreasePerSecondModifier: 1.0, NoFireTimeThresholdModifier: 1.0, FirstShotDispersionModifier: 1.0 } in Incom, Tunguska, Walrus, { DispersionDecreaseIdleModifier: 1.0, DispersionDecreaseModifier: 1.0, IncreasePerShotModifier: 1.0, MinAngleModifier: 1.0, MaxAngleModifier: 1.0, FirstShotDispersionModifier: 1.0 } in Kingston.<br/>
		/// </remarks>
		IGunSwayDispersionModData MovingDispersionMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintingDispersionMod: 'GunSwayDispersionModData' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Walrus, Blittable in Contact, Glacier, Havana, Kingston, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, FirstShotDispersionModifier: 1.0, DispersionDecreaseModifier: 1.0, DispersionDecreaseIdleModifier: 1.0 } in Casablanca, { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0 } in Contact, Havana, PVZGW1, PVZGW2, PVZGW3, Warsaw, Whiteshark, { MinAngleModifier: 1.0, DispersionDecreaseIdleModifier: 1.0, DispersionDecreaseModifier: 1.0, FirstShotDispersionModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0 } in Glacier, { MinAngleModifier: 1.0, MaxAngleModifier: 1.0, IncreasePerShotModifier: 1.0, DecreasePerSecondModifier: 1.0, NoFireDecreasePerSecondModifier: 1.0, NoFireTimeThresholdModifier: 1.0, FirstShotDispersionModifier: 1.0 } in Incom, Tunguska, Walrus, { DispersionDecreaseIdleModifier: 1.0, DispersionDecreaseModifier: 1.0, IncreasePerShotModifier: 1.0, MinAngleModifier: 1.0, MaxAngleModifier: 1.0, FirstShotDispersionModifier: 1.0 } in Kingston.<br/>
		/// </remarks>
		IGunSwayDispersionModData SprintingDispersionMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecoilMagnitudeMod: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float RecoilMagnitudeMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecoilAngleMod: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float RecoilAngleMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecoilAngleOffset: 'Float32' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Tunguska, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		float RecoilAngleOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstShotRecoilMod: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float FirstShotRecoilMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecoilDecreaseFactorMod: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float RecoilDecreaseFactorMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecoilPatternMultiplierYawMod: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float RecoilPatternMultiplierYawMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecoilPatternMultiplierPitchMod: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float RecoilPatternMultiplierPitchMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LagYawMod: 'Float32' in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Contact, Havana, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark, 1.0 in NFS12.<br/>
		/// </remarks>
		float LagYawMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LagPitchMod: 'Float32' in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Contact, Havana, PVZGW1, PVZGW2, PVZGW3, Venice, Warsaw, Whiteshark, 1.0 in NFS12.<br/>
		/// </remarks>
		float LagPitchMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalRecoilMultiplierByOrder: 'Float32[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<float> VerticalRecoilMultiplierByOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalRecoilMultiplierByOrder: 'Float32[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<float> HorizontalRecoilMultiplierByOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecoilDirectionVariationMod: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float RecoilDirectionVariationMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecoilAmplitudeDecreaseFactorMod: 'Float32' in Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus.<br/>
		/// Default: 1.0 in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float RecoilAmplitudeDecreaseFactorMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecoilMod: 'GunSwayRecoilModData' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { RecoilAmplitudeMaxModifier: 1.0, RecoilAmplitudeIncPerShotModifier: 1.0, HorizontalRecoilAmplitudeIncPerShotMaxModifier: 1.0, HorizontalRecoilAmplitudeIncPerShotMinModifier: 1.0, HorizontalRecoilAmplitudeMaxModifier: 1.0, RecoilAmplitudeDecreaseFactorModifier: 1.0 } in PVZGW3.<br/>
		/// </remarks>
		IGunSwayRecoilModData RecoilMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
