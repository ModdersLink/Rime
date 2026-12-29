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
	/// EncounterObjectiveFlowData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IEncounterObjectiveFlowData :
		IControllableMonitoringFlowData
	{
		/// <remarks>
		/// Objective: 'QuestObjectiveRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IQuestObjectiveRef? Objective
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResolutionMode: 'EncounterObjectiveResolutionMode' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 2 in Glacier.<br/>
		/// </remarks>
		EncounterObjectiveResolutionMode ResolutionMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivateOnStart: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool ActivateOnStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
