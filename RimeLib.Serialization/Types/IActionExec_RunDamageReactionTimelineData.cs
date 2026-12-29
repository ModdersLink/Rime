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
	/// ActionExec_RunDamageReactionTimelineData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IActionExec_RunDamageReactionTimelineData :
		IActionExec_RunAnimationControlledTimelineData
	{
		/// <remarks>
		/// ReactionCondition: 'BoolProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBoolProvider? ReactionCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
