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
	/// IncomSquadronAISquadronEntityData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IIncomSquadronAISquadronEntityData :
		IEntityData
	{
		/// <remarks>
		/// TargetingRules: 'IncomSquadronTargetingRules' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { EngagementMode: 0, DefaultMaxAttackersPerTarget: 3, MaxSearchRadius: 2500.0, MinNewTargetDistance: 250.0, MinTimeBeforeTargetSwitch: 1.0, RequiredTargetTags: 0, RequiredTeam: 0, SquadronAttackerScoreWeight: 1.0, OtherLeaderTargetScoreWeightMultiplier: 0.2, MinDistanceToDefendAttackers: 200.0, MaxDistanceToDefendAttackers: 400.0, SelfDefenseDistance: -1.0, MakeCommandTargetSquadronPriority: true, MakeSquadronAttackersPriority: true, MakeLinkedSquadronsAttackersPriority: true, PreferSquadronLeaderTargets: true, OnlyConsiderAheadTargets: false, AllowShootingVisibleTargetsOnPassiveDefensiveMode: false } in Incom.<br/>
		/// </remarks>
		IIncomSquadronTargetingRules TargetingRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeadershipType: 'IncomSquadronLeadershipType' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1 in Incom.<br/>
		/// </remarks>
		IncomSquadronLeadershipType LeadershipType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FormationBotAssignation: 'FormationAssignationAsset' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFormationAssignationAsset? FormationBotAssignation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetPrioritisationSettingsList: 'TargetPrioritisationSettings[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<ITargetPrioritisationSettings?> TargetPrioritisationSettingsList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngagementModeOverride: 'IncomSquadronEngagementMode' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		IncomSquadronEngagementMode EngagementModeOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultMaxAttackersPerTargetOverride: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 3 in Incom.<br/>
		/// </remarks>
		int DefaultMaxAttackersPerTargetOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredTargetTagsOverride: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		uint RequiredTargetTagsOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetPrioritisationSettingsIndex: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		int TargetPrioritisationSettingsIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RadiusToConsiderEnemyAsAttacker: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 100.0 in Incom.<br/>
		/// </remarks>
		float RadiusToConsiderEnemyAsAttacker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackCooldownTime: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 5.0 in Incom.<br/>
		/// </remarks>
		float AttackCooldownTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartEnabled: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool StartEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireDisabledEnemyTargets: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool FireDisabledEnemyTargets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConcentrateTargetingAroundPlayer: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool ConcentrateTargetingAroundPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableTargetPrioritisation: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool EnableTargetPrioritisation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableFixedFormationSlotForBots: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool EnableFixedFormationSlotForBots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
