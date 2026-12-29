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
	/// CategoryTiming, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface ICategoryTiming
	{
		/// <remarks>
		/// Timing: 'NotificationTiming' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { AnimationTime: 4.0, TimeToLive: 4.0 } in Glacier.<br/>
		/// </remarks>
		INotificationTiming Timing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Category: 'UINotificationCategory' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		UINotificationCategory Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
