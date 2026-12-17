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

/// <summary>SoldierDetonationData, in Havana, Venice, Warsaw.</summary>
public interface ISoldierDetonationData : IEbxSerializable
{
	float Angle { get; set; }
	bool HasSoldierDetonation { get; set; }
	float MinSpeedForActivation { get; set; }
	float Radius { get; set; }
	float SoldierDetonationActivationDelay { get; set; }
	bool UseAngle { get; set; }
}
