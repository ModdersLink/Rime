///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// GeographicalData, declared in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IGeographicalData :
		IDataContainer
	{
		/// <remarks>
		/// Latitude: 'UIGeoLatitude' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in DAI, Havana, PVZGW1, Tunguska, Warsaw, none in Venice.<br/>
		/// Default: { Degrees: 0, Minuites: 0, Seconds: 0 } in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw, { Degrees: 0, Minutes: 0, Seconds: 0 } in DAI.<br/>
		/// </remarks>
		IUIGeoLatitude Latitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Longitude: 'UIGeoLongitude' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in DAI, Havana, PVZGW1, Tunguska, Warsaw, none in Venice.<br/>
		/// Default: { Degrees: 0, Minuites: 0, Seconds: 0 } in Casablanca, Havana, PVZGW1, Tunguska, Venice, Warsaw, { Degrees: 0, Minutes: 0, Seconds: 0 } in DAI.<br/>
		/// </remarks>
		IUIGeoLongitude Longitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SeaLevelOffset: 'Float32' in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, DAI, Havana, PVZGW1, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float SeaLevelOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
