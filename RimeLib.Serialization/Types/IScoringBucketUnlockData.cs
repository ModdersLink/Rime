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
	/// ScoringBucketUnlockData, declared in DAI, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IScoringBucketUnlockData
	{
		/// <remarks>
		/// PointsNeeded: 'UInt32' in DAI, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0 in DAI, Havana, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		uint PointsNeeded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockInfo: 'BasicUnlockInfo' in DAI, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in DAI, Havana, MOHW, NFS12, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: { UnlockGuid: "00000000-0000-0000-0000-000000000000", Identifier: 0, UnlockScore: 0, Licenses: null, AdditionalLicenses: null, StringId: "" } in DAI, Venice, { UnlockGuid: "00000000-0000-0000-0000-000000000000", Identifier: 0, SubCategoryIdentifier: 0, UnlockScore: 0, Licenses: null, AdditionalLicenses: null, PurchasePrice: 0, PurchaseGates: null, SPBattlepackCalendarLicense: "", StringId: "" } in Havana, { UnlockGuid: "00000000-0000-0000-0000-000000000000", UnlockName: "", NameSid: "", CategorySid: "", DescriptionSid: "", UnlockScore: 0 } in NFS12, { UnlockGuid: "00000000-0000-0000-0000-000000000000", Identifier: 0, UnlockScore: 0, Licenses: null, AdditionalLicenses: null, AwardedLicenses: null, StringId: "" } in PVZGW1, { UnlockGuid: "00000000-0000-0000-0000-000000000000", Identifier: 0, UnlockScore: 0, RequiredKitRank: 0, KitRankAwardCode: "", Licenses: null, PurchasePrice: 0, AdditionalLicenses: null, StringId: "", IgnoreAllUnlocked: false } in Tunguska, { UnlockGuid: "00000000-0000-0000-0000-000000000000", Identifier: 0, UnlockScore: 0, Licenses: null, AdditionalLicenses: null, PersistentStorageCode: "", StringId: "", IgnoreAllUnlocked: false, BypassLicenseCheckAllUnlocked: false } in Warsaw.<br/>
		/// </remarks>
		IBasicUnlockInfo UnlockInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
