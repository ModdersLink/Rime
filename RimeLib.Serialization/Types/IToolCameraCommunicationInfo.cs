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
	/// ToolCameraCommunicationInfo, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IToolCameraCommunicationInfo :
		IAsset
	{
		/// <remarks>
		/// Position: 'Vec3' in NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12.<br/>
		/// Default: { x: 0.0, y: 1.0, z: 0.0 } in NFS12.<br/>
		/// </remarks>
		IVec3 Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Target: 'Vec3' in NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12.<br/>
		/// Default: { x: 0.0, y: 1.0, z: 0.0 } in NFS12.<br/>
		/// </remarks>
		IVec3 Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Fov: 'Float32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 50.0 in NFS12.<br/>
		/// </remarks>
		float Fov
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
