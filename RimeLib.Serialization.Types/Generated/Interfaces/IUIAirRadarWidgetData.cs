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

/// <summary>UIAirRadarWidgetData, in Havana, Warsaw.</summary>
public interface IUIAirRadarWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	IUIElementColor SweepColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SweepSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string SweepTexture { get; set; }
}
