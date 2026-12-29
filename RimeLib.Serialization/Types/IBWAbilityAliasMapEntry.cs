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
	/// BWAbilityAliasMapEntry, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI.<br/>
	/// </remarks>
	public interface IBWAbilityAliasMapEntry
	{
		/// <remarks>
		/// Identifier: 'BWAbilityAlias' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Identifier: -1 } in DAI.<br/>
		/// </remarks>
		IBWAbilityAlias Identifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ability: 'BWAbility' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWAbility? Ability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerMappable: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool PlayerMappable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
