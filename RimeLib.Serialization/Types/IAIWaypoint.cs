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
	/// AIWaypoint, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Pamplona.<br/>
	/// </remarks>
	public interface IAIWaypoint
	{
		/// <remarks>
		/// Position: 'Vec3' in Pamplona.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Pamplona.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Pamplona.<br/>
		/// </remarks>
		IVec3 Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredSpeed: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0.0 in Pamplona.<br/>
		/// </remarks>
		float DesiredSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0.0 in Pamplona.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIWaypointGUID: 'AIWaypointGUID' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { GUID: -1 } in Pamplona.<br/>
		/// </remarks>
		IAIWaypointGUID AIWaypointGUID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
