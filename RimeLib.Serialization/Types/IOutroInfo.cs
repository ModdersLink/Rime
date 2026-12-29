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
	/// OutroInfo, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur.<br/>
	/// </remarks>
	public interface IOutroInfo
	{
		/// <remarks>
		/// RewardInfo: 'EarnedEventReward' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { GiftedVehicleList: null, Unlocks: null, Xp: 0, Money: 0, XpMultiplier: 0.0, MoneyMultiplier: 0.0, WantedIncrease: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IEarnedEventReward RewardInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RivalList: 'RivalEntrantInfo[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IRivalEntrantInfo> RivalList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntrantList: 'EntrantOutroInfo[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IEntrantOutroInfo> EntrantList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RivalEntrantInfo: 'RivalEntrantInfo' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { LeaderboardPosition: 0, RivalDefinitionId: 0, EntrantId: 0, LocalPlayerIsBeatingRival: false, EntrantIdIsValid: false, RivalDefinitionIdIsValid: false } in Excalibur.<br/>
		/// </remarks>
		IRivalEntrantInfo RivalEntrantInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalEntrants: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		int TotalEntrants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RivalListIsValid: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool RivalListIsValid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventWasSuccessful: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool EventWasSuccessful
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntrantListIsValid: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool EntrantListIsValid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
