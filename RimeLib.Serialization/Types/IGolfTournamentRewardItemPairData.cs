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
	/// GolfTournamentRewardItemPairData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfTournamentRewardItemPairData :
		IUIButtonData
	{
		/// <remarks>
		/// TournamentPayout: 'GolfTournamentsPayoutData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfTournamentsPayoutData? TournamentPayout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RewardItem: 'GolfMarketplaceItemData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfMarketplaceItemData? RewardItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
