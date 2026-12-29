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
	/// CrashingRuleData, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Excalibur, ValueType in Genesis, Jupiter, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface ICrashingRuleData
	{
		/// <summary>
		/// The type of CrashingRuleData.DamageOverride, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICrashingDamageOverride: 'CrashingDamageOverride' from Excalibur, Roboto.<br/>
		/// IList&lt;ICrashingDamageOverride&gt;: 'CrashingDamageOverride[]' from Genesis, Jupiter.<br/>
		/// </remarks>
		public union DamageOverrideUnion(ICrashingDamageOverride, IList<ICrashingDamageOverride>);

		/// <remarks>
		/// DamageOverride: 'CrashingDamageOverride' in Excalibur, Roboto, 'CrashingDamageOverride[]' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Excalibur, none in Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { DamageOverride: 0.0, InstantWreck: false } in Excalibur, { DamageOverride: 0.0, DamageOverrideIsPreStrength: false, InstantWreck: false } in Roboto.<br/>
		/// </remarks>
		DamageOverrideUnion DamageOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClosingVelocityThreshold: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float ClosingVelocityThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageThreshold: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float DamageThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VulnerabilityThreshold: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 15.0 in Excalibur.<br/>
		/// </remarks>
		float VulnerabilityThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Disabled: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: false in Excalibur, Roboto.<br/>
		/// </remarks>
		bool Disabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreStrengthDamageThreshold: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float PreStrengthDamageThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
