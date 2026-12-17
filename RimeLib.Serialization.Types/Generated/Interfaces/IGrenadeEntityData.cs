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

/// <summary>GrenadeEntityData, in Havana, Venice, Warsaw.</summary>
public interface IGrenadeEntityData : IMeshProjectileEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float CollisionDamage { get; set; }
	float CollisionSpeedMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceProxyConvergence { get; set; }
	float Gravity { get; set; }
	GrenadeType GrenadeType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string HudIndicatorIcon { get; set; }
	float MinBounceSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ProxyConvergenceDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ProxyConvergenceDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ProxyConvergenceInstantOnAttach { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ShowHudIndicator { get; set; }
	/// <summary>In Havana.</summary>
	bool TimeOutOnTeleport { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UseGrenadeCollisionMessage { get; set; }
}
