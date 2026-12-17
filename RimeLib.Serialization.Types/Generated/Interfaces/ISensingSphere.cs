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

/// <summary>SensingSphere, in Venice.</summary>
public interface ISensingSphere : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	Vec3 Position { get; set; }
	/// <summary>In Venice.</summary>
	float RadiusSqr { get; set; }
}
