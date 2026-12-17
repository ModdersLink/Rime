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

/// <summary>AnimatedDriverEntityData, in Havana, Venice, Warsaw.</summary>
public interface IAnimatedDriverEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	bool DelayAnimationWheelTransform { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	LinearTransform InputTransform { get; set; }
	float MovementStateStandThreshold { get; set; }
	INormalizeSettings Pitch { get; set; }
	INormalizeSettings Roll { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
	IAntRef VehicleBoost { get; set; }
	IAntRef VehicleBrake { get; set; }
	/// <summary>In Venice.</summary>
	IAntRef VehicleClutch { get; set; }
	IAntRef VehicleMovementState { get; set; }
	IAntRef VehicleSpeed { get; set; }
	INormalizeSettings Yaw { get; set; }
}
