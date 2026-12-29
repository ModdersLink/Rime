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
	/// NFSRoadLocatorPathAsset, declared in Havana, Jupiter, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, Jupiter, NFS12.<br/>
	/// </remarks>
	public interface INFSRoadLocatorPathAsset :
		IAsset,
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Points: 'NFSRoadLocatorPathPoint[]' in Havana, Jupiter, NFS12.<br/>
		/// Flags: none in Havana, Jupiter, NFS12.<br/>
		/// </remarks>
		IList<INFSRoadLocatorPathPoint> Points
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
