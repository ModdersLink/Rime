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

/// <summary>MultipleTargetPainterWeaponData, in Venice, Warsaw.</summary>
public interface IMultipleTargetPainterWeaponData : IWeaponData
{
	/// <summary>In Venice, Warsaw.</summary>
	float Angle { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Range { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	SpottingType SpottingBehavior { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TimeObjectIsPainted { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TimeObjectIsSpotted { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UseLaserPainting { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UseSpotting { get; set; }
}
