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

/// <summary>MortarStrikeWeaponData, in Venice, Warsaw.</summary>
public interface IMortarStrikeWeaponData : IWeaponData
{
	/// <summary>In Venice, Warsaw.</summary>
	float HoldingTolerance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MaxRandomSpawnHeight { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MaxStrikeDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float StrikeRadius { get; set; }
}
