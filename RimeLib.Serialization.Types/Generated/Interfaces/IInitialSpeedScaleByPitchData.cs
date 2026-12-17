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

/// <summary>InitialSpeedScaleByPitchData, in Havana, Warsaw.</summary>
public interface IInitialSpeedScaleByPitchData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 InitialSpeedScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Pitch { get; set; }
}
