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
	/// BWCSMAction_ApplyDamageCalculationModifier, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWCSMAction_ApplyDamageCalculationModifier :
		IBWCSMAction
	{
		/// <remarks>
		/// Modifier: 'DamageCalculationModifier' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Stat: null, Amount: { TargetScript: null, arguments: null, DefaultValue: 0.0 }, Condition: { TargetScript: null, arguments: null, DefaultValue: false } } in DAI.<br/>
		/// </remarks>
		IDamageCalculationModifier Modifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
