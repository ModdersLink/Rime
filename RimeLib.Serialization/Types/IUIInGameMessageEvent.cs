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
	/// UIInGameMessageEvent, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IUIInGameMessageEvent :
		IPrioritisedUIGameEvent
	{
		/// <remarks>
		/// MilestoneMetaData: 'UIMilestoneMetaData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IUIMilestoneMetaData? MilestoneMetaData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeeklyQuestData: 'WeeklyQuestData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IWeeklyQuestData? WeeklyQuestData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RewardItemMetaData: 'UIPlayerAbilityMetaData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IUIPlayerAbilityMetaData? RewardItemMetaData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlineItem: 'OnlineItemData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IOnlineItemData? OnlineItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalizedPlayerName: 'LocalizedString' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ILocalizedString? LocalizedPlayerName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RewardItemRarity: 'RarityType' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		RarityType RewardItemRarity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
