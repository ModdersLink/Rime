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
	/// AbstractLocoWaypointData, declared in Casablanca, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IAbstractLocoWaypointData :
		IWaypointData
	{
		/// <remarks>
		/// BaseTask: 'AILocoBaseTaskData' in Casablanca, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, none in Havana, MOHW, NFS12, Venice, Blittable in PVZGW1, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { PoseChangeMovingTowards: 3, AttentionChangeMovingTowards: 5, SpeedChangeMovingTowards: 13, PoseChange: 3, AttentionStateChange: 5, SpeedLevelChange: 13, Radius: 1.0, IsScripted: false } in Casablanca, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark, { PoseChangeMovingTowards: 3, AttentionChangeMovingTowards: 11, SpeedChangeMovingTowards: 13, PoseChange: 3, AttentionStateChange: 11, SpeedLevelChange: 13, Radius: 1.0, PlayAnimation: null, ConnectTransforms: null, IsScripted: false } in Havana, { PoseChangeMovingTowards: 3, AttentionChangeMovingTowards: 5, SpeedChangeMovingTowards: 13, PoseChange: 3, AttentionStateChange: 5, SpeedLevelChange: 13, Radius: 1.0, IsScripted: false, DisableCannedTurnByEnvironment: false } in Incom, Walrus, { PoseChangeMovingTowards: 3, AttentionChangeMovingTowards: 5, SpeedChangeMovingTowards: 11, PoseChange: 3, AttentionStateChange: 5, SpeedLevelChange: 11, Radius: 1.0 } in NFS12.<br/>
		/// </remarks>
		IAILocoBaseTaskData BaseTask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
