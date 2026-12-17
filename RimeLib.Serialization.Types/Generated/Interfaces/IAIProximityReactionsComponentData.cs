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

/// <summary>AIProximityReactionsComponentData, in Havana, Venice, Warsaw.</summary>
public interface IAIProximityReactionsComponentData : IComponentData
{
	IAIProximityReactionsBinding Binding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DrasticAimYawAmount { get; set; }
	bool Enabled { get; set; }
	float FireReactionDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<ILookAtHuman> LookAtHumanTiming { get; set; }
	float MaxExplosionLookDistance { get; set; }
	/// <summary>In Havana.</summary>
	float MaxSecondaryDrawDelayTime { get; set; }
	float MinExplosionImpulseForce { get; set; }
	/// <summary>In Havana.</summary>
	float MinSecondaryDrawDelayTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseLocalPlayer { get; set; }
}
