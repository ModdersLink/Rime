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
	/// OdysseySystemSettings, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IOdysseySystemSettings :
		ISystemSettings
	{
		/// <remarks>
		/// DefaultAgentAvoidanceSettings: 'OdysseyAgentAvoidanceSettings' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { AgentTimeHorizon: 3.0, MaxNeighborDist: 5.0, MaxNeighborHeightDelta: 3.0, MaxObstacleHeightDelta: 2.0, ObstacleTimeHorizon: 3.0, AgentMaxSpeed: 8.0, MaxNeighbours: 16, AgentRadius: 0.3, AvoidanceAgentStoppedStatic: false } in Dingo, { MaxNeighborHeightDelta: 3.0, MaxNeighbours: 16, ObstacleTimeHorizon: 3.0, MaxObstacleHeightDelta: 2.0, AgentRadius: 0.3, MaxNeighborDist: 5.0, AgentTimeHorizon: 3.0, AgentMaxSpeed: 8.0, AvoidanceAgentStoppedStatic: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IOdysseyAgentAvoidanceSettings DefaultAgentAvoidanceSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RvoImplementation: 'OdysseyRvoImplementation' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		OdysseyRvoImplementation RvoImplementation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableRvoAvoidanceOnServer: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool EnableRvoAvoidanceOnServer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdatedByEcsSystem: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: true in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool UpdatedByEcsSystem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
