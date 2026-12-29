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
	/// MapRouteManagerReadableContext, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IMapRouteManagerReadableContext :
		IBindrReadonlyContextData
	{
		/// <remarks>
		/// CustomWaypointRoute: 'RouteData' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { Destination: { x: 0.0, y: 0.0, z: 0.0 }, PoiId: 0, RoutedToPoiType: 0, IsActive: false } in Excalibur.<br/>
		/// </remarks>
		IRouteData CustomWaypointRoute
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
