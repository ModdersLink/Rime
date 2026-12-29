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
	/// QuestLootRewardsAsset, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IQuestLootRewardsAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// QuestLootRewards: 'QuestLootRewardData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IQuestLootRewardData> QuestLootRewards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
