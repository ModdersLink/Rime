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

/// <summary>WeaponZoomLevelModifier, in Havana, Warsaw.</summary>
public interface IWeaponZoomLevelModifier : IWeaponModifierBase
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IWeaponZoomLevelData> WeaponZoomLevel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IZoomLevelData> ZoomLevel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ZoomLevelIndex { get; set; }
}
