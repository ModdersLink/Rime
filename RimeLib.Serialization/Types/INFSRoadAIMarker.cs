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
	/// NFSRoadAIMarker, declared in Genesis, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, NFS12.<br/>
	/// Default of NFSModifierData.FrontEnd: 0.0 in Genesis, Jupiter, NFS12.<br/>
	/// Default of NFSModifierData.BackStart: 0.0 in Genesis, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface INFSRoadAIMarker :
		INFSModifierData
	{
		/// <remarks>
		/// Marker: 'AIMarker' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IAIMarker? Marker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
