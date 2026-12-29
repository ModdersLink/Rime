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
	/// GolfSequenceRewardItemPairData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfSequenceRewardItemPairData :
		IUIButtonData
	{
		/// <remarks>
		/// SequenceReward: 'GolfSequenceRewardData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { RewardId: "", StarNumber: 0 } in Talladega.<br/>
		/// </remarks>
		IGolfSequenceRewardData SequenceReward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Item: 'GolfMarketplaceItemData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfMarketplaceItemData? Item
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
