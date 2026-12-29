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
	/// FPSCameraData, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// Default of CameraData.CameraShakeLimits: { x: 0.523599, y: 0.523599, z: 0.523599 } in Madden26.<br/>
	/// Default of CameraData.NearPlane: -1.0 in Madden26.<br/>
	/// Default of CameraData.ShadowViewDistanceScale: 1.0 in Madden26.<br/>
	/// Default of CameraData.ShakeFactor: 1.0 in Madden26.<br/>
	/// Default of CameraData.SoundListenerFov: 55.0 in Madden26.<br/>
	/// Default of CameraData.SoundListenerRadius: 0.5 in Madden26.<br/>
	/// </remarks>
	public interface IFPSCameraData :
		ITargetCameraData
	{
		/// <remarks>
		/// TurnEffectSettings: 'TurnEffectData' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { HoldTime: 0.2, MaxRollAngle: 0.0, BeginTime: 0.2, VelocityThreshhold: 10.0, EndTime: 0.2, MaxPitchAngle: 0.0, YawVelocityThreshhold: 10.0, SafeTime: 0.1 } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Talladega, { MaxRollAngle: 0.0, MaxPitchAngle: 0.0, YawVelocityThreshhold: 10.0, VelocityThreshhold: 10.0, SafeTime: 0.1, BeginTime: 0.2, HoldTime: 0.2, EndTime: 0.2 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { HoldTime: 0.2, _field_0xa761833e: 10.0, SafeTime: 0.1, _field_0xb1720889: 10.0, _field_0xed788720: 0.0, _field_0x9d62053b: 0.0, _field_0xbfeba626: 0.2, EndTime: 0.2 } in Dingo, { BeginTime: 0.2, VelocityThreshhold: 10.0, SafeTime: 0.1, YawVelocityThreshhold: 10.0, MaxRollAngle: 0.0, EndTime: 0.2, MaxPitchAngle: 0.0, HoldTime: 0.2 } in Dingo_1.0.32.5, { HoldTime: 0.2, YawVelocityThreshhold: 10.0, BeginTime: 0.2, EndTime: 0.2, VelocityThreshhold: 10.0, MaxPitchAngle: 0.0, SafeTime: 0.1, MaxRollAngle: 0.0 } in Morrison, { MaxPitchAngle: 0.0, VelocityThreshhold: 10.0, MaxRollAngle: 0.0, YawVelocityThreshhold: 10.0, BeginTime: 0.2, SafeTime: 0.1, HoldTime: 0.2, EndTime: 0.2 } in PVZGW3, { YawVelocityThreshhold: 10.0, MaxPitchAngle: 0.0, SafeTime: 0.1, BeginTime: 0.2, EndTime: 0.2, VelocityThreshhold: 10.0, HoldTime: 0.2, MaxRollAngle: 0.0 } in Roboto.<br/>
		/// </remarks>
		ITurnEffectData TurnEffectSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlurEffectSettings: 'BlurEffectData' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Beyond, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Jupiter, Kingston, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, Pamplona, Talladega, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Roboto, Walrus, none in MOHW, NFS12, Venice.<br/>
		/// Default: { BulletFalloffSpeed: 0.5, ExplosionFalloffSpeed: 0.5, ExplosionStrength: 0.5, DispersionStrength: 0.5, DispersionThreshhold: 0.1, BulletStrength: 0.5 } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, Talladega, { DispersionStrength: 0.5, DispersionThreshhold: 0.1, ExplosionStrength: 0.5, BulletStrength: 0.5, ExplosionFalloffSpeed: 0.5, BulletFalloffSpeed: 0.5 } in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, { _field_0xc44081f1: 0.5, DispersionThreshhold: 0.1, _field_0xe0022e5f: 0.5, _field_0x03e6f14b: 0.5, _field_0x687c3495: 0.5, _field_0x86e3e074: 0.5 } in Dingo, { ExplosionStrength: 0.5, BulletStrength: 0.5, DispersionStrength: 0.5, ExplosionFalloffSpeed: 0.5, DispersionThreshhold: 0.1, BulletFalloffSpeed: 0.5 } in Dingo_1.0.32.5, { ExplosionStrength: 0.5, BulletFalloffSpeed: 0.5, ExplosionFalloffSpeed: 0.5, DispersionThreshhold: 0.1, BulletStrength: 0.5, DispersionStrength: 0.5 } in Morrison, { DispersionStrength: 0.5, DispersionThreshhold: 0.1, BulletStrength: 0.5, ExplosionStrength: 0.5, ExplosionFalloffSpeed: 0.5, BulletFalloffSpeed: 0.5 } in PVZGW3, { BulletStrength: 0.5, DispersionThreshhold: 0.1, BulletFalloffSpeed: 0.5, ExplosionStrength: 0.5, ExplosionFalloffSpeed: 0.5, DispersionStrength: 0.5 } in Roboto.<br/>
		/// </remarks>
		IBlurEffectData BlurEffectSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FOV: 'Float32' in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26.<br/>
		/// Default: 0.0 in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float FOV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalFovAsymmetry: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.5 in Kingston.<br/>
		/// </remarks>
		float VerticalFovAsymmetry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalFovAsymmetry: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.5 in Kingston.<br/>
		/// </remarks>
		float HorizontalFovAsymmetry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
