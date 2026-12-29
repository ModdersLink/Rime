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
	/// _type_0x6ee665dc, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface I_type_0x6ee665dc :
		IBoolProvider
	{
		/// <remarks>
		/// WeaponAbility: 'AIFindAbilityData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Categories: null, AbilityEffectiveness: null, AbilityType: null, _field_0x0236f40d: true, _field_0x579d85ad: true } in Glacier.<br/>
		/// </remarks>
		IAIFindAbilityData WeaponAbility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleAbility: 'AIFindVehicleAbilityData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AbilityType: null, _field_0x0236f40d: true } in Glacier.<br/>
		/// </remarks>
		IAIFindVehicleAbilityData VehicleAbility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Who: 'EntityProvider' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IEntityProvider? Who
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityState: 'PlayerAbilityState' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		PlayerAbilityState AbilityState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityType: 'AIFindAbilityType' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		AIFindAbilityType AbilityType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
