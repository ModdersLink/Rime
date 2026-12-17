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

/// <summary>SoldierHealthModuleBinding, in Havana, Venice, Warsaw.</summary>
public interface ISoldierHealthModuleBinding : IEbxSerializable
{
	IAntRef CriticallyHit { get; set; }
	IAntRef Dead { get; set; }
	IAntRef DeathAnimationTriggered { get; set; }
	IAntRef DeathHitDirection { get; set; }
	IAntRef Explosion { get; set; }
	IAntRef ForwardSpeed { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef FreezeNoBadge { get; set; }
	IAntRef HeadShot { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef Health { get; set; }
	IAntRef HitBack { get; set; }
	IAntRef HitFront { get; set; }
	IAntRef HitLeft { get; set; }
	IAntRef HitRight { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef InFreeze { get; set; }
	IAntRef InteractiveManDown { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef InterrogationMode { get; set; }
	IAntRef LeftArmHit { get; set; }
	IAntRef LeftLegHit { get; set; }
	IAntRef OnGround { get; set; }
	IAntRef Pose { get; set; }
	IAntRef RandomAnimationIndex { get; set; }
	IAntRef RandomValue { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef RangedNonLethalReaction { get; set; }
	IAntRef Revived { get; set; }
	IAntRef RightArmHit { get; set; }
	IAntRef RightLegHit { get; set; }
	IAntRef RightSpeed { get; set; }
	IAntRef Sprinting { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef SurvivalistManDown { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef SurvivalistManDownCycle { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef SurvivalistReviveAccepted { get; set; }
}
