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

/// <summary>AnimationTurretRotationComponentData, in Havana, Venice, Warsaw.</summary>
public interface IAnimationTurretRotationComponentData : IComponentData
{
	bool OutputWorldTransform { get; set; }
	List<ITurretRotationInfo> Rotations { get; set; }
	int SoldierBaseIndex { get; set; }
	bool UseVehicleWorldTransform { get; set; }
}
