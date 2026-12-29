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
	/// GPNTeamIsAttackingEvent, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// Default of PrioritisedUIGameEvent.UIGameEventPriority: 14 in Incom.<br/>
	/// </remarks>
	public interface IGPNTeamIsAttackingEvent :
		IPrioritisedUIGameEvent
	{
		/// <remarks>
		/// IsTargetFlagShip: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool IsTargetFlagShip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
