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
	/// ActivationRuleControlFlowData, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// Default of BeatControlFlowData.UpdateInterval: 15.0 in Beyond, Glacier, Morrison.<br/>
	/// Default of BeatControlFlowData.UpdateFrequency: 2 in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IActivationRuleControlFlowData :
		IBeatControlFlowData
	{
		/// <summary>
		/// The type of ActivationRuleControlFlowData.ActivationRule, which differs between games.
		/// </summary>
		/// <remarks>
		/// BeatActivationRuleDelegate: 'BeatActivationRuleDelegate' from Beyond, Morrison.<br/>
		/// _type_0xec473b08: '_type_0xec473b08' from Glacier.<br/>
		/// </remarks>
		public union ActivationRuleUnion(BeatActivationRuleDelegate, _type_0xec473b08);

		/// <summary>
		/// The type of ActivationRuleControlFlowData.PlayerActivationRule, which differs between games.
		/// </summary>
		/// <remarks>
		/// _type_0xf72f3b02: '_type_0xf72f3b02' from Glacier.<br/>
		/// BeatPlayerActivationRuleDelegate: 'BeatPlayerActivationRuleDelegate' from Morrison.<br/>
		/// </remarks>
		public union PlayerActivationRuleUnion(_type_0xf72f3b02, BeatPlayerActivationRuleDelegate);

		/// <remarks>
		/// ActivationRule: 'BeatActivationRuleDelegate' in Beyond, Morrison, '_type_0xec473b08' in Glacier.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		ActivationRuleUnion ActivationRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerActivationRule: '_type_0xf72f3b02' in Glacier, 'BeatPlayerActivationRuleDelegate' in Morrison.<br/>
		/// Flags: none in Glacier, Morrison.<br/>
		/// </remarks>
		PlayerActivationRuleUnion PlayerActivationRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
