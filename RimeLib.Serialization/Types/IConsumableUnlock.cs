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
	/// ConsumableUnlock, declared in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IConsumableUnlock :
		IDataContainer
	{
		/// <remarks>
		/// Code: 'CString' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: "" in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string Code
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsumableUnlockInfo: 'BasicUnlockInfo' in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { UnlockGuid: "00000000-0000-0000-0000-000000000000", Identifier: 0, UnlockScore: 0, Licenses: null, PurchasePrice: 0, AdditionalLicenses: null, StringId: "", IgnoreAllUnlocked: false, DefaultUnlocked: false } in Casablanca, { UnlockGuid: "00000000-0000-0000-0000-000000000000", Identifier: 0, SubCategoryIdentifier: 0, UnlockScore: 0, Licenses: null, AdditionalLicenses: null, PurchasePrice: 0, PurchaseGates: null, SPBattlepackCalendarLicense: "", StringId: "" } in Havana, { UnlockGuid: "00000000-0000-0000-0000-000000000000", Identifier: 0, UnlockScore: 0, Licenses: null, AdditionalLicenses: null, AwardedLicenses: null, StringId: "" } in PVZGW1, { UnlockGuid: "00000000-0000-0000-0000-000000000000", Identifier: 0, UnlockScore: 0, RequiredKitRank: 0, KitRankAwardCode: "", Licenses: null, PurchasePrice: 0, AdditionalLicenses: null, StringId: "", IgnoreAllUnlocked: false } in Tunguska, { UnlockGuid: "00000000-0000-0000-0000-000000000000", Identifier: 0, UnlockScore: 0, Licenses: null, AdditionalLicenses: null, PersistentStorageCode: "", StringId: "", IgnoreAllUnlocked: false, BypassLicenseCheckAllUnlocked: false } in Warsaw.<br/>
		/// </remarks>
		IBasicUnlockInfo ConsumableUnlockInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
