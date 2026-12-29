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
	/// TacticalBrainSettings, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface ITacticalBrainSettings :
		IBWGameplaySettings
	{
		/// <remarks>
		/// PlayerIssuedUseCommandData: 'TacticsCommandUseAbilityData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ITacticsCommandUseAbilityData? PlayerIssuedUseCommandData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerIssuedMovementCommandData: 'TacticsCommandMoveToPositionData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ITacticsCommandMoveToPositionData? PlayerIssuedMovementCommandData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerIssuedFollowLeaderCommandData: 'TacticsCommandFollowLeaderData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ITacticsCommandFollowLeaderData? PlayerIssuedFollowLeaderCommandData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerIssuedInteractCommandData: 'TacticsCommandInteractData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ITacticsCommandInteractData? PlayerIssuedInteractCommandData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectiveWaypoint: 'ObjectiveWaypointData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IObjectiveWaypointData? ObjectiveWaypoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityForInteractions: 'BWActivatedAbility' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWActivatedAbility? AbilityForInteractions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackAbility: 'BWAbilityAlias' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Identifier: -1 } in DAI.<br/>
		/// </remarks>
		IBWAbilityAlias AttackAbility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LOSTestHeight: 'FloatProvider' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IFloatProvider? LOSTestHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldPositionObjective: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int HoldPositionObjective
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GuardAllyObjective: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int GuardAllyObjective
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisengageObjective: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int DisengageObjective
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackEnemyObjective: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int AttackEnemyObjective
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveToPartyObjective: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int MoveToPartyObjective
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityUsageDefaults: 'AbilityUsageDefault[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IAbilityUsageDefault> AbilityUsageDefaults
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AISharedCooldowns: 'AISharedCooldown[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IAISharedCooldown> AISharedCooldowns
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
