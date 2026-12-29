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
	/// ZoomLevelData, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IZoomLevelData :
		IDataContainer
	{
		/// <remarks>
		/// FieldOfView: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 55.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float FieldOfView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldOfViewSP: 'Float32' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: -1.0 in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float FieldOfViewSP
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldOfViewTransition: 'FOVTransitionData' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IFOVTransitionData? FieldOfViewTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookSpeedMultiplier: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float LookSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintLookSpeedMultiplier: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.5 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SprintLookSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookSpeedSensitivityProfileOption: 'ProfileOptionDataFloat' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		IProfileOptionDataFloat? LookSpeedSensitivityProfileOption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveSpeedMultiplier: 'Float32' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MoveSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwayPitchMagnitude: 'Float32' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SwayPitchMagnitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwayYawMagnitude: 'Float32' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SwayYawMagnitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportedSwayPitchMagnitude: 'Float32' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SupportedSwayPitchMagnitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportedSwayYawMagnitude: 'Float32' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SupportedSwayYawMagnitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressedSwayPitchMagnitude: 'Float32' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SuppressedSwayPitchMagnitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressedSwayYawMagnitude: 'Float32' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SuppressedSwayYawMagnitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressedSwayMinMagnitude: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.5 in Casablanca, Kingston.<br/>
		/// </remarks>
		float SuppressedSwayMinMagnitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressedSwayFrequencyMultiplier: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 1.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float SuppressedSwayFrequencyMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressedSwayFrequencyMultiplierWhenSupported: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 1.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float SuppressedSwayFrequencyMultiplierWhenSupported
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimePitchMultiplier: 'Float32' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.1 in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float TimePitchMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeYawMultiplier: 'Float32' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.03 in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float TimeYawMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DispersionMultiplier: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float DispersionMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DispersionRotation: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float DispersionRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecoilMultiplier: 'Float32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float RecoilMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecoilFovMultiplier: 'Float32' in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Casablanca, Contact, Havana, Incom, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float RecoilFovMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraImpulseMultiplier: 'Float32' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 1.0 in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float CameraImpulseMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartFadeToBlackAtTime: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.1 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float StartFadeToBlackAtTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeToBlackDuration: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.2 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float FadeToBlackDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartFadeFromBlackAtTime: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.3 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float StartFadeFromBlackAtTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeFromBlackDuration: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.1 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float FadeFromBlackDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScreenExposureAreaScale: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float ScreenExposureAreaScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnActivateEventType: 'ZoomLevelActivateEventType' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: 0 in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ZoomLevelActivateEventType OnActivateEventType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractYawStrength: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AttractYawStrength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttractPitchStrength: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AttractPitchStrength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowFieldOfViewScaling: 'Boolean' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool AllowFieldOfViewScaling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeToBlackInZoomTransition: 'Boolean' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool FadeToBlackInZoomTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseFovSpecialisation: 'Boolean' in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseFovSpecialisation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseWeaponMeshZoom1p: 'Boolean' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool UseWeaponMeshZoom1p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressedSwayMinFactor: 'Float32' in Contact, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.5 in Contact, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float SuppressedSwayMinFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraSway: 'SwayData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PitchTimeOffset: 0.0, PitchMagnitude: 0.0, YawTimeOffset: 0.0, TimeYawMultiplier: 0.03, SuppressedYawMagnitude: 0.0, YawMagnitude: 0.0, SupportedPitchMagnitude: 0.0, SuppressedFrequencyMultiplierWhenSupported: 1.0, SuppressedFrequencyMultiplier: 1.0, SuppressedPitchMagnitude: 0.0, TimePitchMultiplier: 0.1, SupportedYawMagnitude: 0.0, SuppressedMinMagnitude: 0.5 } in Glacier.<br/>
		/// </remarks>
		ISwayData CameraSway
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponSway: 'SwayData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PitchTimeOffset: 0.0, PitchMagnitude: 0.0, YawTimeOffset: 0.0, TimeYawMultiplier: 0.03, SuppressedYawMagnitude: 0.0, YawMagnitude: 0.0, SupportedPitchMagnitude: 0.0, SuppressedFrequencyMultiplierWhenSupported: 1.0, SuppressedFrequencyMultiplier: 1.0, SuppressedPitchMagnitude: 0.0, TimePitchMultiplier: 0.1, SupportedYawMagnitude: 0.0, SuppressedMinMagnitude: 0.5 } in Glacier.<br/>
		/// </remarks>
		ISwayData WeaponSway
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldOfViewFactor: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float FieldOfViewFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PipFactor: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float PipFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwayPauseWindDownTime: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float SwayPauseWindDownTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwayPauseOnFire: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float SwayPauseOnFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceFovScaling: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool ForceFovScaling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveSpeedMultiplierMP: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: -1.0 in Havana.<br/>
		/// </remarks>
		float MoveSpeedMultiplierMP
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldOfViewTransitionCurve: 'FloatCurve' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IFloatCurve? FieldOfViewTransitionCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwayPitchMultiplier: 'Float32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 0.0 in NFS12, Venice.<br/>
		/// </remarks>
		float SwayPitchMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwayYawMultiplier: 'Float32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 0.0 in NFS12, Venice.<br/>
		/// </remarks>
		float SwayYawMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportedSwayPitchMultiplier: 'Float32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 0.0 in NFS12, Venice.<br/>
		/// </remarks>
		float SupportedSwayPitchMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportedSwayYawMultiplier: 'Float32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 0.0 in NFS12, Venice.<br/>
		/// </remarks>
		float SupportedSwayYawMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// dofMaxBlurDelta: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float dofMaxBlurDelta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// dofFarStartDelta: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float dofFarStartDelta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdjustCameraOrbitCenter: 'Vec3' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in PVZGW3.<br/>
		/// </remarks>
		IVec3 AdjustCameraOrbitCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdjustCameraOrbitRadius: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		float AdjustCameraOrbitRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseScopedSensitivity: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool UseScopedSensitivity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
