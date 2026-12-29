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
	/// WeaponAimAssistModifier, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IWeaponAimAssistModifier :
		IWeaponModifierBase,
		IWeaponModifierDynamicBase
	{
		/// <summary>
		/// The type of WeaponAimAssistModifier.AimAssist, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoldierAimAssistData?: 'SoldierAimAssistData' from Casablanca, Kingston.<br/>
		/// ISoldierAimAssistCollectionData?: 'SoldierAimAssistCollectionData' from Glacier.<br/>
		/// </remarks>
		public union AimAssistUnion(ISoldierAimAssistData?, ISoldierAimAssistCollectionData?);

		/// <remarks>
		/// AimAssist: 'SoldierAimAssistData' in Casablanca, Kingston, 'SoldierAimAssistCollectionData' in Glacier.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		AimAssistUnion AimAssist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponAimAssistModifierAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt WeaponAimAssistModifierAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
