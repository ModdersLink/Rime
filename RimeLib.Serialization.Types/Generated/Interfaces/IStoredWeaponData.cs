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

/// <summary>StoredWeaponData, in Havana, Warsaw.</summary>
public interface IStoredWeaponData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	int MagCapacity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MagCount { get; set; }
	/// <summary>In Havana.</summary>
	int SpecialWeaponFlags { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SuppressionData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SwitchToPrimaryWhenOutOfAmmo { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int WeaponClass { get; set; }
}
