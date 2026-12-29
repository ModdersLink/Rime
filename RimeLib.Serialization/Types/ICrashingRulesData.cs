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
	/// CrashingRulesData, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface ICrashingRulesData :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of CrashingRulesData.TrafficDamage, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICrashingRuleData: 'CrashingRuleData' from Excalibur.<br/>
		/// IList&lt;ICrashingRuleData&gt;: 'CrashingRuleData[]' from Genesis, Jupiter.<br/>
		/// </remarks>
		public union TrafficDamageUnion(ICrashingRuleData, IList<ICrashingRuleData>);

		/// <summary>
		/// The type of CrashingRulesData.WorldDamage, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICrashingRuleData: 'CrashingRuleData' from Excalibur, Roboto.<br/>
		/// IList&lt;ICrashingRuleData&gt;: 'CrashingRuleData[]' from Genesis, Jupiter.<br/>
		/// </remarks>
		public union WorldDamageUnion(ICrashingRuleData, IList<ICrashingRuleData>);

		/// <remarks>
		/// VehicleDamageRules: 'VehicleTagsForCrashingRuleData[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IVehicleTagsForCrashingRuleData> VehicleDamageRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrafficDamage: 'CrashingRuleData' in Excalibur, 'CrashingRuleData[]' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Excalibur, none in Genesis, Jupiter.<br/>
		/// Default: { DamageOverride: { DamageOverride: 0.0, InstantWreck: false }, ClosingVelocityThreshold: 0.0, DamageThreshold: 0.0, VulnerabilityThreshold: 15.0, Disabled: false } in Excalibur.<br/>
		/// </remarks>
		TrafficDamageUnion TrafficDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldDamage: 'CrashingRuleData' in Excalibur, Roboto, 'CrashingRuleData[]' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Excalibur, none in Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { DamageOverride: { DamageOverride: 0.0, InstantWreck: false }, ClosingVelocityThreshold: 0.0, DamageThreshold: 0.0, VulnerabilityThreshold: 15.0, Disabled: false } in Excalibur, { DamageOverride: { DamageOverride: 0.0, DamageOverrideIsPreStrength: false, InstantWreck: false }, PreStrengthDamageThreshold: 0.0, ClosingVelocityThreshold: 0.0, DamageThreshold: 0.0, Disabled: false } in Roboto.<br/>
		/// </remarks>
		WorldDamageUnion WorldDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CopDamage: 'CrashingRuleData[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<ICrashingRuleData> CopDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RacerDamage: 'CrashingRuleData[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<ICrashingRuleData> RacerDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageRules: 'VehicleTagsForCrashingRuleData[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IVehicleTagsForCrashingRuleData> DamageRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
