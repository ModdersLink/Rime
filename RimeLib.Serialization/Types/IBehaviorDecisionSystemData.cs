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
	/// BehaviorDecisionSystemData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBehaviorDecisionSystemData :
		IGameComponentData
	{
		/// <remarks>
		/// DefaultBehaviors: 'BehaviorSnippet[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBehaviorSnippet?> DefaultBehaviors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
