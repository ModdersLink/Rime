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

/// <summary>PitchModifier, in Havana, Venice, Warsaw.</summary>
public interface IPitchModifier : IEbxSerializable
{
	Vec3 Offset { get; set; }
	float PitchAngle { get; set; }
	float PitchVal { get; set; }
}
