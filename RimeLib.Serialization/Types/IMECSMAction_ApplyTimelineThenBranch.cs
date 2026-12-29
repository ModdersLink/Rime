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
	/// MECSMAction_ApplyTimelineThenBranch, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMECSMAction_ApplyTimelineThenBranch :
		IBWCSMAction_ApplyTimeline
	{
		/// <remarks>
		/// BranchState: 'BWCSMStateBase' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWCSMStateBase? BranchState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
