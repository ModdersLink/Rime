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

/// <summary>UISoldierAppearanceDescription, in Havana, Warsaw.</summary>
public interface IUISoldierAppearanceDescription : IUIItemDescription
{
	/// <summary>In Warsaw, Havana.</summary>
	string Category { get; set; }
	/// <summary>In Warsaw, Havana.</summary>
	string Description { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool HiddenInProgression { get; set; }
	/// <summary>In Warsaw.</summary>
	bool HideIfNotUnlocked { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	UIHudIcon HudIcon { get; set; }
	/// <summary>In Warsaw, Havana.</summary>
	string IconTexturePath { get; set; }
	/// <summary>In Havana.</summary>
	bool MPOnly { get; set; }
	/// <summary>In Warsaw, Havana.</summary>
	string Name { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool NotExplicitelySelectable { get; set; }
	/// <summary>In Havana.</summary>
	bool PreorderItem { get; set; }
	/// <summary>In Warsaw, Havana.</summary>
	RarenessLevel RarenessLevel { get; set; }
	/// <summary>In Warsaw.</summary>
	List<string> RequiredLicensesToShow { get; set; }
	/// <summary>In Warsaw, Havana.</summary>
	string TexturePath { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string UnlockName { get; set; }
	/// <summary>In Warsaw, Havana.</summary>
	string UnlockTexturePath { get; set; }
}
