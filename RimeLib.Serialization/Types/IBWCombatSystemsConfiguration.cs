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
	/// BWCombatSystemsConfiguration, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWCombatSystemsConfiguration :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// DefaultCriticalActivationScript: 'Delegate_bool' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { TargetScript: null, arguments: null, DefaultValue: false } in DAI.<br/>
		/// </remarks>
		IDelegate_bool DefaultCriticalActivationScript
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThreatMultiplierProperty: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int ThreatMultiplierProperty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatTimeoutTime: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 2.0 in DAI.<br/>
		/// </remarks>
		float CombatTimeoutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultDamageCalculationScript: 'Delegate_float' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { TargetScript: null, arguments: null, DefaultValue: 0.0 } in DAI.<br/>
		/// </remarks>
		IDelegate_float DefaultDamageCalculationScript
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThreatStat: 'BWStat' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWStat? ThreatStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHealthStat: 'BWStat' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWStat? MaxHealthStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
