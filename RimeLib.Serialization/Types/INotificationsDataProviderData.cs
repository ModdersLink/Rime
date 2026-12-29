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
	/// NotificationsDataProviderData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface INotificationsDataProviderData :
		IEntityData
	{
		/// <remarks>
		/// QueuedNotificationOrder: 'NotificationQueueType[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<NotificationQueueType> QueuedNotificationOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MessageBoxUIState: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string MessageBoxUIState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
