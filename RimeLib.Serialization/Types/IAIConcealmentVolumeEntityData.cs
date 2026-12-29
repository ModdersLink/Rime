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
	/// AIConcealmentVolumeEntityData, declared in Casablanca, Incom, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IAIConcealmentVolumeEntityData :
		IEntityData
	{
		/// <remarks>
		/// VolumeData: 'AIConcealmentVolumeData' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { VisionRange: 0.0, MinHeadHeightAboveTerrain: -1.0 } in Casablanca.<br/>
		/// </remarks>
		IAIConcealmentVolumeData VolumeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
