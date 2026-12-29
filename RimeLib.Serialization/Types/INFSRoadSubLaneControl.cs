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
	/// NFSRoadSubLaneControl, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface INFSRoadSubLaneControl
	{
		/// <remarks>
		/// SubLanes: 'NFSRoadSubLane[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<INFSRoadSubLane> SubLanes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubLaneEdgePreference: 'ENFSSubLaneEdgePreference' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 0 in Genesis, Jupiter.<br/>
		/// </remarks>
		ENFSSubLaneEdgePreference SubLaneEdgePreference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
