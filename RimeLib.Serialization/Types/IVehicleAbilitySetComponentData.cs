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
	/// VehicleAbilitySetComponentData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IVehicleAbilitySetComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// AbilitySetData: 'AbilitySetDynamicModifierData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { ProjectileSpeedMutators: null, InfiniteMagsMutators: null, RechargeModifiers: null, _field_0xee03b7fc: null } in Glacier.<br/>
		/// </remarks>
		IAbilitySetDynamicModifierData AbilitySetData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// switching: 'VehicleAbilitySwitchingAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IVehicleAbilitySwitchingAsset? switching
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultAbilities: 'DefaultPlayerAbilityCollection' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDefaultPlayerAbilityCollection? DefaultAbilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Modifiers: 'PlayerAbilitySetCategoryModifier[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IPlayerAbilitySetCategoryModifier> Modifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowAbilitiesSupportedOnAnyEntry: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool AllowAbilitiesSupportedOnAnyEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8ae1b22a: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0x8ae1b22a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetachPlayerOnDeath: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool DetachPlayerOnDeath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
