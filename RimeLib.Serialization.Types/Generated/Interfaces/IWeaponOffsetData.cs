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

/// <summary>WeaponOffsetData, in Venice, Warsaw.</summary>
public interface IWeaponOffsetData : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	float WeaponOffsetX { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float WeaponOffsetY { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float WeaponOffsetZ { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float WeaponZoomedOffsetX { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float WeaponZoomedOffsetY { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float WeaponZoomedOffsetZ { get; set; }
}
