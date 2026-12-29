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
	/// PatrolOrderEntityData, declared in Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Venice.<br/>
	/// </remarks>
	public interface IPatrolOrderEntityData :
		IBFOrderEntityData
	{
		/// <remarks>
		/// TypeOfRoute: 'RouteType' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// Default: 0 in Venice.<br/>
		/// </remarks>
		RouteType TypeOfRoute
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatMode: 'CombatPatrolMode' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// Default: 1 in Venice.<br/>
		/// </remarks>
		CombatPatrolMode CombatMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartingWaypoint: 'WaypointData' in Venice.<br/>
		/// Flags: none in Venice.<br/>
		/// </remarks>
		IWaypointData? StartingWaypoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartAtGeometricallyClosestWaypoint: 'Boolean' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: false in Venice.<br/>
		/// </remarks>
		bool StartAtGeometricallyClosestWaypoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsePathFinding: 'Boolean' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: true in Venice.<br/>
		/// </remarks>
		bool UsePathFinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
