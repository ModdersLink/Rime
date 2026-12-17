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

/// <summary>GeographicalData, in Venice, Warsaw.</summary>
public interface IGeographicalData : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	IUIGeoLatitude Latitude { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IUIGeoLongitude Longitude { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SeaLevelOffset { get; set; }
}
