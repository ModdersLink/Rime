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

/// <summary>FiringDispersionData, in Havana, Venice, Warsaw.</summary>
public interface IFiringDispersionData : IEbxSerializable
{
	float DecreasePerSecond { get; set; }
	float IncreasePerShot { get; set; }
	float MaxAngle { get; set; }
	float MinAngle { get; set; }
}
