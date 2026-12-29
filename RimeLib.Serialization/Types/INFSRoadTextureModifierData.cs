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
	/// NFSRoadTextureModifierData, declared in Genesis, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface INFSRoadTextureModifierData :
		INFSModifierData
	{
		/// <remarks>
		/// Priority: 'Int32' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, NFS12.<br/>
		/// Default: 0 in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		int Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Lanes: 'NFSRoadTextureModifierLaneData[]' in Genesis, Jupiter, NFS12.<br/>
		/// Flags: none in Genesis, Jupiter, NFS12.<br/>
		/// </remarks>
		IList<INFSRoadTextureModifierLaneData?> Lanes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
