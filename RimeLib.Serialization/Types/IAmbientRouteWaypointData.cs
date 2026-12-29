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
	/// AmbientRouteWaypointData, declared in Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface IAmbientRouteWaypointData :
		IWaypointData
	{
		/// <remarks>
		/// WaypointSpatialFeature: 'Int32' in Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Morrison.<br/>
		/// Default: -1 in Contact, DAI, Morrison.<br/>
		/// </remarks>
		int WaypointSpatialFeature
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
