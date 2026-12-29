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
	/// VehicleTagsForCrashingRuleData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IVehicleTagsForCrashingRuleData
	{
		/// <remarks>
		/// Tag: 'VehicleTag' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IVehicleTag? Tag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrashingRule: 'CrashingRuleData' in Excalibur, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { DamageOverride: { DamageOverride: 0.0, InstantWreck: false }, ClosingVelocityThreshold: 0.0, DamageThreshold: 0.0, VulnerabilityThreshold: 15.0, Disabled: false } in Excalibur, { DamageOverride: { DamageOverride: 0.0, DamageOverrideIsPreStrength: false, InstantWreck: false }, PreStrengthDamageThreshold: 0.0, ClosingVelocityThreshold: 0.0, DamageThreshold: 0.0, Disabled: false } in Roboto.<br/>
		/// </remarks>
		ICrashingRuleData CrashingRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
