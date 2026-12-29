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
	/// StatsCategoryWeaponData, declared in Havana, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, MOHW, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IStatsCategoryWeaponData :
		IStatsCategoryGuidData
	{
		/// <summary>
		/// The type of StatsCategoryWeaponData.AccessoryUnlockGates, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICriteriaGateList?: 'CriteriaGateList' from Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union AccessoryUnlockGatesUnion(ICriteriaGateList?, IDataContainer?);

		/// <remarks>
		/// SoldierWeaponId: 'UInt32' in Havana, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, MOHW, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0 in Havana, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		uint SoldierWeaponId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccessoryUnlockGates: 'CriteriaGateList' in Havana, PVZGW1, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		AccessoryUnlockGatesUnion AccessoryUnlockGates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlocksInfo: 'BasicUnlockInfo[]' in Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IList<IBasicUnlockInfo> UnlocksInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresetUnlockUsedId: 'UInt32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		uint PresetUnlockUsedId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
