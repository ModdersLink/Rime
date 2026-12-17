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

/// <summary>VehicleProjectileEntityData, in Havana, Venice, Warsaw.</summary>
public interface IVehicleProjectileEntityData : IProjectileEntityData
{
	bool AlignWithGround { get; set; }
	float AlignWithGroundRayLength { get; set; }
	bool AutoEnter { get; set; }
	bool CheckGroundWhenSpawned { get; set; }
	bool DeployInsideNeutralCombatAreaOnly { get; set; }
	float EnterDelay { get; set; }
	float NoVehicleCollisionTime { get; set; }
	CtrRef<IVehicleBlueprint> Vehicle { get; set; }
}
