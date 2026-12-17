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

/// <summary>AILocoVaultTaskData, in Havana, Venice, Warsaw.</summary>
public interface IAILocoVaultTaskData : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	LinearTransform ConnectJointTransform { get; set; }
	float DistanceAfterVault { get; set; }
	float DistanceBeforeVault { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 EndPointWorldOffset { get; set; }
	float HeightAfterVault { get; set; }
	float HeightBeforeVault { get; set; }
	/// <summary>In Havana.</summary>
	float HeightOfVaultableObject { get; set; }
	float LengthOfVaultableObject { get; set; }
	Vec3 StartPoint { get; set; }
	bool UseClientPosition { get; set; }
	/// <summary>In Havana.</summary>
	bool UseConnectJointTransform { get; set; }
	WaypointVaultType VaultType { get; set; }
	/// <summary>In Havana.</summary>
	float WaitForContinueTime { get; set; }
	float WorldAngle { get; set; }
}
