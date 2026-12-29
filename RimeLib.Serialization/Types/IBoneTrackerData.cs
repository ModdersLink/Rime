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
	/// BoneTrackerData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IBoneTrackerData :
		IGameEntityData
	{
		/// <remarks>
		/// Offset: 'LinearTransform' in NFS12.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in NFS12.<br/>
		/// </remarks>
		ILinearTransform Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneName: 'CString' in NFS12.<br/>
		/// Flags: LayoutImmutable in NFS12.<br/>
		/// Default: "" in NFS12.<br/>
		/// </remarks>
		string BoneName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackingType: 'TrackingType' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		TrackingType TrackingType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Autostart: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		bool Autostart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
