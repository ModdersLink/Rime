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
	/// AbilityBlockingChannelOrRule, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAbilityBlockingChannelOrRule :
		IAbilityBlockingChannelRuleBase
	{
		/// <remarks>
		/// orRules: 'AbilityBlockingChannelRuleBase[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IAbilityBlockingChannelRuleBase?> orRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
