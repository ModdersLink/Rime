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
	/// TacticalFormation_AttackTargetData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ITacticalFormation_AttackTargetData :
		ITacticalFormationData
	{
		/// <remarks>
		/// ZeroSectorRole: 'TacticalFormation_AttackTargetRoleData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { CandidateScore: null, InitialRequirements: null, SkipAssignmentCondition: null, AcquireMode: 2, TicketType: { Id: 0 }, EnableBestCandidateToStealTicket: false } in Morrison.<br/>
		/// </remarks>
		ITacticalFormation_AttackTargetRoleData ZeroSectorRole
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterObstacle: 'TacticalFormation_AttackTaretCenterObstacleData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ObstacleDat: null, Size: null } in Morrison.<br/>
		/// </remarks>
		ITacticalFormation_AttackTaretCenterObstacleData CenterObstacle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackCircleDistance: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? BackCircleDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Roles: 'TacticalFormation_AttackTargetRoleData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ITacticalFormation_AttackTargetRoleData> Roles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackCircles: 'TacticalFormation_AttackTargetCircleData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ITacticalFormation_AttackTargetCircleData> AttackCircles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultParticipantSettings: 'TacticalFormationParticipantSettings_AttackTarget' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ITacticalFormationParticipantSettings_AttackTarget? DefaultParticipantSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hierarchy: 'TacticalFormation_AttackTargetRankData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ITacticalFormation_AttackTargetRankData> Hierarchy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateInterval: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.5 in Morrison.<br/>
		/// </remarks>
		float UpdateInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateDistance: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.5 in Morrison.<br/>
		/// </remarks>
		float UpdateDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
