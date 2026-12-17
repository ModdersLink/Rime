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

/// <summary>AimingConstraintsData, in Havana, Venice, Warsaw.</summary>
public interface IAimingConstraintsData : IEbxSerializable
{
	float MaxPitch { get; set; }
	float MaxYaw { get; set; }
	float MinPitch { get; set; }
	float MinYaw { get; set; }
}
