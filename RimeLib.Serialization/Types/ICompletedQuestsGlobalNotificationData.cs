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
	/// CompletedQuestsGlobalNotificationData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// Default of GlobalNotificationData.NotificationCategory: -159708252 in Talladega.<br/>
	/// </remarks>
	public interface ICompletedQuestsGlobalNotificationData :
		IGlobalNotificationData
	{
		/// <remarks>
		/// CompletedQuest: 'GolfQuestData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfQuestData? CompletedQuest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompletedChapter: 'GolfChapterData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IGolfChapterData? CompletedChapter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
