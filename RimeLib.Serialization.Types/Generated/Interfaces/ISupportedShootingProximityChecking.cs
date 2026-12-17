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

/// <summary>SupportedShootingProximityChecking, in Havana, Venice, Warsaw.</summary>
public interface ISupportedShootingProximityChecking : IEbxSerializable
{
	float RayAboveGunHeightOffset { get; set; }
	float RayAboveLength { get; set; }
	float RayBelowGunHeightOffset { get; set; }
	float RayBelowLength { get; set; }
}
