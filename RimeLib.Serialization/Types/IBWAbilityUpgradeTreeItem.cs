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
	/// BWAbilityUpgradeTreeItem, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWAbilityUpgradeTreeItem :
		IBWAbilityTreeItemBase
	{
		/// <remarks>
		/// Ability: 'BWAbilityUpgrade' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWAbilityUpgrade? Ability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpgradePosition: 'AbilityUpgradePosition' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		AbilityUpgradePosition UpgradePosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisibilityCondition: 'BoolProvider' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBoolProvider? VisibilityCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Alternates: 'BWAbilityUpgradeTreeItemAlternate[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IBWAbilityUpgradeTreeItemAlternate> Alternates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseAbility: 'BWAbility' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWAbility? BaseAbility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
