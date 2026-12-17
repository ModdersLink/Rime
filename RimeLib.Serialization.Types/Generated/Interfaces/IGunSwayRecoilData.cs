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

/// <summary>GunSwayRecoilData, in Havana, Venice, Warsaw.</summary>
public interface IGunSwayRecoilData : IEbxSerializable
{
	float HorizontalRecoilAmplitudeIncPerShotMax { get; set; }
	float HorizontalRecoilAmplitudeIncPerShotMin { get; set; }
	float HorizontalRecoilAmplitudeMax { get; set; }
	float RecoilAmplitudeDecreaseFactor { get; set; }
	float RecoilAmplitudeIncPerShot { get; set; }
	float RecoilAmplitudeMax { get; set; }
}
