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
	/// SoldierTactics, declared in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISoldierTactics :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <summary>
		/// The type of SoldierTactics.Attack, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAIAttackTactic?: 'AIAttackTactic' from Casablanca.<br/>
		/// IAttackSettings?: 'AttackSettings' from Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		public union AttackUnion(IAIAttackTactic?, IAttackSettings?);

		/// <summary>
		/// The type of SoldierTactics.Charge, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAIChargeTactic?: 'AIChargeTactic' from Casablanca.<br/>
		/// IChargeSettings?: 'ChargeSettings' from Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		public union ChargeUnion(IAIChargeTactic?, IChargeSettings?);

		/// <summary>
		/// The type of SoldierTactics.CloseCombat, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAICloseCombatTactic?: 'AICloseCombatTactic' from Casablanca.<br/>
		/// ICloseCombatSettings?: 'CloseCombatSettings' from Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		public union CloseCombatUnion(IAICloseCombatTactic?, ICloseCombatSettings?);

		/// <summary>
		/// The type of SoldierTactics.Evade, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAIEvadeTactic?: 'AIEvadeTactic' from Casablanca.<br/>
		/// IEvadeBehaviorSettings?: 'EvadeBehaviorSettings' from Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		public union EvadeUnion(IAIEvadeTactic?, IEvadeBehaviorSettings?);

		/// <summary>
		/// The type of SoldierTactics.ExecuteIdleAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAIExecuteActionTactic?: 'AIExecuteActionTactic' from Casablanca.<br/>
		/// IExecuteActionSettings?: 'ExecuteActionSettings' from Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		public union ExecuteIdleActionUnion(IAIExecuteActionTactic?, IExecuteActionSettings?);

		/// <summary>
		/// The type of SoldierTactics.ExecuteCombatAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAIExecuteActionTactic?: 'AIExecuteActionTactic' from Casablanca.<br/>
		/// IExecuteActionSettings?: 'ExecuteActionSettings' from Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		public union ExecuteCombatActionUnion(IAIExecuteActionTactic?, IExecuteActionSettings?);

		/// <summary>
		/// The type of SoldierTactics.ExecuteSearchAction, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAIExecuteActionTactic?: 'AIExecuteActionTactic' from Casablanca.<br/>
		/// IExecuteActionSettings?: 'ExecuteActionSettings' from Incom, Walrus.<br/>
		/// </remarks>
		public union ExecuteSearchActionUnion(IAIExecuteActionTactic?, IExecuteActionSettings?);

		/// <summary>
		/// The type of SoldierTactics.Flee, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAIFleeTactic?: 'AIFleeTactic' from Casablanca.<br/>
		/// IFleeSettings?: 'FleeSettings' from Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		public union FleeUnion(IAIFleeTactic?, IFleeSettings?);

		/// <summary>
		/// The type of SoldierTactics.Follow, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAIFollowTactic?: 'AIFollowTactic' from Casablanca.<br/>
		/// IFollowSettings?: 'FollowSettings' from Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		public union FollowUnion(IAIFollowTactic?, IFollowSettings?);

		/// <summary>
		/// The type of SoldierTactics.Hide, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAIHideTactic?: 'AIHideTactic' from Casablanca.<br/>
		/// IHideSettings?: 'HideSettings' from Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		public union HideUnion(IAIHideTactic?, IHideSettings?);

		/// <summary>
		/// The type of SoldierTactics.CombatInvestigate, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAIInvestigateTactic?: 'AIInvestigateTactic' from Casablanca.<br/>
		/// IInvestigateSettings?: 'InvestigateSettings' from Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		public union CombatInvestigateUnion(IAIInvestigateTactic?, IInvestigateSettings?);

		/// <summary>
		/// The type of SoldierTactics.CombatSearchArea, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAIInvestigateTactic?: 'AIInvestigateTactic' from Casablanca.<br/>
		/// IInvestigateSettings?: 'InvestigateSettings' from Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		public union CombatSearchAreaUnion(IAIInvestigateTactic?, IInvestigateSettings?);

		/// <summary>
		/// The type of SoldierTactics.Investigate, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAIInvestigateTactic?: 'AIInvestigateTactic' from Casablanca.<br/>
		/// IInvestigateSettings?: 'InvestigateSettings' from Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		public union InvestigateUnion(IAIInvestigateTactic?, IInvestigateSettings?);

		/// <summary>
		/// The type of SoldierTactics.MeleeCharge, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAIMeleeChargeTactic?: 'AIMeleeChargeTactic' from Casablanca.<br/>
		/// IMeleeChargeSettings?: 'MeleeChargeSettings' from Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		public union MeleeChargeUnion(IAIMeleeChargeTactic?, IMeleeChargeSettings?);

		/// <summary>
		/// The type of SoldierTactics.SearchArea, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAIInvestigateTactic?: 'AIInvestigateTactic' from Casablanca.<br/>
		/// IInvestigateSettings?: 'InvestigateSettings' from Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		public union SearchAreaUnion(IAIInvestigateTactic?, IInvestigateSettings?);

		/// <summary>
		/// The type of SoldierTactics.Vehicle, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAIVehicleTactic?: 'AIVehicleTactic' from Casablanca.<br/>
		/// IVehicleSettings?: 'VehicleSettings' from Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		public union VehicleUnion(IAIVehicleTactic?, IVehicleSettings?);

		/// <remarks>
		/// Morale: 'AIMoraleData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IAIMoraleData? Morale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PickWeaponSettings: 'PickWeaponSettings' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IPickWeaponSettings? PickWeaponSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponSuppressionSettings: 'WeaponSuppressionSettings' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { SuppressionValue: 0.75, ContinuousSuppressionTime: 10.0, SuppressionAreaSize: 5.0 } in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IWeaponSuppressionSettings WeaponSuppressionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleSuppressionSettings: 'VehicleSuppressionSettings' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Havana, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: { SuppressionDistance: 15.0, ReevaluateCoverDistance: 15.0 } in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IVehicleSuppressionSettings VehicleSuppressionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetingSettings: 'TargetingData' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ITargetingData? TargetingSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Attack: 'AIAttackTactic' in Casablanca, 'AttackSettings' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		AttackUnion Attack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoPatrol: 'AIAutoPatrolTactic' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IAIAutoPatrolTactic? AutoPatrol
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Charge: 'AIChargeTactic' in Casablanca, 'ChargeSettings' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ChargeUnion Charge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Chase: 'AIChaseTactic' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IAIChaseTactic? Chase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloseCombat: 'AICloseCombatTactic' in Casablanca, 'CloseCombatSettings' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		CloseCombatUnion CloseCombat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Defend: 'AIDefendTactic' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IAIDefendTactic? Defend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Evade: 'AIEvadeTactic' in Casablanca, 'EvadeBehaviorSettings' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		EvadeUnion Evade
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExecuteIdleAction: 'AIExecuteActionTactic' in Casablanca, 'ExecuteActionSettings' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		ExecuteIdleActionUnion ExecuteIdleAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExecuteCombatAction: 'AIExecuteActionTactic' in Casablanca, 'ExecuteActionSettings' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		ExecuteCombatActionUnion ExecuteCombatAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExecuteSearchAction: 'AIExecuteActionTactic' in Casablanca, 'ExecuteActionSettings' in Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		ExecuteSearchActionUnion ExecuteSearchAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Flee: 'AIFleeTactic' in Casablanca, 'FleeSettings' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		FleeUnion Flee
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Follow: 'AIFollowTactic' in Casablanca, 'FollowSettings' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		FollowUnion Follow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gadget: 'AIGadgetTactic' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IAIGadgetTactic? Gadget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hide: 'AIHideTactic' in Casablanca, 'HideSettings' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		HideUnion Hide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatInvestigate: 'AIInvestigateTactic' in Casablanca, 'InvestigateSettings' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		CombatInvestigateUnion CombatInvestigate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatSearchArea: 'AIInvestigateTactic' in Casablanca, 'InvestigateSettings' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		CombatSearchAreaUnion CombatSearchArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Investigate: 'AIInvestigateTactic' in Casablanca, 'InvestigateSettings' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		InvestigateUnion Investigate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeCharge: 'AIMeleeChargeTactic' in Casablanca, 'MeleeChargeSettings' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		MeleeChargeUnion MeleeCharge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SearchArea: 'AIInvestigateTactic' in Casablanca, 'InvestigateSettings' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		SearchAreaUnion SearchArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shelter: 'AIShelterTactic' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IAIShelterTactic? Shelter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vehicle: 'AIVehicleTactic' in Casablanca, 'VehicleSettings' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		VehicleUnion Vehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadMovement: 'SquadMovementSettings' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ISquadMovementSettings? SquadMovement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadEngageSettings: 'SquadEngageSettings' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ISquadEngageSettings? SquadEngageSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadItemSupportSettings: 'SquadItemSupportSettings' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		ISquadItemSupportSettings? SquadItemSupportSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RepositionFire: 'RepositionFireSettings' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IRepositionFireSettings? RepositionFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SideStepFire: 'SideStepFireSettings' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		ISideStepFireSettings? SideStepFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefendAreaSettings: 'DefendAreaSettings' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IDefendAreaSettings? DefendAreaSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrowGrenadeSettings: 'ThrowGrenadeSettings' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IThrowGrenadeSettings? ThrowGrenadeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackOutSettings: 'BackOutSettings' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IBackOutSettings? BackOutSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngageSettings: 'EngageSettings' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Havana, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { DistanceToTarget: 40.0, SuppressionValue: 0.15 } in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IEngageSettings EngageSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreCombatSettings: 'PreCombatSettings' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { OverrideAlertTime: -1.0, AggressivePointOfInterest: true } in Havana.<br/>
		/// </remarks>
		IPreCombatSettings PreCombatSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Berserk: 'BerserkSettings' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IBerserkSettings? Berserk
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloseRangeAttack: 'CloseRangeAttackSettings' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		ICloseRangeAttackSettings? CloseRangeAttack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GoToAttackPoint: 'GoToAttackPointSettings' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IGoToAttackPointSettings? GoToAttackPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GoToTarget: 'GoToTargetSettings' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IGoToTargetSettings? GoToTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryThreats: 'SecondaryThreatSettings' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		ISecondaryThreatSettings? SecondaryThreats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
