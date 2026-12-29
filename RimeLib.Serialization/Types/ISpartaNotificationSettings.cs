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
	/// SpartaNotificationSettings, declared in Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Tunguska.<br/>
	/// Default of SystemSettings.Name: "SpartaNotifications" in Tunguska.<br/>
	/// </remarks>
	public interface ISpartaNotificationSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Settings: 'NotificationSetting[]' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IList<INotificationSetting> Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
