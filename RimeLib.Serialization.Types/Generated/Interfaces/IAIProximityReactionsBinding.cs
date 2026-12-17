///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>AIProximityReactionsBinding, in Havana, Venice, Warsaw.</summary>
public interface IAIProximityReactionsBinding : IEbxSerializable
{
	IAntRef AIExplosionForce { get; set; }
	IAntRef AIExplosionReaction { get; set; }
	IAntRef AIReaction { get; set; }
	IAntRef AIReactionDirection { get; set; }
	IAntRef AIStunReaction { get; set; }
	IAntRef AIStunReactionRandomFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef AISuppressed { get; set; }
	IAntRef AimUpAndDown { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef CruiseSpeedLevel { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef Dodge { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef DodgeFacingAngle { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef DodgeStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef DrasticAimYawChange { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef DrawSecondary { get; set; }
	IAntRef EnableProceduralHeadAim { get; set; }
	IAntRef FireNearby { get; set; }
	IAntRef FocusAimScale { get; set; }
	IAntRef FocusAiming { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef Freeze { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef FreezeScaredReact { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef FreezeSuspicion { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef FreezeTargetAngle { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef FreezeTargetLocalAngle { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef FreezeVariant { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef HasSeenFlashbang { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef HasWantedPrecision { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef HumanAwareness { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef HumanIsClose { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef HumanTargetYaw { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef Investigate { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef InvestigateReact { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef InvestigateSource { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef InvestigateSpamCount { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef InvestigateTargetAngle { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef InvestigateTargetLocalAngle { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef IsInGas { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef IsPanicking { get; set; }
	IAntRef KillFromAnimation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef LookAtHuman { get; set; }
	IAntRef PlayerAnimationKill { get; set; }
	IAntRef PlayerInitiatedRagdoll { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef RetriggerIdle { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef Surprised { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef TargetDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef TargetSpotted { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef TargetVisible { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef TensionTimeReact { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef TensionTimeTargetAngle { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef ThrowGrenade { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef ThrowGrenadeTargetAngle { get; set; }
}
