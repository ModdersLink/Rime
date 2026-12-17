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

/// <summary>UIWeaponDescription, in Havana, Venice, Warsaw.</summary>
public interface IUIWeaponDescription : IUIItemDescription
{
	string Ammo { get; set; }
	/// <summary>In Havana.</summary>
	string AmmoExtended { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string AmmoType { get; set; }
	string Category { get; set; }
	string Description { get; set; }
	bool FireModeAuto { get; set; }
	bool FireModeBurst { get; set; }
	bool FireModeSingle { get; set; }
	bool HiddenInProgression { get; set; }
	/// <summary>In Warsaw.</summary>
	bool HideIfNotUnlocked { get; set; }
	string IconTexturePath { get; set; }
	/// <summary>In Havana.</summary>
	bool MPOnly { get; set; }
	string Name { get; set; }
	/// <summary>In Havana.</summary>
	bool PreorderItem { get; set; }
	string Range { get; set; }
	/// <summary>In Warsaw, Havana.</summary>
	RarenessLevel RarenessLevel { get; set; }
	string RateOfFire { get; set; }
	/// <summary>In Warsaw.</summary>
	List<string> RequiredLicensesToShow { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StatAccuracy { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StatDamage { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StatHandling { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StatMobility { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StatRange { get; set; }
	string TexturePath { get; set; }
	string UnlockName { get; set; }
	string UnlockTexturePath { get; set; }
}
