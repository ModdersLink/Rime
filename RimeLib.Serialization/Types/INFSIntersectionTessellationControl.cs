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
	/// NFSIntersectionTessellationControl, declared in Genesis, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface INFSIntersectionTessellationControl :
		INFSRoadTessellationControl
	{
		/// <remarks>
		/// RoadSeparationDistance: 'Float32' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: 0.002 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		float RoadSeparationDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullIntersectionTriangles: 'Boolean' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: false in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		bool CullIntersectionTriangles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
