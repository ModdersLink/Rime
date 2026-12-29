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
	/// NFSRoadTextureModifierLaneData, declared in Genesis, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface INFSRoadTextureModifierLaneData :
		INFSRoadProfileSegmentData
	{
		/// <remarks>
		/// LanePivot: 'EProfilePivot' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, none in NFS12.<br/>
		/// Default: 1 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		EProfilePivot LanePivot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideType: 'ELaneOverrideType' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, none in NFS12.<br/>
		/// Default: 1 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		ELaneOverrideType OverrideType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LaneIndex: 'Int32' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: 0 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		int LaneIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
