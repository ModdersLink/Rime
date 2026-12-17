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

/// <summary>CoverQuerySpatialWithinWeaponRange, in Havana, Warsaw.</summary>
public interface ICoverQuerySpatialWithinWeaponRange : ICoverQuerySpatialBase
{
	/// <summary>In Havana, Warsaw.</summary>
	float AngleTolerance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HeightTolerance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CoverQueryPosition Target { get; set; }
}
