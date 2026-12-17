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

/// <summary>UIKitItemDescription, in Havana, Venice, Warsaw.</summary>
public interface IUIKitItemDescription : IUIItemDescription
{
	/// <summary>In Havana.</summary>
	bool AllowCamoBackground { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowCamoColor1 { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowCamoColor2 { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowCamoColor3 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CamoAdaptiveColors { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 CamoBackground { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 CamoColor1 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 CamoColor2 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 CamoColor3 { get; set; }
	string Category { get; set; }
	string Description { get; set; }
	bool HiddenInProgression { get; set; }
	UIHudIcon HudIcon { get; set; }
	string IconTexturePath { get; set; }
	/// <summary>In Havana.</summary>
	bool IsEditable { get; set; }
	/// <summary>In Havana.</summary>
	bool IsMetallic { get; set; }
	/// <summary>In Havana.</summary>
	bool MPOnly { get; set; }
	string Name { get; set; }
	bool NotExplicitelySelectable { get; set; }
	/// <summary>In Havana.</summary>
	bool PreorderItem { get; set; }
	/// <summary>In Warsaw, Havana.</summary>
	RarenessLevel RarenessLevel { get; set; }
	string TexturePath { get; set; }
	string UnlockName { get; set; }
	string UnlockTexturePath { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseCamoShader { get; set; }
}
