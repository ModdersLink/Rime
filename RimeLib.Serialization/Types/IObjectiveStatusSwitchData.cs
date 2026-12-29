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
	/// ObjectiveStatusSwitchData, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// Default of BeatControlFlowData.UpdateInterval: 1.0 in Beyond, Glacier.<br/>
	/// Default of BeatControlFlowData.UpdateFrequency: 2 in Beyond, Glacier.<br/>
	/// </remarks>
	public interface IObjectiveStatusSwitchData :
		IBeatControlFlowData
	{
		/// <remarks>
		/// Objective: 'QuestObjectiveRef' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IQuestObjectiveRef? Objective
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateCondition: 'ObjectiveBeatUpdateCondition' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: 1 in Beyond, Glacier.<br/>
		/// </remarks>
		ObjectiveBeatUpdateCondition UpdateCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
