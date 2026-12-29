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
	/// GlobalNotificationAction, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGlobalNotificationAction :
		IUIButtonData
	{
		/// <remarks>
		/// Link: 'DeepLinkData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { BackwardLink: null, Link: null, ExtraInfo: null, ExtraInfoType: -492349495, AllowBackwardNavigation: false } in Talladega.<br/>
		/// </remarks>
		IDeepLinkData Link
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputAction: 'UIButtonHint' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		UIButtonHint InputAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
