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
	/// BWCSMEvent_ChoreographerBranchInWindow, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// Default of BWCSMAction.ExecutionRealm: 3 in Morrison.<br/>
	/// Default of BWCSMAction.AllowLateStart: false in Morrison.<br/>
	/// </remarks>
	public interface IBWCSMEvent_ChoreographerBranchInWindow :
		IBWCSMAction
	{
		/// <remarks>
		/// Tags: 'ChoreographerBranchInWindowTagList' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { Tags: null } in Beyond, Morrison.<br/>
		/// </remarks>
		IChoreographerBranchInWindowTagList Tags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
