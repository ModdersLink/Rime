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
	/// IncomPlayerProfileDataEntityData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IIncomPlayerProfileDataEntityData :
		IEntityData
	{
		/// <remarks>
		/// DefaultCategory: 'PlayerStatsCategory' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		PlayerStatsCategory DefaultCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerId: 'WSPlayerIdData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IWSPlayerIdData? PlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresetUnlockLevelRewardStringId: 'LocalizedStringId' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ILocalizedStringId? PresetUnlockLevelRewardStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShipPlayTimeList: 'ShipPlayedStatDataCategory[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IShipPlayedStatDataCategory> ShipPlayTimeList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoriesToRequest: 'PlayerStatsCategory[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<PlayerStatsCategory> CategoriesToRequest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatCategories: 'StatDisplayCategory[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IStatDisplayCategory> StatCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MainPageStatsWithCategories: 'StatDisplayData[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IStatDisplayData> MainPageStatsWithCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerXPStatName: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "experience" in Incom.<br/>
		/// </remarks>
		string PlayerXPStatName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerXPStatNameHash: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		uint PlayerXPStatNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerLevelStatName: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "rank" in Incom.<br/>
		/// </remarks>
		string PlayerLevelStatName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerLevelStatNameHash: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		uint PlayerLevelStatNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerRankStatName: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "skillRating" in Incom.<br/>
		/// </remarks>
		string PlayerRankStatName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerRankStatNameHash: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		uint PlayerRankStatNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerIsCalibratedStatName: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "isCalibrated" in Incom.<br/>
		/// </remarks>
		string PlayerIsCalibratedStatName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerIsCalibratedStatNameHash: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		uint PlayerIsCalibratedStatNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
