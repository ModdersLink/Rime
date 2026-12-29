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
	/// UIHudScreenData, declared in Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUIHudScreenData :
		IBFUICppScreenData
	{
		/// <remarks>
		/// HudCameraShakeParams: 'HudCameraShakeParams' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { WeaponDispersionMin: 0.2, WeaponDispersionMax: 1.0, WeaponDispersionScale: -200.0, WeaponDispersionFilterSize: 3, JumpEffectDurationMin: 0.05, JumpEffectDurationMax: 0.2, JumpEffectMin: 0.0, JumpEffectMax: -2.0, LandEffectDurationMin: 0.05, LandEffectDurationMax: 0.2, LandEffectMin: 1.0, LandEffectMax: 3.0, JumpAndLandEffectFilterSize: 20, CameraShakeMinAngle: 1.2, CameraShakeMaxAngle: 6.0, CameraShakeXScale: 15.0, CameraShakeYScale: 10.0, CameraShakeFilterSize: 10, WeaponLagXScale: 20.0, WeaponLagYScale: 20.0, LagFilterSize: 10, DisplacementPivotZ: 1000.0, MaxDisplacementAngle: 20.0, MaxDisplacementZ: 1000.0 } in Havana, PVZGW1, Warsaw, { WeaponDispersionMin: 0.2, WeaponDispersionMax: 1.0, WeaponDispersionScale: -200.0, WeaponDispersionFilterSize: 3, JumpEffectDurationMin: 0.05, JumpEffectDurationMax: 0.2, JumpEffectMin: 0.0, JumpEffectMax: -2.0, LandEffectDurationMin: 0.05, LandEffectDurationMax: 0.2, LandEffectMin: 1.0, LandEffectMax: 3.0, JumpAndLandEffectFilterSize: 20, CameraShakeMinAngle: 1.2, CameraShakeMaxAngle: 6.0, CameraShakeXScale: 15.0, CameraShakeYScale: 10.0, CameraShakeFilterSize: 10, DisplacementPivotZ: 1000.0, MaxDisplacementAngle: 20.0, MaxDisplacementZ: 1000.0 } in Tunguska.<br/>
		/// </remarks>
		IHudCameraShakeParams HudCameraShakeParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
