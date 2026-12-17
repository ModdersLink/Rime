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

/// <summary>UIWeaponAccessoryDescription, in Havana, Venice, Warsaw.</summary>
public interface IUIWeaponAccessoryDescription : IUIItemDescription
{
	string Category { get; set; }
	bool CoreAccessory { get; set; }
	string Description { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 GunBenchReticleGuideWidgetOffset { get; set; }
	/// <summary>In Havana.</summary>
	Vec2 GunBenchReticleOffsetScale { get; set; }
	bool HiddenInProgression { get; set; }
	string IconTexturePath { get; set; }
	/// <summary>In Havana.</summary>
	bool MPOnly { get; set; }
	/// <summary>In Venice.</summary>
	string MiscTexturePath { get; set; }
	string Name { get; set; }
	/// <summary>In Havana.</summary>
	bool PreorderItem { get; set; }
	/// <summary>In Warsaw, Havana.</summary>
	RarenessLevel RarenessLevel { get; set; }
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
	string UnlockTexturePath { get; set; }
}
