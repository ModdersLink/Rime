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
	/// ActionFunction_SetNotificationState, declared in Beyond, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier.<br/>
	/// </remarks>
	public interface IActionFunction_SetNotificationState :
		IActionFunctionEvent
	{
		/// <remarks>
		/// NotificationStateName: 'CString' in Beyond, Glacier.<br/>
		/// Flags: LayoutImmutable in Beyond, none in Glacier.<br/>
		/// Default: "" in Beyond, Glacier.<br/>
		/// </remarks>
		string NotificationStateName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NotificationState: 'UInt32' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier.<br/>
		/// </remarks>
		uint NotificationState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
