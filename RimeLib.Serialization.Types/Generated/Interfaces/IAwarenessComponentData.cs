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

/// <summary>AwarenessComponentData, in Havana, Warsaw.</summary>
public interface IAwarenessComponentData : IGameComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	IAwarenessComponentBinding Binding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	GameplayBones DamageInflictorTargetBone { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DamageInflictorTargetDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool HasOwnTarget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LookAtSlerpSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxIgnoreSoldierDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxLookatSoldierDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinIgnoreSoldierDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinLookatSoldierDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	GameplayBones OwnTargetBone { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OwnTargetRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	GameplayBones ReferenceJoint { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VehicleDirectionConeAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VehicleReactRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VehicleReactionDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VehicleSpeedThreshold { get; set; }
}
