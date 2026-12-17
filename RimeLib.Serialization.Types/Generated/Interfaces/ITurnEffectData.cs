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

/// <summary>TurnEffectData, in Havana, Venice, Warsaw.</summary>
public interface ITurnEffectData : IEbxSerializable
{
	float BeginTime { get; set; }
	float EndTime { get; set; }
	float HoldTime { get; set; }
	float MaxPitchAngle { get; set; }
	float MaxRollAngle { get; set; }
	float SafeTime { get; set; }
	float VelocityThreshhold { get; set; }
	float YawVelocityThreshhold { get; set; }
}
