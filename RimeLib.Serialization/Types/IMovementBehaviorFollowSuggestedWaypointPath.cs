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
	/// MovementBehaviorFollowSuggestedWaypointPath, declared in Contact, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, PVZGW2, PVZGW3.<br/>
	/// Default of MovementBehavior.Name: "Follow Suggested Waypoints" in PVZGW2.<br/>
	/// </remarks>
	public interface IMovementBehaviorFollowSuggestedWaypointPath :
		IMEMovementBehavior,
		IPVZMovementBehavior
	{
		/// <remarks>
		/// ClearRequestOnAbort: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool ClearRequestOnAbort
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
