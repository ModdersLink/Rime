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

/// <summary>TripwireEntityData, in Warsaw.</summary>
public interface ITripwireEntityData : IGameComponentEntityData
{
	/// <summary>In Warsaw.</summary>
	bool AttachWiresToFriendlyVehicles { get; set; }
	/// <summary>In Warsaw.</summary>
	bool AttachWiresToHostileVehicles { get; set; }
	/// <summary>In Warsaw.</summary>
	bool AttachWiresToNeutralVehicles { get; set; }
	/// <summary>In Warsaw.</summary>
	uint DensityAngle { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ISoundAsset> DeploySoundEffect { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForceTripByFriendlySoldiers { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForceTripByFriendlyVehicles { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxPitch { get; set; }
	/// <summary>In Warsaw.</summary>
	int MaxWireCount { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxYaw { get; set; }
	/// <summary>In Warsaw.</summary>
	float MinPitch { get; set; }
	/// <summary>In Warsaw.</summary>
	float MinYaw { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ISoundAsset> TripSoundEffect { get; set; }
	/// <summary>In Warsaw.</summary>
	float WireDeploySpeed { get; set; }
	/// <summary>In Warsaw.</summary>
	IMaterialDecl WireImpactMaterial { get; set; }
	/// <summary>In Warsaw.</summary>
	float WireMaxLength { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IObjectBlueprint> WireMesh { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 WireMeshScale { get; set; }
	/// <summary>In Warsaw.</summary>
	float WireMin2DLength { get; set; }
	/// <summary>In Warsaw.</summary>
	float WireMinLength { get; set; }
	/// <summary>In Warsaw.</summary>
	float WireMinVerticalOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 WireOriginOffset { get; set; }
}
