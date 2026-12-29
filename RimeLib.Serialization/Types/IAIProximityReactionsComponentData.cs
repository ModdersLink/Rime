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
	/// AIProximityReactionsComponentData, declared in Casablanca, Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IAIProximityReactionsComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <remarks>
		/// Binding: 'AIProximityReactionsBinding' in Casablanca, Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Incom, Walrus, none in Havana, MOHW, PVZGW1, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { IsPanicking: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimUpAndDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FocusAimScale: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FocusAiming: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableProceduralHeadAim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KillFromAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PlayerAnimationKill: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AISuppressed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LookAtHuman: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetYawRad: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetYawWorldRad: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetPitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HasWantedPrecision: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetVisible: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsTargetingDummyTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WantedAimTargetVisible: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetSpotted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CruiseSpeedLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DrasticAimYawChange: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAttack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AlertedPositionYawRad: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AlertedPositionWorldYawRad: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitByVehicle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitByVehicleNonLethal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Evading: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SustainedFireSpinUp: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CurrentTargetIsHuman: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SquadLeaderMoveOrderGiven: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SquadLeaderMoveOrderWorldAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SquadLeaderMoveOrderRelativeAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WasEverAlerted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, { AIReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIExplosionReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIExplosionForce: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIStunReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIStunReactionRandomFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIReactionDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsPanicking: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireNearby: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimUpAndDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FocusAimScale: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FocusAiming: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableProceduralHeadAim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KillFromAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PlayerAnimationKill: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PlayerInitiatedRagdoll: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AISuppressed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanAwareness: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanIsClose: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanTargetYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LookAtHuman: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RetriggerIdle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HasWantedPrecision: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetVisible: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetSpotted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CruiseSpeedLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsInGas: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HasSeenFlashbang: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TensionTimeReact: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TensionTimeTargetAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Investigate: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InvestigateReact: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InvestigateSpamCount: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ThrowGrenade: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ThrowGrenadeTargetAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InvestigateTargetAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InvestigateTargetLocalAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FreezeTargetAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FreezeTargetLocalAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Freeze: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FreezeVariant: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FreezeSuspicion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FreezeScaredReact: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Surprised: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InvestigateSource: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DrawSecondary: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Dodge: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DodgeStyle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DodgeFacingAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DrasticAimYawChange: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, { AIReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIExplosionReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIExplosionForce: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIStunReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIStunReactionRandomFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIReactionOnTheSpot: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIReactionDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsPanicking: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireNearby: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimUpAndDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FocusAimScale: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FocusAiming: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableProceduralHeadAim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KillFromAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PlayerAnimationKill: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PlayerInitiatedRagdoll: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AISuppressed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanAwareness: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AlertedOnSpot: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanIsClose: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanTargetYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanTargetYawWorldRad: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LookAtHuman: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanYawRad: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanPitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RetriggerIdle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HasWantedPrecision: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetVisible: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WantedAimTargetVisible: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetSpotted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CruiseSpeedLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DrasticAimYawChange: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAttack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForwardDistanceToObstacle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InvestigateState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NewInvestigationStarted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsInvestigating: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsSearching: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InvestigateTriggerType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InvestigateType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InvestigateReact: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AlertedPositionYawRad: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SustainedFireSpinUp: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PlayerIsCurrentTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAllowFire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAltFireFromAnt: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus, { AIReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIExplosionReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIExplosionForce: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIStunReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIStunReactionRandomFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIReactionDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsPanicking: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireNearby: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimUpAndDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FocusAimScale: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FocusAiming: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableProceduralHeadAim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KillFromAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PlayerAnimationKill: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PlayerInitiatedRagdoll: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AISuppressed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanAwareness: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanIsClose: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanTargetYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LookAtHuman: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RetriggerIdle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HasWantedPrecision: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetVisible: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetSpotted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CruiseSpeedLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DrasticAimYawChange: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW1, Warsaw, { AIReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIExplosionReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIExplosionForce: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIStunReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIStunReactionRandomFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIReactionOnTheSpot: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIReactionDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsPanicking: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireNearby: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimUpAndDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FocusAimScale: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FocusAiming: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableProceduralHeadAim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KillFromAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PlayerAnimationKill: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PlayerInitiatedRagdoll: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AISuppressed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanAwareness: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanIsClose: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanTargetYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanTargetYawWorldRad: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LookAtHuman: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanYawRad: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanPitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RetriggerIdle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HasWantedPrecision: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetVisible: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WantedAimTargetVisible: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetSpotted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CruiseSpeedLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DrasticAimYawChange: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAttack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InvestigateState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NewInvestigationStarted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AlertedPositionYawRad: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitByVehicle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HitByVehicleNonLethal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Evading: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SustainedFireSpinUp: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PlayerIsCurrentTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Tunguska, { AIReaction: { AssetId: -1 }, AIExplosionReaction: { AssetId: -1 }, AIExplosionForce: { AssetId: -1 }, AIStunReaction: { AssetId: -1 }, AIStunReactionRandomFactor: { AssetId: -1 }, AIReactionDirection: { AssetId: -1 }, FireNearby: { AssetId: -1 }, AimUpAndDown: { AssetId: -1 }, FocusAimScale: { AssetId: -1 }, FocusAiming: { AssetId: -1 }, EnableProceduralHeadAim: { AssetId: -1 }, KillFromAnimation: { AssetId: -1 }, PlayerAnimationKill: { AssetId: -1 }, PlayerInitiatedRagdoll: { AssetId: -1 } } in Venice, { AIReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIExplosionReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIExplosionForce: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIStunReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIStunReactionRandomFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIReactionOnTheSpot: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIReactionDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsPanicking: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireNearby: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimUpAndDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FocusAimScale: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FocusAiming: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableProceduralHeadAim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, KillFromAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PlayerAnimationKill: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PlayerInitiatedRagdoll: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AISuppressed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanAwareness: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanIsClose: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanTargetYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HumanTargetYawWorldRad: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LookAtHuman: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RetriggerIdle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HasWantedPrecision: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetVisible: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetSpotted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CruiseSpeedLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DrasticAimYawChange: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAttack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Whiteshark.<br/>
		/// </remarks>
		IAIProximityReactionsBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvestigateBinding: 'AIInvestigateBinding' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { HasInvestigateTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InvestigateTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InvestigateTargetYawRad: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InvestigateTargetWorldYawRad: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InvestigateState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NewInvestigationStarted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TriggerInvestigateEndTurn: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StationaryInvestigateEndAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca.<br/>
		/// </remarks>
		IAIInvestigateBinding InvestigateBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurpriseBinding: 'AISurpriseBinding' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { IsSurprised: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SurprisePos: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SurpriseYawRad: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SurpriseYawWorldRad: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca.<br/>
		/// </remarks>
		IAISurpriseBinding SurpriseBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactionBinding: 'AIReactionBinding' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AIReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIExplosionReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIExplosionForce: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIStunReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIStunReactionRandomFactor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIReactionOnTheSpot: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIReactionDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FireNearby: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca.<br/>
		/// </remarks>
		IAIReactionBinding ReactionBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneAlignBinding: 'AIBoneAlignBinding' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { BoneAlignTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca.<br/>
		/// </remarks>
		IAIBoneAlignBinding BoneAlignBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterStateBindings: 'CharacterStateBinding' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { HitByVehicle: null } in Casablanca.<br/>
		/// </remarks>
		ICharacterStateBinding CharacterStateBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneAlignSettings: 'BoneAlignSettings' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { AlignBone: 0, IdleAlignTargetDistance: 10.0, MinimumBoneAlignDistance: 2.0 } in Casablanca.<br/>
		/// </remarks>
		IBoneAlignSettings BoneAlignSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckNavmeshLength: 'Float32' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 1.5 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float CheckNavmeshLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinExplosionImpulseForce: 'Float32' in Casablanca, Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 10.0 in Casablanca, Havana, Incom, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MinExplosionImpulseForce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxExplosionLookDistance: 'Float32' in Casablanca, Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 100.0 in Casablanca, Havana, Incom, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MaxExplosionLookDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireReactionDistance: 'Float32' in Casablanca, Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 5.0 in Casablanca, Havana, Incom, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float FireReactionDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrasticAimYawAmount: 'Float32' in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 50.0 in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float DrasticAimYawAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HumanPlayerProximityOcclusionRadius: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.5 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float HumanPlayerProximityOcclusionRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAtHumanTiming: 'LookAtHuman[]' in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<ILookAtHuman> LookAtHumanTiming
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckNavmeshInReactionDirection: 'Boolean' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool CheckNavmeshInReactionDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldUseHumanPlayerProximityOcclusion: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: true in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool ShouldUseHumanPlayerProximityOcclusion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableImpulseReactions: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool EnableImpulseReactions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableFriendlyVehicleKills: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool EnableFriendlyVehicleKills
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasAvailableBayonet: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool HasAvailableBayonet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinSecondaryDrawDelayTime: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.25 in Havana.<br/>
		/// </remarks>
		float MinSecondaryDrawDelayTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSecondaryDrawDelayTime: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.25 in Havana.<br/>
		/// </remarks>
		float MaxSecondaryDrawDelayTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLocalPlayer: 'Boolean' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		bool UseLocalPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Incom, MOHW, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: true in Havana, Incom, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckAlertedReactionOnSpotRadius: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 1.55 in Incom, Walrus.<br/>
		/// </remarks>
		float CheckAlertedReactionOnSpotRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckMeleeForwardNavmeshLength: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 1.0 in Incom, Walrus.<br/>
		/// </remarks>
		float CheckMeleeForwardNavmeshLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationTimeScaleOverride: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: -1.0 in Incom, Walrus.<br/>
		/// </remarks>
		float AnimationTimeScaleOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowImpulseReactionDuringScenarioWaypoint: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool AllowImpulseReactionDuringScenarioWaypoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProbabilityOfExplosiveHitReaction: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float ProbabilityOfExplosiveHitReaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
