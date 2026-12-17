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

/// <summary>BomberWeaponData, in Warsaw.</summary>
public interface IBomberWeaponData : ILockingWeaponData
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IPrefabBlueprint> MapMarkerPrefabBlueprint { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxPitchAngle { get; set; }
	/// <summary>In Warsaw.</summary>
	float MinPitchAngle { get; set; }
}
