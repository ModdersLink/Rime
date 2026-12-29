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
	/// CudlLootNotificationData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ICudlLootNotificationData :
		IDataContainer
	{
		/// <remarks>
		/// DefaultXPProgressionData: 'CudlGrantedProgressionData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { HierarchySelectionTags: { Tags: null }, NextLevelThreshold: 0, PreviousPercent: 0.0, CurrentLevelFloor: 0, BucketId: 0, MaxLevel: 0, XPAmountAwarded: 0.0, MaxLevelXP: 0, CurrentLevel: 0, PercentToNextLevel: 0.0, CurrentXP: 0, IsMaxLevel: false, LeveledUp: false } in Morrison.<br/>
		/// </remarks>
		ICudlGrantedProgressionData DefaultXPProgressionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrencyChanges: 'CurrencyChangedUIData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ICurrencyChangedUIData> CurrencyChanges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressionData: 'CudlGrantedProgressionData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ICudlGrantedProgressionData> ProgressionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollectibleIds: 'UInt32[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<uint> CollectibleIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Items: 'ItemChangedUIData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IItemChangedUIData> Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowerSkillPoints: 'CudlGrantedFollowerSkillPoints[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ICudlGrantedFollowerSkillPoints> FollowerSkillPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerSkillPoints: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint PlayerSkillPoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuestId: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint QuestId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
