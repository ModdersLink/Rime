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
	/// CSMSuperHealthDepletedCallback, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface ICSMSuperHealthDepletedCallback :
		ISuperHealthDepletedCallback
	{
		/// <remarks>
		/// SuperHealthDown: 'BWTimelineReference' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Timeline: null } in DAI.<br/>
		/// </remarks>
		IBWTimelineReference SuperHealthDown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
