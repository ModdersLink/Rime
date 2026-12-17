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

/// <summary>UIVehicleCompassWidgetData, in Havana, Warsaw.</summary>
public interface IUIVehicleCompassWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	uint DegreesPerTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DisplaySWNE { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIElementFontStyle> FontStyle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FullCircleMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint Intervals { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int LabelsOffsetX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int LabelsOffsetY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int LinesOffsetY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string LinesTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MarkerOffsetY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string MarkerTexture { get; set; }
}
