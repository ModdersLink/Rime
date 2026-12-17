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

/// <summary>UIVehicleUnlockDescription, in Havana, Venice, Warsaw.</summary>
public interface IUIVehicleUnlockDescription : IUIItemDescription
{
	string Category { get; set; }
	string Description { get; set; }
	bool HiddenInProgression { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool HideIconInHud { get; set; }
	string IconTexturePath { get; set; }
	/// <summary>In Havana.</summary>
	bool MPOnly { get; set; }
	string Name { get; set; }
	bool NotExplicitelySelectable { get; set; }
	/// <summary>In Havana.</summary>
	bool PreorderItem { get; set; }
	/// <summary>In Havana.</summary>
	RarenessLevel RarenessLevel { get; set; }
	string TexturePath { get; set; }
	string UnlockTexturePath { get; set; }
}
