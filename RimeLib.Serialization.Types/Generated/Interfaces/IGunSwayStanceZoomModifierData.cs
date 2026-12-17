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

/// <summary>GunSwayStanceZoomModifierData, in Havana, Venice, Warsaw.</summary>
public interface IGunSwayStanceZoomModifierData : IEbxSerializable
{
	IGunSwayDispersionModData DispersionMod { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FirstShotRecoilMod { get; set; }
	float LagPitchMod { get; set; }
	float LagYawMod { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IGunSwayDispersionModData MovingDispersionMod { get; set; }
	float RecoilAngleMod { get; set; }
	float RecoilMagnitudeMod { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IGunSwayDispersionModData SprintingDispersionMod { get; set; }
}
