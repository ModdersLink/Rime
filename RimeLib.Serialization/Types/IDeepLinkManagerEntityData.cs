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
	/// DeepLinkManagerEntityData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IDeepLinkManagerEntityData :
		IEntityData
	{
		/// <remarks>
		/// LinkData: 'DeepLinkData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { BackwardLink: null, Link: null, ExtraInfo: null, ExtraInfoType: -492349495, AllowBackwardNavigation: false } in Talladega.<br/>
		/// </remarks>
		IDeepLinkData LinkData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
