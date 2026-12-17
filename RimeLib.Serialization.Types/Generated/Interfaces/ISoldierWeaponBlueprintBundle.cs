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

/// <summary>SoldierWeaponBlueprintBundle, in Havana, Warsaw.</summary>
public interface ISoldierWeaponBlueprintBundle : IBlueprintBundle, ISharedBundleBaseAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IAntStateAsset> AntStateAssets { get; set; }
}
