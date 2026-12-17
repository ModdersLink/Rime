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

/// <summary>SpawnScreenWeaponData, in Venice.</summary>
public interface ISpawnScreenWeaponData : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	CtrRef<ITextureAsset> Texture { get; set; }
	/// <summary>In Venice.</summary>
	string WeaponName { get; set; }
}
