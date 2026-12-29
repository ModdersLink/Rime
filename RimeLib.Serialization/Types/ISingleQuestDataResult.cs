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
	/// SingleQuestDataResult, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Walrus.<br/>
	/// </remarks>
	public interface ISingleQuestDataResult
	{
		/// <remarks>
		/// QuestReward: 'AwardRewardInfo' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// Default: { CatalogItems: { Currencies: null, AbilityItems: null, ModifierItems: null, SkinItems: null, TrooperSkinItems: null, CharacterItems: null, EmoteItems: null, VoiceLineItems: null }, CustomRewardOfferId: "" } in Walrus.<br/>
		/// </remarks>
		IAwardRewardInfo QuestReward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuestInfo: 'AwardQuestInfo' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// Default: { QuestType: 0, DailyQuestSelectionStrategy: 0, Scope: 0, ImageId: "", PublishTime: -1, StartTime: -1, EndTime: -1, ExportStrings: false, Prioritized: false, Visible: true } in Walrus.<br/>
		/// </remarks>
		IAwardQuestInfo QuestInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuestCriteria: 'QuestCriteria' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// Default: { Stat: "", Comparator: 0, Value: 0.0 } in Walrus.<br/>
		/// </remarks>
		IQuestCriteria QuestCriteria
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Walrus.<br/>
		/// Flags: LayoutImmutable in Walrus.<br/>
		/// Default: "" in Walrus.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatsContext: 'CString' in Walrus.<br/>
		/// Flags: LayoutImmutable in Walrus.<br/>
		/// Default: "" in Walrus.<br/>
		/// </remarks>
		string StatsContext
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwardGroup: 'AwardGroup' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		AwardGroup AwardGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
