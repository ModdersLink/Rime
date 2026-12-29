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
	/// WeaponPartAmmoRechargeableStatEntityData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IWeaponPartAmmoRechargeableStatEntityData :
		IWeaponPartAmmoBaseEntityData
	{
		/// <summary>
		/// The type of WeaponPartAmmoRechargeableStatEntityData.AmmoData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAmmoData_Rechargeable?: 'AmmoData_Rechargeable' from Beyond.<br/>
		/// IDylanAmmoData_Rechargeable?: 'DylanAmmoData_Rechargeable' from Morrison.<br/>
		/// </remarks>
		public union AmmoDataUnion(IAmmoData_Rechargeable?, IDylanAmmoData_Rechargeable?);

		/// <remarks>
		/// AmmoData: 'AmmoData_Rechargeable' in Beyond, 'DylanAmmoData_Rechargeable' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		AmmoDataUnion AmmoData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
