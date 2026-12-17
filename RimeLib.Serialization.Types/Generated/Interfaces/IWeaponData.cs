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

/// <summary>WeaponData, in Havana, Venice, Warsaw.</summary>
public interface IWeaponData : IToolData
{
	/// <summary>In Havana.</summary>
	bool CoverPeekAllowed { get; set; }
	bool ShowLaserPaintedVehicles { get; set; }
	/// <summary>In Havana.</summary>
	float WeaponUndeployTime { get; set; }
}
