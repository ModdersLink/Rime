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
	/// RankProgressionAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IRankProgressionAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// FixedXpRewards: 'FixedXpRewards' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { MiscAwardLarge: 500, CampaignAwardSmall: 250, MiscAwardMedium: 250, CampaignAwardXL: 1500, MiscAwardXL: 750, CampaignAwardMedium: 500, CampaignAwardLarge: 1000, MiscAwardSmall: 100 } in Excalibur.<br/>
		/// </remarks>
		IFixedXpRewards FixedXpRewards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChaseEscapeXpRewards: 'ChaseEscapeXpRewards' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { XpReward_WantedLevel1: 50, XpReward_WantedLevel2: 100, XpReward_WantedLevel3: 150, XpReward_WantedLevel4: 200, XpReward_WantedLevel5: 250 } in Excalibur.<br/>
		/// </remarks>
		IChaseEscapeXpRewards ChaseEscapeXpRewards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepeatableRank: 'RankDefinition' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { GiftedVehicleList: null, XpForThisRank: 0, Unlocks: null, CashReward: 0 } in Excalibur.<br/>
		/// </remarks>
		IRankDefinition RepeatableRank
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivitiesXpRewards: 'ActivityXpRewards' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { XpReward_Star4: 200, XpReward_Star1: 50, XpReward_Star2: 100, XpReward_Star3: 150 } in Excalibur.<br/>
		/// </remarks>
		IActivityXpRewards ActivitiesXpRewards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RankDefinitions: 'RankDefinition[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IRankDefinition> RankDefinitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollectableXpRewards: 'CollectableXpRewards' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { CollectableXpReward: 100 } in Excalibur.<br/>
		/// </remarks>
		ICollectableXpRewards CollectableXpRewards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SideBetXpValues: 'UInt64[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ulong> SideBetXpValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WantedLevelXpModifiers: 'WantedLevelXpModifiers' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { Modifier_WantedLevel1: 1.02, Modifier_WantedLevel2: 1.04, Modifier_WantedLevel3: 1.06, Modifier_WantedLevel4: 1.08, Modifier_WantedLevel5: 1.1 } in Excalibur.<br/>
		/// </remarks>
		IWantedLevelXpModifiers WantedLevelXpModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
