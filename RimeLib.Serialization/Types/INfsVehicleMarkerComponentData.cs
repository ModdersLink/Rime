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
	/// NfsVehicleMarkerComponentData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface INfsVehicleMarkerComponentData :
		IComponentData
	{
		/// <remarks>
		/// MarkerSet: 'NfsVehicleMarkerSet' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		INfsVehicleMarkerSet? MarkerSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarkerTransforms: 'NfsVehicleMarkerTransform[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<INfsVehicleMarkerTransform?> MarkerTransforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableMarkers: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: true in NFS12.<br/>
		/// </remarks>
		bool EnableMarkers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
