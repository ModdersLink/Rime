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
	/// PamNamedChallengeTypeData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamNamedChallengeTypeData :
		IDataContainer
	{
		/// <remarks>
		/// Sid: 'CString' in Pamplona.<br/>
		/// Flags: LayoutImmutable in Pamplona.<br/>
		/// Default: "" in Pamplona.<br/>
		/// </remarks>
		string Sid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TypeName: 'CString' in Pamplona.<br/>
		/// Flags: LayoutImmutable in Pamplona.<br/>
		/// Default: "" in Pamplona.<br/>
		/// </remarks>
		string TypeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatsCode: 'CString' in Pamplona.<br/>
		/// Flags: LayoutImmutable in Pamplona.<br/>
		/// Default: "" in Pamplona.<br/>
		/// </remarks>
		string StatsCode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChallengeTypeHash: 'Int32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0 in Pamplona.<br/>
		/// </remarks>
		int ChallengeTypeHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MainStat: 'PamNamedChallengeStat' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { Code: "", PropertyType: 0, DefaultValue: 0 } in Pamplona.<br/>
		/// </remarks>
		IPamNamedChallengeStat MainStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TotalStarsStat: 'CString' in Pamplona.<br/>
		/// Flags: LayoutImmutable in Pamplona.<br/>
		/// Default: "total_stars" in Pamplona.<br/>
		/// </remarks>
		string TotalStarsStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalStats: 'PamNamedChallengeStat[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IPamNamedChallengeStat> AdditionalStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockedPropertyHash: 'Int32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0 in Pamplona.<br/>
		/// </remarks>
		int UnlockedPropertyHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BeatYourRecordNewsSid: 'CString' in Pamplona.<br/>
		/// Flags: LayoutImmutable in Pamplona.<br/>
		/// Default: "" in Pamplona.<br/>
		/// </remarks>
		string BeatYourRecordNewsSid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapMarkerIconWidget: 'UIWidgetBlueprint' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IUIWidgetBlueprint? MapMarkerIconWidget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapMarkerDefinition: 'PamUIMapMarkerDefinition' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IPamUIMapMarkerDefinition? MapMarkerDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompletedIconShape: 'DiceUIVectorShapeAsset' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IDiceUIVectorShapeAsset? CompletedIconShape
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlagGroup: 'PamProgressionFlagGroup' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IPamProgressionFlagGroup? FlagGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Icon: 'DiceUIVectorShapeAsset' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IDiceUIVectorShapeAsset? Icon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InProperties: 'PamNamedChallengeProperty[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IPamNamedChallengeProperty> InProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutProperties: 'PamNamedChallengeProperty[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IPamNamedChallengeProperty> OutProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MainStatHigherIsBetter: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: false in Pamplona.<br/>
		/// </remarks>
		bool MainStatHigherIsBetter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasStars: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: false in Pamplona.<br/>
		/// </remarks>
		bool HasStars
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiresOnline: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: false in Pamplona.<br/>
		/// </remarks>
		bool RequiresOnline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowTeleport: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: true in Pamplona.<br/>
		/// </remarks>
		bool AllowTeleport
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateEventFeedOnNewRecord: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: false in Pamplona.<br/>
		/// </remarks>
		bool UpdateEventFeedOnNewRecord
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasDuration: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: true in Pamplona.<br/>
		/// </remarks>
		bool HasDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasUnlock: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: false in Pamplona.<br/>
		/// </remarks>
		bool HasUnlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendRefreshLeaderboardMessage: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: false in Pamplona.<br/>
		/// </remarks>
		bool SendRefreshLeaderboardMessage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
