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
	/// WeaponPartHolsterStandardStatEntityData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IWeaponPartHolsterStandardStatEntityData :
		IWeaponPartHolsterBaseEntityData
	{
		/// <summary>
		/// The type of WeaponPartHolsterStandardStatEntityData.HolsterData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IHolsterData_Standard?: 'HolsterData_Standard' from Beyond.<br/>
		/// IDylanHolsterData_Standard?: 'DylanHolsterData_Standard' from Morrison.<br/>
		/// </remarks>
		public union HolsterDataUnion(IHolsterData_Standard?, IDylanHolsterData_Standard?);

		/// <remarks>
		/// HolsterData: 'HolsterData_Standard' in Beyond, 'DylanHolsterData_Standard' in Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		HolsterDataUnion HolsterData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
