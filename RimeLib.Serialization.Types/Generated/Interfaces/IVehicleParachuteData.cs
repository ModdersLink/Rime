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

/// <summary>VehicleParachuteData, in Venice.</summary>
public interface IVehicleParachuteData : IDataContainer
{
	/// <summary>In Venice.</summary>
	float AngularDeployDamping { get; set; }
	/// <summary>In Venice.</summary>
	float AngularDescentDamping { get; set; }
	/// <summary>In Venice.</summary>
	float DeployInitialDragStart { get; set; }
	/// <summary>In Venice.</summary>
	float DeployPhysicsStart { get; set; }
	/// <summary>In Venice.</summary>
	float DeployTime { get; set; }
	/// <summary>In Venice.</summary>
	float DragCoefficient { get; set; }
	/// <summary>In Venice.</summary>
	float FreefallGravityMultiplier { get; set; }
	/// <summary>In Venice.</summary>
	float InitialDragAngularVelocityPitch { get; set; }
	/// <summary>In Venice.</summary>
	float InitialDragRandomAngularVelocityRollMax { get; set; }
	/// <summary>In Venice.</summary>
	float InitialDragStartVelocityScale { get; set; }
	/// <summary>In Venice.</summary>
	float MaxPitchVelocity { get; set; }
	/// <summary>In Venice.</summary>
	float MaxRollVelocity { get; set; }
	/// <summary>In Venice.</summary>
	float MaxYawVelocity { get; set; }
	/// <summary>In Venice.</summary>
	float RampLength { get; set; }
	/// <summary>In Venice.</summary>
	float TerminalVelocity { get; set; }
	/// <summary>In Venice.</summary>
	float UndeployGroundHeight { get; set; }
}
