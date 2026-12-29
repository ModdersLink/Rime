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
	/// WeaponZoomLevelData, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWeaponZoomLevelData :
		IDataContainer
	{
		/// <remarks>
		/// RenderFov: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 55.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float RenderFov
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderFovTransition: 'FOVTransitionData' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IFOVTransitionData? RenderFovTransition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomInOutMeshTransitionFactors: 'Float32[]' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<float> ZoomInOutMeshTransitionFactors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomDisabledTransitionTimer: 'Float32' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float ZoomDisabledTransitionTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SightType: 'SightType' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		SightType SightType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationSettings: 'WeaponAnimationSettingsData' in Casablanca, Contact, Glacier, Havana, Incom, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, PVZGW3, Walrus, Blittable in Contact, Glacier, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { KickbackFactor: 1.0, PushbackFactor: 1.0, WeaponOffsetX: 0.0, WeaponOffsetY: 0.0, WeaponOffsetZ: 0.0, WeaponLagPivotOffsetX: 0.0, WeaponLagPivotOffsetY: 0.0, WeaponLagPivotOffsetZ: 0.0, WeaponYaw: 0.0, WeaponPitch: 0.0, ZoomOutSpeed: 1.0, ZoomInSpeed: 1.0, ShakeAmount: 1.0, CenterofShaking: 1.0, ZoomGunswayPositionX: 0.0, ZoomGunswayPositionY: 0.0, SupportedHipPosition: 0.5, SupportedZoomPosition: 0.5 } in Casablanca, { KickbackFactor: 1.0, KickbackSpeedFactor: 1.0, WeaponOffsetX: 0.0, WeaponOffsetY: 0.0, WeaponOffsetZ: 0.0, ZoomOutSpeed: 1.0, ZoomInSpeed: 1.0 } in Contact, Havana, Incom, PVZGW1, PVZGW2, Walrus, Warsaw, Whiteshark, { ProcRecoilSettleFrequency: { X: 0.0, Y: 0.0, Z: 0.0 }, DynamicPivotRotationWeight: { X: 0.2, Y: 0.2, Z: 0.2 }, ProcRecoilSettleAmplitude: { X: 0.0, Y: 0.0, Z: 0.0 }, _field_0x0f11e241: { X: 0.001, Y: 0.001, Z: 0.001 }, YawRollPitchRotationInfluence: { X: 1.0, Y: 1.0, Z: 1.0 }, _field_0xa7afee83: { X: 0.0, Y: 0.0, Z: 0.0 }, DynamicPivotTranslationWeight: { X: 0.5, Y: 0.5, Z: 0.5 }, ProcRecoilSettleDamping: { X: 0.01, Y: 0.01, Z: 0.01 }, ProcRecoilSettlePivotOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, _field_0x436165e1: { X: 1.0, Y: 1.0, Z: 1.0 }, _field_0xf00a5d84: { X: 0.0, Y: 0.0, Z: 0.0 }, _field_0xe785b372: { X: 0.5, Y: 0.5, Z: 0.5 }, RecoilDirectionAmount: { X: 0.0, Y: 0.0, Z: 0.0 }, DynamicPivotOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, RecoilDirectionInfluence: { X: 1.0, Y: 1.0, Z: 1.0 }, RecoilDirectionYawRollSmoothingInfluence: 10.0, WeaponOffsetY: 0.0, ProcFiringPushbackAmount: 0.0, ProcFiringRollAmplitude: 0.0, ProcFiringKickbackAmount: 0.0, ProcFiringPushbackReturnExponent: 1.0, _field_0x98405f44: 0.2, ProcFiringPushbackExponent: 1.0, ProcFiringYawFrequency: 0.0, ProcRecoilPivotOffsetZ: 0.0, KickbackInfluence: 1.0, ProcFiringKickbackSettleCycles: 0.0, ProcAnglingPitchAmount: 0.0, WeaponOffsetX: 0.0, RecoilDirectionPitchSmoothingInfluence: 20.0, ProcZoomInSettleDuration: 0.1, ProcAnglingYawAmount: 0.0, ProcAnglingInitialImpulse: 0.0, ProcAnglingSettleStiffness: 0.0, ProcZoomInSettleOffsetZ: 0.05, ProcFiringPushbackTime: 0.01, ProcFiringPitchKickAmount: 0.0, ProcFiringPitchKickExponent: 1.0, _field_0x1ffc99e6: 0.01, ProcFiringRollFrequency: 0.0, RecoilDirectionYawRollSmoothing: 10.0, ProcFiringKickbackTime: 0.01, RecoilDirectionPitchSmoothing: 20.0, ProcFiringKickbackExponent: 1.0, ProcZoomInPresetIndex: 0, WeaponOffsetZ: 0.0, ProcFiringPushbackReturnDelay: -1.0, ProcFiringPushbackReturnTime: 0.01, ProcAnglingSettleDampening: 0.0, AnglingInfluence: 1.0, ProcFiringYawAmplitude: 0.0, ProcAnglingRandomizer: 0.0, PushbackInfluence: 1.0, _field_0xdc7538cf: 0.1, ProcFiringPitchKickTime: 0.01, ProcHorizontalRecoilKick: 1.0, ProcAnglingRollAmount: 0.0, ProcWeaponLagAmount: 1.0, GripPoseEnable: false } in Glacier, { KickbackSpeedFactor: 1.0, KickbackFactor: 1.0, WeaponOffsetX: 0.0, WeaponOffsetZ: 0.0, WeaponOffsetY: 0.0, ZoomOutSpeed: 1.0, ZoomInSpeed: 1.0 } in PVZGW3, { KickbackFactor: 1.0, KickbackSpeedFactor: 1.0, WeaponOffsetX: 0.0, WeaponOffsetY: 0.0, WeaponOffsetZ: 0.0, WeaponYaw: 0.0, WeaponPitch: 0.0, ZoomOutSpeed: 1.0, ZoomInSpeed: 1.0, ShakeAmount: 1.0, CenterofShaking: 1.0, ZoomGunswayPositionX: 0.0, ZoomGunswayPositionY: 0.0 } in Tunguska.<br/>
		/// </remarks>
		IWeaponAnimationSettingsData AnimationSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomLevelVisualEnvironment: 'VisualEnvironmentBlueprint' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		IVisualEnvironmentBlueprint? ZoomLevelVisualEnvironment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportedOnly: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool SupportedOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceDisableZoomMeshesFor1p: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool ForceDisableZoomMeshesFor1p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderFovTransitionCurve: 'FloatCurve' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IFloatCurve? RenderFovTransitionCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderFovScale: 'WeaponRenderFovScaleData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IWeaponRenderFovScaleData? RenderFovScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwayPauseOnFire: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Kingston.<br/>
		/// </remarks>
		float SwayPauseOnFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwayPauseWindDownTime: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Kingston.<br/>
		/// </remarks>
		float SwayPauseWindDownTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
