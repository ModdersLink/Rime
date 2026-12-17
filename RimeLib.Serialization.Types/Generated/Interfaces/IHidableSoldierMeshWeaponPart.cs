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

/// <summary>HidableSoldierMeshWeaponPart, in Havana, Venice, Warsaw.</summary>
public interface IHidableSoldierMeshWeaponPart : IEbxSerializable
{
	string BoneName { get; set; }
	bool HideAlways { get; set; }
	bool HideInVehicleEntries { get; set; }
	CtrRef<ISkinnedMeshAsset> WeaponMesh { get; set; }
	CtrRef<IObjectBlueprint> WeaponMeshBlueprint { get; set; }
}
