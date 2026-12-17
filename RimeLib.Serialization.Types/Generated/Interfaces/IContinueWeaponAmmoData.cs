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

/// <summary>ContinueWeaponAmmoData, in Venice.</summary>
public interface IContinueWeaponAmmoData : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	int MinMags { get; set; }
	/// <summary>In Venice.</summary>
	int WeaponSlot { get; set; }
}
