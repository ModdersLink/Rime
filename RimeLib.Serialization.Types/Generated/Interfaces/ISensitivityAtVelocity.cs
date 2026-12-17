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

/// <summary>SensitivityAtVelocity, in Havana, Venice, Warsaw.</summary>
public interface ISensitivityAtVelocity : IEbxSerializable
{
	float SteeringSensitivity { get; set; }
	float Velocity { get; set; }
}
