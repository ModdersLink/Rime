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
	/// QuestBeatStatusUpdateData, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// </remarks>
	public interface IQuestBeatStatusUpdateData :
		IQuestBeatActionData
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
		/// NewStatus: 'QuestUpdateType' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: 3 in Beyond, Glacier.<br/>
		/// </remarks>
		QuestUpdateType NewStatus
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
