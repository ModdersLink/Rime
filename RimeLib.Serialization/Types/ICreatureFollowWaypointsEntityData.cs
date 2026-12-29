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
	/// CreatureFollowWaypointsEntityData, declared in Incom, Pamplona, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Pamplona, Walrus.<br/>
	/// </remarks>
	public interface ICreatureFollowWaypointsEntityData :
		ICreatureFollowWaypointSegmentEntityData,
		INavigationInterfaceData
	{
		/// <remarks>
		/// TypeOfRoute: 'RouteType' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0 in Pamplona.<br/>
		/// </remarks>
		new RouteType TypeOfRoute
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsReversable: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: false in Pamplona.<br/>
		/// </remarks>
		new bool IsReversable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
