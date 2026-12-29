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
	/// NFSRoadProfileMarkerData, declared in Genesis, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface INFSRoadProfileMarkerData :
		INFSRoadMarkerData
	{
		/// <remarks>
		/// Profile: 'NFSRoadProfileData' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		INFSRoadProfileData? Profile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorMap: 'NFSRoadProfileColorMapData' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// Default: { R: null, G: null, B: null, A: null } in Genesis, Jupiter.<br/>
		/// </remarks>
		INFSRoadProfileColorMapData ColorMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
