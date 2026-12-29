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
	/// BWCSMAction_MapAbility, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWCSMAction_MapAbility :
		IBWCSMAction
	{
		/// <remarks>
		/// AbilityAlias: 'BWAbilityAlias' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Identifier: -1 } in DAI.<br/>
		/// </remarks>
		IBWAbilityAlias AbilityAlias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ability: 'BWActivatedAbility' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWActivatedAbility? Ability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
