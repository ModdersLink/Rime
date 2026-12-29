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
	/// NFSRoadLocatorPathPoint, declared in Havana, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Havana, Jupiter, ValueType in NFS12.<br/>
	/// </remarks>
	public interface INFSRoadLocatorPathPoint
	{
		/// <remarks>
		/// Position: 'Vec3' in Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana, Jupiter, NFS12.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		IVec3 Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Direction: 'ERoadLocatorDirection' in Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Jupiter, none in NFS12.<br/>
		/// Default: 0 in Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		ERoadLocatorDirection Direction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AiSegmentId: 'Int32' in Havana, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Jupiter, NFS12.<br/>
		/// Default: -1 in Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		int AiSegmentId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
