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
	/// AmbientLocationProxyBaseData, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IAmbientLocationProxyBaseData :
		ISpatialEntityData
	{
		/// <summary>
		/// The type of AmbientLocationProxyBaseData.RouteType, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Contact.<br/>
		/// RouteType: 'RouteType' from Morrison.<br/>
		/// </remarks>
		public union RouteTypeUnion(int, RouteType);

		/// <remarks>
		/// RouteType: 'Int32' in Contact, 'RouteType' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// </remarks>
		RouteTypeUnion RouteType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSimultaneous: 'Int32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// </remarks>
		int MaxSimultaneous
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetBackDistance: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// </remarks>
		float SetBackDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowedStopDistance: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// </remarks>
		float AllowedStopDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartAtGeometricallyClosestWaypoint: 'Boolean' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// </remarks>
		bool StartAtGeometricallyClosestWaypoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
