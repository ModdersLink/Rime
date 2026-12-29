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
	/// AIWaypointExtraTeleport, declared in Incom, Morrison, Pamplona, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Incom, Walrus, Blittable | ValueType in Morrison, Pamplona.<br/>
	/// </remarks>
	public interface IAIWaypointExtraTeleport
	{
		/// <remarks>
		/// Position: 'Vec3' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Incom, Walrus.<br/>
		/// </remarks>
		IVec3 Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Yaw: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float Yaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Teleport: 'Boolean' in Morrison, Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison, Pamplona.<br/>
		/// Default: false in Morrison, Pamplona.<br/>
		/// </remarks>
		bool Teleport
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
