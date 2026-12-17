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

/// <summary>SpecialMoveInterpolatedPoint, in Venice, Warsaw.</summary>
public interface ISpecialMoveInterpolatedPoint : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	float Time { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 Value { get; set; }
}
