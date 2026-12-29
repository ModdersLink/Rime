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
	/// SimpleAreaTriggerEntityData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface ISimpleAreaTriggerEntityData :
		IAreaTriggerEntityData
	{
		/// <remarks>
		/// GeometryScale: 'Vec3' in NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in NFS12.<br/>
		/// </remarks>
		IVec3 GeometryScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GeometryType: 'SimpleAreaTriggerGeometryType' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		SimpleAreaTriggerGeometryType GeometryType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
