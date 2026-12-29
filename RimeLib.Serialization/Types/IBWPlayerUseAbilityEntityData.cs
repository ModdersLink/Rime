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
	/// BWPlayerUseAbilityEntityData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWPlayerUseAbilityEntityData :
		IEntityData
	{
		/// <remarks>
		/// Ability: 'BWActivatedAbility' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWActivatedAbility? Ability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityTag: 'BWAbilityTagRef' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { TagHash: 0 } in DAI.<br/>
		/// </remarks>
		IBWAbilityTagRef AbilityTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
		/// ActivationMode: 'BWAbilityActivationMode' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1 in DAI.<br/>
		/// </remarks>
		BWAbilityActivationMode ActivationMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
