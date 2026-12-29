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
	/// BWCSMAction_SetBehaviorState, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// Default of BWCSMAction.ExecutionRealm: 1 in Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_SetBehaviorState :
		IBWCSMAction
	{
		/// <remarks>
		/// State: 'BehaviorSnippetState' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Value: -1 } in Morrison.<br/>
		/// </remarks>
		IBehaviorSnippetState State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
