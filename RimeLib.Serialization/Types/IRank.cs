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
	/// Rank, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IRank
	{
		/// <remarks>
		/// Id: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Currency: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string Currency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RankType: 'RankDataRankType' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		RankDataRankType RankType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategorizationIndex: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		int CategorizationIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XpSources: '_type_0x7629a209' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { multiplied: { FromPremiumModifiers: -1, Total: -1, FromEventModifiers: -1, FromPlatoonModifiers: -1, FromPartyPlatformModifiers: -1, FromSeasonalModifiers: -1, FromBoosterModifiers: -1, FromPartyPlayerCountModifiers: -1 }, Raw: { Total: -1, FromOtherQuests: -1, FromAccoladeQuests: -1, FromDailyQuests: -1, FromMatchBonus: -1, FromVictoryBonus: -1 }, Total: -1 } in Glacier.<br/>
		/// </remarks>
		I_type_0x7629a209 XpSources
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
