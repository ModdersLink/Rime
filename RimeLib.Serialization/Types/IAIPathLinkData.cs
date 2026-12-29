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
	/// AIPathLinkData, declared in Casablanca, Incom, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IAIPathLinkData :
		IDataContainer
	{
		/// <summary>
		/// The type of AIPathLinkData.LinkUsageFlags, which differs between games.
		/// </summary>
		/// <remarks>
		/// AIPathlinkUsageType: 'AIPathlinkUsageType' from Incom, Tunguska, Walrus.<br/>
		/// uint: 'UInt32' from Whiteshark.<br/>
		/// </remarks>
		public union LinkUsageFlagsUnion(AIPathlinkUsageType, uint);

		/// <remarks>
		/// PathlinkSettings: 'PathlinkSettings' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { AffectedLayers: null, LinkUsageFlags: 65535, Penalty: 0, MaxSnapDist: 12.0 } in Casablanca.<br/>
		/// </remarks>
		IPathlinkSettings PathlinkSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathlinkMoverSettings: 'PathlinkMoverSettings' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { MayUseDist: 3.0, MustUseDist: 0.0, MaxSimultaneous: 0, StopToUseLink: false } in Casablanca.<br/>
		/// </remarks>
		IPathlinkMoverSettings PathlinkMoverSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaypointData: 'AILocoBaseTaskData' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { PoseChangeMovingTowards: 3, AttentionChangeMovingTowards: 5, SpeedChangeMovingTowards: 13, PoseChange: 3, AttentionStateChange: 5, SpeedLevelChange: 13, Radius: 1.0, IsScripted: false } in Casablanca.<br/>
		/// </remarks>
		IAILocoBaseTaskData WaypointData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AffectedLayers: 'AIPathfindingLayer[]' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<AIPathfindingLayer> AffectedLayers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseData: 'AILocoBaseTaskData' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus, Blittable in Tunguska, Whiteshark.<br/>
		/// Default: { PoseChangeMovingTowards: 3, AttentionChangeMovingTowards: 5, SpeedChangeMovingTowards: 13, PoseChange: 3, AttentionStateChange: 5, SpeedLevelChange: 13, Radius: 1.0, IsScripted: false, DisableCannedTurnByEnvironment: false } in Incom, Walrus, { PoseChangeMovingTowards: 3, AttentionChangeMovingTowards: 5, SpeedChangeMovingTowards: 13, PoseChange: 3, AttentionStateChange: 5, SpeedLevelChange: 13, Radius: 1.0, IsScripted: false } in Tunguska, Whiteshark.<br/>
		/// </remarks>
		IAILocoBaseTaskData BaseData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinkUsageFlags: 'AIPathlinkUsageType' in Incom, Tunguska, Walrus, 'UInt32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 65535 in Incom, Tunguska, Walrus, 4294967295 in Whiteshark.<br/>
		/// </remarks>
		LinkUsageFlagsUnion LinkUsageFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Penalty: 'AIPathLinkPenalty' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		AIPathLinkPenalty Penalty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSnapDist: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 12.0 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float MaxSnapDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MayUseDist: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 3.0 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float MayUseDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MustUseDist: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float MustUseDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSimultaneous: 'UInt32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint MaxSimultaneous
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopToUseLink: 'Boolean' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool StopToUseLink
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
