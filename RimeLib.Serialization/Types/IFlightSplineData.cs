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
	/// FlightSplineData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IFlightSplineData :
		ICustomSplineData
	{
		/// <remarks>
		/// Waypoints: 'SplineWaypoint[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<ISplineWaypoint> Waypoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
