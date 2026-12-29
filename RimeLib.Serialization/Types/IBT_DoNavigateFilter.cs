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
	/// BT_DoNavigateFilter, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IBT_DoNavigateFilter :
		IBTTaskFunc
	{
		/// <remarks>
		/// Filter: 'NavLaneFilter' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { LaneDirection: 1, Road: false, Verge: false, Traffic: true, Parking: false, Barrier: false, Shoulder: false, Sidewalk: false, DriveThru: false, MedianFlat: false, MedianRaised: false, Curb: false } in NFS12.<br/>
		/// </remarks>
		INavLaneFilter Filter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
