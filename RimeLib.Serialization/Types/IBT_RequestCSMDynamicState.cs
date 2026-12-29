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
	/// BT_RequestCSMDynamicState, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IBT_RequestCSMDynamicState :
		IBT_RequestCSMStateBase
	{
		/// <remarks>
		/// DynamicState: 'BWCSMCustomBranch' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWCSMCustomBranch? DynamicState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
