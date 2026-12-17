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

/// <summary>UIAltitudeMeterWidgetData, in Havana, Warsaw.</summary>
public interface IUIAltitudeMeterWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	string AltitudeBarBackgroundTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string AltitudeBarTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ClimbRateFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ClimbRateOffsetX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ClimbRateTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint MaxAltitude { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ShowClimbRate { get; set; }
}
