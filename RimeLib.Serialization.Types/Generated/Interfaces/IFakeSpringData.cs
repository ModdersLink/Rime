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

/// <summary>FakeSpringData, in Havana, Venice, Warsaw.</summary>
public interface IFakeSpringData : IFakePhysicsData
{
	float Acceleration { get; set; }
	float Damping { get; set; }
	Vec3 Direction { get; set; }
	float Length { get; set; }
	float ProgressiveExponent { get; set; }
}
