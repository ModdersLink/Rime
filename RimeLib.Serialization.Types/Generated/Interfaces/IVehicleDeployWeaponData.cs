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

/// <summary>VehicleDeployWeaponData, in Havana, Venice, Warsaw.</summary>
public interface IVehicleDeployWeaponData : IWeaponData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowMultipleDeployedVehicles { get; set; }
	bool CanRemoteEnterVehicle { get; set; }
	bool CheckClearSky { get; set; }
	float DeployAreaGroundFlatness { get; set; }
	float DeployAreaGroundRayLength { get; set; }
	float DeployAreaRadius { get; set; }
	/// <summary>In Havana.</summary>
	bool DeployAtFeet { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DestroyVehicleWhenWeaponIsDestroyed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsAllowedToPickupDeployedVehicle { get; set; }
	CtrRef<IObjectBlueprint> PreviewObject { get; set; }
	bool UsePreview { get; set; }
}
