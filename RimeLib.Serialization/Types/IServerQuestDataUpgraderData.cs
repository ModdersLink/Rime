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
	/// ServerQuestDataUpgraderData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IServerQuestDataUpgraderData :
		IBWAdvisorDataAsset
	{
		/// <remarks>
		/// SolasMemoriesToUpgrade: 'SolasMemoryToCheck[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ISolasMemoryToCheck> SolasMemoriesToUpgrade
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hrd_1_3_QuestToComplete: 'QuestCompletionPair' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { QuestRegisteredPersistence: { FamilyId: -1281570393, DefinitionId: 0 }, QuestId: 0 } in Morrison.<br/>
		/// </remarks>
		IQuestCompletionPair Hrd_1_3_QuestToComplete
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Nev_1_1_QuestToComplete: 'QuestCompletionPair' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { QuestRegisteredPersistence: { FamilyId: -1281570393, DefinitionId: 0 }, QuestId: 0 } in Morrison.<br/>
		/// </remarks>
		IQuestCompletionPair Nev_1_1_QuestToComplete
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
