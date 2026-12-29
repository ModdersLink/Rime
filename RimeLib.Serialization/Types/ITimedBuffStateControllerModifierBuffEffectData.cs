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
	/// TimedBuffStateControllerModifierBuffEffectData, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface ITimedBuffStateControllerModifierBuffEffectData :
		IBuffEffectData
	{
		/// <remarks>
		/// Buff: 'BuffData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IBuffData? Buff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DurationMultiplier: 'BuffPowerRangeData' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { MinPowerMultiplier: 1.0, MaxPowerMultiplier: 1.0, MinPowerThreshold: 0.0, MaxPowerThreshold: 1.0 } in PVZGW3.<br/>
		/// </remarks>
		IBuffPowerRangeData DurationMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseDecayRateMultiplier: 'BuffPowerRangeData' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { MinPowerMultiplier: 1.0, MaxPowerMultiplier: 1.0, MinPowerThreshold: 0.0, MaxPowerThreshold: 1.0 } in PVZGW3.<br/>
		/// </remarks>
		IBuffPowerRangeData BaseDecayRateMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementDecaySpeedThresholdMultiplier: 'BuffPowerRangeData' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { MinPowerMultiplier: 1.0, MaxPowerMultiplier: 1.0, MinPowerThreshold: 0.0, MaxPowerThreshold: 1.0 } in PVZGW3.<br/>
		/// </remarks>
		IBuffPowerRangeData MovementDecaySpeedThresholdMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementDecayRateMultiplier: 'BuffPowerRangeData' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { MinPowerMultiplier: 1.0, MaxPowerMultiplier: 1.0, MinPowerThreshold: 0.0, MaxPowerThreshold: 1.0 } in PVZGW3.<br/>
		/// </remarks>
		IBuffPowerRangeData MovementDecayRateMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
