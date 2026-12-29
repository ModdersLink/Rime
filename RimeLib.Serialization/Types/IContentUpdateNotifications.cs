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
	/// ContentUpdateNotifications, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IContentUpdateNotifications :
		IDataContainer
	{
		/// <remarks>
		/// Notifications: 'IndividualContentUpdateNotification[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IIndividualContentUpdateNotification?> Notifications
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
