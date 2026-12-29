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
	/// NotificationSystemData, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface INotificationSystemData :
		ISingletonEntityData,
		IEntityData
	{
		/// <remarks>
		/// ConfigurationData: 'NotificationConfigurationData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		INotificationConfigurationData? ConfigurationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataConfiguration: 'NotificationDataConfiguration' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		INotificationDataConfiguration? DataConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
