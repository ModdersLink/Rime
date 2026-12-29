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
	/// HealthRegenModifierBuffEffectData, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface IHealthRegenModifierBuffEffectData :
		IBuffEffectData
	{
		/// <remarks>
		/// RegenDelayMultiplier: 'BuffPowerRangeData' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { MinPowerMultiplier: 1.0, MaxPowerMultiplier: 1.0, MinPowerThreshold: 0.0, MaxPowerThreshold: 1.0 } in PVZGW3.<br/>
		/// </remarks>
		IBuffPowerRangeData RegenDelayMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegenRateMultiplier: 'BuffPowerRangeData' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { MinPowerMultiplier: 1.0, MaxPowerMultiplier: 1.0, MinPowerThreshold: 0.0, MaxPowerThreshold: 1.0 } in PVZGW3.<br/>
		/// </remarks>
		IBuffPowerRangeData RegenRateMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverHealthDecayRateMultiplier: 'BuffPowerRangeData' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { MinPowerMultiplier: 1.0, MaxPowerMultiplier: 1.0, MinPowerThreshold: 0.0, MaxPowerThreshold: 1.0 } in PVZGW3.<br/>
		/// </remarks>
		IBuffPowerRangeData OverHealthDecayRateMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverHealthDecayDelayMultiplier: 'BuffPowerRangeData' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { MinPowerMultiplier: 1.0, MaxPowerMultiplier: 1.0, MinPowerThreshold: 0.0, MaxPowerThreshold: 1.0 } in PVZGW3.<br/>
		/// </remarks>
		IBuffPowerRangeData OverHealthDecayDelayMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegenDelayPause: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool RegenDelayPause
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseOverHealthModifier: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool UseOverHealthModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
