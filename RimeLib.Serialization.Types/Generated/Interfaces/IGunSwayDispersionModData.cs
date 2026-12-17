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

/// <summary>GunSwayDispersionModData, in Havana, Venice, Warsaw.</summary>
public interface IGunSwayDispersionModData : IEbxSerializable
{
	float DecreasePerSecondModifier { get; set; }
	float IncreasePerShotModifier { get; set; }
	float MaxAngleModifier { get; set; }
	float MinAngleModifier { get; set; }
}
