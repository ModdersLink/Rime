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

/// <summary>TurretRotationInfo, in Havana, Venice, Warsaw.</summary>
public interface ITurretRotationInfo : IEbxSerializable
{
	RotationChannel Channel { get; set; }
	bool InvertRotation { get; set; }
	float MaxRotation { get; set; }
	float MinRotation { get; set; }
	bool NormalizeRotation { get; set; }
	float PhaseOffset { get; set; }
	RotationAxis RotationAxis { get; set; }
}
