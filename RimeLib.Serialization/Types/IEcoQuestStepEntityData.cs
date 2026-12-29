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
	/// EcoQuestStepEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IEcoQuestStepEntityData :
		IEcoQuestStepEntityBaseData
	{
		/// <remarks>
		/// QuestStepType: 'EcoQuestStepTypeConfig' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IEcoQuestStepTypeConfig? QuestStepType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumProgressEventsNeeded: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1 in Morrison.<br/>
		/// </remarks>
		int NumProgressEventsNeeded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FailureRules: 'QuestStepFailureRules' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { FailOnProgressSceneDespawn: true, FailOnTransition: true, FailOnPartyWipe: true, IsFailable: false } in Morrison.<br/>
		/// </remarks>
		IQuestStepFailureRules FailureRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
