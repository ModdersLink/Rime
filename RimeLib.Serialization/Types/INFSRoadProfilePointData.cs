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
	/// NFSRoadProfilePointData, declared in Genesis, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface INFSRoadProfilePointData :
		INFSSplineControlPointData
	{
		/// <remarks>
		/// VergeWeight: 'Float32' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: 0.0 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		float VergeWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VergeHeightMax: 'Float32' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: 10.0 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		float VergeHeightMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VergeHeightMin: 'Float32' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: -10.0 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		float VergeHeightMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LaneData: 'NFSRoadTransitionLaneData' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		INFSRoadTransitionLaneData? LaneData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsBroken: 'Boolean' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: true in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		bool IsBroken
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
