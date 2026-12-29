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
	/// ScenarioRewardsTrackKeyframe, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IScenarioRewardsTrackKeyframe :
		IDataContainer
	{
		/// <summary>
		/// The type of ScenarioRewardsTrackKeyframe.RewardInfo, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRewardInfo: 'RewardInfo' from Madden25.<br/>
		/// IRewardNotifyInfo: 'RewardNotifyInfo' from Madden26.<br/>
		/// </remarks>
		public union RewardInfoUnion(IRewardInfo, IRewardNotifyInfo);

		/// <remarks>
		/// RewardInfo: 'RewardInfo' in Madden25, 'RewardNotifyInfo' in Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { Title: "", Description: "", RewardType: 0, IconID: 0 } in Madden25, { DeltaValue: "", StartValue: "", Description: "", Title: "", IconID: 0, RewardType: 0 } in Madden26.<br/>
		/// </remarks>
		RewardInfoUnion RewardInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SignalName: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string SignalName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Time: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float Time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Length: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 2.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float Length
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalAlignment: 'RimeVerticalContentAlignment' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 1 in Madden26.<br/>
		/// </remarks>
		RimeVerticalContentAlignment VerticalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalAlignment: 'RimeHorizontalContentAlignment' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 1 in Madden26.<br/>
		/// </remarks>
		RimeHorizontalContentAlignment HorizontalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
