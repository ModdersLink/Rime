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
	/// BFUINotificationsManagerConfigAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUINotificationsManagerConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// CategoryTimings: 'CategoryTiming[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ICategoryTiming> CategoryTimings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalTiming: 'NotificationTiming' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { AnimationTime: 4.0, TimeToLive: 4.0 } in Glacier.<br/>
		/// </remarks>
		INotificationTiming GlobalTiming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
