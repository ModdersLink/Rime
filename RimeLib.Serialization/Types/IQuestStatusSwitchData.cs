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
	/// QuestStatusSwitchData, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// Default of BeatControlFlowData.UpdateInterval: 1.0 in Beyond, Glacier.<br/>
	/// Default of BeatControlFlowData.UpdateFrequency: 2 in Beyond, Glacier.<br/>
	/// </remarks>
	public interface IQuestStatusSwitchData :
		IBeatControlFlowData
	{
		/// <remarks>
		/// Quest: 'QuestBeatData' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IQuestBeatData? Quest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateOnStatusChange: 'Boolean' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Glacier.<br/>
		/// </remarks>
		bool UpdateOnStatusChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
