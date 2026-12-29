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
	/// NFSRoadProfileSegmentData, declared in Genesis, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface INFSRoadProfileSegmentData :
		IGameComponentEntityData,
		IGameEntityData
	{
		/// <remarks>
		/// SegmentIndex: 'Int32' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: 0 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		int SegmentIndex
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
	}
}
