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
	/// PlayerAbilityCustomizeBlockingRuleGroup, declared in Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston, Walrus.<br/>
	/// </remarks>
	public interface IPlayerAbilityCustomizeBlockingRuleGroup :
		IPlayerAbilityCustomizeBlockingRuleBase
	{
		/// <remarks>
		/// Rules: 'PlayerAbilityCustomizeBlockingRuleBase[]' in Kingston, Walrus.<br/>
		/// Flags: none in Kingston, Walrus.<br/>
		/// </remarks>
		IList<IPlayerAbilityCustomizeBlockingRuleBase?> Rules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxOffenders: 'UInt32' in Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston, Walrus.<br/>
		/// Default: 0 in Kingston, Walrus.<br/>
		/// </remarks>
		uint MaxOffenders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
