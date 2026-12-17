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

/// <summary>UIDeployZoomWidgetData, in Havana, Warsaw.</summary>
public interface IUIDeployZoomWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	uint ElevationDecimals { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxElevation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinElevation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Suffix { get; set; }
}
